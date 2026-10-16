using System;

namespace MarineCore.Models
{
    /// <summary>
    /// Bundles the fields needed to update a service's status.
    /// Used by ServiceController.ProcessServiceStatusUpdate so the method
    /// can accept a single object instead of five primitives.
    /// </summary>
    public class ServiceStatusUpdate
    {
        public string ServiceID { get; set; }
        public DateTime DateUpdated { get; set; }
        public string ServiceStatus { get; set; }
        public DateTime InvoiceDate { get; set; }
    }
}
