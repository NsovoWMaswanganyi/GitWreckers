using System;
using System.Data;
using System.Data.SqlClient;
using MarineCore.Models;

namespace MarineCore.DataAccess
{
    /// <summary>
    /// Handles database access for the ServiceRequest entity.
    /// Used by A200 (Submit service request) and, later, by D500/D600/D700
    /// (Review/Accept/Decline service request).
    /// </summary>
    public static class ServiceRequestDataAccess
    {
        /// <summary>
        /// Inserts a new booking request and returns the auto-generated serviceID.
        /// </summary>
        public static int InsertServiceRequest(ServiceRequest request)
        {
            const string query = @"
        INSERT INTO ServiceRequest (engineModel, serviceDescription, customerID)
        VALUES (@EngineModel, @ServiceDescription, @CustomerID);
        SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@EngineModel", SqlDbType.VarChar, 100).Value = request.EngineModel;
                cmd.Parameters.Add("@ServiceDescription", SqlDbType.VarChar, 1000).Value = request.ServiceDescription;
                cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = request.CustomerID;

                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                {
                    return 0;
                }

                int newRequestId = Convert.ToInt32(result);

                // Fire the admin notification — best-effort, never blocks the insert.
                TryNotifyAdminNewRequest(newRequestId, request.CustomerID);

                return newRequestId;
            }
        }


        /// <summary>
        /// Best-effort: inserts an admin notification for a newly-submitted service request.
        /// Failures are swallowed — the request itself is unaffected.
        /// </summary>
        private static void TryNotifyAdminNewRequest(int requestId, int customerId)
        {
            const string query = @"
        SELECT c.customerFname + ' ' + c.customerLname AS CustomerName
        FROM Customer c
        WHERE c.customerID = @CustomerID";

            try
            {
                string customerName = "a customer";

                using (SqlConnection conn = DbHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;

                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        string name = Convert.ToString(result).Trim();
                        if (!string.IsNullOrWhiteSpace(name))
                        {
                            customerName = name;
                        }
                    }
                }

                NotificationDataAccess.AddAdminNotification(
                    "NEWREQUEST-" + requestId,
                    "New service request from " + customerName +
                    " (request #" + requestId + ").",
                    "New Service Request");
            }
            catch
            {
                // Non-fatal.
            }
        }

        public static DataTable GetAllServiceRequests(string status, string[] exceptionOccur)
        {
            const string sqlCommand = @"SELECT sr.serviceID AS RequestID, sr.serviceDescription AS Issue, c.customerFname + ' ' + c.customerLname AS Customer, e.modelNo AS EngineModel, sr.serviceRequestStatus AS Status
                                        FROM ServiceRequest sr
                                        INNER JOIN Customer c ON sr.customerID = c.customerID
                                        LEFT JOIN Engine e ON sr.engineSerialNo = e.engineSerialNo
                                        WHERE (@status = '' OR sr.serviceRequestStatus = @status)
                                        ORDER BY sr.serviceID";

            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                using (SqlCommand command = new SqlCommand(sqlCommand, conn))
                {
                    command.Parameters.Add("@status", SqlDbType.VarChar, 50).Value = status ?? "";

                    conn.Open();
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

        /// <summary>
        /// Searches service requests across request ID, description, customer
        /// name, engine model, engine serial, and status.
        /// </summary>
        public static DataTable SearchAllServiceRequests(string searchTerm, string[] exceptionOccur)
        {
            const string sqlCommand = @"SELECT sr.serviceID AS RequestID, sr.serviceDescription AS Issue, c.customerFname + ' ' + c.customerLname AS Customer, e.modelNo AS EngineModel, sr.serviceRequestStatus AS Status
                                        FROM ServiceRequest sr
                                        INNER JOIN Customer c ON sr.customerID = c.customerID
                                        LEFT JOIN Engine e ON sr.engineSerialNo = e.engineSerialNo
                                        WHERE (CAST(sr.serviceID AS VARCHAR(20)) LIKE @searchTerm
                                           OR sr.serviceDescription LIKE @searchTerm
                                           OR c.customerFname LIKE @searchTerm
                                           OR c.customerLname LIKE @searchTerm
                                           OR e.modelNo LIKE @searchTerm
                                           OR e.engineSerialNo LIKE @searchTerm
                                           OR sr.serviceRequestStatus LIKE @searchTerm)
                                        ORDER BY sr.serviceID";

            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                using (SqlCommand command = new SqlCommand(sqlCommand, conn))
                {
                    command.Parameters.Add("@searchTerm", SqlDbType.VarChar, 300).Value = "%" + (searchTerm ?? "") + "%";

                    conn.Open();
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

        /// <summary>
        /// Returns the full details of a single service request, including the
        /// customer's contact details and the engine the request is for.
        /// </summary>
        public static DataTable GetServiceRequestDetails(string requestId, string[] exceptionOccur)
        {
            const string sqlCommand = @"SELECT sr.serviceID AS RequestID, c.customerFname + ' ' + c.customerLname AS Customer, c.emailAddress AS EmailAddress, c.cellphoneNo AS Phone, c.physicalAddress AS Address, e.modelNo AS EngineModel, e.engineSerialNo AS SerialNo, e.horsePower AS Horsepower, e.fuelType AS FuelType, e.yearOfManufacture AS Year, sr.serviceDescription AS Description, sr.serviceRequestStatus AS Status, sr.comment AS Comment
                                        FROM ServiceRequest sr
                                        INNER JOIN Customer c ON sr.customerID = c.customerID
                                        LEFT JOIN Engine e ON sr.engineSerialNo = e.engineSerialNo
                                        WHERE sr.serviceID = @requestId";

            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                using (SqlCommand command = new SqlCommand(sqlCommand, conn))
                {
                    command.Parameters.Add("@requestId", SqlDbType.VarChar, 20).Value = requestId;

                    conn.Open();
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

        /// <summary>
        /// Accepts a service request: creates a Service row against the request's
        /// engine, updates the request status to Accepted with a reason, and
        /// fires a notification to the customer.
        /// Returns 1 on success, -1 if the request was not found, -2 on SQL error.
        /// </summary>
        public static int AcceptServiceRequest(string requestId, string reason, string[] exceptionOccur)
        {
            const string sqlCommand = @"DECLARE @engineSerialNo NVARCHAR(50);
                                        DECLARE @customerID INT;
                                        DECLARE @serviceDescription NVARCHAR(MAX);

                                        SELECT @engineSerialNo = sr.engineSerialNo, @customerID = sr.customerID, @serviceDescription = sr.serviceDescription
                                        FROM ServiceRequest sr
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
                int customerId;

                using (SqlConnection conn = DbHelper.GetConnection())
                using (SqlCommand command = new SqlCommand(sqlCommand, conn))
                {
                    command.Parameters.Add("@requestId", SqlDbType.VarChar, 20).Value = requestId;
                    command.Parameters.Add("@reason", SqlDbType.VarChar, 500).Value = reason;

                    conn.Open();
                    object customerIdResult = command.ExecuteScalar();

                    if (customerIdResult == null || customerIdResult == DBNull.Value)
                    {
                        return -1;
                    }

                    customerId = Convert.ToInt32(customerIdResult);
                }

                NotificationDataAccess.AddNotification(requestId,"Your service request " + requestId + " has been ACCEPTED. Comment: " + reason,0m,customerId,"Service Request - Accepted");

                return 1;
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return -2;
            }
        }

        /// <summary>
        /// Declines a service request: updates the request status to Declined
        /// with a reason, and fires a notification to the customer.
        /// Returns 1 on success, -1 if the request was not found, -2 on SQL error.
        /// </summary>
        public static int DeclineServiceRequest(string requestId, string reason, string[] exceptionOccur)
        {
            const string sqlCommand = @"DECLARE @customerID INT;

                                        SELECT @customerID = customerID
                                        FROM ServiceRequest
                                        WHERE serviceID = @requestId;

                                        UPDATE ServiceRequest
                                        SET serviceRequestStatus = 'Declined',
                                            comment = @reason
                                        WHERE serviceID = @requestId;

                                        SELECT @customerID;";

            try
            {
                int customerId;

                using (SqlConnection conn = DbHelper.GetConnection())
                using (SqlCommand command = new SqlCommand(sqlCommand, conn))
                {
                    command.Parameters.Add("@requestId", SqlDbType.VarChar, 20).Value = requestId;
                    command.Parameters.Add("@reason", SqlDbType.VarChar, 500).Value = reason;

                    conn.Open();
                    object customerIdResult = command.ExecuteScalar();

                    if (customerIdResult == null || customerIdResult == DBNull.Value)
                    {
                        return -1;
                    }

                    customerId = Convert.ToInt32(customerIdResult);
                }

                NotificationDataAccess.AddNotification(requestId,"Your service request " + requestId + " has been DECLINED. Comment: " + reason,0m,customerId,"Service Request - Declined");

                return 1;
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return -2;
            }
        }
    }
}
