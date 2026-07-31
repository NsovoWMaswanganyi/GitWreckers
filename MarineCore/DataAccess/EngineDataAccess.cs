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
        /// </summary>
        public static List<Engine> GetEnginesByCustomer(int customerId)
        {
            var engines = new List<Engine>();

            const string query = @"
                SELECT engineSerialNo, customerID, modelNo, yearOfManufacture,
                       horsepower, fuelType, notes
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
        /// no matching engine exists.
        /// </summary>
        public static Engine GetEngineBySerial(string engineSerialNo)
        {
            const string query = @"
                SELECT engineSerialNo, customerID, modelNo, yearOfManufacture,
                       horsepower, fuelType, notes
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
        /// Maps the current row of a SqlDataReader to an Engine object.
        /// Kept as one shared method so both queries above build the object the same way.
        /// </summary>
        private static Engine MapEngine(SqlDataReader reader)
        {
            return new Engine
            {
                EngineSerialNo = reader["engineSerialNo"].ToString(),
                CustomerID = Convert.ToInt32(reader["customerID"]),
                ModelNo = reader["modelNo"].ToString(),
                YearOfManufacture = Convert.ToInt32(reader["yearOfManufacture"]),
                Horsepower = Convert.ToInt32(reader["horsepower"]),
                FuelType = reader["fuelType"] == DBNull.Value ? "" : reader["fuelType"].ToString(),
                Notes = reader["notes"] == DBNull.Value ? "" : reader["notes"].ToString()
            };
        }
        public static bool AddEngine(Engine engine)
        {
            const string query = @"
        INSERT INTO Engine
        (
            engineSerialNo,
            customerID,
            modelNo,
            yearOfManufacture,
            horsepower,
            fuelType,
            notes
        )
        VALUES
        (
            @EngineSerialNo,
            @CustomerID,
            @ModelNo,
            @YearOfManufacture,
            @Horsepower,
            @FuelType,
            @Notes
        )";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@EngineSerialNo", SqlDbType.VarChar, 50).Value = engine.EngineSerialNo;
                cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = engine.CustomerID;
                cmd.Parameters.Add("@ModelNo", SqlDbType.VarChar, 50).Value = engine.ModelNo;
                cmd.Parameters.Add("@YearOfManufacture", SqlDbType.Int).Value = engine.YearOfManufacture;
                cmd.Parameters.Add("@Horsepower", SqlDbType.Int).Value = engine.Horsepower;
                cmd.Parameters.Add("@FuelType", SqlDbType.VarChar, 50).Value = engine.FuelType;
                cmd.Parameters.Add("@Notes", SqlDbType.VarChar).Value = engine.Notes;

                conn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}