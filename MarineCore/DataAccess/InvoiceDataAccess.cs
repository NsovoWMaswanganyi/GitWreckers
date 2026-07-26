using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using MarineCore.Models;

namespace MarineCore.DataAccess
{
    /// <summary>
    /// Handles database access for the Invoice entity.
    /// Used by A100 (Make payment) and, later, by D1xx-D4xx (Manage/Export/Capture invoices).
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

        private static Invoice MapInvoice(SqlDataReader reader)
        {
            return new Invoice
            {
                InvoiceID = Convert.ToInt32(reader["invoiceID"]),
                WorkshopName = reader["workshopName"] == DBNull.Value ? "" : reader["workshopName"].ToString(),
                JobNumberReference = reader["jobNumberReference"] == DBNull.Value ? "" : reader["jobNumberReference"].ToString(),
                InvoiceDate = Convert.ToDateTime(reader["invoiceDate"]),
                SubTotal = Convert.ToDecimal(reader["subTotal"]),
                VAT = Convert.ToDecimal(reader["VAT"]),
                TotalAmount = Convert.ToDecimal(reader["totalAmount"]),
                IsPayed = reader["isPayed"] != DBNull.Value && Convert.ToBoolean(reader["isPayed"]),
                CustomerID = Convert.ToInt32(reader["customerID"]),
                ServiceID = reader["serviceID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["serviceID"]),
                Method = reader["method"] == DBNull.Value ? "" : reader["method"].ToString(),
                Amount = reader["amount"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["amount"])
            };
        }
    }
}
