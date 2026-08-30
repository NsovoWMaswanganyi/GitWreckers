using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MarineCore.Models
{
    public class ServiceDocket
    {
        public string docketID { get; set; }

        public string serviceID { get; set; }

        public DateTime? dateFinished { get; set; }

        public string serviceTypePerformed { get; set; }

        public decimal? servicePrice { get; set; }

        public string problemSolved { get; set; }

        public string problemEncountered { get; set; }
    }
}