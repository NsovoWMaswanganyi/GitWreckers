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
        // Keep the admin data-access API compatible with the existing controller.
        public static DataTable GetServiceRequestDetails(string requestId, string[] exceptionOccur)
        {
            return new Controller().GetServiceRequestDetails(requestId, exceptionOccur);
        }

        public static int AcceptServiceRequest(string requestId, string reason, string[] exceptionOccur)
        {
            return new Controller().AcceptServiceRequest(requestId, reason, exceptionOccur);
        }

        public static int DeclineServiceRequest(string requestId, string reason, string[] exceptionOccur)
        {
            return new Controller().DeclineServiceRequest(requestId, reason, exceptionOccur);
        }

        public static DataTable GetAllServiceRequests(string status, string[] exceptionOccur)
        {
            DataTable requests = new Controller().GetAllServiceRequests(exceptionOccur);
            if (requests == null || string.IsNullOrWhiteSpace(status))
                return requests;

            DataTable filtered = requests.Clone();
            foreach (DataRow row in requests.Rows)
            {
                if (string.Equals(Convert.ToString(row["Status"]).Trim(), status.Trim(), StringComparison.OrdinalIgnoreCase))
                    filtered.ImportRow(row);
            }
            return filtered;
        }

        public static DataTable SearchAllServiceRequests(string searchTerm, string[] exceptionOccur)
        {
            return new Controller().SearchAllServiceRequests(searchTerm, exceptionOccur);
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
