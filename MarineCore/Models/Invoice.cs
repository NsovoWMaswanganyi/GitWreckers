using System;

namespace MarineCore.Models
{
    /// <summary>
    /// Represents a row in the Invoice table.
    ///
    /// Invoice table (per the updated diagram - no separate Payment table anymore):
    ///   invoiceID           (PK)
    ///   workshopName
    ///   jobNumberReference
    ///   invoiceDate
    ///   subTotal
    ///   isPayed             bit - true once paid. No "partially paid" state anymore;
    ///                       full payment only.
    ///   VAT
    ///   totalAmount
    ///   customerID          (FK -> Customer)
    ///   serviceID           (FK -> Service)
    ///   method              varchar - payment method used. Null until paid.
    ///   amount              decimal - amount paid. Null until paid; always equals
    ///                       totalAmount once set, since partial payments aren't allowed.
    /// </summary>
    public class Invoice
    {
        public int InvoiceID { get; set; }
        public string WorkshopName { get; set; }
        public string JobNumberReference { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal SubTotal { get; set; }
        public bool IsPayed { get; set; }
        public decimal VAT { get; set; }
        public decimal TotalAmount { get; set; }
        public int CustomerID { get; set; }
        public int ServiceID { get; set; }
        public string Method { get; set; }
        public decimal? Amount { get; set; }
    }
}
