using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MarineCore.Models
{
    /// <summary>
    /// Represents a row in the Service table.
    /// Column names/types mirror section 4.1 (List of data and attributes) and the
    /// Implementation-Ready Class Diagram (page 66) of the FSSB document.
    ///
    /// Service table:
    ///   serviceID              (PK)
    ///   engineSerialNo         (FK -> Engine)
    ///   dateReceived
    ///   typeOfService
    ///   reasonForService
    ///   estimatedCompletionDate
    ///   serviceStatus
    ///   dateLastUpdated
    /// </summary>
    /// 
    /// There is chance that the service class may need to be updated due to changes in the DB schema. 
    public class Service
    {
        
        public int ServiceID { get; set; }
        public string EngineSerialNo { get; set; }
        public DateTime DateReceived { get; set; }
        public string TypeOfService { get; set; }
        public string ReasonForService { get; set; }
        public DateTime? EstimatedCompletionDate { get; set; }
        public string ServiceStatus { get; set; }

        // This represent the changes made by  SQL Script 004
        public DateTime? DateLastUpdated { get; set; }
    }
}