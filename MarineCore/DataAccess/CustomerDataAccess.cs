using MarineCore.MasterPages;
using MarineCore.Models;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using CustomerModel = MarineCore.Models.Customer;



namespace MarineCore.DataAccess
{
    /// <summary>
    /// Minimal data access for the Customer entity - only a simple lookup-by-ID, used
    /// by A200 for read-only display.
    ///
    /// </summary>
    public class CustomerDataAccess
    {
        public CustomerModel AuthenticateCustomer(string emailAddress, string password)
        {
            const string query = @"
                SELECT customerID, customerFname, customerLname, physicalAddress,
                       cellphoneNo, emailAddress, isInactive, dateFlaggedInactive,
                       ISNULL(portalAccess, 1) AS portalAccess, UserRole
                FROM Customer
                WHERE emailAddress = @EmailAddress
                  AND password = @Password";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@EmailAddress", SqlDbType.VarChar, 100).Value = emailAddress;
                cmd.Parameters.Add("@Password", SqlDbType.VarChar, 255).Value = password;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? MapCustomer(reader) : null;
                }
            }
        }

        public int CreateCustomer(string firstName, string lastName, string emailAddress,
            string cellphoneNo, string physicalAddress, string password)
        {
            const string duplicateCheckQuery = @"
                SELECT COUNT(1)
                FROM Customer WITH (UPDLOCK, HOLDLOCK)
                WHERE LOWER(emailAddress) = LOWER(@EmailAddress)";

            const string query = @"
                INSERT INTO Customer
                    (customerFname, customerLname, emailAddress, cellphoneNo, physicalAddress, password)
                OUTPUT INSERTED.customerID
                VALUES
                    (@FirstName, @LastName, @EmailAddress, @CellphoneNo, @PhysicalAddress, @Password)";

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    using (SqlCommand duplicateCmd = new SqlCommand(duplicateCheckQuery, conn, transaction))
                    {
                        duplicateCmd.Parameters.Add("@EmailAddress", SqlDbType.VarChar, 100).Value = emailAddress;
                        if (Convert.ToInt32(duplicateCmd.ExecuteScalar()) > 0)
                        {
                            throw new InvalidOperationException("A customer with this email address already exists.");
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
                    {
                        cmd.Parameters.Add("@FirstName", SqlDbType.VarChar, 50).Value = firstName;
                        cmd.Parameters.Add("@LastName", SqlDbType.VarChar, 50).Value = lastName;
                        cmd.Parameters.Add("@EmailAddress", SqlDbType.VarChar, 100).Value = emailAddress;
                        cmd.Parameters.Add("@CellphoneNo", SqlDbType.VarChar, 20).Value = cellphoneNo;
                        cmd.Parameters.Add("@PhysicalAddress", SqlDbType.VarChar, 255).Value = physicalAddress;
                        cmd.Parameters.Add("@Password", SqlDbType.VarChar, 255).Value = password;

                        int customerId = Convert.ToInt32(cmd.ExecuteScalar());
                        transaction.Commit();
                        return customerId;
                    }
                }
            }
        }

        public bool EmailAddressExists(string emailAddress)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM Customer
                WHERE LOWER(emailAddress) = LOWER(@EmailAddress)";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@EmailAddress", SqlDbType.VarChar, 100).Value = emailAddress;

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public CustomerModel GetCustomerById(int customerId)
        {
            const string query = @"
                SELECT customerID, customerFname, customerLname, physicalAddress,
                       cellphoneNo, emailAddress, isInactive, dateFlaggedInactive,
                       ISNULL(portalAccess, 1) AS portalAccess, UserRole
                FROM Customer
                WHERE customerID = @CustomerID";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read()) return MapCustomer(reader);
                }
            }

            return null;
        }

        private static CustomerModel MapCustomer(SqlDataReader reader)
        {
            return new CustomerModel
            {
                CustomerID = Convert.ToInt32(reader["customerID"]),
                CustomerFname = reader["customerFname"].ToString(),
                CustomerLname = reader["customerLname"].ToString(),
                PhysicalAddress = reader["physicalAddress"] == DBNull.Value ? "" : reader["physicalAddress"].ToString(),
                CellphoneNo = reader["cellphoneNo"] == DBNull.Value ? "" : reader["cellphoneNo"].ToString(),
                EmailAddress = reader["emailAddress"] == DBNull.Value ? "" : reader["emailAddress"].ToString(),
                IsInactive = reader["isInactive"] != DBNull.Value && Convert.ToBoolean(reader["isInactive"]),
                DateFlaggedInactive = reader["dateFlaggedInactive"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(reader["dateFlaggedInactive"]),
                PortalAccess = reader["portalAccess"] == DBNull.Value || Convert.ToBoolean(reader["portalAccess"]),
                UserRole = reader.GetOrdinal("UserRole") >= 0 && reader["UserRole"] != DBNull.Value ? Convert.ToString(reader["UserRole"]) : null

            };
        }
        public DataTable getAllCustomers()
        {
            DataTable allCustomers = new DataTable();

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                string query = @"
                    SELECT customerID, customerFname, customerLname
                    FROM Customer WHERE UserRole<>'Admin'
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
                    WHERE UserRole<>'Admin' AND customerFname LIKE @Search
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

        public bool UpdateCustomerProfile(int customerID, string cellphoneNo, string physicalAddress)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                const string query = @"
                    UPDATE Customer
                    SET cellphoneNo = @CellphoneNo,
                        physicalAddress = @PhysicalAddress
                    WHERE customerID = @CustomerID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add("@CellphoneNo", SqlDbType.VarChar, 20).Value = cellphoneNo;
                cmd.Parameters.Add("@PhysicalAddress", SqlDbType.VarChar, 255).Value = physicalAddress;
                cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerID;

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdatePortalAccess(int customerID, bool portalAccess)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                const string query = @"
                    UPDATE Customer
                    SET portalAccess = @PortalAccess
                    WHERE customerID = @CustomerID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add("@PortalAccess", SqlDbType.Bit).Value = portalAccess;
                cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerID;

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ClearInactiveFlag(int customerID)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                const string query = @"
                    UPDATE Customer
                    SET isInactive = 0,
                        dateFlaggedInactive = NULL
                    WHERE customerID = @CustomerID
                      AND ISNULL(isInactive, 0) = 1";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerID;

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
