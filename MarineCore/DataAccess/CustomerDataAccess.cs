using System;
using System.Data;
using System.Data.SqlClient;
using MarineCore.Models;

namespace MarineCore.DataAccess
{
    /// <summary>
    /// Minimal data access for the Customer entity - only a simple lookup-by-ID, used
    /// by A200 for read-only display.
    ///
    /// IMPORTANT: if Boitumelo already has a fuller CustomerDataAccess class from the
    /// Manage Customer use cases (search, update contact details, portal access, etc.),
    /// merge this GetCustomerById method into that file rather than keeping both files -
    /// two classes named MarineCore.DataAccess.CustomerDataAccess will fail to compile.
    /// </summary>
    public static class CustomerDataAccess
    {
        public static Customer GetCustomerById(int customerId)
        {
            const string query = @"
                SELECT customerID, customerFname, customerLname, physicalAddress,
                       cellphoneNo, emailAddress
                FROM Customer
                WHERE customerID = @CustomerID";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Customer
                        {
                            CustomerID = Convert.ToInt32(reader["customerID"]),
                            CustomerFname = reader["customerFname"].ToString(),
                            CustomerLname = reader["customerLname"].ToString(),
                            PhysicalAddress = reader["physicalAddress"] == DBNull.Value ? "" : reader["physicalAddress"].ToString(),
                            CellphoneNo = reader["cellphoneNo"] == DBNull.Value ? "" : reader["cellphoneNo"].ToString(),
                            EmailAddress = reader["emailAddress"] == DBNull.Value ? "" : reader["emailAddress"].ToString()
                        };
                    }
                }
            }

            return null;
        }
    }
}
