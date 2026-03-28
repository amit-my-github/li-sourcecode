using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Report.SourceUsage;
using LI.Model.BusinessModel.Reports;

namespace LI.BusinessLayer.Messaging.Processors.Reports
{
    /// <summary>
    /// Export classic source usage report event processor 
    /// </summary>
    public class ExportClassicSourceUsageReportEventProcessor : BusinessBase, IProcessor<ExportClassicSourceUsageReportEvent>
    {
        #region Member variables

        /// <summary>
        /// The source usage report export
        /// </summary>
        private readonly ISourceUsageReportExport _sourceUsageReportExport;

        #endregion

        #region Consturctor

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportClassicSourceUsageReportEventProcessor"/> class.
        /// </summary>
        public ExportClassicSourceUsageReportEventProcessor(string subSiteCode, ISourceUsageReportExport sourceUsageReportExport)
        {
            _sourceUsageReportExport = sourceUsageReportExport;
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
            _sourceUsageReportExport.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _sourceUsageReportExport.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the specified event data.
        /// </summary>
        /// <param name="eventData">The event data.</param>
        public void Process(ExportClassicSourceUsageReportEvent eventData)
        {
            if (eventData != null)
            {
                var request = AutoMapper.Mapper.Map<ExportClassicSourceUsageReportEvent, SourceUsageReportRequest>(eventData);
                _sourceUsageReportExport.Send(request);
            }
        }

        #endregion
    }
}
