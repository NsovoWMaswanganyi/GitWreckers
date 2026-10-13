using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace MarineCore.DataAccess
{
    public class CustomerNotificationListItem
    {
        public int NotificationID { get; set; }
        public string JobNumber { get; set; }
        public string Summary { get; set; }
        public decimal AmountDue { get; set; }
        public string NotificationType { get; set; }
        public DateTime NotificationDate { get; set; }
        public bool IsRead { get; set; }
    }

    public static class NotificationDataAccess
    {
        // Runs in the same transaction as the status update: no notification on rollback.
        public static void AddServiceStatusNotification(SqlConnection conn, SqlTransaction transaction, string serviceId, string status)
        {
            const string lookup = @"SELECT e.customerID, s.engineSerialNo, s.serviceStatus
                FROM Service s WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN Engine e ON e.engineSerialNo = s.engineSerialNo
                WHERE s.serviceID = @ServiceID";
            int customerId;
            string serial;
            using (var cmd = new SqlCommand(lookup, conn, transaction))
            {
                cmd.Parameters.Add("@ServiceID", SqlDbType.Int).Value = Convert.ToInt32(serviceId);
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read() || string.Equals(reader["serviceStatus"].ToString().Trim(), status, StringComparison.OrdinalIgnoreCase)) return;
                    customerId = Convert.ToInt32(reader["customerID"]);
                    serial = reader["engineSerialNo"].ToString();
                }
            }
            bool identity;
            using (var cmd = new SqlCommand("SELECT COLUMNPROPERTY(OBJECT_ID('dbo.Notification'), 'notificationID', 'IsIdentity')", conn, transaction))
                identity = Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            string sql = identity
                ? @"INSERT INTO Notification (jobNumber, workCompletedSummary, invoiceAmountDue, customerID)
                    OUTPUT INSERTED.notificationID VALUES (@JobNumber, @Summary, @AmountDue, @CustomerID)"
                : @"INSERT INTO Notification (notificationID, jobNumber, workCompletedSummary, invoiceAmountDue, customerID)
                    OUTPUT INSERTED.notificationID SELECT ISNULL(MAX(notificationID),0)+1, @JobNumber, @Summary, @AmountDue, @CustomerID FROM Notification WITH (UPDLOCK,HOLDLOCK)";
            using (var cmd = new SqlCommand(sql, conn, transaction))
            {
                AddNotificationParameters(cmd, "STATUS-" + serviceId,
                    "Service #" + serviceId + " (engine " + serial + ") is now " + status + "." +
                    ((status == "Completed" || status == "Collected") ? " You can book again when you have no other active requests or services." : ""), 0m, customerId);
                int id = Convert.ToInt32(cmd.ExecuteScalar());
                foreach (string assignment in new[] { "notificationType = 'Service Status'", "isRead = 0", "notificationDate = GETDATE()" })
                {
                    string column = assignment.Split(' ')[0];
                    using (var metadata = new SqlCommand("IF COL_LENGTH('dbo.Notification', '" + column + "') IS NOT NULL EXEC sp_executesql N'UPDATE Notification SET " + assignment.Replace("'", "''") + " WHERE notificationID = @id', N'@id int', @id", conn, transaction))
                    {
                        metadata.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        metadata.ExecuteNonQuery();
                    }
                }
            }
        }

        public static bool NotificationExists(string jobNumber, int customerId)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM Notification
                WHERE jobNumber = @JobNumber
                  AND customerID = @CustomerID";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@JobNumber", SqlDbType.VarChar, 50).Value = jobNumber;
                cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static int AddNotification(string jobNumber, string summary, decimal amountDue, int customerId)
        {
            return AddNotification(jobNumber, summary, amountDue, customerId, "General");
        }

        public static int AddNotification(string jobNumber, string summary, decimal amountDue, int customerId, string notificationType)
        {
            const string query = @"
                INSERT INTO Notification
                    (jobNumber, workCompletedSummary, invoiceAmountDue, customerID)
                OUTPUT INSERTED.notificationID
                VALUES
                    (@JobNumber, @Summary, @AmountDue, @CustomerID);";

            const string queryWithManualId = @"
                INSERT INTO Notification
                    (notificationID, jobNumber, workCompletedSummary, invoiceAmountDue, customerID)
                OUTPUT INSERTED.notificationID
                SELECT ISNULL(MAX(notificationID), 0) + 1, @JobNumber, @Summary, @AmountDue, @CustomerID
                FROM Notification WITH (UPDLOCK, HOLDLOCK);";

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                string insertQuery = NotificationIdIsIdentity(conn) ? query : queryWithManualId;

                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    AddNotificationParameters(cmd, jobNumber, summary, amountDue, customerId);
                    int notificationId = Convert.ToInt32(cmd.ExecuteScalar());
                    TryApplyNotificationMetadata(conn, notificationId, notificationType);
                    return notificationId;
                }
            }
        }

        public static List<CustomerNotificationListItem> GetNotificationsByCustomer(int customerId)
        {
            var notifications = new List<CustomerNotificationListItem>();

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                bool hasType = ColumnExists(conn, "Notification", "notificationType");
                bool hasDate = ColumnExists(conn, "Notification", "notificationDate");
                bool hasRead = ColumnExists(conn, "Notification", "isRead");

                string query = @"
                    SELECT notificationID, jobNumber, workCompletedSummary, invoiceAmountDue" +
                    (hasType ? ", notificationType" : ", CAST('General' AS VARCHAR(50)) AS notificationType") +
                    (hasDate ? ", notificationDate" : ", GETDATE() AS notificationDate") +
                    (hasRead ? ", isRead" : ", CAST(0 AS BIT) AS isRead") + @"
                    FROM Notification
                    WHERE customerID = @CustomerID
                    ORDER BY " + (hasDate ? "notificationDate" : "notificationID") + " DESC, notificationID DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            notifications.Add(new CustomerNotificationListItem
                            {
                                NotificationID = Convert.ToInt32(reader["notificationID"]),
                                JobNumber = reader["jobNumber"] == DBNull.Value ? "" : reader["jobNumber"].ToString(),
                                Summary = reader["workCompletedSummary"] == DBNull.Value ? "" : reader["workCompletedSummary"].ToString(),
                                AmountDue = reader["invoiceAmountDue"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["invoiceAmountDue"]),
                                NotificationType = reader["notificationType"] == DBNull.Value ? "General" : reader["notificationType"].ToString(),
                                NotificationDate = reader["notificationDate"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(reader["notificationDate"]),
                                IsRead = reader["isRead"] != DBNull.Value && Convert.ToBoolean(reader["isRead"])
                            });
                        }
                    }
                }
            }

            return notifications;
        }

        public static int GetUnreadNotificationCount(int customerId)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                if (!ColumnExists(conn, "Notification", "isRead"))
                {
                    return 0;
                }

                const string query = @"
                    SELECT COUNT(1)
                    FROM Notification
                    WHERE customerID = @CustomerID
                      AND ISNULL(isRead, 0) = 0";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void MarkAllAsRead(int customerId)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                if (!ColumnExists(conn, "Notification", "isRead"))
                {
                    return;
                }

                const string query = @"
                    UPDATE Notification
                    SET isRead = 1
                    WHERE customerID = @CustomerID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static int EnsureFinalizedInvoiceNotificationsForCustomer(int customerId)
        {
            var created = 0;

            const string query = @"
                SELECT invoiceID, jobNumberReference, totalAmount
                FROM Invoice
                WHERE customerID = @CustomerID";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int invoiceId = Convert.ToInt32(reader["invoiceID"]);
                        string notificationKey = "INVFIN-" + invoiceId;
                        string jobReference = reader["jobNumberReference"] == DBNull.Value
                            ? "invoice #" + invoiceId
                            : reader["jobNumberReference"].ToString();
                        decimal amount = reader["totalAmount"] == DBNull.Value
                            ? 0m
                            : Convert.ToDecimal(reader["totalAmount"]);

                        if (!NotificationExists(notificationKey, customerId))
                        {
                            AddNotification(
                                notificationKey,
                                "Invoice " + jobReference + " is ready to download.",
                                amount,
                                customerId,
                                "Invoice Finalized");
                            created++;
                        }
                    }
                }
            }

            return created;
        }

        private static void AddNotificationParameters(SqlCommand cmd, string jobNumber, string summary, decimal amountDue, int customerId)
        {
                cmd.Parameters.Add("@JobNumber", SqlDbType.VarChar, 50).Value = jobNumber;
                cmd.Parameters.Add("@Summary", SqlDbType.VarChar, 255).Value = Truncate(summary, 255);
                cmd.Parameters.Add("@AmountDue", SqlDbType.Decimal).Value = amountDue;
                cmd.Parameters["@AmountDue"].Precision = 10;
                cmd.Parameters["@AmountDue"].Scale = 2;
                cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;
        }

        private static bool NotificationIdIsIdentity(SqlConnection conn)
        {
            const string query = @"
                SELECT COLUMNPROPERTY(OBJECT_ID('dbo.Notification'), 'notificationID', 'IsIdentity')";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                object result = cmd.ExecuteScalar();
                return result != null && result != DBNull.Value && Convert.ToInt32(result) == 1;
            }
        }

        private static void TryApplyNotificationMetadata(SqlConnection conn, int notificationId, string notificationType)
        {
            var assignments = new List<string>();
            if (ColumnExists(conn, "Notification", "notificationType"))
            {
                assignments.Add("notificationType = @NotificationType");
            }

            if (ColumnExists(conn, "Notification", "isRead"))
            {
                assignments.Add("isRead = 0");
            }

            if (ColumnExists(conn, "Notification", "notificationDate"))
            {
                assignments.Add("notificationDate = ISNULL(notificationDate, GETDATE())");
            }

            if (assignments.Count == 0)
            {
                return;
            }

            string query = "UPDATE Notification SET " + string.Join(", ", assignments) + " WHERE notificationID = @NotificationID";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@NotificationID", SqlDbType.Int).Value = notificationId;
                if (query.Contains("@NotificationType"))
                {
                    cmd.Parameters.Add("@NotificationType", SqlDbType.VarChar, 50).Value = Truncate(notificationType, 50);
                }

                cmd.ExecuteNonQuery();
            }
        }

        private static bool ColumnExists(SqlConnection conn, string tableName, string columnName)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM sys.columns
                WHERE object_id = OBJECT_ID(@TableName)
                  AND name = @ColumnName";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@TableName", SqlDbType.NVarChar, 128).Value = "dbo." + tableName;
                cmd.Parameters.Add("@ColumnName", SqlDbType.NVarChar, 128).Value = columnName;
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
            {
                return "";
            }

            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }

        /// <summary>
        /// Returns the customerID of the (single) admin account.
        /// Returns 0 if no admin is found.
        /// </summary>
        public static int GetAdminCustomerId()
        {
            const string query = @"
        SELECT TOP 1 customerID
        FROM Customer
        WHERE LTRIM(RTRIM(ISNULL(UserRole, ''))) = 'Admin'
        ORDER BY customerID";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                {
                    return 0;
                }

                return Convert.ToInt32(result);
            }
        }


        /// <summary>
        /// Adds a notification for the admin, deduped by the composite key
        /// (notificationKey, adminCustomerId). Safe to call repeatedly with the
        /// same key — only the first call inserts. Returns the new notificationID,
        /// or 0 if the notification already existed.
        /// </summary>
        public static int AddAdminNotification(
            string notificationKey,
            string summary,
            string notificationType)
        {
            int adminId = GetAdminCustomerId();

            if (adminId == 0)
            {
                return 0;
            }

            // Dedupe — one notification per (key, admin)
            if (NotificationExists(notificationKey, adminId))
            {
                return 0;
            }

            return AddNotification(
                notificationKey,
                summary,
                0m,
                adminId,
                notificationType);
        }
    }
}
