using LI.Model.BusinessModel.Reports.Library;
using LibraryReportData = LI.Model.BusinessModel.Reports.LibraryReportData;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// library report service proxy class. 
    /// </summary>
    public class LibraryReportServiceProxy : ServiceProxyBase, ILibraryReportServiceProxy
    {
        #region Member variables

        /// <summary>
        /// The extended timeout
        /// </summary>
        private const double ExtendedTimeout = 120;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the library report service proxy class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public LibraryReportServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/LibraryReport/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns library report data
        /// </returns>
        public LibraryReportData GetChart(LibraryReportRequest request)
        {
            return MakeRequest<LibraryReportData, LibraryReportRequest>("GetChart", ServiceRequestType.Post, request, ExtendedTimeout);
        }

        /// <summary>
        /// Gets the shop purchases chart.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns library report data
        /// </returns>
        public LibraryReportData GetShopPurchasesChart(LibraryReportRequest request)
        {
            return MakeRequest<LibraryReportData, LibraryReportRequest>("GetShopPurchasesChart", ServiceRequestType.Post, request, ExtendedTimeout);
        }

        /// <summary>
        /// Gets the library book sales statistics.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns library book sales statistics
        /// </returns>
        public LibraryBookSalesStatisticsData GetLibraryBookSalesStatistics(LibraryBookSalesStatisticsReportRequest request)
        {
            return MakeRequest<LibraryBookSalesStatisticsData, LibraryBookSalesStatisticsReportRequest>("GetLibraryBookSalesStatistics", ServiceRequestType.Post, request, ExtendedTimeout);
        }

        /// <summary>
        /// Sends the report data.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendReportData(LibraryReportRequest request)
        {
            MakeRequest<object, LibraryReportRequest>("SendReportData", ServiceRequestType.Post, request, ExtendedTimeout);
        }

        /// <summary>
        /// Sends the library book sales statistics report data.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendLibraryBookSalesStatisticsReportData(LibraryBookSalesStatisticsReportRequest request)
        {
            MakeRequest<object, LibraryBookSalesStatisticsReportRequest>("SendLibraryBookSalesStatisticsReportData", ServiceRequestType.Post, request, ExtendedTimeout);
        }

        /// <summary>
        /// Sends the shop purchases.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendShopPurchases(LibraryShopPurchaseReportRequest request)
        {
            MakeRequest<object, LibraryShopPurchaseReportRequest>("SendShopPurchases", ServiceRequestType.Post, request, ExtendedTimeout);
        }

        #endregion
    }
}
