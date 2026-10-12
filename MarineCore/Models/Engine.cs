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
        /// <summary>
        /// Derived flag (not a real column) - true when enginePictureFileName contains a
        /// filename. Computed in the SELECT (based on enginePictureFileName being non-null
        /// and non-empty) and mapped into this property. The UI uses it to decide whether
        /// to render the image or a fallback icon.
        /// </summary>
        public bool HasPicture { get; set; }
        public string enginePictureFileName { get; set; }  
    }
}