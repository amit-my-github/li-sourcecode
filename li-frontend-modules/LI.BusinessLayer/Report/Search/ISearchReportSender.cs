using LI.Model.BusinessModel.Reports.Search;

namespace LI.BusinessLayer.Report.Search
{
    /// <summary>
    /// Interface for the search report sender
    /// </summary>
    public interface ISearchReportSender : IBusinessBase
    {
        /// <summary>
        /// Send the total searches report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendTotalSearchReport(SearchReportRequest request);

        /// <summary>
        /// Sends the frequent searches report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendFrequentSearchesReport(SearchReportRequest request);

        /// <summary>
        /// Sends the search performance report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendSearchPerformanceReport(SearchReportRequest request);

        /// <summary>
        /// Sends the total searches per segment report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendTotalSearchesPerSegmentReport(SearchReportRequest request);

        /// <summary>
        /// Sends the search report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendSearchReport(SearchReportRequest request);
    }
}
