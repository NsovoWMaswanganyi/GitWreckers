using System;

namespace MarineCore.Models
{
    /// <summary>
    /// Represents a row in the Notification table.
    ///
    /// Notification table:
    ///   notificationID       (PK, identity)
    ///   jobNumber
    ///   workCompletedSummary
    ///   invoiceAmountDue
    ///   customerID           (FK -> Customer)
    /// </summary>
    public class Notification
    {
        public int NotificationID { get; set; }
        public string JobNumber { get; set; }
        public string WorkCompletedSummary { get; set; }
        public decimal InvoiceAmountDue { get; set; }
        public int CustomerID { get; set; }
    }
}