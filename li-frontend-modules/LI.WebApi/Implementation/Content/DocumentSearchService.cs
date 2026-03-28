using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Net;
using LI.Model.BusinessModel.Logging;
using LI.ServiceProxy;
using LI.ServiceProxy.Document;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Logging;
using LI.WebApi.Core.Extensions;
using LI.WebApi.Models.Version2.Content;
using System;
using System.Globalization;
using System.Linq;
using ModifiedContentRequest = LI.WebApi.Models.Version2.Content.ModifiedContentRequest;

namespace LI.WebApi.Implementation.Content
{
    /// <summary>
    /// Document search service class
    /// </summary>
    /// <seealso cref="ImplementationBase" />
    /// <seealso cref="IDocumentSearchService" />
    public class DocumentSearchService : ImplementationBase, IDocumentSearchService
    {
        #region Member variables

        /// <summary>
        /// The document searcher service proxy
        /// </summary>
        private readonly IDocumentSearcherServiceProxy _documentSearcherServiceProxy;

        /// <summary>
        /// The logging service
        /// </summary>
        private readonly ILoggingServiceProxy _loggingServiceProxy;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentSearchService"/> class.
        /// </summary>
        /// <param name="documentSearcherServiceProxy">The document searcher service proxy.</param>
        /// <param name="loggingServiceProxy">The logging service proxy.</param>
        public DocumentSearchService(IDocumentSearcherServiceProxy documentSearcherServiceProxy, ILoggingServiceProxy loggingServiceProxy)
        {
            _documentSearcherServiceProxy = documentSearcherServiceProxy;
            _loggingServiceProxy = loggingServiceProxy;
        }

        #endregion

        #region Properties


        /// <summary>
        /// Gets the document searcher service proxy.
        /// </summary>
        /// <value>
        /// The document searcher service proxy.
        /// </value>
        public IDocumentSearcherServiceProxy DocumentSearcherServiceProxy
        {
            get
            {
                _documentSearcherServiceProxy.SubSiteCode = Controller.SubSiteCode;
                _documentSearcherServiceProxy.SetParameter(new ServiceProxyParameter { UiCultureCode = Controller.CultureCode });
                return _documentSearcherServiceProxy;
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

        #endregion

        #region Methods

        /// <summary>
        /// Gets the content of the modified.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Get modified content
        /// </returns>
        public ModifiedContentResponse GetModifiedContent(ModifiedContentRequest request)
        {
            var searchRequest = CreateRequest(request);
            LogDocumentModifiedContentRequest();
            var response = DocumentSearcherServiceProxy.GetModifiedContent(searchRequest);
            return GetSearchResponse(response);
        }

        /// <summary>
        /// Gets the content of the deleted.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Get deleted content
        /// </returns>
        public DeletedContentResponse GetDeletedContent(DeletedContentRequest request)
        {
            var searchRequest = CreateDeletedDocumentSearchRequest(request);
            LogDeletedDocumentContentRequest();
            var response = DocumentSearcherServiceProxy.GetDeletedContent(searchRequest);
            return GetDeletedDocumentSearchResponse(response);
        }

        /// <summary>
        /// Creates the request.
        /// </summary>
        /// <param name="modifiedContentRequest">The request.</param>
        /// <returns>
        /// Returns Search document request
        /// </returns>
        private Model.BusinessModel.Documents.ModifiedContentRequest CreateRequest(ModifiedContentRequest modifiedContentRequest)
        {
            var request = new Model.BusinessModel.Documents.ModifiedContentRequest
            {
                UserId = Controller.UserId,
                Start = modifiedContentRequest.Start,
                Rows = modifiedContentRequest.Rows ?? 20
            };
            if (IsValidUtcDate(modifiedContentRequest.FromDate, out var parsedFromDate))
            {
                request.FromDate = parsedFromDate;
            }
            if (IsValidUtcDate(modifiedContentRequest.ToDate, out var parsedToDate))
            {
                request.ToDate = parsedToDate;
            }
            if (modifiedContentRequest.Fq.HasItem())
            {
                request.FilterQueries.AddRange(modifiedContentRequest.Fq);
            }
            return request;
        }

        /// <summary>
        /// Gets the search response.
        /// </summary>
        /// <param name="modifiedContentResponse">The modified content response.</param>
        /// <returns>
        /// Returns Search document response
        /// </returns>
        private static ModifiedContentResponse GetSearchResponse(Model.BusinessModel.Documents.ModifiedContentResponse modifiedContentResponse)
        {
            var response = new ModifiedContentResponse();
            if (modifiedContentResponse != null)
            {
                response.Count = modifiedContentResponse.Count;
                response.DocumentIds.AddRange(modifiedContentResponse.DocumentIds);
            }
            return response;
        }

        /// <summary>
        /// Creates the deleted document request.
        /// </summary>
        /// <param name="deletedContentRequest">The deleted content request.</param>
        /// <returns>
        /// Returns Deleted document search request
        /// </returns>
        private static Model.BusinessModel.Documents.DeletedContentRequest CreateDeletedDocumentSearchRequest(DeletedContentRequest deletedContentRequest)
        {
            var request = new Model.BusinessModel.Documents.DeletedContentRequest
            {
                Start = deletedContentRequest.Start,
                Rows = deletedContentRequest.Rows ?? 20
            };
            if (IsValidUtcDate(deletedContentRequest.FromDate, out var parsedFromDate))
            {
                request.FromDate = parsedFromDate.ToLocalTime();
            }
            if (IsValidUtcDate(deletedContentRequest.ToDate, out var parsedToDate))
            {
                request.ToDate = parsedToDate.ToLocalTime();
            }
            return request;
        }

        /// <summary>
        /// Gets the deleted document search response.
        /// </summary>
        /// <param name="deletedContentResponse">The deleted content response.</param>
        /// <returns>
        /// Returns deleted document search response
        /// </returns>
        private static DeletedContentResponse GetDeletedDocumentSearchResponse(Model.BusinessModel.Documents.DeletedContentResponse deletedContentResponse)
        {
            var response = new DeletedContentResponse();
            if (deletedContentResponse != null)
            {
                response.Count = deletedContentResponse.Count;
                response.DocumentIds.AddRange(deletedContentResponse.DocumentIds);
            }
            return response;
        }

        /// <summary>
        /// Determines whether it is valid UTC date.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <param name="parsedFromDate">The parsed from date.</param>
        /// <returns>
        ///   <c>true</c> if it is valid UTC date; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsValidUtcDate(string date, out DateTime parsedFromDate)
        {
            var allowedUtcDateFormats = new[] { DateFormat.Utc, DateFormat.UtcWithoutMillisecond };
            return DateTime.TryParseExact(date, allowedUtcDateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedFromDate);
        }

        /// <summary>
        /// Logs the document modified content request.
        /// </summary>
        private void LogDocumentModifiedContentRequest()
        {
            var clientIpAddresses = IpAddressUtility.GetIpAddresses(IpAddressUtility.GetClientIpAddress(Controller.Request.GetServerVariable(ServerVariables.HttpXForwardedForServerVariable), Controller.Request.GetServerVariable(ServerVariables.RemoteAddressServerVariable)), Controller.Request.GetUserHostAddress());
            var documentOpenLog = new AppUsageLogRequest
            {
                UserId = Controller.UserId,
                ChangesMade = Controller.Request.RequestUri.Query,
                EventId = EventType.DocumentsRequestedViaApi,
                IpAddress = clientIpAddresses.HasItem() ? clientIpAddresses.FirstOrDefault() : string.Empty
            };
            LoggingService.LogAppUsageEvent(documentOpenLog);
        }

        /// <summary>
        /// Logs the deleted document content request.
        /// </summary>
        private void LogDeletedDocumentContentRequest()
        {
            var clientIpAddresses = IpAddressUtility.GetIpAddresses(IpAddressUtility.GetClientIpAddress(Controller.Request.GetServerVariable(ServerVariables.HttpXForwardedForServerVariable), Controller.Request.GetServerVariable(ServerVariables.RemoteAddressServerVariable)), Controller.Request.GetUserHostAddress());
            var documentOpenLog = new AppUsageLogRequest
            {
                UserId = Controller.UserId,
                ChangesMade = Controller.Request.RequestUri.Query,
                EventId = EventType.DeletedDocumentsRequestedViaApi,
                IpAddress = clientIpAddresses.HasItem() ? clientIpAddresses.FirstOrDefault() : string.Empty
            };
            LoggingService.LogAppUsageEvent(documentOpenLog);
        }

        #endregion

    }
}