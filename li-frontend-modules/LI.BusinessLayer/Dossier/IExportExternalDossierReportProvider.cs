using LI.Model.BusinessModel.Reports.Dossier;
using System.Collections.Generic; 

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for the export external dossier report provider.
    /// </summary>
    public interface IExportExternalDossierReportProvider : IBusinessBase
    {
        /// <summary>
        /// Exports the specified report response.
        /// </summary>
        /// <param name="dossiersData">The report response.</param>
        /// <param name="reportHeader">The report header.</param>
        /// <returns>
        /// Byte array of dossiers.
        /// </returns>
        byte[] Export(ExternalDossierReportResponse dossiersData, List<string> reportHeader );
    }
}