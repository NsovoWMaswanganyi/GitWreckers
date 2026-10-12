using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Models
{
    /// <summary>
    /// Base page for every page that participates in the service workflow:
    /// Received → In Progress → Docket → Parts → Service Note → Completed → Collected.
    ///
    /// Provides:
    ///   - serviceController instance (shared)
    ///   - status constants
    ///   - status comparison helpers
    ///   - ShowWorkflowPopup for the standard #popupOverlay
    ///   - ToggleWorkflowForm for enabling/disabling a server-side panel
    ///   - FindContentControl for finding controls inside a master-page Content placeholder
    /// </summary>
    public class WorkflowPageBase : System.Web.UI.Page
    {
        protected readonly ServiceController serviceController =
            new ServiceController();


        protected const string StatusReceived = "Received";
        protected const string StatusInProgress = "In Progress";
        protected const string StatusAwaiting = "Awaiting parts";
        protected const string StatusCompleted = "Completed";
        protected const string StatusCollected = "Collected";


        protected bool IsReceived(string status)
        {
            return string.Equals(status, StatusReceived,
                StringComparison.OrdinalIgnoreCase);
        }

        protected bool IsInProgress(string status)
        {
            return string.Equals(status, StatusInProgress,
                StringComparison.OrdinalIgnoreCase);
        }

        protected bool IsAwaitingParts(string status)
        {
            return string.Equals(status, StatusAwaiting,
                StringComparison.OrdinalIgnoreCase);
        }

        protected bool IsCompleted(string status)
        {
            return string.Equals(status, StatusCompleted,
                StringComparison.OrdinalIgnoreCase);
        }

        protected bool IsCollected(string status)
        {
            return string.Equals(status, StatusCollected,
                StringComparison.OrdinalIgnoreCase);
        }

        protected bool IsFinalised(string status)
        {
            return IsCompleted(status) || IsCollected(status);
        }


        /// <summary>
        /// Writes the given message into lblMessage (searched recursively)
        /// and shows the standard #popupOverlay.
        /// Safe to call from Page_Load, from a button click, or from
        /// inside an UpdatePanel partial postback.
        /// </summary>
        protected void ShowWorkflowPopup(string message)
        {
            Label lbl = FindControlRecursive(this, "lblMessage") as Label;

            if (lbl != null)
            {
                lbl.Text = Server.HtmlEncode(message);
            }

            const string script =
                "var el=document.getElementById('popupOverlay');" +
                "if(el){el.style.display='flex';}";

            string key = "showWorkflowPopup_" + Guid.NewGuid().ToString("N");

            if (ScriptManager.GetCurrent(Page) != null)
            {
                ScriptManager.RegisterStartupScript(
                    this, GetType(), key, script, true);
            }
            else
            {
                ClientScript.RegisterStartupScript(
                    GetType(), key, script, true);
            }
        }

        /// <summary>
        /// Enables or disables a server-side Panel by its control ID.
        /// The panel is looked up recursively so it works even when the
        /// panel sits inside a ContentPlaceHolder.
        /// </summary>
        protected void ToggleWorkflowForm(string panelID, bool enabled)
        {
            Panel pnl = FindControlRecursive(this, panelID) as Panel;

            if (pnl != null)
            {
                pnl.Enabled = enabled;
            }
        }

        /// <summary>
        /// Recursively finds a control by its ID, searching through
        /// ContentPlaceHolders and other INamingContainers.
        /// </summary>
        protected Control FindControlRecursive(Control root, string id)
        {
            if (root == null) return null;

            if (root.ID == id) return root;

            foreach (Control child in root.Controls)
            {
                Control found = FindControlRecursive(child, id);

                if (found != null) return found;
            }

            return null;
        }

        /// <summary>
        /// Returns true if the service exists and its status is not
        /// Completed or Collected. Shows a popup and disables the panel
        /// if the service has already been finalised.
        /// </summary>
        protected bool GuardAgainstFinalisedService(
            string serviceID,
            string workflowPanelID)
        {
            string status = serviceController.GetServiceWorkflowStatus(serviceID);

            if (IsFinalised(status))
            {
                ToggleWorkflowForm(workflowPanelID, false);
                ShowWorkflowPopup(
                    "This service is already " + status +
                    " and cannot be changed further.");
                return true;
            }

            return false;
        }


        /// <summary>
        /// Returns true if the service is NOT In Progress.
        /// Shows the given "expected status" popup if so.
        /// </summary>
        protected bool GuardRequiresInProgress(
            string serviceID,
            string workflowPanelID,
            string messageIfNotInProgress)
        {
            string status = serviceController.GetServiceWorkflowStatus(serviceID);

            if (!IsInProgress(status))
            {
                ToggleWorkflowForm(workflowPanelID, false);
                ShowWorkflowPopup(messageIfNotInProgress);
                return true;
            }

            return false;
        }
        
    }
}