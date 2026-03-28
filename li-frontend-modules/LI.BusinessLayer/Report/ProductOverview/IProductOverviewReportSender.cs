using LI.Model.BusinessModel.Reports.ProductOverview;

namespace LI.BusinessLayer.Report.ProductOverview
{
    /// <summary>
    /// Product overview report sender interface.
    /// </summary>
    public interface IProductOverviewReportSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Exports the specified product overview report request.
        /// </summary>
        /// <param name="productOverviewReportRequest">The product overview report request.</param>
        void Export(ProductOverviewReportRequest productOverviewReportRequest);

        /// <summary>
        /// Sends the specified product overview report request.
        /// </summary>
        /// <param name="productOverviewReportRequest">The product overview report request.</param>
        void Send(ProductOverviewReportRequest productOverviewReportRequest);

        /// <summary>
        /// Exports the source access right change report.
        /// </summary>
        /// <param name="sourceAccessRightsChangeReportRequest">The source access rights change report request.</param>
        void ExportSourceAccessRightChangeReport(SourceAccessRightsChangeReportRequest sourceAccessRightsChangeReportRequest);

        /// <summary>
        /// Sends the source access right change report.
        /// </summary>
        /// <param name="sourceAccessRightsChangeReportRequest">The source access rights change report request.</param>
        void SendSourceAccessRightChangeReport(SourceAccessRightsChangeReportRequest sourceAccessRightsChangeReportRequest);

        #endregion
    }
}
