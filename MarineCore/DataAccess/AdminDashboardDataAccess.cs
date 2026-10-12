using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace MarineCore.DataAccess
{
    public class AdminDashboardSummary
    {
        public int TotalCustomers { get; set; }
        public int PendingServiceRequests { get; set; }
        public int ActiveServices { get; set; }
        public int OutstandingInvoices { get; set; }
        public int LowStockParts { get; set; }
        public decimal OutstandingAmount { get; set; }
    }

    public class AdminServiceRequestListItem
    {
        public int ServiceID { get; set; }
        public string CustomerName { get; set; }
        public string EngineModel { get; set; }
        public string ServiceDescription { get; set; }
        public string ServiceRequestStatus { get; set; }
        public string Comment { get; set; }
    }

    public class AdminActiveServiceListItem
    {
        public int ServiceID { get; set; }
        public string CustomerName { get; set; }
        public string EngineModel { get; set; }
        public string EngineSerialNo { get; set; }
        public string ServiceStatus { get; set; }
        public DateTime DateReceived { get; set; }
        public DateTime? DateLastUpdated { get; set; }
    }

    public class AdminInvoiceListItem
    {
        public int InvoiceID { get; set; }
        public string CustomerName { get; set; }
        public string JobNumberReference { get; set; }
        public string EngineModel { get; set; }
        public string EngineSerialNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsPayed { get; set; }
    }

    public class AdminPartListItem
    {
        public int PartID { get; set; }
        public string PartName { get; set; }
        public decimal UnitCost { get; set; }
        public int QuantityInHand { get; set; }
    }

    public static class AdminDashboardDataAccess
    {
        public static AdminDashboardSummary GetSummary()
        {
            return new AdminDashboardSummary
            {
                TotalCustomers = ExecuteCount("SELECT COUNT(*) FROM Customer WHERE UserRole='Customer'"),
                PendingServiceRequests = ExecuteCount(@"
                    SELECT COUNT(*)
                    FROM ServiceRequest
                    WHERE ISNULL(serviceRequestStatus, 'Pending') = 'Pending'"),
                ActiveServices = ExecuteCount(@"
                    SELECT COUNT(*)
                    FROM Service
                    WHERE ISNULL(serviceStatus, '') NOT IN ('Completed', 'Collected')"),
                OutstandingInvoices = ExecuteCount(@"
                    SELECT COUNT(*)
                    FROM Invoice
                    WHERE ISNULL(isPayed, 0) = 0"),
                LowStockParts = ExecuteCount(@"
                    SELECT COUNT(*)
                    FROM Part
                    WHERE ISNULL(quantityInHand, 0) <= 5"),
                OutstandingAmount = ExecuteDecimal(@"
                    SELECT ISNULL(SUM(totalAmount), 0)
                    FROM Invoice
                    WHERE ISNULL(isPayed, 0) = 0")
            };
        }

        public static List<AdminServiceRequestListItem> GetRecentServiceRequests(int take)
        {
            var requests = new List<AdminServiceRequestListItem>();

            const string query = @"
                SELECT TOP (@Top)
                    sr.serviceID,
                    sr.engineModel,
                    sr.serviceDescription,
                    ISNULL(sr.serviceRequestStatus, 'Pending') AS serviceRequestStatus,
                    ISNULL(sr.comment, '') AS comment,
                    c.customerFname,
                    c.customerLname
                FROM ServiceRequest sr
                INNER JOIN Customer c ON c.customerID = sr.customerID
                ORDER BY sr.serviceID DESC";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Top", SqlDbType.Int).Value = take;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        requests.Add(new AdminServiceRequestListItem
                        {
                            ServiceID = Convert.ToInt32(reader["serviceID"]),
                            EngineModel = reader["engineModel"].ToString(),
                            ServiceDescription = reader["serviceDescription"].ToString(),
                            ServiceRequestStatus = reader["serviceRequestStatus"].ToString(),
                            Comment = reader["comment"].ToString(),
                            CustomerName = reader["customerFname"] + " " + reader["customerLname"]
                        });
                    }
                }
            }

            return requests;
        }

        public static List<AdminActiveServiceListItem> GetActiveServices(int take)
        {
            var services = new List<AdminActiveServiceListItem>();

            const string query = @"
                SELECT TOP (@Top)
                    s.serviceID,
                    s.engineSerialNo,
                    e.modelNo,
                    c.customerFname,
                    c.customerLname,
                    s.serviceStatus,
                    s.dateReceived,
                    s.dateLastUpdated
                FROM Service s
                INNER JOIN Engine e ON e.engineSerialNo = s.engineSerialNo
                INNER JOIN Customer c ON c.customerID = e.customerID
                WHERE ISNULL(s.serviceStatus, '') NOT IN ('Completed', 'Collected')
                ORDER BY COALESCE(s.dateLastUpdated, s.dateReceived) DESC, s.serviceID DESC";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Top", SqlDbType.Int).Value = take;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        services.Add(new AdminActiveServiceListItem
                        {
                            ServiceID = Convert.ToInt32(reader["serviceID"]),
                            EngineSerialNo = reader["engineSerialNo"].ToString(),
                            EngineModel = reader["modelNo"].ToString(),
                            CustomerName = reader["customerFname"] + " " + reader["customerLname"],
                            ServiceStatus = reader["serviceStatus"].ToString(),
                            DateReceived = Convert.ToDateTime(reader["dateReceived"]),
                            DateLastUpdated = reader["dateLastUpdated"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(reader["dateLastUpdated"])
                        });
                    }
                }
            }

            return services;
        }

        public static List<AdminInvoiceListItem> GetOutstandingInvoices(int take)
        {
            var invoices = new List<AdminInvoiceListItem>();

            const string query = @"
                SELECT TOP (@Top)
                    i.invoiceID,
                    i.jobNumberReference,
                    i.invoiceDate,
                    i.totalAmount,
                    i.isPayed,
                    c.customerFname,
                    c.customerLname,
                    e.modelNo,
                    e.engineSerialNo
                FROM Invoice i
                INNER JOIN Service s ON s.serviceID = i.serviceID
                INNER JOIN Engine e ON e.engineSerialNo = s.engineSerialNo
                INNER JOIN Customer c ON c.customerID = i.customerID
                WHERE ISNULL(i.isPayed, 0) = 0
                ORDER BY i.invoiceDate DESC, i.invoiceID DESC";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Top", SqlDbType.Int).Value = take;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        invoices.Add(new AdminInvoiceListItem
                        {
                            InvoiceID = Convert.ToInt32(reader["invoiceID"]),
                            JobNumberReference = reader["jobNumberReference"].ToString(),
                            InvoiceDate = Convert.ToDateTime(reader["invoiceDate"]),
                            TotalAmount = Convert.ToDecimal(reader["totalAmount"]),
                            IsPayed = reader["isPayed"] != DBNull.Value && Convert.ToBoolean(reader["isPayed"]),
                            CustomerName = reader["customerFname"] + " " + reader["customerLname"],
                            EngineModel = reader["modelNo"].ToString(),
                            EngineSerialNo = reader["engineSerialNo"].ToString()
                        });
                    }
                }
            }

            return invoices;
        }

        public static List<AdminPartListItem> GetLowStockParts(int take)
        {
            var parts = new List<AdminPartListItem>();

            const string query = @"
                SELECT TOP (@Top)
                    partID,
                    partName,
                    unitCost,
                    quantityInHand
                FROM Part
                WHERE ISNULL(quantityInHand, 0) <= 5
                ORDER BY quantityInHand ASC, partName ASC";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Top", SqlDbType.Int).Value = take;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        parts.Add(new AdminPartListItem
                        {
                            PartID = Convert.ToInt32(reader["partID"]),
                            PartName = reader["partName"].ToString(),
                            UnitCost = Convert.ToDecimal(reader["unitCost"]),
                            QuantityInHand = Convert.ToInt32(reader["quantityInHand"])
                        });
                    }
                }
            }

            return parts;
        }

        private static int ExecuteCount(string query)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private static decimal ExecuteDecimal(string query)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                object value = cmd.ExecuteScalar();
                return value == DBNull.Value || value == null ? 0m : Convert.ToDecimal(value);
            }
        }
    }
}
