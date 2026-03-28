using LI.Model.BusinessModel.Reports.Dossier;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for the dossier report provider.
    /// </summary>
    public interface IDossierReportProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Returns dossier report data
        /// </returns>
        ReportResponse GetDossiers(ReportRequest reportRequest);

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Byte array of dossiers.
        /// </returns>
        byte[] Export(ReportRequest reportRequest);
    }
}
