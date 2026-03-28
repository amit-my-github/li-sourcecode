using LI.Model.BusinessModel.Reports.Dossier;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Interface for the external dossier overview proxy.
    /// </summary>
    public interface IExternalDossierOverviewProxy : IServiceProxyBase
    {
        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Returns dossier data
        /// </returns>
        ExternalDossierReportResponse GetExternalDossiers(ExternalDossierReportRequest reportRequest);

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Byte array of excel file
        /// </returns>
        byte[] Export(ExternalDossierReportRequest reportRequest);

        /// <summary>
        /// Updates the approval status.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string UpdateApprovalStatus(ExternalDossierReportRequest reportRequest);
    }
}