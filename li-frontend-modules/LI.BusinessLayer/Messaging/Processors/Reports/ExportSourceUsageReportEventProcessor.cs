using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Report.SourceUsage;

namespace LI.BusinessLayer.Messaging.Processors.Reports
{
    /// <summary>
    /// Export source usage report event processor 
    /// </summary>
    public class ExportSourceUsageReportEventProcessor : BusinessBase, IProcessor<ExportSourceUsageReportEvent>
    {
        #region Member variables

        /// <summary>
        /// The source usage report export
        /// </summary>
        private readonly ISourceUsageReportSender _sourceUsageReportSender;

        #endregion

        #region Consturctor

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportSourceUsageReportEventProcessor"/> class.
        /// </summary>
        public ExportSourceUsageReportEventProcessor(string subSiteCode, ISourceUsageReportSender sourceUsageReportSender)
        {
            _sourceUsageReportSender = sourceUsageReportSender;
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
            _sourceUsageReportSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _sourceUsageReportSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the specified event data.
        /// </summary>
        /// <param name="eventData">The event data.</param>
        public void Process(ExportSourceUsageReportEvent eventData)
        {
            if (eventData != null)
            {
                var request = AutoMapper.Mapper.Map<ExportSourceUsageReportEvent, Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>(eventData);
                _sourceUsageReportSender.Send(request);
            }
        }

        #endregion
    }
}
