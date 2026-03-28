using LI.Core.Common.Constants;
using LI.ServiceProxy.AcademicBookshop;
using LI.ServiceProxy.AccessRights;
using LI.ServiceProxy.Awareness;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Digibieb;
using LI.ServiceProxy.Document;
using LI.ServiceProxy.Dossier;
using LI.ServiceProxy.General;
using LI.ServiceProxy.Health;
using LI.ServiceProxy.HelpCenter;
using LI.ServiceProxy.Language;
using LI.ServiceProxy.Library;
using LI.ServiceProxy.Logging;
using LI.ServiceProxy.Mail;
using LI.ServiceProxy.Messaging;
using LI.ServiceProxy.Nps;
using LI.ServiceProxy.PersonalHomepage;
using LI.ServiceProxy.PersonalHomepageTemplate;
using LI.ServiceProxy.Publisher;
using LI.ServiceProxy.Reports;
using LI.ServiceProxy.Search;
using LI.ServiceProxy.Settings;
using LI.ServiceProxy.User;
using StructureMap.Configuration.DSL;
using CustomFilterWidgetManagerServiceProxy = LI.ServiceProxy.PersonalHomepage.CustomFilterWidgetManagerServiceProxy;
using ICustomFilterWidgetManagerServiceProxy = LI.ServiceProxy.PersonalHomepage.ICustomFilterWidgetManagerServiceProxy;
using IPublisherServiceProxy = LI.ServiceProxy.Search.IPublisherServiceProxy;
using IPublisherSsoServiceProxy = LI.ServiceProxy.Company.IPublisherSsoServiceProxy;
using PublisherServiceProxy = LI.ServiceProxy.Search.PublisherServiceProxy;
using PublisherSsoServiceProxy = LI.ServiceProxy.Company.PublisherSsoServiceProxy;

namespace LI.ServiceProxy.Ioc
{
	/// <summary>
	/// Default registry class
	/// </summary>
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
	public class DefaultRegistry : Registry
	{
		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="DefaultRegistry"/> class.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		public DefaultRegistry()
		{
			#region General

			For<IExpiryCacheServiceProxy>().Use<ExpiryCacheServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ISubSiteServiceProxy>().Use<SubSiteServiceProxy>();

			#endregion

			#region Awareness

			For<IAlertServiceProxy>().Use<AlertServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);

			#endregion

			#region Content

			For<IFeedbackServiceProxy>().Use<FeedbackServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IStatisticsServiceProxy>().Use<StatisticsServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IWebContentServiceProxy>().Use<WebContentServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<INewsManagementServiceProxy>().Use<NewsManagementServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IWebsiteTourServiceProxy>().Use<WebsiteTourServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IInternalContentServiceProxy>().Use<InternalContentServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

			#endregion

			#region Company

			For<ICompanyManagementServiceProxy>().Use<CompanyManagementServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ICompanySettingManagementServiceProxy>().Use<CompanySettingManagementServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IExternalDossierEmailDomainWhitelistManagementServiceProxy>().Use<ExternalDossierEmailDomainWhitelistManagementServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ICompanySsoServiceProxy>().Use<CompanySsoServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IPublisherSsoServiceProxy>().Use<PublisherSsoServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ISsoSamlManagementServiceProxy>().Use<SsoSamlManagementServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IPublisherContractManagementServiceProxy>().Use<PublisherContractManagementServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);

			#endregion

			#region Dossier

			For<IDossierManagementServiceProxy>().Use<DossierManagementServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<INoteServiceProxy>().Use<NoteServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ISubDossierServiceProxy>().Use<SubDossierServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<INewsletterServiceProxy>().Use<NewsletterServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IDossierNoteStatusUpdaterServiceProxy>().Use<DossierNoteStatusUpdaterServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<ICitationServiceProxy>().Use<CitationServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

			#endregion

			#region User

			For<IAuthenticationServiceProxy>().Use<AuthenticationServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IUserManagementServiceProxy>().Use<UserManagementServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IUserSettingServiceProxy>().Use<UserSettingServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IUserPreferencesServiceProxy>().Use<UserPreferencesServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IPasswordGeneratorServiceProxy>().Use<PasswordGeneratorServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IUserDepartmentAutoCompleteServiceProxy>().Use<UserDepartmentAutoCompleteServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IUserFunctionAreaAutoCompleteServiceProxy>().Use<UserFunctionAreaAutoCompleteServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IUserStatusHandlerServiceProxy>().Use<UserStatusHandlerServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IApiSecretKeyRegistrationHandlerServiceProxy>().Use<ApiSecretKeyRegistrationHandlerServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IAutoLoginTokenServiceProxy>().Use<AutoLoginTokenServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

			#endregion

			#region Logging

			For<ILoggingServiceProxy>().Use<LoggingServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);

			#endregion

			#region Search

			For<IResultServiceProxy>().Use<ResultServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ISourceServiceProxy>().Use<SourceServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ICustomFilterServiceProxy>().Use<CustomFilterServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ILawAreaServiceProxy>().Use<LawAreaServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ISourceTypeServiceProxy>().Use<SourceTypeServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IPublisherServiceProxy>().Use<PublisherServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IAccessCodeServiceProxy>().Use<AccessCodeServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ITextSearchServiceProxy>().Use<TextSearchServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IProfileServiceProxy>().Use<ProfileServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IDossierSearchServiceProxy>().Use<DossierSearchServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<ITermSuggestionServiceProxy>().Use<TermSuggestionServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<ISpecialFeatureSearchServiceProxy>().Use<SpecialFeatureSearchServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IAutoCompleteDataServiceProxy>().Use<AutoCompleteDataServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

			#endregion

			#region Personal Home page

			For<IRssServiceProxy>().Use<RssServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IDossierServiceProxy>().Use<DossierServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IAwarenessServiceProxy>().Use<AwarenessServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IHomepageSourceServiceProxy>().Use<HomepageSourceServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ISuggestionServiceProxy>().Use<SuggestionServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IHomepageNewsServiceProxy>().Use<HomepageNewsServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IHomepageKnowhowServiceProxy>().Use<HomepageKnowhowServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<ICustomFilterWidgetManagerServiceProxy>().Use<CustomFilterWidgetManagerServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ICustomLinkServiceProxy>().Use<CustomLinkServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IHomepageLibraryCatalogServiceProxy>().Use<HomepageLibraryCatalogServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IRecentlyOpenedDocumentsProviderServiceProxy>().Use<RecentlyOpenedDocumentsProviderServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);

			#endregion

			#region Health Check

			For<IHealthServiceProxy>().Use<HealthServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);

			#endregion

			#region Knowhow

			For<IKnowhowManagementServiceProxy>().Use<KnowhowManagementServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);

			#endregion

			#region Personal Home page Template

			For<IHomepageTemplateDossierServiceProxy>().Use<HomepageTemplateDossierServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IHomepageTemplateRssServiceProxy>().Use<HomepageTemplateRssServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IHomepageTemplateCustomLinkProxy>().Use<HomepageTemplateCustomLinkProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IHomepageTemplateCustomFilterServiceProxy>().Use<HomepageTemplateCustomFilterServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IHomepageTemplateAwarenessServiceProxy>().Use<HomepageTemplateAwarenessServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IHomepageTemplateSourceServiceProxy>().Use<HomepageTemplateSourceServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IHomepageTemplateServiceProxy>().Use<HomepageTemplateServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IHomepageTemplateRssServiceProxy>().Use<HomepageTemplateRssServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IHomepageTemplateCustomFilterServiceProxy>().Use<HomepageTemplateCustomFilterServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);

			#endregion

			#region PublisherSso

			For<Publisher.IPublisherSsoServiceProxy>().Use<Publisher.PublisherSsoServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);

			#endregion

			#region Content

			For<ITextContentManagementServiceProxy>().Use<TextContentManagementServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);

			#endregion

			#region Mail

			For<IEmailPlaceholderManagementServiceProxy>().Use<EmailPlaceholderManagementServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IEmailTemplateManagementServiceProxy>().Use<EmailTemplateManagementServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IResultSenderServiceProxy>().Use<ResultSenderServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);

			#endregion

			#region Reports

			For<IDossierOverviewProxy>().Use<DossierOverviewProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IAlertOverviewProxy>().Use<AlertOverviewProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IInvoiceOverviewServiceProxy>().Use<InvoiceOverviewServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IDefaultCriteriaProviderServiceProxy>().Use<DefaultCriteriaProviderServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IDepartmentAndFunctionAreaListProviderServiceProxy>().Use<DepartmentAndFunctionAreaListProviderServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IPublisherAndPublicationListProviderServiceProxy>().Use<PublisherAndPublicationListProviderServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IApplicationUsageReportServiceProxy>().Use<ApplicationUsageReportServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IUserVisitReportServiceProxy>().Use<UserVisitReportServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ISourceUsageReportServiceProxy>().Use<SourceUsageReportServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IAuditTrailReportServiceProxy>().Use<AuditTrailReportServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IExternalDossierOverviewProxy>().Use<ExternalDossierOverviewProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IPublicationAccessProxy>().Use<PublicationAccessProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ISearchReportServiceProxy>().Use<SearchReportServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IAutoCompleteReportServiceProxy>().Use<AutoCompleteReportServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IGeneralReportServiceProxy>().Use<GeneralReportServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ILibraryReportServiceProxy>().Use<LibraryReportServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ICatalogUsageReportServiceProxy>().Use<CatalogUsageReportServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IProductOverviewReportServiceProxy>().Use<ProductOverviewReportServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IUsersReportServiceProxy>().Use<UsersReportServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IWoltersKluwerCollectionsReportsServiceProxy>().Use<WoltersKluwerCollectionsReportServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IUserSatisfactionScoreReportServiceProxy>().Use<UserSatisfactionScoreReportServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IReportExportScheduleServiceProxy>().Use<ReportExportScheduleServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

			#endregion

			#region Document

			For<IFallbackSettingServiceProxy>().Use<FallbackSettingServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IDocumentPreviewServiceProxy>().Use<DocumentPreviewServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IAnnotationServiceProxy>().Use<AnnotationServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IDocumentInformationServiceProxy>().Use<DocumentInformationServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IAutoLogOnTokenVerificationServiceProxy>().Use<AutoLogOnTokenVerificationServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IBookReadingLockServiceProxy>().Use<BookReadingLockServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IScopedSearcherServiceProxy>().Use<ScopedSearcherServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IDocumentBookmarkServiceProxy>().Use<DocumentBookmarkServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IDocumentViewLoggerServiceProxy>().Use<DocumentViewLoggerServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);

			#endregion

			#region Source

			For<Source.ISourceServiceProxy>().Use<Source.SourceServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<Source.IExcludePublicSourceAccessManagementServiceProxy>().Use<Source.ExcludePublicSourceAccessManagementServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<Source.IPublicSourceManagementServiceProxy>().Use<Source.PublicSourceManagementServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<Source.IVisitedSourceLoggerServiceProxy>().Use<Source.VisitedSourceLoggerServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<Source.ISourceAccessRightChangeReportServiceProxy>().Use<Source.SourceAccessRightChangeReportServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<Source.IThumbnailProviderServiceProxy>().Use<Source.ThumbnailProviderServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);

			#endregion

			#region Publisher

			For<Publisher.IPublisherServiceProxy>().Use<Publisher.PublisherServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ICustomerSubscriptionServiceProxy>().Use<CustomerSubscriptionServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);

			#endregion

			#region AccessRight

			For<IAccessCodeRightsServiceProxy>().Use<AccessCodeRightsServiceProxy>();
			For<IAccessRightsProfileManagementServiceProxy>().Use<AccessRightsProfileManagementServiceProxy>();
			For<IAccessCodeSubSiteMappingManagementServiceProxy>().Use<AccessCodeSubSiteMappingManagementServiceProxy>();
			For<IDigibiebAccessCodeRightsServiceProxy>().Use<DigibiebAccessCodeRightsServiceProxy>();
			For<IUserLevelAccessRightServiceProxy>().Use<UserLevelAccessRightServiceProxy>().AlwaysUnique();
			For<IContentApiAccessRightsServiceProxy>().Use<ContentApiAccessRightsServiceProxy>().AlwaysUnique();

			#endregion

			#region Document

			For<ILocalContentProviderServiceProxy>().Use<LocalContentProviderServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IAccessCheckerServiceProxy>().Use<AccessCheckerServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IDocumentSearcherServiceProxy>().Use<DocumentSearcherServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

			#endregion

			#region FeaturesSetting

			For<IFeatureAccessSettingsServiceProxy>().Use<FeatureAccessSettingsServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);

			#endregion

			#region BatchJob

			For<IBatchJobServiceProxy>().Use<BatchJobServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

			#endregion

			#region DocumentVisited

			For<IDocumentVisitedServiceProxy>().Use<DocumentVisitedServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);

			#endregion

			#region DocumentOption

			For<IDocumentOptionServiceProxy>().Use<DocumentOptionServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);

			#endregion

			#region HomepageWidgetPosition

			For<IHomepageWidgetPositionServiceProxy>().Use<HomepageWidgetPositionServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<IHomepageWidgetTemplatePositionServiceProxy>().Use<HomepageWidgetTemplatePositionServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

			#endregion

			#region Digibieb

			For<IDigibiebManagementServiceProxy>().Use<DigibiebManagementServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ILibraryAlertManagerServiceProxy>().Use<LibraryAlertManagerServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ILibraryCreditServiceProxy>().Use<LibraryCreditServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<ILibraryBookManagementServiceProxy>().Use<LibraryBookManagementServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ILibraryAlertServiceProxy>().Use<LibraryAlertServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);
			For<ILibraryBookCollectionServiceProxy>().Use<LibraryBookCollectionServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode);

			#endregion

			#region Nps

			For<INpsFeedbackCampaignServiceProxy>().Use<NpsFeedbackCampaignServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<INpsDashboardServiceProxy>().Use<NpsDashboardServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<INpsReportServiceProxy>().Use<NpsReportServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

			#endregion

			#region HelpCenter

			For<ITopicServiceProxy>().Use<TopicServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<ISubtopicServiceProxy>().Use<SubtopicServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IStepServiceProxy>().Use<StepServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IHelpCenterFeedbackServiceProxy>().Use<HelpCenterFeedbackServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

			#endregion

			#region Library

			For<ILibraryCatalogServiceProxy>().Use<LibraryCatalogServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<ILibraryBookCollectionServiceProxy>().Use<LibraryBookCollectionServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

			#endregion

			#region Language

			For<ILanguageServiceProxy>().Use<LanguageServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

			#endregion

			#region AcademicBookshop

			For<IBasketServiceProxy>().Use<BasketServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IBookshopOrderServiceProxy>().Use<BookshopOrderServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IBooksProviderServiceProxy>().Use<BooksProviderServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IShoppingCartServiceProxy>().Use<ShoppingCartServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IBasketServiceProxy>().Use<BasketServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IBankProviderServiceProxy>().Use<BankProviderServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IOrderManagementServiceProxy>().Use<OrderManagementServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IBookshopReportServiceProxy>().Use<BookshopReportServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IOrderHistoryProviderServiceProxy>().Use<OrderHistoryProviderServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<ICheckoutServiceProxy>().Use<CheckoutServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();
			For<IOpenAccessBookServiceProxy>().Use<OpenAccessBookServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

			#endregion

			#region Messaging

			For<INotificationServiceProxy>().Use<NotificationServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

			#endregion

			#region LawConversion

			For<ILawConversionServiceProxy>().Use<LawConversionServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

			#endregion

			#region Decaf

			For<IDecafInformationServiceProxy>().Use<DecafInformationServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

			#endregion

			#region DocumentAnnotation

			For<IDocumentAnnotationServiceProxy>().Use<DocumentAnnotationServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

			#endregion

			#region DocumentAnnotationHighlightedText

			For<IDocumentAnnotationHighlightedTextServiceProxy>().Use<DocumentAnnotationHighlightedTextServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

			#endregion

			#region QueryAssistant

			For<IQueryAssistantServiceProxy>().Use<QueryAssistantServiceProxy>().Ctor<string>().Is(SubSiteCode.DefaultSubSiteCode).AlwaysUnique();

			#endregion
		}

		#endregion
	}
}
