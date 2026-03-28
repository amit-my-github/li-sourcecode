using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Exceptions;
using LI.Core.Common.Constants;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Crab
{
    /// <summary>
    /// Metadata provider class
    /// </summary>
    public class MetadataProvider : BusinessBase, IMetadataProvider
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the MetadataProvider class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        [ExcludeFromCodeCoverage]
        public MetadataProvider(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the meta data.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns document meta data
        /// </returns>
        /// <exception cref="CrabException">Throws CrabException if any exception occurs while getting data</exception>
        [ExcludeFromCodeCoverage]
        public string GetData(string documentId)
        {
            var crabUrl = GetUrl(documentId);
            if (string.IsNullOrWhiteSpace(crabUrl))
            {
                return string.Empty;
            }
            HttpWebResponse resp = null;
            StreamReader sr = null;
            string result;
            try
            {
                var req = (HttpWebRequest)WebRequest.Create(new Uri(crabUrl));
#pragma warning disable S4830 // Server certificates should be verified during SSL/TLS connections
                ServicePointManager.ServerCertificateValidationCallback = (s, cert, chain, ssl) => true;
#pragma warning restore S4830 // Server certificates should be verified during SSL/TLS connections
                req.Method = "GET";
                req.KeepAlive = true;
                req.Timeout = ConfigurationParameter.SolrRequestTimeout;
                req.Accept = ContentType.ApplicationJson;
                resp = (HttpWebResponse)req.GetResponse();
                var resStream = resp.GetResponseStream();
                if (resStream == null) return string.Empty;
                sr = new StreamReader(resStream);
                result = sr.ReadToEnd();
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
                    throw new CrabException(responseText);
                }
                throw;
            }
            finally
            {
                if (sr != null)
                {
                    sr.Close();
                }
                if (resp != null)
                {
                    resp.Close();
                }
            }
            return result;
        }

        /// <summary>
        /// Gets the URL.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns crab url
        /// </returns>
        private string GetUrl(string documentId)
        {
            if (string.IsNullOrWhiteSpace(documentId)) return string.Empty;
            var crabUrl = Regex.Replace(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.DocumentMetadataCrabUrl, SubSiteCode), @"\{0\}", documentId, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            return string.IsNullOrWhiteSpace(crabUrl) ? string.Empty : crabUrl;
        }

        #endregion
    }
}
