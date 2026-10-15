using MarineCore.DataAccess;
using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Customer
{
    public partial class ViewServiceStatus : System.Web.UI.Page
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
                else
                {
                    // Reached directly (e.g. via nav menu) - show the list of
                    // engines currently being serviced first.
                    LoadActiveServicesList();
                }
            }
        }

        /// <summary>
        /// Basic Success Scenario step 1: system displays the engines currently
        /// being serviced (i.e. not yet collected).
        /// </summary>
        private void LoadActiveServicesList()
        {
            int customerId = GetCurrentCustomerId();

            var services = ServiceDataAccess.GetActiveServicesByCustomer(customerId);

            if (services == null || services.Count == 0)
            {
                pnlEmptyState.Visible = true;
                rptServices.Visible = false;
            }
            else
            {
                pnlEmptyState.Visible = false;
                rptServices.Visible = true;
                rptServices.DataSource = services;
                rptServices.DataBind();
            }

            pnlList.Visible = true;
            pnlDetails.Visible = false;
        }

        /// <summary>
        /// Handles the "View Status" click on a specific engine card in the list.
        /// </summary>
        protected void rptServices_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ViewStatus")
            {
                string serialNo = e.CommandArgument.ToString();
                ShowServiceStatus(serialNo);
            }
        }

        /// <summary>
        /// Basic Success Scenario steps 2-4: the system shows the service status and
        /// other engine details for the selected engine.
        /// </summary>
        private void ShowServiceStatus(string engineSerialNo)
        {
            Engine engine = EngineDataAccess.GetEngineBySerial(engineSerialNo);

            if (engine == null || engine.CustomerID != GetCurrentCustomerId())
            {
                // Unknown/invalid serial number - fall back to the list rather than
                // showing a broken page.
                LoadActiveServicesList();
                return;
            }

            Service service = ServiceDataAccess.GetLatestServiceForEngine(engineSerialNo);

            litModel.Text = engine.ModelNo;
            litSerialNo.Text = engine.EngineSerialNo;

            if (service == null)
            {
                //litServiceType.Text = "-";
                litReason.Text = "-";
                litDateReceived.Text = "-";
                litEstCompletion.Text = "-";
                litLastUpdated.Text = "-";
                lblStatusBadge.Text = "No service on record";
                lblStatusBadge.CssClass = "badge fs-6 px-3 py-2 bg-secondary";
            }
            else
            {
                //litServiceType.Text = service.TypeOfService;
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

            pnlList.Visible = false;
            pnlDetails.Visible = true;
        }

        protected void btnBackToList_Click(object sender, EventArgs e)
        {
            // If the customer arrived here directly from A300 (with a serialNo in the
            // querystring), send them back to the engines page - there's no "list"
            // state to return to on this page in that case.
            if (!string.IsNullOrEmpty(Request.QueryString["serialNo"]))
            {
                Response.Redirect("ViewEngines.aspx");
            }
            else
            {
                LoadActiveServicesList();
            }
        }

        /// <summary>
        /// Maps a serviceStatus value to a Bootstrap badge colour class.
        /// Status values assumed per the initial UI mockup dropdown (page 54):
        /// Received, In Progress, Awaiting parts, Completed, Collected.
        /// Update this if your team's actual status strings differ.
        /// </summary>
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
