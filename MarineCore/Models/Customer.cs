namespace MarineCore.Models
{
    /// <summary>
    /// Customer contact details, account role, and portal access status.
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
        public string UserRole { get; set; } // e.g. "Customer" or "Admin"
    }
}
