using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Awareness.SearchInfoParser;
using LI.BusinessLayer.Awareness.SourceSearch;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Citation;
using LI.BusinessLayer.Company;
using LI.BusinessLayer.Company.Cleanup;
using LI.BusinessLayer.Content;
using LI.BusinessLayer.Crab;
using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Document.Content;
using LI.BusinessLayer.Document.Decaf;
using LI.BusinessLayer.Document.HighlightedAnnotation;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Dossier.FileGenerator;
using LI.BusinessLayer.Ftp;
using LI.BusinessLayer.HealthCheck;
using LI.BusinessLayer.HelpCenter;
using LI.BusinessLayer.HelpCenter.Email;
using LI.BusinessLayer.Helpdesk;
using LI.BusinessLayer.Highlighting;
using LI.BusinessLayer.Integrations.Jira;
using LI.BusinessLayer.Integrations.MicrosoftTeams;
using LI.BusinessLayer.Integrations.OpenAI;
using LI.BusinessLayer.Language;
using LI.BusinessLayer.Library;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Cleanup;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Communication;
using LI.BusinessLayer.Messaging.Consumers;
using LI.BusinessLayer.Messaging.Core;
using LI.BusinessLayer.Messaging.EventHandlers;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors;
using LI.BusinessLayer.Messaging.Processors.Reports;
using LI.BusinessLayer.Messaging.Producers;
using LI.BusinessLayer.Nps;
using LI.BusinessLayer.Performance;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.AcademicBookshop;
using LI.BusinessLayer.Report.ApplicationUsage;
using LI.BusinessLayer.Report.AuditTrail;
using LI.BusinessLayer.Report.AutoComplete;
using LI.BusinessLayer.Report.Awareness;
using LI.BusinessLayer.Report.CatalogUsage;
using LI.BusinessLayer.Report.Dossier;
using LI.BusinessLayer.Report.General;
using LI.BusinessLayer.Report.Library;
using LI.BusinessLayer.Report.Nps;
using LI.BusinessLayer.Report.ProductOverview;
using LI.BusinessLayer.Report.PublicationAccess;
using LI.BusinessLayer.Report.Search;
using LI.BusinessLayer.Report.SourceUsage;
using LI.BusinessLayer.Report.Users;
using LI.BusinessLayer.Report.UserSatisfactionScore;
using LI.BusinessLayer.Report.UserVisit;
using LI.BusinessLayer.Report.WoltersKluwerCollections;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Awareness;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Search.CustomFilter;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Search.Lexicon;
using LI.BusinessLayer.Search.Library;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Profile;
using LI.BusinessLayer.Search.ResultSharing;
using LI.BusinessLayer.Search.ScenarioSearch;
using LI.BusinessLayer.Search.SimilarCase;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Search.Suggestion;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Source;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Mail;
using LI.Core.Security;
using LI.Data.Repository.Awareness;
using StructureMap.Configuration.DSL;
using System.Diagnostics.CodeAnalysis;
using Authorizer = LI.BusinessLayer.User.Authorizer;
using Chart = LI.BusinessLayer.Report.SourceUsage.Chart;
using CustomFilterProvider = LI.BusinessLayer.Awareness.CustomFilterProvider;
using DocumentInformationProvider = LI.BusinessLayer.Document.DocumentInformationProvider;
using DocumentProvider = LI.BusinessLayer.Document.DocumentProvider;
using DossierManagement = LI.BusinessLayer.Dossier.DossierManagement;
using Drilldown = LI.BusinessLayer.Report.ApplicationUsage.Drilldown;
using ExcelGenerator = LI.BusinessLayer.User.ExcelGenerator;
using Export = LI.BusinessLayer.Report.ApplicationUsage.Export;
using HtmlGenerator = LI.BusinessLayer.Search.ResultSharing.HtmlGenerator;
using IAuthorizer = LI.BusinessLayer.User.IAuthorizer;
using IChart = LI.BusinessLayer.Report.SourceUsage.IChart;
using ICustomFilterProvider = LI.BusinessLayer.Awareness.ICustomFilterProvider;
using IDocumentInformationProvider = LI.BusinessLayer.Document.IDocumentInformationProvider;
using IDocumentProvider = LI.BusinessLayer.Document.IDocumentProvider;
using IDossierDocumentProvider = LI.BusinessLayer.Document.IDossierDocumentProvider;
using IDossierManagement = LI.BusinessLayer.Dossier.IDossierManagement;
using IDrilldown = LI.BusinessLayer.Report.ApplicationUsage.IDrilldown;
using IExcelGenerator = LI.BusinessLayer.User.IExcelGenerator;
using IExport = LI.BusinessLayer.Report.ApplicationUsage.IExport;
using IFileGenerator = LI.BusinessLayer.Dossier.FileGenerator.IFileGenerator;
using ILogger = LI.BusinessLayer.Document.ILogger;
using INavigationProvider = LI.BusinessLayer.Search.TextSearch.INavigationProvider;
using INavigationRequestProcessor = LI.BusinessLayer.Search.Source.INavigationRequestProcessor;
using IPublisherSsoManagement = LI.BusinessLayer.Company.IPublisherSsoManagement;
using IPublisherSsoProvider = LI.BusinessLayer.Company.IPublisherSsoProvider;
using IResultParser = LI.BusinessLayer.Report.AcademicBookshop.IResultParser;
using ISearcher = LI.BusinessLayer.Report.AuditTrail.ISearcher;
using ISourceListProvider = LI.BusinessLayer.Search.Source.ISourceListProvider;
using ISuggestionProvider = LI.BusinessLayer.Search.Spellcheck.ISuggestionProvider;
using Logger = LI.BusinessLayer.Document.Logger;
using NavigationProvider = LI.BusinessLayer.Search.TextSearch.NavigationProvider;
using NavigationRequestProcessor = LI.BusinessLayer.Search.Source.NavigationRequestProcessor;
using PublisherSsoManagement = LI.BusinessLayer.Company.PublisherSsoManagement;
using PublisherSsoProvider = LI.BusinessLayer.Company.PublisherSsoProvider;
using QueryGenerator = LI.BusinessLayer.Report.ApplicationUsage.QueryGenerator;
using ResultParser = LI.BusinessLayer.Report.AcademicBookshop.ResultParser;
using Searcher = LI.BusinessLayer.Report.AuditTrail.Searcher;
using SourceListProvider = LI.BusinessLayer.Search.Source.SourceListProvider;
using SuggestionProvider = LI.BusinessLayer.Search.Spellcheck.SuggestionProvider;
using Template = LI.BusinessLayer.Mail.Template;

namespace LI.BusinessLayer.Ioc
{
    /// <summary>
    /// Default registry class
    /// </summary>
    [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [ExcludeFromCodeCoverage]
    public class DefaultRegistry : Registry
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultRegistry"/> class.
        /// </summary>
        public DefaultRegistry()
        {
            RegisterSubSiteModule();
            RegisterCacheModule();
            RegisterHealthCheckModule();
            RegisterCrabModule();
            RegisterDossierModule();
            RegisterNewsletterModule();
            RegisterFileGeneratorModule();
            RegisterAwarenessModule();
            RegisterUserModule();
            RegisterCompanyModule();
            RegisterDocumentModule();
            RegisterSearchModule();
            RegisterPersonalHomePageModule();
            RegisterKnowhowModule();
            RegisterKnowhowMailModule();
            RegisterMailModule();
            RegisterPersonalHomepageTemplateModule();
            RegisterUserPreferencesModule();
            RegisterApplicationSettingModule();
            RegisterTextContentModule();
            RegisterSsoDetailModule();
            RegisterLoggingModule();
            RegisterUserDetailProviderModule();
            RegisterMoveUserManagerModule();
            RegisterRemoveUserManagerModule();
            RegisterRemoveUserLoggerModule();
            UserDepartmentModule();
            UserFunctionAreaModule();
            UserStatusHandlerModule();
            PasswordGeneratorModule();
            ApiSecretKeyRegistrationHandlerModule();
            RegisterReportModule();
            RegisterResultSharingModule();
            RegisterNewsModule();
            RegisterInvoiceOverviewReportModule();
            RegisterContentAuthorizationModule();
            RegisterAccessCodeModule();
            RegisterInternalContentModule();
            RegisterEmailCampaignModule();
            RegisterSourceModule();
            RegisterPublisherModule();
            RegisterSelfServiceEmailSuffix();
            RegisterCompanyLogger();
            RegisterCleanupLogger();
            RegisterAuditTrailReportModule();
            RegisterExternalDossierModule();
            RegisterAccessRightsModule();
            RegisterAlertReplay();
            RegisterRssFeed();
            RegisterFeaturesAccess();
            RegisterDocumentVisited();
            RegisterDossierLogger();
            RegisterimpersonateModule();
            RegisterHomepageWidgetModule();
            RegisterVisitedSourceProviderModule();
            RegisterDocumentOption();
            RegisterDossierSearchModule();
            RegisterAlertOption();
            RegisterCustomFilterOption();
            RegisterDossierOption();
            RegisterSourceOption();
            RegisterSiteStatistics();
            RegisterDossierResultOption();
            RegisterContentRepository();
            RegisterSubDossierInformationProvider();
            RegisterFeedbackReceiver();
            RegisterDigibiebModule();
            RegisterNewsletterSender();
            RegisterInterestingTermProvider();
            RegisterSpecialFeatureModule();
            RegisterCompanyCleanup();
            RegisterNpsFeedbackCampaign();
            RegisterIntegrationModule();
            RegisterHelpCenter();
            RegisterHelpcenterFeedbackProvider();
            RegisterUsageLogCleaner();
            RegisterBatchJobModule();
            RegisterNpsDashboard();
            RegisterLibraryModule();
            RegisterLanguage();
            RegisterNpsCampaign();
            RegisterSearchReportModule();
            RegisterAutoCompleteReportModule();
            RegisterWoltersKluwerAccessRightSynchronizer();
            RegisterLibraryReportModule();
            RegisterCatalogUsageReportModule();
            RegisterPerformanceMetricModule();
            RegisterHighlightingModule();
            RegisterMessagingModule();
            RegisterAcademicBookshopModule();
            RegisterNotificationModule();
            RegisterLawConversionModule();
            RegisterCitationAcknowledgementModule();
            RegisterProductOverviewReportModule();
            RegisterDocumentAnnotation();
            RegisterFtpModule();
            RegisterUsersReportModule();
            RegisterNpsReportModule();
            RegisterWoltersKluwerCollectionsReportModule();
            RegisterDocumentAnnotationHighlightedTextModule();
            RegisterOpenAIModule();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Registers the health check module.
        /// </summary>
        private void RegisterHealthCheckModule()
        {
            For<IHealthCheck>().Use<DatabaseHealthCheck>().Named("DatabaseHealthCheck");
            For<IHealthCheck>().Use<BackEndServiceHealthCheck>().Named("BackEndServiceHealthCheck").Ctor<int>().Is(5000);
            For<IHealthCheck>().Use<DistributedCacheHealthCheck>().Named("DistributedCacheHealthCheck");
            For<IHealthCheck>().Use<SolrHealthCheck>().Named("SolrHealthCheck");
            For<IBuildInfoParser>().Use<BuildInfoParser>().Named("BuildInfoParser");
            For<IBuildInfoReader>().Use<BuildInfoReader>();
            For<IHealthCheckMonitor>().Use<DefaultHealthCheckMonitor>().Named("DefaultHealthCheckMonitor");
            For<IHealthCheckMonitor>().Use<WcfServiceHealthCheckMonitor>().Named("WcfServiceHealthCheckMonitor");
            For<IHealthCheck>().Use<RabbitMqHealthCheck>().Named("RabbitMqHealthCheck");
        }

        /// <summary>
        /// Registers the user module.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterUserModule()
        {
            For<IUserAndDepartmentAutoComplete>().Use<UserAndDepartmentAutoComplete>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IApiUserAuthentication>().Use<ApiUserAuthentication>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IUserRoleManagement>().Use<UserRoleManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IUserListProvider>().Use<UserListProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IUserListParser>().Use<UserListParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IUserManagement>().Use<UserManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IUserManagementParser>().Use<UserManagementParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICustomFilterAdjustment>().Use<CustomFilterAdjustment>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IDossierAdjustment>().Use<DossierAdjustment>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IAlertAdjustment>().Use<AlertAdjustment>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IDependencyAdjustment>().Use<DependencyAdjustment>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IAuthorizer>().Use<Authorizer>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IImportUserValidator>().Use<ImportUserValidator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IRecentSearchManagement>().Use<RecentSearchManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IExcelGenerator>().Use<ExcelGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IPilotUserMailing>().Use<PilotUserMailing>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IActivateUserAccount>().Use<ActivateUserAccount>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IDeactivateUserAccount>().Use<DeactivateUserAccount>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICustomFilterManager>().Use<CustomFilterManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IAutoLoginTokenProvider>().Use<AutoLoginTokenProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAutoLoginTokenManager>().Use<AutoLoginTokenManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAuthenticationManager>().Use<AuthenticationManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISsoAuthenticationManager>().Use<SsoAuthenticationManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAccountValidator>().Use<AccountValidator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IUserDisciplineProvider>().Use<UserDisciplineProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlumniUserMoveQueueManager>().Use<AlumniUserMoveQueueManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IMoveToAlumniCompanyManager>().Use<MoveToAlumniCompanyManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the invoice overview report module.
        /// </summary>
        private void RegisterInvoiceOverviewReportModule()
        {
            For<IInvoiceReportProvider>().Use<InvoiceReportProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IExportInvoiceReportProvider>().Use<ExportInvoiceReportProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the dossier module.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterDossierModule()
        {
            For<IStructureDossier>().Use<StructureDossier>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<Dossier.IShare>().Use<Dossier.Share>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IDossierPermalink>().Use<DossierPermalink>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IDossierProvider>().Use<DossierProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<INotificationSender>().Use<NotificationSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IDossierAuthorization>().Use<DossierAuthorization>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDossierPendingDocument>().Use<DossierPendingDocument>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IDossierNoteXmlGenerator>().Use<DossierNoteXmlGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IRemoveSharingNotificationSender>().Use<RemoveSharingNotificationSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IDossierReportProvider>().Use<DossierReportProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<Data.Repository.Dossier.IShareUnitOfWork>().Use<Data.Repository.Dossier.ShareUnitOfWork>();
            For<IDossierCollectionHandler>().Use<DossierCollectionHandler>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IExportDossierReportProvider>().Use<ExportDossierReportProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IDossierUsageProvider>().Use<DossierUsageProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IDossierNoteManagement>().Use<DossierNoteManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IDossierFeatureAssistant>().Use<DossierFeatureAssistant>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDossierManagement>().Use<DossierManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IDossierPreviewProvider>().Use<DossierPreviewProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IRemoveSharingNotificationHelper>().Use<RemoveSharingNotificationHelper>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDeleteDossierManager>().Use<DeleteDossierManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDossierAlertMappingManager>().Use<DossierAlertMappingManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDossierTagManagement>().Use<DossierTagManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISubDossierManagement>().Use<SubDossierManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISubDossierDataStructureProvider>().Use<SubDossierDataStructureProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISubDossierDataStructureUpdater>().Use<SubDossierDataStructureUpdater>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISubDossierDataStructureRemover>().Use<SubDossierDataStructureRemover>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDossierFiller>().Use<DossierFiller>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Dossier.IDossierDocumentProvider>().Use<Dossier.DossierDocumentProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDossierNoteProvider>().Use<DossierNoteProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IArchiveDossierCleaner>().Use<ArchiveDossierCleaner>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDossierNoteProcessor>().Use<DossierNoteProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDossierReportSender>().Use<DossierReportSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the sub site module.
        /// </summary>
        private void RegisterSubSiteModule()
        {
            For<ISubSiteInformation>().Use<SubSiteInformation>();
        }

        /// <summary>
        /// Registers the newsletter module.
        /// </summary>
        private void RegisterNewsletterModule()
        {
            For<INewsletter>().Use<Newsletter>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the file generator module.
        /// </summary>
        private void RegisterFileGeneratorModule()
        {
            For<IFileGenerator>().Use<Dossier.FileGenerator.PdfGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IXmlGenerator>().Use<XmlGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IPdfBody>().Use<PdfBody>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IPdfHeaderFooter>().Use<PdfHeaderFooter>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Register Awareness module.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterAwarenessModule()
        {
            For<IPublicationTitle>().Use<PublicationTitle>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IAlertDataProvider>().Use<AlertDataProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICustomFilterProvider>().Use<CustomFilterProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IAwarenessBoxCleanup>().Use<AwarenessBoxCleanup>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IAlertReportProvider>().Use<AlertReportProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IExportAlertReportProvider>().Use<ExportAlertReportProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICustomFilterOwnerManagement>().Use<CustomFilterOwnerManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertSenderUserProvider>().Use<AlertSenderUserProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertSenderAlertProvider>().Use<AlertSenderAlertProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertSenderCompanyProvider>().Use<AlertSenderCompanyProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertSenderSearcher>().Use<AlertSenderSearcher>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertSenderManagement>().Use<AlertSenderManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ICustomFilterMailSender>().Use<CustomFilterMailSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAwarenessSentProvider>().Use<AwarenessSentProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertInformationProvider>().Use<AlertInformationProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertProvider>().Use<AlertProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertSearchInformationParser>().Use<AlertSearchInformationParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertManagement>().Use<AlertManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertTagManagement>().Use<AlertTagManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAwarenessLastSendDateProvider>().Use<AwarenessLastSendDateProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertNotificationSender>().Use<AlertNotificationSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertOwnerChangeManagement>().Use<AlertOwnerChangeManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAwarenessBoxManager>().Use<AwarenessBoxManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertSelectorUserProvider>().Use<AlertSelectorUserProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertSelectorDocumentProvider>().Use<AlertSelectorDocumentProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertSelectorDossierManager>().Use<AlertSelectorDossierManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertFilterGenerator>().Use<AlertFilterGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertSenderDocumentProvider>().Use<AlertSenderDocumentProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchExecutor>().Use<LibraryAlertExecutor>().Named("LibraryBookSearchExecutor").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchExecutor>().Use<SourceAndCatalogAlertExecutor>().Named("SourceCatalogSearchExecutor").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISourceAndCatalogAlertFilterProvider>().Use<SourceAndCatalogAlertFilterProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAwarenessBoxCleaner>().Use<AwarenessBoxCleaner>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertWriter>().Use<AlertWriter>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISaveAlertUnitOfWork>().Use<SaveAlertUnitOfWork>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertWriterRequestAuthorization>().Use<AlertWriterRequestAuthorization>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertWriterDossierMapper>().Use<AlertWriterDossierMapper>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchInfoXmlGenerator>().Use<SearchInfoXmlGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Awareness.IShare>().Use<Awareness.Share>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ICustomFilterNotificationSender>().Use<CustomFilterNotificationSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAwarenessSentCleaner>().Use<AwarenessSentCleaner>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ICustomFilterSharingHandler>().Use<CustomFilterSharingHandler>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ICustomFilterManagement>().Use<CustomFilterManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertPreviewProvider>().Use<AlertPreviewProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchInfoParser>().Use<BasicSearchInfoParser>().Named("BasicSearchInfoParser").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchInfoParser>().Use<ComprehensiveSearchInfoParser>().Named("ComprehensiveSearchInfoParser").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchInfoParser>().Use<DossierSearchInfoParser>().Named("DossierSearchInfoParser").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchInfoParser>().Use<CurrentContentSearchInfoParser>().Named("CurrentContentSearchInfoParser").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchInfoParser>().Use<ParliamentHistorySearchInfoParser>().Named("ParliamentHistorySearchInfoParser").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchInfoParser>().Use<SourceSearchInfoParser>().Named("SourceSearchInfoParser").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IExcludedPublicSourceAccessProvider>().Use<ExcludedPublicSourceAccessProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchInfoParserFactory>().Use<SearchInfoParserFactory>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode)
                .Ctor<ISearchInfoParser>("basic").IsNamedInstance("BasicSearchInfoParser")
                .Ctor<ISearchInfoParser>("comprehensive").IsNamedInstance("ComprehensiveSearchInfoParser")
                .Ctor<ISearchInfoParser>("dossier").IsNamedInstance("DossierSearchInfoParser")
                .Ctor<ISearchInfoParser>("current").IsNamedInstance("CurrentContentSearchInfoParser")
                .Ctor<ISearchInfoParser>("source").IsNamedInstance("SourceSearchInfoParser")
                .Ctor<ISearchInfoParser>("parliament").IsNamedInstance("ParliamentHistorySearchInfoParser").AlwaysUnique();
            For<IAlertReportSender>().Use<AlertReportSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the company module.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterCompanyModule()
        {
            For<ICompanyDetail>().Use<CompanyDetail>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICompanyListParser>().Use<CompanyListParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICompanyListProvider>().Use<CompanyListProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICompanySettingManagement>().Use<CompanySettingManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICompanyManagement>().Use<CompanyManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IExternalDossierEmailDomainWhitelistManagement>().Use<ExternalDossierEmailDomainWhitelistManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IExternalDossierEmailDomainWhitelistProvider>().Use<ExternalDossierEmailDomainWhitelistProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICompanySsoManagement>().Use<CompanySsoManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICompanyEmailSuffixProvider>().Use<CompanyEmailSuffixProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICompanyIpProvider>().Use<CompanyIpProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICompanySsoProvider>().Use<CompanySsoProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IPublisherSsoManagement>().Use<PublisherSsoManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IPublisherSsoProvider>().Use<PublisherSsoProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ISsoSamlProvider>().Use<SsoSamlProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ISsoSamlManagement>().Use<SsoSamlManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IPublisherContractManagement>().Use<PublisherContractManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IPublisherContractProvider>().Use<PublisherContractProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IPublisherContractReportProvider>().Use<PublisherContractReportProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IPublisherContractReportGenerator>().Use<PublisherContractReportGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICompanyExpiryReportSender>().Use<CompanyExpiryReportSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICompanyExpiryReportGenerator>().Use<CompanyExpiryReportGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICleanupCompanies>().Use<CleanupCompanies>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IOwnershipChanger>().Use<OwnershipChanger>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICompanyStatisticsAggregator>().Use<CompanyStatisticsAggregator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IPublisherContractHandler>().Use<PublisherContractHandler>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the document module.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterDocumentModule()
        {
            For<IFallbackCache>().Use<FallbackCache>();
            For<IFallbackStatusProvider>().Use<FallbackStatusProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IFallbackSettingManagement>().Use<FallbackSettingManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IFallbackSettingProvider>().Use<FallbackSettingProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ILocalContentProvider>().Use<LocalContentProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAccessChecker>().Use<AccessChecker>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IPreviewGenerator>().Use<PreviewGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IPreviewProvider>().Use<PreviewProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDocumentInformationProvider>().Use<DocumentInformationProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAnnotationIndexer>().Use<AnnotationIndexer>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAnnotationProvider>().Use<AnnotationProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAnnotationXmlGenerator>().Use<AnnotationXmlGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILogger>().Use<Logger>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IHighlightingDataProvider>().Use<HighlightingDataProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IAutoLogOnTokenVerification>().Use<AutoLogOnTokenVerification>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBookReadingLockManagement>().Use<BookReadingLockManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IScopedSearcher>().Use<ScopedSearcher>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDocumentBookmarkManagement>().Use<DocumentBookmarkManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDocumentUrlServiceInvoker>().Use<DocumentUrlServiceInvoker>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDocumentViewLogger>().Use<DocumentViewLogger>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDocumentIdUpdater>().Use<DocumentIdUpdater>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Document.IDocumentSearcher>().Use<Document.DocumentSearcher>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDecafReader>().Use<DecafReader>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDecafClient>().Use<DecafClient>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDecafProvider>().Use<DecafProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IContentTypeDetector>().Use<ContentTypeDetector>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDocumentOpenLogger>().Use<DocumentOpenLogger>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IPdfGenerator>().Use<Document.PdfGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDocumentChecker>().Use<DocumentChecker>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IExternalContentProvider>().Use<ExternalContentProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDocumentHighlighter>().Use<DocumentHighlighter>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDocumentUrlHelper>().Use<DocumentUrlHelper>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDocumentContentProvider>().Use<DocumentContentProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the search module.
        /// </summary>  
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterSearchModule()
        {
            For<IEcliPrimaryDocumentFinder>().Use<EcliPrimaryDocumentFinder>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchTextAnalyzer>().Use<SearchTextAnalyzer>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISolrIndexSearcher>().Use<SolrIndexSearcher>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISolrDocumentParser>().Use<SolrDocumentParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IPowerFilterGenerator>().Use<PowerFilterGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IScenarioSearchAnalyzer>().Use<ScenarioSearchAnalyzer>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAutoCompleteProvider>().Use<AutoCompleteProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ITextSearchAutoCompleteSuggestionsReader>().Use<TextSearchAutoCompleteSuggestionsReader>().AlwaysUnique();
            For<Search.ILawAreaProvider>().Use<Search.LawAreaProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IJelTextSearchSuggestionReader>().Use<JelTextSearchSuggestionReader>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IJelTextSearchSuggestionClient>().Use<JelTextSearchSuggestionClient>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IJelTextSearchSuggestionProvider>().Use<JelTextSearchSuggestionProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IJelDictionaryProvider>().Use<JelDictionaryProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISimilarCaseProvider>().Use<SimilarCaseProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            RegisterNavigationModule();
            RegisterSourceSearchModule();
            RegisterTextSearchModule();
            RegisterConfigurationModule();
            RegisterSearchProfileModule();
        }

        /// <summary>
        /// Registers the navigation module.
        /// </summary>
        private void RegisterNavigationModule()
        {
            For<INavigationParser>().Use<NavigationParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<INavigationSelectionParser>().Use<NavigationSelectionParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBreadcrumbTextGenerator>().Use<BreadcrumbTextGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the batch job module.
        /// </summary>
        private void RegisterBatchJobModule()
        {
            For<IBatchJobManagement>().Use<BatchJobManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBatchJobProvider>().Use<BatchJobProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBatchJobManager>().Use<BatchJobManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBatchJobReportUploader>().Use<BatchJobReportUploader>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the source search module.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterSourceSearchModule()
        {
            For<INavigationRequestProcessor>().Use<NavigationRequestProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Search.Source.IResultParser>().Use<Search.Source.ResultParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISourceInformationProvider>().Use<SourceInformationProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISourceListFilterGenerator>().Use<SourceListFilterGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISourceListSearcher>().Use<SourceListSearcher>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISourceListProvider>().Use<SourceListProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISourcePreviewProvider>().Use<SourcePreviewProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ISourceUrlProvider>().Use<SourceUrlProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IAccessCodeList>().Use<AccessCodeList>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<Search.Source.ILawAreaProvider>().Use<Search.Source.LawAreaProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ISourceTypeProvider>().Use<SourceTypeProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IPublisherProvider>().Use<PublisherProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IDocumentCountProvider>().Use<DocumentCountProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IPreviewParser>().Use<PreviewParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICollectionFilterProvider>().Use<CollectionFilterProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IThumbnailProvider>().Use<ThumbnailProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Search.Source.ISourceProvider>().Use<Search.Source.SourceProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the text search module.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterTextSearchModule()
        {
            For<ITextSearcher>().Use<TextSearcher>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Search.TextSearch.INavigationRequestProcessor>().Use<Search.TextSearch.NavigationRequestProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchExecutor>().Use<TextSearchExecutor>().Named("TextSearchExecutor").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchExecutor>().Use<AlertExecutor>().Named("TextSearchAlertExecutor").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlertExecutorHelper>().Use<AlertExecutorHelper>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Search.TextSearch.ILogger>().Use<Search.TextSearch.Logger>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAppUsageLogger>().Use<AppUsageLogger>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Search.CustomFilter.ICustomFilterProvider>().Use<Search.CustomFilter.CustomFilterProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ICustomFilterRequestProcessor>().Use<CustomFilterRequestProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISuggestionProvider>().Use<SuggestionProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAdvanceFilterParser>().Use<AdvanceFilterParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<INavigationProvider>().Use<NavigationProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchExecutor>().Use<ReplayExecutor>().Named("ReplayExecutor").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchExecutor>().Use<LibraryAlertReplayExecutor>().Named("LibraryAlertReplayExecutor").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISourceAndCatalogAlertReplayExecutor>().Use<SourceAndCatalogAlertReplayExecutor>().Named("SourceAndCatalogAlertReplayExecutor").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ICollectionFilterRequestProcessor>().Use<CollectionFilterRequestProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the dossier search module.
        /// </summary>
        public void RegisterDossierSearchModule()
        {
            For<ISearchExecutor>().Use<DossierSearchExecutor>().Named("DossierSearchExecutor").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDossierNoteStatusUpdater>().Use<DossierNoteStatusUpdater>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDossierNoteDisplayPropertyProvider>().Use<DossierNoteDisplayPropertyProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDossierSearchLogger>().Use<DossierSearchLogger>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Search.Dossier.IDocumentSearcher>().Use<Search.Dossier.DocumentSearcher>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDossierInformationProvider>().Use<DossierInformationProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDocumentCriteriaProvider>().Use<DocumentCriteriaProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDossierDocumentParser>().Use<DossierDocumentParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDossierTagNavigationProvider>().Use<DossierTagNavigationProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDossierExporter>().Use<DossierExporter>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDossierDetailProvider>().Use<DossierSearchExecutor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the personal home page module.
        /// </summary>
        private void RegisterPersonalHomePageModule()
        {
            For<IHomepageKnowhowManager>().Use<HomepageKnowhowManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISourceWidgetManager>().Use<SourceWidgetManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IDossierWidgetManager>().Use<DossierWidgetManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAwarenessWidgetManager>().Use<AwarenessWidgetManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IAlertAuthorization>().Use<AlertAuthorization>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICustomFilterAuthorization>().Use<CustomFilterAuthorization>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICustomFilterWidgetManager>().Use<CustomFilterWidgetManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICustomLinkManager>().Use<CustomLinkManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IHomepageAwarenessPreviewProvider>().Use<HomepageAwarenessPreviewProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAwarenessWidgetProvider>().Use<AwarenessWidgetProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).Ctor<ISearchExecutor>("searchExecutor").IsNamedInstance("TextSearchAlertExecutor").AlwaysUnique();
            For<ICatalogWidgetManager>().Use<CatalogWidgetManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the personal home page template module.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterPersonalHomepageTemplateModule()
        {
            For<IHomepageTemplateCustomLinkManager>().Use<HomepageTemplateCustomLinkManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IHomepageTemplateRssManager>().Use<HomepageTemplateRssManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IHomepageTemplateDossierManager>().Use<HomepageTemplateDossierManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IHomepageTemplateAwarenessManagement>().Use<HomepageTemplateAwarenessManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IHomepageTemplateManager>().Use<HomepageTemplateManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IHomepageTemplateLayoutProcessor>().Use<HomepageTemplateLayoutProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IHomepageTemplateAwarenessManager>().Use<HomepageTemplateAwarenessManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IHomepageTemplateWidgetPositionManager>().Use<HomepageTemplateWidgetPositionManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IHomepageTemplateCustomFilterManager>().Use<HomepageTemplateCustomFilterManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IHomepageTemplateSourceManager>().Use<HomepageTemplateSourceManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IHomepageTemplateProcessor>().Use<HomepageTemplateProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IHomepageTemplateAwarenessProcessor>().Use<HomepageTemplateAwarenessProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IHomepageTemplateDossierProcessor>().Use<HomepageTemplateDossierProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IHomepageTemplateSourceProcessor>().Use<HomepageTemplateSourceProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IHomepageTemplateAwarenessWidgetProcessor>().Use<HomepageTemplateAwarenessWidgetProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IHomepageTemplateDossierWidgetProcessor>().Use<HomepageTemplateDossierWidgetProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IHomepageTemplateWidgetProcessor>().Use<HomepageTemplateWidgetProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IHomepageTemplateUserProcessor>().Use<HomepageTemplateUserProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IHomepageTemplateRssProcessor>().Use<HomepageTemplateRssProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IHomepageTemplateCustomLinkProcessor>().Use<HomepageTemplateCustomLinkProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IHomepageTemplateWidgetLimitValidation>().Use<HomepageTemplateWidgetLimitValidation>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            RegisterSuggestionModule();
        }

        /// <summary>
        /// Registers the user preferences module.
        /// </summary>
        private void RegisterUserPreferencesModule()
        {
            For<IUserPreferencesManager>().Use<UserPreferencesManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the knowhow module.
        /// </summary>
        private void RegisterKnowhowModule()
        {
            For<IKnowhowManagement>().Use<KnowhowManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IKnowhowCustomerIntegrationManagement>().Use<KnowhowCustomerIntegrationManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IKnowhowRegistrationCodeManagement>().Use<KnowhowRegistrationCodeManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IKnowhowCustomerManagement>().Use<KnowhowCustomerManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the knowhow mail module.
        /// </summary>
        private void RegisterKnowhowMailModule()
        {
            For<IKnowhowMailSender>().Use<KnowhowMailSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the mail module.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterMailModule()
        {
            For<IMailSender>().Use<MailSender>().AlwaysUnique();
            For<IMailManager>().Use<MailManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IResultSender>().Use<ResultSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDocumentProvider>().Use<DocumentProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDossierDocumentProvider>().Use<Document.DossierDocumentProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IEmailSender>().Use<EmailSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IUserEmailHistoryManager>().Use<UserEmailHistoryManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IPasswordMailSender>().Use<PasswordMailSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ITemplate>().Use<Template>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IEmailPlaceholderListProvider>().Use<EmailPlaceholderListProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IEmailPlaceholderManagement>().Use<EmailPlaceholderManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ITemplate>().Use<Template>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IEmailTemplateListProvider>().Use<EmailTemplateListProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IEmailTemplateManagement>().Use<EmailTemplateManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the configuration module.
        /// </summary>
        private void RegisterConfigurationModule()
        {
            For<IPlaceholderProvider>().Use<PlaceholderProvider>();
            For<ISearchParameterConfigReader>().Use<SearchParameterConfigReader>().AlwaysUnique();
            For<ISearchParameterProvider>().Use<SearchParameterProvider>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the suggestion module.
        /// </summary>
        private void RegisterSuggestionModule()
        {
            For<PersonalHomepage.ISuggestionProvider>().Use<PersonalHomepage.SuggestionProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ISuggestionInformationProvider>().Use<SuggestionInformationProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the application setting module.
        /// </summary>
        private void RegisterApplicationSettingModule()
        {
            For<IApplicationSettingProvider>().Use<ApplicationSettingProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the text content module.
        /// </summary>
        private void RegisterTextContentModule()
        {
            For<IContentListProvider>().Use<ContentListProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IContentManagement>().Use<ContentManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the sso detail module.
        /// </summary>
        private void RegisterSsoDetailModule()
        {
            For<IPublisherSsoListProvider>().Use<PublisherSsoListProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IPublisherSsoDependencyRemover>().Use<PublisherSsoDependencyRemover>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<Publisher.IPublisherSsoManagement>().Use<Publisher.PublisherSsoManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IPublisherSsoSamlProcessor>().Use<PublisherSsoSamlProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IPublisherSsoCache>().Use<PublisherSsoCache>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IPublisherSsoTokenGenerator>().Use<PublisherSsoTokenGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IPublisherSsoProcessor>().Use<PublisherSsoProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IPublisherSsoAuthenticationManager>().Use<PublisherSsoAuthenticationManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Publisher.IPublisherSsoProvider>().Use<Publisher.PublisherSsoProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the publisher module.
        /// </summary>
        private void RegisterPublisherModule()
        {
            For<IPublisherListProvider>().Use<PublisherListProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICustomerSubscription>().Use<CustomerSubscription>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ILibraryCreditManagement>().Use<LibraryCreditManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryCreditProvider>().Use<LibraryCreditProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IPublisherCodeMappingProvider>().Use<PublisherCodeMappingProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISubscriptionReader>().Use<SubscriptionReader>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ISubscriptionClient>().Use<WoltersKluwerSubscriptionClient>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ISubscriptionDetailProvider>().Use<WoltersKluwerSubscriptionDetailProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IPublicationTitlesReportSender>().Use<PublicationTitlesReportSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the cache module.
        /// </summary>
        private void RegisterCacheModule()
        {
            For<IPublicationTitleCache>().Use<PublicationTitleCache>().AlwaysUnique();
            For<IEventCache>().Use<EventCache>().AlwaysUnique();
            For<IAccessCodeCache>().Use<AccessCodeCache>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IInternalKnowhowAccessConfigCache>().Use<InternalKnowhowAccessConfigCache>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ISiteInformationCache>().Use<SiteInformationCache>().AlwaysUnique();
            For<ISiteStatisticsCache>().Use<SiteStatisticsCache>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IApplicationSettingCache>().Use<ApplicationSettingCache>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IEmailPlaceholderCache>().Use<EmailPlaceholderCache>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IEmailTemplateCache>().Use<EmailTemplateCache>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IContentCache>().Use<ContentCache>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDocumentUrlFallbackCache>().Use<DocumentUrlFallbackCache>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the logging module.
        /// </summary>
        private void RegisterLoggingModule()
        {
            For<IMessageQueueSender>().Use<MsmqSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<Logging.ILogger>().Use<Logging.Logger>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ISourceDataFiller>().Use<SourceDataFiller>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IApplicationUsageLogDataFiller>().Use<ApplicationUsageLogDataFiller>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ILogProcessor>().Use<ApplicationUsageLogProcessor>().Named("ApplicationUsageLogProcessor").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ILogProcessor>().Use<SecurityLogProcessor>().Named("SecurityLogProcessor").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ILogProcessorFactory>().Use<LogProcessorFactory>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode)
                .Ctor<ILogProcessor>("applicationUsageLogProcessor").IsNamedInstance("ApplicationUsageLogProcessor")
                .Ctor<ILogProcessor>("securityLogProcessor").IsNamedInstance("SecurityLogProcessor");
            For<IMsmqMessageHandler>().Use<MsmqMessageHandler>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IMessageQueueReceiver>().Use<MsmqReceiver>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the news module.
        /// </summary>
        private void RegisterNewsModule()
        {
            For<INewsListProvider>().Use<NewsListProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<INewsManagement>().Use<NewsManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<INewsNotificationMail>().Use<NewsNotificationMail>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IEmailStatusReportProvider>().Use<EmailStatusReportProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<INewsProvider>().Use<NewsProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IWebsiteTourManagement>().Use<WebsiteTourManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ICleanupNotification>().Use<CleanupNotification>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICompanyStatusReportProvider>().Use<CompanyStatusReportProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the content authorization module.
        /// </summary>
        private void RegisterContentAuthorizationModule()
        {
            For<Content.IAuthorizer>().Use<Content.Authorizer>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the user detail provider module.
        /// </summary>
        private void RegisterUserDetailProviderModule()
        {
            For<IUserDetailProvider>().Use<UserDetailProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the move user manager module.
        /// </summary>
        private void RegisterMoveUserManagerModule()
        {
            For<IMoveUserManager>().Use<MoveUserManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IMoveUserLogger>().Use<MoveUserLogger>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the remove user manager module.
        /// </summary>
        private void RegisterRemoveUserManagerModule()
        {
            For<IRemoveUserManager>().Use<RemoveUserManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the remove user logger module.
        /// </summary>
        private void RegisterRemoveUserLoggerModule()
        {
            For<IRemoveUserLogger>().Use<RemoveUserLogger>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Users the department module.
        /// </summary>
        private void UserDepartmentModule()
        {
            For<IUserDepartmentAutoComplete>().Use<UserDepartmentAutoComplete>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Users the function area module.
        /// </summary>
        private void UserFunctionAreaModule()
        {
            For<IUserFunctionAreaAutoComplete>().Use<UserFunctionAreaAutoComplete>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Users the status handler module.
        /// </summary>
        private void UserStatusHandlerModule()
        {
            For<IUserStatusHandler>().Use<UserStatusHandler>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Passwords the generator module.
        /// </summary>
        private void PasswordGeneratorModule()
        {
            For<IPasswordGenerator>().Use<PasswordGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IGeneratePasswordLinkVerification>().Use<GeneratePasswordLinkVerification>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// APIs the secret key registration handler module.
        /// </summary>
        private void ApiSecretKeyRegistrationHandlerModule()
        {
            For<IApiSecretKeyRegistrationHandler>().Use<ApiSecretKeyRegistrationHandler>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the report module.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterReportModule()
        {
            For<IDepartmentAndFunctionAreaListProvider>().Use<DepartmentAndFunctionAreaListProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IPublisherAndPublicationListProvider>().Use<PublisherAndPublicationListProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDefaultCriteriaProvider>().Use<DefaultCriteriaProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IChart>().Use<Chart>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.ApplicationUsage.IChart>().Use<Report.ApplicationUsage.Chart>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.UserVisit.IChart>().Use<Report.UserVisit.Chart>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IExport>().Use<Export>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.SourceUsage.IExport>().Use<Report.SourceUsage.Export>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.UserVisit.IExport>().Use<Report.UserVisit.Export>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDrilldown>().Use<Drilldown>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.SourceUsage.IDrilldown>().Use<Report.SourceUsage.Drilldown>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.UserVisit.IDrilldown>().Use<Report.UserVisit.Drilldown>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.ApplicationUsage.IQueryGenerator>().Use<QueryGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.UserVisit.IQueryGenerator>().Use<Report.UserVisit.QueryGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.SourceUsage.IQueryGenerator>().Use<Report.SourceUsage.QueryGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IChartResultParser>().Use<ChartResultParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IEmptyFacetFiller>().Use<EmptyFacetFiller>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IApplicationUsageReportChartProvider>().Use<ApplicationUsageReportChartProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IUserVisitReportChartProvider>().Use<UserVisitReportChartProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISourceUsageReportChartProvider>().Use<SourceUsageReportChartProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Digibieb.ISourceProvider>().Use<Digibieb.SourceProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISourceUsageReportExport>().Use<SourceUsageReportExport>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IApplicationUsageReportExport>().Use<ApplicationUsageReportExport>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IUserVisitReportExport>().Use<UserVisitReportExport>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.IExportResultParser>().Use<Report.ExportResultParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IExportUserVisitResultParser>().Use<ExportUserVisitResultParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.ApplicationUsage.IExcelGenerator>().Use<Report.ApplicationUsage.ExcelGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.UserVisit.IExcelGenerator>().Use<Report.UserVisit.ExcelGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.SourceUsage.IExcelGenerator>().Use<Report.SourceUsage.ExcelGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IExternalDossierReportProvider>().Use<ExternalDossierReportProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IExternalDossierNotificationSender>().Use<ExternalDossierNotificationSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IPublicationAccessReportExport>().Use<PublicationAccessReportExport>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<Report.PublicationAccess.IExcelGenerator>().Use<Report.PublicationAccess.ExcelGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IGeneralReportChartProvider>().Use<GeneralReportChartProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.General.IChartDataProvider>().Use<Report.General.ChartDataProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IGeneralReportResultParser>().Use<GeneralReportResultParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISourceUsageReportSender>().Use<SourceUsageReportSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISourceUsageReportExporter>().Use<SourceUsageReportExporter>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISourceUsageReportExportResultParser>().Use<SourceUsageReportExportResultParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISourceUsageReportExcelGenerator>().Use<SourceUsageReportExcelGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IUsageLogPublisherAndPublicationCache>().Use<UsageLogPublisherAndPublicationCache>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBookshopReportSender>().Use<BookshopReportSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBookshopReportExcelGenerator>().Use<BookshopReportExcelGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ICatalogUsageReportSender>().Use<CatalogUsageReportSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ICatalogUsageReportExcelGenerator>().Use<CatalogUsageReportExcelGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IUserSatisfactionScoreReportDataProvider>().Use<UserSatisfactionScoreReportDataProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.UserSatisfactionScore.IChartDataProvider>().Use<Report.UserSatisfactionScore.ChartDataProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.UserSatisfactionScore.IResultParser>().Use<Report.UserSatisfactionScore.ResultParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.UserSatisfactionScore.IExcelGenerator>().Use<Report.UserSatisfactionScore.ExcelGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IUserSatisfactionScoreReportSender>().Use<UserSatisfactionScoreReportSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IReportExportScheduleManager>().Use<ReportExportScheduleManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IScheduledReportSender>().Use<ScheduledReportSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the result sharing module.
        /// </summary>
        private void RegisterResultSharingModule()
        {
            For<IHtmlGenerator>().Use<HtmlGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IDocumentShare>().Use<DocumentShare>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAccessibleDocumentProvider>().Use<AccessibleDocumentProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        private void RegisterAccessCodeModule()
        {
            For<IInternalKnowhowAccessConfigReader>().Use<InternalKnowhowAccessConfigReader>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IInternalKnowhowAccessCodeProvider>().Use<InternalKnowhowAccessCodeProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAccessCodeProvider>().Use<AccessCodeProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAccessCodeOptimizer>().Use<AccessCodeOptimizer>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAccessCodePublicSourceMappingProvider>().Use<AccessCodePublicSourceMappingProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAccessCodeFilterGenerator>().Use<AccessCodeFilterGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAccessCodeFilterProvider>().Use<AccessCodeFilterProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the internal content module.
        /// </summary>
        private void RegisterInternalContentModule()
        {
            For<IDocumentTypeProvider>().Use<DocumentTypeProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IInternalContentProvider>().Use<InternalContentProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IInternalContentHelper>().Use<InternalContentHelper>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IInternalContentManagement>().Use<InternalContentManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the source module.
        /// </summary>
        private void RegisterSourceModule()
        {
            For<Source.ISourceListProvider>().Use<Source.SourceListProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ISourceDocumentIdProvider>().Use<SourceDocumentIdProvider>();
            For<IExcludePublicSourceAccessManagement>().Use<ExcludePublicSourceAccessManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IPublicSourceManagement>().Use<PublicSourceManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ISourceAccessRightChangeReportMailing>().Use<SourceAccessRightChangeReportMailing>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISourceAccessRightChangeReportProvider>().Use<SourceAccessRightChangeReportProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISourceAccessRightChangeProcessor>().Use<SourceAccessRightChangeProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IVisitedSourceLogger>().Use<VisitedSourceLogger>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the self service email suffix.
        /// </summary>
        private void RegisterSelfServiceEmailSuffix()
        {
            For<ISelfServiceEmailSuffix>().Use<SelfServiceEmailSuffix>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the company logger.
        /// </summary>
        private void RegisterCompanyLogger()
        {
            For<ICompanyLogger>().Use<CompanyLogger>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the cleanup logger.
        /// </summary>
        private void RegisterCleanupLogger()
        {
            For<ICleanupLogger>().Use<CleanupLogger>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the audit trail report module.
        /// </summary>
        private void RegisterAuditTrailReportModule()
        {
            For<IReportProvider>().Use<ReportProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ISearcher>().Use<Searcher>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IFilterGenerator>().Use<FilterGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IExporter>().Use<Exporter>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the publisher module.
        /// </summary>
        private void RegisterExternalDossierModule()
        {
            For<IExternalDossierReportProvider>().Use<ExternalDossierReportProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IExportExternalDossierReportProvider>().Use<ExportExternalDossierReportProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the access rights module.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterAccessRightsModule()
        {
            For<IAccessRightsProvider>().Use<AccessRightsProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IDigibiebAccessRightsManagement>().Use<DigibiebAccessRightsManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IUserLevelAccessRightManagement>().Use<UserLevelAccessRightManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ICompanyAccessRightsProvider>().Use<CompanyAccessRightsProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IUserAccessRightsProvider>().Use<UserAccessRightsProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAccessRightsProfileManagement>().Use<AccessRightsProfileManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IDigibiebAccessRightsProvider>().Use<DigibiebAccessRightsProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IUserLevelAccessRightsProvider>().Use<UserLevelAccessRightsProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAccessCodeRightsManagement>().Use<AccessCodeRightsManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IAccessCodeSubSiteMappingManagement>().Use<AccessCodeSubSiteMappingManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ILibraryAccessRightsManager>().Use<LibraryAccessRightsManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IBookContractManagement>().Use<BookContractManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBookContractReportGenerator>().Use<BookContractReportGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBookContractDocumentProvider>().Use<BookContractDocumentProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IContentApiAccessRightsManagement>().Use<ContentApiAccessRightsManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IContentApiAccessRightsProvider>().Use<ContentApiAccessRightsProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBookAccessManager>().Use<BookAccessManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBookContractMailSender>().Use<BookContractMailSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBookCollectionAccessManager>().Use<BookCollectionAccessManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the digibieb module.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterDigibiebModule()
        {
            For<IDigibiebManagement>().Use<DigibiebManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDigibiebExcelGenerator>().Use<DigibiebExcelGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDigibiebBookshopProvider>().Use<DigibiebBookshopProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDigibiebBookLicenseExtender>().Use<DigibiebBookLicenseExtender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDigibiebMailSender>().Use<DigibiebMailSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDigibiebBookPurchasedReporter>().Use<DigibiebBookPurchasedReporter>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDigibiebBookPurchasedReportGenerator>().Use<DigibiebBookPurchasedReportGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDigibiebPublisherBooksProvider>().Use<DigibiebPublisherBooksProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDigibiebAlertManager>().Use<DigibiebAlertManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDigibiebAlertManager>().Use<DigibiebAlertManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryAlertProvider>().Use<LibraryAlertProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryAlertReplayProvider>().Use<LibraryAlertReplayProvider>().Named("LibraryAlertReplayProvider").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).Ctor<ISearchExecutor>("searchExecutor").IsNamedInstance("LibraryAlertReplayExecutor").AlwaysUnique();
            For<ISearchExecutor>().Use<LibraryAlertExecutor>().Named("LibraryAlertModeExecutor").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryAlertModeExecutor>().Use<LibraryAlertModeExecutor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).Ctor<ISearchExecutor>("searchExecutor").IsNamedInstance("LibraryAlertModeExecutor").AlwaysUnique();
            For<IDigibiebNavigationParser>().Use<DigibiebNavigationParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryBookTitleSearcher>().Use<LibraryBookTitleSearcher>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDigibiebBookExporter>().Use<DigibiebBookExporter>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

        }

        /// <summary>
        /// Registers the crab module.
        /// </summary>
        private void RegisterCrabModule()
        {
            For<IIndexer>().Use<Indexer>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IMetadataProvider>().Use<MetadataProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the alert replay.
        /// </summary>
        private void RegisterAlertReplay()
        {
            For<IAlertReplay>().Use<AlertReplay>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the search profile module.
        /// </summary>
        private void RegisterSearchProfileModule()
        {
            For<IProvider>().Use<Provider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Search.Profile.ISearcher>().Use<Search.Profile.Searcher>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IParser>().Use<Parser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the RSS feed.
        /// </summary>
        private void RegisterRssFeed()
        {
            For<IHomepageRssFeedsManager>().Use<HomepageRssFeedsManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IRssFeedDownloader>().Use<RssFeedDownloader>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the features access.
        /// </summary>
        private void RegisterFeaturesAccess()
        {
            For<IFeatureAccessSettings>().Use<FeatureAccessSettings>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IFeatureAccessProvider>().Use<FeatureAccessProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the document visited.
        /// </summary>
        private void RegisterDocumentVisited()
        {
            For<IDocumentVisitedProvider>().Use<DocumentVisitedProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the dossier logger.
        /// </summary>
        private void RegisterDossierLogger()
        {
            For<IDossierLogger>().Use<DossierLogger>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Register impersonates the module.
        /// </summary>
        private void RegisterimpersonateModule()
        {
            For<IImpersonate>().Use<Impersonate>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the homepage widget module.
        /// </summary>
        private void RegisterHomepageWidgetModule()
        {
            For<IHomepageWidgetPositionManager>().Use<HomepageWidgetPositionManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IRecentlyOpenedDocumentsProvider>().Use<RecentlyOpenedDocumentsProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the visited source provider module.
        /// </summary>
        private void RegisterVisitedSourceProviderModule()
        {
            For<IVisitedSourceProvider>().Use<VisitedSourceProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the document option.
        /// </summary>
        private void RegisterDocumentOption()
        {
            For<IDocumentOptionProvider>().Use<DocumentOptionProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the alert option.
        /// </summary>
        private void RegisterAlertOption()
        {
            For<IAlertOptionProvider>().Use<AlertOptionProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the custom filter option.
        /// </summary>
        private void RegisterCustomFilterOption()
        {
            For<ICustomFilterOptionProvider>().Use<CustomFilterOptionProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the dossier option.
        /// </summary>
        private void RegisterDossierOption()
        {
            For<IDossierOptionProvider>().Use<DossierOptionProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the dossier result option.
        /// </summary>
        private void RegisterDossierResultOption()
        {
            For<IDossierResultOptionProvider>().Use<DossierResultOptionProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the source option.
        /// </summary>
        private void RegisterSourceOption()
        {
            For<ISourceOptionProvider>().Use<SourceOptionProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the site statistics.
        /// </summary>
        private void RegisterSiteStatistics()
        {
            For<ISiteStatistics>().Use<SiteStatistics>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the content repository.
        /// </summary>
        private void RegisterContentRepository()
        {
            For<IContentProvider>().Use<ContentProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the sub dossier information provider.
        /// </summary>
        private void RegisterSubDossierInformationProvider()
        {
            For<ISubDossierInformationProvider>().Use<SubDossierInformationProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the feedback receiver.
        /// </summary>
        private void RegisterFeedbackReceiver()
        {
            For<IFeedbackReceiver>().Use<FeedbackReceiver>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the newsletter sender.
        /// </summary>
        private void RegisterNewsletterSender()
        {
            For<INewsletterSender>().Use<NewsletterSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the interesting term provider.
        /// </summary>
        private void RegisterInterestingTermProvider()
        {
            For<IInterestingTermProvider>().Use<InterestingTermProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the special feature module.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterSpecialFeatureModule()
        {
            For<ISpecialFeatureClient>().Use<SpecialFeatureClient>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISpecialFeatureReader>().Use<SpecialFeatureReader>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISpecialFeatureDataProvider>().Use<SpecialFeatureDataProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISpecialFeatureProvider>().Use<SpecialFeatureProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchExecutor>().Use<SpecialFeatureSearchExecutor>().Named("SpecialFeatureSearchExecutor").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISpecialFeatureDocumentInformationProvider>().Use<SpecialFeatureDocumentInformationProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISpecialFeatureNavigationProvider>().Use<SpecialFeatureNavigationProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISpecialFeatureSearchInformationProvider>().Use<SpecialFeatureSearchInformationProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISpecialFeatureSearchHelper>().Use<SpecialFeatureSearchHelper>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILawBrowserSpecialFeatureProvider>().Use<LawBrowserSpecialFeatureProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IParliamentSummaryProvider>().Use<ParliamentSummaryProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlternativePublicationProvider>().Use<AlternativePublicationProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAlternativePublicationSearcher>().Use<AlternativePublicationSearcher>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISpecialFeatureOptionProvider>().Use<SpecialFeatureOptionProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILawConversionServiceClient>().Use<LawConversionServiceClient>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILawConversionProvider>().Use<LawConversionProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILawConversionReader>().Use<LawConversionReader>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the company cleanup.
        /// </summary>
        private void RegisterCompanyCleanup()
        {
            For<ICleanupCompanies>().Use<CleanupCompanies>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IOwnershipChanger>().Use<OwnershipChanger>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICompanyCleanup>().Use<CompanyCleanup>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<IUserCleanup>().Use<UserCleanup>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
            For<ICleanupProvider>().Use<CleanupProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the feedback campaign.
        /// </summary>
        private void RegisterNpsFeedbackCampaign()
        {
            For<INpsFeedbackCampaignManager>().Use<NpsFeedbackCampaignManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the help center.
        /// </summary>
        private void RegisterHelpCenter()
        {
            For<ITopicManagement>().Use<TopicManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ITopicProvider>().Use<TopicProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISubtopicManagement>().Use<SubtopicManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IStepManagement>().Use<StepManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISubtopicProvider>().Use<SubtopicProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IStepProvider>().Use<StepProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IHelpCenterEmailProvider>().Use<HelpCenterEmailProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IHelpCenterHtmlGenerator>().Use<HelpCenterHtmlGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IFeedbackManagement>().Use<FeedbackManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IMicrosoftTeamsClient>().Use<MicrosoftTeamsClient>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>Registers the helpcenter feedback provider.</summary>
        private void RegisterHelpcenterFeedbackProvider()
        {
            For<IFeedbackProvider>().Use<FeedbackProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>Registers the usage log cleaner.</summary>
        private void RegisterUsageLogCleaner()
        {
            For<ILogCleaner>().Use<LogCleaner>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IUsageLogQueryProvider>().Use<UsageLogQueryProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISecurityLogQueryProvider>().Use<SecurityLogQueryProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the NPS dashboard.
        /// </summary>
        private void RegisterNpsDashboard()
        {
            For<INpsDashboardProvider>().Use<NpsDashboardProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<INpsQueryGenerator>().Use<NpsQueryGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the Language.
        /// </summary>
        private void RegisterLanguage()
        {
            For<ILanguageListProvider>().Use<LanguageListProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the library module.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterLibraryModule()
        {
            For<ILibraryBookManagement>().Use<LibraryBookManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryCatalogProvider>().Use<LibraryCatalogProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryCatalogManagement>().Use<LibraryCatalogManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryBookParser>().Use<LibraryBookParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryBookDataMismatchExcelGenerator>().Use<LibraryBookDataMismatchExcelGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryBookMismatchFinder>().Use<LibraryBookMismatchFinder>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryBookMismatchDataProvider>().Use<LibraryBookMismatchDataProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Library.IBookMetadataProvider>().Use<Library.BookMetadataProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryBookCollectionAccessManager>().Use<LibraryBookCollectionAccessManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryBookCollectionAccessProvider>().Use<LibraryBookCollectionAccessProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryCatalogExcelGenerator>().Use<LibraryCatalogExcelGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryBookPriceUpdater>().Use<LibraryBookPriceUpdater>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryCatalogTopicManagement>().Use<LibraryCatalogTopicManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryBookCacheManager>().Use<LibraryBookCacheManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryCatalogCheckInCheckoutManagement>().Use<LibraryCatalogCheckInCheckoutManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryCatalogManager>().Use<LibraryCatalogManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryCatalogHelper>().Use<LibraryCatalogHelper>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryCatalogDocumentIdUpdater>().Use<LibraryCatalogDocumentIdUpdater>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBookOrderManager>().Use<BookOrderManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the Nps campaign.
        /// </summary>
        private void RegisterNpsCampaign()
        {
            For<INpsCampaignDataProcessor>().Use<NpsCampaignDataProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<INpsCampaignManager>().Use<NpsCampaignManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<INpsCampaignStatisticManager>().Use<NpsCampaignStatisticManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<INpsCampaignProvider>().Use<NpsCampaignProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<INpsCampaignStatisticProvider>().Use<NpsCampaignStatisticProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IFeedbackCampaignProvider>().Use<FeedbackCampaignProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<INpsFeedbackCampaignReportUploader>().Use<NpsFeedbackCampaignReportUploader>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<INpsFeedbackCampaignReportGenerator>().Use<NpsFeedbackCampaignReportGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }


        /// <summary>
        /// Registers the campaign module.
        /// </summary>
        private void RegisterEmailCampaignModule()
        {
            For<ICampaignLogger>().Use<CampaignLogger>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
        }

        /// <summary>
        /// Registers the search report module.
        /// </summary>
        private void RegisterSearchReportModule()
        {
            For<Report.Search.IQueryGenerator>().Use<Report.Search.QueryGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchReportChartProvider>().Use<SearchReportChartProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchReportProvider>().Use<SearchReportProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.Search.IResultParser>().Use<Report.Search.ResultParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.Search.IExportResultParser>().Use<Report.Search.ExportResultParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchReportSender>().Use<SearchReportSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISearchReportExport>().Use<SearchReportExport>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.Search.IExcelGenerator>().Use<Report.Search.ExcelGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the automatic complete report module.
        /// </summary>
        private void RegisterAutoCompleteReportModule()
        {
            For<IAutoCompleteReportProvider>().Use<AutoCompleteReportProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAutoCompleteReportChartProvider>().Use<AutoCompleteReportChartProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.AutoComplete.IResultParser>().Use<Report.AutoComplete.ResultParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.AutoComplete.IQueryGenerator>().Use<Report.AutoComplete.QueryGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAutoCompleteReportExporter>().Use<AutoCompleteReportExporter>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<Report.AutoComplete.IExcelGenerator>().Use<Report.AutoComplete.ExcelGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAutoCompleteReportSender>().Use<AutoCompleteReportSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the integration module.
        /// </summary>
        private void RegisterIntegrationModule()
        {
            For<IJiraIssueJsonProvider>().Use<JiraIssueJsonProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IJiraManager>().Use<JiraManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the wolters kluwer access right synchronizer.
        /// </summary>
        /// <exception cref="System.NotImplementedException"></exception>
        private void RegisterWoltersKluwerAccessRightSynchronizer()
        {
            For<IWoltersKluwerAccessRightReportSender>().Use<WoltersKluwerAccessRightReportSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IWoltersKluwerAccessRightHelper>().Use<WoltersKluwerAccessRightHelper>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IWoltersKluwerAccessRightSynchronizer>().Use<WoltersKluwerAccessRightSynchronizer>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the library report module.
        /// </summary>
        private void RegisterLibraryReportModule()
        {
            For<ILibraryReportProvider>().Use<LibraryReportProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryReportParser>().Use<LibraryReportParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryReportQueryGenerator>().Use<LibraryReportQueryGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryReportChartDataProvider>().Use<LibraryReportChartDataProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryReportSender>().Use<LibraryReportSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryReportExcelGenerator>().Use<LibraryReportExcelGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryReportExporter>().Use<LibraryReportExporter>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ILibraryReportDataProvider>().Use<LibraryReportDataProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the catalog usage report module.
        /// </summary>
        public void RegisterCatalogUsageReportModule()
        {
            For<ICatalogUsageReportChartProvider>().Use<CatalogUsageReportChartProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ICatalogUsageReportQueryGenerator>().Use<CatalogUsageReportQueryGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ICatalogUsageReportParser>().Use<CatalogUsageReportParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the performance metric module.
        /// </summary>
        private void RegisterPerformanceMetricModule()
        {
            For<IPerformanceMetricProvider>().Use<PerformanceMetricProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IPerformanceMetricDetailManagement>().Use<PerformanceMetricDetailManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the highlighting module.
        /// </summary>
        private void RegisterHighlightingModule()
        {
            For<IHighlightingTermProvider>().Use<HighlightingTermProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the messaging module.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterMessagingModule()
        {
            For<IConnectionFactory>().Use<RabbitMqConnectionFactory>().Singleton();
            For<IEventProducer>().Use<EventProducer>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportSearchReportEvent>>().Use<ExportSearchReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportClassicApplicationUsageReportEvent>>().Use<ExportClassicApplicationUsageReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportClassicSourceUsageReportEvent>>().Use<ExportClassicSourceUsageReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportSourceUsageReportEvent>>().Use<ExportSourceUsageReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IEventHandler>().Use<ExportReportEventHandler>().Named("ExportReportEventHandler").Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IConsumer>().Use<ExportReportConsumer>().Named("ExportReportConsumer").Ctor<IEventHandler>("eventHandler").IsNamedInstance("ExportReportEventHandler").AlwaysUnique();
            For<IProcessor<ExportBookshopTransactionReportEvent>>().Use<ExportBookshopTransactionReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportBookshopReportEvent>>().Use<ExportBookshopReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportProductOverviewReportEvent>>().Use<ExportProductOverviewReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportLibraryBookTotalUsageReportEvent>>().Use<ExportLibraryBookTotalUsageReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportLibraryBookSalesStatisticsReportEvent>>().Use<ExportLibraryBookSalesStatisticsReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportUsersReportEvent>>().Use<ExportUsersReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportNpsReportEvent>>().Use<ExportNpsReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportWoltersKluwerCollectionsReportEvent>>().Use<ExportWoltersKluwerCollectionsReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportAutoCompleteReportEvent>>().Use<ExportAutoCompleteReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportCatalogUsageReportEvent>>().Use<ExportCatalogUsageReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportLibraryShopPurchaseReportEvent>>().Use<ExportLibraryShopPurchaseReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportBookshopTeacherQuestionnaireReportEvent>>().Use<ExportBookshopTeacherQuestionnaireReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportUserSatisfactionScoreReportEvent>>().Use<ExportUserSatisfactionScoreReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportSourceAccessRightsChangeReportEvent>>().Use<ExportSourceAccessRightsChangeReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportAlertOverviewReportEvent>>().Use<ExportAlertOverviewReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportDossierOverviewReportEvent>>().Use<ExportDossierOverviewReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProcessor<ExportUserActivityMetricsReportEvent>>().Use<ExportUserActivityMetricsReportEventProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the academic bookshop module.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterAcademicBookshopModule()
        {
            For<AcademicBookshop.Navigation.INavigationParser>().Use<AcademicBookshop.Navigation.NavigationParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBooksProvider>().Use<BooksProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBookshopMailSender>().Use<BookshopMailSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IMetadataUploader>().Use<MetadataUploader>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IUserLevelAccessRightsHelper>().Use<UserLevelAccessRightsHelper>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IOrderManager>().Use<OrderManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IOrderProvider>().Use<OrderProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<AcademicBookshop.IBookMetadataProvider>().Use<AcademicBookshop.BookMetadataProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IIntershopServiceInvoker>().Use<IntershopServiceInvoker>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IIntershopServiceClient>().Use<IntershopServiceClient>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBasketManager>().Use<BasketManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBasketProvider>().Use<BasketProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IPaymentServiceProvider>().Use<PaymentServiceProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IOrderManager>().Use<OrderManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBankProvider>().Use<BankProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IOrderHistoryProvider>().Use<OrderHistoryProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBookshopChartDataProvider>().Use<BookshopChartDataProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IResultParser>().Use<ResultParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ICheckoutLogger>().Use<CheckoutLogger>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IOpenAccessBooksProvider>().Use<OpenAccessBooksProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IOpenAccessBookManagement>().Use<OpenAccessBookManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IOpenAccessBookManager>().Use<OpenAccessBookManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBookPurchasedReporter>().Use<BookPurchasedReporter>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBookPurchasedReportGenerator>().Use<BookPurchasedReportGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IInternalBookPurchasedReporter>().Use<InternalBookPurchasedReporter>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBookPurchasedDataProvider>().Use<BookPurchasedDataProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBookPurchaseQuestionnaireManagement>().Use<BookPurchaseQuestionnaireManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IBookshopReportDataProvider>().Use<BookshopReportDataProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        private void RegisterNotificationModule()
        {
            For<INotificationProvider>().Use<NotificationProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<INotificationManager>().Use<NotificationManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ICleanupNotifications>().Use<CleanupNotifications>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the law conversion module.
        /// </summary>
        private void RegisterLawConversionModule()
        {
            For<ILawConversionManager>().Use<LawConversionManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the citation acknowledgment module.
        /// </summary>
        private void RegisterCitationAcknowledgementModule()
        {
            For<ICitationAcknowledgmentManager>().Use<CitationAcknowledgmentManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ICitationAcknowledgmentProcessor>().Use<CitationAcknowledgmentProcessor>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IAnnotatedDocumentGenerator>().Use<AnnotatedDocumentGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IPdfAnnotator>().Use<PdfAnnotator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ICitationDocumentCleaner>().Use<CitationDocumentCleaner>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ICitationEmailSender>().Use<CitationEmailSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the product overview report module.
        /// </summary>
        private void RegisterProductOverviewReportModule()
        {
            For<IProductOverviewDataProvider>().Use<ProductOverviewDataProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProductOverviewReportSender>().Use<ProductOverviewReportSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IProductOverviewReportExcelGenerator>().Use<ProductOverviewReportExcelGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the document annotation.
        /// </summary>
        private void RegisterDocumentAnnotation()
        {
            For<IDocumentAnnotationProvider>().Use<DocumentAnnotationProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDocumentAnnotationManagement>().Use<DocumentAnnotationManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the FTP module.
        /// </summary>
        private void RegisterFtpModule()
        {
            For<ISftpClient>().Use<SftpClient>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<ISftpUploader>().Use<SftpUploader>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the users report module.
        /// </summary>
        private void RegisterUsersReportModule()
        {
            For<IUsersReportChart>().Use<UsersReportChart>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IUsersReportParser>().Use<UsersReportParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IUsersReportQueryGenerator>().Use<UsersReportQueryGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IUsersReportChartProvider>().Use<UsersReportChartProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IUsersReportSender>().Use<UsersReportSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IUsersReportExporter>().Use<UsersReportExporter>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IUsersReportExcelGenerator>().Use<UsersReportExcelGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IUserActivityMetricsProvider>().Use<UserActivityMetricsProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the NPS report module.
        /// </summary>
        private void RegisterNpsReportModule()
        {
            For<INpsReportChartProvider>().Use<NpsReportChartProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<INpsReportChart>().Use<NpsReportChart>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<INpsReportSender>().Use<NpsReportSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<INpsReportExporter>().Use<NpsReportExporter>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<INpsReportExcelGenerator>().Use<NpsReportExcelGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<INpsReportDataProvider>().Use<NpsReportDataProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the wolters kluwer collections report module.
        /// </summary>
        private void RegisterWoltersKluwerCollectionsReportModule()
        {
            For<IWoltersKluwerCollectionsDataProvider>().Use<WoltersKluwerCollectionsDataProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IWoltersKluwerCollectionsReportExcelGenerator>().Use<WoltersKluwerCollectionsReportExcelGenerator>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IWoltersKluwerCollectionsReportSender>().Use<WoltersKluwerCollectionsReportSender>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the document annotation highlighted text module.
        /// </summary>
        private void RegisterDocumentAnnotationHighlightedTextModule()
        {
            For<IDocumentAnnotationHighlightedTextProvider>().Use<DocumentAnnotationHighlightedTextProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDocumentAnnotationHighlightedTextManagement>().Use<DocumentAnnotationHighlightedTextManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IDocumentAnnotationHighlightedTextPreviewProvider>().Use<DocumentAnnotationHighlightedTextPreviewProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        /// <summary>
        /// Registers the open ai module.
        /// </summary>
        private void RegisterOpenAIModule()
        {
            For<IChatResponseParser>().Use<ChatResponseParser>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IQueryAssistantService>().Use<QueryAssistantService>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IQueryAssistantManager>().Use<QueryAssistantManager>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IQueryAssistantConfigurationManagement>().Use<QueryAssistantConfigurationManagement>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
            For<IQueryAssistantConfigurationProvider>().Use<QueryAssistantConfigurationProvider>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
        }

        #endregion
    }
}