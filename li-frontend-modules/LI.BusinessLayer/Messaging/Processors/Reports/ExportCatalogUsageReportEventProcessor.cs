using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Report.CatalogUsage;
using LI.Model.BusinessModel.Reports.CatalogUsage;

namespace LI.BusinessLayer.Messaging.Processors.Reports
{
    /// <summary>
    /// Export catalog usage report event processor class
    /// </summary>
    public class ExportCatalogUsageReportEventProcessor : BusinessBase, IProcessor<ExportCatalogUsageReportEvent>
    {

        #region Member variables

        /// <summary>
        /// The catalog usage report sender
        /// </summary>
        private readonly ICatalogUsageReportSender _catalogUsageReportSender;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportCatalogUsageReportEventProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="catalogUsageReportSender">The catalog usage report sender.</param>
        public ExportCatalogUsageReportEventProcessor(string subSiteCode, ICatalogUsageReportSender catalogUsageReportSender)
        {
            _catalogUsageReportSender = catalogUsageReportSender;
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
            _catalogUsageReportSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _catalogUsageReportSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the specified event data.
        /// </summary>
        /// <param name="eventData">The event data.</param>
        public void Process(ExportCatalogUsageReportEvent eventData)
        {
            if (eventData != null)
            {
                var request = AutoMapper.Mapper.Map<ExportCatalogUsageReportEvent, CatalogUsageReportRequest>(eventData);
                _catalogUsageReportSender.SendCatalogUsageReport(request);
            }
        }

        #endregion
    }
}
