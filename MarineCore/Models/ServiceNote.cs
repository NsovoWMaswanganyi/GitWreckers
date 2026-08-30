using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MarineCore.Models
{
    public class ServiceNote
    {
        public string noteCode { get; set; }

        public string guideline { get; set; }

        public string observations { get; set; }

        public DateTime serviceDate { get; set; }

        public string workPerformed { get; set; }

        public string serviceID { get; set; }
    }
}