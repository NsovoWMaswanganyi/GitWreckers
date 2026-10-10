using System;

namespace MarineCore.Models
{
    /// <summary>
    /// Bundles the fields needed to mark an invoice as paid.
    /// Used by ServiceController.UpdateInvoicePaymentStatus.
    /// </summary>
    public class InvoicePayment
    {
        public int InvoiceID { get; set; }
        public bool IsPayed { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; }
    }
}