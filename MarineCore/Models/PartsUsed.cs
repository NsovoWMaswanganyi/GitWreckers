using System;

namespace MarineCore.Models
{
    /// <summary>
    /// Represents a row in the PartUsed table.
    /// Join of a ServiceDocket to a Part, with the quantity of that part
    /// consumed while working on the docket.
    ///
    /// PartUsed table:
    ///   docketID        (FK -> ServiceDocket)
    ///   partID          (FK -> Part)
    ///   quantityUsed
    /// </summary>
    public class PartUsed
    {
        public string DocketID { get; set; }
        public string PartID { get; set; }
        public string PartName { get; set; }   
        public int QuantityUsed { get; set; }
    }
}