using AutoMapper;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Report.ApplicationUsage;
using LI.Model.BusinessModel.Reports;

namespace LI.BusinessLayer.Messaging.Processors.Reports
{
    /// <summary>
    /// Export classic application usage report event processor
    /// </summary>
    public class ExportClassicApplicationUsageReportEventProcessor: BusinessBase, IProcessor<ExportClassicApplicationUsageReportEvent>
    {
        #region Member variables

        /// <summary>
        /// The application usage report export
        /// </summary>
        private readonly IApplicationUsageReportExport _applicationUsageReportExport;

        #endregion

        #region Constructors & Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportClassicApplicationUsageReportEventProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="applicationUsageReportExport">The application usage report export.</param>
        public ExportClassicApplicationUsageReportEventProcessor(string subSiteCode, IApplicationUsageReportExport applicationUsageReportExport)
        {
            _applicationUsageReportExport = applicationUsageReportExport;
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
            _applicationUsageReportExport.SubSiteCode = SubSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _applicationUsageReportExport.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the specified event data.
        /// </summary>
        /// <param name="eventData">The event data.</param>
        public void Process(ExportClassicApplicationUsageReportEvent eventData)
        {
            if (eventData != null)
            {
                var request = Mapper.Map<ExportClassicApplicationUsageReportEvent, ApplicationUsageReportRequest>(eventData);
                _applicationUsageReportExport.Send(request);
            }
        }

        #endregion
    }
}
