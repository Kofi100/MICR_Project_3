using Microsoft.Data.SqlClient;

namespace DataAccessLogic
{
    public static class Connection
    {
        public static SqlConnection Connect(string connectionString)
        {
            
            try
            {
                //connectionString = Encryption.DecryptString(connectionString);
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();
                return conn;
            }
            catch (SqlException sqlEx)
            {
                throw new Exception("SQL Exception: " + sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Error opening SQL connection: " + ex.Message, ex);
            }
        }

        public static async Task<SqlConnection> ConnectAsync(string connectionString)
        {
           
            try
            {
                //connectionString = Encryption.DecryptString(connectionString);
                SqlConnection conn = new SqlConnection(connectionString);
                await conn.OpenAsync();
                return conn;
            }
            catch (SqlException sqlEx)
            {
                throw new Exception("SQL Exception: " + sqlEx.Message, sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Error opening SQL connection asynchronously: " + ex.Message, ex);
            }
        }
    }
}

