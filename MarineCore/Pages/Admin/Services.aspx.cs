using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Pages.Admin
{
    public partial class Services : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            /*using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT YourBlobColumn FROM YourTable WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", 1);

                conn.Open();
                byte[] imageBytes = (byte[])cmd.ExecuteScalar();

                // Save to disk or use as a memory stream
                System.IO.File.WriteAllBytes(@"C:\Images\decoded_image.jpg", imageBytes);
            }*/
        }

       
    }
}