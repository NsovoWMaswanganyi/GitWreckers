using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class View_Service_Note : System.Web.UI.Page
    {
        private readonly ServiceController controller = new ServiceController();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string noteCode = Request.QueryString["noteCode"];
                string serviceID = Request.QueryString["serviceID"];

                if (string.IsNullOrWhiteSpace(noteCode) ||
                    string.IsNullOrWhiteSpace(serviceID))
                {
                    ShowNoteNotFound();
                    return;
                }

                LoadServiceNote(noteCode.Trim(), serviceID.Trim());
            }
        }

        private void LoadServiceNote(string noteCode, string serviceID)
        {
            ServiceNote serviceNote =controller.GetServiceNoteByCodeAndServiceID(noteCode,serviceID);

            if (serviceNote == null)
            {
                ShowNoteNotFound();
                return;
            }

            lblNoteCode.Text = Server.HtmlEncode(serviceNote.noteCode);
            lblServiceID.Text = Server.HtmlEncode(serviceNote.serviceID);

            lblServiceDate.Text =
                serviceNote.serviceDate == DateTime.MinValue
                    ? "-"
                    : serviceNote.serviceDate.ToString("dd-MM-yyyy");

            lblGuideline.Text = FormatText(serviceNote.guideline);
            lblObservations.Text = FormatText(serviceNote.observations);
            lblWorkPerformed.Text = FormatText(serviceNote.workPerformed);

            pnlServiceNote.Visible = true;
            pnlNoteNotFound.Visible = false;
        }

        private string FormatText(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "No information recorded.";
            }

            return Server.HtmlEncode(value)
                .Replace(Environment.NewLine, "<br />")
                .Replace("\n", "<br />");
        }

        private void ShowNoteNotFound()
        {
            pnlServiceNote.Visible = false;
            pnlNoteNotFound.Visible = true;
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("Capture_Notes.aspx");
        }
    }
}
