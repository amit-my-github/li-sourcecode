using LI.Model.BusinessModel.Reports.CatalogUsage;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Catalog usage report service proxy class
    /// </summary>
    public class CatalogUsageReportServiceProxy : ServiceProxyBase, ICatalogUsageReportServiceProxy
    {

        #region Member variables

        /// <summary>
        /// The extended timeout
        /// </summary>
        private const double ExtendedTimeout = 120;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the catalog report service proxy class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public CatalogUsageReportServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/CatalogUsageReport/";
            SubSiteCode = siteCode;
        }
        #endregion

        #region Methods

        /// <summary>
        /// Gets the catalog usage chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Catalog usage report response
        /// </returns>
        public CatalogUsageReportResponse GetChart(CatalogUsageReportRequest request)
        {
            return MakeRequest<CatalogUsageReportResponse, CatalogUsageReportRequest>("GetChart", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Sends the catalog usage report data.
        /// </summary>
        /// <param name="catalogUsageReportRequest">The catalog usage report request.</param>
        public void SendCatalogUsageReportData(CatalogUsageReportRequest catalogUsageReportRequest)
        {
            MakeRequest<object, CatalogUsageReportRequest>("SendCatalogUsageReportData", ServiceRequestType.Post, catalogUsageReportRequest, ExtendedTimeout);
        }

        #endregion
    }
}
