using AutoMapper;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Report.AutoComplete;
using LI.Core.Common.Constants.Report;
using LI.Model.BusinessModel.Reports.AutoComplete;

namespace LI.BusinessLayer.Messaging.Processors.Reports
{
    /// <summary>
    /// Export automatic complete report event processor class
    /// </summary>
    public class ExportAutoCompleteReportEventProcessor : BusinessBase, IProcessor<ExportAutoCompleteReportEvent>
    {
        #region Member variables

        /// <summary>
        /// The automatic complete report sender
        /// </summary>
        private readonly IAutoCompleteReportSender _autoCompleteReportSender;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportAutoCompleteReportEventProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="autoCompleteReportSender">The automatic complete report sender.</param>
        public ExportAutoCompleteReportEventProcessor(string subSiteCode, IAutoCompleteReportSender autoCompleteReportSender)
        {
            _autoCompleteReportSender = autoCompleteReportSender;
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
            _autoCompleteReportSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _autoCompleteReportSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the specified event data.
        /// </summary>
        /// <param name="eventData">The event data.</param>
        public void Process(ExportAutoCompleteReportEvent eventData)
        {
            if (eventData != null)
            {
                var request = Mapper.Map<ExportAutoCompleteReportEvent, AutoCompleteReportRequest>(eventData);
                switch (eventData.ReportName)
                {
                    case AutoCompleteReportType.TotalClicks:
                        _autoCompleteReportSender.SendTotalClicksReport(request);
                        break;
                    case AutoCompleteReportType.PositionClickedHistogram:
                        _autoCompleteReportSender.SendPositionClickedHistogramReport(request);
                        break;
                    case AutoCompleteReportType.UniqueUsers:
                        _autoCompleteReportSender.SendUniqueUsersReport(request);
                        break;
                    case AutoCompleteReportType.TotalKeystrokesSaved:
                        _autoCompleteReportSender.SendTotalKeystrokesSavedReport(request);
                        break;
                }
            }
        }

        #endregion
    }
}
