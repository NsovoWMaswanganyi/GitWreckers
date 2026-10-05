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


        public bool IsServiceCollected(string serviceID, string[] exceptionOccur)
        {
            const string sql = @"
                SELECT serviceStatus
                FROM Service
                WHERE LTRIM(RTRIM(serviceID)) = @serviceID;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50)
                    .Value = serviceID.Trim();

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value) return false;

                    return result.ToString().Trim().Equals(
                        "Collected", StringComparison.OrdinalIgnoreCase);
                }
                catch (Exception ex)
                {
                    exceptionOccur[0] = ex.Message;
                    return false;
                }
            }
        }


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
        }


        // ==========================================================
        // SERVICE — status update with invoice / notification
        // ==========================================================

        public int ProcessServiceStatusUpdate(
            string serviceID,
            string dateUpdated,
            string timeUpdate,
            string serviceStatus,
            string invoiceDate,
            string[] message)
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
                return UpdateServiceStatusOnly(
                    serviceID, dateUpdated, timeUpdate, serviceStatus, message);
            }

            using (SqlConnection transactionConnection = new SqlConnection(cs))
            {
                transactionConnection.Open();

                using (SqlTransaction transaction = transactionConnection.BeginTransaction())
                {
                    try
                    {
                        string currentStatus = "";
                        bool invoiceExists = false;

                        using (SqlCommand command = new SqlCommand(
                            "SELECT serviceStatus FROM Service WHERE LTRIM(RTRIM(serviceID)) = @serviceID;",
                            transactionConnection, transaction))
                        {
                            command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50)
                                .Value = serviceID;

                            object result = command.ExecuteScalar();

                            if (result == null || result == DBNull.Value)
                            {
                                message[0] = "The service could not be found.";
                                transaction.Rollback();
                                return -1;
                            }

                            currentStatus = result.ToString().Trim();
                        }

                        using (SqlCommand command = new SqlCommand(
                            "SELECT COUNT(1) FROM Invoice WHERE serviceID = @serviceID;",
                            transactionConnection, transaction))
                        {
                            command.Parameters.Add("@serviceID", SqlDbType.VarChar, 50)
                                .Value = serviceID;

                            invoiceExists = Convert.ToInt32(command.ExecuteScalar()) > 0;
                        }

                        if (currentStatus.Equals("Collected", StringComparison.OrdinalIgnoreCase))
                        {
                            transaction.Rollback();
                            message[0] = "Action Blocked: This service has already been Collected. It can no longer be changed.";
                            return -1;
                        }

                        if (currentStatus.Equals("Completed", StringComparison.OrdinalIgnoreCase) && invoiceExists)
                        {
                            if (!serviceStatus.Equals("Collected", StringComparison.OrdinalIgnoreCase))
                            {
                                transaction.Rollback();
                                message[0] = "The status of the service is already Completed and the invoice already exists.";
                                return -1;
                            }

                            UpdateServiceStatusInTransaction(
                                transactionConnection, transaction,
                                serviceID, dateUpdated, timeUpdate, "Collected");

                            transaction.Commit();
                            return 3;
                        }

                        string prerequisiteError = CheckServiceCompletionPrerequisites(
                            transactionConnection, transaction, serviceID);

                        if (!string.IsNullOrWhiteSpace(prerequisiteError))
                        {
                            transaction.Rollback();
                            message[0] = "Action Blocked: " + prerequisiteError;
                            return 0;
                        }

                        UpdateServiceStatusInTransaction(
                            transactionConnection, transaction,
                            serviceID, dateUpdated, timeUpdate, serviceStatus);

                        if (!invoiceExists)
                        {
                            string invoiceError = GenerateInvoiceInTransaction(
                                transactionConnection, transaction,
                                serviceID, serviceID, invoiceDate);

                            if (!string.IsNullOrWhiteSpace(invoiceError))
                            {
                                transaction.Rollback();
                                message[0] = invoiceError;
                                return -1;
                            }
                        }

                        string notificationError = GenerateNotificationInTransaction(
                            transactionConnection, transaction, serviceID);

                        if (!string.IsNullOrWhiteSpace(notificationError))
                        {
                            transaction.Rollback();
                            message[0] = notificationError;
                            return -1;
                        }

                        transaction.Commit();
                        return 1;
                    }
                    catch (Exception ex)
                    {
                        try { transaction.Rollback(); } catch { }

                        message[0] = "Something went wrong. All changes were rolled back. " + ex.Message;
                        return -1;
                    }
                }
            }
        }


        private int UpdateServiceStatusOnly(
            string serviceID,
            string dateUpdated,
            string timeUpdate,
            string serviceStatus,
            string[] message)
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
                            serviceID, dateUpdated, timeUpdate, serviceStatus);

                        transaction.Commit();

                        message[0] = "Service status updated successfully.";
                        return 2;
                    }
                    catch (Exception ex)
                    {
                        try { transaction.Rollback(); } catch { }

                        message[0] = "Something went wrong. The status was not updated. " + ex.Message;
                        return -1;
                    }
                }
            }
        }


        private void UpdateServiceStatusInTransaction(
            SqlConnection transactionConnection,
            SqlTransaction transaction,
            string serviceID,
            string dateUpdated,
            string timeUpdate,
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
                    .Value = DateTime.Parse(dateUpdated + " " + timeUpdate);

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
            string invoiceDate)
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

        public int Open_service_docket(
            string serviceID,
            string addProblem,
            string start_date,
            string serviceType,
            decimal servicePrice,
            string probSolved,
            string dFinished,
            int total_hours)
        {
            const string sqlCommand = @"
                INSERT INTO ServiceDocket
                VALUES
                (@problemEncountered, @serviceID, @startDate,
                 @probSolved, @endDate, @totalTime, @servicePrice, @serviceType);";

            using (SqlConnection connection = new SqlConnection(cs))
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

                connection.Open();

                int code = command.ExecuteNonQuery();

                return code == 1 ? 1 : -1;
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


        // ==========================================================
        // RECORD PARTS USED
        // ==========================================================

        public void LinkDataList(DataList DataList_engine_parts, string[] exception_occur)
        {
            const string sqlCommand = @"
                SELECT partID, partName, unitCost, markupPercentage, quantityInHand
                FROM Part;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            using (SqlDataAdapter dataAdapter = new SqlDataAdapter(command))
            {
                DataTable dataTable = new DataTable();

                try
                {
                    connection.Open();
                    dataAdapter.Fill(dataTable);
                    DataList_engine_parts.DataSource = dataTable;
                    DataList_engine_parts.DataBind();
                }
                catch (Exception ex)
                {
                    exception_occur[0] = ex.Message;
                }
            }
        }


        public int Record_Used_Parts(string partID, string docketID, string quantity, string[] exceptionOccur)
        {
            string[] outcome_of_Quantity = Quantity_CheckDB(partID, quantity).Split(',');

            if (outcome_of_Quantity[0] != "false")
            {
                using (SqlConnection connection = new SqlConnection(cs))
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            Decrease_Part_QuantityAtHand(connection, partID, outcome_of_Quantity[1], transaction);
                            PartsUsedInsert(connection, partID, docketID, quantity, transaction);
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
                                exceptionOccur[0] = rollbackEx.Message + " " + ex.Message;
                                return -2;
                            }
                        }
                    }
                }
            }
            else
            {
                if (outcome_of_Quantity[1] == "1") return 2;
                if (outcome_of_Quantity[1] == "0") return -1;

                exceptionOccur[0] = outcome_of_Quantity[1];
                return -2;
            }
        }


        private string Quantity_CheckDB(string partID, string quantity)
        {
            const string query = "SELECT quantityInHand FROM Part WHERE partID = @partID;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@partID", SqlDbType.Int).Value = Convert.ToInt32(partID);

                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    int databaseValue = Convert.ToInt32(result);
                    int newQuantity = Convert.ToInt32(quantity);

                    if (newQuantity < databaseValue && newQuantity > 0)
                    {
                        int value = databaseValue - newQuantity;
                        return "true," + value;
                    }

                    if (newQuantity > databaseValue || newQuantity < 0) return "false,1";
                }

                return "false,0";
            }
        }


        private void Decrease_Part_QuantityAtHand(
            SqlConnection connection,
            string partID,
            string newQuantity,
            SqlTransaction transaction)
        {
            const string sqlCommand = @"
                UPDATE Part
                SET quantityInHand = @NewQuantity
                WHERE partID = @partID;";

            using (SqlCommand command = new SqlCommand(sqlCommand, connection, transaction))
            {
                command.Parameters.AddWithValue("@NewQuantity", newQuantity);
                command.Parameters.AddWithValue("@partID", partID);
                command.ExecuteNonQuery();
            }
        }


        private void PartsUsedInsert(
            SqlConnection connection,
            string partID,
            string docketID,
            string quantity,
            SqlTransaction transaction)
        {
            const string sqlCommand = @"
                INSERT INTO PartUsed
                VALUES (@docketID, @partID, @quantity);";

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


        public DataTable SearchPartsRecord(string searchTerm, string[] exceptionOccur)
        {
            const string sqlCommand = @"
                SELECT
                    partID              AS partID,
                    partName            AS partName,
                    unitCost            AS unitCost,
                    markupPercentage    AS markupPercentage,
                    quantityInHand      AS quantityInHand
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
                    command.Parameters.Add("@searchTerm", SqlDbType.VarChar, 100)
                        .Value = "%" + (searchTerm ?? "") + "%";

                    connection.Open();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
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


        // ==========================================================
        // SERVICE NOTES
        // ==========================================================

        public int Capture_Service_Note(
            string serviceID,
            string serviceNoteDate,
            string observations,
            string guidelines,
            string workPerformed,
            string[] exceptionOccur)
        {
            const string sqlCommand = @"
                INSERT INTO ServiceNote
                VALUES (@guidelines, @observations, @serviceNoteDate,
                        @workPerformed, @serviceID);";

            using (SqlConnection connection = new SqlConnection(cs))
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

                    return code == 1 ? 1 : -1;
                }
                catch (SqlException ex)
                {
                    exceptionOccur[0] = ex.Message;
                    return -2;
                }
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


        public DataTable GetInvoiceForPayment(string invoiceID, string[] exceptionOccur)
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

                return dt;
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return null;
            }
        }


        public int UpdateInvoicePaymentStatus(
            string invoiceId,
            string isPayed,
            decimal amount,
            string method,
            string[] exceptionOccur)
        {
            const string sqlCommand = @"
                UPDATE Invoice
                SET isPayed = @isPayed,
                    amount = @amount,
                    method = @method
                WHERE invoiceID = @invoiceID;";

            using (SqlConnection connection = new SqlConnection(cs))
            using (SqlCommand command = new SqlCommand(sqlCommand, connection))
            {
                command.Parameters.AddWithValue("@isPayed", isPayed);
                command.Parameters.AddWithValue("@invoiceID", invoiceId);
                command.Parameters.AddWithValue("@amount", amount);
                command.Parameters.AddWithValue("@method", method);

                try
                {
                    connection.Open();

                    int code = command.ExecuteNonQuery();

                    return code == 1 ? 1 : -1;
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