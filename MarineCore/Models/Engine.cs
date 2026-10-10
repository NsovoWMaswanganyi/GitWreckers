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
        public byte[] PictureOfEngine { get; set; }

        /// <summary>
        /// Derived flag (not a real column) - true if pictureOfEngine IS NOT NULL in the
        /// database. Lets the UI decide whether to render an image or a placeholder
        /// icon without having to fetch the actual BLOB just to check.
        /// </summary>
        public bool HasPicture { get; set; }
        public string enginePictureFileName { get; set; }  
    }
}