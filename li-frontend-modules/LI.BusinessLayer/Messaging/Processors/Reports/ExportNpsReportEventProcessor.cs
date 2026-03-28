using AutoMapper;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Report.Nps;
using LI.Core.Common.Constants.Report;
using LI.Model.BusinessModel.Reports.Nps;

namespace LI.BusinessLayer.Messaging.Processors.Reports
{
    /// <summary>
    /// Export NPS report event processor class
    /// </summary>
    public class ExportNpsReportEventProcessor : BusinessBase, IProcessor<ExportNpsReportEvent>
    {
        #region Member variables

        /// <summary>
        /// The nps report sender
        /// </summary>
        private readonly INpsReportSender _npsReportSender;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportNpsReportEventProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="npsReportSender">The NPS report sender.</param>
        public ExportNpsReportEventProcessor(string subSiteCode, INpsReportSender npsReportSender)
        {
            _npsReportSender = npsReportSender;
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
            _npsReportSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _npsReportSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the specified event data.
        /// </summary>
        /// <param name="eventData">The event data.</param>
        public void Process(ExportNpsReportEvent eventData)
        {
            if (eventData != null)
            {
                var request = Mapper.Map<ExportNpsReportEvent, NpsReportRequest>(eventData);
                switch (eventData.ReportName)
                {
                    case NpsReportType.NpsScore:
                        _npsReportSender.SendNpsScoreReport(request);
                        break;
                    case NpsReportType.NpsMonthlyData:
                        _npsReportSender.SendNpsMonthlyDataReport(request);
                        break;
                    case NpsReportType.NpsDrivers:
                        _npsReportSender.SendNpsDriversReport(request);
                        break;
                    case NpsReportType.NpsUsageType:
                        _npsReportSender.SendNpsUsageTypeReport(request);
                        break;
                    case NpsReportType.NpsResponses:
                        _npsReportSender.SendNpsResponsesReport(request);
                        break;
                }                
            }
        }

        #endregion
    }
}
