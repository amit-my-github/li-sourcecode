using LI.Core.Extensions;
using LI.Core.Security.Cryptography;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Core.Security
{
    /// <summary>
    /// Query string validator class
    /// </summary>
    public static class QueryStringValidator
    {
        #region Member variables

        /// <summary>
        /// The checksum query string
        /// </summary>
        public const string ChecksumQueryString = "qkey";

        /// <summary>
        /// The salt
        /// </summary>
        private const string Salt = "#@tEMp$2013@#";

        #endregion

        #region Methods

        /// <summary>
        /// Gets the checksum.
        /// </summary>
        /// <param name="queryPairs">The query pairs.</param>
        /// <returns>
        /// Returns checksum
        /// </returns>
        public static string GetChecksum(Dictionary<string, string> queryPairs)
        {
            return GetChecksum(queryPairs, true);
        }

        /// <summary>
        /// Gets the checksum.
        /// </summary>
        /// <param name="queryPairs">The query pairs.</param>
        /// <param name="useSHA512">if set to <c>true</c> use SHA512.</param>
        /// <returns>
        /// Returns checksum
        /// </returns>
        public static string GetChecksum(Dictionary<string, string> queryPairs, bool useSHA512)
        {
            if (queryPairs == null || queryPairs.Count <= 0)
            {
                return null;
            }
            var sortedData = queryPairs.OrderBy(item => item.Key.ToUpper(CultureInfo.InvariantCulture)).ToDictionary(x => x.Key, x => x.Value);
            return CreateChecksum(sortedData, useSHA512);
        }

        /// <summary>
        /// Determines whether the specified checksum is valid.
        /// </summary>
        /// <param name="checksum">The checksum.</param>
        /// <param name="queryPairs">The query pairs.</param>
        /// <returns>Returns true if the specified check sum is valid; otherwise returns false.</returns>
        public static bool IsValid(string checksum, Dictionary<string, string> queryPairs)
        {
            var useSHA512 = !string.IsNullOrWhiteSpace(checksum) && checksum.Length > 40;
            return string.Equals(checksum, GetChecksum(queryPairs, useSHA512), StringComparison.Ordinal);
        }

        /// <summary>
        /// Gets the query string with checksum.
        /// </summary>
        /// <param name="queryPairs">The query pairs.</param>
        /// <returns>
        /// Returns query string with checksum
        /// </returns>
        public static string GetQueryStringWithChecksum(Dictionary<string, string> queryPairs)
        {
            return GetQueryStringWithChecksum(queryPairs, ChecksumQueryString);
        }

        /// <summary>
        /// Gets the query string with checksum.
        /// </summary>
        /// <param name="queryPairs">The query pairs.</param>
        /// <param name="checksumQueryString">The checksum query string.</param>
        /// <returns>
        /// Returns query string with checksum
        /// </returns>
        public static string GetQueryStringWithChecksum(Dictionary<string, string> queryPairs, string checksumQueryString)
        {
            if (queryPairs == null || queryPairs.Count <= 0)
            {
                return null;
            }
            var queryString = new StringBuilder();
            const string paramFormat = "{0}={1}";
            var sortedData = queryPairs.OrderBy(item => item.Key.ToUpper(CultureInfo.InvariantCulture)).ToDictionary(x => x.Key, x => x.Value);
            foreach (var pair in sortedData)
            {
                if (queryString.Length > 0)
                {
                    queryString.Append("&");
                }
                queryString.Append(string.Format(CultureInfo.InvariantCulture, paramFormat, pair.Key, pair.Value.ToUrlEncode()));
            }
            if (queryString.Length > 0)
            {
                queryString.Append("&");
            }
            queryString.Append(string.Format(CultureInfo.InvariantCulture, paramFormat, checksumQueryString, CreateChecksum(sortedData, true).ToUrlEncode()));
            return queryString.ToString();
        }

        /// <summary>
        /// Creates the checksum.
        /// </summary>
        /// <param name="sortedData">The sorted data.</param>
        /// <param name="useSHA512">if set to <c>true</c> use SHA512.</param>
        /// <returns>
        /// Returns checksum
        /// </returns>
        private static string CreateChecksum(Dictionary<string, string> sortedData, bool useSHA512)
        {
            var checksum = new StringBuilder();
            foreach (var pair in sortedData)
            {
                if (checksum.Length > 0)
                {
                    checksum.Append(Salt);
                }
                checksum.Append(pair.Key.ToUpper(CultureInfo.InvariantCulture) + "=" + pair.Value);
            }
            return useSHA512 ? CryptoServiceProvider.GetSHA512Hash(checksum.ToString()) : CryptoServiceProvider.GetSHA1Hash(checksum.ToString());
        }

        #endregion
    }
}
