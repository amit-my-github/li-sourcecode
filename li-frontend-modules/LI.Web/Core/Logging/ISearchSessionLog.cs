using LI.Web.ViewModel.Logging.SearchSession;

namespace LI.Web.Core.Logging
{
    /// <summary>
    /// Search session log interface 
    /// </summary>
    public interface ISearchSessionLog
    {
        #region Methods

        /// <summary>
        /// Logs the usage for search query.
        /// </summary>
        /// <param name="searchQueryViewModel">The search query view model.</param>
        void LogUsageForSearchQuery(SearchQueryViewModel searchQueryViewModel);

        /// <summary>
        /// Logs the usage for pagination.
        /// </summary>
        /// <param name="paginationViewModel">The pagination view model.</param>
        void LogUsageForPagination(PaginationViewModel paginationViewModel);

        /// <summary>
        /// Logs the usage for filter.
        /// </summary>
        /// <param name="filterViewModel">The filter view model.</param>
        void LogUsageForFilter(FilterViewModel filterViewModel);

        /// <summary>
        /// Logs the usage for click.
        /// </summary>
        /// <param name="clickViewModel">The click view model.</param>
        void LogUsageForClick(ClickViewModel clickViewModel);

        /// <summary>
        /// Logs the usage for click dwell start.
        /// </summary>
        /// <param name="clickDwellStartViewModel">The click dwell start view model.</param>
        void LogUsageForClickDwellStart(ClickDwellStartViewModel clickDwellStartViewModel);

        /// <summary>
        /// Logs the usage for click dwell end.
        /// </summary>
        /// <param name="clickDwellEndViewModel">The click dwell end view model.</param>
        void LogUsageForClickDwellEnd(ClickDwellEndViewModel clickDwellEndViewModel);

        /// <summary>
        /// Logs the usage for query reformulation.
        /// </summary>
        /// <param name="queryReformulationViewModel">The query reformulation view model.</param>
        /// <param name="newSearchSessionId">The new search session identifier.</param>
        /// <returns>return bool value</returns>
        bool LogUsageForQueryReformulation(QueryReformulationViewModel queryReformulationViewModel,string newSearchSessionId);

        /// <summary>
        /// Logs the usage for satisfaction score.
        /// </summary>
        /// <param name="request">The request.</param>
        void LogUsageForUserSatisfactionScore(UserSatisfactionScoreViewModel request);

        #endregion
    }
}
