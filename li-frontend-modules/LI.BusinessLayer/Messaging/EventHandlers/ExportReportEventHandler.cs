using LI.BusinessLayer.Messaging.Core;
using LI.BusinessLayer.Messaging.Models;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors;
using LI.Core.Extensions;
using LI.Logging.Log4NetLogger;
using Newtonsoft.Json;
using static System.FormattableString;

namespace LI.BusinessLayer.Messaging.EventHandlers
{
    /// <summary>
    /// Export report event handler class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IEventHandler" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1711:IdentifiersShouldNotHaveIncorrectSuffix")]
    public class ExportReportEventHandler : BusinessBase, IEventHandler
    {
        #region Member variables

        /// <summary>
        /// The export search report event processor
        /// </summary>
        private readonly IProcessor<ExportSearchReportEvent> _exportSearchReportEventProcessor;

        /// <summary>
        /// The export classic application usage report event processor
        /// </summary>
        private readonly IProcessor<ExportClassicApplicationUsageReportEvent> _exportClassicApplicationUsageReportEventProcessor;

        /// <summary>
        /// The export classic source usage report event processor
        /// </summary>
        private readonly IProcessor<ExportClassicSourceUsageReportEvent> _exportClassicSourceUsageReportEventProcessor;

        /// <summary>
        /// The export export source usage report event processor/
        /// </summary>
        private readonly IProcessor<ExportSourceUsageReportEvent> _exportSourceUsageReportEventProcessor;

        /// <summary>
        /// The export bookshop transaction report event processor
        /// </summary>
        private readonly IProcessor<ExportBookshopTransactionReportEvent> _exportBookshopTransactionReportEventProcessor;

        /// <summary>
        /// The export bookshop report event processor
        /// </summary>
        private readonly IProcessor<ExportBookshopReportEvent> _exportBookshopReportEventProcessor;

        /// <summary>
        /// The export product overview report event processor
        /// </summary>
        private readonly IProcessor<ExportProductOverviewReportEvent> _exportProductOverviewReportEventProcessor;

        /// <summary>
        /// The export library book total usage report event processor
        /// </summary>
        private readonly IProcessor<ExportLibraryBookTotalUsageReportEvent> _exportLibraryBookTotalUsageReportEventProcessor;

        /// <summary>
        /// The export users report event processor
        /// </summary>
        private readonly IProcessor<ExportUsersReportEvent> _exportUsersReportEventProcessor;

        /// <summary>
        /// The export NPS report event processor
        /// </summary>
        private readonly IProcessor<ExportNpsReportEvent> _exportNpsReportEventProcessor;

        /// <summary>
        /// The export wolters kluwer collections event processor
        /// </summary>
        private readonly IProcessor<ExportWoltersKluwerCollectionsReportEvent> _exportWoltersKluwerCollectionsEventProcessor;

        /// <summary>
        /// The export automatic complete report event processor
        /// </summary>
        private readonly IProcessor<ExportAutoCompleteReportEvent> _exportAutoCompleteReportEventProcessor;

        /// <summary>
        /// The export library book sales statistics report event processor
        /// </summary>
        private readonly IProcessor<ExportLibraryBookSalesStatisticsReportEvent> _exportLibraryBookSalesStatisticsReportEventProcessor;

        /// <summary>
        /// The export catalog usage report event processor
        /// </summary>
        private readonly IProcessor<ExportCatalogUsageReportEvent> _exportCatalogUsageReportEventProcessor;

        /// <summary>
        /// The export library shop purchase report event processor
        /// </summary>
        private readonly IProcessor<ExportLibraryShopPurchaseReportEvent> _exportLibraryShopPurchaseReportEventProcessor;

        /// <summary>
        /// The export bookshop teacher questionnaire report event processor
        /// </summary>
        private readonly IProcessor<ExportBookshopTeacherQuestionnaireReportEvent> _exportBookshopTeacherQuestionnaireReportEventProcessor;

        /// <summary>
        /// The export user satisfaction score report event processor
        /// </summary>
        private readonly IProcessor<ExportUserSatisfactionScoreReportEvent> _exportUserSatisfactionScoreReportEventProcessor;

        /// <summary>
        /// The export source access rights change report event processor
        /// </summary>
        private readonly IProcessor<ExportSourceAccessRightsChangeReportEvent> _exportSourceAccessRightsChangeReportEventProcessor;

        /// <summary>
        /// The export alert overview report event processor
        /// </summary>
        private readonly IProcessor<ExportAlertOverviewReportEvent> _exportAlertOverviewReportEventProcessor;

        /// <summary>
        /// The export dossier overview report event processor
        /// </summary>
        private readonly IProcessor<ExportDossierOverviewReportEvent> _exportDossierOverviewReportEventProcessor;

        /// <summary>
        /// The export user activity metrics report event processor
        /// </summary>
        private readonly IProcessor<ExportUserActivityMetricsReportEvent> _exportUserActivityMetricsReportEventProcessor;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportReportEventHandler" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="exportSearchReportEventProcessor">The export search report event processor.</param>
        /// <param name="exportClassicApplicationUsageReportEventProcessor">The export classic application usage report event processor.</param>
        /// <param name="exportClassicSourceUsageReportEventProcessor">The export classic source usage report event processor.</param>
        /// <param name="exportSourceUsageReportEventProcessor">The export source usage report event processor.</param>
        /// <param name="exportBookshopTransactionReportEventProcessor">The export bookshop transaction report event processor.</param>
        /// <param name="exportBookshopReportEventProcessor">The export bookshop report event processor.</param>
        /// <param name="exportProductOverviewReportEventProcessor">The export product overview report event processor.</param>
        /// <param name="exportLibraryBookTotalUsageReportEventProcessor">The export library book total usage report event processor.</param>
        /// <param name="exportUsersReportEventProcessor">The export users report event processor.</param>
        /// <param name="exportNpsReportEventProcessor">The export NPS report event processor.</param>
        /// <param name="exportWoltersKluwerCollectionsReportEventProcessor">The export wolters kluwer collections report event processor.</param>
        /// <param name="exportAutoCompleteReportEventProcessor">The export automatic complete report event processor.</param>
        /// <param name="exportLibraryBookSalesStatisticsReportEventProcessor">The export library book sales statistics report event processor.</param>
        /// <param name="exportCatalogUsageReportEventProcessor">The export catalog usage report event processor.</param>
        /// <param name="exportLibraryShopPurchaseReportEventProcessor">The export library shop purchase report event processor.</param>
        /// <param name="exportBookshopTeacherQuestionnaireReportEventProcessor">The export bookshop teacher questionnaire report event processor.</param>
        /// <param name="exportUserSatisfactionScoreReportEventProcessor">The export user satisfaction score report event processor.</param>
        /// <param name="exportSourceAccessRightsChangeReportEventProcessor">The export source access rights change report event processor.</param>
        /// <param name="exportAlertOverviewReportEventProcessor">The export alert overview report event processor.</param>
        /// <param name="exportDossierOverviewReportEventProcessor">The export dossier overview report event processor.</param>
        /// <param name="exportUserActivityMetricsReportEventProcessor">The export user activity metrics report event processor.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "<Pending>")]
        public ExportReportEventHandler(string subSiteCode, IProcessor<ExportSearchReportEvent> exportSearchReportEventProcessor, IProcessor<ExportClassicApplicationUsageReportEvent> exportClassicApplicationUsageReportEventProcessor, IProcessor<ExportClassicSourceUsageReportEvent> exportClassicSourceUsageReportEventProcessor,
            IProcessor<ExportSourceUsageReportEvent> exportSourceUsageReportEventProcessor, IProcessor<ExportBookshopTransactionReportEvent> exportBookshopTransactionReportEventProcessor, IProcessor<ExportBookshopReportEvent> exportBookshopReportEventProcessor, IProcessor<ExportProductOverviewReportEvent> exportProductOverviewReportEventProcessor, IProcessor<ExportLibraryBookTotalUsageReportEvent> exportLibraryBookTotalUsageReportEventProcessor, IProcessor<ExportUsersReportEvent> exportUsersReportEventProcessor, IProcessor<ExportNpsReportEvent> exportNpsReportEventProcessor, IProcessor<ExportWoltersKluwerCollectionsReportEvent> exportWoltersKluwerCollectionsReportEventProcessor
            , IProcessor<ExportAutoCompleteReportEvent> exportAutoCompleteReportEventProcessor, IProcessor<ExportLibraryBookSalesStatisticsReportEvent> exportLibraryBookSalesStatisticsReportEventProcessor, IProcessor<ExportCatalogUsageReportEvent> exportCatalogUsageReportEventProcessor
            , IProcessor<ExportLibraryShopPurchaseReportEvent> exportLibraryShopPurchaseReportEventProcessor, IProcessor<ExportBookshopTeacherQuestionnaireReportEvent> exportBookshopTeacherQuestionnaireReportEventProcessor, IProcessor<ExportUserSatisfactionScoreReportEvent> exportUserSatisfactionScoreReportEventProcessor
            , IProcessor<ExportSourceAccessRightsChangeReportEvent> exportSourceAccessRightsChangeReportEventProcessor, IProcessor<ExportAlertOverviewReportEvent> exportAlertOverviewReportEventProcessor, IProcessor<ExportDossierOverviewReportEvent> exportDossierOverviewReportEventProcessor, IProcessor<ExportUserActivityMetricsReportEvent> exportUserActivityMetricsReportEventProcessor)
        {
            _exportSearchReportEventProcessor = exportSearchReportEventProcessor;
            _exportClassicApplicationUsageReportEventProcessor = exportClassicApplicationUsageReportEventProcessor;
            _exportClassicSourceUsageReportEventProcessor = exportClassicSourceUsageReportEventProcessor;
            _exportSourceUsageReportEventProcessor = exportSourceUsageReportEventProcessor;
            _exportBookshopTransactionReportEventProcessor = exportBookshopTransactionReportEventProcessor;
            _exportBookshopReportEventProcessor = exportBookshopReportEventProcessor;
            _exportProductOverviewReportEventProcessor = exportProductOverviewReportEventProcessor;
            _exportLibraryBookSalesStatisticsReportEventProcessor = exportLibraryBookSalesStatisticsReportEventProcessor;
            _exportLibraryBookTotalUsageReportEventProcessor = exportLibraryBookTotalUsageReportEventProcessor;
            _exportUsersReportEventProcessor = exportUsersReportEventProcessor;
            _exportNpsReportEventProcessor = exportNpsReportEventProcessor;
            _exportWoltersKluwerCollectionsEventProcessor = exportWoltersKluwerCollectionsReportEventProcessor;
            _exportAutoCompleteReportEventProcessor = exportAutoCompleteReportEventProcessor;
            _exportCatalogUsageReportEventProcessor = exportCatalogUsageReportEventProcessor;
            _exportLibraryShopPurchaseReportEventProcessor = exportLibraryShopPurchaseReportEventProcessor;
            _exportBookshopTeacherQuestionnaireReportEventProcessor = exportBookshopTeacherQuestionnaireReportEventProcessor;
            _exportUserSatisfactionScoreReportEventProcessor = exportUserSatisfactionScoreReportEventProcessor;
            _exportSourceAccessRightsChangeReportEventProcessor = exportSourceAccessRightsChangeReportEventProcessor;
            _exportAlertOverviewReportEventProcessor = exportAlertOverviewReportEventProcessor;
            _exportDossierOverviewReportEventProcessor = exportDossierOverviewReportEventProcessor;
            _exportUserActivityMetricsReportEventProcessor = exportUserActivityMetricsReportEventProcessor;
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
            _exportSearchReportEventProcessor.SubSiteCode = subSiteCode;
            _exportClassicApplicationUsageReportEventProcessor.SubSiteCode = subSiteCode;
            _exportClassicSourceUsageReportEventProcessor.SubSiteCode = subSiteCode;
            _exportBookshopTransactionReportEventProcessor.SubSiteCode = subSiteCode;
            _exportBookshopReportEventProcessor.SubSiteCode = subSiteCode;
            _exportProductOverviewReportEventProcessor.SubSiteCode = subSiteCode;
            _exportLibraryBookSalesStatisticsReportEventProcessor.SubSiteCode = subSiteCode;
            _exportLibraryBookTotalUsageReportEventProcessor.SubSiteCode = subSiteCode;
            _exportUsersReportEventProcessor.SubSiteCode = subSiteCode;
            _exportNpsReportEventProcessor.SubSiteCode = subSiteCode;
            _exportWoltersKluwerCollectionsEventProcessor.SubSiteCode = subSiteCode;
            _exportAutoCompleteReportEventProcessor.SubSiteCode = subSiteCode;
            _exportCatalogUsageReportEventProcessor.SubSiteCode = subSiteCode;
            _exportLibraryShopPurchaseReportEventProcessor.SubSiteCode = subSiteCode;
            _exportSourceAccessRightsChangeReportEventProcessor.SubSiteCode = subSiteCode;
            _exportAlertOverviewReportEventProcessor.SubSiteCode = subSiteCode;
            _exportDossierOverviewReportEventProcessor.SubSiteCode = subSiteCode;
            _exportUserActivityMetricsReportEventProcessor.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _exportSearchReportEventProcessor.UiCultureCode = uiCultureCode;
            _exportClassicApplicationUsageReportEventProcessor.UiCultureCode = uiCultureCode;
            _exportClassicSourceUsageReportEventProcessor.UiCultureCode = uiCultureCode;
            _exportBookshopTransactionReportEventProcessor.UiCultureCode = uiCultureCode;
            _exportBookshopReportEventProcessor.UiCultureCode = uiCultureCode;
            _exportProductOverviewReportEventProcessor.UiCultureCode = uiCultureCode;
            _exportLibraryBookSalesStatisticsReportEventProcessor.UiCultureCode = uiCultureCode;
            _exportLibraryBookTotalUsageReportEventProcessor.UiCultureCode = uiCultureCode;
            _exportUsersReportEventProcessor.UiCultureCode = uiCultureCode;
            _exportNpsReportEventProcessor.UiCultureCode = uiCultureCode;
            _exportWoltersKluwerCollectionsEventProcessor.UiCultureCode = uiCultureCode;
            _exportAutoCompleteReportEventProcessor.UiCultureCode = uiCultureCode;
            _exportCatalogUsageReportEventProcessor.UiCultureCode = UiCultureCode;
            _exportLibraryShopPurchaseReportEventProcessor.UiCultureCode = uiCultureCode;
            _exportSourceAccessRightsChangeReportEventProcessor.UiCultureCode = uiCultureCode;
            _exportAlertOverviewReportEventProcessor.UiCultureCode = uiCultureCode;
            _exportDossierOverviewReportEventProcessor.UiCultureCode = uiCultureCode;
            _exportUserActivityMetricsReportEventProcessor.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Handles the specified event.
        /// </summary>
        /// <param name="request">The request.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        public void Handle(ExportReportRequest request)
        {
            if (request != null && !string.IsNullOrWhiteSpace(request.Message))
            {
                var reportName = request.IsScheduledReportRequest ? request.ReportCode : ExportReportRoutingKey.GetName(request.RoutingKey);
                if (!string.IsNullOrWhiteSpace(reportName))
                {
                    switch (reportName)
                    {
                        case ExportReportName.SearchReport:
                            HandleExportSearchReportEvent(request);
                            break;
                        case ExportReportName.ClassicApplicationUsageReport:
                            HandleExportClassicApplicationUsageReportEvent(request.Message);
                            break;
                        case ExportReportName.ClassicSourceUsageReport:
                            HandleExportClassicSourceUsageReportEvent(request.Message);
                            break;
                        case ExportReportName.SourceUsageReport:
                            HandleExportSourceUsageReportEvent(request);
                            break;
                        case ExportReportName.BookshopTransactionReport:
                            HandleExportBookshopTransactionReportEvent(request);
                            break;
                        case ExportReportName.BookshopReport:
                            HandleExportBookshopReportEvent(request);
                            break;
                        case ExportReportName.ProductOverviewReport:
                            HandleExportProductOverviewReportEvent(request);
                            break;
                        case ExportReportName.LibraryBookTotalUsageReport:
                            HandleExportLibraryBookReportEvent(request.Message);
                            break;
                        case ExportReportName.LibraryBookSalesStatisticsReport:
                            HandleExportLibraryBookSalesStatisticsReportEvent(request.Message);
                            break;
                        case ExportReportName.UsersReport:
                            HandleExportUsersReportEvent(request.Message);
                            break;
                        case ExportReportName.NpsReport:
                            HandleExportNpsReportEvent(request);
                            break;
                        case ExportReportName.WoltersKluwerCollectionsReport:
                            HandleExportWoltersKluwerCollectionsReportEvent(request);
                            break;
                        case ExportReportName.AutoCompleteReport:
                            HandleExportAutoCompleteReportEvent(request.Message);
                            break;
                        case ExportReportName.CatalogUsageReport:
                            HandleExportCatalogUsageReportEvent(request.Message);
                            break;
                        case ExportReportName.LibraryShopPurchaseReport:
                            HandleExportLibraryShopPurchaseReportEvent(request.Message);
                            break;
                        case ExportReportName.BookshopTeacherQuestionnaireReport:
                            HandleExportBookshopTeacherQuestionnaireReportEvent(request);
                            break;
                        case ExportReportName.UserSatisfactionScoreReport:
                            HandleExportUserSatisfactionScoreReportEvent(request.Message);
                            break;
                        case ExportReportName.SourceAccessRightsChangeReport:
                            HandleExportSourceAccessRightsChangeReport(request.Message);
                            break;
                        case ExportReportName.AlertOverviewReport:
                            HandleExportAlertOverviewReportEvent(request.Message);
                            break;
                        case ExportReportName.DossierOverviewReport:
                            HandleExportDossierOverviewReportEvent(request.Message);
                            break;
                        case ExportReportName.UserActivityMetricsReport:
                            HandleExportUserActivityMetricsReportEvent(request);
                            break;
                        default:
                            ApplicationLogManager.Logger.Warn($"Unknown export report event: {reportName}");
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// Handles the export library book sales statistics report event.
        /// </summary>
        /// <param name="message">The message.</param>
        private void HandleExportLibraryBookSalesStatisticsReportEvent(string message)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportLibraryBookSalesStatisticsReportEvent>>(message);
            ApplicationLogManager.Logger.Info(Invariant($"ExportLibraryBookSalesStatisticsReportEvent - Processing is started for [Id]: {data?.Id ?? "NA"}"));
            if (data?.Data != null)
            {
                _exportLibraryBookSalesStatisticsReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportLibraryBookSalesStatisticsReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportLibraryBookSalesStatisticsReportEventProcessor.Process(data.Data);
            }
            ApplicationLogManager.Logger.Info(Invariant($"ExportLibraryBookSalesStatisticsReportEvent - Processing is completed for [Id]: {data?.Id ?? "NA"}"));
        }

        /// <summary>
        /// Handles the export NPS report event.
        /// </summary>
        /// <param name="request">The request.</param>
        private void HandleExportNpsReportEvent(ExportReportRequest request)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportNpsReportEvent>>(request.Message);
            ApplicationLogManager.Logger.Info(Invariant($"ExportNpsReportEvent - Processing is started for [Id]: {data?.Id ?? "NA"}"));
            if (data?.Data != null)
            {
                if (request.IsScheduledReportRequest)
                {
                    data.Data.IsScheduledReportRequest = true;
                    data.Data.StartDate = request.StartDate;
                    data.Data.EndDate = request.EndDate;
                    data.Data.ScheduleType = request.ScheduleType;
                    data.Data.Email.AddRange(request.Email);
                    data.Data.ScheduleName = request.ScheduleName;
                }
                _exportNpsReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportNpsReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportNpsReportEventProcessor.Process(data.Data);
            }
            ApplicationLogManager.Logger.Info(Invariant($"ExportNpsReportEvent - Processing is completed for [Id]: {data?.Id ?? "NA"}"));
        }

        /// <summary>
        /// Handles the export users report event.
        /// </summary>
        /// <param name="message">The message.</param>
        private void HandleExportUsersReportEvent(string message)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportUsersReportEvent>>(message);
            ApplicationLogManager.Logger.Info(Invariant($"ExportUsersReportEvent - Processing is started for [Id]: {data?.Id ?? "NA"}"));
            if (data?.Data != null)
            {
                _exportUsersReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportUsersReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportUsersReportEventProcessor.Process(data.Data);
            }
            ApplicationLogManager.Logger.Info(Invariant($"ExportUsersReportEvent - Processing is completed for [Id]: {data?.Id ?? "NA"}"));
        }

        /// <summary>
        /// Handles the export search report event.
        /// </summary>
        /// <param name="request">The request.</param>
        private void HandleExportSearchReportEvent(ExportReportRequest request)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportSearchReportEvent>>(request.Message);
            ApplicationLogManager.Logger.Info(Invariant($"ExportSearchReportEvent - Processing is started for [Id]: {data?.Id ?? "NA"}"));
            if (data?.Data != null)
            {
                if (request.IsScheduledReportRequest)
                {
                    data.Data.IsScheduledReportRequest = true;
                    data.Data.StartDate = request.StartDate;
                    data.Data.EndDate = request.EndDate;
                    data.Data.ScheduleType = request.ScheduleType;
                    data.Data.Email.AddRange(request.Email);
                    data.Data.ScheduleName = request.ScheduleName;
                }
                _exportSearchReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportSearchReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportSearchReportEventProcessor.Process(data.Data);
            }
            ApplicationLogManager.Logger.Info(Invariant($"ExportSearchReportEvent - Processing is completed for [Id]: {data?.Id ?? "NA"}"));
        }

        /// <summary>
        /// Handles the export classic application usage report event.
        /// </summary>
        /// <param name="message">The message.</param>
        private void HandleExportClassicApplicationUsageReportEvent(string message)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportClassicApplicationUsageReportEvent>>(message);
            ApplicationLogManager.Logger.Info(Invariant($"ExportClassicApplicationUsageReportEvent - Processing is started for [Id]: {data?.Id ?? "NA"}"));
            if (data?.Data != null)
            {
                _exportClassicApplicationUsageReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportClassicApplicationUsageReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportClassicApplicationUsageReportEventProcessor.Process(data.Data);
            }
            ApplicationLogManager.Logger.Info(Invariant($"ExportClassicApplicationUsageReportEvent - Processing is completed for [Id]: {data?.Id ?? "NA"}"));
        }

        /// <summary>
        /// Handles the export classic source usage report event.
        /// </summary>
        /// <param name="message">The message.</param>
        private void HandleExportClassicSourceUsageReportEvent(string message)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportClassicSourceUsageReportEvent>>(message);
            ApplicationLogManager.Logger.Info(Invariant($"ExportClassicSourceUsageReportEvent - Processing is started for [Id]: {data?.Id ?? "NA"}"));
            if (data?.Data != null)
            {
                _exportClassicSourceUsageReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportClassicSourceUsageReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportClassicSourceUsageReportEventProcessor.Process(data.Data);
            }
            ApplicationLogManager.Logger.Info(Invariant($"ExportClassicSourceUsageReportEvent - Processing is completed for [Id]: {data?.Id ?? "NA"}"));
        }

        /// <summary>
        /// Handles the export source usage report event.
        /// </summary>
        /// <param name="request">The request.</param>
        private void HandleExportSourceUsageReportEvent(ExportReportRequest request)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportSourceUsageReportEvent>>(request.Message);
            if (data?.Data != null)
            {
                if (request.IsScheduledReportRequest)
                {
                    data.Data.IsScheduledReportRequest = true;
                    data.Data.StartDate = request.StartDate;
                    data.Data.EndDate = request.EndDate;
                    data.Data.ScheduleType = request.ScheduleType;
                    data.Data.Email.AddRange(request.Email);
                    data.Data.ScheduleName = request.ScheduleName;
                }
                _exportSourceUsageReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportSourceUsageReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportSourceUsageReportEventProcessor.Process(data.Data);
            }
        }

        /// <summary>
        /// Handles the export bookshop transaction report event.
        /// </summary>
        /// <param name="request">The request.</param>
        private void HandleExportBookshopTransactionReportEvent(ExportReportRequest request)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportBookshopTransactionReportEvent>>(request.Message);
            if (data?.Data != null)
            {
                if (request.IsScheduledReportRequest)
                {
                    data.Data.IsScheduledReportRequest = true;
                    data.Data.StartDate = request.StartDate;
                    data.Data.EndDate = request.EndDate;
                    data.Data.ScheduleType = request.ScheduleType;
                    data.Data.Email.AddRange(request.Email);
                    data.Data.ScheduleName = request.ScheduleName;
                }
                _exportBookshopTransactionReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportBookshopTransactionReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportBookshopTransactionReportEventProcessor.Process(data.Data);
            }
        }

        /// <summary>
        /// Handles the export bookshop report event.
        /// </summary>
        /// <param name="request">The request.</param>
        private void HandleExportBookshopReportEvent(ExportReportRequest request)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportBookshopReportEvent>>(request.Message);
            if (data?.Data != null)
            {
                if (request.IsScheduledReportRequest)
                {
                    data.Data.IsScheduledReportRequest = true;
                    data.Data.StartDate = request.StartDate;
                    data.Data.EndDate = request.EndDate;
                    data.Data.ScheduleType = request.ScheduleType;
                    data.Data.Email.AddRange(request.Email);
                    data.Data.ScheduleName = request.ScheduleName;
                }
                _exportBookshopReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportBookshopReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportBookshopReportEventProcessor.Process(data.Data);
            }
        }

        /// <summary>
        /// Handles the export product overview report event.
        /// </summary>
        /// <param name="request">The request.</param>
        private void HandleExportProductOverviewReportEvent(ExportReportRequest request)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportProductOverviewReportEvent>>(request.Message);
            if (data?.Data != null)
            {
                if (request.IsScheduledReportRequest)
                {
                    data.Data.IsScheduledReportRequest = true;
                    data.Data.ScheduleType = request.ScheduleType;
                    data.Data.Email.AddRange(request.Email);
                    data.Data.ScheduleName = request.ScheduleName;
                }
                _exportProductOverviewReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportProductOverviewReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportProductOverviewReportEventProcessor.Process(data.Data);
            }
        }

        /// <summary>
        /// Handles the export library book report event.
        /// </summary>
        /// <param name="message">The message.</param>
        private void HandleExportLibraryBookReportEvent(string message)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportLibraryBookTotalUsageReportEvent>>(message);
            if (data?.Data != null)
            {
                _exportLibraryBookTotalUsageReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportLibraryBookTotalUsageReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportLibraryBookTotalUsageReportEventProcessor.Process(data.Data);
            }
        }

        /// <summary>
        /// Handles the export wolters kluwer collections report event.
        /// </summary>
        /// <param name="request">The request.</param>
        private void HandleExportWoltersKluwerCollectionsReportEvent(ExportReportRequest request)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportWoltersKluwerCollectionsReportEvent>>(request.Message);
            ApplicationLogManager.Logger.Info(Invariant($"ExportWoltersKluwerCollectionsReportEvent - Processing is started for [Id]: {data?.Id ?? "NA"}"));
            if (data?.Data != null)
            {
                if (request.IsScheduledReportRequest)
                {
                    data.Data.IsScheduledReportRequest = true;
                    data.Data.ScheduleType = request.ScheduleType;
                    data.Data.ScheduleName = request.ScheduleName;
                    data.Data.Email.AddRange(request.Email);
                }
                _exportWoltersKluwerCollectionsEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportWoltersKluwerCollectionsEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportWoltersKluwerCollectionsEventProcessor.Process(data.Data);
            }
            ApplicationLogManager.Logger.Info(Invariant($"ExportWoltersKluwerCollectionsReportEvent - Processing is completed for [Id]: {data?.Id ?? "NA"}"));
        }

        /// <summary>
        /// Handles the export automatic complete report event.
        /// </summary>
        /// <param name="message">The message.</param>
        private void HandleExportAutoCompleteReportEvent(string message)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportAutoCompleteReportEvent>>(message);
            ApplicationLogManager.Logger.Info(Invariant($"ExportAutoCompleteReportEvent - Processing is started for [Id]: {data?.Id ?? "NA"}"));
            if (data?.Data != null)
            {
                _exportAutoCompleteReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportAutoCompleteReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportAutoCompleteReportEventProcessor.Process(data.Data);
            }
            ApplicationLogManager.Logger.Info(Invariant($"ExportAutoCompleteReportEvent - Processing is completed for [Id]: {data?.Id ?? "NA"}"));
        }

        /// <summary>
        /// Handles the export catalog usage report event.
        /// </summary>
        /// <param name="message">The message.</param>
        private void HandleExportCatalogUsageReportEvent(string message)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportCatalogUsageReportEvent>>(message);
            if (data?.Data != null)
            {
                _exportCatalogUsageReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportCatalogUsageReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportCatalogUsageReportEventProcessor.Process(data.Data);
            }
        }

        /// <summary>
        /// Handles the export library shop purchase report event.
        /// </summary>
        /// <param name="message">The message.</param>
        private void HandleExportLibraryShopPurchaseReportEvent(string message)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportLibraryShopPurchaseReportEvent>>(message);
            ApplicationLogManager.Logger.Info(Invariant($"ExportLibraryShopPurchaseReportEvent - Processing is started for [Id]: {data?.Id ?? "NA"}"));
            if (data?.Data != null)
            {
                _exportLibraryShopPurchaseReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportLibraryShopPurchaseReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportLibraryShopPurchaseReportEventProcessor.Process(data.Data);
            }
            ApplicationLogManager.Logger.Info(Invariant($"ExportLibraryShopPurchaseReportEvent - Processing is completed for [Id]: {data?.Id ?? "NA"}"));
        }

        /// <summary>
        /// Handles the export bookshop teacher questionnaire report event.
        /// </summary>
        /// <param name="request">The request.</param>
        private void HandleExportBookshopTeacherQuestionnaireReportEvent(ExportReportRequest request)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportBookshopTeacherQuestionnaireReportEvent>>(request.Message);
            ApplicationLogManager.Logger.Info(Invariant($"ExportBookshopTeacherQuestionnaireReportEvent - Processing is started for [Id]: {data?.Id ?? "NA"}"));
            if (data?.Data != null)
            {
                if (request.IsScheduledReportRequest)
                {
                    data.Data.IsScheduledReportRequest = true;
                    data.Data.StartDate = request.StartDate;
                    data.Data.EndDate = request.EndDate;
                    data.Data.ScheduleType = request.ScheduleType;
                    data.Data.Email.AddRange(request.Email);
                    data.Data.ScheduleName = request.ScheduleName;
                }
                _exportBookshopTeacherQuestionnaireReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportBookshopTeacherQuestionnaireReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportBookshopTeacherQuestionnaireReportEventProcessor.Process(data.Data);
            }
            ApplicationLogManager.Logger.Info(Invariant($"ExportBookshopTeacherQuestionnaireReportEvent - Processing is completed for [Id]: {data?.Id ?? "NA"}"));
        }

        /// <summary>
        /// Handles the export user satisfaction score report event.
        /// </summary>
        /// <param name="message">The message.</param>
        private void HandleExportUserSatisfactionScoreReportEvent(string message)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportUserSatisfactionScoreReportEvent>>(message);
            ApplicationLogManager.Logger.Info(Invariant($"ExportUserSatisfactionScoreReportEvent - Processing is started for [Id]: {data?.Id ?? "NA"}"));
            if (data?.Data != null)
            {
                _exportUserSatisfactionScoreReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportUserSatisfactionScoreReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportUserSatisfactionScoreReportEventProcessor.Process(data.Data);
            }
            ApplicationLogManager.Logger.Info(Invariant($"ExportUserSatisfactionScoreReportEvent - Processing is completed for [Id]: {data?.Id ?? "NA"}"));
        }

        /// <summary>
        /// Handles the export source access rights change report event.
        /// </summary>
        /// <param name="message">The message.</param>
        private void HandleExportSourceAccessRightsChangeReport(string message)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportSourceAccessRightsChangeReportEvent>>(message);
            ApplicationLogManager.Logger.Info(Invariant($"ExportSourceAccessRightsChangeReportEvent - Processing is started for [Id]: {data?.Id ?? "NA"}"));
            if (data?.Data != null)
            {
                _exportSourceAccessRightsChangeReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportSourceAccessRightsChangeReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportSourceAccessRightsChangeReportEventProcessor.Process(data.Data);
            }
            ApplicationLogManager.Logger.Info(Invariant($"ExportSourceAccessRightsChangeReportEvent - Processing is completed for [Id]: {data?.Id ?? "NA"}"));
        }

        /// <summary>
        /// Handles the export alert overview report event.
        /// </summary>
        /// <param name="message">The message.</param>
        private void HandleExportAlertOverviewReportEvent(string message)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportAlertOverviewReportEvent>>(message);
            ApplicationLogManager.Logger.Info(Invariant($"ExportAlertOverviewReportEvent - Processing is started for [Id]: {data?.Id ?? "NA"}"));
            if (data?.Data != null)
            {
                _exportAlertOverviewReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportAlertOverviewReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportAlertOverviewReportEventProcessor.Process(data.Data);
            }
            ApplicationLogManager.Logger.Info(Invariant($"ExportAlertOverviewReportEvent - Processing is completed for [Id]: {data?.Id ?? "NA"}"));
        }

        /// <summary>
        /// Handles the export dossier overview report event.
        /// </summary>
        /// <param name="message">The message.</param>
        private void HandleExportDossierOverviewReportEvent(string message)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportDossierOverviewReportEvent>>(message);
            ApplicationLogManager.Logger.Info(Invariant($"ExportDossierOverviewReportEvent - Processing is started for [Id]: {data?.Id ?? "NA"}"));
            if (data?.Data != null)
            {
                _exportDossierOverviewReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportDossierOverviewReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportDossierOverviewReportEventProcessor.Process(data.Data);
            }
            ApplicationLogManager.Logger.Info(Invariant($"ExportDossierOverviewReportEvent - Processing is completed for [Id]: {data?.Id ?? "NA"}"));
        }

        /// <summary>
        /// Handles the export user activity metrics report event.
        /// </summary>
        /// <param name="request">The request.</param>
        private void HandleExportUserActivityMetricsReportEvent(ExportReportRequest request)
        {
            var data = JsonConvert.DeserializeObject<Message<ExportUserActivityMetricsReportEvent>>(request.Message);
            ApplicationLogManager.Logger.Info(Invariant($"ExportUserActivityMetricsReportEvent - Processing is started for [Id]: {data?.Id ?? "NA"}"));
            if (data?.Data != null)
            {
                    if (request.IsScheduledReportRequest)
                    {
                        data.Data.IsScheduledReportRequest = true;
                        data.Data.ScheduleType = request.ScheduleType;
                        data.Data.Email.AddRange(request.Email);
                        data.Data.ScheduleName = request.ScheduleName;
                    }
                _exportUserActivityMetricsReportEventProcessor.SubSiteCode = data.SubSiteCode;
                _exportUserActivityMetricsReportEventProcessor.UiCultureCode = data.UiCultureCode;
                _exportUserActivityMetricsReportEventProcessor.Process(data.Data);
            }
            ApplicationLogManager.Logger.Info(Invariant($"ExportUserActivityMetricsReportEvent - Processing is completed for [Id]: {data?.Id ?? "NA"}"));
        }

        #endregion
    }
}
