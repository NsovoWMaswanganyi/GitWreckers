using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace MarineCore.Models
{
    public class Controller
    {            
        private readonly static string  cs = ConfigurationManager.ConnectionStrings["MarineCoreDB"].ConnectionString;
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
        public int MariceCore_SignUp(string fName, string lName, string email, string contact, string address, string password,string[] exceptionOccur)
        {
            string sqlCommand = "INSERT into [Customer] VALUES (@firstName, @lastName, @email, @cellNumber, @address)";
            int execute_Result = MarineCore_Register(email, password,exceptionOccur);
            if (execute_Result == 1)
            {
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.AddWithValue("@firstName", fName);
                    command.Parameters.AddWithValue("@lastName", lName);
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@cellNumber", contact);
                    command.Parameters.AddWithValue("@address", address);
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
            else
            {
                return -2;
            }

                
        }
        private int MarineCore_Register(string email, string password, string[] exceptionOccur)
        {
            string sqlCommand = "INSERT into [Users] (Username, UserPassword) VALUES (@email, @password)";


            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@email", email);
                command.Parameters.AddWithValue("@password", password);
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
            //values[0] = "reader[workPerformed].ToString()";
            //values[1] = "reader[jobNumberReference].ToString()";
            //values[2] = "reader[totalAmount].ToString()";
            string sqlCommand = "SELECT ServiceNote.workPerformed, Invoice.jobNumberReference, Invoice.totalAmount FROM ServiceNote INNER JOIN Service ON ServiceNote.serviceID=Service.serviceID INNER JOIN Invoice ON Service.serviceID=Invoice.serviceID"; 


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
                

            }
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
        public void LinkDataList(DataList DataList_engine_parts, string[] exception_occur)
        {
            string sqlCommand = "SELECT * FROM Part";

            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    using (SqlDataAdapter dataAdapter = new SqlDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();

                        try
                        {
                            connection.Open();
                            dataAdapter.Fill(dataTable);
                            DataList_engine_parts.DataSource = dataTable;
                            DataList_engine_parts.DataBind();
                            connection.Close();
                    }
                        catch (Exception ex)
                        {
                            exception_occur[0] =ex.Message;
                        }
                    }
                }
            
        }
        /*public void DocketID_Link(DropDownList ddlDocketID, string filterCriteria)
        {
            string query = "SELECT docketID FROM ServiceDocket WHERE serviceID = @FilterText";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                // Safely inject the textbox filter string to completely prevent SQL Injection attacks
                command.Parameters.AddWithValue("@FilterText", filterCriteria);

                using (SqlDataAdapter data_adapter = new SqlDataAdapter(command))
                {
                    DataTable data_table = new DataTable();
                    try
                    {
                        connection.Open();
                        data_adapter.Fill(data_table);

                        // 6. Bind the isolated filtered data table to this row's unique dropdown control
                        ddlDocketID.DataSource = data_table;
                        ddlDocketID.DataTextField = "docketID"; // Text visible to user
                        //ddlDocketID.DataValueField = "IdColumn";    // Unique underlying ID key
                        ddlDocketID.DataBind();

                        // 7. Add a friendly default selector top-index value
                        ddlDocketID.Items.Insert(0, new ListItem("-- Select an Option --", ""));
                    }
                    catch (Exception ex)
                    {
                        // Log or render tracking runtime syntax issues safely
                        ddlDocketID.Items.Insert(0, new ListItem("Error loading options...", ""));
                    }
                }
            }
        }*/
        public int Record_Used_Parts(string partID,string docketID,string quantity, string[] exceptionOccur)
        {
            string[] outcome_of_Quantity = Quantity_CheckDB(partID,quantity).Split(',');
            if (outcome_of_Quantity[0] != "false")
            {
                if (Decrease_Part_QuantityAtHand(partID, outcome_of_Quantity[1]))
                {
                    string sqlCommand = "INSERT into [PartUsed] VALUES (@partID, @docketID, @quantity)";
                    using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                    {
                        command.Parameters.AddWithValue("@partID", partID);
                        command.Parameters.AddWithValue("@docketID", docketID);
                        command.Parameters.AddWithValue("@quantity", quantity);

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
                else return -1;
                 
                

            }
            else
            {
                if (outcome_of_Quantity[1] == "1")
                    return 2;
                else if (outcome_of_Quantity[1] == "0")
                    return -1;
                else
                {
                    exceptionOccur[0] = outcome_of_Quantity[1];
                    return -2;
                }
            }
                

            
        }
        private string Quantity_CheckDB(string partID,string quantity)
        {
            int databaseValue = 0;
            int newQuantity = 0;
            string query = "SELECT quantityInHand FROM Part WHERE partID =" + partID;

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    connection.Close();
                    if (result != null && result != DBNull.Value)
                    {
                        databaseValue = Convert.ToInt32(result);
                        newQuantity = Convert.ToInt32(quantity);
                        if (newQuantity < databaseValue && newQuantity > 0)
                        {
                            int value = databaseValue - newQuantity;
                            return "true," + value;
                        }
                        else if (newQuantity > databaseValue) return "false,1";

                    }
                    return "false,0";
                }
                catch (Exception ex)
                {
                    // Handle database exceptions/log errors here
                    return "false,"+ex.Message;
                }
            }
        }
        private bool Decrease_Part_QuantityAtHand(string partID, string newQuantity)
        {
            string sqlCommand = "UPDATE Part SET quantityInHand = @NewQuantity WHERE partID = @partID";

            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@NewQuantity", newQuantity);
                command.Parameters.AddWithValue("@partID",partID);
                try { 
                    connection.Open();
                    command.ExecuteNonQuery();
                    connection.Close();
                    return true;
                }catch(Exception ex)
                {
                    return false;
                }
                
            }

        }

        public void LoadServices(string serviceID, Repeater rptCategories)
        {

            //string sql = "SELECT * FROM ServiceDocket INNER JOIN Service ON Service.serviceID=ServiceDocket.serviceID WHERE serviceID=@serviceID";
            string sql = "SELECT servicePrice,serviceTypePerformed,problemSolved, problemEncountered FROM ServiceDocket WHERE serviceID=@serviceID";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@serviceID", serviceID);

                SqlDataAdapter data_adapter = new SqlDataAdapter(command);

                DataTable data_table = new DataTable();

                data_adapter.Fill(data_table);

                rptCategories.DataSource = data_table;

                rptCategories.DataBind();

            }
            //CalculateTotals(invoiceId);

        }
        public string[] Invoice_Info_Query(string[] invoiceDetails,string serviceID)
        {
            string sqlCommand = "SELECT * FROM Customer INNER JOIN Engine ON Customer.customerID=Engine.customerID INNER JOIN Invoice ON Customer.customerID=Invoice.customerID WHERE Invoice.serviceID=@serviceID";
            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@serviceID", serviceID);
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    
                    while (reader.Read())
                    {
                        //invoice
                        invoiceDetails[0] = reader["invoiceID"].ToString();
                        invoiceDetails[1] = reader["workshopName"].ToString();
                        invoiceDetails[2] = reader["invoiceDate"].ToString();
                        invoiceDetails[3] = reader["subTotal"].ToString();
                        invoiceDetails[4] = reader["TotalAmount"].ToString();
                        invoiceDetails[5] = reader["isPayed"].ToString();
                        invoiceDetails[10] = reader["VAT"].ToString();
                        //customer
                        invoiceDetails[6] = reader["customerFname"].ToString()+" "+reader["customerLname"].ToString();
                        invoiceDetails[7] = reader["physicalAddress"].ToString();
                        //Engine
                        invoiceDetails[8] = reader["modelNo"].ToString();
                        invoiceDetails[9] = reader["fuelType"].ToString();

                    }
                    connection.Close();
                }


            }
            return invoiceDetails;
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