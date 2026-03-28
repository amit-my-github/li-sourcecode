using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace ApiSecretKeyMigration
{
    class Program
    {
        /// <summary>
        /// The PBKDF hash separator
        /// </summary>
        private const char PbkdfHashSeparator = ':';

        static void Main()
        {
            var data = GetUsersApi();
            if (data?.Tables.Count > 0 && data.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in data.Tables[0].Rows)
                {
                    Guid guid;
                    if (Guid.TryParse(dr["ApiSecretKey"].ToString(), out guid))
                    {
                        ExecuteNonQuery("UPDATE AppUser SET ApiSecretKey=@ApiSecretKey,ApiSecretKey_Backup=@OldApiSecretKey WHERE UserID=@UserID ", ConfigurationManager.AppSettings["SqlConnectionString"], new List<SqlParameter> { new SqlParameter { ParameterName = "@ApiSecretKey", Value = CreatePbkdf2Hash(guid.ToString()) }, new SqlParameter { ParameterName = "@OldApiSecretKey", Value = guid.ToString() }, new SqlParameter { ParameterName = "@UserID", Value = Convert.ToInt32(dr["UserID"]) } });
                    }
                }
            }
        }


        /// <summary>
        /// Gets the users API.
        /// </summary>
        /// <returns>
        /// Returns Data set
        /// </returns>
        private static DataSet GetUsersApi()
        {
            var query = new StringBuilder("SELECT Appuser.UserID,Appuser.ApiSecretKey FROM Appuser WHERE ISNULL(Appuser.ApiSecretKey,'') <> '' ");
            return GetDataSet(query.ToString(), ConfigurationManager.AppSettings["SqlConnectionString"]);
        }

        /// <summary>
        /// Gets the data set.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="connectionString">The connection string.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        private static DataSet GetDataSet(string query, string connectionString)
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
        private static void ExecuteNonQuery(string query, string connectionString, List<SqlParameter> parameters)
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

        /// <summary>
        /// Creates the PBKDF2 hash.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns PBKDF2 hash
        /// </returns>
        public static string CreatePbkdf2Hash(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            var salt = GetRandomSalt();
            var hash = GetPbkdf2(value, salt);
            return string.Format(CultureInfo.InvariantCulture, "v1{0}{1}{2}{3}", PbkdfHashSeparator, Convert.ToBase64String(salt), PbkdfHashSeparator, Convert.ToBase64String(hash));
        }
        /// <summary>
        /// Gets the random salt.
        /// </summary>
        /// <returns>
        /// Returns salt bytes
        /// </returns>
        private static byte[] GetRandomSalt()
        {
            var salt = new byte[32];
            using (var rngCsp = new RNGCryptoServiceProvider())
            {
                rngCsp.GetBytes(salt);
            }
            return salt;
        }

        /// <summary>
        /// Gets the PBKDF2.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="salt">The salt.</param>
        /// <returns>
        /// Returns bytes
        /// </returns>
        private static byte[] GetPbkdf2(string value, byte[] salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(value, salt))
            {

                pbkdf2.IterationCount = 3764; //Don't change IterationCount. Change will affect existing hash.

                return pbkdf2.GetBytes(32);

            }
        }

    }
}
