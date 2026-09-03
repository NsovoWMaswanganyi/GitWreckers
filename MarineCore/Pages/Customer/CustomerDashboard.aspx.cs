using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MarineCore.DataAccess;
using MarineCore.Models;

namespace MarineCore.Pages.Customer
{
    public partial class CustomerDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboard();
            }
        }

        private void LoadDashboard()
        {
            int customerId = GetCurrentCustomerId();
            CustomerDataAccess customerDataAccess = new CustomerDataAccess();
            MarineCore.Models.Customer customer = customerDataAccess.GetCustomerById(customerId);
            List<Engine> engines = EngineDataAccess.GetEnginesByCustomer(customerId);
            List<ActiveServiceListItem> activeServices = ServiceDataAccess.GetActiveServicesByCustomer(customerId)
                .Where(service => !string.Equals(service.ServiceStatus, "Completed", StringComparison.OrdinalIgnoreCase))
                .ToList();
            List<Invoice> outstandingInvoices = InvoiceDataAccess.GetOutstandingInvoicesByCustomer(customerId);

            lnkRegisterEngine.NavigateUrl = ResolveUrl("~/Pages/Customer/RegisterEngine.aspx");
            pnlInactiveNotice.Visible = customer != null && customer.IsInactive;
            litCustomerName.Text = customer == null
                ? "there"
                : Server.HtmlEncode(customer.CustomerFname);
            lblTotalEngines.Text = engines.Count.ToString();
            lblActiveJobs.Text = activeServices.Count.ToString();
            lblNumOutstandingInvoices.Text = outstandingInvoices.Count.ToString();
            lblTotalOutstanding.Text = "R" + outstandingInvoices.Sum(invoice => invoice.TotalAmount).ToString("N2");

            rptActiveServices.DataSource = activeServices;
            rptActiveServices.DataBind();
            pnlNoActiveServices.Visible = activeServices.Count == 0;

            BindLatestCompletedService(customerId);
        }

        private void BindLatestCompletedService(int customerId)
        {
            CompletedServiceListItem service = ServiceDataAccess.GetLatestCompletedServiceByCustomer(customerId);
            bool hasCompletedService = service != null;

            pnlLastService.Visible = hasCompletedService;
            pnlNoLastService.Visible = !hasCompletedService;
            if (!hasCompletedService)
            {
                return;
            }

            lblEngineName.Text = Server.HtmlEncode(service.ModelNo);
            lblEngineSerial.Text = Server.HtmlEncode(service.EngineSerialNo);
            lblServiceStatus.Text = Server.HtmlEncode(service.ServiceStatus);
            lblDateServiced.Text = service.CompletionDate.ToString("dd MMM yyyy");
            pnlLastServiceImage.Visible = service.HasPicture;
            pnlLastServiceFallback.Visible = !service.HasPicture;
            imgLastServiced.Visible = service.HasPicture;
            if (service.HasPicture)
            {
                imgLastServiced.ImageUrl = "~/Handlers/ImageHandler.ashx?entity=engine&id=" +
                    Server.UrlEncode(service.EngineSerialNo);
            }
        }

        protected string GetDashboardStatusClass(string serviceStatus)
        {
            string normalizedStatus = serviceStatus ?? string.Empty;
            if (normalizedStatus.Equals("Awaiting parts", StringComparison.OrdinalIgnoreCase)) return "dashboard-status dashboard-status--waiting";
            if (normalizedStatus.Equals("Received", StringComparison.OrdinalIgnoreCase)) return "dashboard-status dashboard-status--received";
            return "dashboard-status dashboard-status--progress";
        }

        private int GetCurrentCustomerId()
        {
            int customerId;
            if (Session["CustomerID"] != null &&
                int.TryParse(Session["CustomerID"].ToString(), out customerId))
            {
                return customerId;
            }

            Response.Redirect("~/Pages/Authentication/Login.aspx");
            return 0;
        }
    }
}
