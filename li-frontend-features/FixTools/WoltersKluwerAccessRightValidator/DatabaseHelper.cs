using System.Data;
using System.Data.SqlClient;

namespace WoltersKluwerAccessRightValidator
{
    /// <summary>
    /// Database helper class
    /// </summary>
    public static class DatabaseHelper
    {
        #region Methods

        /// <summary>
        /// Gets the data set.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="connectionString">The connection string.</param>
        /// <returns>Returns data-set</returns>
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
                    var ds = new DataSet();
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
        
        #endregion
    }
}
