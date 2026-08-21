using System;
using System.Data;
using System.Data.SqlClient;

namespace MarineCore.DataAccess
{
    public static class NotificationDataAccess
    {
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
            const string query = @"
                INSERT INTO Notification
                    (jobNumber, workCompletedSummary, invoiceAmountDue, customerID)
                VALUES
                    (@JobNumber, @Summary, @AmountDue, @CustomerID);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@JobNumber", SqlDbType.VarChar, 50).Value = jobNumber;
                cmd.Parameters.Add("@Summary", SqlDbType.VarChar, 255).Value = summary;
                cmd.Parameters.Add("@AmountDue", SqlDbType.Decimal).Value = amountDue;
                cmd.Parameters["@AmountDue"].Precision = 10;
                cmd.Parameters["@AmountDue"].Scale = 2;
                cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}
