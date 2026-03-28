using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Document URL service invoker class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IDocumentUrlServiceInvoker" />
    [ExcludeFromCodeCoverage]
    public class DocumentUrlServiceInvoker : BusinessBase, IDocumentUrlServiceInvoker
    {
        #region Constructors & Finalizers


        /// <summary>
        /// Initializes a new instance of the DocumentUrlServiceInvoker class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public DocumentUrlServiceInvoker(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Invokes the service by specified document identifier to get document url.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns the document url.
        /// </returns>
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "RemoteApplicationUrl")]
        public string Invoke(string documentId)
        {
            var url = string.Empty;
            if (!string.IsNullOrWhiteSpace(documentId))
            {
                var contentViewerServiceUrl = string.Format(CultureInfo.InvariantCulture, ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ContentViewerServiceUrl, SubSiteCode), documentId);
                var request = (HttpWebRequest)WebRequest.Create(new Uri(contentViewerServiceUrl));
                request.AllowAutoRedirect = false;
                request.Timeout = ConfigurationParameter.ContentViewerServiceRequestTimeout;
                HttpWebResponse response = null;
                try
                {
                    response = (HttpWebResponse)request.GetResponse();
                    url = response.StatusCode == HttpStatusCode.RedirectMethod && response.Headers != null && !string.IsNullOrWhiteSpace(response.Headers["Location"]) ? response.Headers["Location"] : string.Empty;
                }
                catch (WebException ex)
                {
                    var remoteApplicationUrl = Environment.NewLine + ErrorLogDetails.RemoteApplicationUrl + contentViewerServiceUrl + Environment.NewLine;
                    throw new WebException(ex.Message + remoteApplicationUrl, ex);
                }
                finally
                {
                    response?.Close();
                }
            }
            return url;
        }

        #endregion
    }
}
