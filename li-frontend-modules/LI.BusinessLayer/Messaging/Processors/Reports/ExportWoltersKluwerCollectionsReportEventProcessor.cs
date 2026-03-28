using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Report.WoltersKluwerCollections;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;

namespace LI.BusinessLayer.Messaging.Processors.Reports
{
    /// <summary>
    /// Export wolters kluwer collections report event processor class
    /// </summary>
    public class ExportWoltersKluwerCollectionsReportEventProcessor : BusinessBase, IProcessor<ExportWoltersKluwerCollectionsReportEvent>
    {
        #region Member variables

        /// <summary>
        /// The wolters kluwer collections report sender
        /// </summary>
        private readonly IWoltersKluwerCollectionsReportSender _woltersKluwerCollectionsReportSender;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportWoltersKluwerCollectionsReportEventProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="woltersKluwerCollectionsReportSender">The wolters kluwer collections report sender.</param>
        public ExportWoltersKluwerCollectionsReportEventProcessor(string subSiteCode, IWoltersKluwerCollectionsReportSender woltersKluwerCollectionsReportSender)
        {
            _woltersKluwerCollectionsReportSender = woltersKluwerCollectionsReportSender;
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
            _woltersKluwerCollectionsReportSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _woltersKluwerCollectionsReportSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the specified event data.
        /// </summary>
        /// <param name="eventData">The event data.</param>
        public void Process(ExportWoltersKluwerCollectionsReportEvent eventData)
        {
            if (eventData != null)
            {
                var request = AutoMapper.Mapper.Map<ExportWoltersKluwerCollectionsReportEvent, WoltersKluwerCollectionsReportRequest>(eventData);
                _woltersKluwerCollectionsReportSender.Send(request);
            }
        }

        #endregion
    }
}
