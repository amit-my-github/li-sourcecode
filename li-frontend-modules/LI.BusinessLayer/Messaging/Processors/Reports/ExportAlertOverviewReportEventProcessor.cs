using AutoMapper;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Report.Awareness;
using LI.Model.BusinessModel.Reports.Alert;

namespace LI.BusinessLayer.Messaging.Processors.Reports
{
    /// <summary>
    /// Export alert overview report event processor class
    /// </summary>
    public class ExportAlertOverviewReportEventProcessor : BusinessBase, IProcessor<ExportAlertOverviewReportEvent>
    {
        #region Member variables

        /// <summary>
        /// The alert report sender
        /// </summary>
        private readonly IAlertReportSender _alertReportSender;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportAlertOverviewReportEventProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="alertReportSender">The alert report sender.</param>
        public ExportAlertOverviewReportEventProcessor(string subSiteCode, IAlertReportSender alertReportSender)
        {
            _alertReportSender = alertReportSender;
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
            _alertReportSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _alertReportSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the specified event data.
        /// </summary>
        /// <param name="eventData">The event data.</param>
        public void Process(ExportAlertOverviewReportEvent eventData)
        {
            if (eventData != null)
            {
                var request = Mapper.Map<ExportAlertOverviewReportEvent, ReportRequest>(eventData);
                _alertReportSender.SendAlertOverviewReport(request);
            }
        }

        #endregion
    }
}
