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
    }
}
