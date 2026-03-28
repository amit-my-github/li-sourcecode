using LI.Model.BusinessModel.Reports.Dossier;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Interface for the dossier overview proxy.
    /// </summary>
    public interface IDossierOverviewProxy : IServiceProxyBase
    {
        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Returns dossier data
        /// </returns>
        ReportResponse GetDossiers(ReportRequest reportRequest);

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Byte array of excel file
        /// </returns>
        byte[] Export(ReportRequest reportRequest);

        /// <summary>
        /// Dossier overview report export.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        void DossierOverviewReportExport(ReportRequest reportRequest);
    }
}
