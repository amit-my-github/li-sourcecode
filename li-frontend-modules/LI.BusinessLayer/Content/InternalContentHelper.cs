using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Content.Data;
using LI.BusinessLayer.Crab;
using LI.BusinessLayer.Crab.Data;
using LI.BusinessLayer.Logging;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Common.Constants.FileUpload;
using LI.Core.IO;
using LI.Core.IO.Data;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Logging;
using Newtonsoft.Json.Linq;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Internal content helper class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IInternalContentHelper" />
    public class InternalContentHelper : BusinessBase, IInternalContentHelper
    {
        #region Member variables

        /// <summary>
        /// The indexer
        /// </summary>
        private readonly IIndexer _indexer;

        /// <summary>
        /// The web dav request handler
        /// </summary>
        private readonly IWebDavRequestHandler _webDavRequestHandler;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        #endregion

        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="InternalContentHelper" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="indexer">The indexer.</param>
        /// <param name="webDavRequestHandler">The web dav request handler.</param>
        /// <param name="logger">The logger.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
        public InternalContentHelper(string subSiteCode, IIndexer indexer, IWebDavRequestHandler webDavRequestHandler, ILogger logger)
        {
            _indexer = indexer;
            _webDavRequestHandler = webDavRequestHandler;
            _logger = logger;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _logger.SubSiteCode = subSiteCode;
            _indexer.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _logger.UiCultureCode = uiCultureCode;
            _indexer.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the XML.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return status of operation
        /// </returns>
        public CrabServiceResponse SendXml(InternalContentXmlRequest request)
        {
            var response = new CrabServiceResponse { Status = ResponseStatus.Fail };
            if (request != null)
            {
                var xmlData = InternalContentXmlGenerator.Generate(request);
                var url = GetCrabUrl(request.Action, request.CompanyName);
                if (!string.IsNullOrWhiteSpace(xmlData) && !string.IsNullOrWhiteSpace(url))
                {
                    var result = _indexer.PostData(new CrabServiceRequest { ServiceUrl = url, Action = request.Action, Data = xmlData });
                    if (result != null)
                    {
                        response.Status = result.Status;
                        if (string.Equals(request.Action, CrabActionType.Upload, StringComparison.OrdinalIgnoreCase))
                        {
                            response.DocumentId = ParseOutput(url, request, result.Data);
                            response.Status = !string.IsNullOrWhiteSpace(response.DocumentId) ? ResponseStatus.Success : ResponseStatus.Fail;
                        }
                    }
                }
            }
            return response;
        }
        
        /// <summary>
        /// Deletes the specified company name.
        /// </summary>
        /// <param name="companyName">Name of the company.</param>
        /// <param name="documentId">The document id.</param>
        /// <returns>
        /// Return crab service operation response
        /// </returns>
        public CrabServiceResponse Delete(string companyName, string documentId)
        {
            var response = new CrabServiceResponse { Status = ResponseStatus.Fail };
            if (!string.IsNullOrWhiteSpace(companyName) && !string.IsNullOrWhiteSpace(documentId))
            {
                var url = GetCrabUrl(CrabActionType.Delete, companyName);
                if (!string.IsNullOrWhiteSpace(url))
                {
                    var crabServiceRequest = new CrabServiceRequest { ServiceUrl = url, Action = CrabActionType.Delete, DocumentId = documentId };
                    response = _indexer.PostData(crabServiceRequest);
                }
            }
            return response;
        }

        /// <summary>
        /// Removes the internal content attachment.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <param name="fileLocation">The file location.</param>
        /// <param name="isBatchRequest">if set to <c>true</c> when request coming from multiple delete record process.</param>
        /// <returns>
        /// Return status of remove attachment of internal content
        /// </returns>
        public bool RemoveInternalContentAttachment(int companyId, long internalContentId, string fileLocation, bool isBatchRequest)
        {
            var status = false;
            var clientConnection = new WebDavClientConnection
            {
                Credentials = new NetworkCredential
                {
                    UserName = ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudUserNameForFileUpload, SubSiteCode, string.Empty),
                    Password = ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudPasswordForFileUpload, SubSiteCode, string.Empty)
                },
                Timeout = new TimeSpan(0, 0, 30, 0)
            };            
            var baseUrl = string.Format(CultureInfo.InvariantCulture, "{0}{1}/{2}", ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudPathForFileUpload, SubSiteCode, string.Empty), companyId.ToString(CultureInfo.InvariantCulture), FileUploadBaseDirectory.Knowhow);
            try
            {
                clientConnection.BaseAddress = new Uri(fileLocation);
                var fileName = Path.GetFileName(fileLocation);
                Task.Run(async () => { status = await _webDavRequestHandler.DeleteFile(clientConnection, baseUrl, fileName); }).Wait();
            }
            catch (Exception ex)
            {
                ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "[KNOWHOW] Getting error while removing  internal content document([InternalContentId]:{0}) associated file located at {1} [Error-Message]:{2}", internalContentId, fileLocation, ex.Message));
                if (!isBatchRequest)
                {
                    throw;
                }
            }
            return status;
        }

        /// <summary>
        /// Logs the user action.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="remarks">The remarks.</param>
        public void LogUserAction(int companyId, int userId, int eventId, string remarks)
        {
            _logger.LogApplicationUsage(new AppUsageLogRequest { EventId = eventId, UserId = userId, CompanyId = companyId, LanguageCode = UiCultureCode, Remarks = remarks });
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
            var baseCrabUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.CrabServiceBaseUrl, SubSiteCode);
            var crabUrl = string.Concat(baseCrabUrl, ConfigurationParameter.CrabServicePathForInternalContent);
            crabUrl = Regex.Replace(crabUrl, @"\{action\}", action, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            crabUrl = Regex.Replace(crabUrl, @"\{customer_name\}", ReplaceCrabUrlUnsafeCharacters(customerName), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));            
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
                val = CrabConfigurationParameter.GetCrabUrlUnsafeCharacters().Aggregate(val, (current, ch) => current.Replace(ch, "_"));
            }
            return val;
        }

        /// <summary>
        /// Parses the output.
        /// </summary>
        /// <param name="requestUrl">The request URL.</param>
        /// <param name="request">The request.</param>
        /// <param name="serviceResponse">The service response.</param>
        /// <returns>
        /// Returns document id
        /// </returns>
        /// <exception cref="WebException">Document identifier not found on uploading new internal content from crab response.</exception>
        private static string ParseOutput(string requestUrl, InternalContentXmlRequest request, string serviceResponse)
        {
            var documentId = string.Empty;
            try
            {
                var jsonObject = JObject.Parse(serviceResponse);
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

                if (string.IsNullOrWhiteSpace(documentId))
                {
                    throw new WebException("Document identifier not found on uploading new internal content from crab response.");
                }
            }
            catch (WebException exception)
            {
                ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "[KNOWHOW] Getting error while parsing response of crab response for internal content ([Internal-Content-UniqueId]::{0}, [Error-Message]:{1})", request.UniqueId, exception.Message) + Environment.NewLine + "[CrabResponseData]: " + serviceResponse + Environment.NewLine + "[RemoteApplicationUrl]: " + requestUrl);
            }
            return documentId;
        }

        #endregion

    }
}
