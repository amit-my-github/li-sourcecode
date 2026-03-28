using LI.SolrClient.Exceptions;
using LI.SolrClient.Log;
using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;

namespace LI.SolrClient.Commands
{
    /// <summary>
    /// Solr connection class
    /// </summary>
    public class SolrConnection : ISolrConnection
    {
        #region Member variables

        /// <summary>
        /// The default retry interval
        /// </summary>
        private const int DefaultRetryInterval = 30000;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the duration.
        /// </summary>
        /// <value>
        /// The duration.
        /// </value>
        public long Duration { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Get content with post method.
        /// </summary>
        /// <param name="connectionData">The connection data.</param>
        /// <param name="postContent">Content of the post.</param>
        /// <returns>
        /// Return downloaded string content
        /// </returns>
        /// <exception cref="SolrConnectionException"></exception>
        [SuppressMessage("Microsoft.Usage", "CA2234:PassSystemUriObjectsInsteadOfStrings")]
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "RemoteApplicationUrl")]
        [ExcludeFromCodeCoverage]
        public string PostToGetContent(ConnectionData connectionData, string postContent)
        {
            if (connectionData == null)
            {
                throw new ArgumentNullException(nameof(connectionData));
            }
            Reset();
            var postBytes = GetPostBytes(postContent);
            var retryCount = 0;
            while (true)
            {
                if (retryCount > 0)
                {
                    Thread.Sleep(GetRetryInterval(connectionData.RetryInterval));
                }
                var timer = Stopwatch.StartNew();
                var request = (HttpWebRequest)WebRequest.Create(connectionData.Url);
                request.Method = "POST";
                request.ContentType = connectionData.ContentType;
                request.Timeout = connectionData.Timeout == 0 ? Timeout.Infinite : connectionData.Timeout;
                request.ContentLength = postBytes.Length;
                HttpWebResponse response = null;
                try
                {
                    using (var postData = request.GetRequestStream())
                    {
                        postData.Write(postBytes, 0, postBytes.Length);
                    }

                    response = (HttpWebResponse)request.GetResponse();
                    var responseStream = response.GetResponseStream();
                    var responseText = string.Empty;
                    if (responseStream != null)
                    {
                        using (var sr = new StreamReader(responseStream, Encoding.UTF8, true))
                        {
                            responseText = sr.ReadToEnd();
                        }
                    }
                    return responseText;
                }
                catch (WebException ex)
                {
                    LogManager.LogError(connectionData.Url, postContent, ex);
                    if (string.Equals(ex.Message, "The operation has timed out", StringComparison.OrdinalIgnoreCase) && connectionData.RetryOnTimeout && retryCount == 0)
                    {
                        retryCount++;
                    }
                    else
                    {
                        var remoteApplicationUrl = Environment.NewLine + "[RemoteApplicationUrl]: " + connectionData.Url + Environment.NewLine;
                        if (ex.Response == null)
                        {
                            throw new SolrConnectionException(remoteApplicationUrl, ex);
                        }
                        var responseText = string.Empty;
                        var errorStream = ex.Response.GetResponseStream();
                        if (errorStream != null)
                        {
                            using (var sr = new StreamReader(errorStream, Encoding.UTF8, true))
                            {
                                responseText = sr.ReadToEnd();
                            }
                        }
                        var errorMessage = "Stream Response: " + responseText + remoteApplicationUrl;
                        throw new SolrConnectionException(errorMessage, ex);
                    }
                }
                finally
                {
                    response?.Close();
                    timer.Stop();
                    Duration = timer.ElapsedMilliseconds;
                }
            }
        }

        /// <summary>
        /// Get HttpStatusCode with post method.
        /// </summary>
        /// <param name="connectionData">The connection data.</param>
        /// <param name="postContent">Content of the post.</param>
        /// <returns>
        /// Returns HTTP status code
        /// </returns>
        /// <exception cref="SolrConnectionException"></exception>
        [SuppressMessage("Microsoft.Usage", "CA2234:PassSystemUriObjectsInsteadOfStrings")]
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "RemoteApplicationUrl")]
        [ExcludeFromCodeCoverage]
        public HttpStatusCode PostToGetStatusCode(ConnectionData connectionData, string postContent)
        {
            if (connectionData == null)
            {
                throw new ArgumentNullException(nameof(connectionData));
            }
            Reset();
            var timer = Stopwatch.StartNew();
            var postBytes = GetPostBytes(postContent);
            var request = (HttpWebRequest)WebRequest.Create(connectionData.Url);
            request.Method = "POST";
            request.ContentType = connectionData.ContentType;
            request.Timeout = connectionData.Timeout == 0 ? Timeout.Infinite : connectionData.Timeout;
            request.ContentLength = postBytes.Length;
            try
            {
                using (var postData = request.GetRequestStream())
                {
                    postData.Write(postBytes, 0, postBytes.Length);
                }

                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    return response.StatusCode;
                }
            }
            catch (WebException ex)
            {
                LogManager.LogError(connectionData.Url, postContent, ex);
                var remoteApplicationUrl = Environment.NewLine + "[RemoteApplicationUrl]: " + connectionData.Url + Environment.NewLine;
                if (ex.Response == null)
                {
                    throw new SolrConnectionException(remoteApplicationUrl, ex);
                }
                var responseText = string.Empty;
                var responseStream = ex.Response.GetResponseStream();
                if (responseStream != null)
                {
                    using (var sr = new StreamReader(responseStream, Encoding.UTF8, true))
                    {
                        responseText = sr.ReadToEnd();
                    }
                }
                var errorMessage = "Stream Response: " + responseText;
                throw new SolrConnectionException(errorMessage + remoteApplicationUrl, ex);
            }
            finally
            {
                timer.Stop();
                Duration = timer.ElapsedMilliseconds;
            }
        }

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="connectionData">The connection data.</param>
        /// <returns>
        /// Returns content
        /// </returns>
        /// <exception cref="SolrConnectionException"></exception>
        [SuppressMessage("Microsoft.Usage", "CA2234:PassSystemUriObjectsInsteadOfStrings")]
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "RemoteApplicationUrl")]
        [ExcludeFromCodeCoverage]
        public string GetContent(ConnectionData connectionData)
        {
            if (connectionData == null)
            {
                throw new ArgumentNullException(nameof(connectionData));
            }
            Reset();
            var timer = Stopwatch.StartNew();
            var request = (HttpWebRequest)WebRequest.Create(connectionData.Url);
            request.Timeout = connectionData.Timeout == 0 ? Timeout.Infinite : connectionData.Timeout;
            HttpWebResponse response = null;
            try
            {
                response = (HttpWebResponse) request.GetResponse();
                var responseStream = response.GetResponseStream();
                var responseText = string.Empty;
                if (responseStream != null)
                {
                    using (var sr = new StreamReader(responseStream, Encoding.UTF8, true))
                    {
                        responseText = sr.ReadToEnd();
                    }
                }
                return responseText;
            }
            catch (WebException ex)
            {
                LogManager.LogError(connectionData.Url, string.Empty, ex);
                var errorMessage = Environment.NewLine + "[RemoteApplicationUrl]: " + connectionData.Url + Environment.NewLine;
                throw new SolrConnectionException(errorMessage, ex);
            }
            finally
            {
                response?.Close();
                timer.Stop();
                Duration = timer.ElapsedMilliseconds;
            }
        }

        /// <summary>
        /// Gets the HttpStatusCode.
        /// </summary>
        /// <param name="connectionData">The connection data.</param>
        /// <returns>
        /// Returns HTTP status code
        /// </returns>
        /// <exception cref="SolrConnectionException"></exception>
        [SuppressMessage("Microsoft.Usage", "CA2234:PassSystemUriObjectsInsteadOfStrings")]
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "RemoteApplicationUrl")]
        [ExcludeFromCodeCoverage]
        public HttpStatusCode GetStatusCode(ConnectionData connectionData)
        {
            if (connectionData == null)
            {
                throw new ArgumentNullException(nameof(connectionData));
            }
            Reset();
            var timer = Stopwatch.StartNew();
            var request = (HttpWebRequest)WebRequest.Create(connectionData.Url);
            request.Timeout = connectionData.Timeout == 0 ? Timeout.Infinite : connectionData.Timeout;
            try
            {
                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    return response.StatusCode;
                }
            }
            catch (WebException ex)
            {
                LogManager.LogError(connectionData.Url, string.Empty, ex);
                var errorMessage = "[RemoteApplicationUrl]: " + connectionData.Url + Environment.NewLine;
                throw new SolrConnectionException(errorMessage, ex);
            }
            finally
            {
                timer.Stop();
                Duration = timer.ElapsedMilliseconds;
            }
        }

        /// <summary>
        /// Gets the post content bytes.
        /// </summary>
        /// <param name="content">The content.</param>
        /// <returns>
        /// Returns content bytes
        /// </returns>
        public static byte[] GetPostBytes(string content)
        {
            return Encoding.UTF8.GetBytes(content);
        }

        /// <summary>
        /// Gets the retry interval.
        /// </summary>
        /// <param name="retryInterval">The retry interval.</param>
        /// <returns>Returns retry interval</returns>
        private static int GetRetryInterval(int? retryInterval)
        {
            return retryInterval.HasValue && retryInterval.Value > 0 ? retryInterval.Value : DefaultRetryInterval;
        }

        /// <summary>
        /// Resets this instance.
        /// </summary>
        private void Reset()
        {
            Duration = 0;
        }

        #endregion
    }
}
