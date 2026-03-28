using LI.Model.BusinessModel.Reports.Dossier;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for the export dossier report provider.
    /// </summary>
    public interface IExportDossierReportProvider : IBusinessBase
    {
        /// <summary>
        /// Exports the specified report response.
        /// </summary>
        /// <param name="dossiersData">The report response.</param>
        /// <returns>
        /// Byte array of dossiers.
        /// </returns>
        byte[] Export(ReportResponse dossiersData);
    }
}
