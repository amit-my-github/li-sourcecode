using AutoMapper;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Report.Users;
using LI.Model.BusinessModel.Reports.Users;

namespace LI.BusinessLayer.Messaging.Processors.Reports
{
    /// <summary>
    /// Export users report event processor class
    /// </summary>
    public class ExportUsersReportEventProcessor : BusinessBase, IProcessor<ExportUsersReportEvent>
    {
        #region Member variables

        /// <summary>
        /// The users report sender
        /// </summary>
        private readonly IUsersReportSender _usersReportSender;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportUsersReportEventProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="usersReportSender">The users report sender.</param>
        public ExportUsersReportEventProcessor(string subSiteCode, IUsersReportSender usersReportSender)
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
        public void Process(ExportUsersReportEvent eventData)
        {
            if (eventData != null)
            {
                var request = Mapper.Map<ExportUsersReportEvent, UsersReportRequest>(eventData);
                _usersReportSender.Send(request);
            }
        }

        #endregion
    }
}
