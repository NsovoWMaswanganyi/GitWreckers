using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using MarineCore.Models;

namespace MarineCore.DataAccess
{
    /// <summary>
    /// Lightweight DTO combining an Invoice with the model/serial of the engine it
    /// relates to (via Invoice.serviceID -> Service.engineSerialNo -> Engine). Used for
    /// A500's list + engine filter - NOT a database table itself.
    /// </summary>
    public class CustomerInvoiceListItem
    {
        public int InvoiceID { get; set; }
        public string JobNumberReference { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsPayed { get; set; }
        public string EngineModel { get; set; }
        public string EngineSerialNo { get; set; }
    }

    /// <summary>
    /// Handles database access for the Invoice entity.
    /// Used by A100 (Make payment), A500 (Download finalised invoices), and later by
    /// D1xx-D4xx (Manage/Export/Capture invoices).
    /// </summary>
    public static class InvoiceDataAccess
    {
        /// <summary>
        /// Returns all unpaid invoices for a customer.
        /// </summary>
        public static List<Invoice> GetOutstandingInvoicesByCustomer(int customerId)
        {
            var invoices = new List<Invoice>();

            const string query = @"
                SELECT invoiceID, workshopName, jobNumberReference, invoiceDate, subTotal,
                       VAT, totalAmount, isPayed, customerID, serviceID, method, amount
                FROM Invoice
                WHERE customerID = @CustomerID
                  AND ISNULL(isPayed, 0) = 0
                ORDER BY invoiceDate DESC";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        invoices.Add(MapInvoice(reader));
                    }
                }
            }

            return invoices;
        }

        /// <summary>
        /// Returns a single invoice by ID, or null if it doesn't exist. Used to
        /// re-fetch the authoritative invoice details server-side before showing the
        /// payment form or processing a payment, rather than trusting anything the
        /// browser posted back.
        /// </summary>
        public static Invoice GetInvoiceById(int invoiceId)
        {
            const string query = @"
                SELECT invoiceID, workshopName, jobNumberReference, invoiceDate, subTotal,
                       VAT, totalAmount, isPayed, customerID, serviceID, method, amount
                FROM Invoice
                WHERE invoiceID = @InvoiceID";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = invoiceId;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapInvoice(reader);
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Records full payment of an invoice: sets amount = totalAmount, stores the
        /// method used, and marks isPayed = true. Only allowed if the invoice is
        /// currently unpaid (the WHERE clause guards against double-processing if two
        /// requests somehow race each other). Returns true if a row was actually
        /// updated, false if the invoice was already paid (or didn't exist).
        /// </summary>
        public static bool RecordFullPayment(int invoiceId, string method)
        {
            const string query = @"
                UPDATE Invoice
                SET method = @Method,
                    amount = totalAmount,
                    isPayed = 1
                WHERE invoiceID = @InvoiceID
                  AND ISNULL(isPayed, 0) = 0";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Method", SqlDbType.VarChar, 50).Value = method;
                cmd.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = invoiceId;

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        /// <summary>
        /// Returns the customer's finalised invoices, optionally filtered to a single
        /// engine (per the lecturer's feedback on the initial mockup asking for a
        /// per-engine filter). Pass null/empty for engineSerialNoFilter to get all
        /// invoices regardless of engine.
        ///
        /// ASSUMPTION: every row in the Invoice table is already "finalised" - there's
        /// no isFinalized flag on the table, so this assumes C500 (Preview and finalise
        /// invoice) is what actually inserts the row, not C400 (Generate invoice). If
        /// C400 inserts a draft row before finalisation, this will show unfinalised
        /// invoices to customers - confirm with whoever builds C400/C500.
        /// </summary>
        public static List<CustomerInvoiceListItem> GetFinalizedInvoicesByCustomer(
            int customerId, string engineSerialNoFilter)
        {
            var results = new List<CustomerInvoiceListItem>();

            string query = @"
                SELECT i.invoiceID, i.jobNumberReference, i.invoiceDate, i.totalAmount, i.isPayed,
                       e.modelNo, e.engineSerialNo
                FROM Invoice i
                INNER JOIN Service s ON s.serviceID = i.serviceID
                INNER JOIN Engine e ON e.engineSerialNo = s.engineSerialNo
                WHERE i.customerID = @CustomerID";

            if (!string.IsNullOrEmpty(engineSerialNoFilter))
            {
                query += " AND e.engineSerialNo = @EngineSerialNo";
            }

            query += " ORDER BY i.invoiceDate DESC";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;

                if (!string.IsNullOrEmpty(engineSerialNoFilter))
                {
                    cmd.Parameters.Add("@EngineSerialNo", SqlDbType.VarChar, 50).Value = engineSerialNoFilter;
                }

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(new CustomerInvoiceListItem
                        {
                            InvoiceID = GetInt32(reader, "invoiceID"),
                            JobNumberReference = reader["jobNumberReference"] == DBNull.Value ? "" : reader["jobNumberReference"].ToString(),
                            InvoiceDate = GetDateTime(reader, "invoiceDate"),
                            TotalAmount = GetDecimal(reader, "totalAmount"),
                            IsPayed = GetBoolean(reader, "isPayed"),
                            EngineModel = reader["modelNo"] == DBNull.Value ? "" : reader["modelNo"].ToString(),
                            EngineSerialNo = reader["engineSerialNo"] == DBNull.Value ? "" : reader["engineSerialNo"].ToString()
                        });
                    }
                }
            }

            return results;
        }

        private static Invoice MapInvoice(SqlDataReader reader)
        {
            return new Invoice
            {
                InvoiceID = GetInt32(reader, "invoiceID"),
                WorkshopName = reader["workshopName"] == DBNull.Value ? "" : reader["workshopName"].ToString(),
                JobNumberReference = reader["jobNumberReference"] == DBNull.Value ? "" : reader["jobNumberReference"].ToString(),
                InvoiceDate = GetDateTime(reader, "invoiceDate"),
                SubTotal = GetDecimal(reader, "subTotal"),
                VAT = GetDecimal(reader, "VAT"),
                TotalAmount = GetDecimal(reader, "totalAmount"),
                IsPayed = GetBoolean(reader, "isPayed"),
                CustomerID = GetInt32(reader, "customerID"),
                ServiceID = GetInt32(reader, "serviceID"),
                Method = reader["method"] == DBNull.Value ? "" : reader["method"].ToString(),
                Amount = reader["amount"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["amount"])
            };
        }

        private static int GetInt32(SqlDataReader reader, string columnName)
        {
            return reader[columnName] == DBNull.Value ? 0 : Convert.ToInt32(reader[columnName]);
        }

        private static decimal GetDecimal(SqlDataReader reader, string columnName)
        {
            return reader[columnName] == DBNull.Value ? 0m : Convert.ToDecimal(reader[columnName]);
        }

        private static DateTime GetDateTime(SqlDataReader reader, string columnName)
        {
            return reader[columnName] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader[columnName]);
        }

        private static bool GetBoolean(SqlDataReader reader, string columnName)
        {
            return reader[columnName] != DBNull.Value && Convert.ToBoolean(reader[columnName]);
        }
    }
}
