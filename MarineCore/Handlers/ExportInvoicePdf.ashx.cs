using MarineCore.DataAccess;
using MarineCore.Services;
using System;
using System.Data;
using System.Web;
using System.Web.SessionState;

namespace MarineCore.Handlers
{
    public class ExportInvoicePdf : IHttpHandler, IRequiresSessionState
    {
        public void ProcessRequest(HttpContext context)
        {
            string invoiceId = context.Request.QueryString["id"];
            if (string.IsNullOrEmpty(invoiceId))
            {
                context.Response.StatusCode = 400;
                return;
            }

            string[] exceptionOccur = new string[1];

            DataTable invoiceTable = InvoiceDataAccess.GetInvoiceDetails(invoiceId, exceptionOccur);

            if (invoiceTable == null || invoiceTable.Rows.Count == 0)
            {
                context.Response.StatusCode = 404;
                return;
            }

            DataTable servicesTable = InvoiceDataAccess.GetInvoiceServices(invoiceId, exceptionOccur);

            byte[] pdfBytes = ExportInvoiceRenderer.Render(
                invoiceTable.Rows[0],
                servicesTable);

            string fileName = "Invoice-" + invoiceId + ".pdf";

            context.Response.Clear();
            context.Response.ContentType = "application/pdf";
            context.Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
            context.Response.BinaryWrite(pdfBytes);
            context.Response.End();
        }

        public bool IsReusable => false;
    }
}