using AutoMapper;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Report.Search;
using LI.Core.Common.Constants.Report;
using LI.Model.BusinessModel.Reports.Search;

namespace LI.BusinessLayer.Messaging.Processors.Reports
{
    /// <summary>
    /// Export search report event processor class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    public class ExportSearchReportEventProcessor : BusinessBase, IProcessor<ExportSearchReportEvent>
    {
        #region Member variables

        /// <summary>
        /// The search report sender
        /// </summary>
        private readonly ISearchReportSender _searchReportSender;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportSearchReportEventProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="searchReportSender">The search report sender.</param>
        public ExportSearchReportEventProcessor(string subSiteCode, ISearchReportSender searchReportSender)
        {
            _searchReportSender = searchReportSender;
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
            _searchReportSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _searchReportSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the specified event data.
        /// </summary>
        /// <param name="eventData">The event data.</param>
        public void Process(ExportSearchReportEvent eventData)
        {
            if (eventData != null)
            {
                var request = Mapper.Map<ExportSearchReportEvent, SearchReportRequest>(eventData);
                switch (eventData.ReportType)
                {
                    case SearchReportType.TotalSearches:
                    case SearchReportType.UniqueUsers:
                        _searchReportSender.SendTotalSearchReport(request);
                        break;
                    case SearchReportType.FrequentSearches:
                        _searchReportSender.SendFrequentSearchesReport(request);
                        break;
                    case SearchReportType.SearchPerformance:
                        _searchReportSender.SendSearchPerformanceReport(request);
                        break;
                    case SearchReportType.TotalSearchesPerSegment:
                        _searchReportSender.SendTotalSearchesPerSegmentReport(request);
                        break;
                }
            }
        }

        #endregion
    }
}
