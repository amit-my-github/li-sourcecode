using AutoMapper;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using LI.ServiceProxy;
using LI.ServiceProxy.Awareness;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Search;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Security;
using LI.WebApi.Implementation.Search;
using LI.WebApi.Models.Version1.Search;
using LI.WebApi.Models.Version2.Alert;
using System.Collections.Generic;
using System.Linq;
using AlertResponse = LI.WebApi.Models.Version2.Alert.AlertResponse;
using BusinessModel = LI.Model.BusinessModel;

namespace LI.WebApi.Implementation.Alert
{
    /// <summary>
    /// Alert service class
    /// </summary>
    public class AlertService : ImplementationBase, IAlertService
    {

        #region Member variables

        /// <summary>
        /// The alert service proxy
        /// </summary>
        private readonly IAlertServiceProxy _alertServiceProxy;

        /// <summary>
        /// The search service
        /// </summary>
        private readonly ISearchService _searchService;

        /// <summary>
        /// The text search service
        /// </summary>
        private readonly ITextSearchServiceProxy _textSearchService;

        #endregion

        #region Constructors & Finalizers
        /// <summary>
        /// Initializes a new instance of the <see cref="AlertService" /> class.
        /// </summary>
        /// <param name="alertServiceProxy">The alert service proxy.</param>
        /// <param name="textSearchService">The text search service.</param>
        /// <param name="searchService">The search service.</param>
        public AlertService(IAlertServiceProxy alertServiceProxy, ITextSearchServiceProxy textSearchService, ISearchService searchService)
        {
            _alertServiceProxy = alertServiceProxy;
            _textSearchService = textSearchService;
            _searchService = searchService;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the alert proxy.
        /// </summary>
        /// <value>
        /// The alert proxy.
        /// </value>
        public IAlertServiceProxy AlertProxy
        {
            get
            {
                _alertServiceProxy.SubSiteCode = Controller.SubSiteCode;
                _alertServiceProxy.SetParameter(new ServiceProxyParameter {UiCultureCode = Controller.CultureCode});
                return _alertServiceProxy;
            }
        }

        /// <summary>
        /// Gets the text search service.
        /// </summary>
        /// <value>
        /// The text search service.
        /// </value>
        public ITextSearchServiceProxy TextSearchService
        {
            get
            {
                _textSearchService.SubSiteCode = Controller.SubSiteCode;
                _textSearchService.SetParameter(new ServiceProxyParameter { UiCultureCode = Controller.CultureCode });
                return _textSearchService;
            }
        }

        /// <summary>
        /// Gets the search service.
        /// </summary>
        /// <value>
        /// The search service.
        /// </value>
        public ISearchService SearchService
        {
            get
            {
                _searchService.Controller = Controller;
                return _searchService;
            }
        }
        
        #endregion

        #region Methods 

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Alert response
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0")]
        public AlertResponse GetAlerts(Models.Version2.Alert.AlertRequest request)
        {
            if (!string.IsNullOrWhiteSpace(request?.Q))
            {
                request.Q = TextFormatter.RemoveUnsafeCharacters(request.Q);
            }
            var serviceRequest = request != null ? Mapper.Map<Models.Version2.Alert.AlertRequest, BusinessModel.Awareness.AlertRequest>(request) : new BusinessModel.Awareness.AlertRequest();
            serviceRequest.UserId = Controller.UserId;
            serviceRequest.Rows = serviceRequest.Rows ?? 20;
            var response = AlertProxy.GetAlerts(serviceRequest);
            return CreateAlertResponse(response, Controller.CultureCode);
        }

        /// <summary>
        /// Gets the sent alert views.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="alertViewRequest">The alert view request.</param>
        /// <returns>
        /// Returns Alert views response
        /// </returns>
        public AlertViewsResponse GetSentAlertViews(int alertId, AlertViewsRequest alertViewRequest)
        {
            alertViewRequest = alertViewRequest ?? new AlertViewsRequest();
            var rows = alertViewRequest.Rows ?? 10;
            var userId = Controller.UserId;
            var response = AlertProxy.GetAlertsSentDetails(alertId, userId, alertViewRequest.Start + 1, rows);
            var result = Mapper.Map<AwarenessSentResponse, AlertViewsResponse>(response);
            return result;
        }
        
        /// <summary>
        /// Gets the replay alert.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>
        /// Returns Search response
        /// </returns>
        public SearchResponse ReplayAlert(string viewId, AlertReplayRequest request)
        {
            var replayAlertRequest = request != null ? Mapper.Map<AlertReplayRequest, SearchRequest>(request) : new SearchRequest() { Start = 0, Rows = 20 };
            replayAlertRequest.Rows = replayAlertRequest.Rows ?? 20;
            var searchRequest = SearchService.CreateRequest(replayAlertRequest);
            searchRequest.AlertSearch = searchRequest.AlertSearch ?? new AlertSearch();
            searchRequest.AlertSearch.ViewId = viewId;
            searchRequest.SearchType = string.Empty;
            var searchResponse = _textSearchService.ReplayAlert(searchRequest);
            return SearchService.CreateResponse(searchResponse, string.Empty, false);
        }

        /// <summary>
        /// Authorizes the alert access.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns true if alert authorize.
        /// </returns>
        public bool AuthorizeAlertAccess(int alertId)
        {
            var userId = Controller.UserId;
            return AlertProxy.AuthorizeAlertAccess(alertId, userId);
        }

        /// <summary>
        /// Authenticates the alert replay.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>
        /// Returns Authenticate alert replay response
        /// </returns>
        public AuthenticateAlertReplayResponse AuthenticateAlertReplay(string viewId)
        {
            var request = new AuthenticateAlertReplayRequest
            {
                ViewId = viewId,
                UserId = Controller.UserId,
                CompanyId =  0
            };
            request.UserRoles.AddRange(Controller.UserRoles?.ToList() ?? new List<string>());
            return  AlertProxy.AuthenticateAlertReplay(request);
        }

        /// <summary>
        /// Creates the alert response.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns Alert response
        /// </returns>
        private static AlertResponse CreateAlertResponse(BusinessModel.Awareness.AlertResponse response, string uiCultureCode)
        {
            if (response != null)
            {
                var alertResponse = new AlertResponse { Count = response.Count };

                foreach (var alert in response.Alerts)
                {
                    alertResponse.Alerts.Add(new Models.Version2.Alert.AlertData()
                    {
                        Id = alert.Id,
                        Name = alert.Name,
                        DateCreated = DateTimeHelper.GetUniversalTime(alert.DateCreated),
                        Filters = alert.Filters,
                        SearchText = alert.SearchText,
                        SearchType = Search.SearchService.GetResourceTextForSearchType(alert.SearchType, uiCultureCode),
                        TotalEmailSent = alert.TotalEmailSent,
                        Shared = alert.Shared > 0
                    });
                }
                return alertResponse;
            }
            return null;
        }
        
        #endregion
    }
}