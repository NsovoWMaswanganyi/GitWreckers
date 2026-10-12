using MarineCore.Models;
using MarineCore.Pages.Admin;
using System;
using System.Data;
using System.Data.SqlClient;

namespace MarineCore.DataAccess
{
    /// <summary>
    /// Handles all database access for invoice payments (Capture Payment).
    /// Moved out of ServiceController so the payment flow has its own home
    /// and matches the pattern of the other DataAccess classes.
    /// </summary>
    public static class PaymentDataAccess
    {
        /// <summary>
        /// Loads an invoice for the payment screen: total, paid flag,
        /// payment method, and a Paid/Unpaid status string.
        /// </summary>
        public static DataTable GetInvoiceForPayment(string invoiceID, out OperationResult result)
        {
            const string sqlCommand = @"SELECT i.invoiceID, i.totalAmount AS TotalAmount, i.isPayed AS IsPayed, i.method AS PaymentMethod,
                       CASE WHEN i.isPayed = 1 THEN 'Paid' ELSE 'Unpaid' END AS Status
                       FROM Invoice i
                       WHERE i.invoiceID = @invoiceID;";

            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                using (SqlCommand command = new SqlCommand(sqlCommand, conn))
                {
                    command.Parameters.Add("@invoiceID", SqlDbType.Int).Value = Convert.ToInt32(invoiceID);

                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }

                result = OperationResult.Success();
                return dt;
            }
            catch (Exception ex)
            {
                result = OperationResult.ExceptionResult(
                    -2, "Could not load the invoice for payment.", ex);
                return null;
            }
        }

        /// <summary>
        /// Records a payment against an invoice: sets isPayed, amount, and method.
        /// </summary>
        public static OperationResult UpdateInvoicePaymentStatus(InvoicePayment payment)
        {
            if (payment == null)
            {
                return OperationResult.Failed("The payment data is missing.");
            }

            if (payment.InvoiceID <= 0)
            {
                return OperationResult.Failed("An invoice ID is required.");
            }

            if (string.IsNullOrWhiteSpace(payment.Method))
            {
                return OperationResult.Failed("A payment method is required.");
            }

            const string sqlCommand = @" UPDATE Invoice
                SET isPayed = @isPayed,
                    amount = @amount,
                    method = @method
                WHERE invoiceID = @invoiceID;";

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                using (SqlCommand command = new SqlCommand(sqlCommand, conn))
                {
                    command.Parameters.Add("@isPayed", SqlDbType.Bit).Value = payment.IsPayed ? 1 : 0;
                    command.Parameters.Add("@invoiceID", SqlDbType.Int).Value = payment.InvoiceID;
                    command.Parameters.Add("@amount", SqlDbType.Decimal).Value = payment.Amount;
                    command.Parameters.Add("@method", SqlDbType.VarChar, 50).Value = payment.Method.Trim();

                    conn.Open();
                    int rows = command.ExecuteNonQuery();

                    if (rows == 1)
                    {
                        // Fetch invoice details for the notification text
                        const string query = @"
        SELECT i.jobNumberReference, i.totalAmount,
               c.customerFname + ' ' + c.customerLname AS CustomerName
        FROM Invoice i
        INNER JOIN Customer c ON c.customerID = i.customerID
        WHERE i.invoiceID = @InvoiceID";

                        try
                        {
                            using (SqlConnection notifyConn = DbHelper.GetConnection())
                            using (SqlCommand notifyCmd = new SqlCommand(query, notifyConn))
                            {
                                notifyCmd.Parameters.Add("@InvoiceID", SqlDbType.Int)
                                    .Value = payment.InvoiceID;

                                notifyConn.Open();

                                using (SqlDataReader reader = notifyCmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        string jobRef = Convert.ToString(reader["jobNumberReference"]);
                                        decimal amount = Convert.ToDecimal(reader["totalAmount"]);
                                        string customerName = Convert.ToString(reader["CustomerName"]);

                                        NotificationDataAccess.AddAdminNotification(
                                            "INVPAID-" + payment.InvoiceID,
                                            customerName + " paid invoice " + jobRef +
                                            " for R" + amount.ToString("N2") + ".",
                                            "Invoice Paid");
                                    }
                                }
                            }
                        }
                        catch
                        {
                            // Notification failure is non-fatal — the payment itself was recorded.
                            // Swallow the exception so the caller still sees success.
                        }

                        return OperationResult.Success("Payment recorded successfully.");
                    }


                    return OperationResult.Failed("The payment could not be recorded.");
                }
            }
            catch (Exception ex)
            {
                return OperationResult.ExceptionResult(
                    -2, "The payment could not be recorded.", ex);
            }
        }
    }
}