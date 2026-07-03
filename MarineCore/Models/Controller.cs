using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Models
{
    public class Controller
    {            
       private readonly string  cs = ConfigurationManager.ConnectionStrings["MarineCoreDBConnectionString"].ConnectionString;

        public int Open_service_docket(string serviceID, string addProblem, string start_date, string solveProblem, string dFinished, int total_hours)
        {
            string sqlCommand = "INSERT into [ServiceDocket] VALUES (@problemEncountered, @serviceID, @startDate, @probSolvable, @endDate, @totalTime)";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@serviceID", serviceID);
                command.Parameters.AddWithValue("@problemEncountered", addProblem);
                command.Parameters.AddWithValue("@startDate", start_date);
                command.Parameters.AddWithValue("@probSolvable", solveProblem);
                command.Parameters.AddWithValue("@endDate", dFinished);
                command.Parameters.AddWithValue("@totalTime", total_hours);
                connection.Open();
                int code = command.ExecuteNonQuery();
                connection.Close();
                if (code == 1)
                    return 1;  
                else
                    return -1;  

            }
        }
        public int Update_service_request(string serviceID, string dateUpdated, string time_update, string service_status,string exception)
        {
            string sqlCommand = "UPDATE Service SET dateLastUpdated=@updateDate, serviceStatus=@serviceStatus WHERE serviceID=@serviceID";
            //Update the sqlCommand
            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@serviceID", serviceID);
                command.Parameters.AddWithValue("@updateDate", dateUpdated + " " + time_update);
                command.Parameters.AddWithValue("@serviceStatus", service_status);
                if (service_status == "Completed")
                {
                    try
                    {
                        connection.Open();
                        int code = command.ExecuteNonQuery();
                        connection.Close();
                        if (code == 1)
                            return 1;
                        else
                            return -1;


                    }
                    catch (SqlException ex)
                    {
                        exception = ex.Message;
                        return -2;

                    }
                }
                else
                {
                    try
                    {
                        connection.Open();
                        int code = command.ExecuteNonQuery();
                        connection.Close();
                        if (code == 1)
                            return 2;
                        else
                            return -1;

                    }
                    catch (SqlException ex)
                    {
                        exception = ex.Message;
                        return -2;

                    }
                }


            }
        }
    }
}