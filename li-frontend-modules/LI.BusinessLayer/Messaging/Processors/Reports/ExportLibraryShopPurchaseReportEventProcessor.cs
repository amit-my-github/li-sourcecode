using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Report.Library;
using LI.Model.BusinessModel.Reports.Library;

namespace LI.BusinessLayer.Messaging.Processors.Reports
{
    /// <summary>
    /// Export library shop purchase report event processor class
    /// </summary>
    public class ExportLibraryShopPurchaseReportEventProcessor : BusinessBase, IProcessor<ExportLibraryShopPurchaseReportEvent>
    {
        #region Member variables

        /// <summary>
        /// The library report sender
        /// </summary>
        private readonly ILibraryReportSender _libraryReportSender;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportLibraryShopPurchaseReportEventProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="libraryReportSender">The library report sender.</param>
        public ExportLibraryShopPurchaseReportEventProcessor(string subSiteCode, ILibraryReportSender libraryReportSender)
        {
            _libraryReportSender = libraryReportSender;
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
            _libraryReportSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _libraryReportSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the specified event data.
        /// </summary>
        /// <param name="eventData">The event data.</param>
        public void Process(ExportLibraryShopPurchaseReportEvent eventData)
        {
            if (eventData != null)
            {
                var request = AutoMapper.Mapper.Map<ExportLibraryShopPurchaseReportEvent, LibraryShopPurchaseReportRequest>(eventData);
                _libraryReportSender.SendShopPurchaseReport(request);
            }
        }

        #endregion
    }
}
