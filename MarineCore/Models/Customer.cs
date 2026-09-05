namespace MarineCore.Models
{
    /// <summary>
    /// Minimal representation of a row in the Customer table - only the fields A200
    /// needs for read-only display on the service request form (the customer's own
    /// name/contact/email, shown back to them for confirmation; none of this is
    /// actually stored on ServiceRequest itself).
    ///
    /// </summary>
    public class Customer
    {
        public int CustomerID { get; set; }
        public string CustomerFname { get; set; }
        public string CustomerLname { get; set; }
        public string PhysicalAddress { get; set; }
        public string CellphoneNo { get; set; }
        public string EmailAddress { get; set; }
        public bool IsInactive { get; set; }
        public System.DateTime? DateFlaggedInactive { get; set; }
        public bool PortalAccess { get; set; } = true;
        public string UserRole { get; set; }   // e.g. "Customer" or "Admin"
    }
}
