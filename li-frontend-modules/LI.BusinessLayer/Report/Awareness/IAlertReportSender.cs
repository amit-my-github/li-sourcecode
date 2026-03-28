using LI.Model.BusinessModel.Reports.Alert;

namespace LI.BusinessLayer.Report.Awareness
{
    /// <summary>
    /// Interface for the alert report sender.
    /// </summary>
    public interface IAlertReportSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends the alert report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendAlertReport(ReportRequest request);

        /// <summary>
        /// Sends the alert overview report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendAlertOverviewReport(ReportRequest request);

        #endregion
    }
}
