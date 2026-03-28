using NewSourceUsageReportRequest = LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest;

namespace LI.BusinessLayer.Report.SourceUsage
{
    /// <summary>
    /// Source usage report sender interface
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ISourceUsageReportSender : IBusinessBase
    {
        #region Methods
        
        /// <summary>
        /// Sends the chart data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        void SendChartData(NewSourceUsageReportRequest sourceUsageReportRequest);

        /// <summary>
        /// Sends the specified source usage report request.
        /// </summary>
        /// <param name="request">The request.</param>
        void Send(NewSourceUsageReportRequest request);

        #endregion
    }
}
