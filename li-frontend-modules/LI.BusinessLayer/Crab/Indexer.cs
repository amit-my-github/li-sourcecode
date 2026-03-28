using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Crab.Data;
using LI.BusinessLayer.Exceptions;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Common.Constants.Library;
using LI.Core.Extensions;
using LI.Logging.Log4NetLogger;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Crab
{
    /// <summary>
    /// Indexer class
    /// </summary>
    public class Indexer : BusinessBase, IIndexer
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the Indexer class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public Indexer(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Post the data.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="action">The action.</param>
        /// <param name="customerName">Name of the customer.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns crab response
        /// </returns>
        /// <exception cref="CrabException">Throws CrabException if any exception occurs while posting data</exception>
        [ExcludeFromCodeCoverage]
        public string PostData(string data, string action, string customerName, int userId)
        {
            var crabUrl = GetCrabUrl(action, customerName, userId);
            return string.IsNullOrWhiteSpace(data) || string.IsNullOrWhiteSpace(crabUrl) ? string.Empty : PostToCrab(data, action, crabUrl, ConfigurationParameter.SolrRequestTimeout);
        }
        
        /// <summary>
        /// Posts the data.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="action">The action.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="customerName">Name of the customer.</param>
        /// <returns>
        /// Returns the document id
        /// </returns>
        [ExcludeFromCodeCoverage]
        public string PostData(string data, string action, ICollection<string> documentIds, string customerName)
        {
            var documentId = string.Empty;
            var crabUrl = GetCrabUrl(action, customerName);
            if (!string.IsNullOrWhiteSpace(crabUrl) && !string.IsNullOrWhiteSpace(data))
            {
                var result = PostToCrab(data, action, crabUrl, ConfigurationParameter.InternalContentCrabRequestTimeout);
                if (!string.IsNullOrWhiteSpace(result) && string.Equals(action, LibraryCatalogOperation.Add, StringComparison.OrdinalIgnoreCase))
                {
                    documentId = ParseOutput(result);
                }
            }
            return documentId;
        }

        /// <summary>
        /// Posts the data.
        /// </summary>
        /// <param name="action">The action.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="customerName">Name of the customer.</param>
        /// <returns>
        /// Returns the status
        /// </returns>
        [ExcludeFromCodeCoverage]
        public string PostData(string action, ICollection<string> documentIds, string customerName)
        {
            var status = string.Empty;
            var crabUrl = GetCrabUrl(action, customerName);
            if (!string.IsNullOrWhiteSpace(crabUrl) && string.Equals(action, LibraryCatalogOperation.Delete, StringComparison.OrdinalIgnoreCase) && documentIds.HasItem())
            {
                var data = GetDocumentIdQuery(documentIds);
                if (!string.IsNullOrWhiteSpace(data))
                {
                    var result = PostToCrab(data, action, crabUrl, ConfigurationParameter.InternalContentCrabRequestTimeout);
                    if (!string.IsNullOrWhiteSpace(result))
                    {
                        status = ResponseStatus.Success;
                    }
                }
            }
            return status;
        }

        /// <summary>
        /// Posts the data to crab service.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Crab service response
        /// </returns>
        [ExcludeFromCodeCoverage]
        public CrabServiceResponse PostData(CrabServiceRequest request)
        {
            var response = new CrabServiceResponse { Status = ResponseStatus.Fail };
            if(request != null && !string.IsNullOrWhiteSpace(request.ServiceUrl))
            {
                if(string.Equals(request.Action, CrabActionType.Delete, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(request.DocumentId))
                {
                    request.Data = GetDocumentIdQuery(new List<string> { request.DocumentId });
                }
                if (!string.IsNullOrWhiteSpace(request.Data))
                {
                    var result = PostToCrab(request.Data, request.Action, request.ServiceUrl, CrabConfigurationParameter.RequestTimeout);
                    if (!string.IsNullOrWhiteSpace(result)) 
                    {
                        response.Data = result;
                        response.Status = ResponseStatus.Success;
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Posts to crab.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="action">The action.</param>
        /// <param name="crabUrl">The crab URL.</param>
        /// <param name="timeout">The timeout.</param>
        /// <returns>
        /// Returns crab response
        /// </returns>
        /// <exception cref="CrabException"></exception>
        /// <exception cref="WebException"></exception>
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "RemoteApplicationUrl")]
        [ExcludeFromCodeCoverage]
        private static string PostToCrab(string data, string action, string crabUrl, int timeout)
        {
            HttpWebResponse resp = null;
            StreamReader sr = null;
            string result;
            try
            {
                var req = (HttpWebRequest)WebRequest.Create(new Uri(crabUrl));
#pragma warning disable S4830 // Server certificates should be verified during SSL/TLS connections
                ServicePointManager.ServerCertificateValidationCallback = (s, cert, chain, ssl) => true;
#pragma warning restore S4830 // Server certificates should be verified during SSL/TLS connections

                if (string.Equals(action, CrabActionType.Delete, StringComparison.OrdinalIgnoreCase))
                {
                    var encodedData = Encoding.UTF8.GetBytes(data);
                    req.Method = "POST";
                    req.KeepAlive = true;
                    req.Timeout = timeout;
                    req.ContentType = "application/x-www-form-urlencoded;charset=UTF-8";
                    req.ContentLength = encodedData.Length;
                    req.Accept = ContentType.ApplicationJson;
                    var reqStream = req.GetRequestStream();
                    reqStream.WriteTimeout = timeout;
                    reqStream.Write(encodedData, 0, encodedData.Length);
                    reqStream.Close();
                }
                else
                {
                    req.Method = "POST";
                    var boundary = "---------------------------" + DateTime.Now.ToString("hh_mm_ss_ff", CultureInfo.InvariantCulture);
                    var newLine = Environment.NewLine;
                    var boundaryBytes = Encoding.UTF8.GetBytes(newLine + "--" + boundary + newLine);
                    req.ContentType = "multipart/form-data; boundary=" + boundary;
                    req.KeepAlive = true;
                    req.Timeout = timeout;
                    req.Accept = ContentType.ApplicationJson;
                    var reqStream = req.GetRequestStream();
                    reqStream.Write(boundaryBytes, 0, boundaryBytes.Length);
                    const string headerTemplate = "Content-Disposition: form-data; name=\"{0}\"; filename=\"{1}\"{2}Content-Type: {3}{2}{2}";
                    var header = string.Format(CultureInfo.InvariantCulture, headerTemplate, "file", "crab.xml", newLine, "multipart/form-data");
                    var headerBytes = Encoding.UTF8.GetBytes(header);
                    reqStream.WriteTimeout = timeout;
                    reqStream.Write(headerBytes, 0, headerBytes.Length);

                    var encodedData = Encoding.UTF8.GetBytes(data);
                    reqStream.Write(encodedData, 0, encodedData.Length);

                    var trailer = Encoding.UTF8.GetBytes(newLine + "--" + boundary + "--" + newLine);
                    reqStream.Write(trailer, 0, trailer.Length);
                    reqStream.Close();
                }
                resp = (HttpWebResponse)req.GetResponse();
                var resStream = resp.GetResponseStream();
                if (resStream == null) return string.Empty;
                sr = new StreamReader(resStream);
                result = sr.ReadToEnd();
                if (resp.StatusCode != HttpStatusCode.OK)
                {
                    ApplicationLogManager.Logger.Error(result + Environment.NewLine + "[RemoteApplicationUrl]: " + crabUrl);
                }
            }
            catch (WebException exception)
            {
                var response = (HttpWebResponse)exception.Response;
                var responseText = string.Empty;
                if (response != null)
                {
                    var responseStream = response.GetResponseStream();
                    if (responseStream != null)
                    {
                        using (var reader = new StreamReader(responseStream))
                        {
                            responseText = reader.ReadToEnd();
                        }
                    }
                    response.Close();
                }
                if (!string.IsNullOrWhiteSpace(responseText))
                {
                    ApplicationLogManager.Logger.Error(exception + Environment.NewLine + "[Error Message]: " + responseText + Environment.NewLine + "[RemoteApplicationUrl]: " + crabUrl);
                    throw new CrabException(responseText + ErrorLogDetails.RemoteApplicationUrl + crabUrl);
                }
                ApplicationLogManager.Logger.Error(exception + Environment.NewLine + "[RemoteApplicationUrl]: " + crabUrl);
                throw new WebException(exception.Message + Environment.NewLine + ErrorLogDetails.RemoteApplicationUrl + crabUrl + Environment.NewLine, exception);
            }
            finally
            {
                sr?.Close();
                resp?.Close();
            }
            return result;
        }

        /// <summary>
        /// Gets the crab URL.
        /// </summary>
        /// <param name="action">The action.</param>
        /// <param name="customerName">Name of the customer.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns crab URL
        /// </returns>
        private string GetCrabUrl(string action, string customerName, int userId)
        {
            var crabUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.CrabServiceBaseUrl, SubSiteCode).TrimEnd('/') + ConfigurationParameter.CrabServicePathForDossierNote;
            crabUrl = Regex.Replace(crabUrl, @"\{action\}", action, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            crabUrl = Regex.Replace(crabUrl, @"\{customer_name\}", ReplaceCrabUrlUnsafeCharacters(customerName), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            crabUrl = Regex.Replace(crabUrl, @"\{userid\}", userId.ToString(CultureInfo.InvariantCulture), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            return crabUrl;
        }

        /// <summary>
        /// Gets the crab URL.
        /// </summary>
        /// <param name="action">The action.</param>
        /// <param name="customerName">Name of the customer.</param>
        /// <returns>
        /// Returns crab URL
        /// </returns>
        private string GetCrabUrl(string action, string customerName)
        {
            var url = string.Equals(action, LibraryCatalogOperation.Delete, StringComparison.OrdinalIgnoreCase) ? ConfigurationParameter.CrabServicePathForInternalContent : ConfigurationParameter.CrabServicePathForLibraryCatalog;
            var crabUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.CrabServiceBaseUrl, SubSiteCode).TrimEnd('/') + url;
            crabUrl = Regex.Replace(crabUrl, @"\{action\}", action, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            crabUrl = Regex.Replace(crabUrl, @"\{customer_name\}", ReplaceCrabUrlUnsafeCharacters(customerName), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            if (string.Equals(action, LibraryCatalogOperation.Delete, StringComparison.OrdinalIgnoreCase))
            {
                crabUrl = Regex.Replace(crabUrl, @"\{document_id\}", string.Empty, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            }
            return crabUrl;
        }

        /// <summary>
        /// Replaces the crab URL unsafe characters.
        /// </summary>
        /// <param name="val">The value.</param>
        /// <returns>
        /// Returns replaced value
        /// </returns>
        private static string ReplaceCrabUrlUnsafeCharacters(string val)
        {
            if (!string.IsNullOrWhiteSpace(val))
            {
                val = ConfigurationParameter.GetCrabServiceUnsafeCharactersForPost().Aggregate(val, (current, ch) => current.Replace(ch, "_"));
            }
            return val;
        }

        /// <summary>
        /// Gets the document identifier query.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns combined query of all documents which will be set in crab url.
        /// </returns>
        private static string GetDocumentIdQuery(ICollection<string> documentIds)
        {
            if (documentIds != null && documentIds.Any())
            {
                var documentIdQueries = documentIds.Select(documentId => string.Format(CultureInfo.InvariantCulture, "documentId={0}", documentId.ToUrlEncode())).ToList();
                return string.Join("&", documentIdQueries);
            }
            return null;
        }

        /// <summary>
        /// Parses the output.
        /// </summary>
        /// <param name="output">The output.</param>
        /// <returns>
        /// Returns document id
        /// </returns>
        private static string ParseOutput(string output)
        {
            var documentId = string.Empty;
            var jsonObject = JObject.Parse(output);
            var resultToken = jsonObject?.SelectToken("result");
            if (resultToken != null)
            {
                var documentIdsToken = resultToken.SelectToken("documentIds");
                if (documentIdsToken != null)
                {
                    var child = documentIdsToken.Children().First();
                    if (child != null)
                    {
                        documentId = ((JProperty)child).Value.ToObject<string>();
                    }
                }
            }
            return documentId;
        }

        #endregion
    }
}
