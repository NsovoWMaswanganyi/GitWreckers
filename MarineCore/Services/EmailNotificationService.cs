using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace MarineCore.Services
{
    /// <summary>
    /// Sends customer-facing email through SMTP settings configured in Web.config.
    /// </summary>
    public static class EmailNotificationService
    {
        /// <summary>
        /// Post-condition of A200: "an automated acknowledgement is sent to the customer".
        /// </summary>
        public static void SendServiceRequestAcknowledgement(
            string logFolderPath, int customerId, int serviceRequestId, string engineModel)
        {
            string subject = "MarineCore service request received";
            string body = string.Format(
                "Your service request #{0} for your {1} has been received and is pending review by Mr. Marais.",
                serviceRequestId, engineModel);

            SendEmail(GetConfiguredFromAddress(), GetConfiguredFromAddress(), subject, body);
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
            string subject = "Welcome to MarineCore";
            string body = string.Format(
                "Welcome to MarineCore!\n\n" +
                "Your customer account has been created successfully.\n\n" +
                "Login details:\n" +
                "Username: {0}\n" +
                "Password: {1}\n\n" +
                "Please keep these details safe and sign in to the MarineCore portal.",
                username, temporaryPassword);

            SendEmail(emailAddress, GetConfiguredFromAddress(), subject, body);
        }

        /// <summary>
        /// A800 (Send payment reminder): simulates a reminder email for an unpaid
        /// invoice that is older than the allowed payment window.
        /// </summary>
        public static void SendPaymentReminder(
            string logFolderPath, string emailAddress, string customerName,
            string invoiceReference, decimal amountDue, int daysOutstanding)
        {
            string subject = "MarineCore payment reminder";
            string body = string.Format(
                "Hello {0},\n\nInvoice {1} has an outstanding balance of R{2}. " +
                "It has been open for {3} days. Please settle it through the MarineCore portal.",
                customerName, invoiceReference, amountDue.ToString("0.00"), daysOutstanding);

            SendEmail(emailAddress, GetConfiguredFromAddress(), subject, body);
        }

        private static void SendEmail(string toAddress, string fromAddress, string subject, string body)
        {
            SmtpSettings settings = GetSmtpSettings();

            using (MailMessage message = new MailMessage())
            {
                message.From = new MailAddress(fromAddress, "MarineCore");
                message.To.Add(new MailAddress(toAddress));
                message.Subject = subject;
                message.Body = body;
                message.BodyEncoding = Encoding.UTF8;

                using (SmtpClient client = new SmtpClient(settings.Host, settings.Port))
                {
                    client.EnableSsl = settings.EnableSsl;

                    if (!string.IsNullOrWhiteSpace(settings.Username))
                    {
                        client.Credentials = new NetworkCredential(settings.Username, settings.Password);
                    }

                    client.Send(message);
                }
            }
        }

        private static SmtpSettings GetSmtpSettings()
        {
            string host = ConfigurationManager.AppSettings["Smtp:Host"];
            string fromAddress = ConfigurationManager.AppSettings["Smtp:FromAddress"];

            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(fromAddress))
            {
                throw new InvalidOperationException(
                    "SMTP is not configured. Set Smtp:Host and Smtp:FromAddress in Web.config.");
            }

            int port;
            if (!int.TryParse(ConfigurationManager.AppSettings["Smtp:Port"], out port))
            {
                port = 587;
            }

            bool enableSsl;
            if (!bool.TryParse(ConfigurationManager.AppSettings["Smtp:EnableSsl"], out enableSsl))
            {
                enableSsl = true;
            }

            return new SmtpSettings
            {
                Host = host,
                Port = port,
                Username = ConfigurationManager.AppSettings["Smtp:Username"],
                Password = ConfigurationManager.AppSettings["Smtp:Password"],
                EnableSsl = enableSsl,
                FromAddress = fromAddress
            };
        }

        private static string GetConfiguredFromAddress()
        {
            return GetSmtpSettings().FromAddress;
        }

        private class SmtpSettings
        {
            public string Host { get; set; }
            public int Port { get; set; }
            public string Username { get; set; }
            public string Password { get; set; }
            public bool EnableSsl { get; set; }
            public string FromAddress { get; set; }
        }
    }
}
