namespace MarineCore.Models
{
    /// <summary>
    /// Represents a row in the ServiceRequest table - the booking request a customer
    /// submits before the owner turns it into an actual Service job (see C1xx use cases).
    ///
    /// ServiceRequest table:
    ///   serviceID          (PK, identity)
    ///   engineModel        varchar - just the model name as text, NOT a foreign key to
    ///                      Engine.engineSerialNo. Confirmed with the team this is
    ///                      intentional for now.
    ///   serviceDescription
    ///   customerID         (FK -> Customer)
    /// </summary>
    public class ServiceRequest
    {
        public int ServiceID { get; set; }
        public string EngineModel { get; set; }
        public string ServiceDescription { get; set; }
        public int CustomerID { get; set; }

    }
}
