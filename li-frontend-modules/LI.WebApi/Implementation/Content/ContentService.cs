using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Net;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Logging;
using LI.ServiceProxy;
using LI.ServiceProxy.Document;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Logging;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Extensions;
using System;
using System.Globalization;
using System.Linq;
using DocumentMetadata = LI.WebApi.Models.Version2.Content.DocumentMetadata;

namespace LI.WebApi.Implementation.Content
{
    /// <summary>
    /// Content service class
    /// </summary>
    /// <seealso cref="ImplementationBase" />
    /// <seealso cref="IContentService" />
    public class ContentService : ImplementationBase, IContentService
    {
        #region Member variables

        /// <summary>
        /// The access checker service proxy
        /// </summary>
        private readonly IAccessCheckerServiceProxy _accessCheckerServiceProxy;

        /// <summary>
        /// The local content provider service proxy
        /// </summary>
        private readonly ILocalContentProviderServiceProxy _localContentProviderServiceProxy;

        /// <summary>
        /// The logging service
        /// </summary>
        private readonly ILoggingServiceProxy _loggingServiceProxy;

        /// <summary>
        /// The document information service proxy
        /// </summary>
        private readonly IDocumentInformationServiceProxy _documentInformationServiceProxy;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentService" /> class.
        /// </summary>
        /// <param name="accessCheckerServiceProxy">The access checker service proxy.</param>
        /// <param name="localContentProviderServiceProxy">The local content provider service proxy.</param>
        /// <param name="loggingServiceProxy">The logging service proxy.</param>
        /// <param name="documentInformationServiceProxy">The document information service proxy.</param>
        public ContentService(IAccessCheckerServiceProxy accessCheckerServiceProxy, ILocalContentProviderServiceProxy localContentProviderServiceProxy, ILoggingServiceProxy loggingServiceProxy, IDocumentInformationServiceProxy documentInformationServiceProxy)
        {
            _accessCheckerServiceProxy = accessCheckerServiceProxy;
            _localContentProviderServiceProxy = localContentProviderServiceProxy;
            _loggingServiceProxy = loggingServiceProxy;
            _documentInformationServiceProxy = documentInformationServiceProxy;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the access checker service.
        /// </summary>
        /// <value>
        /// The access checker service.
        /// </value>
        public IAccessCheckerServiceProxy AccessCheckerService
        {
            get
            {
                _accessCheckerServiceProxy.SubSiteCode = Controller.SubSiteCode;
                _accessCheckerServiceProxy.SetParameter(new ServiceProxyParameter { UiCultureCode = Controller.CultureCode });
                return _accessCheckerServiceProxy;
            }
        }

        /// <summary>
        /// Gets the local content provider service.
        /// </summary>
        /// <value>
        /// The local content provider service.
        /// </value>
        public ILocalContentProviderServiceProxy LocalContentProviderService
        {
            get
            {
                _localContentProviderServiceProxy.SubSiteCode = Controller.SubSiteCode;
                _localContentProviderServiceProxy.SetParameter(new ServiceProxyParameter { UiCultureCode = Controller.CultureCode });
                return _localContentProviderServiceProxy;
            }
        }

        /// <summary>
        /// Gets the logging service.
        /// </summary>
        /// <value>
        /// The logging service.
        /// </value>
        public ILoggingServiceProxy LoggingService
        {
            get
            {
                _loggingServiceProxy.SubSiteCode = Controller.SubSiteCode;
                _loggingServiceProxy.SetParameter(new ServiceProxyParameter { UiCultureCode = Controller.CultureCode });
                return _loggingServiceProxy;
            }
        }

        /// <summary>
        /// Gets the document information service.
        /// </summary>
        /// <value>
        /// The document information service.
        /// </value>
        public IDocumentInformationServiceProxy DocumentInformationService
        {
            get
            {
                _documentInformationServiceProxy.SubSiteCode = Controller.SubSiteCode;
                _documentInformationServiceProxy.SetParameter(new ServiceProxyParameter { UiCultureCode = Controller.CultureCode });
                return _documentInformationServiceProxy;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns document content.
        /// </returns>
        public DocumentContent GetContent(string documentId)
        {
            DocumentContent documentContent = null;
            var hasAccess = CheckAccess(documentId);
            LogDocumentContentRequest(documentId, hasAccess);
            if (hasAccess)
            {
                documentContent = LocalContentProviderService.GetContent(documentId);
            }
            return documentContent;
        }

        /// <summary>
        /// Gets the metadata.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns Document metadata
        /// </returns>
        public DocumentMetadata GetMetadata(string documentId)
        {
            DocumentMetadata documentMetadata = null;
            var hasAccess = CheckAccess(documentId);
            LogDocumentMetadataRequest(documentId, hasAccess);
            if (hasAccess)
            {
                var request = new DocumentMetadataRequest
                {
                    DocumentId = documentId,
                    UserId = Controller.UserId
                };
                var data = DocumentInformationService.GetDocumentMetadata(request);
                if (data != null)
                {
                    documentMetadata = Mapper.Map<Model.BusinessModel.Documents.DocumentMetadata, DocumentMetadata>(data);
                    documentMetadata.DateModification = data.DateModification?.ToUniversalTime().ToString(DateFormat.Utc, CultureInfo.InvariantCulture);
                    documentMetadata.Url = GetDocumentUrl(documentMetadata.Url);
                }
            }
            return documentMetadata;
        }

        /// <summary>
        /// Determines whether is allow to use content API.
        /// </summary>
        /// <returns>
        /// True if is allow to use content API; otherwise, False.
        /// </returns>
        public bool IsAllowToUseContentApi()
        {
            var clientIpAddresses = IpAddressUtility.GetIpAddresses(IpAddressUtility.GetClientIpAddress(Controller.Request.GetServerVariable(ServerVariables.HttpXForwardedForServerVariable), Controller.Request.GetServerVariable(ServerVariables.RemoteAddressServerVariable)), Controller.Request.GetUserHostAddress());
            return Controller.UserRoles != null && Controller.UserRoles.Any(x => string.Equals(x, UserRole.ContentApiUser, StringComparison.OrdinalIgnoreCase)) && clientIpAddresses != null && clientIpAddresses.Count > 0 && AccessCheckerService.IsAllowToUseContentApi(Controller.UserId, clientIpAddresses.First());
        }

        /// <summary>
        /// Logs the document content request.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="hasAccess">if set to <c>true</c> if user has access.</param>
        public void LogDocumentContentRequest(string documentId, bool hasAccess)
        {
            var clientIpAddresses = IpAddressUtility.GetIpAddresses(IpAddressUtility.GetClientIpAddress(Controller.Request.GetServerVariable(ServerVariables.HttpXForwardedForServerVariable), Controller.Request.GetServerVariable(ServerVariables.RemoteAddressServerVariable)), Controller.Request.GetUserHostAddress());
            var documentOpenLog = new AppUsageLogRequest
            {
                UserId = Controller.UserId,
                Remarks = !hasAccess ? ResponseStatus.NoAccess : null,
                DocumentId = documentId,
                EventId = EventType.DocumentContentRequestedViaApi,
                IpAddress = clientIpAddresses.HasItem() ? clientIpAddresses.FirstOrDefault() : string.Empty
            };
            LoggingService.LogAppUsageEvent(documentOpenLog);
        }

        /// <summary>
        /// Checks the access.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns true if user has access; otherwise false.
        /// </returns>
        private bool CheckAccess(string documentId)
        {
            return AccessCheckerService.IsAccessibleViaContentApi(documentId, Controller.UserId);
        }

        /// <summary>
        /// Gets the document URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// Returns document URL
        /// </returns>
        private static string GetDocumentUrl(string url)
        {
            var documentUrl = string.Empty;
            if (!string.IsNullOrWhiteSpace(url))
            {
                documentUrl = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}app={3}", WebsiteUrlManager.WebsiteBaseAddress, url, url.IndexOf("?", StringComparison.OrdinalIgnoreCase) != -1 ? "&" : "?", Application.Api);
            }
            return documentUrl;
        }

        /// <summary>
        /// Logs the document metadata request.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="hasAccess">if set to <c>true</c> if user has access.</param>
        private void LogDocumentMetadataRequest(string documentId, bool hasAccess)
        {
            var clientIpAddresses = IpAddressUtility.GetIpAddresses(IpAddressUtility.GetClientIpAddress(Controller.Request.GetServerVariable(ServerVariables.HttpXForwardedForServerVariable), Controller.Request.GetServerVariable(ServerVariables.RemoteAddressServerVariable)), Controller.Request.GetUserHostAddress());
            var documentOpenLog = new AppUsageLogRequest
            {
                UserId = Controller.UserId,
                Remarks = !hasAccess ? ResponseStatus.NoAccess : null,
                DocumentId = documentId,
                EventId = EventType.DocumentMetadataRequestedViaApi,
                IpAddress = clientIpAddresses.HasItem() ? clientIpAddresses.FirstOrDefault() : string.Empty
            };
            LoggingService.LogAppUsageEvent(documentOpenLog);
        }

        #endregion
    }
}