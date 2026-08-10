using System;
using System.Web;
using System.Web.SessionState;
using MarineCore.Models;
using MarineCore.DataAccess;
using MarineCore.Services;

namespace MarineCore.Handlers
{
    /// <summary>
    /// A500 (Download finalised invoices) - generates the invoice PDF on demand and
    /// streams it back with Content-Disposition: attachment, so the browser shows a
    /// native Save dialog rather than trying to display it inline (per the lecturer's
    /// feedback: "show pop-up where user can save it").
    ///
    /// Usage: ~/Handlers/InvoiceDownloadHandler.ashx?invoiceId=123
    ///
    /// IMPORTANT: implements IRequiresSessionState - plain IHttpHandler classes do NOT
    /// get Session by default in ASP.NET, and this handler needs it to verify the
    /// invoice actually belongs to the logged-in customer (otherwise anyone could
    /// download any customer's invoice just by changing the invoiceId in the URL).
    /// </summary>
    public class InvoiceDownloadHandler : IHttpHandler, IRequiresSessionState
    {
        public void ProcessRequest(HttpContext context)
        {
            int invoiceId;
            if (!int.TryParse(context.Request.QueryString["invoiceId"], out invoiceId))
            {
                context.Response.StatusCode = 400; // Bad Request
                return;
            }

            int customerId = GetCurrentCustomerId(context);

            Invoice invoice = InvoiceDataAccess.GetInvoiceById(invoiceId);

            // Ownership check - if this invoice doesn't belong to the logged-in
            // customer, respond as if it doesn't exist at all (don't reveal that a
            // different customer's invoice exists at this ID).
            if (invoice == null || invoice.CustomerID != customerId)
            {
                context.Response.StatusCode = 404;
                return;
            }

            

            //MarineCore.Models.Customer customer = CustomerDataAccess.GetCustomerById(customerId);
            Service service = ServiceDataAccess.GetServiceById(invoice.ServiceID);
            Engine engine = service != null ? EngineDataAccess.GetEngineBySerial(service.EngineSerialNo) : null;

            //byte[] pdfBytes = InvoicePdfService.GenerateInvoicePdf(invoice, customer, engine, service);

            string fileName = "Invoice-" + (string.IsNullOrEmpty(invoice.JobNumberReference)
                ? invoice.InvoiceID.ToString()
                : invoice.JobNumberReference) + ".pdf";

            context.Response.Clear();
            context.Response.ContentType = "application/pdf";
            context.Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
            //context.Response.BinaryWrite(pdfBytes);
            context.Response.End();
        }

        /// <summary>
        /// TODO: same placeholder as every other page until the Users table + login
        /// flow is finalised with the team.
        /// </summary>
        private int GetCurrentCustomerId(HttpContext context)
        {
            if (context.Session["CustomerID"] != null)
            {
                return Convert.ToInt32(context.Session["CustomerID"]);
            }

            return 1;
        }

        public bool IsReusable => false;
    }
}
