using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Report.UserSatisfactionScore;
using LI.Model.BusinessModel.Reports.UserSatisfactionScore;

namespace LI.BusinessLayer.Messaging.Processors.Reports
{
    /// <summary>
    /// Export user satisfaction score report event processor class
    /// </summary>
    public class ExportUserSatisfactionScoreReportEventProcessor : BusinessBase, IProcessor<ExportUserSatisfactionScoreReportEvent>
    {
        #region Member variables

        /// <summary>
        /// The user satisfaction score report sender
        /// </summary>
        private readonly IUserSatisfactionScoreReportSender _userSatisfactionScoreReportSender;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportUserSatisfactionScoreReportEventProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="userSatisfactionScoreReportSender">The user satisfaction score report sender.</param>
        public ExportUserSatisfactionScoreReportEventProcessor(string subSiteCode, IUserSatisfactionScoreReportSender userSatisfactionScoreReportSender)
        {
            _userSatisfactionScoreReportSender= userSatisfactionScoreReportSender;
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
            _userSatisfactionScoreReportSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _userSatisfactionScoreReportSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the specified event data.
        /// </summary>
        /// <param name="eventData">The event data.</param>
        public void Process(ExportUserSatisfactionScoreReportEvent eventData)
        {
            if (eventData != null)
            {
                var request = AutoMapper.Mapper.Map<ExportUserSatisfactionScoreReportEvent, UserSatisfactionScoreReportRequest>(eventData);
                _userSatisfactionScoreReportSender.Send(request);
            }
        }

        #endregion
    }
}
