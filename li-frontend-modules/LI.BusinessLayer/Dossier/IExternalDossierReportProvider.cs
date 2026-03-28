using LI.Model.BusinessModel.Reports.Dossier;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for the external dossier report provider.
    /// </summary>
    public interface IExternalDossierReportProvider : IBusinessBase
    {
        /// <summary>
        /// Gets external dossiers.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Returns dossier report data
        /// </returns>
        ExternalDossierReportResponse GetExternalDossiers(ExternalDossierReportRequest reportRequest);

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Byte array of dossiers.
        /// </returns>
        byte[] Export(ExternalDossierReportRequest reportRequest);

        /// <summary>
        /// Updates the approval status.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        string UpdateApprovalStatus(ExternalDossierReportRequest reportRequest);
    }
}