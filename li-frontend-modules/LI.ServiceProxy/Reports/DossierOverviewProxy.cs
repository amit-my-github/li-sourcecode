using LI.Model.BusinessModel.Reports.Dossier;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Dossier overview proxy class
    /// </summary>
    public class DossierOverviewProxy : ServiceProxyBase, IDossierOverviewProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierOverviewProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public DossierOverviewProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/DossierOverview/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Returns dossier data
        /// </returns>
        public ReportResponse GetDossiers(ReportRequest reportRequest)
        {
            return MakeRequest<ReportResponse, ReportRequest>("GetDossiers", ServiceRequestType.Post, reportRequest);
        }

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Byte array of excel file
        /// </returns>
        public byte[] Export(ReportRequest reportRequest)
        {
            return MakeRequest<byte[], ReportRequest>("Export", ServiceRequestType.Post, reportRequest);
        }

        /// <summary>
        /// Dossier overview report export.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        public void DossierOverviewReportExport(ReportRequest reportRequest)
        {
            MakeRequest<object, ReportRequest>("DossierOverviewReportExport", ServiceRequestType.Post, reportRequest);
        }

        #endregion
    }
}
