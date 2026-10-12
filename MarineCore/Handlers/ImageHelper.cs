// New file: ~/Models/ImageHelper.cs
using System;
using System.Web.UI;

namespace MarineCore.Models
{
    public static class ImageHelper
    {
        public static string GetEngineImageUrl(Page page,object fileName)
        {
            // For images

            string name = Convert.ToString(fileName);

            if (string.IsNullOrWhiteSpace(name))
            {
                return page.ResolveUrl("~/Assets/Images/engine_picture.png");
            }

            return page.ResolveUrl("~/Assets/Images/Engines/" + name);
        
        }
        public static string GetPartImageUrl(Page page, object fileName)
        {
            string name = Convert.ToString(fileName);

            if (string.IsNullOrWhiteSpace(name))
            {
                return page.ResolveUrl(
                    "~/Assets/Images/Engine_Parts/Parts_Image_Placeholder.jpg");
            }

            name = name.Trim().TrimStart('/', '\\');

            return page.ResolveUrl(
                "~/Assets/Images/Engine_Parts/" + name);
        }
    }
}