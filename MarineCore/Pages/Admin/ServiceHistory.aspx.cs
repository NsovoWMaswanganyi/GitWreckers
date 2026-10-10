using MarineCore.DataAccess;
using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class ServiceHistory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                
                string serialNo = Request.QueryString["serialNo"];

                if (!string.IsNullOrEmpty(serialNo))
                {
                    // Reached via the "View Service Status" button on A300 - go
                    // straight to that engine's status, skipping the list.
                    ShowServiceStatus(serialNo);
                }
                
            }
        }

        /*
        private void ShowServiceStatus(string engineSerialNo)
        {
            Engine engine = EngineDataAccess.GetEngineBySerial(engineSerialNo);

            Service service = ServiceDataAccess.GetLatestServiceForEngine(engineSerialNo);

            litModel.Text = engine.ModelNo;
            litSerialNo.Text = engine.EngineSerialNo;

            if (service == null)
            {
                litServiceType.Text = "-";
                litReason.Text = "-";
                litDateReceived.Text = "-";
                litEstCompletion.Text = "-";
                litLastUpdated.Text = "-";
                lblStatusBadge.Text = "No service on record";
                lblStatusBadge.CssClass = "badge fs-6 px-3 py-2 bg-secondary";
            }
            else
            {
                litServiceType.Text = service.TypeOfService;
                litReason.Text = service.ReasonForService;
                litDateReceived.Text = service.DateReceived.ToString("dd MMM yyyy");
                litEstCompletion.Text = service.EstimatedCompletionDate.HasValue
                    ? service.EstimatedCompletionDate.Value.ToString("dd MMM yyyy")
                    : "To be confirmed";
                litLastUpdated.Text = service.DateLastUpdated.HasValue
                    ? service.DateLastUpdated.Value.ToString("dd MMM yyyy, HH:mm")
                    : "-";
                lblStatusBadge.Text = service.ServiceStatus;
                lblStatusBadge.CssClass = "badge fs-6 px-3 py-2 " + GetStatusBadgeClass(service.ServiceStatus);
            }

            //pnlList.Visible = false;
            pnlDetails.Visible = true;
        }*/


        private void ShowServiceStatus(string engineSerialNo)
        {
            Engine engine = EngineDataAccess.GetEngineBySerial(engineSerialNo);

            if (engine == null)
            {
                pnlDetails.Visible = false;
                return;
            }

            // Get all services for this engine
            List<Service> services =
                ServiceDataAccess.GetAllServicesForEngine(engineSerialNo);

            // Display engine details
            litModel.Text = Server.HtmlEncode(engine.ModelNo);
            litSerialNo.Text = Server.HtmlEncode(engine.EngineSerialNo);

            // Bind all services to the GridView
            gvServiceHistory.DataSource = services;
            gvServiceHistory.DataBind();

            // Display the latest service status in the badge
            if (services.Count == 0)
            {
                lblStatusBadge.Text = "No service on record";
                lblStatusBadge.CssClass =
                    "badge fs-6 px-3 py-2 bg-secondary";
            }
            else
            {
                Service latestService = services[0];

                lblStatusBadge.Text =
                    Server.HtmlEncode(latestService.ServiceStatus);

                lblStatusBadge.CssClass =
                    "badge fs-6 px-3 py-2 " +
                    GetStatusBadgeClass(latestService.ServiceStatus);
            }

            pnlDetails.Visible = true;
        }

        protected string GetStatusBadgeClass(string status)
        {
            switch (status)
            {
                case "Received": return "bg-secondary";
                case "In Progress": return "bg-primary";
                case "Awaiting parts": return "bg-warning text-dark";
                case "Completed": return "bg-success";
                case "Collected": return "bg-dark";
                default: return "bg-secondary";
            }
        }
    }
}