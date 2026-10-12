using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MarineCore.DataAccess;

namespace MarineCore.Handlers
{
    public class ImageHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            string entity = context.Request.QueryString["entity"];
            string id = context.Request.QueryString["id"];

            if (string.IsNullOrEmpty(entity) || string.IsNullOrEmpty(id))
            {
                context.Response.StatusCode = 400; // Bad Request
                return;
            }

            byte[] imageBytes = null;

            switch (entity.ToLowerInvariant())
            {
                case "engine":
                    imageBytes = EngineDataAccess.GetEnginePictureBytes(id);
                    break;

                case "part":
                    if (!int.TryParse(id, out int partId))
                    {
                        context.Response.StatusCode = 400;
                        return;
                    }

                    imageBytes = PartDataAccess.GetPartPictureBytes(partId);
                    break;

                default:
                    context.Response.StatusCode = 400;
                    return;
            }

            // If there is no image in the database, fall back to the shared placeholder.
            if (imageBytes == null || imageBytes.Length == 0)
            {
                string placeholderPath = context.Server.MapPath("~/Assets/Images/Engine_Parts/no-image.png");

                if (System.IO.File.Exists(placeholderPath))
                {
                    imageBytes = System.IO.File.ReadAllBytes(placeholderPath);
                }
                else
                {
                    context.Response.StatusCode = 404;
                    return;
                }
            }

            context.Response.ContentType = DetectImageContentType(imageBytes);
            context.Response.BinaryWrite(imageBytes);
        }

        private static string DetectImageContentType(byte[] data)
        {
            if (data.Length >= 8 &&
                data[0] == 0x89 && data[1] == 0x50 && data[2] == 0x4E && data[3] == 0x47)
            {
                return "image/png";
            }

            if (data.Length >= 3 &&
                data[0] == 0xFF && data[1] == 0xD8 && data[2] == 0xFF)
            {
                return "image/jpeg";
            }

            if (data.Length >= 3 &&
                data[0] == 0x47 && data[1] == 0x49 && data[2] == 0x46)
            {
                return "image/gif";
            }

            return "application/octet-stream";
        }

        public bool IsReusable => false;
    }
}
