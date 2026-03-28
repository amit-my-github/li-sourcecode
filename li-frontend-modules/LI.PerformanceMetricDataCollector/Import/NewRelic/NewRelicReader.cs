using LI.PerformanceMetricDataCollector.Log;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Text;

namespace LI.PerformanceMetricDataCollector.Import.NewRelic
{
    /// <summary>
    /// New relic reader class
    /// </summary>
    /// <seealso cref="INewRelicReader" />
    [ExcludeFromCodeCoverage]
    public class NewRelicReader : INewRelicReader
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        #endregion

        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NewRelicReader"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        public NewRelicReader(ILogger logger)
        {
            _logger = logger;
        }

        #endregion


        #region Methods

        /// <summary>
        /// Downloads the data.
        /// </summary>
        /// <param name="requestUrl">The request URL.</param>
        /// <param name="query">The query.</param>
        /// <param name="apiKey">The API key.</param>
        /// <returns>
        /// Returns JSON string
        /// </returns>
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "RemoteApplicationUrl")]
        [SuppressMessage("Microsoft.Usage", "CA2202:Do not dispose objects multiple times")]
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.PerformanceMetricDataCollector.Log.LogData.set_Message(System.String)")]
        public string DownloadData(string requestUrl, string query, string apiKey)
        {
            string data = null;
            if (!string.IsNullOrWhiteSpace(requestUrl) && !string.IsNullOrWhiteSpace(query) && !string.IsNullOrWhiteSpace(apiKey))
            {
                HttpWebResponse resp = null;
                Stream resStream = null;
                try
                {
                    var req = (HttpWebRequest)WebRequest.Create(new Uri(requestUrl));
                    req.Accept = "application/json";
                    req.Method = WebRequestMethods.Http.Post;
                    req.ContentType = "application/graphql";
                    req.Timeout = 15000;
                    req.Headers.Add("API-Key", apiKey);
                    var byteArray = Encoding.UTF8.GetBytes(query);
                    req.ContentLength = byteArray.Length;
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
                            resStream = null;
                            data = sr.ReadToEnd();
                        }
                    }
                }
                catch (WebException exception)
                {
                    _logger.Error(new LogData{Message = string.Join(exception.ToString(), Environment.NewLine, "[RemoteApplicationUrl]: ", requestUrl) });
                }
                finally
                {
                    resStream?.Close();
                    resp?.Close();
                }
            }
            return data;
        }

        #endregion

    }
}
