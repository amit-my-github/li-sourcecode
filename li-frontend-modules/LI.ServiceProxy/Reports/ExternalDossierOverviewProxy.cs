using LI.Model.BusinessModel.Reports.Dossier;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// External dossier overview proxy class
    /// </summary>
    public class ExternalDossierOverviewProxy : ServiceProxyBase, IExternalDossierOverviewProxy
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierOverviewProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public ExternalDossierOverviewProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/ExternalDossierOverview/";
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
        public ExternalDossierReportResponse GetExternalDossiers(ExternalDossierReportRequest reportRequest)
        {
            return MakeRequest<ExternalDossierReportResponse, ExternalDossierReportRequest>("GetExternalDossiers", ServiceRequestType.Post, reportRequest);
        }

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Byte array of excel file
        /// </returns>
        public byte[] Export(ExternalDossierReportRequest reportRequest)
        {
            return MakeRequest<byte[], ExternalDossierReportRequest>("Export", ServiceRequestType.Post, reportRequest);
        }

        /// <summary>
        /// Updates the approval status.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string UpdateApprovalStatus(ExternalDossierReportRequest reportRequest)
        {
            return MakeRequest<string, ExternalDossierReportRequest>("UpdateApprovalStatus", ServiceRequestType.Post, reportRequest);
        }

        #endregion
    }
}