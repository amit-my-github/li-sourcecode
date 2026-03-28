using AutoMapper;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Report.Dossier;
using LI.Model.BusinessModel.Reports.Dossier;

namespace LI.BusinessLayer.Messaging.Processors.Reports
{
    /// <summary>
    /// Export dossier overview report event processor class
    /// </summary>
    public class ExportDossierOverviewReportEventProcessor : BusinessBase, IProcessor<ExportDossierOverviewReportEvent>
    {
        #region Member variables

        /// <summary>
        /// The dossier report sender
        /// </summary>
        private readonly IDossierReportSender _dossierReportSender;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportDossierOverviewReportEventProcessor" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierReportSender">The dossier report sender.</param>
        public ExportDossierOverviewReportEventProcessor(string subSiteCode, IDossierReportSender dossierReportSender)
        {
            _dossierReportSender = dossierReportSender;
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
            _dossierReportSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierReportSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the specified event data.
        /// </summary>
        /// <param name="eventData">The event data.</param>
        public void Process(ExportDossierOverviewReportEvent eventData)
        {
            if (eventData != null)
            {
                var request = Mapper.Map<ExportDossierOverviewReportEvent, ReportRequest>(eventData);
                _dossierReportSender.SendDossierOverviewReport(request);
            }
        }

        #endregion
    }
}
