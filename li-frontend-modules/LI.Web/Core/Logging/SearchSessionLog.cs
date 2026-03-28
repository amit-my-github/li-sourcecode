using LI.Core.Algorithm;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Logging;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Logging;
using LI.Web.Core.General;
using LI.Web.ViewModel.Logging.SearchSession;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Web.Core.Logging
{
    /// <summary>
    /// Search session log class 
    /// </summary>
    /// <seealso cref="ISearchSessionLog" />
    public class SearchSessionLog : ISearchSessionLog
    {
        #region Member variables

        /// <summary>
        /// The logging service proxy
        /// </summary>
        private ILoggingServiceProxy _loggingService;

        #endregion

        #region Property

        /// <summary>
        /// Gets or sets the logging service.
        /// </summary>
        /// <value>
        /// The logging service.
        /// </value>
        public ILoggingServiceProxy LoggingService
        {
            get { return _loggingService ?? (_loggingService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<ILoggingServiceProxy>()); }
            set { _loggingService = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Logs the usage for search query.
        /// </summary>
        /// <param name="searchQueryViewModel">The search query view model.</param>
        public void LogUsageForSearchQuery(SearchQueryViewModel searchQueryViewModel)
        {
            if (searchQueryViewModel == null)
            {
                return;
            }
            var logRequest = new AppUsageLogRequest
            {
                UserId = SessionManager.UserId ?? 0,
                EventId = EventType.SearchSessionSearchQuery,
                SearchText = searchQueryViewModel.SearchText,
                SearchSessionId = searchQueryViewModel.SearchSessionId,
                SearchTypeId = (int)LoggingSearchType.SimpleSearch,
                LanguageCode = CultureManager.GetCurrentUiCultureCode()
            };
            LoggingService.LogAppUsageEvent(logRequest);
        }

        /// <summary>
        /// Logs the usage for click.
        /// </summary>
        /// <param name="clickViewModel">The click view model.</param>
        public void LogUsageForClick(ClickViewModel clickViewModel)
        {
            if (clickViewModel == null)
            {
                return;
            }
            var logRequest = new AppUsageLogRequest
            {
                EventId = EventType.SearchSessionClick,
                UserId = SessionManager.UserId ?? 0,
                DocumentId = clickViewModel.DocumentId,
                DocumentPosition = clickViewModel.DocumentPosition,
                SearchSessionId = clickViewModel.SearchSessionId,
                SearchTypeId = (int)LoggingSearchType.SimpleSearch,
                TotalResult = clickViewModel.TotalResult,
                LanguageCode = CultureManager.GetCurrentUiCultureCode()
            };
            LoggingService.LogAppUsageEvent(logRequest);
        }

        /// <summary>
        /// Logs the usage for click dwell end.
        /// </summary>
        /// <param name="clickDwellEndViewModel">The click dwell end view model.</param>
        public void LogUsageForClickDwellEnd(ClickDwellEndViewModel clickDwellEndViewModel)
        {
            if (clickDwellEndViewModel == null)
            {
                return;
            }
            var logRequest = new AppUsageLogRequest
            {
                EventId = EventType.SearchSessionClickDwellEnd,
                UserId = SessionManager.UserId ?? 0,
                Duration = clickDwellEndViewModel.Duration,
                SearchSessionId = clickDwellEndViewModel.SearchSessionId,
                SearchTypeId = (int)LoggingSearchType.SimpleSearch,
                DwellId = clickDwellEndViewModel.DwellId,
                LanguageCode = CultureManager.GetCurrentUiCultureCode()
            };
            LoggingService.LogAppUsageEvent(logRequest);
        }

        /// <summary>
        /// Logs the usage for click dwell start.
        /// </summary>
        /// <param name="clickDwellStartViewModel">The click dwell start view model.</param>
        public void LogUsageForClickDwellStart(ClickDwellStartViewModel clickDwellStartViewModel)
        {
            if (clickDwellStartViewModel == null)
            {
                return;
            }
            var logRequest = new AppUsageLogRequest
            {
                EventId = EventType.SearchSessionClickDwellStart,
                UserId = SessionManager.UserId ?? 0,
                DwellId = clickDwellStartViewModel.DwellId,
                SearchSessionId = clickDwellStartViewModel.SearchSessionId,
                SearchTypeId = (int)LoggingSearchType.SimpleSearch,
                LanguageCode  = CultureManager.GetCurrentUiCultureCode()
            };
            LoggingService.LogAppUsageEvent(logRequest);
        }

        /// <summary>
        /// Logs the usage for filter.
        /// </summary>
        /// <param name="filterViewModel">The filter view model.</param>
        public void LogUsageForFilter(FilterViewModel filterViewModel)
        {
            if (filterViewModel == null)
            {
                return;
            }
            var logRequest = new AppUsageLogRequest
            {
                UserId = SessionManager.UserId ?? 0,
                EventId = EventType.SearchSessionFilter,
                SearchSessionId = filterViewModel.SearchSessionId,
                SearchTypeId = (int)LoggingSearchType.SimpleSearch,
                FilterPath = filterViewModel.Filters == null ? "" : string.Join(",", filterViewModel.Filters),
                TotalResult = filterViewModel.TotalResult,
                IsRemoved = filterViewModel.IsRemoved,
                LanguageCode = CultureManager.GetCurrentUiCultureCode()
            };
            LoggingService.LogAppUsageEvent(logRequest);

        }

        /// <summary>
        /// Logs the usage for pagination.
        /// </summary>
        /// <param name="paginationViewModel">The pagination view model.</param>
        public void LogUsageForPagination(PaginationViewModel paginationViewModel)
        {
            if (paginationViewModel == null)
            {
                return;
            }
            var logRequest = new AppUsageLogRequest
            {
                UserId = SessionManager.UserId ?? 0,
                EventId = EventType.SearchSessionPagination,
                SearchSessionId = paginationViewModel.SearchSessionId,
                SearchTypeId = (int)LoggingSearchType.SimpleSearch,
                PaginationCount = paginationViewModel.PaginationCount,
                TotalResult = paginationViewModel.TotalResult,
                LanguageCode = CultureManager.GetCurrentUiCultureCode()
            };
            LoggingService.LogAppUsageEvent(logRequest);
        }

        /// <summary>
        /// Logs the usage for search session.
        /// </summary>
        /// <param name="queryReformulationViewModel">The query reformulation view model.</param>
        /// <param name="newSearchSessionId">The new search session identifier.</param>
        /// <returns>
        /// Return boolen value
        /// </returns>
        public bool LogUsageForQueryReformulation(QueryReformulationViewModel queryReformulationViewModel, string newSearchSessionId)
        {
            var isNewQuery = false;
            if (queryReformulationViewModel != null && !string.IsNullOrWhiteSpace(queryReformulationViewModel.SearchSessionId) && !string.IsNullOrWhiteSpace(queryReformulationViewModel.SearchText) && !string.IsNullOrWhiteSpace(queryReformulationViewModel.OldSearchText))
            {
                var checkQueryReformulationForNewQuery = CheckQueryReformulationForNewQuery(queryReformulationViewModel);
                isNewQuery = checkQueryReformulationForNewQuery.Item1;
                queryReformulationViewModel.Difference = checkQueryReformulationForNewQuery.Item2;
                var logRequest = new AppUsageLogRequest
                {
                    EventId = EventType.SearchSessionQueryReformulation,
                    UserId = SessionManager.UserId ?? 0,
                    SearchText = queryReformulationViewModel.SearchText,
                    SearchSessionId = queryReformulationViewModel.SearchSessionId,
                    SearchTypeId = (int)LoggingSearchType.SimpleSearch,
                    Difference = queryReformulationViewModel.Difference,
                    LanguageCode = CultureManager.GetCurrentUiCultureCode()
                };
                LoggingService.LogAppUsageEvent(logRequest);
                var searchQueryViewModel = new SearchQueryViewModel
                {
                    SearchText = queryReformulationViewModel.SearchText
                };
                searchQueryViewModel.SearchSessionId = isNewQuery ? newSearchSessionId : queryReformulationViewModel.SearchSessionId;
                LogUsageForSearchQuery(searchQueryViewModel);
            }
            return isNewQuery;
        }

        /// <summary>
        /// Checks the query reformulation for new query.
        /// </summary>
        /// <param name="searchSessionViewModel">The search session view model.</param>
        /// <returns>
        /// Returns Tuple of bool of IsQueryReformulation, Jaccard distance
        /// </returns>
        private static Tuple<bool, double> CheckQueryReformulationForNewQuery(QueryReformulationViewModel searchSessionViewModel)
        {
            var newSearchText = searchSessionViewModel.SearchText;
            var oldSearchText = searchSessionViewModel.OldSearchText;
            var combiningLevenshtein = CombiningLevenshtein(newSearchText, oldSearchText);
            if (combiningLevenshtein.Contains("similar", StringComparer.OrdinalIgnoreCase))
            {
                var jaccardDistance = JaccardIndex.Distance(oldSearchText.Split(' ').ToList(), newSearchText.Split(' ').ToList());
                return Tuple.Create((jaccardDistance < 0.2), jaccardDistance);
            }
            return Tuple.Create(true, 0.0);
        }

        /// <summary>
        /// Combinings the levenshtein.
        /// </summary>
        /// <param name="newSearchText">The new search text.</param>
        /// <param name="oldSearchText">The old search text.</param>
        /// <returns>Returns string list.</returns>
        private static IEnumerable<string> CombiningLevenshtein(string newSearchText, string oldSearchText)
        {
            var combiningLevenshtein = new List<string>();
            var newSearchTextArray = newSearchText.Split(' ');
            var oldSearchTextArray = oldSearchText.Split(' ');
            foreach (var oldWord in oldSearchTextArray)
            {
                foreach (var newWord in newSearchTextArray)
                {
                    if (oldWord.Trim() != newWord.Trim()) continue;
                    var totalCharactersCount = oldWord.Trim().Length + newWord.Trim().Length;
                    var levenshteinCompute = LevenshteinDistance.Compute(newWord, oldWord);
                    var levenshteinNormalizedValue = Math.Round((double)levenshteinCompute / totalCharactersCount, 2);
                    combiningLevenshtein.Add(levenshteinNormalizedValue <= 0.1 ? "similar" : "different");
                }
            }
            return combiningLevenshtein;
        }

        /// <summary>
        /// Logs the usage for satisfaction score.
        /// </summary>
        /// <param name="request">The request.</param>
        public void LogUsageForUserSatisfactionScore(UserSatisfactionScoreViewModel request)
        {
            if (request != null)
            {
                var logRequest = new AppUsageLogRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    EventId = EventType.SearchSessionScore,
                    SearchSessionId = request.SearchSessionId,
                    SearchTypeId = (int)LoggingSearchType.SimpleSearch,
                    SatisfactionScore = request.SatisfactionScore,
                    LanguageCode = CultureManager.GetCurrentUiCultureCode()
                };
                LoggingService.LogAppUsageEvent(logRequest);
            }
        }

        #endregion
    }
}