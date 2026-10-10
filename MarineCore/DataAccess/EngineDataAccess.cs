using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using MarineCore.Models;

namespace MarineCore.DataAccess
{
    /// <summary>
    /// Handles all database access for the Engine entity.
    /// Used by A300 (View registered engines) and A400 (View service status).
    /// </summary>
    public static class EngineDataAccess
    {
        /// <summary>
        /// Returns every engine registered under a given customer.
        /// Deliberately does NOT select pictureOfEngine itself (that's a potentially
        /// large varbinary(MAX) column) - only a cheap "does one exist" flag, so the
        /// list page can decide whether to render an image or a placeholder.
        /// </summary>
        public static List<Engine> GetEnginesByCustomer(int customerId)
        {
            var engines = new List<Engine>();

            const string query = @"
                SELECT engineSerialNo, customerID, modelNo, yearOfManufacture,
                       horsePower, fuelType, notes,
                       CASE WHEN enginePictureFileName IS NULL OR enginePictureFileName = '' THEN 0 ELSE 1 END AS HasPicture,
                       enginePictureFileName
                FROM Engine
                WHERE customerID = @CustomerID";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        engines.Add(MapEngine(reader));
                    }
                }
            }

            return engines;
        }

        /// <summary>
        /// Returns a single engine by its serial number (primary key), or null if
        /// no matching engine exists. Same "no BLOB in the list query" approach as above.
        /// </summary>
        public static Engine GetEngineBySerial(string engineSerialNo)
        {
            const string query = @"
                SELECT engineSerialNo, customerID, modelNo, yearOfManufacture,
                       horsePower, fuelType, notes,
                       CASE WHEN enginePictureFileName IS NULL OR enginePictureFileName = '' THEN 0 ELSE 1 END AS HasPicture,
                       enginePictureFileName
                FROM Engine
                WHERE engineSerialNo = @EngineSerialNo";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@EngineSerialNo", SqlDbType.VarChar, 50).Value = engineSerialNo;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapEngine(reader);
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Fetches ONLY the raw image bytes for one engine. This is the one method
        /// allowed to touch the pictureOfEngine column, and it's only ever called by
        /// ImageHandler.ashx when a browser actually requests that image - never as
        /// part of loading a list or detail page.
        /// </summary>
        public static byte[] GetEnginePictureBytes(string engineSerialNo)
        {
            const string query = @"
                SELECT pictureOfEngine
                FROM Engine
                WHERE engineSerialNo = @EngineSerialNo";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@EngineSerialNo", SqlDbType.VarChar, 50).Value = engineSerialNo;

                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                {
                    return null;
                }

                return (byte[])result;
            }
        }
        public static string GetEnginePictureFileName(string engineSerialNo)
        {
            const string query = @"
        SELECT enginePictureFileName
        FROM Engine
        WHERE engineSerialNo = @EngineSerialNo";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@EngineSerialNo", SqlDbType.VarChar, 50).Value = engineSerialNo;

                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                {
                    return null;
                }

                return result.ToString();
            }
        }

        /// <summary>
        /// Maps the current row of a SqlDataReader to an Engine object.
        /// Note: PictureOfEngine is intentionally left null here - see GetEnginePictureBytes.
        /// </summary>
        private static Engine MapEngine(SqlDataReader reader)
        {
            return new Engine
            {
                EngineSerialNo = reader["engineSerialNo"].ToString(),
                CustomerID = Convert.ToInt32(reader["customerID"]),
                ModelNo = reader["modelNo"].ToString(),
                YearOfManufacture = Convert.ToInt32(reader["yearOfManufacture"]),
                Horsepower = Convert.ToInt32(reader["horsePower"]),
                FuelType = reader["fuelType"] == DBNull.Value ? "" : reader["fuelType"].ToString(),
                Notes = reader["notes"] == DBNull.Value ? "" : reader["notes"].ToString(),
                HasPicture = Convert.ToInt32(reader["hasPicture"]) == 1,
                enginePictureFileName = reader["enginePictureFileName"] == DBNull.Value ? null : reader["enginePictureFileName"].ToString()
            };
        }
        public static bool AddEngine(Engine engine)
        {
            SqlConnection conn = DbHelper.GetConnection();

            // Check if the engine serial number already exists
            string checkSql = @"
                SELECT COUNT(*)
                FROM Engine
                WHERE engineSerialNo = @engineSerialNo";


            string sql = @"INSERT INTO Engine
                  (engineSerialNo,
                   modelNo,
                   yearOfManufacture,
                   horsePower,
                   fuelType,
                   notes,
                   customerID,
                   enginePictureFileName)
                  VALUES
                  (@engineSerialNo,
                   @modelNo,
                   @yearOfManufacture,
                   @horsePower,
                   @fuelType,
                   @notes,
                   @customerID,
                   @enginePictureFileName)";

            conn.Open();

            SqlCommand checkCmd = new SqlCommand(checkSql, conn);

            checkCmd.Parameters.AddWithValue(
                "@engineSerialNo",
                engine.EngineSerialNo);

            int count = (int)checkCmd.ExecuteScalar();

            //  If it exists, stop the insert
            if (count > 0)
            {
                conn.Close();
                return false;
            }

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@engineSerialNo", engine.EngineSerialNo);
            cmd.Parameters.AddWithValue("@modelNo", engine.ModelNo);
            cmd.Parameters.AddWithValue("@yearOfManufacture", engine.YearOfManufacture);
            cmd.Parameters.AddWithValue("@horsePower", engine.Horsepower);
            cmd.Parameters.AddWithValue("@fuelType", engine.FuelType);
            cmd.Parameters.AddWithValue("@notes", engine.Notes);
            cmd.Parameters.AddWithValue("@customerID", engine.CustomerID);
            cmd.Parameters.Add("@enginePictureFileName", SqlDbType.NVarChar, 255).Value =
                string.IsNullOrWhiteSpace(engine.enginePictureFileName)
                    ? (object)DBNull.Value
                    : engine.enginePictureFileName; int rows = cmd.ExecuteNonQuery();

            conn.Close();

            return rows > 0;
        }

        public static bool UpdateEngineDetails(Engine engine, bool updatePicture)
        {
            string sql = @"
                UPDATE Engine
                SET modelNo = @modelNo,
                    yearOfManufacture = @yearOfManufacture,
                    horsePower = @horsePower,
                    fuelType = @fuelType,
                    notes = @notes" +
                (updatePicture ? ", enginePictureFileName = @enginePictureFileName" : "") + @"
                WHERE engineSerialNo = @engineSerialNo
                  AND customerID = @customerID";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@engineSerialNo", SqlDbType.VarChar, 50).Value = engine.EngineSerialNo;
                cmd.Parameters.Add("@modelNo", SqlDbType.VarChar, 50).Value = engine.ModelNo;
                cmd.Parameters.Add("@yearOfManufacture", SqlDbType.Int).Value = engine.YearOfManufacture;
                cmd.Parameters.Add("@horsePower", SqlDbType.Int).Value = engine.Horsepower;
                cmd.Parameters.Add("@fuelType", SqlDbType.VarChar, 50).Value = engine.FuelType;
                cmd.Parameters.Add("@notes", SqlDbType.VarChar, 255).Value =
                    string.IsNullOrWhiteSpace(engine.Notes) ? (object)DBNull.Value : engine.Notes;
                cmd.Parameters.Add("@customerID", SqlDbType.Int).Value = engine.CustomerID;

                if (updatePicture)
                {
                    cmd.Parameters.Add("@enginePictureFileName", SqlDbType.NVarChar, 255).Value =
                    string.IsNullOrWhiteSpace(engine.enginePictureFileName) ? (object)DBNull.Value : engine.enginePictureFileName;
                }

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static Engine GetEngineByRegistration(string serialNo)
        {
            Engine engine = null;
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                string query = @"
                SELECT engineSerialNo,
                   modelNo,
                   yearOfManufacture,
                   horsePower,
                   fuelType,
                   customerID,
                   enginePictureFileName
                FROM Engine
                WHERE engineSerialNo = @serialNumber";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@serialNumber", serialNo);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            engine = new Engine
                            {
                                EngineSerialNo = reader["engineSerialNo"].ToString(),
                                ModelNo = reader["modelNo"].ToString(),
                                YearOfManufacture = Convert.ToInt32(reader["yearOfManufacture"]),
                                Horsepower = Convert.ToInt32(reader["horsePower"]),
                                FuelType = reader["fuelType"].ToString(),
                                CustomerID = Convert.ToInt32(reader["customerID"]),

                                enginePictureFileName = reader["enginePictureFileName"] == DBNull.Value ? null : reader["enginePictureFileName"].ToString()
                            };
                        }
                    }
                }
            }

            return engine;
        }

        public static List<Engine> GetEnginesBySearch(string search)
        {
            List<Engine> engines = new List<Engine>(); 
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                string query = @" 
                    SELECT engineSerialNo, modelNo, yearOfManufacture, horsePower, fuelType, customerID,
                           enginePictureFileName FROM Engine 
                           WHERE engineSerialNo LIKE @search ORDER BY engineSerialNo";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + search + "%");
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Engine engine = new Engine
                            {
                                EngineSerialNo = reader["engineSerialNo"].ToString(),
                                ModelNo = reader["modelNo"].ToString(),
                                YearOfManufacture = Convert.ToInt32(reader["yearOfManufacture"]),
                                Horsepower = Convert.ToInt32(reader["horsePower"]),
                                FuelType = reader["fuelType"].ToString(),
                                CustomerID = Convert.ToInt32(reader["customerID"]),

                                enginePictureFileName = reader["enginePictureFileName"] == DBNull.Value ? null : reader["enginePictureFileName"].ToString()
                            };
                            engines.Add(engine);
                        }
                    }
                }
            }
            return engines;
        }
        public static int CountEnginesWithPicture(string fileName)
        {
            const string query = @"
        SELECT COUNT(*)
        FROM Engine
        WHERE enginePictureFileName = @FileName";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@FileName", SqlDbType.NVarChar, 255).Value = fileName;

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}
