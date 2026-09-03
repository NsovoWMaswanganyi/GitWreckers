using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace MarineCore.DataAccess
{
    public class InactiveCustomerListItem
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string EmailAddress { get; set; }
        public DateTime? LastServiceDate { get; set; }
        public bool IsInactive { get; set; }
    }

    public class PaymentReminderListItem
    {
        public int InvoiceID { get; set; }
        public string ReminderKey { get; set; }
        public string JobNumberReference { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int DaysOutstanding { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string EmailAddress { get; set; }
    }

    public static class MaintenanceDataAccess
    {
        public static List<InactiveCustomerListItem> GetInactiveCustomerCandidates(DateTime cutoffDate)
        {
            var customers = new List<InactiveCustomerListItem>();

            const string query = @"
                SELECT c.customerID,
                       c.customerFname + ' ' + c.customerLname AS customerName,
                       c.emailAddress,
                       MAX(s.dateReceived) AS lastServiceDate,
                       c.isInactive
                FROM Customer c
                LEFT JOIN Engine e ON e.customerID = c.customerID
                LEFT JOIN Service s ON s.engineSerialNo = e.engineSerialNo
                GROUP BY c.customerID, c.customerFname, c.customerLname, c.emailAddress, c.isInactive
                HAVING ISNULL(c.isInactive, 0) = 0
                   AND (MAX(s.dateReceived) IS NULL OR MAX(s.dateReceived) < @CutoffDate)
                ORDER BY lastServiceDate ASC, customerName ASC";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@CutoffDate", SqlDbType.Date).Value = cutoffDate.Date;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        customers.Add(new InactiveCustomerListItem
                        {
                            CustomerID = Convert.ToInt32(reader["customerID"]),
                            CustomerName = reader["customerName"].ToString(),
                            EmailAddress = reader["emailAddress"] == DBNull.Value ? "" : reader["emailAddress"].ToString(),
                            LastServiceDate = reader["lastServiceDate"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(reader["lastServiceDate"]),
                            IsInactive = reader["isInactive"] != DBNull.Value && Convert.ToBoolean(reader["isInactive"])
                        });
                    }
                }
            }

            return customers;
        }

        public static int FlagInactiveCustomers(DateTime cutoffDate)
        {
            const string query = @"
                UPDATE c
                SET isInactive = 1,
                    dateFlaggedInactive = CAST(GETDATE() AS DATE)
                FROM Customer c
                WHERE ISNULL(c.isInactive, 0) = 0
                  AND (
                      SELECT MAX(s.dateReceived)
                      FROM Engine e
                      INNER JOIN Service s ON s.engineSerialNo = e.engineSerialNo
                      WHERE e.customerID = c.customerID
                  ) < @CutoffDate
                   OR (
                      ISNULL(c.isInactive, 0) = 0
                      AND NOT EXISTS (
                          SELECT 1
                          FROM Engine e
                          INNER JOIN Service s ON s.engineSerialNo = e.engineSerialNo
                          WHERE e.customerID = c.customerID
                      )
                   );";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@CutoffDate", SqlDbType.Date).Value = cutoffDate.Date;

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static List<PaymentReminderListItem> GetPaymentReminderCandidates(DateTime cutoffDate)
        {
            var invoices = new List<PaymentReminderListItem>();

            const string query = @"
                SELECT i.invoiceID,
                       'PAYREM-' + CAST(i.invoiceID AS VARCHAR(20)) AS reminderKey,
                       i.jobNumberReference,
                       i.invoiceDate,
                       i.totalAmount,
                       DATEDIFF(DAY, i.invoiceDate, GETDATE()) AS daysOutstanding,
                       c.customerID,
                       c.customerFname + ' ' + c.customerLname AS customerName,
                       c.emailAddress
                FROM Invoice i
                INNER JOIN Customer c ON c.customerID = i.customerID
                WHERE ISNULL(i.isPayed, 0) = 0
                  AND i.invoiceDate <= @CutoffDate
                  AND NOT EXISTS (
                      SELECT 1
                      FROM Notification n
                      WHERE n.jobNumber = 'PAYREM-' + CAST(i.invoiceID AS VARCHAR(20))
                        AND n.customerID = c.customerID
                  )
                ORDER BY i.invoiceDate ASC, i.invoiceID ASC";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@CutoffDate", SqlDbType.Date).Value = cutoffDate.Date;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        invoices.Add(new PaymentReminderListItem
                        {
                            InvoiceID = Convert.ToInt32(reader["invoiceID"]),
                            ReminderKey = reader["reminderKey"].ToString(),
                            JobNumberReference = reader["jobNumberReference"] == DBNull.Value ? "" : reader["jobNumberReference"].ToString(),
                            InvoiceDate = reader["invoiceDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["invoiceDate"]),
                            TotalAmount = reader["totalAmount"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["totalAmount"]),
                            DaysOutstanding = reader["daysOutstanding"] == DBNull.Value ? 0 : Convert.ToInt32(reader["daysOutstanding"]),
                            CustomerID = Convert.ToInt32(reader["customerID"]),
                            CustomerName = reader["customerName"].ToString(),
                            EmailAddress = reader["emailAddress"] == DBNull.Value ? "" : reader["emailAddress"].ToString()
                        });
                    }
                }
            }

            return invoices;
        }
    }
}
