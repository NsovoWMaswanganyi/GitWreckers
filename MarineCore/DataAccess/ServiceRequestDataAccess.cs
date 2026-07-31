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
                // NOTE: varchar lengths below are a reasonable guess (not confirmed against
                // the actual column definitions) - if SQL Server throws a truncation error,
                // widen these to match the real column sizes.
                cmd.Parameters.Add("@EngineModel", SqlDbType.VarChar, 100).Value = request.EngineModel;
                cmd.Parameters.Add("@ServiceDescription", SqlDbType.VarChar, 1000).Value = request.ServiceDescription;
                cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = request.CustomerID;

                conn.Open();
                object result = cmd.ExecuteScalar();
                return Convert.ToInt32(result);
            }
        }
    }
}
