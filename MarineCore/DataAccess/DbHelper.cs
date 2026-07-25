using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data.SqlClient;

namespace MarineCore.DataAccess
{
    public class DbHelper
    {
        private static readonly string ConnString =
            ConfigurationManager.ConnectionStrings["MarineCoreDB"].ConnectionString;

        /// <summary>
        /// Returns a new, unopened SqlConnection. Callers should wrap this in a
        /// using(...) block so the connection is always closed/disposed properly, e.g.:
        ///
        ///   using (var conn = DbHelper.GetConnection())
        ///   {
        ///       conn.Open();
        ///       // ... run commands ...
        ///   }
        /// </summary>
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnString);
        }
    }
}