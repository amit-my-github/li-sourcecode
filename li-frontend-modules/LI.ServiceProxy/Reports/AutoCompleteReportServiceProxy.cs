using LI.Model.BusinessModel.Reports.AutoComplete;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Automatic complete report service proxy class
    /// </summary>
    public class AutoCompleteReportServiceProxy : ServiceProxyBase, IAutoCompleteReportServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoCompleteReportServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public AutoCompleteReportServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/AutoCompleteReport/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the total searches report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        public AutoCompleteReportData GetTotalClicksReport(AutoCompleteReportRequest request)
        {
            return MakeRequest<AutoCompleteReportData, AutoCompleteReportRequest>("GetTotalClicksReport", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the position clicked histogram report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        public AutoCompleteReportData GetPositionClickedHistogramReport(AutoCompleteReportRequest request)
        {
            return MakeRequest<AutoCompleteReportData, AutoCompleteReportRequest>("GetPositionClickedHistogramReport", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the unique users report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        public AutoCompleteReportData GetUniqueUsersReport(AutoCompleteReportRequest request)
        {
            return MakeRequest<AutoCompleteReportData, AutoCompleteReportRequest>("GetUniqueUsersReport", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the total keystrokes saved report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        public AutoCompleteReportData GetTotalKeystrokesSavedReportData(AutoCompleteReportRequest request)
        {
            return MakeRequest<AutoCompleteReportData, AutoCompleteReportRequest>("GetTotalKeystrokesSavedReportData", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Automatics complete report export.
        /// </summary>
        /// <param name="request">The request.</param>
        public void AutoCompleteReportExport(AutoCompleteReportRequest request)
        {
            MakeRequest<object, AutoCompleteReportRequest>("AutoCompleteReportExport", ServiceRequestType.Post, request);
        }

        #endregion
    }
}
