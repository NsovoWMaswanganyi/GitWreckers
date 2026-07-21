using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MarineCore.Models
{



    public class Engine
    {
        public string EngineSerialNo { get; set; }
        public int CustomerID { get; set; }
        public string ModelNo { get; set; }
        public int YearOfManufacture { get; set; }
        public int Horsepower { get; set; }
        public string FuelType { get; set; }
        public string Notes { get; set; }
    }
}