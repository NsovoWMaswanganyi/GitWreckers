using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MarineCore.DataAccess;

namespace MarineCore.Handlers
{
    /// <summary>
    /// Streams a picture stored as varbinary(MAX) back to the browser as a real image
    /// response, so it can be used directly as an &lt;img src="..."&gt; or
    /// asp:Image ImageUrl.
    ///
    /// Usage: ~/Handlers/ImageHandler.ashx?entity=engine&amp;id=PJ12345U123456P
    ///
    /// Supported entity values:
    ///   engine - looks up Engine.pictureOfEngine via EngineDataAccess
    ///   part   - looks up Part.pictureOfPart via PartDataAccess
    /// </summary>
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

            if (imageBytes == null || imageBytes.Length == 0)
            {
                context.Response.StatusCode = 404;
                return;
            }

            context.Response.ContentType = DetectImageContentType(imageBytes);
            context.Response.BinaryWrite(imageBytes);
        }

        /// <summary>
        /// Sniffs the first few bytes to work out the image format, since the database
        /// only stores raw bytes with no accompanying MIME type column. Confirmed via
        /// SSMS that current engine pictures start with 0x89504E47 (the PNG signature),
        /// but this checks for JPEG/GIF too in case that ever changes.
        /// </summary>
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

            // Fallback - browsers often still render this correctly by sniffing content
            return "application/octet-stream";
        }

        public bool IsReusable => false;
    }
}
