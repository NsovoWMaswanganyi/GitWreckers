using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace MarineCore.Models
{
    public class Controller
    {
        private readonly static string cs = ConfigurationManager.ConnectionStrings["MarineCoreDB"].ConnectionString;
        private readonly static SqlConnection connection = new SqlConnection(cs);

     
        

        public int Update_service_request(string serviceID, string dateUpdated, string time_update, string service_status, string[] exception)
        {
            string sqlCommand = "UPDATE Service SET dateLastUpdated=@updateDate, serviceStatus=@serviceStatus WHERE serviceID=@serviceID";
            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@serviceID", serviceID);
                command.Parameters.AddWithValue("@updateDate", dateUpdated + " " + time_update);
                if (service_status == "Collectedd")
                    command.Parameters.AddWithValue("@serviceStatus", "Collected");
                else command.Parameters.AddWithValue("@serviceStatus", service_status);

                if (service_status == "Completed" || service_status == "Collected")
                {
                    try
                    {
                        if (connection.State == System.Data.ConnectionState.Closed)
                        {
                            connection.Open();
                        }
                        int code = command.ExecuteNonQuery();
                        if (connection.State == System.Data.ConnectionState.Open)
                        {
                            connection.Close();
                        }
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
                        if (connection.State == System.Data.ConnectionState.Closed)
                        {
                            connection.Open();
                        }
                        int code = command.ExecuteNonQuery();
                        if (connection.State == System.Data.ConnectionState.Open)
                        {
                            connection.Close();
                        }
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

       
       
        


        // =====================================
        // INVOICE GENERATION
        // =====================================
        public int Invoice_Generation(string serviceID, string jobRefNum, string invoiceDate, string[] exceptionOccur)
        {
            string[] InvoiceValues = InvoiceGenerateInfo(serviceID);
            if (InvoiceValues[0] == "-1") //if the customer ID was not found
                return -1;
            else if (InvoiceValues[0] == "-11")//this is an exception
                return -2;
            else//if customerID was found
            {
                string sqlCommand = "INSERT INTO [Invoice] (workshopName, jobNumberReference, invoiceDate, subTotal, isPayed, VAT, totalAmount, customerID, serviceID)  VALUES ('MarineCore Auto Workshop', @jobRefNum, @date, @subTotal, 0, @VAT , @total, @customerID, @serviceID)";


                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {

                    double subTotal = double.Parse(InvoiceValues[1]) + double.Parse(InvoiceValues[2]);
                    double vat = subTotal * 0.15;
                    double total = subTotal + vat;
                    command.Parameters.AddWithValue("@jobRefNum", "MCW-2026-" + jobRefNum);
                    command.Parameters.AddWithValue("@date", invoiceDate);
                    command.Parameters.AddWithValue("@customerID", InvoiceValues[0]);
                    command.Parameters.AddWithValue("@subTotal", subTotal);
                    command.Parameters.AddWithValue("@serviceID", serviceID);
                    command.Parameters.AddWithValue("@total", total);
                    command.Parameters.AddWithValue("@VAT", vat);
                    try
                    {
                        if (connection.State == System.Data.ConnectionState.Closed)
                        {
                            connection.Open();
                        }
                        int code = command.ExecuteNonQuery();
                        if (connection.State == System.Data.ConnectionState.Open)
                        {
                            connection.Close();
                        }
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
        private string[] InvoiceGenerateInfo(string serviceID)
        {
            string[] values = new string[3];
            string sqlCommand = "SELECT customerID FROM ServiceRequest WHERE serviceID=@serviceID";
            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@serviceID", serviceID);
                try
                {
                    if (connection.State == System.Data.ConnectionState.Closed)
                    {
                        connection.Open();
                    }
                    object result = command.ExecuteScalar();
                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }
                    if (result != null && result != DBNull.Value)
                    {
                        values[0] = result.ToString();//store the customer ID
                        CalculatingTotal(values, serviceID);//calculate the subtotal
                    }
                    else
                    {
                        values[0] = "-1";//no customerID
                    }

                }
                catch (Exception ex)
                {
                    // Handle database exceptions/log errors here
                    values[0] = "-11";
                }
                return values;
            }
        }
        private void CalculatingTotal(string[] values, string serviceID)
        {
            string sqlCommand = "SELECT (SELECT SUM(servicePrice) FROM ServiceDocket WHERE serviceID = @serviceID) AS ServicePrice, (SELECT SUM(Parts.unitCost * PartsUsed.quantityUsed) FROM PartUsed PartsUsed INNER JOIN Part Parts ON PartsUsed.partID = Parts.partID INNER JOIN ServiceDocket ServiceDock ON PartsUsed.docketID = ServiceDock.docketID WHERE ServiceDock.serviceID = @serviceID) AS PartPrice";
            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@serviceID", serviceID);
                if (connection.State == System.Data.ConnectionState.Closed)
                {
                    connection.Open();
                }
                using (SqlDataReader reader = command.ExecuteReader())
                {

                    while (reader.Read())
                    {
                        if (Convert.ToString(reader["ServicePrice"]) != "")//if the is no service that has been performed
                            values[1] = Convert.ToString(reader["ServicePrice"]);
                        else
                            values[1] = "0";
                        if (Convert.ToString(reader["PartPrice"])!= "")//if there are no parts that have been used
                            values[2] = Convert.ToString(reader["PartPrice"]);
                        else
                            values[2] = "0";
                    }
                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }

            }
        }
        public string[] Invoice_Info_Query(string[] invoiceDetails, string serviceID)
        {
            string sqlCommand = "SELECT Customer.customerFname, Customer.customerLname, Customer.physicalAddress, Engine.modelNo, Engine.fuelType, Invoice.invoiceID, Invoice.workshopName, Invoice.invoiceDate, Invoice.subTotal, Invoice.totalAmount, Invoice.isPayed, Invoice.VAT FROM Customer INNER JOIN Engine ON Customer.customerID=Engine.customerID INNER JOIN Invoice ON Customer.customerID=Invoice.customerID WHERE Engine.engineSerialNo=@engineNumber AND Invoice.serviceID=@serviceID";
            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                string engineNumber = EngineSerialNumber(serviceID);
                command.Parameters.AddWithValue("@serviceID", serviceID);
                if (engineNumber != "0")
                {
                    command.Parameters.AddWithValue("@engineNumber", engineNumber);
                    if (connection.State == System.Data.ConnectionState.Closed)
                    {
                        connection.Open();
                    }
                    using (SqlDataReader reader = command.ExecuteReader())
                    {

                        while (reader.Read())
                        {
                            //customer
                            invoiceDetails[0] = reader["customerFname"].ToString() + " " + reader["customerLname"].ToString();
                            invoiceDetails[1] = reader["physicalAddress"].ToString();
                            //Engine
                            invoiceDetails[2] = reader["modelNo"].ToString();
                            invoiceDetails[3] = reader["fuelType"].ToString();

                            //invoice
                            invoiceDetails[4] = reader["invoiceID"].ToString();
                            invoiceDetails[5] = reader["workshopName"].ToString();
                            invoiceDetails[6] = reader["invoiceDate"].ToString();
                            invoiceDetails[7] = Convert.ToString(reader["subTotal"]);
                            invoiceDetails[8] = Convert.ToString(reader["totalAmount"]);
                            invoiceDetails[9] = reader["isPayed"].ToString();
                            invoiceDetails[10] = Convert.ToString(reader["VAT"]);


                        }
                        if (connection.State == System.Data.ConnectionState.Open)
                        {
                            connection.Close();
                        }
                    }
                }
                else
                {
                    //engine serial number not found
                    invoiceDetails = null;
                }
            }
            return invoiceDetails;
        }
        private string EngineSerialNumber(string serviceID)
        {
            string sqlCommand = "SELECT engineSerialNo FROM Service WHERE serviceID=@serviceID";
            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@serviceID", serviceID);
                try
                {
                    if (connection.State == System.Data.ConnectionState.Closed)
                    {
                        connection.Open();
                    }
                    object result = command.ExecuteScalar();
                    connection.Close();
                    if (result != null && result != DBNull.Value)
                        return result.ToString();
                    return "0";
                }
                catch (Exception ex)
                {
                    // Handle database exceptions/log errors here
                    return "0";
                }
                //return invoiceDetails;
            }
        }

        // =====================================
        // NOTIFICATIONS. 1. INSERT INVOICE  2. GENERATE A NOTIFICATION SAMPLE
        // =====================================
        public int GenerateNotification(string serviceID, string[] exceptionOccur)
        {
            string[] notification = NotificationDetails(serviceID);
            if (notification != null)
            {
                string sqlCommand = "INSERT into [Notification] VALUES (@jobNumber, @workCompletedSummary, @invoiceAmountDue, @customerID)";
                double amount = 0;
                if (notification[1] != "" && notification[1] != null)
                    amount = double.Parse(notification[1]);
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.AddWithValue("@jobNumber", notification[0]);
                    command.Parameters.AddWithValue("@workCompletedSummary", notification[2]);
                    command.Parameters.AddWithValue("@invoiceAmountDue", amount);
                    command.Parameters.AddWithValue("@customerID", notification[3]);
                    try
                    {
                        if (connection.State == System.Data.ConnectionState.Closed)
                        {
                            connection.Open();
                        }
                        int code = command.ExecuteNonQuery();
                        if (connection.State == System.Data.ConnectionState.Open)
                        {
                            connection.Close();
                        }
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
            return -1;

        }
        public string[] NotificationDetails(string serviceID)
        {
            string[] values = new string[4];
            string sqlCommand = "SELECT ServiceNote.workPerformed, Invoice.jobNumberReference, Invoice.totalAmount, Invoice.customerID FROM ServiceNote INNER JOIN Service ON ServiceNote.serviceID=Service.serviceID INNER JOIN Invoice ON Service.serviceID=Invoice.serviceID WHERE Service.serviceID=@serviceID";

            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@serviceID", serviceID);
                if (connection.State == System.Data.ConnectionState.Closed)
                {
                    connection.Open();
                }
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        values[0] = reader["jobNumberReference"].ToString();
                        values[1] = Convert.ToString(reader["totalAmount"]);
                        values[2] = reader["workPerformed"].ToString();
                        values[3] = reader["customerID"].ToString();

                    }
                }
                if (connection.State == System.Data.ConnectionState.Open)
                {
                    connection.Close();
                }

            }
            return values;

        }
        // SERVICE REQUESTS - Aziswa

        public DataTable GetAllServiceRequests(string status, string[] exceptionOccur)
        {
            string sqlCommand = @"WITH RankedEngines AS (
                      SELECT *, ROW_NUMBER() OVER (PARTITION BY customerID ORDER BY engineSerialNo) AS rn
                      FROM Engine),
                      RankedRequests AS (
                      SELECT *, ROW_NUMBER() OVER (PARTITION BY customerID ORDER BY serviceID) AS rn
                      FROM ServiceRequest)
                  SELECT rr.serviceID AS RequestID, rr.serviceDescription AS Issue, c.customerFname + ' ' + c.customerLname AS Customer, re.modelNo AS EngineModel, rr.serviceRequestStatus AS Status
                  FROM RankedRequests rr
                  INNER JOIN Customer c ON rr.customerID = c.customerID
                  INNER JOIN RankedEngines re ON c.customerID = re.customerID AND rr.rn = re.rn
                  WHERE rr.serviceRequestStatus = @status
                  ORDER BY rr.serviceID";

            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.AddWithValue("@status", status);

                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }

                    if (connection.State == System.Data.ConnectionState.Closed)
                    {
                        connection.Open();
                    }
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                }
                return dt;
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return null;
            }
        }

        public DataTable SearchAllServiceRequests(string searchTerm, string[] exceptionOccur)
        {
            string sqlCommand = @"WITH RankedEngines AS (
                              SELECT *, ROW_NUMBER() OVER (PARTITION BY customerID ORDER BY engineSerialNo) AS rn
                              FROM Engine
                              ),
                              RankedRequests AS (
                              SELECT *, ROW_NUMBER() OVER (PARTITION BY customerID ORDER BY serviceID) AS rn
                              FROM ServiceRequest
                             )
                               SELECT rr.serviceID AS RequestID, rr.serviceDescription AS Issue, c.customerFname + ' ' + c.customerLname AS Customer, re.modelNo AS EngineModel, rr.serviceRequestStatus AS Status
                               FROM RankedRequests rr
                               INNER JOIN Customer c ON rr.customerID = c.customerID
                               INNER JOIN RankedEngines re ON c.customerID = re.customerID AND rr.rn = re.rn
                               WHERE (CAST(rr.serviceID AS VARCHAR(20)) LIKE @searchTerm
                                 OR rr.serviceDescription LIKE @searchTerm
                                 OR c.customerFname LIKE @searchTerm
                                 OR c.customerLname LIKE @searchTerm
                                 OR re.modelNo LIKE @searchTerm
                                 OR rr.serviceRequestStatus LIKE @searchTerm)
                          ORDER BY rr.serviceID";

            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.AddWithValue("@searchTerm", $"%{searchTerm}%");

                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }

                    if (connection.State == System.Data.ConnectionState.Closed)
                    {
                        connection.Open();
                    }
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                }
                return dt;
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return null;
            }
        }

        public DataTable GetServiceRequestDetails(string requestId, string[] exceptionOccur)
        {
            string sqlCommand = @"WITH RankedEngines AS (
                              SELECT *, ROW_NUMBER() OVER (PARTITION BY customerID ORDER BY engineSerialNo) AS rn
                              FROM Engine),
                              RankedRequests AS (
                              SELECT *, ROW_NUMBER() OVER (PARTITION BY customerID ORDER BY serviceID) AS rn
                              FROM ServiceRequest)

                          SELECT rr.serviceID AS RequestID, c.customerFname + ' ' + c.customerLname AS Customer, c.emailAddress AS EmailAddress, c.cellphoneNo AS Phone, c.physicalAddress AS Address, re.modelNo AS EngineModel, re.engineSerialNo AS SerialNo, re.horsePower AS Horsepower, re.fuelType AS FuelType, re.yearOfManufacture AS Year, rr.serviceDescription AS Description, rr.serviceRequestStatus AS Status, rr.comment AS Comment
                          FROM RankedRequests rr
                          INNER JOIN Customer c ON rr.customerID = c.customerID
                          INNER JOIN RankedEngines re ON c.customerID = re.customerID AND rr.rn = re.rn
                          WHERE rr.serviceID = @requestId";

            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.AddWithValue("@requestId", requestId);

                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }

                    if (connection.State == System.Data.ConnectionState.Closed)
                    {
                        connection.Open();
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                    connection.Close();
                }
                return dt;
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return null;
            }
        }



        /*Review Service Request*/
        public int AcceptServiceRequest(string requestId, string reason, string[] exceptionOccur)
        {
            string sqlCommand = @"DECLARE @engineSerialNo NVARCHAR(50);
                          DECLARE @customerID INT;
                          DECLARE @serviceDescription NVARCHAR(MAX);

                          SELECT @engineSerialNo = e.engineSerialNo,
                                 @customerID = sr.customerID,
                                 @serviceDescription = sr.serviceDescription
                          FROM ServiceRequest sr
                          INNER JOIN Engine e ON sr.customerID = e.customerID
                          WHERE sr.serviceID = @requestId;

                          SET IDENTITY_INSERT Service ON;

                          INSERT INTO Service (serviceID, dateReceived, reasonForService, estimatedCompletionDate, serviceStatus, engineSerialNo, dateLastUpdated)
                          VALUES (@requestId, GETDATE(), @serviceDescription, DATEADD(day, 7, GETDATE()), 'Received', @engineSerialNo, GETDATE());

                          SET IDENTITY_INSERT Service OFF;

                          UPDATE ServiceRequest
                          SET serviceRequestStatus = 'Accepted',
                              comment = @reason
                          WHERE serviceID = @requestId;

                          SELECT @customerID;";

            try
            {
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.AddWithValue("@requestId", requestId);
                    command.Parameters.AddWithValue("@reason", reason);

                    if (connection.State == System.Data.ConnectionState.Closed)
                    {
                        connection.Open();
                    }
                    object customerIdResult = command.ExecuteScalar();
                    connection.Close();

                    if (customerIdResult == null || customerIdResult == DBNull.Value)
                    {
                        return -1;
                    }

                    MarineCore.DataAccess.NotificationDataAccess.AddNotification(
                        requestId,
                        "Your service request " + requestId + " has been ACCEPTED. Comment: " + reason,
                        0m,
                        Convert.ToInt32(customerIdResult),
                        "Service Request - Accepted");

                    return 1;
                }
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return -2;
            }
        }


        public int DeclineServiceRequest(string requestId, string reason, string[] exceptionOccur)
        {
            try
            {
                string sqlCommand = @"DECLARE @customerID INT;

                              SELECT @customerID = customerID
                              FROM ServiceRequest
                              WHERE serviceID = @requestId;

                              UPDATE ServiceRequest
                              SET serviceRequestStatus = 'Declined',
                                  comment = @reason
                              WHERE serviceID = @requestId;

                              SELECT @customerID;";

                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.AddWithValue("@requestId", requestId);
                    command.Parameters.AddWithValue("@reason", reason);

                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }

                    if (connection.State == System.Data.ConnectionState.Closed)
                    {
                        connection.Open();
                    }
                    object customerIdResult = command.ExecuteScalar();
                    connection.Close();

                    if (customerIdResult == null || customerIdResult == DBNull.Value)
                    {
                        return -1;
                    }

                    MarineCore.DataAccess.NotificationDataAccess.AddNotification(
                        requestId,
                        "Your service request " + requestId + " has been DECLINED. Comment: " + reason,
                        0m,
                        Convert.ToInt32(customerIdResult),
                        "Service Request - Declined");

                    return 1;
                }
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return -2;
            }
        }

        /*Invoices */
        public DataTable GetAllInvoices(string[] exceptionOccur)
        {
            string sqlCommand = @"SELECT i.invoiceID AS InvoiceID, c.customerFname + ' ' + c.customerLname AS Customer, i.subTotal AS SubTotal, CASE WHEN i.isPayed = 1 THEN 'Paid' ELSE 'Unpaid' END AS Status
                          FROM Invoice i
                          INNER JOIN Customer c ON i.customerID = c.customerID
                          ORDER BY i.invoiceDate DESC";

            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    if (connection.State == System.Data.ConnectionState.Open) { connection.Close(); }
                    if (connection.State == System.Data.ConnectionState.Closed) { connection.Open(); }
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                    connection.Close();
                }
                return dt;
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return null;
            }
        }

        public DataTable SearchInvoices(string searchTerm, string[] exceptionOccur)
        {
            string sqlCommand = @"SELECT i.invoiceID AS InvoiceID, c.customerFname + ' ' + c.customerLname AS Customer, i.subTotal AS SubTotal, CASE WHEN i.isPayed = 1 THEN 'Paid' ELSE 'Unpaid' END AS Status
                          FROM Invoice i
                          INNER JOIN Customer c ON i.customerID = c.customerID
                          WHERE (i.invoiceID LIKE @searchTerm OR c.customerFname LIKE @searchTerm OR c.customerLname LIKE @searchTerm OR CASE WHEN i.isPayed = 1 THEN 'Paid' ELSE 'Unpaid' END = @searchTermExact)
                          ORDER BY i.invoiceDate DESC";

            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.AddWithValue("@searchTerm", $"%{searchTerm}%");
                    command.Parameters.AddWithValue("@searchTermExact", searchTerm);

                    if (connection.State == System.Data.ConnectionState.Open) { connection.Close(); }
                    if (connection.State == System.Data.ConnectionState.Closed) { connection.Open(); }
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                    connection.Close();
                }
                return dt;
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return null;
            }
        }

        public DataTable GetInvoiceDetails(string invoiceID, string[] exceptionOccur)
        {
            string sqlCommand = @"SELECT i.invoiceID AS InvoiceID, i.invoiceDate AS InvoiceDate, i.subTotal AS Subtotal, i.VAT AS VAT, i.totalAmount AS Total, i.amount AS AmountPaid, (i.totalAmount - i.amount) AS Outstanding, c.customerFname + ' ' + c.customerLname AS Customer, c.emailAddress AS Email, c.cellphoneNo AS Phone, c.physicalAddress AS Address, s.serviceID AS ServiceID, e.modelNo AS EngineModel, sr.serviceDescription AS Description, CASE WHEN i.isPayed = 1 THEN 'Paid' ELSE 'Unpaid' END AS Status
                          FROM Invoice i
                          INNER JOIN Customer c ON i.customerID = c.customerID
                          LEFT JOIN Service s ON i.serviceID = s.serviceID
                          LEFT JOIN Engine e ON s.engineSerialNo = e.engineSerialNo
                          LEFT JOIN ServiceRequest sr ON s.serviceID = sr.serviceID
                          WHERE i.invoiceID = @invoiceID";

            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.AddWithValue("@invoiceID", invoiceID);

                    if (connection.State == System.Data.ConnectionState.Open) { connection.Close(); }
                    if (connection.State == System.Data.ConnectionState.Closed) { connection.Open(); }
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                    connection.Close();
                }
                return dt;
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return null;
            }
        }

        public DataTable GetInvoiceServices(string invoiceID, string[] exceptionOccur)
        {
            string sqlCommand = @"SELECT sd.serviceTypePerformed AS ServiceType, sd.problemSolved AS ProblemSolved, sd.problemEncountered AS ProblemEncountered, sd.servicePrice AS ServicePrice
                          FROM ServiceDocket sd
                          INNER JOIN Service s ON sd.serviceID = s.serviceID
                          INNER JOIN Invoice i ON s.serviceID = i.serviceID
                          WHERE i.invoiceID = @invoiceID";

            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.AddWithValue("@invoiceID", invoiceID);

                    if (connection.State == System.Data.ConnectionState.Open) { connection.Close(); }
                    if (connection.State == System.Data.ConnectionState.Closed) { connection.Open(); }
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                    connection.Close();
                }
                return dt;
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return null;
            }
        }

        /*Outstanding Invoices*/

        public DataTable GetOutstandingInvoices(string[] exceptionOccur)
        {
            string sqlCommand = @"SELECT i.invoiceID AS InvoiceID, c.customerFname + ' ' + c.customerLname AS Customer, i.subTotal AS SubTotal, CASE WHEN i.isPayed = 1 THEN 'Paid' ELSE 'Unpaid' END AS Status
                          FROM Invoice i
                          INNER JOIN Customer c ON i.customerID = c.customerID
                          WHERE i.isPayed = 0
                          ORDER BY i.invoiceDate DESC";

            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    if (connection.State == System.Data.ConnectionState.Open) { connection.Close(); }
                    if (connection.State == System.Data.ConnectionState.Closed) { connection.Open(); }
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                    connection.Close();
                }
                return dt;
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return null;
            }
        }

        public DataTable SearchOutstandingInvoices(string searchTerm, string[] exceptionOccur)
        {
            string sqlCommand = @"SELECT i.invoiceID AS InvoiceID, c.customerFname + ' ' + c.customerLname AS Customer, i.subTotal AS SubTotal, CASE WHEN i.isPayed = 1 THEN 'Paid' ELSE 'Unpaid' END AS Status
                          FROM Invoice i
                          INNER JOIN Customer c ON i.customerID = c.customerID
                          WHERE i.isPayed = 0
                            AND (i.invoiceID LIKE @searchTerm OR c.customerFname LIKE @searchTerm OR c.customerLname LIKE @searchTerm)
                          ORDER BY i.invoiceDate DESC";

            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.AddWithValue("@searchTerm", $"%{searchTerm}%");

                    if (connection.State == System.Data.ConnectionState.Open) { connection.Close(); }
                    if (connection.State == System.Data.ConnectionState.Closed) { connection.Open(); }
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                    connection.Close();
                }
                return dt;
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return null;
            }
        }


        // PARTS

        public DataTable GetAllPartsWithImages(string[] exceptionOccur)
        {
            string sqlCommand = @"SELECT partID AS PartID, partName AS PartName
                          FROM Part
                          ORDER BY partName";

            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    if (connection.State == System.Data.ConnectionState.Open) { connection.Close(); }
                    if (connection.State == System.Data.ConnectionState.Closed) { connection.Open(); }
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                    connection.Close();
                }
                return dt;
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return null;
            }
        }

        public DataTable GetPartDetails(string partID, string[] exceptionOccur)
        {
            string sqlCommand = @"SELECT partID AS PartID, partName AS PartName, unitCost AS UnitCost, markupPercentage AS MarkupPercentage, quantityInHand AS QuantityInHand
                          FROM Part
                          WHERE partID = @partID";

            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.AddWithValue("@partID", partID);

                    if (connection.State == System.Data.ConnectionState.Open) { connection.Close(); }
                    if (connection.State == System.Data.ConnectionState.Closed) { connection.Open(); }
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                    connection.Close();
                }
                return dt;
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return null;
            }
        }

        public int AddPart(string partName, string unitCost, string markup, string quantity, byte[] imageBytes, string[] exceptionOccur)
        {
            string sqlCommand = @"INSERT INTO Part (partName, unitCost, markupPercentage, quantityInHand, pictureOfPart)
                          VALUES (@partName, @unitCost, @markup, @quantity, @image)";

            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@partName", partName);
                command.Parameters.AddWithValue("@unitCost", unitCost);
                command.Parameters.AddWithValue("@markup", markup);
                command.Parameters.AddWithValue("@quantity", quantity);

                SqlParameter imageParam = new SqlParameter("@image", SqlDbType.VarBinary, -1);

                if (imageBytes != null && imageBytes.Length > 0)
                {
                    imageParam.Value = imageBytes;
                }
                else
                {
                    imageParam.Value = DBNull.Value;
                }

                command.Parameters.Add(imageParam);

                try
                {
                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }

                    connection.Open();
                    int code = command.ExecuteNonQuery();
                    connection.Close();

                    return code == 1 ? 1 : -1;
                }
                catch (SqlException ex)
                {
                    exceptionOccur[0] = ex.Message;
                    return -2;
                }
            }
        }

        public int UpdatePart(string partID, string partName, string unitCost, string markup, string quantity, byte[] imageBytes, string[] exceptionOccur)
        {
            string sqlCommand = @"UPDATE Part
                          SET partName = @partName,
                              unitCost = @unitCost,
                              markupPercentage = @markup,
                              quantityInHand = @quantity";

            bool hasImage = imageBytes != null && imageBytes.Length > 0;

            if (hasImage)
            {
                sqlCommand += ", pictureOfPart = @image";
            }

            sqlCommand += " WHERE partID = @partID";

            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@partID", partID);
                command.Parameters.AddWithValue("@partName", partName);
                command.Parameters.AddWithValue("@unitCost", unitCost);
                command.Parameters.AddWithValue("@markup", markup);
                command.Parameters.AddWithValue("@quantity", quantity);

                if (hasImage)
                {
                    SqlParameter imageParam = new SqlParameter("@image", SqlDbType.VarBinary, -1);
                    imageParam.Value = imageBytes;
                    command.Parameters.Add(imageParam);
                }

                try
                {
                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }

                    if (connection.State == System.Data.ConnectionState.Closed)
                    {
                        connection.Open();
                    }
                    int code = command.ExecuteNonQuery();
                    connection.Close();

                    return code == 1 ? 1 : -1;
                }
                catch (SqlException ex)
                {
                    exceptionOccur[0] = ex.Message;
                    return -2;
                }
            }
        }

        public DataTable SearchParts(string searchTerm, string[] exceptionOccur)
        {
            string sqlCommand = @"SELECT partID AS PartID, partName AS PartName
                          FROM Part
                          WHERE partName LIKE @searchTerm
                             OR CAST(partID AS VARCHAR(20)) LIKE @searchTerm
                          ORDER BY partName";

            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.AddWithValue("@searchTerm", $"%{searchTerm}%");

                    if (connection.State == System.Data.ConnectionState.Open) { connection.Close(); }
                    if (connection.State == System.Data.ConnectionState.Closed) { connection.Open(); }
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                    connection.Close();
                }
                return dt;
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return null;
            }
        }

    }
}
