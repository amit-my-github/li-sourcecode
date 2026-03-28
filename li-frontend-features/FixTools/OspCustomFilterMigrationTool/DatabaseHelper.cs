using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace OspCustomFilterMigrationTool
{
    /// <summary>
    /// Database helper class
    /// </summary>
    public static class DatabaseHelper
    {
        /// <summary>
        /// Gets the data set.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="connectionString">The connection string.</param>
        /// <returns>Returns dataset</returns>
        public static DataSet GetDataSet(string query, string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                SqlCommand command = null;
                SqlDataAdapter adapter = null;
                try
                {
                    connection.Open();
                    command = new SqlCommand(query, connection) { CommandTimeout = 0 };
                    adapter = new SqlDataAdapter(command);
                    DataSet ds = new DataSet();
                    adapter.Fill(ds);
                    return ds;
                }
                finally
                {
                    adapter?.Dispose();
                    command?.Dispose();
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }
        }

        /// <summary>
        /// Executes the non query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="connectionString">The connection string.</param>
        /// <param name="parameters">The parameters.</param>
        public static void ExecuteNonQuery(string query, string connectionString, List<SqlParameter> parameters)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                SqlCommand command = null;
                try
                {
                    connection.Open();
                    command = new SqlCommand(query, connection) { CommandTimeout = 0 };
                    if (parameters != null && parameters.Count > 0)
                    {
                        command.Parameters.AddRange(parameters.ToArray());
                    }
                    command.ExecuteNonQuery();
                }
                finally
                {
                    command?.Dispose();
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }
        }
    }
}
