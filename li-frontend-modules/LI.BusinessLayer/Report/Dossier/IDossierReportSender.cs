using LI.Model.BusinessModel.Reports.Dossier;

namespace LI.BusinessLayer.Report.Dossier
{
    /// <summary>
    /// Interface for the dossier report sender.
    /// </summary>
    public interface IDossierReportSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends the dossier report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendDossierReport(ReportRequest request);

        /// <summary>
        /// Sends the dossier overview report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendDossierOverviewReport(ReportRequest request);

        #endregion
    }
}
