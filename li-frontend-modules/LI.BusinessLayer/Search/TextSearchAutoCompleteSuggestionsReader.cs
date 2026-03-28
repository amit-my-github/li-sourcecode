using LI.Core.Extensions;
using System;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Text search auto complete suggestions reader class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class TextSearchAutoCompleteSuggestionsReader : BusinessBase, ITextSearchAutoCompleteSuggestionsReader
    {
        #region Methods

        /// <summary>
        /// Downloads the data.
        /// </summary>
        /// <param name="requestUrl">The request URL.</param>
        /// <param name="timeout">The timeout in milliseconds.</param>
        /// <param name="parameters">The configuration parameters.</param>
        /// <returns>
        /// Returns JSON string
        /// </returns>
        /// <exception></exception>
        /// <exception cref="Exception"></exception>
        [SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "RemoteApplicationUrl")]
        public string DownloadData(string requestUrl, int? timeout, NameValueCollection parameters)
        {
            HttpWebResponse resp = null;
            string data = null;
            try
            {
                var byteArray = Encoding.UTF8.GetBytes(GetAutoCompleteParameters(parameters));
                var req = (HttpWebRequest)WebRequest.Create(new Uri(requestUrl));
                req.Method = "POST";
                req.Accept = "application/json";
                req.ContentType = "application/x-www-form-urlencoded;charset=UTF-8";
                req.ContentLength = byteArray.Length;
                if (timeout.HasValue)
                {
                    req.Timeout = timeout.Value == 0 ? Timeout.Infinite : timeout.Value;
                }
                Stream resStream;
                using (resStream = req.GetRequestStream())
                {
                    resStream.Write(byteArray, 0, byteArray.Length);
                }

                resp = (HttpWebResponse)req.GetResponse();
                resStream = resp.GetResponseStream();
                if (resStream != null)
                {
                    using (var sr = new StreamReader(resStream, Encoding.GetEncoding("utf-8")))
                    {
                        data = sr.ReadToEnd();
                    }
                }
            }
            catch (WebException exception)
            {
                throw new Exception(exception.Message + Environment.NewLine + "[RemoteApplicationUrl]: " + requestUrl);
            }
            finally
            {
                resp?.Close();
            }
            return data;
        }

        /// <summary>
        /// Gets the automatic complete parameters.
        /// </summary>
        /// <param name="parameters">The configuration parameters.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string GetAutoCompleteParameters(NameValueCollection parameters)
        {
            if (parameters != null)
            {
                var queryParams = (from key in parameters.AllKeys
                                   from parameterValue in parameters.GetValues(key)
                                   select string.Format(CultureInfo.InvariantCulture, "{0}={1}", key, parameterValue.ToUrlEncode())).ToArray();
                return string.Join("&", queryParams);
            }
            return null;
        }
    }

    #endregion
}

