using System;
using System.Data;
using System.Data.SqlClient;
using MarineCore.Models;

namespace MarineCore.DataAccess
{
    /*public class Customer
    {
        public int customerID { get; set; }
        public string customerFname { get; set; }
        public string customerLname { get; set; }
        public string postalAddress { get; set; }
        public string physicalAddress { get; set; }
        public string phoneNumber { get; set; }
        public string email { get; set; }
    }*/
    /// <summary>
    /// Minimal data access for the Customer entity - only a simple lookup-by-ID, used
    /// by A200 for read-only display.
    ///
    /// IMPORTANT: if Boitumelo already has a fuller CustomerDataAccess class from the
    /// Manage Customer use cases (search, update contact details, portal access, etc.),
    /// merge this GetCustomerById method into that file rather than keeping both files -
    /// two classes named MarineCore.DataAccess.CustomerDataAccess will fail to compile.
    /// </summary>
    public class CustomerDataAccess
    {
        public Customer GetCustomerById(int customerId)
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
        public DataTable getAllCustomers()
        {
            DataTable allCustomers = new DataTable();

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                string query = @"
                    SELECT customerID, customerFname, customerLname
                    FROM Customer
                    ORDER BY customerLname, customerFname";

                SqlCommand cmd = new SqlCommand(query, conn);
                
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(allCustomers);
            }

            return allCustomers;
        }
        public DataTable searchCustomer(string searchText)
        {
            DataTable matchingCustomers = new DataTable();

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                string query = @"
                    SELECT customerID, customerFname, customerLname
                    FROM Customer
                    WHERE customerFname LIKE @Search
                       OR customerLname LIKE @Search";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Search", "%" + searchText + "%");

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(matchingCustomers);
            }

            return matchingCustomers;
        }
        public bool updateCustomer(int customerID, string cellphoneNo, string emailAddress)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                string query = @"UPDATE Customer
                         SET cellphoneNo = @cellphoneNo,
                             emailAddress = @emailAddress
                         WHERE customerID = @customerID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@cellphoneNo", cellphoneNo);
                cmd.Parameters.AddWithValue("@emailAddress", emailAddress);
                cmd.Parameters.AddWithValue("@customerID", customerID);

                conn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
