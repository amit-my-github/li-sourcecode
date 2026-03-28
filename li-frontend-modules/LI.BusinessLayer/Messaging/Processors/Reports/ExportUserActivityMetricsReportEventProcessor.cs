using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Report.Users;

namespace LI.BusinessLayer.Messaging.Processors.Reports
{
    /// <summary>
    /// Export user activity metrics report event processor class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    public class ExportUserActivityMetricsReportEventProcessor : BusinessBase, IProcessor<ExportUserActivityMetricsReportEvent>
    {
        #region Member variables

        /// <summary>
        /// The users report sender
        /// </summary>
        private readonly IUsersReportSender _usersReportSender;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportUserActivityMetricsReportEventProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="usersReportSender">The users report sender.</param>
        public ExportUserActivityMetricsReportEventProcessor(string subSiteCode, IUsersReportSender usersReportSender)
        {
            _usersReportSender = usersReportSender;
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
            _usersReportSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _usersReportSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the specified event data.
        /// </summary>
        /// <param name="eventData">The event data.</param>
        public void Process(ExportUserActivityMetricsReportEvent eventData)
        {
            if (eventData != null)
            {
                if (!eventData.IsScheduledReportRequest)
                {
                    _usersReportSender.SendUserActivityMetricsReport(eventData.ReportRequestedBy);
                }
                else
                {
                    var request = AutoMapper.Mapper.Map<ExportUserActivityMetricsReportEvent, Model.BusinessModel.Reports.Users.UserActivityReportRequest>(eventData);
                    _usersReportSender.SendUserActivityMetricsScheduledReportRequest(request);
                }
            }
        }

        #endregion
    }
}
