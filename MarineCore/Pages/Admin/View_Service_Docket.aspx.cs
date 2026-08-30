using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class View_Service_Docket : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string docketCode = Request.QueryString["docketID"];
                string serviceID = Request.QueryString["serviceID"];

                lblDebug.Text = "Received docketIDe: [" + Server.HtmlEncode(docketCode ?? "") + "] | Received serviceID: [" + Server.HtmlEncode(serviceID ?? "") + "]";
                if (string.IsNullOrWhiteSpace(docketCode) || string.IsNullOrWhiteSpace(serviceID))
                {
                    ShowDocketNotFound();
                    return;
                }

                LoadServiceDocket(docketCode.Trim(), serviceID.Trim());
            }
        }
        private void LoadServiceDocket(string docketCode, string serviceID)
        {
            try
            {
                lblDebug.Text = "Received docketID: [" + Server.HtmlEncode(docketCode) + "] | Received serviceID: [" + Server.HtmlEncode(serviceID) + "]";
                Controller serviceDocketController = new Controller();
                ServiceDocket docket = serviceDocketController.GetDocketByCodeAndServiceID(docketCode, serviceID);

                if (docket == null)
                {
                    lblDebug.Text += " | Controller returned: NULL";
                    ShowDocketNotFound();
                    return;
                }

                lblDebug.Text += " | Controller returned docket: [" + Server.HtmlEncode(docket.docketID) + "]";

                lblDocketCode.Text = Server.HtmlEncode(docket.docketID);
                lblServiceID.Text = Server.HtmlEncode(docket.serviceID);
                lblDateFinished.Text = docket.dateFinished.HasValue ? docket.dateFinished.Value.ToString("dd-MM-yyyy") : "-";
                lblServiceTypePerformed.Text = FormatText(docket.serviceTypePerformed);
                lblServicePrice.Text = docket.servicePrice.HasValue ? "R " + docket.servicePrice.Value.ToString("N2") : "No price recorded.";
                lblProblemSolved.Text = FormatText(docket.problemSolved);
                lblAdditionalProblems.Text = FormatText(docket.problemEncountered);

                pnlDocketDetails.Visible = true;
                pnlDocketNotFound.Visible = false;
            }
            catch (Exception ex)
            {
                lblDebug.Text = "Database/controller error: " + Server.HtmlEncode(ex.Message);
                pnlDocketDetails.Visible = false;
                pnlDocketNotFound.Visible = true;
            }
        }

        private string FormatText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return "No information recorded.";
            }

            return Server.HtmlEncode(text).Replace(Environment.NewLine, "<br />").Replace("\n", "<br />");
        }

        private void ShowDocketNotFound()
        {
            pnlDocketDetails.Visible = false;
            pnlDocketNotFound.Visible = true;
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            string serviceID = Request.QueryString["serviceID"];

            if (!string.IsNullOrWhiteSpace(serviceID))
            {
                Response.Redirect("Open_Service_Docket.aspx?serviceID=" + Server.UrlEncode(serviceID));
                return;
            }

            Response.Redirect("Open_Service_Docket.aspx");
        }
    }
}