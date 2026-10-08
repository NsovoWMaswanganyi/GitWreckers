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

        
        // =====================================
        // SERVICE
        // =====================================


        public DataTable GetServicesByStatus(string serviceStatus)
        {
            DataTable servicesTable = new DataTable();

            string query = "SELECT * FROM Service";

            if (!string.IsNullOrWhiteSpace(serviceStatus))
            {
                query += @" WHERE LTRIM(RTRIM(serviceStatus)) = @serviceStatus";
            }

            query += @" ORDER BY dateReceived DESC;";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                if (!string.IsNullOrWhiteSpace(serviceStatus))
                {
                    command.Parameters.Add("@serviceStatus", SqlDbType.VarChar, 50).Value = serviceStatus.Trim();
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(servicesTable);
                }
            }

            return servicesTable;
        }




        // =====================================
        // SERVICE DOCKET
        // =====================================
        public int Open_service_docket(string serviceID, string addProblem, string start_date, string serviceType,decimal servicePrice, string probSolved, string dFinished, int total_hours)
        {
            string sqlCommand = "INSERT into [ServiceDocket] VALUES (@problemEncountered, @serviceID, @startDate, @probSolved, @endDate, @totalTime, @servicePrice,@serviceType )";


            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@serviceID", serviceID);
                command.Parameters.AddWithValue("@problemEncountered", addProblem);
                command.Parameters.AddWithValue("@startDate", start_date);
                command.Parameters.AddWithValue("@probSolved", probSolved);
                command.Parameters.AddWithValue("@endDate", dFinished);
                command.Parameters.AddWithValue("@serviceType", serviceType);
                command.Parameters.Add("@servicePrice", SqlDbType.Decimal).Value = servicePrice;
                command.Parameters.AddWithValue("@totalTime", total_hours);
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
        }
        public DataTable GetDocketsByServiceID(string serviceID)
        {
            DataTable docketTable = new DataTable();

            string query = "SELECT docketID,problemEncountered,serviceID,startedDate, problemSolved, endDate,totalTime, servicePrice, serviceTypePerformed FROM ServiceDocket WHERE LTRIM(RTRIM(serviceID)) = @serviceID ORDER BY endDate DESC";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50).Value = serviceID.Trim();

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(docketTable);
                }
            }

            return docketTable;
        }
        public ServiceDocket GetDocketByCodeAndServiceID( string docketCode,string serviceID)
        {
            ServiceDocket docket = null;
            string query = "SELECT docketID,problemEncountered,serviceID,startedDate, problemSolved, endDate,totalTime, servicePrice, serviceTypePerformed FROM ServiceDocket WHERE LOWER(LTRIM(RTRIM(docketID))) = LOWER(@docketID) AND LOWER(LTRIM(RTRIM(serviceID))) = LOWER(@serviceID)";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@docketID", SqlDbType.VarChar, 50).Value = docketCode.Trim();
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50).Value = serviceID.Trim();

                if (connection.State == System.Data.ConnectionState.Closed)
                {
                    connection.Open();
                }

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        docket = new ServiceDocket
                        {
                            docketID = reader["docketID"] == DBNull.Value ? "" : reader["docketID"].ToString().Trim(),
                            serviceID = reader["serviceID"] == DBNull.Value ? "" : reader["serviceID"].ToString().Trim(),
                            dateFinished = reader["endDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["endDate"]),
                            serviceTypePerformed = reader["serviceTypePerformed"] == DBNull.Value ? "" : reader["serviceTypePerformed"].ToString(),
                            servicePrice = reader["servicePrice"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["servicePrice"]),
                            problemSolved = reader["problemSolved"] == DBNull.Value ? "" : reader["problemSolved"].ToString(),
                            problemEncountered = reader["problemEncountered"] == DBNull.Value ? "" : reader["problemEncountered"].ToString()
                        };
                    }
                }
                if (connection.State == System.Data.ConnectionState.Open)
                {
                    connection.Close();
                }
            }

            return docket;
        }
        public DateTime? GetMinDateForServiceUpdate(string serviceID)
        {
            if (string.IsNullOrWhiteSpace(serviceID))
                return null;

            const string sql = "SELECT dateReceived, dateLastUpdated FROM [Service] WHERE LTRIM(RTRIM(serviceID)) = @serviceID;";

            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50).Value = serviceID.Trim();

                if (connection.State == ConnectionState.Closed)
                {
                    connection.Open();
                }
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return null; // no record

                    DateTime? dateReceived = null;
                    DateTime? dateLastUpdated = null;

                    if (reader["dateReceived"] != DBNull.Value)
                        dateReceived = Convert.ToDateTime(reader["dateReceived"]);

                    if (reader["dateLastUpdated"] != DBNull.Value)
                        dateLastUpdated = Convert.ToDateTime(reader["dateLastUpdated"]);

                    // Business rule: min date = lastUpdated if exists, else received
                    return dateLastUpdated ?? dateReceived;
                }
            }
        }

        // =====================================
        // UPDATE SERVICE REQUEST (STATUS)
        // =====================================

        // This method handles the complete "Completed/Collected" operation in one
        // database transaction. If any part fails, the status, invoice and
        // notification changes are all rolled back.
        public int ProcessServiceStatusUpdate(string serviceID, string dateUpdated, string timeUpdate,string serviceStatus, string invoiceDate, string[] message)
        {
            serviceID = serviceID == null ? "" : serviceID.Trim();
            serviceStatus = serviceStatus == null ? "" : serviceStatus.Trim();

            if (string.IsNullOrWhiteSpace(serviceID))
            {
                message[0] = "A service ID is required.";
                return -1;
            }

            if (serviceStatus != "Completed" && serviceStatus != "Collected")
            {
                return UpdateServiceStatusOnly(serviceID, dateUpdated, timeUpdate, serviceStatus, message);
            }

            using (SqlConnection transactionConnection = new SqlConnection(cs))
            {
                transactionConnection.Open();

                using (SqlTransaction transaction = transactionConnection.BeginTransaction())
                {
                    try
                    {
                        // Check the current service status and whether an invoice already exists.
                        string currentStatus = "";
                        bool invoiceExists = false;

                        using (SqlCommand command = new SqlCommand("SELECT serviceStatus FROM Service WHERE LTRIM(RTRIM(serviceID)) = @serviceID;",transactionConnection, transaction))
                        {
                            command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50).Value = serviceID;
                            object result = command.ExecuteScalar();

                            if (result == null || result == DBNull.Value)
                            {
                                message[0] = "The service could not be found.";
                                transaction.Rollback();
                                return -1;
                            }

                            currentStatus = result.ToString().Trim();
                        }

                        using (SqlCommand command = new SqlCommand("SELECT COUNT(1) FROM Invoice WHERE serviceID = @serviceID;",transactionConnection, transaction))
                        {
                            command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50).Value = serviceID;
                            invoiceExists = Convert.ToInt32(command.ExecuteScalar()) > 0;
                        }

                        // A service that is already collected cannot be changed again.
                        if (currentStatus.Equals("Collected", StringComparison.OrdinalIgnoreCase))
                        {
                            transaction.Rollback();
                            message[0] = "Action Blocked: This service has already been Collected. It can no longer be changed.";
                            return -1;
                        }

                        // If it is already completed and the invoice exists, only allow
                        // the final transition to Collected. No new invoice is generated.
                        if (currentStatus.Equals("Completed", StringComparison.OrdinalIgnoreCase) && invoiceExists)
                        {
                            if (!serviceStatus.Equals("Collected", StringComparison.OrdinalIgnoreCase))
                            {
                                transaction.Rollback();
                                message[0] = "The status of the service is already Completed and the invoice already exists.";
                                return -1;
                            }

                            UpdateServiceStatusInTransaction(transactionConnection, transaction,serviceID, dateUpdated, timeUpdate, "Collected");

                            transaction.Commit();
                            return 3; // Collected successfully, existing invoice kept unchanged.
                        }

                        // Before a service can become Completed or Collected, ALL
                        // required service work must have been recorded.
                        string prerequisiteError = CheckServiceCompletionPrerequisites(transactionConnection, transaction, serviceID);

                        if (!string.IsNullOrWhiteSpace(prerequisiteError))
                        {
                            transaction.Rollback();
                            message[0] = "Action Blocked: " + prerequisiteError;
                            return 0;
                        }

                        // Update the status and generate the invoice + notification
                        // using the SAME transaction.
                        UpdateServiceStatusInTransaction(transactionConnection, transaction,serviceID, dateUpdated, timeUpdate, serviceStatus);

                        if (!invoiceExists)
                        {
                            string invoiceError = GenerateInvoiceInTransaction(transactionConnection, transaction,serviceID, serviceID, invoiceDate);

                            if (!string.IsNullOrWhiteSpace(invoiceError))
                            {
                                transaction.Rollback();
                                message[0] = invoiceError;
                                return -1;
                            }
                        }

                        string notificationError = GenerateNotificationInTransaction(transactionConnection, transaction, serviceID);

                        if (!string.IsNullOrWhiteSpace(notificationError))
                        {
                            transaction.Rollback();
                            message[0] = notificationError;
                            return -1;
                        }

                        transaction.Commit();
                        return 1; // Status + invoice + notification successfully committed.
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                            // The original error is more useful to the caller.
                        }

                        message[0] = "Something went wrong. All changes were rolled back. " + ex.Message;
                        return -1;
                    }
                }
            }
        }

        private int UpdateServiceStatusOnly(string serviceID, string dateUpdated,string timeUpdate, string serviceStatus, string[] message)
        {
            using (SqlConnection transactionConnection = new SqlConnection(cs))
            {
                transactionConnection.Open();

                using (SqlTransaction transaction = transactionConnection.BeginTransaction())
                {
                    try
                    {
                        UpdateServiceStatusInTransaction(transactionConnection, transaction,serviceID, dateUpdated, timeUpdate, serviceStatus);

                        transaction.Commit();

                        message[0] = "Service status updated successfully.";
                        return 2;
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                        }

                        message[0] = "Something went wrong. The status was not updated. " + ex.Message;
                        return -1;
                    }
                }
            }
        }

        private void UpdateServiceStatusInTransaction(SqlConnection transactionConnection,SqlTransaction transaction, string serviceID, string dateUpdated,string timeUpdate, string serviceStatus)
        {
            const string sql = "UPDATE Service SET dateLastUpdated = @updateDate, serviceStatus = @serviceStatus WHERE LTRIM(RTRIM(serviceID)) = @serviceID;";

            using (SqlCommand command = new SqlCommand(sql, transactionConnection, transaction))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50).Value = serviceID;
                command.Parameters.Add("@updateDate", SqlDbType.DateTime).Value = DateTime.Parse(dateUpdated + " " + timeUpdate);
                command.Parameters.Add("@serviceStatus", SqlDbType.VarChar, 50).Value = serviceStatus;

                if (command.ExecuteNonQuery() != 1)
                {
                    throw new Exception("The service status could not be updated.");
                }
            }
        }

        private string CheckServiceCompletionPrerequisites(SqlConnection transactionConnection,SqlTransaction transaction, string serviceID)
        {
            bool docketExists = false;
            bool partExists = false;
            bool noteExists = false;

            using (SqlCommand command = new SqlCommand("SELECT CASE WHEN EXISTS (SELECT 1 FROM ServiceDocket WHERE serviceID = @serviceID) THEN 1 ELSE 0 END;", transactionConnection, transaction))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50).Value = serviceID;
                docketExists = Convert.ToInt32(command.ExecuteScalar()) == 1;
            }

            using (SqlCommand command = new SqlCommand("SELECT CASE WHEN EXISTS (SELECT 1 FROM PartUsed pu INNER JOIN ServiceDocket sd ON pu.docketID = sd.docketID WHERE sd.serviceID = @serviceID) THEN 1 ELSE 0 END;", transactionConnection, transaction))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50).Value = serviceID;
                partExists = Convert.ToInt32(command.ExecuteScalar()) == 1;
            }

            using (SqlCommand command = new SqlCommand("SELECT CASE WHEN EXISTS (SELECT 1 FROM ServiceNote WHERE serviceID = @serviceID) THEN 1 ELSE 0 END;", transactionConnection, transaction))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50).Value = serviceID;
                noteExists = Convert.ToInt32(command.ExecuteScalar()) == 1;
            }

            if (!noteExists)
                return "Capture the service notes before changing the service status to Completed or Collected.";

            if (!docketExists)
                return "Open a service docket before changing the service status to Completed or Collected.";

            if (!partExists)
                return "Record the parts used before changing the service status to Completed or Collected.";

            return "";
        }

        private string GenerateInvoiceInTransaction(SqlConnection transactionConnection,SqlTransaction transaction, string serviceID, string jobRefNum, string invoiceDate)
        {
            string customerID = "";
            decimal servicePrice = 0m;
            decimal partPrice = 0m;

            using (SqlCommand command = new SqlCommand("SELECT customerID FROM ServiceRequest WHERE serviceID = @serviceID;",transactionConnection, transaction))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50).Value = serviceID;
                object result = command.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    return "Invoice could not be generated because the customer for this service was not found.";

                customerID = result.ToString();
            }

            using (SqlCommand command = new SqlCommand(
                @"SELECT
                    ISNULL((SELECT SUM(servicePrice)
                            FROM ServiceDocket
                            WHERE serviceID = @serviceID), 0) AS ServicePrice,
                    ISNULL((SELECT SUM(p.unitCost * pu.quantityUsed)
                            FROM PartUsed pu
                            INNER JOIN Part p ON pu.partID = p.partID
                            INNER JOIN ServiceDocket sd ON pu.docketID = sd.docketID
                            WHERE sd.serviceID = @serviceID), 0) AS PartPrice;",
                transactionConnection, transaction))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50).Value = serviceID;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        servicePrice = Convert.ToDecimal(reader["ServicePrice"]);
                        partPrice = Convert.ToDecimal(reader["PartPrice"]);
                    }
                }
            }

            decimal subTotal = servicePrice + partPrice;
            decimal vat = subTotal * 0.15m;
            decimal total = subTotal + vat;

            using (SqlCommand command = new SqlCommand(
                @"INSERT INTO Invoice
                    (workshopName, jobNumberReference, invoiceDate, subTotal,
                     isPayed, VAT, totalAmount, customerID, serviceID)
                  VALUES
                    (@workshopName, @jobRefNum, @invoiceDate, @subTotal,
                     0, @VAT, @total, @customerID, @serviceID);",
                transactionConnection, transaction))
            {
                command.Parameters.Add("@workshopName", SqlDbType.VarChar, 100).Value = "MarineCore Auto Workshop";
                command.Parameters.Add("@jobRefNum", SqlDbType.VarChar, 100).Value = "MCW-2026-" + jobRefNum;
                command.Parameters.Add("@invoiceDate", SqlDbType.Date).Value = DateTime.Parse(invoiceDate);
                command.Parameters.Add("@subTotal", SqlDbType.Decimal).Value = subTotal;
                command.Parameters.Add("@VAT", SqlDbType.Decimal).Value = vat;
                command.Parameters.Add("@total", SqlDbType.Decimal).Value = total;
                command.Parameters.Add("@customerID", SqlDbType.VarChar, 50).Value = customerID;
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50).Value = serviceID;

                if (command.ExecuteNonQuery() != 1)
                    return "Invoice could not be generated.";
            }

            return "";
        }

        private string GenerateNotificationInTransaction(SqlConnection transactionConnection,SqlTransaction transaction, string serviceID)
        {
            string jobNumber = "";
            string workCompletedSummary = "";
            decimal amountDue = 0m;
            string customerID = "";

            using (SqlCommand command = new SqlCommand(
                @"SELECT TOP 1
                    sn.workPerformed,
                    i.jobNumberReference,
                    i.totalAmount,
                    i.customerID
                  FROM ServiceNote sn
                  INNER JOIN Invoice i ON sn.serviceID = i.serviceID
                  WHERE sn.serviceID = @serviceID
                  ORDER BY sn.serviceDate DESC;",
                transactionConnection, transaction))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50).Value = serviceID;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return "Notification could not be generated because the invoice or service note was not found.";

                    workCompletedSummary = reader["workPerformed"].ToString();
                    jobNumber = reader["jobNumberReference"].ToString();
                    amountDue = Convert.ToDecimal(reader["totalAmount"]);
                    customerID = reader["customerID"].ToString();
                }
            }

            using (SqlCommand command = new SqlCommand(
                @"INSERT INTO Notification
                    (jobNumber, workCompletedSummary, invoiceAmountDue, customerID)
                  VALUES
                    (@jobNumber, @workCompletedSummary, @invoiceAmountDue, @customerID);",
                transactionConnection, transaction))
            {
                command.Parameters.Add("@jobNumber", SqlDbType.VarChar, 100).Value = jobNumber;
                command.Parameters.Add("@workCompletedSummary", SqlDbType.VarChar, -1).Value = workCompletedSummary;
                command.Parameters.Add("@invoiceAmountDue", SqlDbType.Decimal).Value = amountDue;
                command.Parameters.Add("@customerID", SqlDbType.VarChar, 50).Value = customerID;

                if (command.ExecuteNonQuery() != 1)
                    return "Notification could not be generated.";
            }

            return "";
        }

        public bool IsServiceCollected(string serviceID, string[] exceptionOccur)
        {
            string sql = "SELECT serviceStatus FROM Service WHERE LTRIM(RTRIM(serviceID)) = @serviceID";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50).Value = serviceID.Trim();

                try
                {
                    if (connection.State == ConnectionState.Closed)
                    {
                        connection.Open();
                    }

                    object result = command.ExecuteScalar();

                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }

                    if (result == null || result == DBNull.Value)
                    {
                        return false;
                    }

                    return result.ToString().Trim().Equals(
                        "Collected",
                        StringComparison.OrdinalIgnoreCase
                    );
                }
                catch (Exception ex)
                {
                    if (connection.State != ConnectionState.Closed)
                    {
                        connection.Close();
                    }

                    exceptionOccur[0] = ex.Message;
                    return false;
                }
            }
        }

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

        public int Check_Completion_Status(string serviceID, string[] exception_case)
        {
            string sqlCommand = "SELECT serviceStatus FROM Service WHERE serviceID=@serviceID";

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
                    //  Record not found
                    if (result == null || result == DBNull.Value)
                    {
                        return -1; // No record found
                    }

                    string dbStatus = result.ToString();
                    int invoiceExist = Check_The_Invoice_Existance(serviceID, exception_case);

                    if (dbStatus == "Completed" && invoiceExist == 1)
                    {
                        return 1; // DB is Completed + Invoice Exists
                    }
                    if (dbStatus == "Collected" && invoiceExist == 1)
                    {
                        return 2; // DB is Collected + Invoice Exists
                    }
                    if (dbStatus == "Completed" && invoiceExist == -1)
                    {
                        return 3; // DB is Completed + NO Invoice (Edge case / Fallback)
                    }
                    if (dbStatus == "Collected" && invoiceExist == -1)
                    {
                        return 4; // DB is Collected + NO Invoice
                    }

                    // 3. Fallback for any other state (in progress, received, awaiting parts)
                    return 5; // DB is Not Completed/Collected + NO Invoice


                }
                catch (Exception ex)
                {
                    exception_case[0] = ex.Message;
                    return -11;//error
                }
            }

        }
        public int Check_The_Invoice_Existance(string serviceID, string[] exception_case)
        {
            string sqlCommand = "SELECT invoiceID FROM Invoice WHERE serviceID=@serviceID";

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
                        return 1;// an invoices exists

                    }
                    return -1;// there is no invoice

                }
                catch (Exception ex)
                {
                    exception_case[0] = ex.Message;
                    return -11;//error
                }
            }
        }
        public string GetServiceStatusByServiceID(string serviceID)
        {
            string status = "";

            string query = "SELECT serviceStatus FROM Service WHERE LTRIM(RTRIM(serviceID)) = @serviceID;";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50).Value = serviceID.Trim();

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
                    status = result.ToString().Trim();
                }
            }

            return status;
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
        // =====================================
        // CAPTURE SERVICE NOTE
        // =====================================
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
        public void LoadPreviousServiceNotes(string serviceID,Repeater rptPreviousNotes,Panel pnlNoPreviousNotes)
        {
            string query = "SELECT noteCode,guideline,observations,serviceDate,workPerformed,serviceID FROM ServiceNote WHERE serviceID = @serviceID ORDER BY serviceDate DESC";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@serviceID", serviceID);

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    DataTable notesTable = new DataTable();
                    adapter.Fill(notesTable);

                    pnlNoPreviousNotes.Visible = notesTable.Rows.Count == 0;
                    rptPreviousNotes.Visible = notesTable.Rows.Count > 0;

                    rptPreviousNotes.DataSource = notesTable;
                    rptPreviousNotes.DataBind();
                }
            }
        }
        public ServiceNote GetServiceNoteByCodeAndServiceID(string noteCode,string serviceID)
        {
            ServiceNote serviceNote = null;

            string query = "SELECT noteCode,guideline, observations,serviceDate,workPerformed, serviceID FROM ServiceNote WHERE LTRIM(RTRIM(noteCode)) = @noteCode AND LTRIM(RTRIM(serviceID)) = @serviceID";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add(
                    "@noteCode",
                    SqlDbType.VarChar,
                    50).Value = noteCode.Trim();

                command.Parameters.Add(
                    "@serviceID",
                    SqlDbType.VarChar,
                    50).Value = serviceID.Trim();

                if (connection.State == System.Data.ConnectionState.Closed)
                {
                    connection.Open();
                }

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        serviceNote = new ServiceNote
                        {
                            noteCode = reader["noteCode"] == DBNull.Value
                                ? ""
                                : reader["noteCode"].ToString().Trim(),

                            guideline = reader["guideline"] == DBNull.Value
                                ? ""
                                : reader["guideline"].ToString(),

                            observations = reader["observations"] == DBNull.Value
                                ? ""
                                : reader["observations"].ToString(),

                            workPerformed = reader["workPerformed"] == DBNull.Value
                                ? ""
                                : reader["workPerformed"].ToString(),

                            serviceID = reader["serviceID"] == DBNull.Value
                                ? ""
                                : reader["serviceID"].ToString().Trim(),

                            serviceDate = reader["serviceDate"] == DBNull.Value
                                ? DateTime.MinValue
                                : Convert.ToDateTime(reader["serviceDate"])
                        };
                    }
                }
            }

            return serviceNote;
        }


        // =====================================
        // RECORD PARTS USED
        // =====================================
        public void LinkDataList(DataList DataList_engine_parts, string[] exception_occur)
        {
            string sqlCommand = "SELECT partID, partName, unitCost, markupPercentage, quantityInHand FROM Part";

            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(command))
                {
                    DataTable dataTable = new DataTable();

                    try
                    {
                        if (connection.State == System.Data.ConnectionState.Closed)
                        {
                            connection.Open();
                        }
                        dataAdapter.Fill(dataTable);
                        DataList_engine_parts.DataSource = dataTable;
                        DataList_engine_parts.DataBind();
                        if (connection.State == System.Data.ConnectionState.Open)
                        {
                            connection.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        exception_occur[0] = ex.Message;
                    }
                }
            }

        }

        
        public int Record_Used_Parts(string partID,string docketID,string quantity, string[] exceptionOccur)
        {

            string[] outcome_of_Quantity = Quantity_CheckDB(partID, quantity).Split(',');
            if (outcome_of_Quantity[0] != "false")
            {
                if (connection.State == System.Data.ConnectionState.Closed)
                {
                    connection.Open();
                }
                SqlTransaction transaction = connection.BeginTransaction();
                try
                {
                    Decrease_Part_QuantityAtHand(partID, outcome_of_Quantity[1], transaction);
                    PartsUsedInsert(partID, docketID, quantity, transaction);
                    transaction.Commit();
                    return 1;
                }
                catch (Exception ex)
                {
                    try
                    {
                        transaction.Rollback();
                        exceptionOccur[0] = ex.Message;
                        return -11;
                    }
                    catch (Exception rollbackEx)
                    {
                        exceptionOccur[0] = rollbackEx.Message + ex.Message;
                        return -2;
                    }
                }
                finally
                {
                    if (connection != null && connection.State != System.Data.ConnectionState.Closed)
                    {
                        connection.Close();
                    }
                }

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
        private string Quantity_CheckDB(string partID, string quantity)
        {
            int databaseValue = 0;
            int newQuantity = 0;
            string query = "SELECT quantityInHand FROM Part WHERE partID =" + partID;

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                if (connection.State == System.Data.ConnectionState.Closed)
                {
                    connection.Open();
                }
                if (partID != "")
                {
                    object result = command.ExecuteScalar();
                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }
                    if (result != null && result != DBNull.Value)
                    {
                        databaseValue = Convert.ToInt32(result);
                        newQuantity = Convert.ToInt32(quantity);
                        if (newQuantity < databaseValue && newQuantity > 0)
                        {
                            int value = databaseValue - newQuantity;
                            return "true," + value;
                        }
                        else if (newQuantity > databaseValue || newQuantity < 0) return "false,1";

                    }
                }
                
                return "false,0";
            }
        }
        private void Decrease_Part_QuantityAtHand(string partID, string newQuantity, SqlTransaction transaction)//part of transaction
        {
            string sqlCommand = "UPDATE Part SET quantityInHand = @NewQuantity WHERE partID = @partID";

            using (SqlCommand command = new SqlCommand(sqlCommand, connection, transaction))
            {
                command.Parameters.AddWithValue("@NewQuantity", newQuantity);
                command.Parameters.AddWithValue("@partID", partID);
                command.ExecuteNonQuery();

            }

        }
        private void PartsUsedInsert(string partID, string docketID, string quantity, SqlTransaction transaction)//part of transaction
        {
            string sqlCommand = "INSERT into [PartUsed] VALUES (@docketID, @partID, @quantity)";
            using (SqlCommand command = new SqlCommand(sqlCommand, connection, transaction))
            {
                command.Parameters.AddWithValue("@partID", partID);
                command.Parameters.AddWithValue("@docketID", docketID);
                command.Parameters.AddWithValue("@quantity", quantity);
                command.ExecuteNonQuery();
            }
        }
        public DataTable GetDocketsWithPartsByServiceID(string serviceID)
        {
            DataTable docketsTable = new DataTable();

            string query = "SELECT ServiceDocket.docketID, ServiceDocket.serviceID, ServiceDocket.endDate FROM ServiceDocket WHERE LTRIM(RTRIM(ServiceDocket.serviceID)) = @serviceID AND EXISTS (SELECT 1 FROM PartUsed WHERE PartUsed.docketID = ServiceDocket.docketID) ORDER BY ServiceDocket.endDate DESC, ServiceDocket.docketID DESC;";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50).Value = serviceID.Trim();

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(docketsTable);
                }
            }

            return docketsTable;
        }
        public DataTable GetPartsByDocketID(string docketID)
        {
            DataTable partsTable = new DataTable();

            string query = "SELECT PartUsed.partID, PartUsed.quantityUsed, Part.partName, Part.unitCost FROM PartUsed INNER JOIN Part ON PartUsed.partID = Part.partID WHERE PartUsed.docketID = @docketID ORDER BY Part.partName;";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@docketID", SqlDbType.Int).Value = Convert.ToInt32(docketID);

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(partsTable);
                }
            }

            return partsTable;
        }
        public DataTable SearchPartsRecord(string searchTerm, string[] exceptionOccur)
        {
            string sqlCommand = @"
        SELECT
            partID              AS partID,
            partName            AS partName,
            unitCost            AS unitCost,
            markupPercentage    AS markupPercentage,
            quantityInHand      AS quantityInHand
        FROM Part
        WHERE partName LIKE @searchTerm
           OR CAST(partID AS VARCHAR(20)) LIKE @searchTerm
        ORDER BY partName";

            DataTable dataTable = new DataTable();

            try
            {
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.Add("@searchTerm", SqlDbType.VarChar, 100)
            .Value = "%" + (searchTerm ?? "") + "%";

                    if (connection.State == System.Data.ConnectionState.Open) { connection.Close(); }
                    if (connection.State == System.Data.ConnectionState.Closed) { connection.Open(); }
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dataTable);
                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
                return dataTable;
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return null;
            }
        }
        public bool UpdateServiceStatus(string serviceID, string newStatus)
        {
            string query = @"UPDATE Service SET serviceStatus = @serviceStatus, dateLastUpdated = SYSDATETIME() WHERE LTRIM(RTRIM(serviceID)) = @serviceID;";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@serviceStatus", SqlDbType.VarChar, 50).Value = newStatus.Trim();
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50).Value = serviceID.Trim();

                if (connection.State == System.Data.ConnectionState.Closed) { connection.Open(); }

                int rowsAffected = command.ExecuteNonQuery();

                return rowsAffected > 0;
            }
        }

        // =====================================
        // INVOICE
        // =====================================
        public void LoadServices(string serviceID, Repeater rptCategories)
        {

            //string sql = "SELECT * FROM ServiceDocket INNER JOIN Service ON Service.serviceID=ServiceDocket.serviceID WHERE serviceID=@serviceID";
            string sql = "SELECT docketID, servicePrice,serviceTypePerformed,problemSolved, problemEncountered FROM ServiceDocket WHERE serviceID=@serviceID";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@serviceID", serviceID);

                SqlDataAdapter data_adapter = new SqlDataAdapter(command);

                DataTable data_table = new DataTable();

                data_adapter.Fill(data_table);

                rptCategories.DataSource = data_table;

                rptCategories.DataBind();

            }
        }
        public void LoadPartsUsed(string docketID, Repeater rptPartsUSed)
        {
            string sql = "SELECT PartUsed.quantityUsed, Part.partName, Part.unitCost FROM Part INNER JOIN PartUsed ON PartUsed.partID=Part.partID WHERE PartUsed.docketID=@docketID";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@docketID", docketID);

                SqlDataAdapter data_adapter = new SqlDataAdapter(command);

                DataTable data_table = new DataTable();

                data_adapter.Fill(data_table);

                rptPartsUSed.DataSource = data_table;

                rptPartsUSed.DataBind();

            }
        }

        // ==========================================================
        // GET INVOICE FOR PAYMENT
        // ==========================================================
        public DataTable GetInvoiceForPayment(string invoiceID, string[] exceptionOccur)
        {
            string sqlCommand = @"SELECT i.invoiceID, i.totalAmount AS TotalAmount, i.isPayed AS IsPayed, i.method AS PaymentMethod, CASE WHEN i.isPayed = 1 THEN 'Paid' ELSE 'Unpaid' END AS Status
                          FROM Invoice i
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

        // UPDATE INVOICE PAYMENT STATUS
        public int UpdateInvoicePaymentStatus(string invoiceId, string isPayed, decimal amount, string method, string[] exceptionOccur)
        {
            string sqlCommand = @"UPDATE Invoice 
                          SET isPayed = @isPayed, 
                              amount = @amount,
                              method = @method
                          WHERE invoiceID = @invoiceID";

            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@isPayed", isPayed);
                command.Parameters.AddWithValue("@invoiceID", invoiceId);
                command.Parameters.AddWithValue("@amount", amount);
                command.Parameters.AddWithValue("@method", method);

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
