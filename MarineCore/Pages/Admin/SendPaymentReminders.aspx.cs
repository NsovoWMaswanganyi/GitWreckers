using System;
using System.Collections.Generic;
using MarineCore.DataAccess;
using MarineCore.Services;

namespace MarineCore.Pages.Admin
{
    public partial class SendPaymentReminders : System.Web.UI.Page
    {
        private readonly DateTime reminderCutoffDate = DateTime.Today.AddDays(-30);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindReminderQueue();
            }
        }

        protected void btnSendReminders_Click(object sender, EventArgs e)
        {
            List<PaymentReminderListItem> reminders =
                MaintenanceDataAccess.GetPaymentReminderCandidates(reminderCutoffDate);

            int sent = 0;
            foreach (PaymentReminderListItem reminder in reminders)
            {
                EmailNotificationService.SendPaymentReminder(
                    Server.MapPath("~/App_Data"),
                    reminder.EmailAddress,
                    reminder.CustomerName,
                    reminder.JobNumberReference,
                    reminder.TotalAmount,
                    reminder.DaysOutstanding);

                NotificationDataAccess.AddNotification(
                    reminder.ReminderKey,
                    "Payment reminder sent for invoice " + reminder.JobNumberReference,
                    reminder.TotalAmount,
                    reminder.CustomerID,
                    "Payment Reminder");

                sent++;
            }

            lblMessage.Text = sent + " reminder" + (sent == 1 ? " was" : "s were") + " sent and logged.";
            lblMessage.CssClass = "maintenance-message maintenance-message--success";
            lblMessage.Visible = true;
            BindReminderQueue();
        }

        private void BindReminderQueue()
        {
            List<PaymentReminderListItem> reminders =
                MaintenanceDataAccess.GetPaymentReminderCandidates(reminderCutoffDate);

            lblReminderCount.Text = reminders.Count.ToString();
            rptReminders.DataSource = reminders;
            rptReminders.DataBind();
            pnlEmptyState.Visible = reminders.Count == 0;
        }
    }
}
