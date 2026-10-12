using System;
using System.Data;
using System.Data.SqlClient;

namespace MarineCore.DataAccess
{
    
    public static class PartDataAccess
    {
        
        public static string GetPartPictureFileName(int partId)
        {
            const string query = @"
            SELECT partPictureFileName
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

                return result.ToString();
            }
        }

        /// <summary>
        /// Returns every part (ID + name only) for the manage-parts grid.
        /// Deliberately does NOT select pictureOfPart - only what the grid needs.
        /// Pass an empty searchTerm to get all parts.
        /// </summary>
        public static DataTable GetAllPartsWithImages(string[] exceptionOccur)
        {
            const string sqlCommand = @"
        SELECT
            partID              AS PartID,
            partName            AS PartName,
            partPictureFileName AS partPictureFileName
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
            const string sqlCommand = @"SELECT partID AS PartID, partName AS PartName, unitCost AS UnitCost, markupPercentage AS MarkupPercentage, quantityInHand AS QuantityInHand, partPictureFileName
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
        /// Inserts a new part. partPictureFileName may be null or empty for parts
        /// with no picture — the column stores NULL, and the page falls back to
        /// the placeholder image.
        /// Returns 1 on success, -1 if no rows affected, -2 on SQL error.
        /// </summary>
        public static int AddPart(string partName,string unitCost,string markup,string quantity,string partPictureFileName,string[] exceptionOccur)
        {
            const string sqlCommand = @"
                INSERT INTO Part
                    (partName, unitCost, markupPercentage, quantityInHand, partPictureFileName)
                VALUES
                    (@partName, @unitCost, @markup, @quantity, @partPictureFileName)";

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                using (SqlCommand command = new SqlCommand(sqlCommand, conn))
                {
                    command.Parameters.Add("@partName", SqlDbType.VarChar, 100)
                        .Value = partName;

                    command.Parameters.Add("@unitCost", SqlDbType.Decimal)
                        .Value = Convert.ToDecimal(unitCost);

                    command.Parameters.Add("@markup", SqlDbType.Decimal)
                        .Value = Convert.ToDecimal(markup);

                    command.Parameters.Add("@quantity", SqlDbType.Int)
                        .Value = Convert.ToInt32(quantity);

                    command.Parameters.Add("@partPictureFileName", SqlDbType.NVarChar, 255)
                        .Value = string.IsNullOrWhiteSpace(partPictureFileName)
                            ? (object)DBNull.Value
                            : partPictureFileName;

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
        /// Updates an existing part.
        /// If partPictureFileName is null or empty, the existing picture is kept —
        /// only the text fields are updated.
        /// Returns 1 on success, -1 if no rows affected, -2 on SQL error.
        /// </summary>
        public static int UpdatePart(string partID,string partName,string unitCost,string markup,string quantity,string partPictureFileName,string[] exceptionOccur)
        {
            string sqlCommand = @"
                UPDATE Part
                SET partName = @partName,
                    unitCost = @unitCost,
                    markupPercentage = @markup,
                    quantityInHand = @quantity";

            bool hasNewImage = !string.IsNullOrWhiteSpace(partPictureFileName);

            if (hasNewImage)
            {
                sqlCommand += ", partPictureFileName = @partPictureFileName";
            }

            sqlCommand += " WHERE partID = @partID";

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                using (SqlCommand command = new SqlCommand(sqlCommand, conn))
                {
                    command.Parameters.Add("@partID", SqlDbType.Int)
                        .Value = Convert.ToInt32(partID);

                    command.Parameters.Add("@partName", SqlDbType.VarChar, 100)
                        .Value = partName;

                    command.Parameters.Add("@unitCost", SqlDbType.Decimal)
                        .Value = Convert.ToDecimal(unitCost);

                    command.Parameters.Add("@markup", SqlDbType.Decimal)
                        .Value = Convert.ToDecimal(markup);

                    command.Parameters.Add("@quantity", SqlDbType.Int)
                        .Value = Convert.ToInt32(quantity);

                    if (hasNewImage)
                    {
                        command.Parameters.Add("@partPictureFileName", SqlDbType.NVarChar, 255)
                            .Value = partPictureFileName;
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
            const string sqlCommand = @"
        SELECT
            partID              AS PartID,
            partName            AS PartName,
            partPictureFileName AS partPictureFileName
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

