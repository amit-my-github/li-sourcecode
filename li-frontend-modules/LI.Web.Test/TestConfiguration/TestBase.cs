using LI.Configuration.Web;
using LI.Core.FileUpload;
using LI.Core.IO;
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
using LI.ServiceProxy.Nps;
using LI.ServiceProxy.PersonalHomepage;
using LI.ServiceProxy.PersonalHomepageTemplate;
using LI.ServiceProxy.Reports;
using LI.ServiceProxy.Search;
using LI.ServiceProxy.Settings;
using LI.ServiceProxy.Source;
using LI.ServiceProxy.User;
using LI.Web.Core.CrabHandler;
using LI.Web.Core.Features;
using LI.Web.Core.General;
using LI.Web.Core.HealthCheck;
using LI.Web.Core.Library;
using LI.Web.Core.Services;
using LI.Web.Test.Common;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.Mvc;
using ICustomFilterServiceProxy = LI.ServiceProxy.Search.ICustomFilterServiceProxy;
using IPublisherServiceProxy = LI.ServiceProxy.Search.IPublisherServiceProxy;
using IPublisherSsoServiceProxy = LI.ServiceProxy.Publisher.IPublisherSsoServiceProxy;
using ISourceServiceProxy = LI.ServiceProxy.Search.ISourceServiceProxy;
using IWebDavRequestHandler = LI.Web.Core.Library.IWebDavRequestHandler;

namespace LI.Web.Test.TestConfiguration
{
	/// <summary>
	/// Test base class
	/// </summary>
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
	public abstract class TestBase
	{
		#region Properties

		/// <summary>
		/// Gets or sets the application setting manager mock.
		/// </summary>
		/// <value>
		/// The application setting manager mock.
		/// </value>
		protected IAppSettingManager MockAppSettingManager { get; set; }

		/// <summary>
		/// Gets or sets the mock sub site service proxy.
		/// </summary>
		/// <value>
		/// The mock sub site service proxy.
		/// </value>
		protected ISubSiteServiceProxy MockSubSiteServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock web content service proxy.
		/// </summary>
		/// <value>
		/// The mock web content service proxy.
		/// </value>
		protected IWebContentServiceProxy MockWebContentServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock feedback service proxy.
		/// </summary>
		/// <value>
		/// The mock feedback service proxy.
		/// </value>
		protected IFeedbackServiceProxy MockFeedbackServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock Trial Subscription Service Proxy.
		/// </summary>
		/// <value>
		/// The mock Trial Subscription Service Proxy.
		/// </value>
		protected IUserSettingServiceProxy MockUserSettingServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock user management service proxy.
		/// </summary>
		/// <value>
		/// The mock user management service proxy.
		/// </value>
		protected IUserManagementServiceProxy MockUserManagementServiceProxy { get; set; }


		/// <summary>
		/// Gets or sets the mock authentication service proxy.
		/// </summary>
		/// <value>
		/// The mock authentication service proxy.
		/// </value>
		protected IAuthenticationServiceProxy MockAuthenticationServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock logging manager.
		/// </summary>
		/// <value>
		/// The mock logging manager.
		/// </value>
		protected ILoggingManager MockLoggingManager { get; set; }

		/// <summary>
		/// Gets or sets the mock logging service proxy.
		/// </summary>
		/// <value>
		/// The mock logging service proxy.
		/// </value>
		protected ILoggingServiceProxy MockLoggingServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock expiry cache service proxy.
		/// </summary>
		/// <value>
		/// The mock expiry cache service proxy.
		/// </value>
		protected IExpiryCacheServiceProxy MockExpiryCacheServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock result service proxy.
		/// </summary>
		/// <value>
		/// The mock result service proxy.
		/// </value>
		protected IResultServiceProxy MockResultServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock result sender service proxy.
		/// </summary>
		/// <value>
		/// The mock result sender service proxy.
		/// </value>
		protected IResultSenderServiceProxy MockResultSenderServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock dossier management service proxy.
		/// </summary>
		/// <value>
		/// The mock dossier management service proxy.
		/// </value>
		protected IDossierManagementServiceProxy MockDossierManagementServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock custom filter service proxy.
		/// </summary>
		/// <value>
		/// The mock custom filter service proxy.
		/// </value>
		protected ICustomFilterServiceProxy MockCustomFilterServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock sub dossier service proxy.
		/// </summary>
		/// <value>
		/// The mock sub dossier service proxy.
		/// </value>
		protected ISubDossierServiceProxy MockSubDossierServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock alert service proxy.
		/// </summary>
		/// <value>
		/// The mock alert service proxy.
		/// </value>
		protected IAlertServiceProxy MockAlertServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock alert service proxy.
		/// </summary>
		/// <value>
		/// The mock alert service proxy.
		/// </value>
		protected INoteServiceProxy MockNoteServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock search source service proxy.
		/// </summary>
		/// <value>
		/// The mock search source service proxy.
		/// </value>
		protected ISourceServiceProxy MockSearchSourceServiceProxy { get; set; }

		/// <summary>
		/// Gets the mock HTTP context base.
		/// </summary>
		/// <value>
		/// The mock HTTP context base.
		/// </value>
		protected static HttpContextBase MockHttpContextBase
		{
			get { return Controllers.HttpContextBaseMock.Default; }
		}

		/// <summary>
		/// Gets or sets the mock homepage news service proxy.
		/// </summary>
		/// <value>
		/// The mock homepage news service proxy.
		/// </value>
		protected IHomepageNewsServiceProxy MockHomepageNewsServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock dossier service proxy.
		/// </summary>
		/// <value>
		/// The mock dossier service proxy.
		/// </value>
		protected IDossierServiceProxy MockDossierServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock homepage source service proxy.
		/// </summary>
		/// <value>
		/// The mock homepage source service proxy.
		/// </value>
		protected IHomepageSourceServiceProxy MockHomepageSourceServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock RSS service proxy.
		/// </summary>
		/// <value>
		/// The mock RSS service proxy.
		/// </value>
		protected IRssServiceProxy MockRssServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock awareness service proxy.
		/// </summary>
		/// <value>
		/// The mock awareness service proxy.
		/// </value>
		protected IAwarenessServiceProxy MockAwarenessServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock suggestion service proxy.
		/// </summary>
		/// <value>
		/// The mock suggestion service proxy.
		/// </value>
		protected ISuggestionServiceProxy MockSuggestionServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock health check service proxy.
		/// </summary>
		/// <value>
		/// The mock health check service proxy.
		/// </value>
		protected IHealthServiceProxy MockHealthCheckServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock document open service manager.
		/// </summary>
		/// <value>
		/// The mock document open service manager.
		/// </value>
		protected IDocumentOpenServiceManager MockDocumentOpenServiceManager { get; set; }

		/// <summary>
		/// Gets or sets the mock build information reader.
		/// </summary>
		/// <value>
		/// The mock build information reader.
		/// </value>
		protected IBuildInfoReader MockBuildInfoReader { get; set; }

		/// <summary>
		/// Gets or sets the mock newsletter service proxy.
		/// </summary>
		/// <value>
		/// The mock newsletter service proxy.
		/// </value>
		protected INewsletterServiceProxy MockNewsletterServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock user preferences service proxy.
		/// </summary>
		/// <value>
		/// The mock user preferences service proxy.
		/// </value>
		protected IUserPreferencesServiceProxy MockUserPreferencesServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock homepage template dossier service proxy.
		/// </summary>
		/// <value>
		/// The mock homepage template dossier service proxy.
		/// </value>
		protected IHomepageTemplateDossierServiceProxy MockHomepageTemplateDossierServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock homepage template service proxy.
		/// </summary>
		/// <value>
		/// The mock homepage template service proxy.
		/// </value>
		protected IHomepageTemplateServiceProxy MockHomepageTemplateServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock homepage template source service proxy.
		/// </summary>
		/// <value>
		/// The mock homepage template source service proxy.
		/// </value>
		protected IHomepageTemplateSourceServiceProxy MockHomepageTemplateSourceServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock homepage template awareness service proxy.
		/// </summary>
		/// <value>
		/// The mock homepage template awareness service proxy.
		/// </value>
		protected IHomepageTemplateAwarenessServiceProxy MockHomepageTemplateAwarenessServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock company management service proxy.
		/// </summary>
		/// <value>
		/// The mock company management service proxy.
		/// </value>
		protected ICompanyManagementServiceProxy MockCompanyManagementServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock knowhow management service proxy.
		/// </summary>
		/// <value>
		/// The mock knowhow management service proxy.
		/// </value>
		protected IKnowhowManagementServiceProxy MockKnowhowManagementServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock company setting service proxy.
		/// </summary>
		/// <value>
		/// The mock company setting service proxy.
		/// </value>
		protected ICompanySettingManagementServiceProxy MockCompanySettingServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock web-site text management service proxy.
		/// </summary>
		/// <value>
		/// The mock web-site text management service proxy.
		/// </value>
		protected ITextContentManagementServiceProxy MockWebsiteTextContentManagementServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock user department automatic complete service proxy.
		/// </summary>
		/// <value>
		/// The mock user department automatic complete service proxy.
		/// </value>
		protected IUserDepartmentAutoCompleteServiceProxy MockUserDepartmentAutoCompleteServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock user function area automatic complete service proxy.
		/// </summary>
		/// <value>
		/// The mock user function area automatic complete service proxy.
		/// </value>
		protected IUserFunctionAreaAutoCompleteServiceProxy MockUserFunctionAreaAutoCompleteServiceProxy { get; set; }


		/// <summary>
		/// Gets or sets the mock password generator service proxy.
		/// </summary>
		/// <value>
		/// The mock password generator service proxy.
		/// </value>
		protected IPasswordGeneratorServiceProxy MockPasswordGeneratorServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock user status handler service proxy.
		/// </summary>
		/// <value>
		/// The mock user status handler service proxy.
		/// </value>
		protected IUserStatusHandlerServiceProxy MockUserStatusHandlerServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock API secret key registration handler service proxy.
		/// </summary>
		/// <value>
		/// The mock API secret key registration handler service proxy.
		/// </value>
		protected IApiSecretKeyRegistrationHandlerServiceProxy MockApiSecretKeyRegistrationHandlerServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock email placeholder service proxy.
		/// </summary>
		/// <value>
		/// The mock email placeholder service proxy.
		/// </value>
		protected IEmailPlaceholderManagementServiceProxy MockEmailPlaceholderServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock email template management service proxy.
		/// </summary>
		/// <value>
		/// The mock email template management service proxy.
		/// </value>
		protected IEmailTemplateManagementServiceProxy MockEmailTemplateServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock publisher sso service proxy.
		/// </summary>
		/// <value>
		/// The mock publisher sso service proxy.
		/// </value>
		protected IPublisherSsoServiceProxy MockPublisherSsoServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock fallback setting service proxy.
		/// </summary>
		/// <value>
		/// The mock fallback setting service proxy.
		/// </value>
		protected IFallbackSettingServiceProxy MockFallbackSettingServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock news management service proxy.
		/// </summary>
		/// <value>
		/// The mock news management service proxy.
		/// </value>
		protected INewsManagementServiceProxy MockNewsManagementServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock access code service proxy.
		/// </summary>
		/// <value>
		/// The mock access code service proxy.
		/// </value>
		protected IAccessCodeServiceProxy MockAccessCodeServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock dossier overview report proxy.
		/// </summary>
		/// <value>
		/// The mock dossier overview report proxy.
		/// </value>
		protected IDossierOverviewProxy MockDossierOverviewReportProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock invoice overview report service proxy.
		/// </summary>
		/// <value>
		/// The mock invoice overview report service proxy.
		/// </value>
		protected IInvoiceOverviewServiceProxy MockInvoiceOverviewReportServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock alert overview report service proxy.
		/// </summary>
		/// <value>
		/// The mock alert overview report service proxy.
		/// </value>
		protected IAlertOverviewProxy MockAlertOverviewReportServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock external dossier email domain whitelist management service proxy.
		/// </summary>
		/// <value>
		/// The mock external dossier email domain whitelist management service proxy.
		/// </value>
		protected IExternalDossierEmailDomainWhitelistManagementServiceProxy MockExternalDossierEmailDomainWhitelistManagementServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock default criteria provider service proxy.
		/// </summary>
		/// <value>
		/// The mock default criteria provider service proxy.
		/// </value>
		protected IDefaultCriteriaProviderServiceProxy MockDefaultCriteriaProviderServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock applicationusage report service proxy.
		/// </summary>
		/// <value>
		/// The mock applicationusage report service proxy.
		/// </value>
		protected IApplicationUsageReportServiceProxy MockApplicationUsageReportServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock sourceusage report service proxy.
		/// </summary>
		/// <value>
		/// The mock sourceusage report service proxy.
		/// </value>
		protected ISourceUsageReportServiceProxy MockSourceUsageReportServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock department and function provider service proxy.
		/// </summary>
		/// <value>
		/// The mock department and function provider service proxy.
		/// </value>
		protected IDepartmentAndFunctionAreaListProviderServiceProxy MockDepartmentAndFunctionProviderServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock publisher and publication list provider service proxy.
		/// </summary>
		/// <value>
		/// The mock publisher and publication list provider service proxy.
		/// </value>
		protected IPublisherAndPublicationListProviderServiceProxy MockPublisherAndPublicationListProviderServiceProxy { get; set; }

		///<summary>
		/// Gets or sets the mock law area service proxy.
		/// </summary>
		/// <value>
		/// The mock law area service proxy.
		/// </value>
		protected ILawAreaServiceProxy MockLawAreaServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock publisher service proxy.
		/// </summary>
		/// <value>
		/// The mock publisher service proxy.
		/// </value>
		protected IPublisherServiceProxy MockPublisherServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock publishers service proxy.
		/// </summary>
		/// <value>
		/// The mock publishers service proxy.
		/// </value>
		protected ServiceProxy.Publisher.IPublisherServiceProxy MockPublishersServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock source type service proxy.
		/// </summary>
		/// <value>
		/// The mock source type service proxy.
		/// </value>
		protected ISourceTypeServiceProxy MockSourceTypeServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock source service proxy.
		/// </summary>
		/// <value>
		/// The mock source service proxy.
		/// </value>
		protected ServiceProxy.Source.ISourceServiceProxy MockSourceServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock file wrapper.
		/// </summary>
		/// <value>
		/// The mock file wrapper.
		/// </value>
		protected IFileWrapper MockFileWrapper { get; set; }

		/// <summary>
		/// Gets or sets the mock audit trail report service proxy.
		/// </summary>
		/// <value>
		/// The mock audit trail report service proxy.
		/// </value>
		protected IAuditTrailReportServiceProxy MockAuditTrailReportServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock external dossier overview proxy.
		/// </summary>
		/// <value>
		/// The mock external dossier overview proxy.
		/// </value>
		protected IExternalDossierOverviewProxy MockExternalDossierOverviewProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock customer sso service proxy.
		/// </summary>
		/// <value>
		/// The mock customer sso service proxy.
		/// </value>
		protected ICompanySsoServiceProxy MockCustomerSsoServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock access rights service proxy.
		/// </summary>
		/// <value>
		/// The mock access rights service proxy.
		/// </value>
		protected IAccessCodeRightsServiceProxy MockAccessRightsServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock user level access right service proxy.
		/// </summary>
		/// <value>
		/// The mock user level access right service proxy.
		/// </value>
		protected IUserLevelAccessRightServiceProxy MockUserLevelAccessRightServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock access rights profile management service proxy.
		/// </summary>
		/// <value>
		/// The mock access rights profile management service proxy.
		/// </value>
		protected IAccessRightsProfileManagementServiceProxy MockAccessRightsProfileManagementServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock comapny publisher sso service proxy.
		/// </summary>
		/// <value>
		/// The mock comapny publisher sso service proxy.
		/// </value>
		protected ServiceProxy.Company.IPublisherSsoServiceProxy MockCompanyPublisherSsoServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the sso saml management service proxy.
		/// </summary>
		/// <value>
		/// The sso saml management service proxy.
		/// </value>
		protected ISsoSamlManagementServiceProxy MockSsoSamlManagementServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock annotation service proxy.
		/// </summary>
		/// <value>
		/// The mock annotation service proxy.
		/// </value>
		protected IAnnotationServiceProxy MockAnnotationServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock exclude public source access management service proxy.
		/// </summary>
		/// <value>
		/// The mock exclude public source access management service proxy.
		/// </value>
		protected IExcludePublicSourceAccessManagementServiceProxy MockExcludePublicSourceAccessManagementServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock public source management service proxy.
		/// </summary>
		/// <value>
		/// The mock public source management service proxy.
		/// </value>
		protected IPublicSourceManagementServiceProxy MockPublicSourceManagementServiceProxy { get; set; }

		/// <summary>
		/// Gets the mock publication access service proxy.
		/// </summary>
		/// <value>
		/// The mock publication access service proxy.
		/// </value>
		protected IPublicationAccessProxy MockPublicationAccessServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock publisher contract management service proxy.
		/// </summary>
		/// <value>
		/// The mock publisher contract management service proxy.
		/// </value>
		protected IPublisherContractManagementServiceProxy MockPublisherContractManagementServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock access code sub site mapping management service proxy.
		/// </summary>
		/// <value>
		/// The mock access code sub site mapping management service proxy.
		/// </value>
		protected IAccessCodeSubSiteMappingManagementServiceProxy MockAccessCodeSubSiteMappingManagementServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock features setting service proxy.
		/// </summary>
		/// <value>
		/// The mock features setting service proxy.
		/// </value>
		protected IFeatureAccessSettingsServiceProxy MockFeaturesSettingServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock visited source logger service.
		/// </summary>
		/// <value>
		/// The mock visited source logger service.
		/// </value>
		protected IVisitedSourceLoggerServiceProxy MockVisitedSourceLoggerService { get; set; }

		/// <summary>
		/// Gets or sets the mock feature.
		/// </summary>
		/// <value>
		/// The mock feature.
		/// </value>
		protected IFeature MockFeature { get; set; }

		/// <summary>
		/// Gets or sets the mock website tour service proxy.
		/// </summary>
		/// <value>
		/// The mock website tour service proxy.
		/// </value>
		protected IWebsiteTourServiceProxy MockWebsiteTourServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock digibieb access code rights service proxy.
		/// </summary>
		/// <value>
		/// The mock digibieb access code rights service proxy.
		/// </value>
		protected IDigibiebAccessCodeRightsServiceProxy MockDigibiebAccessCodeRightsServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock digibieb management service proxy.
		/// </summary>
		/// <value>
		/// The mock digibieb management service proxy.
		/// </value>
		protected IDigibiebManagementServiceProxy MockDigibiebManagementServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock source access right change report provider service proxy.
		/// </summary>
		/// <value>
		/// The mock source access right change report provider service proxy.
		/// </value>
		protected ISourceAccessRightChangeReportServiceProxy MockSourceAccessRightChangeReportProviderServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock topics service proxy.
		/// </summary>
		/// <value>
		/// The mock topics service proxy.
		/// </value>
		protected ITopicServiceProxy MockTopicsServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock Nps feedback campaign manager.
		/// </summary>
		/// <value>
		/// The mock Nps feedback campaign manager.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		protected INpsFeedbackCampaignManager MockNpsFeedbackCampaignManager { get; set; }

		/// <summary>
		/// Gets or sets the mock Nps feedback campaign service proxy.
		/// </summary>
		/// <value>
		/// The mock Nps feedback campaign service proxy.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		protected INpsFeedbackCampaignServiceProxy MockNpsFeedbackCampaignServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock steps service proxy.
		/// </summary>
		/// <value>
		/// The mock steps service proxy.
		/// </value>
		protected IStepServiceProxy MockStepsServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock subtopic service proxy.
		/// </summary>
		/// <value>
		/// The mock subtopic service proxy.
		/// </value>
		protected ISubtopicServiceProxy MockSubtopicServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock feedback service proxy.
		/// </summary>
		/// <value>
		/// The mock feedback service proxy.
		/// </value>
		protected IHelpCenterFeedbackServiceProxy MockHelpCenterFeedbackServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock batch job service proxy.
		/// </summary>
		/// <value>
		/// The mock batch job service proxy.
		/// </value>
		protected IBatchJobServiceProxy MockBatchJobServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock local content provider service proxy.
		/// </summary>
		/// <value>
		/// The mock local content provider service proxy.
		/// </value>
		protected ILocalContentProviderServiceProxy MockLocalContentProviderServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock NPS dashboard service proxy.
		/// </summary>
		/// <value>
		/// The mock NPS dashboard service proxy.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		protected INpsDashboardServiceProxy MockNpsDashboardServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock library alert manager service proxy.
		/// </summary>
		/// <value>
		/// The mock library alert manager service proxy.
		/// </value>
		protected ILibraryAlertManagerServiceProxy MockLibraryAlertManagerServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock language service proxy.
		/// </summary>
		/// <value>
		/// The mock language service proxy.
		/// </value>
		protected ILanguageServiceProxy MockLanguageServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock library credit service proxy.
		/// </summary>
		/// <value>
		/// The mock library credit service proxy.
		/// </value>
		protected ILibraryCreditServiceProxy MockLibraryCreditServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock library book management service proxy.
		/// </summary>
		/// <value>
		/// The mock library book management service proxy.
		/// </value>
		protected ILibraryBookManagementServiceProxy MockLibraryBookManagementServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock library book content XML generator.
		/// </summary>
		/// <value>
		/// The mock library book content XML generator.
		/// </value>
		protected ILibraryBookContentXmlGenerator MockLibraryBookContentXmlGenerator { get; set; }

		/// <summary>
		/// Gets or sets the mock directory wrapper.
		/// </summary>
		/// <value>
		/// The mock directory wrapper.
		/// </value>
		protected IDirectoryWrapper MockDirectoryWrapper { get; set; }

		/// <summary>
		/// Gets or sets the mock web dav request handler.
		/// </summary>
		/// <value>
		/// The mock web dav request handler.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
		protected IWebDavRequestHandler MockWebDavRequestHandler { get; set; }

		/// <summary>
		/// Gets or sets the mock library alert execute manager service proxy.
		/// </summary>
		/// <value>
		/// The mock library alert execute manager service proxy.
		/// </value>
		protected ILibraryAlertServiceProxy MockLibraryAlertExecuteManagerServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock search report service proxy.
		/// </summary>
		/// <value>
		/// The mock search report service proxy.
		/// </value>
		protected ISearchReportServiceProxy MockSearchReportServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock automatic complete report service proxy.
		/// </summary>
		/// <value>
		/// The mock automatic complete report service proxy.
		/// </value>
		protected IAutoCompleteReportServiceProxy MockAutoCompleteReportServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock content API access rights service proxy.
		/// </summary>
		/// <value>
		/// The mock content API access rights service proxy.
		/// </value>
		protected IContentApiAccessRightsServiceProxy MockContentApiAccessRightsServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock library book collection service.
		/// </summary>
		/// <value>
		/// The mock library book collection service.
		/// </value>
		protected ILibraryBookCollectionServiceProxy MockLibraryBookCollectionService { get; set; }

		/// <summary>
		/// Gets or sets the mock library book collection service proxy.
		/// </summary>
		/// <value>
		/// The mock library book collection service proxy.
		/// </value>
		protected ILibraryBookCollectionServiceProxy MockLibraryBookCollectionServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock general report service proxy.
		/// </summary>
		/// <value>
		/// The mock general report service proxy.
		/// </value>
		protected IGeneralReportServiceProxy MockGeneralReportServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock automatic login token service proxy.
		/// </summary>
		/// <value>
		/// The mock automatic login token service proxy.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
		protected IAutoLoginTokenServiceProxy MockAutoLoginTokenServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock homepage library catalog service proxy.
		/// </summary>
		/// <value>
		/// The mock homepage library catalog service proxy.
		/// </value>
		protected IHomepageLibraryCatalogServiceProxy MockHomepageLibraryCatalogServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock library report service proxy.
		/// </summary>
		/// <value>
		/// The mock library report service proxy.
		/// </value>
		protected ILibraryReportServiceProxy MockLibraryReportServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock catalog usage service proxy.
		/// </summary>
		/// <value>
		/// The mock catalog usage service proxy.
		/// </value>
		protected ICatalogUsageReportServiceProxy MockCatalogUsageReportServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock books provider service proxy.
		/// </summary>
		/// <value>
		/// The mock books provider service proxy.
		/// </value>
		protected IBooksProviderServiceProxy MockBooksProviderServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock shopping cart service proxy.
		/// </summary>
		/// <value>
		/// The mock shopping cart service proxy.
		/// </value>
		protected IShoppingCartServiceProxy MockShoppingCartServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock bookshop report service proxy.
		/// </summary>
		/// <value>
		/// The mock bookshop report service proxy.
		/// </value>
		protected IBookshopReportServiceProxy MockBookshopReportServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock order history provider service proxy.
		/// </summary>
		/// <value>
		/// The mock order history provider service proxy.
		/// </value>
		protected IOrderHistoryProviderServiceProxy MockOrderHistoryProviderServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock open access book service proxy.
		/// </summary>
		/// <value>
		/// The mock open access book service proxy.
		/// </value>
		protected IOpenAccessBookServiceProxy MockOpenAccessBookServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock bookshop order service proxy.
		/// </summary>
		/// <value>
		/// The mock bookshop order service proxy.
		/// </value>
		protected IBookshopOrderServiceProxy MockBookshopOrderServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock crab request handler.
		/// </summary>
		/// <value>
		/// The mock crab request handler.
		/// </value>
		protected ICrabRequestHandler MockCrabRequestHandler { get; set; }

		/// <summary>
		/// Gets or sets the mock thumbnail provider service proxy.
		/// </summary>
		/// <value>
		/// The mock thumbnail provider service proxy.
		/// </value>
		protected IThumbnailProviderServiceProxy MockThumbnailProviderServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock product overview report service proxy.
		/// </summary>
		/// <value>
		/// The mock product overview report service proxy.
		/// </value>
		protected IProductOverviewReportServiceProxy MockProductOverviewReportServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock users report service proxy.
		/// </summary>
		/// <value>
		/// The mock users report service proxy.
		/// </value>
		protected IUsersReportServiceProxy MockUsersReportServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock NPS report service proxy.
		/// </summary>
		/// <value>
		/// The mock NPS report service proxy.
		/// </value>
		protected INpsReportServiceProxy MockNpsReportServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock wolters kluwer collections report service proxy.
		/// </summary>
		/// <value>
		/// The mock wolters kluwer collections report service proxy.
		/// </value>
		protected IWoltersKluwerCollectionsReportsServiceProxy MockWoltersKluwerCollectionsReportServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock user satisfaction score report service proxy.
		/// </summary>
		/// <value>
		/// The mock user satisfaction score report service proxy.
		/// </value>
		protected IUserSatisfactionScoreReportServiceProxy MockUserSatisfactionScoreReportServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock automatic complete data service proxy.
		/// </summary>
		/// <value>
		/// The mock automatic complete data service proxy.
		/// </value>
		protected IAutoCompleteDataServiceProxy MockAutoCompleteDataServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock document information service proxy.
		/// </summary>
		/// <value>
		/// The mock document information service proxy.
		/// </value>
		protected IDocumentInformationServiceProxy MockDocumentInformationServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock internal content service proxy.
		/// </summary>
		/// <value>
		/// The mock internal content service proxy.
		/// </value>
		protected IInternalContentServiceProxy MockInternalContentServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock file uploader.
		/// </summary>
		/// <value>
		/// The mock file uploader.
		/// </value>
		protected IFileUploader MockFileUploader { get; set; }

		/// <summary>
		/// Gets or sets the mock report export schedule service proxy.
		/// </summary>
		/// <value>
		/// The mock report export schedule service proxy.
		/// </value>
		protected IReportExportScheduleServiceProxy MockReportExportScheduleServiceProxy { get; set; }

		/// <summary>
		/// Gets or sets the mock citation service.
		/// </summary>
		/// <value>
		/// The mock citation service.
		/// </value>
		protected ICitationServiceProxy MockCitationService { get; set; }

		#endregion

		#region Methods

		/// <summary>
		/// Initializes the test.
		/// </summary>
		protected void InitializeTest()
		{
			InitializeMock();
		}

		/// <summary>
		/// Clean up test.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
		protected void CleanupTest()
		{
			SessionManager.Abandon();
			CookieManager.Clear();
			CallContext.FreeNamedDataSlot("log4net.Util.LogicalThreadContextProperties");
		}

		/// <summary>
		/// Initializes the controller.
		/// </summary>
		/// <typeparam name="T">The controller type.</typeparam>
		/// <param name="controller">The controller.</param>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
		protected void InitializeController<T>(T controller)
		{
			Controllers.HttpContextBaseMock.InitializeController(controller);
		}

		/// <summary>
		/// Initializes the controller with query string.
		/// </summary>
		/// <typeparam name="T">The controller type.</typeparam>
		/// <param name="controller">The controller.</param>
		/// <param name="serverVariables">The server variables.</param>
		/// <param name="headers">The headers.</param>
		protected void InitializeController<T>(T controller, NameValueCollection serverVariables, NameValueCollection headers)
		{
			InitializeController(controller, serverVariables, null, headers);
		}

		/// <summary>
		/// Initializes the controller.
		/// </summary>
		/// <typeparam name="T">The controller type.</typeparam>
		/// <param name="controller">The controller.</param>
		/// <param name="serverVariables">The server variables.</param>
		/// <param name="queryStrings">The query strings.</param>
		/// <param name="headers">The headers.</param>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
		protected void InitializeController<T>(T controller, NameValueCollection serverVariables, NameValueCollection queryStrings, NameValueCollection headers)
		{
			Controllers.HttpContextBaseMock.InitializeController(controller, serverVariables, queryStrings, null, headers);
		}

		/// <summary>
		/// Validates the model.
		/// </summary>
		/// <typeparam name="T1">The type of the controller.</typeparam>
		/// <typeparam name="T2">The type of the model.</typeparam>
		/// <param name="controller">The controller.</param>
		/// <param name="model">The model.</param>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
		protected void ValidateModel<T1, T2>(T1 controller, T2 model)
		{
			var mockController = controller as Controller;
			if (mockController == null) return;
			var context = new ValidationContext(model, null, null);
			var validationResult = new List<ValidationResult>();
			Validator.TryValidateObject(model, context, validationResult, true);
			foreach (var valResult in validationResult.Where(valResult => true))
			{
				mockController.ModelState.AddModelError(valResult.ErrorMessage, valResult.ErrorMessage);
			}
		}

		/// <summary>
		/// Creates the HTML helper mock.
		/// </summary>
		/// <returns>Returns HtmlHelper </returns>
		protected HtmlHelper CreateHtmlHelperMock<T>(T controller)
		{
			return CreateHtmlHelperMock(controller, true);
		}

		/// <summary>
		/// Creates the HTML helper mock.
		/// </summary>
		/// <typeparam name="T">The controller type.</typeparam>
		/// <param name="controller">The controller.</param>
		/// <param name="isControllerRequired">if set to <c>true</c> [is controller required].</param>
		/// <returns>
		/// Returns HTML helper
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
		protected HtmlHelper CreateHtmlHelperMock<T>(T controller, bool isControllerRequired)
		{
			return HtmlHelpers.HtmlHelperMock.CreateMock(controller, MockHttpContextBase, isControllerRequired);
		}

		/// <summary>
		/// Creates the HTML helper for model.
		/// </summary>
		/// <typeparam name="TModel">The type of the model.</typeparam>
		/// <param name="model">The model.</param>
		/// <returns>
		/// Returns HTML helper
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
		protected HtmlHelper<TModel> CreateHtmlHelperForModel<TModel>(TModel model)
		{
			return HtmlHelpers.HtmlHelperMock.CreateMockForModel(model, MockHttpContextBase);
		}

		/// <summary>
		/// Initializes the mock.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		private void InitializeMock()
		{
			MockAppSettingManager = Configuration.AppSetting.GetMock();
			MockSubSiteServiceProxy = MockRepository.GenerateMock<ISubSiteServiceProxy>();
			MockWebContentServiceProxy = MockRepository.GenerateMock<IWebContentServiceProxy>();
			MockFeedbackServiceProxy = MockRepository.GenerateMock<IFeedbackServiceProxy>();
			MockUserSettingServiceProxy = MockRepository.GenerateMock<IUserSettingServiceProxy>();
			MockUserManagementServiceProxy = MockRepository.GenerateMock<IUserManagementServiceProxy>();
			MockAuthenticationServiceProxy = MockRepository.GenerateMock<IAuthenticationServiceProxy>();
			MockLoggingManager = MockRepository.GenerateMock<ILoggingManager>();
			MockLoggingServiceProxy = MockRepository.GenerateMock<ILoggingServiceProxy>();
			MockExpiryCacheServiceProxy = MockRepository.GenerateMock<IExpiryCacheServiceProxy>();
			MockResultServiceProxy = MockRepository.GenerateMock<IResultServiceProxy>();
			MockResultSenderServiceProxy = MockRepository.GenerateMock<IResultSenderServiceProxy>();
			MockDossierManagementServiceProxy = MockRepository.GenerateMock<IDossierManagementServiceProxy>();
			MockCustomFilterServiceProxy = MockRepository.GenerateMock<ICustomFilterServiceProxy>();
			MockSubDossierServiceProxy = MockRepository.GenerateMock<ISubDossierServiceProxy>();
			MockAlertServiceProxy = MockRepository.GenerateMock<IAlertServiceProxy>();
			MockNoteServiceProxy = MockRepository.GenerateMock<INoteServiceProxy>();
			MockSearchSourceServiceProxy = MockRepository.GenerateMock<ISourceServiceProxy>();
			MockHomepageNewsServiceProxy = MockRepository.GenerateMock<IHomepageNewsServiceProxy>();
			MockDossierServiceProxy = MockRepository.GenerateMock<IDossierServiceProxy>();
			MockHomepageSourceServiceProxy = MockRepository.GenerateMock<IHomepageSourceServiceProxy>();
			MockRssServiceProxy = MockRepository.GenerateMock<IRssServiceProxy>();
			MockAwarenessServiceProxy = MockRepository.GenerateMock<IAwarenessServiceProxy>();
			MockSuggestionServiceProxy = MockRepository.GenerateMock<ISuggestionServiceProxy>();
			MockHealthCheckServiceProxy = MockRepository.GenerateMock<IHealthServiceProxy>();
			MockDocumentOpenServiceManager = MockRepository.GenerateMock<IDocumentOpenServiceManager>();
			MockBuildInfoReader = MockRepository.GenerateMock<IBuildInfoReader>();
			MockNewsletterServiceProxy = MockRepository.GenerateMock<INewsletterServiceProxy>();
			MockUserPreferencesServiceProxy = MockRepository.GenerateMock<IUserPreferencesServiceProxy>();
			MockHomepageTemplateDossierServiceProxy = MockRepository.GenerateMock<IHomepageTemplateDossierServiceProxy>();
			MockHomepageTemplateSourceServiceProxy = MockRepository.GenerateMock<IHomepageTemplateSourceServiceProxy>();
			MockHomepageTemplateAwarenessServiceProxy = MockRepository.GenerateMock<IHomepageTemplateAwarenessServiceProxy>();
			MockHomepageTemplateServiceProxy = MockRepository.GenerateMock<IHomepageTemplateServiceProxy>();
			MockCompanyManagementServiceProxy = MockRepository.GenerateMock<ICompanyManagementServiceProxy>();
			MockKnowhowManagementServiceProxy = MockRepository.GenerateMock<IKnowhowManagementServiceProxy>();
			MockEmailPlaceholderServiceProxy = MockRepository.GenerateMock<IEmailPlaceholderManagementServiceProxy>();
			MockWebsiteTextContentManagementServiceProxy = MockRepository.GenerateMock<ITextContentManagementServiceProxy>();
			MockEmailTemplateServiceProxy = MockRepository.GenerateMock<IEmailTemplateManagementServiceProxy>();
			MockKnowhowManagementServiceProxy = MockRepository.GenerateMock<IKnowhowManagementServiceProxy>();
			MockCompanySettingServiceProxy = MockRepository.GenerateMock<ICompanySettingManagementServiceProxy>();
			MockWebsiteTextContentManagementServiceProxy = MockRepository.GenerateMock<ITextContentManagementServiceProxy>();
			MockPublisherSsoServiceProxy = MockRepository.GenerateMock<IPublisherSsoServiceProxy>();
			MockNewsManagementServiceProxy = MockRepository.GenerateMock<INewsManagementServiceProxy>();
			MockAccessCodeServiceProxy = MockRepository.GenerateMock<IAccessCodeServiceProxy>();
			MockDossierOverviewReportProxy = MockRepository.GenerateMock<IDossierOverviewProxy>();
			MockInvoiceOverviewReportServiceProxy = MockRepository.GenerateMock<IInvoiceOverviewServiceProxy>();
			MockAlertOverviewReportServiceProxy = MockRepository.GenerateMock<IAlertOverviewProxy>();
			MockUserDepartmentAutoCompleteServiceProxy = MockRepository.GenerateMock<IUserDepartmentAutoCompleteServiceProxy>();
			MockUserFunctionAreaAutoCompleteServiceProxy = MockRepository.GenerateMock<IUserFunctionAreaAutoCompleteServiceProxy>();
			MockPasswordGeneratorServiceProxy = MockRepository.GenerateMock<IPasswordGeneratorServiceProxy>();
			MockUserStatusHandlerServiceProxy = MockRepository.GenerateMock<IUserStatusHandlerServiceProxy>();
			MockApiSecretKeyRegistrationHandlerServiceProxy = MockRepository.GenerateMock<IApiSecretKeyRegistrationHandlerServiceProxy>();
			MockExternalDossierEmailDomainWhitelistManagementServiceProxy = MockRepository.GenerateMock<IExternalDossierEmailDomainWhitelistManagementServiceProxy>();
			MockDefaultCriteriaProviderServiceProxy = MockRepository.GenerateMock<IDefaultCriteriaProviderServiceProxy>();
			MockApplicationUsageReportServiceProxy = MockRepository.GenerateMock<IApplicationUsageReportServiceProxy>();
			MockSourceUsageReportServiceProxy = MockRepository.GenerateMock<ISourceUsageReportServiceProxy>();
			MockDepartmentAndFunctionProviderServiceProxy = MockRepository.GenerateMock<IDepartmentAndFunctionAreaListProviderServiceProxy>();
			MockPublisherAndPublicationListProviderServiceProxy = MockRepository.GenerateMock<IPublisherAndPublicationListProviderServiceProxy>();
			MockLawAreaServiceProxy = MockRepository.GenerateMock<ILawAreaServiceProxy>();
			MockPublisherServiceProxy = MockRepository.GenerateMock<IPublisherServiceProxy>();
			MockPublishersServiceProxy = MockRepository.GenerateMock<ServiceProxy.Publisher.IPublisherServiceProxy>();
			MockSourceTypeServiceProxy = MockRepository.GenerateMock<ISourceTypeServiceProxy>();
			MockFallbackSettingServiceProxy = MockRepository.GenerateMock<IFallbackSettingServiceProxy>();
			MockSourceServiceProxy = MockRepository.GenerateMock<ServiceProxy.Source.ISourceServiceProxy>();
			MockFileWrapper = MockRepository.GenerateMock<IFileWrapper>();
			MockAuditTrailReportServiceProxy = MockRepository.GenerateMock<IAuditTrailReportServiceProxy>();
			MockExternalDossierOverviewProxy = MockRepository.GenerateMock<IExternalDossierOverviewProxy>();
			MockCustomerSsoServiceProxy = MockRepository.GenerateMock<ICompanySsoServiceProxy>();
			MockAccessRightsServiceProxy = MockRepository.GenerateMock<IAccessCodeRightsServiceProxy>();
			MockUserLevelAccessRightServiceProxy = MockRepository.GenerateMock<IUserLevelAccessRightServiceProxy>();
			MockAccessRightsProfileManagementServiceProxy = MockRepository.GenerateMock<IAccessRightsProfileManagementServiceProxy>();
			MockCompanyPublisherSsoServiceProxy = MockRepository.GenerateMock<ServiceProxy.Company.IPublisherSsoServiceProxy>();
			MockSsoSamlManagementServiceProxy = MockRepository.GenerateMock<ISsoSamlManagementServiceProxy>();
			MockAnnotationServiceProxy = MockRepository.GenerateMock<IAnnotationServiceProxy>();
			MockExcludePublicSourceAccessManagementServiceProxy = MockRepository.GenerateMock<IExcludePublicSourceAccessManagementServiceProxy>();
			MockPublicSourceManagementServiceProxy = MockRepository.GenerateMock<IPublicSourceManagementServiceProxy>();
			MockPublicationAccessServiceProxy = MockRepository.GenerateMock<IPublicationAccessProxy>();
			MockPublisherContractManagementServiceProxy = MockRepository.GenerateMock<IPublisherContractManagementServiceProxy>();
			MockAccessCodeSubSiteMappingManagementServiceProxy = MockRepository.GenerateMock<IAccessCodeSubSiteMappingManagementServiceProxy>();
			MockFeaturesSettingServiceProxy = MockRepository.GenerateMock<IFeatureAccessSettingsServiceProxy>();
			MockVisitedSourceLoggerService = MockRepository.GenerateMock<IVisitedSourceLoggerServiceProxy>();
			MockFeature = MockRepository.GenerateMock<IFeature>();
			MockWebsiteTourServiceProxy = MockRepository.GenerateMock<IWebsiteTourServiceProxy>();
			MockDigibiebAccessCodeRightsServiceProxy = MockRepository.GenerateMock<IDigibiebAccessCodeRightsServiceProxy>();
			MockDigibiebManagementServiceProxy = MockRepository.GenerateMock<IDigibiebManagementServiceProxy>();
			MockSourceAccessRightChangeReportProviderServiceProxy = MockRepository.GenerateMock<ISourceAccessRightChangeReportServiceProxy>();
			MockNpsFeedbackCampaignManager = MockRepository.GenerateMock<INpsFeedbackCampaignManager>();
			MockNpsFeedbackCampaignServiceProxy = MockRepository.GenerateMock<INpsFeedbackCampaignServiceProxy>();
			MockTopicsServiceProxy = MockRepository.GenerateMock<ITopicServiceProxy>();
			MockStepsServiceProxy = MockRepository.GenerateMock<IStepServiceProxy>();
			MockSubtopicServiceProxy = MockRepository.GenerateMock<ISubtopicServiceProxy>();
			MockHelpCenterFeedbackServiceProxy = MockRepository.GenerateMock<IHelpCenterFeedbackServiceProxy>();
			MockBatchJobServiceProxy = MockRepository.GenerateMock<IBatchJobServiceProxy>();
			MockLocalContentProviderServiceProxy = MockRepository.GenerateMock<ILocalContentProviderServiceProxy>();
			MockNpsDashboardServiceProxy = MockRepository.GenerateMock<INpsDashboardServiceProxy>();
			MockLibraryAlertManagerServiceProxy = MockRepository.GenerateMock<ILibraryAlertManagerServiceProxy>();
			MockLanguageServiceProxy = MockRepository.GenerateMock<ILanguageServiceProxy>();
			MockLibraryCreditServiceProxy = MockRepository.GenerateMock<ILibraryCreditServiceProxy>();
			MockLibraryBookManagementServiceProxy = MockRepository.GenerateMock<ILibraryBookManagementServiceProxy>();
			MockLibraryBookContentXmlGenerator = MockRepository.GenerateMock<ILibraryBookContentXmlGenerator>();
			MockDirectoryWrapper = MockRepository.GenerateMock<IDirectoryWrapper>();
			MockWebDavRequestHandler = MockRepository.GenerateMock<IWebDavRequestHandler>();
			MockLibraryAlertExecuteManagerServiceProxy = MockRepository.GenerateMock<ILibraryAlertServiceProxy>();
			MockSearchReportServiceProxy = MockRepository.GenerateMock<ISearchReportServiceProxy>();
			MockAutoCompleteReportServiceProxy = MockRepository.GenerateMock<IAutoCompleteReportServiceProxy>();
			MockContentApiAccessRightsServiceProxy = MockRepository.GenerateMock<IContentApiAccessRightsServiceProxy>();
			MockLibraryBookCollectionService = MockRepository.GenerateMock<ILibraryBookCollectionServiceProxy>();
			MockLibraryBookCollectionServiceProxy = MockRepository.GenerateMock<ILibraryBookCollectionServiceProxy>();
			MockGeneralReportServiceProxy = MockRepository.GenerateMock<IGeneralReportServiceProxy>();
			MockAutoLoginTokenServiceProxy = MockRepository.GenerateMock<IAutoLoginTokenServiceProxy>();
			MockHomepageLibraryCatalogServiceProxy = MockRepository.GenerateMock<IHomepageLibraryCatalogServiceProxy>();
			MockLibraryReportServiceProxy = MockRepository.GenerateMock<ILibraryReportServiceProxy>();
			MockCatalogUsageReportServiceProxy = MockRepository.GenerateMock<ICatalogUsageReportServiceProxy>();
			MockBooksProviderServiceProxy = MockRepository.GenerateMock<IBooksProviderServiceProxy>();
			MockShoppingCartServiceProxy = MockRepository.GenerateMock<IShoppingCartServiceProxy>();
			MockBookshopReportServiceProxy = MockRepository.GenerateMock<IBookshopReportServiceProxy>();
			MockOrderHistoryProviderServiceProxy = MockRepository.GenerateMock<IOrderHistoryProviderServiceProxy>();
			MockOpenAccessBookServiceProxy = MockRepository.GenerateMock<IOpenAccessBookServiceProxy>();
			MockBookshopOrderServiceProxy = MockRepository.GenerateMock<IBookshopOrderServiceProxy>();
			MockCrabRequestHandler = MockRepository.GenerateMock<ICrabRequestHandler>();
			MockThumbnailProviderServiceProxy = MockRepository.GenerateMock<IThumbnailProviderServiceProxy>();
			MockProductOverviewReportServiceProxy = MockRepository.GenerateMock<IProductOverviewReportServiceProxy>();
			MockUsersReportServiceProxy = MockRepository.GenerateMock<IUsersReportServiceProxy>();
			MockNpsReportServiceProxy = MockRepository.GenerateMock<INpsReportServiceProxy>();
			MockWoltersKluwerCollectionsReportServiceProxy = MockRepository.GenerateMock<IWoltersKluwerCollectionsReportsServiceProxy>();
			MockUserSatisfactionScoreReportServiceProxy = MockRepository.GenerateMock<IUserSatisfactionScoreReportServiceProxy>();
			MockAutoCompleteDataServiceProxy = MockRepository.GenerateMock<IAutoCompleteDataServiceProxy>();
			MockDocumentInformationServiceProxy = MockRepository.GenerateMock<IDocumentInformationServiceProxy>();
			MockInternalContentServiceProxy = MockRepository.GenerateMock<IInternalContentServiceProxy>();
			MockFileUploader = MockRepository.GenerateMock<IFileUploader>();
			MockReportExportScheduleServiceProxy = MockRepository.GenerateMock<IReportExportScheduleServiceProxy>();
			MockCitationService = MockRepository.GenerateMock<ICitationServiceProxy>();

			//This function must be called last
			InitializeExpect();
		}

		/// <summary>
		/// Initializes the expect.
		/// </summary>
		private void InitializeExpect()
		{
			MockSubSiteServiceProxy.Expect(x => x.GetAllSubSites()).Return(TestData.SubSites);
		}

		#endregion
	}
}
