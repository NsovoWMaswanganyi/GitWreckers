using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MarineCore.Models
{
    public class Controller
    {            
        private readonly static string  cs = ConfigurationManager.ConnectionStrings["MarineCoreDBConnectionString"].ConnectionString;
        private readonly static SqlConnection connection = new SqlConnection(cs);

        public int MarineCore_Login(string username, string password)
        {

            string sqlCommand = "SELECT * FROM [Users] WHERE [Username] = @name AND [UserPassword] = @password";
            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@name", username);
                //string hashedPassword = FormsAuthentication.HashPasswordForStoringInConfigFile(password, "SHA1");
                //Hashing is for final product, but for now the passwords in the DB are not hashed so it is like this
                command.Parameters.AddWithValue("@password", password);
                SqlDataAdapter dataAdapter = new SqlDataAdapter();
                dataAdapter.SelectCommand = command;
                DataSet users = new DataSet();
                dataAdapter.Fill(users);
                if (users.Tables[0].Rows.Count > 0)
                {
                    return 1;
                }
                else return -1;    
            }         
            
        }
        public int Open_service_docket(string serviceID, string addProblem, string start_date, string solveProblem, string dFinished, int total_hours)
        {
            string sqlCommand = "INSERT into [ServiceDocket] VALUES (@problemEncountered, @serviceID, @startDate, @probSolvable, @endDate, @totalTime)";

            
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
        public int Update_service_request(string serviceID, string dateUpdated, string time_update, string service_status,string[] exception)
        {
            string sqlCommand = "UPDATE Service SET dateLastUpdated=@updateDate, serviceStatus=@serviceStatus WHERE serviceID=@serviceID";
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
                        exception[0] = ex.Message;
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
                        
                        exception[0] = ex.Message;
                        return -2;

                    }
                }


            }
        }
        public string[] NotificationDetails(string serviceID)
        {
            string[] values = new string[3];
            //testing values
            values[0] = "reader[workPerformed].ToString()";
            values[1] = "reader[jobNumberReference].ToString()";
            values[2] = "reader[totalAmount].ToString()";
            /*string sqlCommand = "SELECT ServiceNote.workPerformed, Invoice.jobNumberReference, Invoice.totalAmount FROM ServiceNote INNER JOIN Service ON ServiceNote.serviceID=Service.serviceID INNER JOIN Invoice ON Service.serviceID=Invoice.invoiceID"; //finish the query


            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        values[0] = reader["workPerformed"].ToString();
                        values[1]= reader["jobNumberReference"].ToString();
                        values[2]= reader["totalAmount"].ToString();
                        
                    }
                }
                

            }*/
            return values;
            
        }
        public int Capture_Service_Note(string serviceID, string serviceNoteDate, string observations,string guidelines, string workPerformed, string[] exceptionOccur)
        {
            string sqlCommand = "INSERT into [ServiceNote] VALUES (@guidelines, @observations, @serviceNoteDate, @workPerformed, @serviceID)";


            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@serviceID", serviceID);
                command.Parameters.AddWithValue("@serviceNoteDate", serviceNoteDate);
                command.Parameters.AddWithValue("@observations", observations);
                command.Parameters.AddWithValue("@guidelines", guidelines);
                command.Parameters.AddWithValue("@workPerformed", workPerformed);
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
                    exceptionOccur[0] = ex.Message;
                    return -2;

                }

            }
        }

        /*CAPTURE PAYMENT ---Aziswa*/
        public int Capture_Payment(string invoiceId, string method, string amount, string paymentDate, string status, string[] exceptionOccur)
        {
            string sqlCommand = @"INSERT INTO [Payment] (invoiceID, method, amount, date, status) 
                           VALUES (@invoiceID, @method, @amount, @date, @status)";

            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@invoiceID", invoiceId);
                command.Parameters.AddWithValue("@method", method);
                command.Parameters.AddWithValue("@amount", amount);
                command.Parameters.AddWithValue("@date", paymentDate);
                command.Parameters.AddWithValue("@status", status);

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
                    exceptionOccur[0] = ex.Message;
                    return -2;  
                }
            }
        }

        public int CheckInvoiceExists(string invoiceId, string[] exceptionOccur)
        {
            string sqlCommand = "SELECT COUNT(*) FROM [Invoice] WHERE invoiceID = @invoiceID";

            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@invoiceID", invoiceId);

                try
                {
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    connection.Close();

                    if (count > 0)
                        return 1;   
                    else
                        return -1;  
                }
                catch (SqlException ex)
                {
                    exceptionOccur[0] = ex.Message;
                    return -2;      
                }
            }
        }

        public int UpdateInvoicePaymentStatus(string invoiceId, string status, string[] exceptionOccur)
        {
            string sqlCommand = "UPDATE [Invoice] SET isPaid = @status WHERE invoiceID = @invoiceID";

            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@status", status);
                command.Parameters.AddWithValue("@invoiceID", invoiceId);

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
                    exceptionOccur[0] = ex.Message;
                    return -2;     
                }
            }
        }
    }
}