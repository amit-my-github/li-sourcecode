using LI.Model.BusinessModel.Reports.Nps;

namespace LI.BusinessLayer.Report.Nps
{
    /// <summary>
    /// Interface for the NPS report sender.
    /// </summary>
    public interface INpsReportSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends the NPS report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendNpsReport(NpsReportRequest request);

        /// <summary>
        /// Sends the NPS score report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendNpsScoreReport(NpsReportRequest request);

        /// <summary>
        /// Sends the NPS monthly data report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendNpsMonthlyDataReport(NpsReportRequest request);

        /// <summary>
        /// Sends the drivers.
        /// </summary>
        /// <param name="npsReportRequest">The NPS report request.</param>
        void SendNpsDriversReport(NpsReportRequest npsReportRequest);

        /// <summary>
        /// Sends the NPS usage type report.
        /// </summary>
        /// <param name="npsReportRequest">The NPS report request.</param>
        void SendNpsUsageTypeReport(NpsReportRequest npsReportRequest);

        /// <summary>
        /// Sends the NPS responses report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendNpsResponsesReport(NpsReportRequest request);

        #endregion
    }
}
