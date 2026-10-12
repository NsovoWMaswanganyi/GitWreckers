using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using MarineCore.Models;

namespace MarineCore.DataAccess
{
    /// <summary>
    /// Lightweight DTO for the "currently being serviced" list shown on A400 when the
    /// customer arrives without a specific engine already chosen. Combines a Service
    /// row with its engine's model number for display purposes only - this is NOT a
    /// database table, just a convenient shape for the repeater to bind to.
    /// </summary>
    public class ActiveServiceListItem
    {
        public string EngineSerialNo { get; set; }
        public string ModelNo { get; set; }
        public int ServiceID { get; set; }
        public string ServiceStatus { get; set; }
        public DateTime DateReceived { get; set; }
    }

    /// <summary>
    /// Display-only shape for the most recently completed service on a customer's
    /// engine. Used by the customer dashboard.
    /// </summary>
    public class CompletedServiceListItem
    {
        public string EngineSerialNo { get; set; }
        public string ModelNo { get; set; }
        public string ServiceStatus { get; set; }
        public DateTime CompletionDate { get; set; }
        public bool HasPicture { get; set; }
        public string enginePictureFileName { get; set; }

    }

    /// <summary>
    /// Handles all database access for the Service entity.
    /// Used by A400 (View service status) and, later, by the Manage Service use cases (C1xx-C10xx).
    /// </summary>
    public static class ServiceDataAccess
    {
        /// <summary>
        /// Returns, for each of the customer's engines that currently has an active
        /// service (i.e. its most recent service status is anything other than
        /// "Collected"), that most recent service record. Used for A400 step 1 when the
        /// customer lands on this page directly rather than via a specific engine from A300.
        /// </summary>
        public static List<ActiveServiceListItem> GetActiveServicesByCustomer(int customerId)
        {
            var results = new List<ActiveServiceListItem>();

            const string query = @"
                SELECT s.serviceID, s.engineSerialNo, s.serviceStatus, s.dateReceived, e.modelNo
                FROM Service s
                INNER JOIN Engine e ON e.engineSerialNo = s.engineSerialNo
                INNER JOIN (
                    SELECT engineSerialNo, MAX(dateReceived) AS LatestDate
                    FROM Service
                    GROUP BY engineSerialNo
                ) latest ON latest.engineSerialNo = s.engineSerialNo
                         AND latest.LatestDate = s.dateReceived
                WHERE e.customerID = @CustomerID
                  AND s.serviceStatus <> 'Collected'";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(new ActiveServiceListItem
                        {
                            ServiceID = Convert.ToInt32(reader["serviceID"]),
                            EngineSerialNo = reader["engineSerialNo"].ToString(),
                            ServiceStatus = reader["serviceStatus"].ToString(),
                            DateReceived = Convert.ToDateTime(reader["dateReceived"]),
                            ModelNo = reader["modelNo"].ToString()
                        });
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// Returns the customer's most recently completed or collected service,
        /// together with the related engine details for dashboard display.
        /// </summary>
        public static CompletedServiceListItem GetLatestCompletedServiceByCustomer(int customerId)
        {
            const string query = @"
                SELECT TOP 1 s.engineSerialNo, s.serviceStatus, s.dateReceived,
                       s.dateLastUpdated, e.modelNo,
                       CASE WHEN e.enginePictureFileName IS NULL
                    OR e.enginePictureFileName = '' THEN 0 ELSE 1 END AS hasPicture, e.enginePictureFileName
                FROM Service s
                INNER JOIN Engine e ON e.engineSerialNo = s.engineSerialNo
                WHERE e.customerID = @CustomerID
                  AND s.serviceStatus IN ('Completed', 'Collected')
                ORDER BY COALESCE(s.dateLastUpdated, s.dateReceived) DESC, s.serviceID DESC";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new CompletedServiceListItem
                        {
                            EngineSerialNo = reader["engineSerialNo"].ToString(),
                            ModelNo = reader["modelNo"].ToString(),
                            ServiceStatus = reader["serviceStatus"].ToString(),
                            CompletionDate = reader["dateLastUpdated"] == DBNull.Value
                                ? Convert.ToDateTime(reader["dateReceived"])
                                : Convert.ToDateTime(reader["dateLastUpdated"]),
                            HasPicture = Convert.ToInt32(reader["hasPicture"]) == 1,
                            enginePictureFileName = reader["enginePictureFileName"] == DBNull.Value ? null : reader["enginePictureFileName"].ToString()
                        };
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Returns a single service record by its ID, or null if it doesn't exist.
        /// Used by A500 to look up which engine/service an invoice relates to.
        /// </summary>
        public static Service GetServiceById(int serviceId)
        {
            const string query = @"
                SELECT serviceID, engineSerialNo, dateReceived,
                       reasonForService, estimatedCompletionDate, serviceStatus, dateLastUpdated
                FROM Service
                WHERE serviceID = @ServiceID";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@ServiceID", SqlDbType.Int).Value = serviceId;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapService(reader);
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Returns the most recent service record for a specific engine, or null if
        /// that engine has no service history yet. Ties (same dateReceived) are broken
        /// by the highest serviceID, on the assumption that a later-inserted row is the
        /// more recent one.
        /// </summary>
        public static Service GetLatestServiceForEngine(string engineSerialNo)
        {
            const string query = @"
                SELECT TOP 1 serviceID, engineSerialNo, dateReceived,
                       reasonForService, estimatedCompletionDate, serviceStatus, dateLastUpdated
                FROM Service
                WHERE engineSerialNo = @EngineSerialNo
                ORDER BY dateReceived DESC, serviceID DESC";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@EngineSerialNo", SqlDbType.VarChar, 50).Value = engineSerialNo;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapService(reader);
                    }
                }
            }

            return null;
        }
        //still working on this
        public static List<Service> GetAllServicesForEngine(string engineSerialNo)
        {
            const string query = @"
            SELECT serviceID, engineSerialNo, dateReceived,
               reasonForService, estimatedCompletionDate, 
               serviceStatus, dateLastUpdated
            FROM Service
            WHERE engineSerialNo = @EngineSerialNo
            ORDER BY dateReceived DESC, serviceID DESC";

            List<Service> services = new List<Service>();

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@EngineSerialNo", SqlDbType.VarChar, 50).Value = engineSerialNo;

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        services.Add(MapService(reader));
                    }
                }
            }

            return services;
        }

        private static Service MapService(SqlDataReader reader)
        {
            return new Service
            {
                ServiceID = Convert.ToInt32(reader["serviceID"]),
                EngineSerialNo = reader["engineSerialNo"].ToString(),
                DateReceived = Convert.ToDateTime(reader["dateReceived"]),
                //TypeOfService = reader["typeOfService"] == DBNull.Value ? "" : reader["typeOfService"].ToString(),
                ReasonForService = reader["reasonForService"] == DBNull.Value ? "" : reader["reasonForService"].ToString(),
                EstimatedCompletionDate = reader["estimatedCompletionDate"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(reader["estimatedCompletionDate"]),
                ServiceStatus = reader["serviceStatus"].ToString(),
                DateLastUpdated = reader["dateLastUpdated"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(reader["dateLastUpdated"])
            };
        }
    }
}
