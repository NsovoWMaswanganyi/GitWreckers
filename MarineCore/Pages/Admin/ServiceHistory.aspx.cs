using MarineCore.DataAccess;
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
                string serviceId = Request.QueryString["serviceID"];
                if (!string.IsNullOrEmpty(serviceId))
                {
                    //LoadServiceNotes(serviceId);
                    //LoadPartsUsed(serviceId);
                }
            }
        }

        /*private void LoadServiceNotes(string serviceId)
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["MarineDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT guideline, observations, workPerformed
              FROM ServiceNote
              WHERE serviceID = @serviceID", conn);

                cmd.Parameters.AddWithValue("@serviceID", serviceId);

                conn.Open();

                gvServiceNotes.DataSource = cmd.ExecuteReader();
                gvServiceNotes.DataBind();
            }
        }

        private void LoadPartsUsed(string serviceId)
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["MarineDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT pu.partID, pu.quantityUsed
              FROM PartUsed pu
              INNER JOIN ServiceDocket sd 
                  ON pu.docketID = sd.docketID
              WHERE sd.serviceID = @serviceID", conn);

                cmd.Parameters.AddWithValue("@serviceID", serviceId);

                conn.Open();

                gvPartsUsed.DataSource = cmd.ExecuteReader();
                gvPartsUsed.DataBind();
            }
        }*/

    }
}