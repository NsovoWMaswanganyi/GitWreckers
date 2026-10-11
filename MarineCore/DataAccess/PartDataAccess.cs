using System;
using System.Data;
using System.Data.SqlClient;

namespace MarineCore.DataAccess
{
    /// <summary>
    /// Small part-specific database helpers used by shared infrastructure such as
    /// ImageHandler.ashx.
    /// </summary>
    public static class PartDataAccess
    {
        public static byte[] GetPartPictureBytes(int partId)
        {
            const string query = @"
                SELECT pictureOfPart
                FROM Part
                WHERE partID = @PartID";

            using (SqlConnection conn = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@PartID", SqlDbType.Int).Value = partId;

                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                {
                    return null;
                }

                return (byte[])result;
            }
        }

        /// <summary>
        /// Returns every part (ID + name only) for the manage-parts grid.
        /// Deliberately does NOT select pictureOfPart - only what the grid needs.
        /// Pass an empty searchTerm to get all parts.
        /// </summary>
        public static DataTable GetAllPartsWithImages(string[] exceptionOccur)
        {
            const string sqlCommand = @"SELECT partID AS PartID, partName AS PartName
                                        FROM Part
                                        ORDER BY partName";

            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                using (SqlCommand command = new SqlCommand(sqlCommand, conn))
                {
                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
                return dt;
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return null;
            }
        }

        /// <summary>
        /// Returns the full details of a single part, ready to populate the edit form.
        /// </summary>
        public static DataTable GetPartDetails(string partID, string[] exceptionOccur)
        {
            const string sqlCommand = @"SELECT partID AS PartID, partName AS PartName, unitCost AS UnitCost, markupPercentage AS MarkupPercentage, quantityInHand AS QuantityInHand
                                        FROM Part
                                        WHERE partID = @partID";

            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                using (SqlCommand command = new SqlCommand(sqlCommand, conn))
                {
                    command.Parameters.Add("@partID", SqlDbType.Int).Value = Convert.ToInt32(partID);

                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
                return dt;
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return null;
            }
        }

        /// <summary>
        /// Inserts a new part. imageBytes may be null for parts with no picture -
        /// the column then stores NULL, and ImageHandler falls back to the placeholder.
        /// Returns 1 on success, -1 if no rows affected, -2 on SQL error.
        /// </summary>
        public static int AddPart(string partName, string unitCost, string markup, string quantity, byte[] imageBytes, string[] exceptionOccur)
        {
            const string sqlCommand = @"INSERT INTO Part (partName, unitCost, markupPercentage, quantityInHand, pictureOfPart)
                                        VALUES (@partName, @unitCost, @markup, @quantity, @image)";

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                using (SqlCommand command = new SqlCommand(sqlCommand, conn))
                {
                    command.Parameters.Add("@partName", SqlDbType.VarChar, 100).Value = partName;
                    command.Parameters.Add("@unitCost", SqlDbType.Decimal).Value = Convert.ToDecimal(unitCost);
                    command.Parameters.Add("@markup", SqlDbType.Decimal).Value = Convert.ToDecimal(markup);
                    command.Parameters.Add("@quantity", SqlDbType.Int).Value = Convert.ToInt32(quantity);

                    SqlParameter imageParam = new SqlParameter("@image", SqlDbType.VarBinary, -1);
                    imageParam.Value = (imageBytes != null && imageBytes.Length > 0)
                        ? (object)imageBytes
                        : DBNull.Value;
                    command.Parameters.Add(imageParam);

                    conn.Open();
                    int code = command.ExecuteNonQuery();

                    return code == 1 ? 1 : -1;
                }
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return -2;
            }
        }

        /// <summary>
        /// Updates an existing part. If imageBytes is null or empty, the existing
        /// picture is kept - only the text fields are updated.
        /// Returns 1 on success, -1 if no rows affected, -2 on SQL error.
        /// </summary>
        public static int UpdatePart(string partID, string partName, string unitCost, string markup, string quantity, byte[] imageBytes, string[] exceptionOccur)
        {
            string sqlCommand = @"UPDATE Part
                                  SET partName = @partName,
                                      unitCost = @unitCost,
                                      markupPercentage = @markup,
                                      quantityInHand = @quantity";

            bool hasImage = imageBytes != null && imageBytes.Length > 0;

            if (hasImage)
            {
                sqlCommand += ", pictureOfPart = @image";
            }

            sqlCommand += " WHERE partID = @partID";

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                using (SqlCommand command = new SqlCommand(sqlCommand, conn))
                {
                    command.Parameters.Add("@partID", SqlDbType.Int).Value = Convert.ToInt32(partID);
                    command.Parameters.Add("@partName", SqlDbType.VarChar, 100).Value = partName;
                    command.Parameters.Add("@unitCost", SqlDbType.Decimal).Value = Convert.ToDecimal(unitCost);
                    command.Parameters.Add("@markup", SqlDbType.Decimal).Value = Convert.ToDecimal(markup);
                    command.Parameters.Add("@quantity", SqlDbType.Int).Value = Convert.ToInt32(quantity);

                    if (hasImage)
                    {
                        SqlParameter imageParam = new SqlParameter("@image", SqlDbType.VarBinary, -1);
                        imageParam.Value = imageBytes;
                        command.Parameters.Add(imageParam);
                    }

                    conn.Open();
                    int code = command.ExecuteNonQuery();

                    return code == 1 ? 1 : -1;
                }
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return -2;
            }
        }

        /// <summary>
        /// Searches parts by name or part ID. Pass a non-empty searchTerm.
        /// </summary>
        public static DataTable SearchParts(string searchTerm, string[] exceptionOccur)
        {
            const string sqlCommand = @"SELECT partID AS PartID, partName AS PartName
                                        FROM Part
                                        WHERE partName LIKE @searchTerm
                                           OR CAST(partID AS VARCHAR(20)) LIKE @searchTerm
                                        ORDER BY partName";

            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                using (SqlCommand command = new SqlCommand(sqlCommand, conn))
                {
                    command.Parameters.Add("@searchTerm", SqlDbType.VarChar, 200).Value = "%" + (searchTerm ?? "") + "%";

                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
                return dt;
            }
            catch (SqlException ex)
            {
                exceptionOccur[0] = ex.Message;
                return null;
            }
        }
    }
}

