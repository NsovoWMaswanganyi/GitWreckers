using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace MarineCore.DataAccess
{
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
    }
}