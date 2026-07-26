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
