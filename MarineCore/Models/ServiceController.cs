using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace MarineCore.Models
{
    public class ServiceController
    {
        private static readonly string cs =
            ConfigurationManager.ConnectionStrings["MarineCoreDB"].ConnectionString;


        // ==========================================================
        // WORKFLOW HELPERS
        // ==========================================================

        public string GetServiceWorkflowStatus(string serviceID)
        {
            if (string.IsNullOrWhiteSpace(serviceID)) return "";

            const string query = @"
                SELECT serviceStatus
                FROM Service
                WHERE LTRIM(RTRIM(serviceID)) = @serviceID;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50)
                    .Value = serviceID.Trim();

                connection.Open();

                object result = command.ExecuteScalar();

                return result == null || result == DBNull.Value
                    ? ""
                    : result.ToString().Trim();
            }
        }


        public bool HasServiceDocket(string serviceID)
        {
            if (string.IsNullOrWhiteSpace(serviceID)) return false;

            const string query = @"
                SELECT COUNT(*)
                FROM ServiceDocket
                WHERE LTRIM(RTRIM(serviceID)) = @serviceID;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50)
                    .Value = serviceID.Trim();

                connection.Open();

                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }


        public bool HasPartsRecorded(string serviceID)
        {
            if (string.IsNullOrWhiteSpace(serviceID)) return false;

            const string query = @"
                SELECT COUNT(*)
                FROM PartUsed pu
                INNER JOIN ServiceDocket sd
                    ON pu.docketID = sd.docketID
                WHERE LTRIM(RTRIM(sd.serviceID)) = @serviceID;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50)
                    .Value = serviceID.Trim();

                connection.Open();

                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }


        public bool HasServiceNote(string serviceID)
        {
            if (string.IsNullOrWhiteSpace(serviceID)) return false;

            const string query = @"
                SELECT COUNT(*)
                FROM ServiceNote
                WHERE LTRIM(RTRIM(serviceID)) = @serviceID;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50)
                    .Value = serviceID.Trim();

                connection.Open();

                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }


        // ==========================================================
        // SERVICE — status and general lookup
        // ==========================================================

        public string GetServiceStatusByServiceID(string serviceID)
        {
            if (string.IsNullOrWhiteSpace(serviceID)) return "";

            const string query = @"
                SELECT serviceStatus
                FROM Service
                WHERE LTRIM(RTRIM(serviceID)) = @serviceID;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50)
                    .Value = serviceID.Trim();

                connection.Open();

                object result = command.ExecuteScalar();

                return result == null || result == DBNull.Value
                    ? ""
                    : result.ToString().Trim();
            }
        }


        public DataTable GetServicesByStatus(string serviceStatus)
        {
            DataTable servicesTable = new DataTable();

            string query = "SELECT * FROM Service";

            if (!string.IsNullOrWhiteSpace(serviceStatus))
            {
                query += " WHERE LTRIM(RTRIM(serviceStatus)) = @serviceStatus";
            }

            query += " ORDER BY dateReceived DESC;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                if (!string.IsNullOrWhiteSpace(serviceStatus))
                {
                    command.Parameters.Add("@serviceStatus", SqlDbType.VarChar, 50)
                        .Value = serviceStatus.Trim();
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(servicesTable);
                }
            }

            return servicesTable;
        }


        public DateTime? GetMinDateForServiceUpdate(string serviceID)
        {
            if (string.IsNullOrWhiteSpace(serviceID)) return null;

            const string sql = @"
                SELECT dateReceived, dateLastUpdated
                FROM Service
                WHERE LTRIM(RTRIM(serviceID)) = @serviceID;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50)
                    .Value = serviceID.Trim();

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return null;

                    DateTime? dateReceived = null;
                    DateTime? dateLastUpdated = null;

                    if (reader["dateReceived"] != DBNull.Value)
                        dateReceived = Convert.ToDateTime(reader["dateReceived"]);

                    if (reader["dateLastUpdated"] != DBNull.Value)
                        dateLastUpdated = Convert.ToDateTime(reader["dateLastUpdated"]);

                    return dateLastUpdated ?? dateReceived;
                }
            }
        }


        public bool UpdateServiceStatus(string serviceID, string newStatus)
        {
            if (string.IsNullOrWhiteSpace(serviceID)) return false;

            const string query = @"
                UPDATE Service
                SET serviceStatus = @serviceStatus,
                    dateLastUpdated = SYSDATETIME()
                WHERE LTRIM(RTRIM(serviceID)) = @serviceID;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@serviceStatus", SqlDbType.VarChar, 50)
                    .Value = newStatus.Trim();

                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50)
                    .Value = serviceID.Trim();

                connection.Open();

                return command.ExecuteNonQuery() > 0;
            }
        }

/*
        public bool TryIsServiceCollected(string serviceID, out OperationResult result)
        {
            result = OperationResult.Success();

            if (string.IsNullOrWhiteSpace(serviceID))
            {
                result = OperationResult.Failed("A service ID is required.");
                return false;
            }

            const string sql = @"
        SELECT serviceStatus
        FROM Service
        WHERE LTRIM(RTRIM(serviceID)) = @serviceID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(cs))
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50)
                        .Value = serviceID.Trim();

                    connection.Open();

                    object dbResult = command.ExecuteScalar();

                    if (dbResult == null || dbResult == DBNull.Value)
                    {
                        return false;
                    }

                    return dbResult.ToString().Trim().Equals(
                        "Collected", StringComparison.OrdinalIgnoreCase);
                }
            }
            catch (Exception ex)
            {
                result = OperationResult.ExceptionResult(
                    -2, "Could not determine the service status.", ex);
                return false;
            }
        }

        
         OperationResult result;

bool isCollected = serviceController.TryIsServiceCollected(
    serviceID, out result);

if (!result.IsSuccess)
{
    ShowWorkflowPopup(
        string.IsNullOrWhiteSpace(result.Message)
            ? "Could not determine the service status."
            : result.Message);
    return;
}

if (isCollected)
{
    // blocked
}
          
          
          
          
         
         *
          
         

        public int Check_Completion_Status(string serviceID, string[] exception_case)
        {
            const string sqlCommand = @"
                SELECT serviceStatus
                FROM Service
                WHERE serviceID = @serviceID;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@serviceID", serviceID);

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value) return -1;

                    string dbStatus = result.ToString();

                    int invoiceExist = Check_The_Invoice_Existance(serviceID, exception_case);

                    if (dbStatus == "Completed" && invoiceExist == 1) return 1;
                    if (dbStatus == "Collected" && invoiceExist == 1) return 2;
                    if (dbStatus == "Completed" && invoiceExist == -1) return 3;
                    if (dbStatus == "Collected" && invoiceExist == -1) return 4;

                    return 5;
                }
                catch (Exception ex)
                {
                    exception_case[0] = ex.Message;
                    return -11;
                }
            }
        }


        public int Check_The_Invoice_Existance(string serviceID, string[] exception_case)
        {
            const string sqlCommand = @"
                SELECT invoiceID
                FROM Invoice
                WHERE serviceID = @serviceID;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@serviceID", serviceID);

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    return result != null && result != DBNull.Value ? 1 : -1;
                }
                catch (Exception ex)
                {
                    exception_case[0] = ex.Message;
                    return -11;
                }
            }
        }*/


        public OperationResult ProcessServiceStatusUpdate(ServiceStatusUpdate update)
        {
            if (update == null)
            {
                return OperationResult.Failed("The service update data is missing.");
            }

            if (string.IsNullOrWhiteSpace(update.ServiceID))
            {
                return OperationResult.Failed("A service ID is required.");
            }

            update.ServiceID = update.ServiceID.Trim();
            update.ServiceStatus = update.ServiceStatus == null
                ? ""
                : update.ServiceStatus.Trim();

            // Simple path: any status that isn't Completed or Collected
            if (!string.Equals(update.ServiceStatus, "Completed",
                    StringComparison.OrdinalIgnoreCase)
                &&
                !string.Equals(update.ServiceStatus, "Collected",
                    StringComparison.OrdinalIgnoreCase))
            {
                return UpdateServiceStatusOnly(update);
            }

            // Complex path: Completed or Collected — run inside a transaction
            using (SqlConnection transactionConnection = new SqlConnection(cs))
            {
                transactionConnection.Open();

                using (SqlTransaction transaction = transactionConnection.BeginTransaction())
                {
                    try
                    {
                        string currentStatus = "";
                        bool invoiceExists = false;

                        // ---- 1. Read current status ----
                        using (SqlCommand command = new SqlCommand(
                            "SELECT serviceStatus FROM Service WHERE LTRIM(RTRIM(serviceID)) = @serviceID;",
                            transactionConnection, transaction))
                        {
                            command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50)
                                .Value = update.ServiceID;

                            object result = command.ExecuteScalar();

                            if (result == null || result == DBNull.Value)
                            {
                                transaction.Rollback();
                                return OperationResult.Failed(
                                    "The service could not be found.");
                            }

                            currentStatus = result.ToString().Trim();
                        }

                        // ---- 2. Check if an invoice already exists ----
                        using (SqlCommand command = new SqlCommand(
                            "SELECT COUNT(1) FROM Invoice WHERE serviceID = @serviceID;",
                            transactionConnection, transaction))
                        {
                            command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50)
                                .Value = update.ServiceID;

                            invoiceExists = Convert.ToInt32(command.ExecuteScalar()) > 0;
                        }

                        // ---- 3. Already Collected: no more changes allowed ----
                        if (currentStatus.Equals("Collected",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            transaction.Rollback();
                            return OperationResult.Failed(
                                "Action Blocked: This service has already been Collected. It can no longer be changed.");
                        }

                        // ---- 4. Already Completed + invoice exists ----
                        //         Only "Collected" is allowed; keep the existing invoice.
                        if (currentStatus.Equals("Completed",
                                StringComparison.OrdinalIgnoreCase)
                            && invoiceExists)
                        {
                            if (!update.ServiceStatus.Equals("Collected",
                                    StringComparison.OrdinalIgnoreCase))
                            {
                                transaction.Rollback();
                                return OperationResult.Failed(
                                    "The status of the service is already Completed and the invoice already exists.");
                            }

                            UpdateServiceStatusInTransaction(
                                transactionConnection, transaction,
                                update.ServiceID, update.DateUpdated, "Collected");

                            transaction.Commit();

                            return OperationResult.SuccessWithCode(
                                3,
                                "Status successfully updated to Collected. The existing invoice remains unchanged.");
                        }

                        // ---- 5. Prerequisites for Completed/Collected ----
                        string prerequisiteError = CheckServiceCompletionPrerequisites(
                            transactionConnection, transaction, update.ServiceID);

                        if (!string.IsNullOrWhiteSpace(prerequisiteError))
                        {
                            transaction.Rollback();
                            return OperationResult.PrerequisiteFailed(
                                "Action Blocked: " + prerequisiteError);
                        }

                        // ---- 6. Update the status ----
                        UpdateServiceStatusInTransaction(
                            transactionConnection, transaction,
                            update.ServiceID, update.DateUpdated, update.ServiceStatus);

                        // ---- 7. Generate the invoice if it doesn't exist yet ----
                        if (!invoiceExists)
                        {
                            string invoiceError = GenerateInvoiceInTransaction(
                                transactionConnection, transaction,
                                update.ServiceID, update.ServiceID, update.InvoiceDate);

                            if (!string.IsNullOrWhiteSpace(invoiceError))
                            {
                                transaction.Rollback();
                                return OperationResult.Failed(invoiceError);
                            }
                        }

                        // ---- 8. Generate the notification ----
                        string notificationError = GenerateNotificationInTransaction(
                            transactionConnection, transaction, update.ServiceID);

                        if (!string.IsNullOrWhiteSpace(notificationError))
                        {
                            transaction.Rollback();
                            return OperationResult.Failed(notificationError);
                        }

                        // ---- 9. Commit ----
                        transaction.Commit();

                        string successMessage = update.ServiceStatus.Equals("Collected",
                            StringComparison.OrdinalIgnoreCase)
                                ? "Service successfully updated to Collected. Invoice and notification successfully generated."
                                : "Service successfully updated to Completed. Invoice and notification successfully generated.";

                        return OperationResult.Success(successMessage);
                    }
                    catch (Exception ex)
                    {
                        try { transaction.Rollback(); } catch { }

                        return OperationResult.ExceptionResult(
                            -1,
                            "Something went wrong. All changes were rolled back.",
                            ex);
                    }
                }
            }
        }


        private OperationResult UpdateServiceStatusOnly(ServiceStatusUpdate update)
        {
            using (SqlConnection transactionConnection = new SqlConnection(cs))
            {
                transactionConnection.Open();

                using (SqlTransaction transaction = transactionConnection.BeginTransaction())
                {
                    try
                    {
                        UpdateServiceStatusInTransaction(
                            transactionConnection, transaction,
                            update.ServiceID, update.DateUpdated, update.ServiceStatus);

                        transaction.Commit();

                        return OperationResult.SuccessWithCode(
                            2, "Service status updated successfully.");
                    }
                    catch (Exception ex)
                    {
                        try { transaction.Rollback(); } catch { }

                        return OperationResult.ExceptionResult(
                            -1,
                            "Something went wrong. The status was not updated.",
                            ex);
                    }
                }
            }
        }


        private void UpdateServiceStatusInTransaction(
    SqlConnection transactionConnection,
    SqlTransaction transaction,
    string serviceID,
    DateTime dateUpdated,
    string serviceStatus)
        {
            const string sql = @"
        UPDATE Service
        SET dateLastUpdated = @updateDate,
            serviceStatus = @serviceStatus
        WHERE LTRIM(RTRIM(serviceID)) = @serviceID;";

            using (SqlCommand command = new SqlCommand(sql, transactionConnection, transaction))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50)
                    .Value = serviceID;

                command.Parameters.Add("@updateDate", SqlDbType.DateTime)
                    .Value = dateUpdated;

                command.Parameters.Add("@serviceStatus", SqlDbType.VarChar, 50)
                    .Value = serviceStatus;

                if (command.ExecuteNonQuery() != 1)
                {
                    throw new Exception("The service status could not be updated.");
                }
            }
        }


        private string CheckServiceCompletionPrerequisites(
            SqlConnection transactionConnection,
            SqlTransaction transaction,
            string serviceID)
        {
            bool docketExists = false;
            bool partExists = false;
            bool noteExists = false;

            using (SqlCommand command = new SqlCommand(
                "SELECT CASE WHEN EXISTS (SELECT 1 FROM ServiceDocket WHERE serviceID = @serviceID) THEN 1 ELSE 0 END;",
                transactionConnection, transaction))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50).Value = serviceID;
                docketExists = Convert.ToInt32(command.ExecuteScalar()) == 1;
            }

            using (SqlCommand command = new SqlCommand(
                "SELECT CASE WHEN EXISTS (SELECT 1 FROM PartUsed pu INNER JOIN ServiceDocket sd ON pu.docketID = sd.docketID WHERE sd.serviceID = @serviceID) THEN 1 ELSE 0 END;",
                transactionConnection, transaction))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50).Value = serviceID;
                partExists = Convert.ToInt32(command.ExecuteScalar()) == 1;
            }

            using (SqlCommand command = new SqlCommand(
                "SELECT CASE WHEN EXISTS (SELECT 1 FROM ServiceNote WHERE serviceID = @serviceID) THEN 1 ELSE 0 END;",
                transactionConnection, transaction))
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


        private string GenerateInvoiceInTransaction(
            SqlConnection transactionConnection,
            SqlTransaction transaction,
            string serviceID,
            string jobRefNum,
            DateTime invoiceDate)
        {
            string customerID = "";
            decimal servicePrice = 0m;
            decimal partPrice = 0m;

            using (SqlCommand command = new SqlCommand(
                "SELECT customerID FROM ServiceRequest WHERE serviceID = @serviceID;",
                transactionConnection, transaction))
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
                command.Parameters.Add("@invoiceDate", SqlDbType.Date).Value = invoiceDate;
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


        private string GenerateNotificationInTransaction(
            SqlConnection transactionConnection,
            SqlTransaction transaction,
            string serviceID)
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


        // ==========================================================
        // SERVICE DOCKET
        // ==========================================================

        public OperationResult OpenServiceDocket(ServiceDocket docket,int totalHours)
        {
            if (docket == null)
            {
                return OperationResult.Failed("The docket data is missing.");
            }

            if (string.IsNullOrWhiteSpace(docket.serviceID))
            {
                return OperationResult.Failed("A service ID is required.");
            }

            const string sqlCommand = @"
        INSERT INTO ServiceDocket
        VALUES
        (@problemEncountered, @serviceID, @startDate,
         @probSolved, @endDate, @totalTime, @servicePrice, @serviceType);";

            try
            {
                using (SqlConnection connection = new SqlConnection(cs))
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.AddWithValue("@serviceID", docket.serviceID);
                    command.Parameters.AddWithValue("@problemEncountered",
                        string.IsNullOrWhiteSpace(docket.problemEncountered)
                            ? (object)DBNull.Value
                            : docket.problemEncountered);

                    command.Parameters.AddWithValue("@startDate", DateTime.Today);

                    command.Parameters.AddWithValue("@probSolved",
                        string.IsNullOrWhiteSpace(docket.problemSolved)
                            ? (object)DBNull.Value
                            : docket.problemSolved);

                    command.Parameters.AddWithValue("@endDate",
                        docket.dateFinished.HasValue
                            ? (object)docket.dateFinished.Value
                            : DBNull.Value);

                    command.Parameters.AddWithValue("@serviceType",
                        string.IsNullOrWhiteSpace(docket.serviceTypePerformed)
                            ? (object)DBNull.Value
                            : docket.serviceTypePerformed);

                    command.Parameters.Add("@servicePrice", SqlDbType.Decimal).Value =
                        docket.servicePrice.HasValue
                            ? (object)docket.servicePrice.Value
                            : DBNull.Value;

                    command.Parameters.AddWithValue("@totalTime", totalHours);

                    connection.Open();

                    int rows = command.ExecuteNonQuery();

                    if (rows == 1)
                    {
                        return OperationResult.Success("Service docket created successfully.");
                    }

                    return OperationResult.Failed("The service docket could not be created.");
                }
            }
            catch (Exception ex)
            {
                return OperationResult.ExceptionResult(
                    -2, "The service docket could not be created.", ex);
            }
        }


        public DataTable GetDocketsByServiceID(string serviceID)
        {
            DataTable docketTable = new DataTable();

            const string query = @"
                SELECT docketID, problemEncountered, serviceID, startedDate,
                       problemSolved, endDate, totalTime, servicePrice,
                       serviceTypePerformed
                FROM ServiceDocket
                WHERE LTRIM(RTRIM(serviceID)) = @serviceID
                ORDER BY endDate DESC;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50)
                    .Value = serviceID.Trim();

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(docketTable);
                }
            }

            return docketTable;
        }


        public ServiceDocket GetDocketByCodeAndServiceID(string docketCode, string serviceID)
        {
            ServiceDocket docket = null;

            const string query = @"
                SELECT docketID, problemEncountered, serviceID, startedDate,
                       problemSolved, endDate, totalTime, servicePrice,
                       serviceTypePerformed
                FROM ServiceDocket
                WHERE LOWER(LTRIM(RTRIM(docketID))) = LOWER(@docketID)
                  AND LOWER(LTRIM(RTRIM(serviceID))) = LOWER(@serviceID);";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@docketID", SqlDbType.VarChar, 50)
                    .Value = docketCode.Trim();

                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50)
                    .Value = serviceID.Trim();

                connection.Open();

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
            }

            return docket;
        }


        public OperationResult LinkDataList(DataList dataList)
        {
            if (dataList == null)
            {
                return OperationResult.Failed("The target data list is missing.");
            }

            const string sqlCommand = @"
    SELECT partID, partName, unitCost, markupPercentage, quantityInHand,
           partPictureFileName
    FROM Part;";

            try
            {
                using (SqlConnection connection = new SqlConnection(cs))
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(command))
                {
                    DataTable dataTable = new DataTable();

                    connection.Open();
                    dataAdapter.Fill(dataTable);

                    dataList.DataSource = dataTable;
                    dataList.DataBind();

                    return OperationResult.Success();
                }
            }
            catch (Exception ex)
            {
                return OperationResult.ExceptionResult(
                    -2, "Could not load the parts list.", ex);
            }
        }


        public OperationResult RecordUsedPart(PartUsed partUsed)
        {
            if (partUsed == null)
            {
                return OperationResult.Failed("The part data is missing.");
            }

            if (string.IsNullOrWhiteSpace(partUsed.PartID))
            {
                return OperationResult.Failed("A part ID is required.");
            }

            if (string.IsNullOrWhiteSpace(partUsed.DocketID))
            {
                return OperationResult.Failed("A docket ID is required.");
            }

            if (partUsed.QuantityUsed <= 0)
            {
                return OperationResult.Failed("The quantity must be greater than zero.");
            }

            // Check current stock and compute the new value
            int currentStock;
            OperationResult stockResult = GetPartStock(partUsed.PartID, out currentStock);

            if (stockResult != null)
            {
                // GetPartStock returned an error result
                return stockResult;
            }

            if (partUsed.QuantityUsed > currentStock)
            {
                return OperationResult.PrerequisiteFailed(
                    "Insufficient stock. Available: " + currentStock +
                    ", requested: " + partUsed.QuantityUsed + ".");
            }

            int newStock = currentStock - partUsed.QuantityUsed;

            // Run the update and insert in one transaction
            try
            {
                using (SqlConnection connection = new SqlConnection(cs))
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            DecreasePartStock(
                                connection, transaction,
                                partUsed.PartID, newStock);

                            UpsertPartUsed(
    connection, transaction,
    partUsed.DocketID, partUsed.PartID, partUsed.QuantityUsed);

                            transaction.Commit();

                            return OperationResult.Success(
                                "Used part recorded successfully.");
                        }
                        catch (Exception ex)
                        {
                            try { transaction.Rollback(); } catch { }

                            return OperationResult.ExceptionResult(
                                -11,
                                "Recording the part failed and all changes were rolled back.",
                                ex);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return OperationResult.ExceptionResult(
                    -2, "Recording the part failed.", ex);
            }
        }


        private OperationResult GetPartStock(string partID, out int stock)
        {
            stock = 0;

            const string query = @"
        SELECT quantityInHand
        FROM Part
        WHERE partID = @partID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(cs))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@partID", SqlDbType.Int)
                        .Value = Convert.ToInt32(partID);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        return OperationResult.PrerequisiteFailed(
                            "The part could not be found.");
                    }

                    stock = Convert.ToInt32(result);

                    return null; // success — out-param holds the value
                }
            }
            catch (Exception ex)
            {
                return OperationResult.ExceptionResult(
                    -2, "Could not read the part stock.", ex);
            }
        }


        private void DecreasePartStock(
            SqlConnection connection,
            SqlTransaction transaction,
            string partID,
            int newStock)
        {
            const string sqlCommand = @"
        UPDATE Part
        SET quantityInHand = @NewQuantity
        WHERE partID = @partID;";

            using (SqlCommand command = new SqlCommand(sqlCommand, connection, transaction))
            {
                command.Parameters.AddWithValue("@NewQuantity", newStock);

                command.Parameters.Add("@partID", SqlDbType.Int)
                    .Value = Convert.ToInt32(partID);

                command.ExecuteNonQuery();
            }
        }


        private void UpsertPartUsed(
    SqlConnection connection,
    SqlTransaction transaction,
    string docketID,
    string partID,
    int quantity)
        {
            const string sqlCommand = @"
        IF EXISTS (
            SELECT 1
            FROM PartUsed
            WHERE docketID = @docketID
              AND partID = @partID
        )
        BEGIN
            UPDATE PartUsed
            SET quantityUsed = quantityUsed + @quantity
            WHERE docketID = @docketID
              AND partID = @partID;
        END
        ELSE
        BEGIN
            INSERT INTO PartUsed (docketID, partID, quantityUsed)
            VALUES (@docketID, @partID, @quantity);
        END";

            using (SqlCommand command = new SqlCommand(sqlCommand, connection, transaction))
            {
                command.Parameters.AddWithValue("@docketID", docketID);

                command.Parameters.Add("@partID", SqlDbType.Int)
                    .Value = Convert.ToInt32(partID);

                command.Parameters.AddWithValue("@quantity", quantity);

                command.ExecuteNonQuery();
            }
        }


        public DataTable GetDocketsWithPartsByServiceID(string serviceID)
        {
            DataTable docketsTable = new DataTable();

            const string query = @"
                SELECT ServiceDocket.docketID,
                       ServiceDocket.serviceID,
                       ServiceDocket.endDate
                FROM ServiceDocket
                WHERE LTRIM(RTRIM(ServiceDocket.serviceID)) = @serviceID
                  AND EXISTS (
                        SELECT 1
                        FROM PartUsed
                        WHERE PartUsed.docketID = ServiceDocket.docketID
                  )
                ORDER BY ServiceDocket.endDate DESC,
                         ServiceDocket.docketID DESC;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50)
                    .Value = serviceID.Trim();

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

            const string query = @"
                SELECT PartUsed.partID,
                       PartUsed.quantityUsed,
                       Part.partName,
                       Part.unitCost
                FROM PartUsed
                INNER JOIN Part ON PartUsed.partID = Part.partID
                WHERE PartUsed.docketID = @docketID
                ORDER BY Part.partName;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@docketID", SqlDbType.Int)
                    .Value = Convert.ToInt32(docketID);

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(partsTable);
                }
            }

            return partsTable;
        }


        public DataTable SearchPartsRecord(string searchTerm,out OperationResult result)
        {
            const string sqlCommand = @"
        SELECT
            partID              AS partID,
            partName            AS partName,
            unitCost            AS unitCost,
            markupPercentage    AS markupPercentage,
            quantityInHand      AS quantityInHand,
            partPictureFileName AS partPictureFileName
        FROM Part
        WHERE partName LIKE @searchTerm
           OR CAST(partID AS VARCHAR(20)) LIKE @searchTerm
        ORDER BY partName;";

            DataTable dataTable = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(cs))
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.Add("@searchTerm", SqlDbType.VarChar, 100).Value = "%" + (searchTerm ?? "") + "%";

                    connection.Open();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }
                }

                result = OperationResult.Success();
                return dataTable;
            }
            catch (Exception ex)
            {
                result = OperationResult.ExceptionResult(-2, "Could not search for parts.", ex);
                return null;
            }
        }



        public OperationResult CaptureServiceNote(ServiceNote note)
        {
            if (note == null)
            {
                return OperationResult.Failed("The service note data is missing.");
            }

            if (string.IsNullOrWhiteSpace(note.serviceID))
            {
                return OperationResult.Failed("A service ID is required.");
            }

            if (note.serviceDate == DateTime.MinValue)
            {
                return OperationResult.Failed("A service note date is required.");
            }

            const string sqlCommand = @"
        INSERT INTO ServiceNote
        VALUES (@guidelines, @observations, @serviceNoteDate,
                @workPerformed, @serviceID);";

            try
            {
                using (SqlConnection connection = new SqlConnection(cs))
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.AddWithValue("@serviceID", note.serviceID);

                    command.Parameters.AddWithValue("@serviceNoteDate",
                        note.serviceDate);

                    command.Parameters.AddWithValue("@observations",
                        string.IsNullOrWhiteSpace(note.observations)
                            ? (object)DBNull.Value
                            : note.observations);

                    command.Parameters.AddWithValue("@guidelines",
                        string.IsNullOrWhiteSpace(note.guideline)
                            ? (object)DBNull.Value
                            : note.guideline);

                    command.Parameters.AddWithValue("@workPerformed",
                        string.IsNullOrWhiteSpace(note.workPerformed)
                            ? (object)DBNull.Value
                            : note.workPerformed);

                    connection.Open();

                    int rows = command.ExecuteNonQuery();

                    if (rows == 1)
                    {
                        return OperationResult.Success(
                            "Service Note captured successfully");
                    }

                    return OperationResult.Failed(
                        "The service note could not be captured.");
                }
            }
            catch (Exception ex)
            {
                return OperationResult.ExceptionResult(
                    -2, "The service note could not be captured.", ex);
            }
        }


        public void LoadPreviousServiceNotes(
            string serviceID,
            Repeater rptPreviousNotes,
            Panel pnlNoPreviousNotes)
        {
            const string query = @"
                SELECT noteCode, guideline, observations, serviceDate,
                       workPerformed, serviceID
                FROM ServiceNote
                WHERE serviceID = @serviceID
                ORDER BY serviceDate DESC;";

            using (SqlConnection connection = new SqlConnection(cs))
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


        public ServiceNote GetServiceNoteByCodeAndServiceID(string noteCode, string serviceID)
        {
            ServiceNote serviceNote = null;

            const string query = @"
                SELECT noteCode, guideline, observations, serviceDate,
                       workPerformed, serviceID
                FROM ServiceNote
                WHERE LTRIM(RTRIM(noteCode)) = @noteCode
                  AND LTRIM(RTRIM(serviceID)) = @serviceID;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@noteCode", SqlDbType.VarChar, 50)
                    .Value = noteCode.Trim();

                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50)
                    .Value = serviceID.Trim();

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        serviceNote = new ServiceNote
                        {
                            noteCode = reader["noteCode"] == DBNull.Value
                                ? "" : reader["noteCode"].ToString().Trim(),

                            guideline = reader["guideline"] == DBNull.Value
                                ? "" : reader["guideline"].ToString(),

                            observations = reader["observations"] == DBNull.Value
                                ? "" : reader["observations"].ToString(),

                            workPerformed = reader["workPerformed"] == DBNull.Value
                                ? "" : reader["workPerformed"].ToString(),

                            serviceID = reader["serviceID"] == DBNull.Value
                                ? "" : reader["serviceID"].ToString().Trim(),

                            serviceDate = reader["serviceDate"] == DBNull.Value
                                ? DateTime.MinValue
                                : Convert.ToDateTime(reader["serviceDate"])
                        };
                    }
                }
            }

            return serviceNote;
        }


        // ==========================================================
        // INVOICE
        // ==========================================================

        public void LoadServices(string serviceID, Repeater rptCategories)
        {
            const string sql = @"
                SELECT docketID, servicePrice, serviceTypePerformed,
                       problemSolved, problemEncountered
                FROM ServiceDocket
                WHERE serviceID = @serviceID;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@serviceID", serviceID);

                using (SqlDataAdapter data_adapter = new SqlDataAdapter(command))
                {
                    DataTable data_table = new DataTable();
                    data_adapter.Fill(data_table);

                    rptCategories.DataSource = data_table;
                    rptCategories.DataBind();
                }
            }
        }


        public void LoadPartsUsed(string docketID, Repeater rptPartsUSed)
        {
            const string sql = @"
                SELECT PartUsed.quantityUsed, Part.partName, Part.unitCost
                FROM Part
                INNER JOIN PartUsed ON PartUsed.partID = Part.partID
                WHERE PartUsed.docketID = @docketID;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@docketID", docketID);

                using (SqlDataAdapter data_adapter = new SqlDataAdapter(command))
                {
                    DataTable data_table = new DataTable();
                    data_adapter.Fill(data_table);

                    rptPartsUSed.DataSource = data_table;
                    rptPartsUSed.DataBind();
                }
            }
        }


        public DataTable GetInvoiceForPayment(
    string invoiceID,
    out OperationResult result)
        {
            const string sqlCommand = @"
        SELECT i.invoiceID,
               i.totalAmount AS TotalAmount,
               i.isPayed AS IsPayed,
               i.method AS PaymentMethod,
               CASE WHEN i.isPayed = 1 THEN 'Paid' ELSE 'Unpaid' END AS Status
        FROM Invoice i
        WHERE i.invoiceID = @invoiceID;";

            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(cs))
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.AddWithValue("@invoiceID", invoiceID);

                    connection.Open();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }

                result = OperationResult.Success();
                return dt;
            }
            catch (Exception ex)
            {
                result = OperationResult.ExceptionResult(
                    -2, "Could not load the invoice for payment.", ex);
                return null;
            }
        }


        public OperationResult UpdateInvoicePaymentStatus(InvoicePayment payment)
        {
            if (payment == null)
            {
                return OperationResult.Failed("The payment data is missing.");
            }

            if (payment.InvoiceID <= 0)
            {
                return OperationResult.Failed("An invoice ID is required.");
            }

            if (string.IsNullOrWhiteSpace(payment.Method))
            {
                return OperationResult.Failed("A payment method is required.");
            }

            const string sqlCommand = @"
        UPDATE Invoice
        SET isPayed = @isPayed,
            amount = @amount,
            method = @method
        WHERE invoiceID = @invoiceID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(cs))
                using (SqlCommand command = new SqlCommand(sqlCommand, connection))
                {
                    command.Parameters.Add("@isPayed", SqlDbType.Bit)
                        .Value = payment.IsPayed ? 1 : 0;

                    command.Parameters.Add("@invoiceID", SqlDbType.Int)
                        .Value = payment.InvoiceID;

                    command.Parameters.Add("@amount", SqlDbType.Decimal)
                        .Value = payment.Amount;

                    command.Parameters.Add("@method", SqlDbType.VarChar, 50)
                        .Value = payment.Method.Trim();

                    connection.Open();

                    int rows = command.ExecuteNonQuery();

                    if (rows == 1)
                    {
                        return OperationResult.Success("Payment recorded successfully.");
                    }

                    return OperationResult.Failed("The payment could not be recorded.");
                }
            }
            catch (Exception ex)
            {
                return OperationResult.ExceptionResult(
                    -2, "The payment could not be recorded.", ex);
            }
        }
        public OperationResult GetDocketsForDropdown(
    string serviceID,
    out DataTable dockets)
        {
            dockets = new DataTable();

            if (string.IsNullOrWhiteSpace(serviceID))
            {
                return OperationResult.Failed("A service ID is required.");
            }

            const string query = @"
        SELECT
            docketID,
            CONCAT('Docket ', docketID, ' - ', serviceTypePerformed) AS docketDisplay
        FROM ServiceDocket
        WHERE LTRIM(RTRIM(serviceID)) = @serviceID
        ORDER BY docketID DESC;";

            try
            {
                using (SqlConnection connection = new SqlConnection(cs))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50)
                        .Value = serviceID.Trim();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dockets);
                    }
                }

                return OperationResult.Success();
            }
            catch (Exception ex)
            {
                return OperationResult.ExceptionResult(
                    -2, "Could not load the dockets for this service.", ex);
            }
        }
    }
}