using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QL_DiemHocTap.DAL
{
    public static class DatabaseHelper
    {
        private static string _customConnectionString = null;

        public static string ConnectionString
        {
            get
            {
                if (!string.IsNullOrEmpty(_customConnectionString))
                    return _customConnectionString;

                try
                {
                    var conn = ConfigurationManager.ConnectionStrings["QL_DiemTHCS"];
                    if (conn != null && !string.IsNullOrEmpty(conn.ConnectionString))
                        return conn.ConnectionString;
                }
                catch { }

                return "Server=localhost,1433;Database=QL_DiemTHCS;User Id=sa;Password=Admin@123;TrustServerCertificate=True;";
            }
            set
            {
                _customConnectionString = value;
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static bool TestConnection(string connStr = null)
        {
            string checkStr = string.IsNullOrEmpty(connStr) ? ConnectionString : connStr;
            using (SqlConnection conn = new SqlConnection(checkStr))
            {
                try
                {
                    conn.Open();
                    return conn.State == ConnectionState.Open;
                }
                catch
                {
                    return false;
                }
            }
        }

        public static DataTable ExecuteDataTable(string procName, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(procName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public static int ExecuteNonQuery(string procName, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(procName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static object ExecuteScalar(string procName, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(procName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    conn.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}
