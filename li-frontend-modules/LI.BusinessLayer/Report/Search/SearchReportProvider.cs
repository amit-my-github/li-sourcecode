using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Search;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.Search
{
    /// <summary>
    /// Search report provider class
    /// </summary>
    public class SearchReportProvider : BusinessBase, ISearchReportProvider
    {
        #region Member variables

        /// <summary>
        /// The search report chart provider
        /// </summary>
        private readonly ISearchReportChartProvider _searchReportChartProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchReportProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="searchReportChartProvider">The search report chart provider.</param>
        public SearchReportProvider(string subSiteCode, ISearchReportChartProvider searchReportChartProvider)
        {
            _searchReportChartProvider = searchReportChartProvider;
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
            _searchReportChartProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _searchReportChartProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the total searches report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        public SearchReportData GetTotalSearchesReport(SearchReportRequest request)
        {
            if (request == null)
            {
                return new SearchReportData();
            }
            request.ReportPeriod = ReportUtility.TransformToFieldName(request.ReportPeriod);
            return _searchReportChartProvider.GetChartData(request);
        }

        /// <summary>
        /// Gets the total searches per segment report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the search segment data
        /// </returns>
        public ICollection<SegmentChartData> GetTotalSearchesPerSegmentReport(SearchReportRequest request)
        {
            return request == null ? new List<SegmentChartData>() : _searchReportChartProvider.GetTotalSearchesPerSegmentChartData(request);
        }

        /// <summary>
        /// Gets the frequent searches report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        public SearchReportData GetFrequentSearchesReport(SearchReportRequest request)
        {
            return request == null ? new SearchReportData() : _searchReportChartProvider.GetFrequentSearches(request);
        }

        /// <summary>
        /// Gets the search performance report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the search report data</returns>
        public SearchReportData GetSearchPerformanceReport(SearchReportRequest request)
        {
            if (request == null)
            {
                return new SearchReportData();
            }
            request.IsApplySearchPerformance = true;
            request.ReportPeriod = ReportUtility.TransformToFieldName(request.ReportPeriod);
            return _searchReportChartProvider.GetSearchPerformanceReport(request);
        }

        #endregion
    }
}
