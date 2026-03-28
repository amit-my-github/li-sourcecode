using LI.Model.BusinessModel.Reports.GeneralReport;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// General report service proxy
    /// </summary>
    public class GeneralReportServiceProxy: ServiceProxyBase, IGeneralReportServiceProxy
    {

        #region Member variables

        /// <summary>
        /// The extended timeout
        /// </summary>
        private const double ExtendedTimeout = 120;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the general report service proxy class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public GeneralReportServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/GeneralReport/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="generalReportRequest">The general report request.</param>
        /// <returns>
        /// Returns General report data
        /// </returns>
        public GeneralReportData GetChartData(GeneralReportRequest generalReportRequest)
        {
            return MakeRequest<GeneralReportData,GeneralReportRequest>("GetChartData", ServiceRequestType.Post, generalReportRequest, ExtendedTimeout);
        }

        /// <summary>
        /// Gets the net promoter score chart data.
        /// </summary>
        /// <param name="generalReportRequest">The general report request.</param>
        /// <returns>
        /// Returns General report data
        /// </returns>
        public GeneralReportData GetNetPromoterScoreChartData(GeneralReportRequest generalReportRequest)
        {
            return MakeRequest<GeneralReportData, GeneralReportRequest>("GetNetPromoterScoreChartData", ServiceRequestType.Post, generalReportRequest, ExtendedTimeout);
        }

        /// <summary>
        /// Gets the company details for general report.
        /// </summary>
        /// <param name="generalReportRequest">The general report request.</param>
        /// <returns>
        /// Return company details for general report
        /// </returns>
        public GeneralReportData GetCompanyDetailsForGeneralReport(GeneralReportRequest generalReportRequest)
        {
            return MakeRequest<GeneralReportData, GeneralReportRequest>("GetCompanyDetailsForGeneralReport", ServiceRequestType.Post, generalReportRequest, ExtendedTimeout);
        }

        /// <summary>
        /// Gets the unique user visits chart data.
        /// </summary>
        /// <param name="generalReportRequest">The general report request.</param>
        /// <returns>
        /// Return the unique user visits chart data.
        /// </returns>
        public GeneralReportData GetUniqueUserVisitsChartData(GeneralReportRequest generalReportRequest)
        {
            return MakeRequest<GeneralReportData, GeneralReportRequest>("GetUniqueUserVisitsChartData", ServiceRequestType.Post, generalReportRequest, ExtendedTimeout);
        }

        #endregion

    }
}
