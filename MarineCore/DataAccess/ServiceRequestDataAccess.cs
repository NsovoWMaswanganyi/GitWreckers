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

        public static DataTable GetAllServiceRequests(string status, string[] exceptionOccur)
        {
            string sqlCommand = @"SELECT sr.serviceID AS RequestID, sr.serviceDescription AS Issue, c.customerFname + ' ' + c.customerLname AS Customer, e.modelNo AS EngineModel, sr.serviceRequestStatus AS Status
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

        public static DataTable SearchAllServiceRequests(string searchTerm, string[] exceptionOccur)
        {
            string sqlCommand = @"SELECT sr.serviceID AS RequestID, sr.serviceDescription AS Issue, c.customerFname + ' ' + c.customerLname AS Customer, e.modelNo AS EngineModel, sr.serviceRequestStatus AS Status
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

        public static DataTable GetServiceRequestDetails(string requestId, string[] exceptionOccur)
        {
            string sqlCommand = @"SELECT sr.serviceID AS RequestID, c.customerFname + ' ' + c.customerLname AS Customer, c.emailAddress AS EmailAddress, c.cellphoneNo AS Phone, c.physicalAddress AS Address, e.modelNo AS EngineModel, e.engineSerialNo AS SerialNo, e.horsePower AS Horsepower, e.fuelType AS FuelType, e.yearOfManufacture AS Year, sr.serviceDescription AS Description, sr.serviceRequestStatus AS Status, sr.comment AS Comment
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

        public static int AcceptServiceRequest(string requestId, string reason, string[] exceptionOccur)
        {
            string sqlCommand = @"DECLARE @engineSerialNo NVARCHAR(50);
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

        public static int DeclineServiceRequest(string requestId, string reason, string[] exceptionOccur)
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

        /// <summary>
        /// Inserts a new booking request and returns the auto-generated serviceID.
        /// </summary>
        public static int InsertServiceRequest(ServiceRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));
            if (string.IsNullOrWhiteSpace(request.EngineSerialNo))
                throw new ArgumentException("An engine serial number is required.", nameof(request));

            const string query = @"
                DECLARE @LockedCustomer int;
                SELECT @LockedCustomer = customerID FROM Customer WITH (UPDLOCK, HOLDLOCK)
                WHERE customerID = @CustomerID;
                IF EXISTS (
                    SELECT 1 FROM ServiceRequest r WITH (UPDLOCK, HOLDLOCK)
                    LEFT JOIN Service s ON s.serviceID = r.serviceID
                    WHERE r.customerID = @CustomerID
                    AND ((s.serviceID IS NOT NULL AND ISNULL(s.serviceStatus, '') NOT IN ('Completed', 'Collected'))
                      OR (s.serviceID IS NULL AND ISNULL(r.serviceRequestStatus, '') NOT IN ('Rejected', 'Declined', 'Cancelled', 'Completed'))))
                  OR EXISTS (SELECT 1 FROM Service s WITH (UPDLOCK, HOLDLOCK)
                    INNER JOIN Engine e ON e.engineSerialNo = s.engineSerialNo
                    WHERE e.customerID = @CustomerID AND ISNULL(s.serviceStatus, '') NOT IN ('Completed', 'Collected'))
                    SELECT CAST(-1 AS INT);
                ELSE BEGIN
                INSERT INTO ServiceRequest (engineModel, engineSerialNo, serviceDescription, customerID, serviceRequestStatus)
                VALUES (@EngineModel, @EngineSerialNo, @ServiceDescription, @CustomerID, 'Pending');
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                END;";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@EngineModel", SqlDbType.VarChar, 100).Value = request.EngineModel;
                cmd.Parameters.Add("@EngineSerialNo", SqlDbType.VarChar, 50).Value = request.EngineSerialNo;
                cmd.Parameters.Add("@ServiceDescription", SqlDbType.VarChar, 1000).Value = request.ServiceDescription;
                cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = request.CustomerID;

                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    cmd.Transaction = transaction;
                    int result = Convert.ToInt32(cmd.ExecuteScalar());
                    transaction.Commit();
                    return result;
                }
            }
        }
    }
}
