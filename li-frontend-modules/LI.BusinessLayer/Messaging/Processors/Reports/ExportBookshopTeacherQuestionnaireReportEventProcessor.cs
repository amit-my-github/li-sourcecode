using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Report.AcademicBookshop;
using LI.Model.BusinessModel.Reports.AcademicBookshop;

namespace LI.BusinessLayer.Messaging.Processors.Reports
{
    /// <summary>
    /// Export bookshop teacher questionnaire report event processor class
    /// </summary>
    public class ExportBookshopTeacherQuestionnaireReportEventProcessor : BusinessBase, IProcessor<ExportBookshopTeacherQuestionnaireReportEvent>
    {
        #region Member variables

        /// <summary>
        /// The bookshop report sender
        /// </summary>
        private readonly IBookshopReportSender _bookshopReportSender;

        #endregion

        #region Consturctor

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportBookshopTeacherQuestionnaireReportEventProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="bookshopReportSender">The bookshop report sender.</param>
        public ExportBookshopTeacherQuestionnaireReportEventProcessor(string subSiteCode, IBookshopReportSender bookshopReportSender)
        {
            _bookshopReportSender = bookshopReportSender;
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
            _bookshopReportSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _bookshopReportSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the specified event data.
        /// </summary>
        /// <param name="eventData">The event data.</param>
        public void Process(ExportBookshopTeacherQuestionnaireReportEvent eventData)
        {
            if (eventData != null)
            {
                var request = AutoMapper.Mapper.Map<ExportBookshopTeacherQuestionnaireReportEvent, BookshopReportRequest>(eventData);
                _bookshopReportSender.SendTeacherQuestionnaireReport(request);
            }
        }

        #endregion
    }
}
