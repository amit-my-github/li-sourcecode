using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Report.ProductOverview;
using LI.Model.BusinessModel.Reports.ProductOverview;

namespace LI.BusinessLayer.Messaging.Processors.Reports
{
    /// <summary>
    /// Export product overview report event processor.
    /// </summary>
    public class ExportProductOverviewReportEventProcessor : BusinessBase, IProcessor<ExportProductOverviewReportEvent>
    {
        #region Member variables

        /// <summary>
        /// The product overview report sender
        /// </summary>
        private readonly IProductOverviewReportSender _productOverviewReportSender;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportProductOverviewReportEventProcessor" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="productOverviewReportSender">The product overview report sender.</param>
        public ExportProductOverviewReportEventProcessor(string subSiteCode, IProductOverviewReportSender productOverviewReportSender)
        {
            _productOverviewReportSender = productOverviewReportSender;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _productOverviewReportSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _productOverviewReportSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the specified event data.
        /// </summary>
        /// <param name="eventData">The event data.</param>
        public void Process(ExportProductOverviewReportEvent eventData)
        {
            if (eventData != null)
            {
                var request = AutoMapper.Mapper.Map<ExportProductOverviewReportEvent, ProductOverviewReportRequest>(eventData);
                _productOverviewReportSender.Send(request);
            }
        }

        #endregion
    }
}
