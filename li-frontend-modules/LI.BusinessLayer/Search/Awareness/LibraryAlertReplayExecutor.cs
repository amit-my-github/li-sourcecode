using AutoMapper;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search.Library;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Digibieb.DigibiebNavigation;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Alert = LI.Model.BusinessModel.Awareness.Alert;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.BusinessLayer.Search.Awareness
{
    /// <summary>
    /// Library Alert Replay Executor Class
    /// </summary>
    public class LibraryAlertReplayExecutor : BusinessBase, ISearchExecutor
    {
        #region Member variables

        /// <summary>
        /// The solr document parser
        /// </summary>
        private readonly ISolrDocumentParser _solrDocumentParser;

        /// <summary>
        /// The alert replay
        /// </summary>
        private readonly IAlertReplay _alertReplay;

        /// <summary>
        /// The alert executor unit of work
        /// </summary>
        private readonly IAlertExecutorUnitOfWork _alertExecutorUnitOfWork;

        /// <summary>
        /// The alert authorization
        /// </summary>
        private readonly IAlertAuthorization _alertAuthorization;

        /// <summary>
        /// The application usage logger
        /// </summary>
        private readonly Logging.ILogger _applicationUsageLogger;

        /// <summary>
        /// The subsite information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The digibieb navigation parser
        /// </summary>
        private readonly IDigibiebNavigationParser _digibiebNavigationParser;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ReplayExecutor" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrDocumentParser">The solr document parser.</param>
        /// <param name="alertReplay">The alert replay.</param>
        /// <param name="alertAuthorization">The alert authorization.</param>
        /// <param name="alertExecutorUnitOfWork">The alert executor unit of work.</param>
        /// <param name="applicationLogger">The application logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="digibiebNavigationParser">The digibieb navigation parser.</param>
        public LibraryAlertReplayExecutor(string subSiteCode, ISolrDocumentParser solrDocumentParser, IAlertReplay alertReplay, IAlertAuthorization alertAuthorization, IAlertExecutorUnitOfWork alertExecutorUnitOfWork, Logging.ILogger applicationLogger, ISubSiteInformation subSiteInformation, ISolrSearcher solrSearcher, IDigibiebNavigationParser digibiebNavigationParser)
        {
            _solrDocumentParser = solrDocumentParser;
            _alertReplay = alertReplay;
            _alertExecutorUnitOfWork = alertExecutorUnitOfWork;
            _alertAuthorization = alertAuthorization;
            _applicationUsageLogger = applicationLogger;
            _subSiteInformation = subSiteInformation;
            _solrSearcher = solrSearcher;
            _digibiebNavigationParser = digibiebNavigationParser;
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
            _solrDocumentParser.SubSiteCode = subSiteCode;
            _alertReplay.SubSiteCode = subSiteCode;
            _alertAuthorization.SubSiteCode = subSiteCode;
            _applicationUsageLogger.SubSiteCode = subSiteCode;
            _digibiebNavigationParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _solrDocumentParser.UiCultureCode = uiCultureCode;
            _alertReplay.UiCultureCode = uiCultureCode;
            _alertAuthorization.UiCultureCode = uiCultureCode;
            _applicationUsageLogger.UiCultureCode = uiCultureCode;
            _digibiebNavigationParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns result of search
        /// </returns>
        public SearchResponse Execute(SearchRequest request)
        {
            var response = new SearchResponse();
            if (request != null && !string.IsNullOrWhiteSpace(request.AlertSearch?.ViewId))
            {
                var alertDetail = GetAlertDetailByViewId(request.AlertSearch.ViewId);
                if (alertDetail != null)
                {
                    var userData = _alertExecutorUnitOfWork.AppUserRepository.GetBasicInformation(request.UserId);
                    if (userData != null && HasAccess(request.UserId, userData.CompID, alertDetail))
                    {
                        SetSearchOption(request);
                        SetSearchInformation(request, alertDetail);
                        var filters = GetSolrFilterQueries(request.Filters);
                        var queryBuilder = ConstructSolrQuery(request, filters);
                        var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                        var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                        if (result != null)
                        {
                            response.Count = result.NumberFound;
                            var documents = _solrDocumentParser.Parse(result.Documents);
                            response.Documents.Clear();
                            response.Documents.AddRange(documents);
                            if (_digibiebNavigationParser.GroupSortingPriority.Count == 0)
                            {
                                SetGroupSortingPriority();
                            }
                            var navigationParseResult = _digibiebNavigationParser.Parse(result);
                            if (navigationParseResult?.NavigationGroups != null && navigationParseResult.NavigationGroups.Count > 0)
                            {
                                response.NavigationGroups.AddRange(Mapper.Map<ICollection<DigibiebNavigationGroup>, ICollection<NavigationGroup>>(navigationParseResult.NavigationGroups));
                            }
                        }
                        SetAlertDetail(request, alertDetail, response);
                        if (!(request.SearchOption != null && request.SearchOption.PreventLogging))
                        {
                            userData.UserID = request.UserId;
                            LogReplayAlertSearchAction(userData, alertDetail.AlertId);
                        }
                        response.Status = ResponseStatus.Success;
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the alert detail by view identifier.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>Returns alert detail</returns>
        private Alert GetAlertDetailByViewId(string viewId)
        {
            Alert alertDetail = null;
            var alertId = _alertReplay.GetAlertIdByViewId(viewId);
            if (alertId.HasValue)
            {
                _alertExecutorUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var data = _alertExecutorUnitOfWork.AlertRepository.GetAlertDetailForReplay(alertId.Value);
                if (data.HasData())
                {
                    alertDetail = AlertDataRowToObjectConvertor.Convert(data.Tables[0].Rows[0]);
                }
            }
            return alertDetail;
        }

        /// <summary>
        /// Determines whether the specified user has access.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="alertDetail">The alert detail.</param>
        /// <returns>
        ///  True, if the specified user has access; otherwise, false.
        /// </returns>
        private bool HasAccess(int userId, int companyId, Alert alertDetail)
        {
            var access = companyId == alertDetail.CompanyId;
            if (!access)
            {
                var roles = _alertExecutorUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(userId);
                access = roles != null && roles.Contains(UserRole.LegalIntelligenceAdministrator);
            }
            return access;
        }

        /// <summary>
        /// Sets the navigation group sorting priority.
        /// </summary>
        private void SetGroupSortingPriority()
        {
            _digibiebNavigationParser.GroupSortingPriority.Add(DigibiebShopFilterType.PurchasedBooks, 1);
            _digibiebNavigationParser.GroupSortingPriority.Add(SearchIndex.Publisher, 2);
            _digibiebNavigationParser.GroupSortingPriority.Add(SearchIndex.LawArea, 3);
            _digibiebNavigationParser.GroupSortingPriority.Add(CustomNavigations.PublicationDate, 4);
            _digibiebNavigationParser.GroupSortingPriority.Add(DigibiebShopFilterType.RecentlyAdded, 5);
            _digibiebNavigationParser.GroupSortingPriority.Add(CustomNavigations.PublicationYearGroup, 6);
            _digibiebNavigationParser.GroupSortingPriority.Add(CustomNavigations.PublicationDateYear, 7);
        }

        /// <summary>
        /// Sets the search option.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetSearchOption(SearchRequest request)
        {
            _solrDocumentParser.PreventCustomTitle = request.SearchOption.PreventCustomTitle;
            _solrDocumentParser.IncludeSearchTypeInUrl = request.SearchOption.IncludeSearchTypeInUrl;
            _solrDocumentParser.PreventDocumentLinks = request.SearchOption.PreventDocumentLinks;
            _solrDocumentParser.PreventAlternativePublications = request.SearchOption.PreventAlternativePublications;
        }

        /// <summary>
        /// Sets the search information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        private static void SetSearchInformation(SearchRequest request, Alert alertInfo)
        {
            request.SearchType = alertInfo.SearchType;
            if (alertInfo.SearchInfo != null)
            {
                var sortBy = string.IsNullOrWhiteSpace(request.Sort) ? alertInfo.SearchInfo.SortBy : request.Sort;
                request.Sort = string.IsNullOrWhiteSpace(sortBy) ? LibrarySortOrder.PublicationDateDesc : sortBy;
            }
        }

        /// <summary>
        /// Constructs the solr query.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="filters">The filters.</param>
        /// <returns>
        /// Returns Query builder
        /// </returns>
        private QueryBuilder ConstructSolrQuery(SearchRequest request, ICollection<ISolrQuery> filters)
        {
            var solrFixedParameters = SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = request.StartOffset,
                Rows = ConfigurationParameter.PageSizeForAdminModule,
                Caller = SolrQueryCaller.LibrarySearch,
                Fields = new[] { SearchIndex.Id, SearchIndex.Source, SearchIndex.Timestamp, SearchIndex.Publisher, SearchIndex.TitleText, SearchIndex.IsbnIssn, SearchIndex.Authors, SearchIndex.SummaryText, SearchIndex.BookPrice, SearchIndex.AccessCode, SearchIndex.SourceId },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrJoinQuery(new SolrFieldQuery(AwarenessBoxIndex.ViewId, request.AlertSearch.ViewId), AwarenessBoxIndex.DocumentId, SearchIndex.Id, SolrUrlProvider.GetAwarenessBoxCollectionName(SubSiteCode))
                },
                Facet = new FacetParameters { Facets = new List<ISolrFacet>(), MinCount = 1, Limit = -1 }
            };
            if (!string.IsNullOrWhiteSpace(request.Sort))
            {
                queryBuilder.OrderBy = new List<SortOrder>();
                queryBuilder.OrderBy.AddRange(SortOrderMapper.GetMapping(request.Sort));
            }
            if (!string.IsNullOrWhiteSpace(solrFixedParameters))
            {
                queryBuilder.ParseQueryString(solrFixedParameters);
            }
            queryBuilder.FilterQueries.AddRange(filters);
            queryBuilder.Facet.Facets.AddRange(DigibiebNavigationUtility.GetAllNavigationFilter());
            return queryBuilder;
        }

        /// <summary>
        /// Sets the alert detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="response">The response.</param>
        private void SetAlertDetail(SearchRequest request, Alert alertInfo, SearchResponse response)
        {
            if (request.StartOffset != 0) return;
            response.AlertDetail = new AlertDetail
            {
                Name = alertInfo.Name,
                Note = alertInfo.Remarks,
                SearchType = alertInfo.SearchType,
                Sort = request.Sort
            };
            if (alertInfo.SearchInfo != null)
            {
                response.AlertDetail.SearchText = alertInfo.SearchInfo.SearchText;
            }
            var alertReplay = _alertReplay.GetAwarenessDetail(request.AlertSearch.ViewId);
            if (alertReplay != null)
            {
                if (alertReplay.TimeCreated == null)
                {
                    alertReplay.TimeCreated = _alertReplay.GetLatestAwarenessBoxDocumentTimeCreated(request.AlertSearch.ViewId);
                }
                if (alertReplay.TimeCreated != null)
                {
                    if (alertInfo.DateCreated > alertReplay.TimeCreated)
                    {
                        response.AlertDetail.IsAlertCriteriaChanged = true;
                    }
                    response.AlertDetail.FromDate = CultureHelper.GetShortDateTime(UiCultureCode, alertReplay.TimeCreated.Value);
                }
                if (alertReplay.TimeSent == null)
                {
                    alertReplay.TimeSent = _alertExecutorUnitOfWork.AwarenessSentRepository.GetAwarenessSent(request.AlertSearch.ViewId);
                }
                if (alertReplay.TimeSent != null)
                {
                    response.AlertDetail.AlertSent = alertReplay.TimeSent;
                }
            }
            response.AlertDetail.IsSiteChanged = !string.Equals(alertInfo.SiteCode, SubSiteCode, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Logs the replay alert search action with various parameters including alertId.
        /// </summary>
        /// <param name="appUserDTO">The application user dto.</param>
        /// <param name="alertId">The alert identifier.</param>
        private void LogReplayAlertSearchAction(AppUserDTO appUserDTO, int alertId)
        {
            var logData = new ApplicationUsageLog
            {
                EventId = EventType.AlertReplay,
                Timestamp = DateTime.Now,
                UserId = appUserDTO.UserID,
                CompanyId = appUserDTO.CompID,
                Department = appUserDTO.Department,
                FunctionArea = appUserDTO.FunctionArea,
                IsUserDataSet = true,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                ChangesMade = string.Format(CultureInfo.InvariantCulture, "AlertId={0}", alertId),
                LanguageCode = UiCultureCode
            };
            _applicationUsageLogger.LogApplicationUsage(logData);
        }

        /// <summary>
        /// Generates the solr filter queries.
        /// </summary>
        /// <param name="navigationFilters">The navigation filters.</param>
        /// <returns>
        /// Returns solr filter queries
        /// </returns>
        private static ICollection<ISolrQuery> GetSolrFilterQueries(ICollection<string> navigationFilters)
        {
            List<ISolrQuery> solrFilters = new List<ISolrQuery>();
            var filters = NavigationUtility.ParseNavigation(navigationFilters);
            if (filters != null && filters.Count > 0)
            {
                foreach (var item in filters.Where(item => item.Value != null))
                {
                    var filter = new List<ISolrQuery>();
                    var navigationFilter = DigibiebNavigationUtility.GetFilter(item.Value, null);
                    if (navigationFilter != null)
                    {
                        filter.Add(navigationFilter);
                    }
                    if (filter.Count > 0)
                    {
                        solrFilters.Add(new SolrMultipleCriteriaQuery(filter, QueryOperator.Or));
                    }
                }
            }
            return solrFilters;
        }

        #endregion
    }
}

