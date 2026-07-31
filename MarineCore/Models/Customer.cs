namespace MarineCore.Models
{
    /// <summary>
    /// Minimal representation of a row in the Customer table - only the fields A200
    /// needs for read-only display on the service request form (the customer's own
    /// name/contact/email, shown back to them for confirmation; none of this is
    /// actually stored on ServiceRequest itself).
    ///
    /// IMPORTANT: Boitumelo's Manage Customer use cases (B100-B900) likely need a
    /// fuller version of this class. If a Models/Customer.cs already exists from that
    /// work, merge the two into one file rather than keeping both - two classes named
    /// MarineCore.Models.Customer in the same namespace will fail to compile.
    /// </summary>
    public class Customer
    {
        public int CustomerID { get; set; }
        public string CustomerFname { get; set; }
        public string CustomerLname { get; set; }
        public string PhysicalAddress { get; set; }
        public string CellphoneNo { get; set; }
        public string EmailAddress { get; set; }
    }
}
