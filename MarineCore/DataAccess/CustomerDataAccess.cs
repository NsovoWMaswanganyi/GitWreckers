using MarineCore.MasterPages;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace MarineCore.DataAccess
{
    public class Customer
    {
        public int customerID { get; set; }
        public string customerFname { get; set; }
        public string customerLname { get; set; }
        public string postalAddress { get; set; }
        public string physicalAddress { get; set; }
        public string phoneNumber { get; set; }
        public string email { get; set; }
    }
    public class CustomerDataAccess
    {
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
        public Customer GetCustomerById(int customerId)
        {
            Customer selectedCustomer = new Customer();

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                string query = @"SELECT customerID,
                          customerFname,
                          customerLname,
                          physicalAddress,
                          cellphoneNo,
                          emailAddress
                   FROM Customer
                   WHERE customerID = @customerID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@customerID", customerId);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    selectedCustomer = new Customer
                    {
                        customerID = Convert.ToInt32(reader["customerID"]),
                        customerFname = reader["customerFname"].ToString(),
                        customerLname = reader["customerLname"].ToString(),
                        physicalAddress = reader["physicalAddress"].ToString(),
                        phoneNumber = reader["cellphoneNo"].ToString(),
                        email = reader["emailAddress"].ToString()
                    };
                }
            }

            return selectedCustomer;
            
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