using System;
using System.Diagnostics;
using System.IO;

namespace MarineCore.Services
{
    /// <summary>
    /// Simulated email/notification sending. There's no real SMTP integration yet -
    /// each method here logs what WOULD have been sent to a text file in App_Data, so
    /// the full use case flow (including the acknowledgement step) can be demoed and
    /// tested end-to-end without needing mail server credentials.
    ///
    /// TODO: once the team has real SMTP details, replace the body of each method with
    /// an actual System.Net.Mail.SmtpClient call. The method signatures below shouldn't
    /// need to change - only what happens inside them.
    /// </summary>
    public static class EmailNotificationService
    {
        /// <summary>
        /// Post-condition of A200: "an automated acknowledgement is sent to the customer".
        /// </summary>
        public static void SendServiceRequestAcknowledgement(
            string logFolderPath, int customerId, int serviceRequestId, string engineModel)
        {
            string message = string.Format(
                "[{0}] SIMULATED EMAIL to CustomerID {1} - Your service request #{2} for your {3} " +
                "has been received and is pending review by Mr. Marais.",
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), customerId, serviceRequestId, engineModel);

            WriteToLog(logFolderPath, message);
        }

        /// <summary>
        /// A900 (Generate registration confirmation): sends the customer their portal
        /// login credentials after an account is created.
        ///
        /// Deliberately takes username/temporaryPassword as parameters rather than
        /// generating or looking them up itself - actually creating those values is
        /// the Users table's job (A600), which the team is still finalising. When A600
        /// is ready, it should call this same method with whatever it generates; this
        /// method's job is only to send/log the notification, never to decide the
        /// credentials.
        /// </summary>
        public static void SendWelcomeEmail(
            string logFolderPath, int customerId, string username, string temporaryPassword, string emailAddress)
        {
            string message = string.Format(
                "[{0}] SIMULATED EMAIL to {1} (CustomerID {2}) - Welcome to MarineCore! " +
                "Your login details: Username: {3} | Temporary Password: {4}. " +
                "Please log in and change your password.",
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), emailAddress, customerId, username, temporaryPassword);

            WriteToLog(logFolderPath, message);
        }

        /// <summary>
        /// A800 (Send payment reminder): simulates a reminder email for an unpaid
        /// invoice that is older than the allowed payment window.
        /// </summary>
        public static void SendPaymentReminder(
            string logFolderPath, string emailAddress, string customerName,
            string invoiceReference, decimal amountDue, int daysOutstanding)
        {
            string message = string.Format(
                "[{0}] SIMULATED EMAIL to {1} - Hello {2}, invoice {3} has an outstanding balance of R{4}. " +
                "It has been open for {5} days. Please settle it through the MarineCore portal.",
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), emailAddress, customerName,
                invoiceReference, amountDue.ToString("0.00"), daysOutstanding);

            WriteToLog(logFolderPath, message);
        }

        private static void WriteToLog(string logFolderPath, string message)
        {
            try
            {
                if (!Directory.Exists(logFolderPath))
                {
                    Directory.CreateDirectory(logFolderPath);
                }

                string logFilePath = Path.Combine(logFolderPath, "SimulatedEmailLog.txt");
                File.AppendAllText(logFilePath, message + Environment.NewLine);
            }
            catch (Exception ex)
            {
                // A logging failure should never break the actual use case flow the
                // customer is trying to complete - just note it for debugging.
                Debug.WriteLine("Failed to write simulated email log: " + ex.Message);
            }
        }
    }
}
