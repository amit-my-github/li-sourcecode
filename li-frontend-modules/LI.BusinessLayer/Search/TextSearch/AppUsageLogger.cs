using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.User;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace LI.BusinessLayer.Search.TextSearch
{
    /// <summary>
    /// App usage logger class.
    /// </summary>
    public class AppUsageLogger : BusinessBase, IAppUsageLogger
    {
        #region Member variables

        /// <summary>
        /// The recent search management
        /// </summary>
        private readonly IRecentSearchManagement _recentSearchManagement;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly Logging.ILogger _log;

        /// <summary>
        /// The sub-site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The breadcrumb text generator
        /// </summary>
        private readonly IBreadcrumbTextGenerator _breadcrumbTextGenerator;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Logger" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="recentSearchManagement">The recent search management.</param>
        /// <param name="log">The log.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="breadcrumbTextGenerator">The breadcrumb text generator.</param>
        public AppUsageLogger(string subSiteCode, IRecentSearchManagement recentSearchManagement, Logging.ILogger log, ISubSiteInformation subSiteInformation, IBreadcrumbTextGenerator breadcrumbTextGenerator)
        {
            NavigationFilters = new List<string>();
            LawAreas = new List<string>();
            _recentSearchManagement = recentSearchManagement;
            _log = log;
            _subSiteInformation = subSiteInformation;
            _breadcrumbTextGenerator = breadcrumbTextGenerator;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name of the application.
        /// </summary>
        /// <value>
        /// The name of the application.
        /// </value>
        public string ApplicationName { get; set; }

        /// <summary>
        /// Gets or sets the search action.
        /// </summary>
        /// <value>
        /// The search action.
        /// </value>
        public string SearchAction { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the navigation filters.
        /// </summary>
        /// <value>
        /// The navigation filters.
        /// </value>
        public ICollection<string> NavigationFilters { get; }

        /// <summary>
        /// Gets or sets the user data.
        /// </summary>
        /// <value>
        /// The user data.
        /// </value>
        public AppUserDTO UserData { get; set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

        /// <summary>
        /// Gets or sets the advance search.
        /// </summary>
        /// <value>
        /// The advance search.
        /// </value>
        public AdvanceSearch AdvanceSearch { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the name of the special feature.
        /// </summary>
        /// <value>
        /// The name of the special feature.
        /// </value>
        public string SpecialFeatureName { get; set; }

        /// <summary>
        /// Gets or sets the response time.
        /// </summary>
        /// <value>
        /// The response time.
        /// </value>
        public int? ResponseTime { get; set; }

        /// <summary>
        /// Gets or sets the search request identifier.
        /// </summary>
        /// <value>
        /// The search request identifier.
        /// </value>
        public string SearchRequestId { get; set; }

        /// <summary>
        /// Gets or sets the automatic click response time.
        /// </summary>
        /// <value>
        /// The automatic click response time.
        /// </value>
        public int? AutoClickResponseTime { get; set; }

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        public ICollection<string> LawAreas { get; }

        /// <summary>
        /// Gets or sets the similar case search.
        /// </summary>
        /// <value>
        /// The similar case search.
        /// </value>
        public SimilarCaseSearch SimilarCaseSearch { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _log.SubSiteCode = subSiteCode;
            _breadcrumbTextGenerator.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _log.UiCultureCode = uiCultureCode;
            _breadcrumbTextGenerator.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Logs the usage.
        /// </summary>
        public void LogUsage()
        {
            if (UserId > 0)
            {
                if (!string.Equals(ApplicationName, Application.Api, StringComparison.OrdinalIgnoreCase) && IsAllowRecentSearchesLogging() && !string.IsNullOrWhiteSpace(SearchText) && (string.Equals(SearchAction, Core.Common.Constants.SearchAction.Search, StringComparison.OrdinalIgnoreCase) || string.Equals(SearchAction, Core.Common.Constants.SearchAction.PerformSearchFromResultPage, StringComparison.OrdinalIgnoreCase)))
                {
                    var recentSearch = new RecentSearch { UserId = UserId, SearchText = SearchText, SearchDate = DateTime.Now };
                    _recentSearchManagement.InsertRecentSearch(recentSearch, ConfigurationParameter.MaxRecentSearches);
                }
                LogActionUsage();
                if (!string.Equals(ApplicationName, Application.Api, StringComparison.OrdinalIgnoreCase) && (string.Equals(SearchAction, Core.Common.Constants.SearchAction.Search, StringComparison.OrdinalIgnoreCase) || string.Equals(SearchAction, Core.Common.Constants.SearchAction.AdvanceNavigation, StringComparison.OrdinalIgnoreCase) || string.Equals(SearchAction, Core.Common.Constants.SearchAction.PerformSearchFromResultPage, StringComparison.OrdinalIgnoreCase) || string.Equals(SearchAction, Core.Common.Constants.SearchAction.SimpleNavigation, StringComparison.OrdinalIgnoreCase) || string.Equals(SearchAction, Core.Common.Constants.SearchAction.RemoveNavigation, StringComparison.OrdinalIgnoreCase)))
                {
                    DoSearchLogging(GetSearchTypeId());
                }
            }
        }

        /// <summary>
        /// Logs the response.
        /// </summary>
        /// <param name="result">The result.</param>
        public void LogResponse(SolrResult result)
        {
            if (UserId > 0 && result != null && !string.IsNullOrWhiteSpace(SearchRequestId))
            {
                var documentIds = string.Empty;
                if (result.Documents != null && result.Documents.Count > 0)
                {
                    documentIds = string.Join(" ", result.Documents.Where(x => x != null && !string.IsNullOrWhiteSpace(x.GetValue<string>(SearchIndex.Id))).Select(x => x.GetValue<string>(SearchIndex.Id)).ToList());
                }

                var applicationUsageLog = new ApplicationUsageLog
                {
                    Timestamp = DateTime.Now,
                    EventId = EventType.SearchResponse,
                    SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                    UserId = UserId,
                    CompanyId = UserData.CompID,
                    Department = UserData.Department,
                    FunctionArea = UserData.FunctionArea,
                    IsUserDataSet = true,
                    RunId = SearchRequestId,
                    SearchSessionId = SearchRequestId,
                    DocumentIds = documentIds,
                    TotalResult = result.NumberFound,
                    LanguageCode = UiCultureCode,
                    DocumentId = SimilarCaseSearch?.SourceDocumentId
                };
                applicationUsageLog.ChunkIds.AddRange(SimilarCaseSearch?.ChunkIds);
                _log.LogApplicationUsage(applicationUsageLog);
            }
        }

        /// <summary>
        /// Determines whether is allow recent searches logging.
        /// </summary>
        /// <returns>Returns true if its allow else false.</returns>
        private bool IsAllowRecentSearchesLogging()
        {
            return string.Equals(SearchType, Core.Common.Constants.SearchType.Basic, StringComparison.OrdinalIgnoreCase) || string.Equals(SearchType, Core.Common.Constants.SearchType.Comprehensive, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Logs the action usage.
        /// </summary>
        private void LogActionUsage()
        {
            switch (SearchAction)
            {
                case Core.Common.Constants.SearchAction.Search:
                case Core.Common.Constants.SearchAction.PerformSearchFromResultPage:
                    if (string.Equals(SearchType, Core.Common.Constants.SearchType.Basic, StringComparison.OrdinalIgnoreCase) || string.Equals(SearchType, Core.Common.Constants.SearchType.Comprehensive, StringComparison.OrdinalIgnoreCase) || string.Equals(SearchType, Core.Common.Constants.SearchType.QueryAssistantSearch, StringComparison.OrdinalIgnoreCase) || (string.Equals(SearchType, Core.Common.Constants.SearchType.ParliamentHistory, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(SearchText)))
                    {
                        var filterUsed = AdvanceSearch != null && ((AdvanceSearch.AdvanceFilters != null && AdvanceSearch.AdvanceFilters.Count > 0) || AdvanceSearch.DateFilterStartValue.HasValue || AdvanceSearch.DateFilterEndValue.HasValue) ? "y" : string.Empty;
                        DoLogging(GetSearchTextEventId(), null, ConvertSearchTextDataXmlToString(), filterUsed);
                    }
                    LogSearchAction();
                    break;
                case Core.Common.Constants.SearchAction.SimpleNavigation:
                case Core.Common.Constants.SearchAction.AdvanceNavigation:
                case Core.Common.Constants.SearchAction.RemoveNavigation:
                    _breadcrumbTextGenerator.Filters.Clear();
                    _breadcrumbTextGenerator.Filters.AddRange(NavigationFilters);
                    _breadcrumbTextGenerator.UserId = UserId;
                    DoLogging(SearchDataEventId, (int?)(string.Equals(SearchAction, Core.Common.Constants.SearchAction.AdvanceNavigation, StringComparison.OrdinalIgnoreCase) ? LoggingSearchType.RefineSearchAfterTextSearchAdvanced : LoggingSearchType.RefineSearchAfterBasicSearch), _breadcrumbTextGenerator.GetBreadcrumbText(), string.Empty);
                    break;
            }
        }

        /// <summary>
        /// Logs the search action.
        /// </summary>
        private void LogSearchAction()
        {
            var changeMade = string.Empty;
            int? searchTypeId = null;
            var eventId = SearchDataEventId;
            if (string.Equals(SearchAction, Core.Common.Constants.SearchAction.PerformSearchFromResultPage, StringComparison.OrdinalIgnoreCase))
            {
                searchTypeId = string.Equals(SearchType, Core.Common.Constants.SearchType.ParliamentHistory, StringComparison.OrdinalIgnoreCase) ? (int?)LoggingSearchType.SearchInCrossReference : (int?)LoggingSearchType.ModifySearchTextOnSearchResult;
            }
            else
            {
                if (!string.Equals(ApplicationName, Application.Api, StringComparison.OrdinalIgnoreCase) && string.Equals(SearchType, Core.Common.Constants.SearchType.ParliamentHistory, StringComparison.OrdinalIgnoreCase))
                {
                    changeMade = ConvertSpecialFeatureSearchDataXmlToString();
                    searchTypeId = (int)LoggingSearchType.CrossReferenceQueryAfterSimpleSearch;
                    eventId = EventType.CrossReferenceQuery;
                }
                else if (string.Equals(SearchType, Core.Common.Constants.SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase))
                {
                    eventId = EventType.OpenDocumentBrowserWithSourceSelection;
                }
                else
                {
                    changeMade = ConvertSearchActionDataXmlToString();
                    searchTypeId = GetSearchTypeId();
                }
            }
            DoLogging(eventId, searchTypeId, changeMade, string.Empty);
        }

        /// <summary>
        /// Converts the search text data XML to string.
        /// </summary>
        /// <returns>Returns the search text xml format in string.</returns>
        private string ConvertSearchTextDataXmlToString()
        {
            var addElement = new XElement("AllSearchText");
            var searchTextElement = new XElement("SearchText");
            searchTextElement.Add(new XElement("Text", !string.IsNullOrWhiteSpace(SearchText) ? new XCData(SearchText) : (object)string.Empty));
            searchTextElement.Add(new XElement("TitleText", !string.IsNullOrWhiteSpace(AdvanceSearch?.TitleSearchText) ? new XCData(AdvanceSearch.TitleSearchText) : (object)string.Empty));
            searchTextElement.Add(new XElement("NotText", !string.IsNullOrWhiteSpace(AdvanceSearch?.NotSearchText) ? new XCData(AdvanceSearch.NotSearchText) : (object)string.Empty));
            searchTextElement.Add(new XElement("AuthorText", !string.IsNullOrWhiteSpace(AdvanceSearch?.AuthorSearchText) ? new XCData(AdvanceSearch.AuthorSearchText) : (object)string.Empty));
            searchTextElement.Add(new XElement("Count", TotalResult));
            addElement.Add(searchTextElement);
            return addElement.ToString(SaveOptions.DisableFormatting);
        }

        /// <summary>
        /// Converts the special feature search data XML to string.
        /// </summary>
        /// <returns>Returns the special feature search xml format in string</returns>
        private string ConvertSpecialFeatureSearchDataXmlToString()
        {
            var element = new XElement("SpecialFeatureSearch");
            element.Add(new XElement("DocumentId", !string.IsNullOrWhiteSpace(DocumentId) ? new XCData(DocumentId) : (object)string.Empty));
            element.Add(new XElement("SpecialFeatureName", SpecialFeatureName ?? string.Empty));
            return element.ToString(SaveOptions.DisableFormatting);
        }

        /// <summary>
        /// Converts the search action data XML to string.
        /// </summary>
        /// <returns>Returns the search action data xml format in string.</returns>
        private string ConvertSearchActionDataXmlToString()
        {
            var addElement = new XElement("SearchOptions");
            var selectOptionElement = new XElement("SelectedOptions");
            selectOptionElement.Add(new XElement("SearchText", GetYesNo(!string.IsNullOrWhiteSpace(SearchText))));
            if (AdvanceSearch != null)
            {
                selectOptionElement.Add(new XElement("TitleText", GetYesNo(!string.IsNullOrWhiteSpace(AdvanceSearch.TitleSearchText))));
                selectOptionElement.Add(new XElement("AuthorText", GetYesNo(!string.IsNullOrWhiteSpace(AdvanceSearch.AuthorSearchText))));
                selectOptionElement.Add(new XElement("NotText", GetYesNo(!string.IsNullOrWhiteSpace(AdvanceSearch.NotSearchText))));
                selectOptionElement.Add(new XElement("AdvanceFilter", GetYesNo(AdvanceSearch.AdvanceFilters != null && AdvanceSearch.AdvanceFilters.Count > 0)));
                selectOptionElement.Add(new XElement("Extended", GetYesNo(string.Equals(AdvanceSearch.QueryOperator, QueryOperator.Or, StringComparison.OrdinalIgnoreCase))));
                selectOptionElement.Add(new XElement("Thesaurus", AdvanceSearch.IsBooleanWildcardSearch ? ThesaurusOption.BooleanWildcard : ThesaurusOption.WithThesaurus));
                if (string.Equals(AdvanceSearch.DateFilterField, AdvanceSearchDateFilter.PublicationDate, StringComparison.OrdinalIgnoreCase))
                {
                    selectOptionElement.Add(new XElement("PublicationDate", GetYesNo(true)));
                }
                else if (string.Equals(AdvanceSearch.DateFilterField, AdvanceSearchDateFilter.EnactmentDate, StringComparison.OrdinalIgnoreCase))
                {
                    selectOptionElement.Add(new XElement("EnactmentDate", GetYesNo(true)));
                }
                else if (string.Equals(AdvanceSearch.DateFilterField, AdvanceSearchDateFilter.DateAdded, StringComparison.OrdinalIgnoreCase))
                {
                    selectOptionElement.Add(new XElement("DatumToegevoegdAanLI", GetYesNo(true)));
                }
            }
            addElement.Add(selectOptionElement);
            return addElement.ToString(SaveOptions.DisableFormatting);
        }

        /// <summary>
        /// Gets the yes no.
        /// </summary>
        /// <param name="value">if set to <c>true</c> value.</param>
        /// <returns>Returns Y if true; otherwise empty string</returns>
        private static string GetYesNo(bool value)
        {
            return value ? "Y" : string.Empty;
        }

        /// <summary>
        /// Does the logging.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="searchTypeId">The search type identifier.</param>
        /// <param name="changeMade">The change made.</param>
        /// <param name="filterUsed">The filter used.</param>
        private void DoLogging(int eventId, int? searchTypeId, string changeMade, string filterUsed)
        {
            var applicationUsageLog = new ApplicationUsageLog
            {
                Timestamp = DateTime.Now,
                EventId = eventId,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                ChangesMade = changeMade,
                FilterUsed = filterUsed,
                UserId = UserId,
                CompanyId = UserData.CompID,
                Department = UserData.Department,
                FunctionArea = UserData.FunctionArea,
                IsUserDataSet = true,
                SearchTypeId = searchTypeId,
                SearchText = SearchText,
                SearchSessionId = SearchRequestId,
                LanguageCode = UiCultureCode,
                DocumentId = SimilarCaseSearch?.SourceDocumentId
            };
            applicationUsageLog.LawAreas.AddRange(LawAreas);
            applicationUsageLog.ChunkIds.AddRange(SimilarCaseSearch?.ChunkIds);
            _log.LogApplicationUsage(applicationUsageLog);
        }

        /// <summary>
        /// Does the search logging.
        /// </summary>
        /// <param name="searchTypeId">The search type identifier.</param>
        private void DoSearchLogging(int searchTypeId)
        {
            _breadcrumbTextGenerator.Filters.Clear();
            _breadcrumbTextGenerator.Filters.AddRange(NavigationFilters);
            _breadcrumbTextGenerator.UserId = UserId;
            var applicationUsageLog = new ApplicationUsageLog
            {
                Timestamp = DateTime.Now,
                EventId = EventType.PerformSearch,
                SearchTypeId = searchTypeId,
                SearchText = SearchText,
                TotalResult = TotalResult,
                ResponseTime = ResponseTime,
                FilterPath = _breadcrumbTextGenerator.GetBreadcrumbText(),
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode,
                UserId = UserId,
                CompanyId = UserData.CompID,
                Department = UserData.Department,
                FunctionArea = UserData.FunctionArea,
                IsUserDataSet = true,
                AutoClickResponseTime = AutoClickResponseTime,
                SearchSessionId = SearchRequestId,
                DocumentId = SimilarCaseSearch?.SourceDocumentId
            };
            applicationUsageLog.LawAreas.AddRange(LawAreas);
            applicationUsageLog.ChunkIds.AddRange(SimilarCaseSearch?.ChunkIds);
            _log.LogApplicationUsage(applicationUsageLog);
        }

        /// <summary>
        /// Gets the search type identifier.
        /// </summary>
        /// <returns>Returns search type identifier</returns>
        private int GetSearchTypeId()
        {
            var searchTypeId = (int)LoggingSearchType.SimpleSearch;
            if (string.Equals(SearchType, Core.Common.Constants.SearchType.Comprehensive, StringComparison.OrdinalIgnoreCase))
            {
                searchTypeId = (int)LoggingSearchType.ComprehensiveSearch;
            }
            else if (string.Equals(SearchType, Core.Common.Constants.SearchType.QueryAssistantSearch, StringComparison.OrdinalIgnoreCase))
            {
                searchTypeId = (int)LoggingSearchType.QueryAssistantSearch;
            }
            else if (string.Equals(SearchType, Core.Common.Constants.SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase))
            {
                searchTypeId = (int)LoggingSearchType.SourceSearch;
            }
            else if (string.Equals(SearchType, Core.Common.Constants.SearchType.ParliamentHistory, StringComparison.OrdinalIgnoreCase))
            {
                searchTypeId = (int)LoggingSearchType.SearchInCrossReference;
            }
            else if(SimilarCaseSearch != null)
            {
                searchTypeId = (int)LoggingSearchType.ParallelPrecedentsSearch;
            }
            return searchTypeId;
        }

        /// <summary>
        /// Gets the search data event identifier.
        /// </summary>
        /// <value>Returns search data event id</value>
        private int SearchDataEventId => string.Equals(ApplicationName, Application.Api, StringComparison.OrdinalIgnoreCase) ? EventType.SearchDataFromApi : EventType.SearchData;

        /// <summary>
        /// Gets the search text related event identifier.
        /// </summary>
        /// <returns>Returns search text related event id</returns>
        private int GetSearchTextEventId()
        {
            var searchTextEvent = string.Equals(ApplicationName, Application.Api, StringComparison.OrdinalIgnoreCase) ? EventType.SearchTextFromApi : EventType.SearchText;
            return string.Equals(SearchAction, Core.Common.Constants.SearchAction.PerformSearchFromResultPage, StringComparison.OrdinalIgnoreCase) ? EventType.SearchTextModified : searchTextEvent;
        }

        #endregion
    }
}
