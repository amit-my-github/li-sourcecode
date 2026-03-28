using AutoMapper;
using LI.BusinessLayer.AcademicBookshop.Data;
using LI.BusinessLayer.AccessRights.Data;
using LI.BusinessLayer.Content.Data;
using LI.BusinessLayer.Document.Data;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Publisher.Data;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.User.Data;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.Nps;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Digibieb.DigibiebNavigation;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.Library;
using LI.Model.BusinessModel.Nps;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using LI.Model.BusinessModel.Publisher;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using LI.Model.BusinessModel.Reports.AutoComplete;
using LI.Model.BusinessModel.Reports.CatalogUsage;
using LI.Model.BusinessModel.Reports.Dossier;
using LI.Model.BusinessModel.Reports.GeneralReport;
using LI.Model.BusinessModel.Reports.Invoice;
using LI.Model.BusinessModel.Reports.Library;
using LI.Model.BusinessModel.Reports.Nps;
using LI.Model.BusinessModel.Reports.ProductOverview;
using LI.Model.BusinessModel.Reports.Search;
using LI.Model.BusinessModel.Reports.Users;
using LI.Model.BusinessModel.Reports.UserSatisfactionScore;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.Model.BusinessModel.Settings;
using LI.Model.BusinessModel.SubSite;
using LI.Model.BusinessModel.User;
using BookshopOrderItem = LI.BusinessLayer.AcademicBookshop.Data.BookshopOrderItem;
using CompanyStatistic = LI.Model.BusinessModel.Company.CompanyStatistic;
using HomepageWidgetPosition = LI.Model.BusinessModel.PersonalHomepage.HomepageWidgetPosition;
using LibraryCatalogUrl = LI.Model.BusinessModel.Library.LibraryCatalogUrl;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.BusinessLayer.Mapping
{
    /// <summary>
    /// Default profile class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class DefaultProfile : Profile
    {
        #region Methods

		/// <summary>
		/// Configure mapping
		/// </summary>
		protected override void Configure()
		{
			AlertMapping.DataRowToObjectMapping.Configure();
			AlertMapping.SearchInfoMapping.Configure();
			ConfigureContent();
			ConfigureSteps();
			ConfigureSiteInformation();
			ConfigureSsoDetail();
			ConfigureSsoSamlData();
			ConfigureContentDto();
			ConfigureEmailPlaceholder();
			ConfigureEmailTemplate();
			ConfigurePublisherSsoUrlPrefix();
			ConfigurePublisherSso();
			ConfigurePublisherSsoMappingDetail();
			ConfigurePublisherSsoSoapDetail();
			ConfigurePublisherSsoDetail();
			ConfigureAccessRightsDetails();
			ConfigureCompanySetting();
			ConfigureCompanySso();
			ConfigureCompanyDataDto();
			ConfigureCompanySiteConfiguration();
			ConfigureSecurityRoleData();
			ConfigureNews();
			ConfigureAccessCodes();
			ConfigureExternalDossierEmailDomainWhiteList();
			ConfigureCustomerSsoDetail();
			ConfigureRssFeedDetail();
			ConfigureAppUser();
			ConfigureApplicationTypeList();
			ConfigureSegmentTypeList();
			ConfigureCompanyData();
			ConfigureSiteInformationData();
			ConfigureSourceRequest();
			ConfigureDossierReportDetail();
			ConfigureAlertReportDetail();
			ConfigureHomepageSource();
			ConfigureInternalContent();
			ConfigureFallback();
			ConfigurePublisher();
			ConfigureCompanyDetail();
			ConfigureCompanyCompanyOption();
			ConfigureCompanySubSiteAccess();
			ConfigureCompanySsoSaml();
			ConfigureExternalDossierReportDetail();
			DataRowToExternalDossierReportMapping.Configure();
			ConfigureUserOverviewCriteria();
			ConfigureCustomerIp();
			ConfigureCustomerEmailSuffix();
			ConfigureCustomerDetailSso();
			ConfigureCustomerSsoConfiguration();
			ConfigureAccessRightsProfile();
			ConfigureAccessRightsProfileDetails();
			ConfigureCompanyAccessCode();
			ConfigureUserAccessCode();
            ConfigureAccessRightDetails();
			ConfigureSsoSamlData();
			ConfigureImportUserDetails();
			ConfigureImportUserRequest();
			ConfigurePublisherSsoSubscriptionData();
			ConfigureSendExternalDossierWhitelist();
			ConfigureCustomFilter();
			ConfigureAwarenessOnHomepageRequest();
			ConfigureDossierOnHomepageRequest();
			ConfigureSourceOnHomepageRequest();
			ConfigureAnnotation();
			ConfigureDossier();
			ConfigureRecentSearch();
			ConfigurePublisherGroup();
			ConfigureHomepageRssFeed();
			ConfigureShareViaLinkRequest();
			ConfigureDossierRequestData();
			ConfigureFeaturesSetting();
			ConfigureUserPreference();
			ConfigureHomepageWidget();
			ConfigureHomepageTemplateWidget();
			ConfigureCustomLink();
			ConfigureSearchRequest();
			ConfigureTextSearchAutoCompleteGroup();
			ConfigureWebsiteTourDTO();
			ConfigureWebsiteTour();
			ConfigureDossierAlertMapping();
			ConfigureBookLicenseMapping();
			ConfigureBookPurchaseMapping();
			ConfigureHomepageKnowhowDataMapping();
			ConfigureSourceAccessRightsChangeMapping();
			ConfigureSpecialFeatureMapping();
			ConfigureDocumentBookmarkMapping();
			ConfigureHelpCenterSubtopicsMapping();
			ConfigureHelpCenterTopicsMapping();
			ConfigureHelpCenterTopicListMapping();
			ConfigureNpsFeedbackCampaignLogMapping();
			ConfigureHelpCenterTopicsMapping();
			ConfigureHelpCenterSubtopicsMapping();
			ConfigureHelpCenterStep();
			ConfigureHelpCenterFeedback();
			ConfigureBatchJobData();
			ConfigureBookContractMapping();
			ConfigureLanguageMapping();
			ConfigureLibraryCreditMapping();
			ConfigureLibraryBookMapping();
			ConfigureLibraryCatalogMapping();
			ConfigureLibraryCatalogInformationBorrowStatusMapping();
			ConfigureLibraryNavigationMapping();
			ConfigureNpsFeedbackCampaignMapping();
			ConfigureNpsFeedbackCampaignStatisticMapping();
			ConfigureDossierResponse();
			ConfigureNewsletterRequest();
			ConfigureAwarenessSentRequest();
			ConfigureCatalogOnHomepageRequest();
			ConfigureHelpCenterAutoCompleteListMapping();
			ConfigureKnowhowCustomerIntegrationMapping();
			ConfigureGeneralReport();
			ConfigureWoltersKluwerDeviationReport();
			ConfigureAlertPreviewMapping();
			ConfigureCompanyLanguageAccess();
			ConfigurePerformanceModuleMapping();
			ConfigureLibraryCatalogTopicMapping();
			ConfigureSearchReport();
			ConfigureApplicationUsageReport();
			ConfigureSourceUsageReport();
			ConfigureAcademicBookshop();
			ConfigureBatchJobRunDetail();
			ConfigureLawConversionTable();
			ConfigureProductOverviewReport();
			ConfigureTeacherUser();
			ConfigureDocumentAnnotation();
			ConfigureLibraryReport();
			ConfigureUsersReport();
			ConfigureNpsReport();
			ConfigureWoltersKluwerCollectionsReport();
			ConfigureAutoCompleteReport();
			ConfigureCatalogUsageReport();
			ConfigureUserSatisfactionScoreReport();
			ConfigureReportExportSchedule();
			ConfigureDocumentAnnotationHighlightedText();
			ConfigureDocumentAnnotationDossierNoteMapping();
			ConfigureQueryAssistantModule();

            DataRowToLibraryBookPurchasedReportMapping.Configure();
            DataRowToAlertPreviewMapping.Configure();
            DataRowToOrderHistoryMapping.Configure();
            //Configuration validation
            Mapper.AssertConfigurationIsValid();
        }

        /// <summary>
        /// Configures the library catalog information borrow status mapping.
        /// </summary>
        private static void ConfigureLibraryCatalogInformationBorrowStatusMapping()
        {
            Mapper.CreateMap<LibraryCatalogInformationDTO, LibraryCatalogBorrowResponse>()
                .ForMember(dst => dst.Status, dst => dst.Ignore())
                .ForMember(dst => dst.IsBorrow, dst => dst.Ignore())
                .ForMember(dst => dst.BookIsTakenCurrentUser, dst => dst.Ignore())
                .ForSourceMember(src => src.BorrowedByUserId, scr => scr.Ignore())
                .ForSourceMember(src => src.DateAdded, scr => scr.Ignore())
                .ForSourceMember(src => src.DateModified, scr => scr.Ignore())
                .ForSourceMember(src => src.LibraryCatalog, scr => scr.Ignore())
                .ForSourceMember(src => src.LibraryCatalogId, scr => scr.Ignore())
                .ForSourceMember(src => src.Location, scr => scr.Ignore())
                .ForSourceMember(src => src.Material, scr => scr.Ignore())
                .ForSourceMember(src => src.ModifiedByUserId, scr => scr.Ignore())
                .ForSourceMember(src => src.PlaceCode, scr => scr.Ignore());
        }

        /// <summary>
        /// Configures the content preference.
        /// </summary>
        private static void ConfigureSteps()
        {
            Mapper.CreateMap<StepInformation, HelpCenterStep>()
                .ForMember(dst => dst.HelpCenterSubtopic, dst => dst.Ignore())
                .ForMember(dst => dst.StepImageContentType, opt => opt.MapFrom(src => src.StepImageContentType));

            Mapper.CreateMap<HelpCenterStep, StepInformation>()
                .ForSourceMember(dst => dst.HelpCenterSubtopic, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the content preference.
        /// </summary>
        private static void ConfigureContent()
        {
            Mapper.CreateMap<TextContent, Data.Entity.Content>()
                .ForMember(dst => dst.ID, opt => opt.MapFrom(src => src.Id))
                .ForMember(dst => dst.Content1, opt => opt.MapFrom(src => src.Content))
                .ForMember(dst => dst.SiteInformation, dst => dst.Ignore())
                .ForMember(dst => dst.SiteID, opt => opt.MapFrom(src => src.SubSiteId));
        }

        /// <summary>
        /// Configures the company sso.
        /// </summary>
        private static void ConfigureCompanySso()
        {
            Mapper.CreateMap<Model.BusinessModel.Company.PublisherSso, CompanySSO>()
                .ForMember(dst => dst.SSOID, opt => opt.MapFrom(src => src.SsoId))
                .ForMember(dst => dst.SessionRequestVariable, opt => opt.MapFrom(src => src.SessionRequestVariable))
                .ForMember(dst => dst.CompanyID, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the content dto preference.
        /// </summary>
        private static void ConfigureContentDto()
        {
            Mapper.CreateMap<ContentDTO, TextContent>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ID))
                .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content1))
                .ForMember(dest => dest.SubSiteId, opt => opt.MapFrom(src => src.SiteID))
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForSourceMember(src => src.SiteInformation, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the publisher sso subscription data.
        /// </summary>
        private static void ConfigurePublisherSsoSubscriptionData()
        {
            Mapper.CreateMap<SubscriptionTitle, SsoSubscriptionDetails>()
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.DisplayCode))
                .ForSourceMember(src => src.AccessCodeId, opt => opt.Ignore())
                .ForSourceMember(src => src.Id, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the site information.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Can't limit mapping settings.")]
        private static void ConfigureSiteInformation()
        {
            Mapper.CreateMap<SiteInformation, SubSiteInformation>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ID))
                .ForSourceMember(src => src.Alerts, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanySiteAccesses, opt => opt.Ignore())
                .ForSourceMember(src => src.Contents, opt => opt.Ignore())
                .ForSourceMember(src => src.Dossiers, opt => opt.Ignore())
                .ForSourceMember(src => src.EmailPlaceholders, opt => opt.Ignore())
                .ForSourceMember(src => src.PreSelectionProfileSiteMappings, opt => opt.Ignore())
                .ForSourceMember(src => src.UserPreferences, opt => opt.Ignore())
                .ForSourceMember(src => src.HomepageBronnens, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the sso detail.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureSsoDetail()
        {
            Mapper.CreateMap<SSODetail, PublisherSsoListItem>()
                .ForMember(dst => dst.Id, opt => opt.MapFrom(src => src.ID))
                .ForMember(dst => dst.Status, opt => opt.MapFrom(src => src.Enabled))
                .ForMember(dst => dst.UrlPrefixes, opt => opt.MapFrom(src => src.PublisherSSOURLPrefixes))
                .ForSourceMember(src => src.SOAPFunctionName, src => src.Ignore())
                .ForSourceMember(src => src.SOAPProxyClassFilePath, src => src.Ignore())
                .ForSourceMember(src => src.SOAPProxyClassType, src => src.Ignore())
                .ForSourceMember(src => src.SOAPUseMTOM, src => src.Ignore())
                .ForSourceMember(src => src.SSOSAMLDatas, src => src.Ignore())
                .ForSourceMember(src => src.SessionRequestURL, src => src.Ignore())
                .ForSourceMember(src => src.SessionRequestSessionID, src => src.Ignore())
                .ForSourceMember(src => src.SOAPFunctionParams, src => src.Ignore());
        }

        /// <summary>
        /// Configures the dossier report detail.
        /// </summary>
        private static void ConfigureDossierReportDetail()
        {
            Mapper.CreateMap<ReportRequest, DossierOverviewReportCriteria>()
                .ForMember(dst => dst.SortOrder, opt => opt.MapFrom(src => src.Sort))
                .ForMember(dst => dst.PageSize, dst => dst.Ignore())
                .ForSourceMember(src => src.ShowDossierId, src => src.Ignore())
                .ForSourceMember(src => src.ExportedBy, src => src.Ignore());
            Mapper.CreateMap<ReportRequest, ExportDossierOverviewReportEvent>();
            Mapper.CreateMap<ExportDossierOverviewReportEvent, ReportRequest>();
        }

        /// <summary>
        /// Configures the alert report detail.
        /// </summary>
        private static void ConfigureAlertReportDetail()
        {
            Mapper.CreateMap<Model.BusinessModel.Reports.Alert.ReportRequest, AlertOverviewReportCriteria>()
                .ForMember(dst => dst.SortOrder, opt => opt.MapFrom(src => src.Sort))
                .ForMember(dst => dst.PageSize, dst => dst.Ignore())
                .ForSourceMember(src => src.ExportedBy, src => src.Ignore());
            Mapper.CreateMap<Model.BusinessModel.Reports.Alert.ReportRequest, ExportAlertOverviewReportEvent>();
            Mapper.CreateMap<ExportAlertOverviewReportEvent, Model.BusinessModel.Reports.Alert.ReportRequest>();
        }

        /// <summary>
        /// Configures the publisher sso URL prefix.
        /// </summary>
        private static void ConfigurePublisherSsoUrlPrefix()
        {
            Mapper.CreateMap<PublisherSSOURLPrefix, PublisherSsoUrlPrefix>()
                .ForMember(dst => dst.Id, opt => opt.MapFrom(src => src.SSOID))
                .ForMember(dst => dst.UrlPrefix, opt => opt.MapFrom(src => src.DocURLPrefix))
                .ForSourceMember(src => src.SSODetail, src => src.Ignore())
                .ForSourceMember(src => src.ID, src => src.Ignore());

            Mapper.CreateMap<PublisherSsoUrlPrefix, PublisherSSOURLPrefix>()
                .ForMember(dst => dst.SSOID, opt => opt.MapFrom(dst => dst.Id))
                .ForMember(dst => dst.DocURLPrefix, opt => opt.MapFrom(dst => dst.UrlPrefix))
                .ForMember(dst => dst.SSODetail, dst => dst.Ignore())
                .ForMember(dst => dst.ID, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the security role data.
        /// </summary>
        private static void ConfigureSecurityRoleData()
        {
            Mapper.CreateMap<SecurityRoleDTO, Model.BusinessModel.User.SecurityRole>()
                .ForMember(dest => dest.IsAssigned, src => src.Ignore())
                .ForMember(dest => dest.IsEnable, src => src.Ignore());

            Mapper.CreateMap<PublisherSsoUrlPrefix, PublisherSSOURLPrefix>()
                .ForMember(src => src.SSOID, opt => opt.MapFrom(dst => dst.Id))
                .ForMember(src => src.DocURLPrefix, opt => opt.MapFrom(dst => dst.UrlPrefix))
                .ForMember(dst => dst.SSODetail, dst => dst.Ignore())
                .ForMember(dst => dst.ID, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the batch job data.
        /// </summary>
        private static void ConfigureBatchJobData()
        {
            Mapper.CreateMap<BatchJob, BatchJobData>();
            Mapper.CreateMap<BatchJobData, BatchJob>()
                .ForMember(dst => dst.BatchJobRunDetails, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the sso data.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureSsoSamlData()
        {
            Mapper.CreateMap<SSOSAMLData, SsoSamlData>()
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.ParameterName, opt => opt.MapFrom(src => src.ParamName))
                .ForMember(dst => dst.ParameterValue, opt => opt.MapFrom(src => src.ParamValue))
                .ForSourceMember(src => src.SSODetail, src => src.Ignore())
                .ForSourceMember(src => src.SSOID, src => src.Ignore());

            Mapper.CreateMap<SsoSamlData, SSOSAMLData>()
                .ForMember(dst => dst.SSOID, opt => opt.MapFrom(src => src.Id))
                .ForMember(dst => dst.ParamName, opt => opt.MapFrom(src => src.ParameterName))
                .ForMember(dst => dst.ParamValue, opt => opt.MapFrom(src => src.ParameterValue))
                .ForMember(dst => dst.SSODetail, dst => dst.Ignore())
                .ForMember(dst => dst.ID, dst => dst.Ignore());

            Mapper.CreateMap<SSOSAMLData, CompanySsoSamlData>()
                .ForMember(dst => dst.Id, dst => dst.Ignore())
                .ForMember(dst => dst.ParameterName, opt => opt.MapFrom(src => src.ParamName))
                .ForMember(dst => dst.ParameterValue, opt => opt.MapFrom(src => src.ParamValue))
                .ForSourceMember(src => src.SSOID, src => src.Ignore())
                .ForSourceMember(src => src.SSODetail, src => src.Ignore());
        }

        /// <summary>
        /// Configures the publisher sso detail.
        /// </summary>
        private static void ConfigurePublisherSsoDetail()
        {
            Mapper.CreateMap<SSODetail, Model.BusinessModel.Publisher.PublisherSso>()
                .ForMember(dst => dst.Id, opt => opt.MapFrom(src => src.ID))
                .ForMember(dst => dst.SessionRequestUrl, opt => opt.MapFrom(src => src.SessionRequestURL))
                .ForMember(dst => dst.SessionRequestId, opt => opt.MapFrom(src => src.SessionRequestSessionID))
                .ForMember(dst => dst.UrlParameters, opt => opt.MapFrom(src => src.URLParameters))
                .ForMember(dst => dst.UseMtom, opt => opt.MapFrom(src => src.SOAPUseMTOM))
                .ForMember(dst => dst.ExtraUrlParameter, opt => opt.MapFrom(src => src.ExtraUrlParameters));

            Mapper.CreateMap<Model.BusinessModel.Publisher.PublisherSso, SSODetail>()
                .ForMember(dst => dst.ID, opt => opt.MapFrom(src => src.Id))
                .ForMember(dst => dst.SessionRequestURL, opt => opt.MapFrom(dst => dst.SessionRequestUrl))
                .ForMember(dst => dst.SessionRequestSessionID, opt => opt.MapFrom(dst => dst.SessionRequestId))
                .ForMember(dst => dst.URLParameters, opt => opt.MapFrom(dst => dst.UrlParameters))
                .ForMember(dst => dst.SOAPUseMTOM, opt => opt.MapFrom(dst => dst.UseMtom))
                .ForMember(dst => dst.ExtraUrlParameters, opt => opt.MapFrom(dst => dst.ExtraUrlParameter));
        }

        /// <summary>
        /// Configures the email placeholder
        /// </summary>
        private static void ConfigureEmailPlaceholder()
        {
            Mapper.CreateMap<EmailPlaceholderDTO, Model.BusinessModel.Mail.EmailPlaceholder>()
                .ForMember(dest => dest.SubSiteId, opt => opt.MapFrom(src => src.SiteID))
                .ForSourceMember(src => src.Type, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForSourceMember(src => src.SiteInformation, opt => opt.Ignore());

            Mapper.CreateMap<Model.BusinessModel.Mail.EmailPlaceholder, EmailPlaceholder>()
                .ForMember(dest => dest.SiteID, opt => opt.MapFrom(src => src.SubSiteId))
                .ForMember(src => src.Type, opt => opt.Ignore())
                .ForSourceMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(src => src.SiteInformation, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the company sso saml.
        /// </summary>
        private static void ConfigureCompanySsoSaml()
        {
            Mapper.CreateMap<CompanySSOSAMLData, CompanySsoSamlData>()
                .ForMember(dest => dest.ParameterName, opt => opt.MapFrom(src => src.ParamName))
                .ForMember(dest => dest.ParameterValue, opt => opt.MapFrom(src => src.ParamValue))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ID))
                .ForSourceMember(src => src.SSODetail, opt => opt.Ignore())
                .ForSourceMember(src => src.CompID, opt => opt.Ignore());

            Mapper.CreateMap<CompanySsoSamlData, CompanySSOSAMLData>()
                .ForMember(dest => dest.ID, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.SSODetail, src => src.Ignore())
                .ForMember(dest => dest.ParamName, opt => opt.MapFrom(src => src.ParameterName))
                .ForMember(dest => dest.ParamValue, opt => opt.MapFrom(src => src.ParameterValue))
                .ForMember(dest => dest.CompID, opt => opt.Ignore())
                .ForMember(dest => dest.SSOID, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the publisher sso SOAP detail.
        /// </summary>
        private static void ConfigurePublisherSsoSoapDetail()
        {
            Mapper.CreateMap<SSODetail, Model.BusinessModel.Publisher.PublisherSso>()
                .ForMember(dst => dst.SoapFunctionName, opt => opt.MapFrom(src => src.SOAPFunctionName))
                .ForMember(dst => dst.SoapFunctionParameters, opt => opt.MapFrom(src => src.SOAPFunctionParams))
                .ForMember(dst => dst.SoapFunctionValue, opt => opt.MapFrom(src => src.SOAPFunctionValue))
                .ForMember(dst => dst.SoapProxyClassFilePath, opt => opt.MapFrom(src => src.SOAPProxyClassFilePath))
                .ForMember(dst => dst.SoapProxyClassType, opt => opt.MapFrom(src => src.SOAPProxyClassType))
                .ForMember(dst => dst.IsSamlUpdated, opt => opt.Ignore());

            Mapper.CreateMap<Model.BusinessModel.Publisher.PublisherSso, SSODetail>()
                .ForMember(dst => dst.SOAPFunctionName, opt => opt.MapFrom(dst => dst.SoapFunctionName))
                .ForMember(dst => dst.SOAPFunctionParams, opt => opt.MapFrom(dst => dst.SoapFunctionParameters))
                .ForMember(dst => dst.SOAPFunctionValue, opt => opt.MapFrom(dst => dst.SoapFunctionValue))
                .ForMember(dst => dst.SOAPProxyClassFilePath, opt => opt.MapFrom(dst => dst.SoapProxyClassFilePath))
                .ForMember(dst => dst.SOAPProxyClassType, opt => opt.MapFrom(dst => dst.SoapProxyClassType))
                .ForSourceMember(src => src.IsSamlUpdated, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the publisher sso.
        /// </summary>
        private static void ConfigurePublisherSso()
        {
            Mapper.CreateMap<SSODetail, Model.BusinessModel.Publisher.PublisherSso>();
            Mapper.CreateMap<Model.BusinessModel.Publisher.PublisherSso, SSODetail>();
        }

        /// <summary>
        /// Configures the publisher sso mapping detail.
        /// </summary>
        private static void ConfigurePublisherSsoMappingDetail()
        {
            Mapper.CreateMap<SSODetail, Model.BusinessModel.Publisher.PublisherSso>()
                .ForSourceMember(src => src.CompanySSOSAMLDatas, src => src.Ignore())
                .ForMember(dst => dst.UrlPrefixes, opt => opt.MapFrom(src => src.PublisherSSOURLPrefixes))
                .ForMember(dst => dst.SsoSamlDetail, opt => opt.MapFrom(src => src.SSOSAMLDatas));

            Mapper.CreateMap<Model.BusinessModel.Publisher.PublisherSso, SSODetail>()
                .ForMember(dst => dst.PublisherSSOURLPrefixes, opt => opt.MapFrom(dst => dst.UrlPrefixes))
                .ForMember(dst => dst.SSOSAMLDatas, opt => opt.MapFrom(dst => dst.SsoSamlDetail))
                .ForMember(dst => dst.CompanySSOSAMLDatas, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the customer sso detail.
        /// </summary>
        private static void ConfigureCustomerSsoDetail()
        {
            Mapper.CreateMap<CustomerSSODetailDTO, CompanySsoDetail>()
                .ForSourceMember(src => src.SSOID, src => src.Ignore())
                .ForMember(dest => dest.SsoStatus, opt => opt.MapFrom(src => src.SSOStatus))
                .ForMember(dest => dest.PartnerIdPid, opt => opt.MapFrom(src => src.PartnerIdPID))
                .ForMember(dest => dest.FullSsourl, opt => opt.MapFrom(src => src.FullSSOURL))
                .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompID));
        }

        /// <summary>
        /// Configures the email template.
        /// </summary>
        private static void ConfigureEmailTemplate()
        {
            Mapper.CreateMap<EmailTemplateDTO, Model.BusinessModel.Mail.EmailTemplate>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ID))
                .ForMember(dest => dest.EmailTemplateData, opt => opt.Ignore());

            Mapper.CreateMap<Model.BusinessModel.Mail.EmailTemplate, EmailTemplate>()
                .ForMember(dest => dest.ID, opt => opt.MapFrom(src => src.Id))
                .ForSourceMember(dest => dest.EmailTemplateData, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the company setting preference.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Can't limit mapping settings.")]
        private static void ConfigureCompanySetting()
        {
            Mapper.CreateMap<CompanySettingData, Data.Entity.Company>()
                .ForMember(dst => dst.CompID, opt => opt.MapFrom(src => src.Id))
                .ForMember(dst => dst.ConPerName, opt => opt.MapFrom(src => src.ContactPersonName))
                .ForMember(dst => dst.PhoneNo, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dst => dst.PriContPerEmailAdd, opt => opt.MapFrom(src => src.ContactPersonEmailAddress))
                .ForMember(dst => dst.IsHelpdesk, opt => opt.MapFrom(src => src.IsHelpdesk))
                .ForMember(dst => dst.EnableNpsFeedbackCampaign, opt => opt.MapFrom(src => src.EnableNpsFeedbackCampaign))
                .ForMember(dst => dst.IsAllowNpsFeedbackCampaign, opt => opt.MapFrom(src => src.IsAllowNpsFeedbackCampaign))
                .ForMember(dst => dst.Contract_Start, dst => dst.Ignore())
                .ForMember(dst => dst.Contract_End, dst => dst.Ignore())
                .ForMember(dst => dst.RestrictMultipleLoginSessions, dst => dst.Ignore())
                .ForMember(dst => dst.MaxUsers, dst => dst.Ignore())
                .ForMember(dst => dst.ExternalDossierEmailDomainWhitelists, dst => dst.Ignore())
                .ForMember(dst => dst.MarkDeleted, dst => dst.Ignore())
                .ForMember(dst => dst.SendBlockNotification, dst => dst.Ignore())
                .ForMember(dst => dst.PublisherID, dst => dst.Ignore())
                .ForMember(dst => dst.IsPublisher, dst => dst.Ignore())
                .ForMember(dst => dst.IsReportingtoPublisher, dst => dst.Ignore())
                .ForMember(dst => dst.SubscriptionType, dst => dst.Ignore())
                .ForMember(dst => dst.ContractAgreements, dst => dst.Ignore())
                .ForMember(dst => dst.PriContPerFunction, dst => dst.Ignore())
                .ForMember(dst => dst.NotifyInternalNews, dst => dst.Ignore())
                .ForMember(dst => dst.IsUseKluwerEIP, dst => dst.Ignore())
                .ForMember(dst => dst.IsAllowInternalContent, dst => dst.Ignore())
                .ForMember(dst => dst.IsMailtoAdmins, dst => dst.Ignore())
                .ForMember(dst => dst.IsAllowAccountDeactivation, dst => dst.Ignore())
                .ForMember(dst => dst.IsSendUserMailsForPilot, dst => dst.Ignore())
                .ForMember(dst => dst.SendUserMailsAfterDays, dst => dst.Ignore())
                .ForMember(dst => dst.IsUserMailsSent, dst => dst.Ignore())
                .ForMember(dst => dst.IsNoAutocorrectKluwerAccessRights, dst => dst.Ignore())
                .ForMember(dst => dst.WhitelistedIpAddressForPublisherSubscriptionApi, dst => dst.Ignore())
                .ForMember(dst => dst.IsAllowAccessToPublisherSubscriptionApi, dst => dst.Ignore())
                .ForMember(dst => dst.DeletedOn, dst => dst.Ignore())
                .ForMember(dst => dst.EnableEnhancedInternalKnowHowAccess, dst => dst.Ignore())
                .ForMember(dst => dst.AllowSelfService, dst => dst.Ignore())
                .ForMember(dst => dst.CompanyType, dst => dst.Ignore())
                .ForMember(dst => dst.IsDisplayKnowhowOnPhp, dst => dst.Ignore())
                .ForMember(dst => dst.AllowInterCompanyDossierSharing, dst => dst.Ignore())
                .ForMember(dst => dst.CompanyDatas, dst => dst.Ignore())
                .ForMember(dst => dst.CompanySiteAccesses, dst => dst.Ignore())
                .ForMember(dst => dst.CompanyStatistics, dst => dst.Ignore())
                .ForMember(dst => dst.HomepageTemplates, dst => dst.Ignore())
                .ForMember(dst => dst.KnowhowCustomers, dst => dst.Ignore())
                .ForMember(dst => dst.RecentlyViewedCompanies, dst => dst.Ignore())
                .ForMember(dst => dst.SelfServiceEmailSuffixes, dst => dst.Ignore())
                .ForMember(dst => dst.SyncProgramRegistrationCodes, dst => dst.Ignore())
                .ForMember(dst => dst.IsExcludeKluwerAccessRightsCheck, dst => dst.Ignore())
                .ForSourceMember(src => src.UserId, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanySettingSiteConfiguration, opt => opt.Ignore())
                .ForMember(dst => dst.CustomerSSODetails, opt => opt.Ignore())
                .ForMember(dst => dst.EnableHelpDeskChat, opt => opt.Ignore())
                .ForMember(dst => dst.CustomerSSOConfigurations, opt => opt.Ignore())
                .ForMember(dst => dst.IsInternalCompany, opt => opt.Ignore())
                .ForMember(dst => dst.PilotType, dst => dst.Ignore())
                .ForMember(dst => dst.DateAdded, dst => dst.Ignore())
                .ForMember(src => src.SourceAccessRightsChanges, opt => opt.Ignore())
                .ForMember(dst => dst.CustomerSegment, opt => opt.Ignore())
                .ForMember(dst => dst.CustomerSegmentId, opt => opt.Ignore())
                .ForMember(dst => dst.UniqueId, opt => opt.Ignore())
                .ForMember(dst => dst.IsAllowLibraryBooksViaAPI, opt => opt.Ignore())
                .ForMember(dst => dst.IsAllowAccessToLibraryCatalog, opt => opt.Ignore())
                .ForMember(dst => dst.BookContracts, opt => opt.Ignore())
                .ForMember(dst => dst.EnableNpsDashboard, opt => opt.Ignore())
                .ForMember(dst => dst.BillingEmailAddress, opt => opt.Ignore())
                .ForMember(dst => dst.BillingMethod, opt => opt.Ignore())
                .ForMember(dst => dst.MetadataDeliveryFormat, opt => opt.Ignore())
                .ForMember(dst => dst.AccountManager, opt => opt.Ignore())
                .ForMember(dst => dst.LibraryCredits, opt => opt.Ignore())
                .ForMember(dst => dst.LibraryBooks, opt => opt.Ignore())
                .ForMember(dst => dst.LibraryCatalogs, opt => opt.Ignore())
                .ForMember(dst => dst.NpsFeedbackCampaigns, opt => opt.Ignore())
                .ForMember(dst => dst.NpsFeedbackCampaignStatistics, opt => opt.Ignore())
                .ForMember(dst => dst.IsAllowToBorrowLibraryCatalog, opt => opt.Ignore())
                .ForMember(dst => dst.AllowAccessOfSourceUsageReportToPublisherAdmin, opt => opt.Ignore())
                .ForMember(dst => dst.SAPId, dst => dst.Ignore())
                .ForMember(dst => dst.IsAllowToUseDocumentApi, opt => opt.Ignore())
                .ForMember(dst => dst.IsAllowReportingToPublisherSdu, opt => opt.Ignore())
                .ForMember(dst => dst.IsAllowReportingToPublisherBju, opt => opt.Ignore())
                .ForMember(dst => dst.IsAllowAccessToContentApi, opt => opt.Ignore())
                .ForMember(dst => dst.ContentApiPublisherAccesses, opt => opt.Ignore())
                .ForMember(dst => dst.ContentApiWhitelistedIpAddresses, opt => opt.Ignore())
                .ForMember(dst => dst.LibraryCollectionAccesses, opt => opt.Ignore())
                .ForMember(dst => dst.AllowToLoginViaAutoLoginToken, opt => opt.Ignore())
                .ForMember(dst => dst.IsAllowCheckInForUser, opt => opt.Ignore())
                .ForMember(dst => dst.IsAllowToGenerateAutomaticBookCode, opt => opt.Ignore())
                .ForMember(dst => dst.BookCodeStartValue, opt => opt.Ignore())
                .ForMember(dst => dst.SAPIdSoldTo, dst => dst.Ignore())
                .ForMember(dst => dst.SAPIdContactPerson, dst => dst.Ignore())
                .ForMember(dst => dst.SAPIdBilling, dst => dst.Ignore())
                .ForMember(dst => dst.LibraryCatalogTopics, opt => opt.Ignore())
                .ForMember(dst => dst.LibraryCatalogTopics, opt => opt.Ignore())
                .ForMember(dst => dst.CompanyLanguageAccesses, dst => dst.Ignore())
                .ForMember(dst => dst.AllowPublisherToIncludeBookInAcademicBookshop, dst => dst.Ignore())
                .ForMember(dst => dst.SendNonHtmlHelpdeskEmail, dst => dst.Ignore())
                .ForMember(dst => dst.AllowAllUsersAccessToLibraryShop, dst => dst.Ignore())
                .ForMember(dst => dst.InvoiceAddress, opt => opt.Ignore())
                .ForMember(dst => dst.InvoicePostCode, opt => opt.Ignore())
                .ForMember(dst => dst.InvoiceCity, opt => opt.Ignore())
                .ForMember(dst => dst.InvoiceEmailAddress, opt => opt.Ignore())
                .ForMember(dst => dst.InternalContents, dst => dst.Ignore());

            Mapper.CreateMap<CompanyDTO, CompanySettingData>()
                .ForMember(dst => dst.Id, opt => opt.MapFrom(src => src.CompID))
                .ForMember(dst => dst.ContactPersonName, opt => opt.MapFrom(src => src.ConPerName))
                .ForMember(dst => dst.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNo))
                .ForMember(dst => dst.ContactPersonEmailAddress, opt => opt.MapFrom(src => src.PriContPerEmailAdd))
                .ForMember(dst => dst.IsHelpdesk, opt => opt.MapFrom(src => src.IsHelpdesk))
                .ForMember(dst => dst.IsAllowNpsFeedbackCampaign, opt => opt.MapFrom(src => src.IsAllowNpsFeedbackCampaign))
                .ForMember(dst => dst.EnableNpsFeedbackCampaign, opt => opt.MapFrom(src => src.EnableNpsFeedbackCampaign))
                .ForSourceMember(src => src.Contract_Start, src => src.Ignore())
                .ForSourceMember(src => src.Contract_End, src => src.Ignore())
                .ForSourceMember(src => src.MaxUsers, src => src.Ignore())
                .ForSourceMember(src => src.MarkDeleted, src => src.Ignore())
                .ForSourceMember(src => src.SendBlockNotification, src => src.Ignore())
                .ForSourceMember(src => src.PublisherID, src => src.Ignore())
                .ForSourceMember(src => src.IsPublisher, src => src.Ignore())
                .ForSourceMember(src => src.IsReportingtoPublisher, src => src.Ignore())
                .ForSourceMember(src => src.SubscriptionType, src => src.Ignore())
                .ForSourceMember(src => src.ContractAgreements, src => src.Ignore())
                .ForSourceMember(src => src.PriContPerFunction, src => src.Ignore())
                .ForSourceMember(src => src.NotifyInternalNews, src => src.Ignore())
                .ForSourceMember(src => src.IsUseKluwerEIP, src => src.Ignore())
                .ForSourceMember(src => src.IsAllowInternalContent, src => src.Ignore())
                .ForSourceMember(src => src.IsMailtoAdmins, src => src.Ignore())
                .ForSourceMember(src => src.IsAllowAccountDeactivation, src => src.Ignore())
                .ForSourceMember(src => src.IsSendUserMailsForPilot, src => src.Ignore())
                .ForSourceMember(src => src.SendUserMailsAfterDays, src => src.Ignore())
                .ForSourceMember(src => src.IsUserMailsSent, src => src.Ignore())
                .ForSourceMember(src => src.IsNoAutocorrectKluwerAccessRights, src => src.Ignore())
                .ForSourceMember(src => src.WhitelistedIpAddressForPublisherSubscriptionApi, src => src.Ignore())
                .ForSourceMember(src => src.IsAllowAccessToPublisherSubscriptionApi, src => src.Ignore())
                .ForSourceMember(src => src.DeletedOn, src => src.Ignore())
                .ForSourceMember(src => src.EnableEnhancedInternalKnowHowAccess, src => src.Ignore())
                .ForSourceMember(src => src.AllowSelfService, src => src.Ignore())
                .ForSourceMember(src => src.CompanyType, src => src.Ignore())
                .ForSourceMember(src => src.IsDisplayKnowhowOnPhp, src => src.Ignore())
                .ForSourceMember(src => src.AllowInterCompanyDossierSharing, src => src.Ignore())
                .ForSourceMember(src => src.CompanyDatas, src => src.Ignore())
                .ForSourceMember(src => src.CompanySiteAccesses, src => src.Ignore())
                .ForSourceMember(src => src.CompanyStatistics, src => src.Ignore())
                .ForSourceMember(src => src.HomepageTemplates, src => src.Ignore())
                .ForSourceMember(src => src.KnowhowCustomers, src => src.Ignore())
                .ForSourceMember(src => src.RecentlyViewedCompanies, src => src.Ignore())
                .ForSourceMember(src => src.SelfServiceEmailSuffixes, src => src.Ignore())
                .ForSourceMember(src => src.SyncProgramRegistrationCodes, src => src.Ignore())
                .ForSourceMember(src => src.IsIgnoreSso, src => src.Ignore())
                .ForSourceMember(src => src.IsSsoPasswordGenerated, src => src.Ignore())
                .ForSourceMember(src => src.IsExcludeKluwerAccessRightsCheck, src => src.Ignore())
                .ForSourceMember(src => src.EnableHelpDeskChat, src => src.Ignore())
                .ForMember(dst => dst.UserId, opt => opt.Ignore())
                .ForMember(dst => dst.CompanySettingSiteConfiguration, opt => opt.Ignore())
                .ForSourceMember(src => src.IsInternalCompany, src => src.Ignore())
                .ForSourceMember(src => src.LogVisitedDocumentAndSource, src => src.Ignore())
                .ForSourceMember(src => src.DateAdded, opt => opt.Ignore())
                .ForSourceMember(src => src.BillingEmailAddress, src => src.Ignore())
                .ForSourceMember(src => src.BillingMethod, src => src.Ignore())
                .ForSourceMember(src => src.MetadataDeliveryFormat, src => src.Ignore())
                .ForSourceMember(src => src.AccountManager, src => src.Ignore())
                .ForSourceMember(src => src.IsAllowToGenerateAutomaticBookCode, src => src.Ignore())
                .ForSourceMember(src => src.AlternativeUserId, src => src.Ignore())
                .ForSourceMember(src => src.IsAllowUserLevelPasswordGeneration, src => src.Ignore())
                .ForSourceMember(src => src.BookCodeStartValue, src => src.Ignore())
                .ForSourceMember(src => src.RestrictMultipleLoginSessions, src => src.Ignore())
                .ForSourceMember(src => src.AllowPublisherToIncludeBookInAcademicBookshop, src => src.Ignore())
                .ForSourceMember(src => src.SendNonHtmlHelpdeskEmail, src => src.Ignore());
        }

        /// <summary>
        /// Configures the company setting preference.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Can't limit mapping settings.")]
        private static void ConfigureCompanyDataDto()
        {
            Mapper.CreateMap<CompanySettingData, Data.Entity.CompanyData>()
                .ForMember(dst => dst.CompID, opt => opt.MapFrom(src => src.Id))
                .ForMember(dst => dst.ID, dst => dst.Ignore())
                .ForMember(dst => dst.Company, dst => dst.Ignore())
                .ForMember(dst => dst.SiteID, dst => dst.Ignore())
                .ForMember(dst => dst.LogoImage, dst => dst.Ignore())
                .ForMember(dst => dst.LogoImageContentType, dst => dst.Ignore())
                .ForSourceMember(src => src.Name, opt => opt.Ignore())
                .ForSourceMember(src => src.ContactPersonName, opt => opt.Ignore())
                .ForSourceMember(src => src.Address, opt => opt.Ignore())
                .ForSourceMember(src => src.Postcode, opt => opt.Ignore())
                .ForSourceMember(src => src.City, opt => opt.Ignore())
                .ForSourceMember(src => src.PhoneNumber, opt => opt.Ignore())
                .ForSourceMember(src => src.IsHelpdesk, opt => opt.Ignore())
                .ForSourceMember(src => src.HelpdeskEmail, opt => opt.Ignore())
                .ForSourceMember(src => src.FeedbackText, opt => opt.Ignore())
                .ForSourceMember(src => src.ContactPersonEmailAddress, opt => opt.Ignore())
                .ForSourceMember(src => src.UserId, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanySettingSiteConfiguration, opt => opt.Ignore())
                .ForSourceMember(src => src.ModifiedOn, opt => opt.Ignore())
                .ForSourceMember(src => src.IsShowSeparateWidgetForCompanyInternalNews, opt => opt.Ignore())
                .ForSourceMember(src => src.EnableHelpDeskChatAtCompanyLevel, opt => opt.Ignore())
                .ForSourceMember(src => src.EnableHelpdeskChat, opt => opt.Ignore())
                .ForSourceMember(src => src.EnableNpsFeedbackCampaign, opt => opt.Ignore())
                .ForSourceMember(src => src.IsAllowNpsFeedbackCampaign, opt => opt.Ignore());

            Mapper.CreateMap<CompanyDataDTO, CompanySettingData>()
                .ForMember(dst => dst.Id, opt => opt.MapFrom(src => src.CompID))
                .ForMember(dst => dst.Name, opt => opt.Ignore())
                .ForMember(dst => dst.ContactPersonName, opt => opt.Ignore())
                .ForMember(dst => dst.Address, opt => opt.Ignore())
                .ForMember(dst => dst.Postcode, opt => opt.Ignore())
                .ForMember(dst => dst.City, opt => opt.Ignore())
                .ForMember(dst => dst.PhoneNumber, opt => opt.Ignore())
                .ForMember(dst => dst.IsHelpdesk, opt => opt.Ignore())
                .ForMember(dst => dst.HelpdeskEmail, opt => opt.Ignore())
                .ForMember(dst => dst.FeedbackText, opt => opt.Ignore())
                .ForMember(dst => dst.ContactPersonEmailAddress, opt => opt.Ignore())
                .ForMember(dst => dst.UserId, opt => opt.Ignore())
                .ForMember(dst => dst.CompanySettingSiteConfiguration, opt => opt.Ignore())
                .ForMember(dst => dst.ModifiedOn, opt => opt.Ignore())
                .ForMember(dst => dst.LogVisitedDocumentAndSource, opt => opt.Ignore())
                .ForSourceMember(src => src.ID, src => src.Ignore())
                .ForSourceMember(src => src.Company, src => src.Ignore())
                .ForSourceMember(src => src.SiteID, src => src.Ignore())
                .ForMember(src => src.IsShowSeparateWidgetForCompanyInternalNews, opt => opt.Ignore())
                .ForMember(src => src.EnableHelpDeskChatAtCompanyLevel, opt => opt.Ignore())
                .ForMember(src => src.EnableHelpdeskChat, opt => opt.Ignore())
                .ForMember(src => src.EnableNpsFeedbackCampaign, opt => opt.Ignore())
                .ForMember(src => src.IsAllowNpsFeedbackCampaign, opt => opt.Ignore());

            Mapper.CreateMap<CompanyDataDTO, Logo>()
                .ForSourceMember(dst => dst.CompID, src => src.Ignore())
                .ForSourceMember(src => src.ID, src => src.Ignore())
                .ForSourceMember(src => src.Company, src => src.Ignore())
                .ForSourceMember(src => src.SiteID, src => src.Ignore());

            Mapper.CreateMap<CompanySettingSiteConfiguration, Data.Entity.CompanyData>()
                .ForMember(dst => dst.SiteID, opt => opt.MapFrom(src => src.SubSiteId))
                .ForMember(dst => dst.CompID, dst => dst.Ignore())
                .ForMember(dst => dst.Company, dst => dst.Ignore())
                .ForMember(dst => dst.ID, dst => dst.Ignore())
                .ForMember(dst => dst.LogoImage, opt => opt.MapFrom(src => src.Logo.LogoImage))
                .ForMember(dst => dst.LogoImageContentType, opt => opt.MapFrom(src => src.Logo.LogoImageContentType));

            Mapper.CreateMap<CompanyStatistic, Data.Entity.CompanyStatistic>()
                .ForMember(dst => dst.CompID, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(dst => dst.MaxUsers, opt => opt.MapFrom(src => src.MaximumUsers))
                .ForMember(dst => dst.TotalFreeUsers, opt => opt.MapFrom(src => src.TotalFreeUsers))
                .ForMember(dst => dst.TotalPaidUsers, opt => opt.MapFrom(src => src.TotalPaidUsers))
                .ForMember(dst => dst.ID, opt => opt.MapFrom(src => src.Id))
                .ForSourceMember(src => src.Month, src => src.Ignore())
                .ForSourceMember(src => src.Year, src => src.Ignore())
                .ForMember(dst => dst.Company, dst => dst.Ignore());

        }

        /// <summary>
        /// Configures the company setting site configuration preference.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Can't limit mapping settings.")]
        private static void ConfigureCompanySiteConfiguration()
        {
            Mapper.CreateMap<CompanySettingSiteConfiguration, CompanySiteAccess>()
                .ForMember(dst => dst.SiteID, opt => opt.MapFrom(src => src.SubSiteId))
                .ForMember(dst => dst.ID, dst => dst.Ignore())
                .ForMember(dst => dst.SiteInformation, opt => opt.Ignore())
                .ForMember(dst => dst.Company, dst => dst.Ignore())
                .ForMember(dst => dst.LastModified, dst => dst.Ignore())
                .ForMember(dst => dst.DateAdded, dst => dst.Ignore())
                .ForSourceMember(src => src.SubSiteName, opt => opt.Ignore())
                .ForMember(dst => dst.CompID, opt => opt.Ignore())
                .ForSourceMember(src => src.SubSiteName, opt => opt.Ignore())
                .ForSourceMember(src => src.IsLogoExists, opt => opt.Ignore())
                .ForSourceMember(src => src.Logo, opt => opt.Ignore());

            Mapper.CreateMap<CompanySiteAccessDTO, CompanySettingSiteConfiguration>()
                .ForMember(dst => dst.SubSiteId, opt => opt.MapFrom(src => src.SiteID))
                .ForMember(dst => dst.SubSiteName, opt => opt.MapFrom(src => src.SiteName))
                .ForMember(dst => dst.IsLogoExists, opt => opt.Ignore())
                .ForMember(src => src.Logo, opt => opt.Ignore())
                .ForSourceMember(src => src.ID, src => src.Ignore())
                .ForSourceMember(src => src.SiteInformation, opt => opt.Ignore())
                .ForSourceMember(src => src.Company, src => src.Ignore())
                .ForSourceMember(src => src.IsDefault, src => src.Ignore())
                .ForSourceMember(src => src.CompID, opt => opt.Ignore())
                .ForSourceMember(src => src.DateAdded, opt => opt.Ignore())
                .ForSourceMember(src => src.LastModified, opt => opt.Ignore());

            Mapper.CreateMap<SiteInformationDTO, CompanySettingSiteConfiguration>()
                .ForMember(dst => dst.SubSiteId, opt => opt.MapFrom(src => src.ID))
                .ForMember(dst => dst.SubSiteName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dst => dst.ThemeColor, opt => opt.Ignore())
                .ForMember(dst => dst.SecondaryThemeColor, opt => opt.Ignore())
                .ForMember(dst => dst.SecondaryThemeForeColor, opt => opt.Ignore())
                .ForMember(dst => dst.IsLogoExists, opt => opt.Ignore())
                .ForMember(src => src.Logo, opt => opt.Ignore())
                .ForSourceMember(src => src.Code, opt => opt.Ignore())
                .ForSourceMember(src => src.DefaultTheme, opt => opt.Ignore())
                .ForSourceMember(src => src.IsDefault, opt => opt.Ignore())
                .ForSourceMember(src => src.Alerts, opt => opt.Ignore())
                .ForSourceMember(src => src.HomepageTemplateSources, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanySiteAccesses, opt => opt.Ignore())
                .ForSourceMember(src => src.Contents, opt => opt.Ignore())
                .ForSourceMember(src => src.Dossiers, opt => opt.Ignore())
                .ForSourceMember(src => src.EmailPlaceholders, opt => opt.Ignore())
                .ForSourceMember(src => src.PreSelectionProfileSiteMappings, opt => opt.Ignore())
                .ForSourceMember(src => src.UserPreferences, opt => opt.Ignore())
                .ForSourceMember(src => src.HomepageBronnens, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the application user.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureAppUser()
        {
            Mapper.CreateMap<AppUserDTO, Model.BusinessModel.User.AppUser>()
                .ForMember(dest => dest.UserStatus, opt => opt.MapFrom(src => src.Status))
                .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompID))
                .ForMember(dest => dest.UseAlternativeUserId, opt => opt.MapFrom(src => src.UseAlternativeUserIdentification))
                .ForMember(dest => dest.IsUniversityUser, opt => opt.Ignore())
                .ForMember(dest => dest.UserRoles, opt => opt.Ignore())
                .ForMember(dest => dest.FinalEmail, opt => opt.Ignore())
                .ForMember(dest => dest.VerifiedEmail, opt => opt.Ignore());

            Mapper.CreateMap<UserDetails, Data.Entity.AppUser>()
                .ForMember(dest => dest.DocumentAnnotationHighlightedTexts, opt => opt.Ignore())
                .ForMember(dest => dest.DocumentAnnotations, opt => opt.Ignore())
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.CreateDate, opt => opt.Ignore())
                .ForMember(dest => dest.CompID, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(dest => dest.CurrentLogIn, opt => opt.Ignore())
                .ForMember(dest => dest.LastLogIn, opt => opt.MapFrom(src => src.LastLoginDate))
                .ForMember(dest => dest.BlockedOnDate, opt => opt.Ignore())
                .ForMember(dest => dest.DeactivationDate, opt => opt.Ignore())
                .ForMember(dest => dest.IsEmailVerified, opt => opt.Ignore())
                .ForMember(dest => dest.ActivationDate, opt => opt.Ignore())
                .ForMember(dest => dest.DeletedOn, opt => opt.Ignore())
                .ForMember(dest => dest.LastActivityOn, opt => opt.Ignore())
                .ForMember(dest => dest.SelfServiceUserLastActivatedOn, opt => opt.Ignore())
                .ForMember(dest => dest.LastLogOnBySso, opt => opt.Ignore())
                .ForMember(dest => dest.InvLogOnCount, opt => opt.MapFrom(src => src.LogOnCount))
                .ForMember(dest => dest.ApiSecretKey, opt => opt.Ignore())
                .ForMember(dest => dest.AppUserRoles, opt => opt.Ignore())
                .ForMember(dest => dest.DossierHeaderAlertMappings, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageAwarenesses, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageBronnens, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageDossiers, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageRssFeeds, opt => opt.Ignore())
                .ForMember(dest => dest.PreSelectionProfiles, opt => opt.Ignore())
                .ForMember(dest => dest.RecentlyViewedCompanies, opt => opt.Ignore())
                .ForMember(dest => dest.SharedAlerts, opt => opt.Ignore())
                .ForMember(dest => dest.SharedDossiers, opt => opt.Ignore())
                .ForMember(dest => dest.SharePreSelectionProfiles, opt => opt.Ignore())
                .ForMember(dest => dest.Alerts, opt => opt.Ignore())
                .ForMember(dest => dest.NewsletterRecipients, opt => opt.Ignore())
                .ForMember(dest => dest.NewsUserMappings, opt => opt.Ignore())
                .ForMember(dest => dest.ShareHomepageTemplateIndividuals, opt => opt.Ignore())
                .ForMember(dest => dest.UserPreferences, opt => opt.Ignore())
                .ForMember(dest => dest.Dossiers, opt => opt.Ignore())
                .ForMember(dest => dest.SSOStatus, opt => opt.Ignore())
                .ForMember(dest => dest.IsSsoPasswordGenerated, opt => opt.Ignore())
                .ForMember(dest => dest.Dossiers1, opt => opt.Ignore())
                .ForMember(dest => dest.UniqueId, opt => opt.Ignore())
                .ForMember(dest => dest.SharedDossiers1, opt => opt.Ignore())
                .ForSourceMember(src => src.IsSelfRegister, opt => opt.Ignore())
                .ForSourceMember(src => src.Url, opt => opt.Ignore())
                .ForMember(dest => dest.SendSourceAccessRightsChangeReport, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageWidgetPositions, opt => opt.Ignore())
                .ForMember(dest => dest.SendSourceAccessRightsChangeReport, opt => opt.MapFrom(src => src.IsSourceAccessRightChangeReportSend))
                .ForMember(dest => dest.WebsiteTourVisits, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageCustomLinks, opt => opt.Ignore())
                .ForMember(dest => dest.BookReadingLocks, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageKnowhowFilters, opt => opt.Ignore())
                .ForMember(dest => dest.DocumentBookmarks, opt => opt.Ignore())
                .ForMember(dest => dest.NpsFeedbackCampaignLogs, opt => opt.Ignore())
                .ForMember(dest => dest.NpsFeedbackCampaigns, opt => opt.Ignore())
                .ForMember(dest => dest.HelpCenterFeedbacks, opt => opt.Ignore())
                .ForMember(dest => dest.AutoLogOnKey, opt => opt.Ignore())
                .ForSourceMember(dest => dest.AllowToLoginViaAutoLoginToken, opt => opt.Ignore())
                .ForMember(dest => dest.AutoLogOnKey, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageLibraryCatalogs, opt => opt.Ignore())
                .ForMember(dest => dest.LogOnSession, opt => opt.Ignore())
                .ForMember(dest => dest.UserLevelAccesses, opt => opt.Ignore())
                .ForMember(dest => dest.BookshopBaskets, opt => opt.Ignore())
                .ForMember(dest => dest.Notifications, opt => opt.Ignore())
                .ForMember(dest => dest.AffiliationType, opt => opt.MapFrom(src => src.EducationPersonAffiliation))
                .ForMember(dest => dest.FirstLogOn, opt => opt.Ignore())
                .ForMember(dest => dest.CitationAcknowledgments, opt => opt.Ignore())
                .ForMember(dest => dest.UniversityEmployeeType, opt => opt.Ignore())
                .ForMember(dest => dest.SsoAccountValidatedOn, opt => opt.Ignore())
                .ForMember(dest => dest.OldEmailAddress, opt => opt.Ignore())
                .ForMember(dest => dest.OldSAMLSubject, opt => opt.Ignore())
                .ForMember(dest => dest.UniversityCompanyId, opt => opt.Ignore())
                .ForMember(dest => dest.AccountMovedOn, opt => opt.Ignore())
                .ForMember(dest => dest.UserFields, opt => opt.Ignore())
                .ForMember(dest => dest.UserProfessionalRoles, opt => opt.Ignore())
                .ForMember(dest => dest.UserDiscipline, opt => opt.Ignore())
                .ForMember(dest => dest.UserDisciplineId, opt => opt.Ignore())
                .ForMember(dest => dest.AlumniUserMoveQueues, opt => opt.Ignore())
                .ForMember(dest => dest.BookshopBookPurchaseQuestionnaires, opt => opt.Ignore())
                .ForMember(dest => dest.ReportExportSchedules, opt => opt.Ignore())
                .ForMember(dest => dest.DocumentAnnotationDossierNoteMappings, opt => opt.Ignore());
            Mapper.CreateMap<MoveToAlumniCompanyFieldData, FieldData>();
        }

        /// <summary>
        /// Configures the news.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureNews()
        {
            Mapper.CreateMap<NewsDTO, NewsListItem>()
                .ForMember(dst => dst.CreatedBy, opt => opt.MapFrom(dst => dst.CreatedByUserName))
                .ForMember(dst => dst.IsExpired, opt => opt.Ignore());

            Mapper.CreateMap<Data.Entity.News, Model.BusinessModel.Content.News>()
                .ForMember(dst => dst.Content, opt => opt.MapFrom(dst => dst.News1))
                .ForMember(dst => dst.SubSiteId, opt => opt.MapFrom(dst => dst.SiteID))
                .ForMember(dst => dst.CompanyId, opt => opt.MapFrom(dst => dst.CompID))
                .ForMember(dst => dst.LoggedInUserId, opt => opt.Ignore())
                .ForMember(dst => dst.Status, opt => opt.Ignore())
                .ForMember(dst => dst.IsExpired, opt => opt.Ignore())
                .ForMember(dst => dst.SelectedRoles, opt => opt.Ignore())
                .ForMember(dst => dst.UserDetails, opt => opt.Ignore())
                .ForMember(dst => dst.IsReUploadUsers, opt => opt.Ignore())
                .ForSourceMember(x => x.NewsAccessCodes, opt => opt.Ignore())
                .ForMember(dst => dst.SelectedAccessCodes, opt => opt.Ignore())
                .ForSourceMember(dst => dst.NewsCustomerSegments, opt => opt.Ignore())
                .ForSourceMember(dst => dst.NewsUserMappings, opt => opt.Ignore())
                .ForSourceMember(dst => dst.NewsLanguageMappings, opt => opt.Ignore())
                .ForMember(dst => dst.SelectedLanguageCodes, opt => opt.Ignore())
                .ForMember(dst => dst.SelectedCustomerSegments, opt => opt.Ignore());

            Mapper.CreateMap<Model.BusinessModel.Content.News, Data.Entity.News>()
                .ForMember(dst => dst.News1, opt => opt.MapFrom(dst => dst.Content))
                .ForMember(dst => dst.CompID, opt => opt.MapFrom(dst => dst.CompanyId))
                .ForMember(dst => dst.DateAdded, opt => opt.Ignore())
                .ForMember(dst => dst.SiteID, opt => opt.MapFrom(dst => dst.SubSiteId))
                .ForMember(x => x.NewsSecurityRoles, opt => opt.Ignore())
                .ForSourceMember(dst => dst.SelectedRoles, opt => opt.Ignore())
                .ForSourceMember(dst => dst.SelectedAccessCodes, opt => opt.Ignore())
                .ForSourceMember(dst => dst.IsReUploadUsers, opt => opt.Ignore())
                .ForMember(x => x.NewsAccessCodes, opt => opt.Ignore())
                .ForMember(dst => dst.NewsCustomerSegments, opt => opt.Ignore())
                .ForMember(dst => dst.NewsUserMappings, opt => opt.Ignore())
                .ForMember(dst => dst.NewsLanguageMappings, opt => opt.Ignore())
                .ForSourceMember(dst => dst.SelectedLanguageCodes, opt => opt.Ignore())
                .ForSourceMember(dst => dst.SelectedCustomerSegments, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the access codes.
        /// </summary>
        private static void ConfigureAccessCodes()
        {
            Mapper.CreateMap<AccessCodesDTO, AccessCodes>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AccessCodeID))
                .ForMember(dest => dest.AccessCode, opt => opt.MapFrom(src => src.AccessCode1));
        }

        /// <summary>
        /// Configures the access rights details.
        /// </summary>
        private static void ConfigureAccessRightsDetails()
        {
            Mapper.CreateMap<AccessRightDetailDTO, InvoiceReportItem>()
                .ForSourceMember(src => src.ID, opt => opt.Ignore())
                .ForSourceMember(src => src.Remarks, opt => opt.Ignore())
                .ForSourceMember(src => src.UserID, opt => opt.Ignore())
                .ForSourceMember(src => src.PublisherID, opt => opt.Ignore())
                .ForSourceMember(src => src.CompID, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the external dossier company whitelist.
        /// </summary>
        private static void ConfigureExternalDossierEmailDomainWhiteList()
        {
            Mapper.CreateMap<Data.Entity.ExternalDossierEmailDomainWhitelist, Model.BusinessModel.Company.ExternalDossierEmailDomainWhitelist>()
                .ForSourceMember(src => src.Company, src => src.Ignore())
                .ForMember(dst => dst.SendExternalDossierWhitelistRemoveData, dst => dst.Ignore());

            Mapper.CreateMap<Model.BusinessModel.Company.ExternalDossierEmailDomainWhitelist, Data.Entity.ExternalDossierEmailDomainWhitelist>()
                .ForMember(dst => dst.Company, dst => dst.Ignore())
                .ForSourceMember(src => src.SendExternalDossierWhitelistRemoveData, src => src.Ignore());
        }

        /// <summary>
        /// Configures the application type list.
        /// </summary>
        private static void ConfigureApplicationTypeList()
        {
            Mapper.CreateMap<Application, Model.BusinessModel.Reports.Application>()
                .ForMember(dst => dst.Id, opt => opt.MapFrom(src => src.AppID))
                .ForMember(dst => dst.ApplicationName, opt => opt.MapFrom(src => src.AppName));
        }

        /// <summary>
        /// Configures the segment type list.
        /// </summary>
        private static void ConfigureSegmentTypeList()
        {
            Mapper.CreateMap<Data.Entity.CustomerSegment, Model.BusinessModel.Reports.CustomerSegment>();
        }

        /// <summary>
        /// Configures the company data.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        private static void ConfigureCompanyData()
        {
            Mapper.CreateMap<CompanyDTO, Model.BusinessModel.Company.CompanyData>()
                .ForMember(dst => dst.CompanyId, opt => opt.MapFrom(dst => dst.CompID))
                .ForMember(dst => dst.CompanyName, opt => opt.MapFrom(dst => dst.Name))
                .ForMember(dst => dst.ContractStartDate, opt => opt.MapFrom(dst => dst.Contract_Start))
                .ForMember(dst => dst.ContractEndDate, opt => opt.MapFrom(dst => dst.Contract_End))
                .ForMember(dst => dst.MaximumUser, opt => opt.MapFrom(dst => dst.MaxUsers))
                .ForMember(dst => dst.SapId, opt => opt.MapFrom(src => src.SAPId))
                .ForMember(dst => dst.TotalUsers, opt => opt.Ignore())
                .ForMember(dst => dst.SessionRequestVariable, opt => opt.Ignore())
                .ForSourceMember(src => src.Address, opt => opt.Ignore())
                .ForSourceMember(src => src.Postcode, opt => opt.Ignore())
                .ForSourceMember(src => src.City, opt => opt.Ignore())
                .ForSourceMember(src => src.PhoneNo, src => src.Ignore())
                .ForSourceMember(src => src.MarkDeleted, src => src.Ignore())
                .ForSourceMember(src => src.ConPerName, src => src.Ignore())
                .ForSourceMember(src => src.IsHelpdesk, opt => opt.Ignore())
                .ForSourceMember(src => src.HelpdeskEmail, opt => opt.Ignore())
                .ForSourceMember(src => src.SendNonHtmlHelpdeskEmail, opt => opt.Ignore())
                .ForSourceMember(src => src.FeedbackText, opt => opt.Ignore())
                .ForSourceMember(src => src.SendBlockNotification, src => src.Ignore())
                .ForSourceMember(src => src.PublisherID, src => src.Ignore())
                .ForSourceMember(src => src.IsPublisher, src => src.Ignore())
                .ForSourceMember(src => src.IsReportingtoPublisher, src => src.Ignore())
                .ForSourceMember(src => src.SubscriptionType, src => src.Ignore())
                .ForSourceMember(src => src.ContractAgreements, src => src.Ignore())
                .ForSourceMember(src => src.PriContPerEmailAdd, src => src.Ignore())
                .ForSourceMember(src => src.PriContPerFunction, src => src.Ignore())
                .ForSourceMember(src => src.NotifyInternalNews, src => src.Ignore())
                .ForSourceMember(src => src.IsUseKluwerEIP, src => src.Ignore())
                .ForSourceMember(src => src.IsAllowInternalContent, src => src.Ignore())
                .ForSourceMember(src => src.IsMailtoAdmins, src => src.Ignore())
                .ForSourceMember(src => src.IsAllowAccountDeactivation, src => src.Ignore())
                .ForSourceMember(src => src.IsExcludeKluwerAccessRightsCheck, src => src.Ignore())
                .ForSourceMember(src => src.IsSendUserMailsForPilot, src => src.Ignore())
                .ForSourceMember(src => src.SendUserMailsAfterDays, src => src.Ignore())
                .ForSourceMember(src => src.IsUserMailsSent, src => src.Ignore())
                .ForSourceMember(src => src.IsNoAutocorrectKluwerAccessRights, src => src.Ignore())
                .ForSourceMember(src => src.WhitelistedIpAddressForPublisherSubscriptionApi, src => src.Ignore())
                .ForSourceMember(src => src.IsAllowAccessToPublisherSubscriptionApi, src => src.Ignore())
                .ForSourceMember(src => src.DeletedOn, src => src.Ignore())
                .ForSourceMember(src => src.EnableEnhancedInternalKnowHowAccess, src => src.Ignore())
                .ForSourceMember(src => src.AllowSelfService, src => src.Ignore())
                .ForSourceMember(src => src.CompanyType, src => src.Ignore())
                .ForSourceMember(src => src.IsDisplayKnowhowOnPhp, src => src.Ignore())
                .ForSourceMember(src => src.AllowInterCompanyDossierSharing, src => src.Ignore())
                .ForSourceMember(src => src.ExternalDossierEmailDomainWhitelists, src => src.Ignore())
                .ForSourceMember(src => src.CompanyDatas, src => src.Ignore())
                .ForSourceMember(src => src.CompanySiteAccesses, src => src.Ignore())
                .ForSourceMember(src => src.CompanyStatistics, src => src.Ignore())
                .ForSourceMember(src => src.HomepageTemplates, src => src.Ignore())
                .ForSourceMember(src => src.KnowhowCustomers, src => src.Ignore())
                .ForSourceMember(src => src.RecentlyViewedCompanies, src => src.Ignore())
                .ForSourceMember(src => src.SelfServiceEmailSuffixes, src => src.Ignore())
                .ForSourceMember(src => src.SyncProgramRegistrationCodes, src => src.Ignore())
                .ForSourceMember(src => src.IsIgnoreSso, src => src.Ignore())
                .ForSourceMember(src => src.IsSsoPasswordGenerated, src => src.Ignore())
                .ForMember(dst => dst.Status, opt => opt.Ignore())
                .ForMember(dst => dst.NumberOfDaysToCompleteContract, opt => opt.Ignore())
                .ForMember(dst => dst.TotalPaidUser, opt => opt.Ignore())
                .ForMember(dst => dst.TotalFreeUser, opt => opt.Ignore())
                .ForMember(dst => dst.Segment, opt => opt.Ignore())
                .ForMember(dst => dst.Subsegment, opt => opt.Ignore())
                .ForMember(dst => dst.AccountManager, opt => opt.Ignore())
                .ForMember(dst => dst.ContactPersonInformation, opt => opt.Ignore())
                .ForMember(dst => dst.IsSsoEnabled, opt => opt.Ignore())
                .ForMember(dst => dst.IsAllowAllUsersAccessToLibraryShop, opt => opt.Ignore())
                .ForSourceMember(src => src.IsInternalCompany, src => src.Ignore())
                .ForSourceMember(src => src.DateAdded, src => src.Ignore())
                .ForSourceMember(src => src.IsAllowNpsFeedbackCampaign, src => src.Ignore())
                .ForSourceMember(src => src.EnableNpsFeedbackCampaign, src => src.Ignore())
                .ForSourceMember(src => src.EnableNpsDashboard, src => src.Ignore())
                .ForSourceMember(src => src.IsAllowCheckInForUser, src => src.Ignore())
                .ForSourceMember(src => src.IsAllowToGenerateAutomaticBookCode, src => src.Ignore())
                .ForSourceMember(src => src.AlternativeUserId, src => src.Ignore())
                .ForSourceMember(src => src.IsAllowUserLevelPasswordGeneration, src => src.Ignore())
                .ForSourceMember(src => src.BookCodeStartValue, src => src.Ignore())
                .ForSourceMember(src => src.RestrictMultipleLoginSessions, src => src.Ignore())
                .ForSourceMember(src => src.AllowPublisherToIncludeBookInAcademicBookshop, src => src.Ignore());
        }

        /// <summary>
        /// Configures the site information data.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureSiteInformationData()
        {
            Mapper.CreateMap<CompanySiteAccessDTO, SubSiteInformation>()
                .ForMember(dst => dst.Id, opt => opt.MapFrom(dst => dst.SiteID))
                .ForMember(dst => dst.Name, opt => opt.MapFrom(dst => dst.SiteName))
                .ForMember(dst => dst.Code, dst => dst.Ignore())
                .ForMember(dst => dst.DefaultTheme, dst => dst.Ignore())
                .ForMember(dst => dst.IsDefault, opt => opt.MapFrom(dst => dst.IsDefault))
                .ForSourceMember(src => src.ID, src => src.Ignore())
                .ForSourceMember(src => src.ThemeColor, opt => opt.Ignore())
                .ForSourceMember(src => src.SiteInformation, opt => opt.Ignore())
                .ForSourceMember(src => src.Company, src => src.Ignore())
                .ForSourceMember(src => src.CompID, opt => opt.Ignore())
                .ForSourceMember(src => src.SecondaryThemeColor, opt => opt.Ignore())
                .ForSourceMember(src => src.SecondaryThemeForeColor, opt => opt.Ignore())
                .ForSourceMember(src => src.DateAdded, opt => opt.Ignore())
                .ForSourceMember(src => src.LastModified, opt => opt.Ignore());

            Mapper.CreateMap<SiteInformationDTO, SubSiteInformation>()
                .ForMember(dst => dst.Id, opt => opt.MapFrom(dst => dst.ID))
                .ForMember(dst => dst.Name, opt => opt.MapFrom(dst => dst.Name))
                .ForMember(dst => dst.Code, opt => opt.MapFrom(dst => dst.Code))
                .ForMember(dst => dst.DefaultTheme, opt => opt.MapFrom(dst => dst.DefaultTheme))
                .ForMember(dst => dst.IsDefault, opt => opt.MapFrom(dst => dst.IsDefault))
                .ForSourceMember(src => src.EmailPlaceholders, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanySiteAccesses, opt => opt.Ignore())
                .ForSourceMember(src => src.PreSelectionProfileSiteMappings, opt => opt.Ignore())
                .ForSourceMember(src => src.Contents, src => src.Ignore())
                .ForSourceMember(src => src.HomepageBronnens, opt => opt.Ignore())
                .ForSourceMember(src => src.Alerts, opt => opt.Ignore())
                .ForSourceMember(src => src.HomepageTemplateSources, src => src.Ignore())
                .ForSourceMember(src => src.UserPreferences, opt => opt.Ignore())
                .ForSourceMember(src => src.Dossiers, src => src.Ignore());
        }

        ///<summary>
        ///  Configures the source request.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureSourceRequest()
        {
            Mapper.CreateMap<SourceRequest, SourceListRequest>()
                .ForMember(dest => dest.SortBy, opt => opt.Ignore())
                .ForMember(dest => dest.SearchTextIndex, opt => opt.Ignore())
                .ForMember(dest => dest.SearchAction, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanyId, src => src.Ignore())
                .ForSourceMember(src => src.IsCompanyAccessRequested, src => src.Ignore())
                .ForSourceMember(src => src.PreventSorting, src => src.Ignore())
                .ForSourceMember(src => src.SubSiteId, src => src.Ignore())
                .ForSourceMember(src => src.IsAllSubSiteAccessRequested, src => src.Ignore())
                .ForSourceMember(src => src.SetLanguageFilter, src => src.Ignore())
                .ForMember(dest => dest.AlphabeticalFilters, opt => opt.Ignore())
                .ForMember(dest => dest.ApplicationName, opt => opt.Ignore())
                .ForMember(dest => dest.AlertId, opt => opt.Ignore())
                .ForMember(dest => dest.ExecutionMode, opt => opt.Ignore())
                .ForMember(dest => dest.InitiatedFrom, opt => opt.Ignore())
                .ForMember(dest => dest.LastSearchDate, opt => opt.Ignore())
                .ForMember(dest => dest.Days, opt => opt.Ignore())
                .ForMember(dest => dest.PreventLastSearchUpdate, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the homepage source.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Can't limit mapping settings.")]
        private static void ConfigureHomepageSource()
        {
            Mapper.CreateMap<SourceItem, HomepageSourceResponse>()
                .ForMember(dst => dst.TitleId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dst => dst.IsReference, opt => opt.MapFrom(src => src.ShowDocument))
                .ForMember(dst => dst.SourceType, opt => opt.MapFrom(src => src.SourceTypes))
                .ForMember(dst => dst.LawAreas, opt => opt.MapFrom(src => src.LawAreas))
                .ForMember(dst => dst.Description, opt => opt.MapFrom(src => src.Summary))
                .ForMember(dst => dst.IsPinned, opt => opt.Ignore())
                .ForMember(dst => dst.ModifiedDate, opt => opt.Ignore())
                .ForSourceMember(src => src.FormattedIssueNumber, src => src.Ignore())
                .ForSourceMember(src => src.DocumentId, src => src.Ignore())
                .ForSourceMember(src => src.AllowSearch, src => src.Ignore())
                .ForSourceMember(src => src.FormattedPublicationDate, src => src.Ignore())
                .ForSourceMember(src => src.IssueNumber, src => src.Ignore())
                .ForSourceMember(src => src.IssueYear, src => src.Ignore())
                .ForSourceMember(src => src.SourceType, src => src.Ignore())
                .ForSourceMember(src => src.PublicationDate, src => src.Ignore());
        }

        /// <summary>
        /// Configures the content of the internal.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureInternalContent()
        {
            Mapper.CreateMap<SaveInternalContentRequest, InternalContent>()
                .ForMember(dest => dest.MarkDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.DateCreated, opt => opt.Ignore())
                .ForMember(dest => dest.DateModified, opt => opt.Ignore())
                .ForMember(dest => dest.DateDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.Company, opt => opt.Ignore())
                .ForMember(dest => dest.Version, opt => opt.Ignore())
                .ForMember(dest => dest.InternalContentAuthors, opt => opt.Ignore())
                .ForMember(dest => dest.InternalContentLawAreas, opt => opt.Ignore())
                .ForMember(dest => dest.InternalContentKeywords, opt => opt.Ignore());

            Mapper.CreateMap<InternalContent, InternalContentDetail>()
                .ForMember(dest => dest.Authors, opt => opt.Ignore())
                .ForMember(dest => dest.LawAreas, opt => opt.Ignore())
                .ForMember(dest => dest.Keywords, opt => opt.Ignore())
                .ForSourceMember(src => src.Version, opt => opt.Ignore())
                .ForSourceMember(src => src.Company, opt => opt.Ignore())
                .ForSourceMember(src => src.InternalContentAuthors, opt => opt.Ignore())
                .ForSourceMember(src => src.InternalContentLawAreas, opt => opt.Ignore())
                .ForSourceMember(src => src.InternalContentKeywords, opt => opt.Ignore());

            Mapper.CreateMap<SaveInternalContentRequest, InternalContentXmlRequest>()
                .ForMember(dest => dest.CompanyName, opt => opt.Ignore())
                .ForMember(dest => dest.UserEmailAddress, opt => opt.Ignore())
                .ForMember(dest => dest.AccessCode, opt => opt.Ignore())
                .ForMember(dest => dest.Text, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanyId, dst => dst.Ignore())
                .ForSourceMember(src => src.RelationType, dst => dst.Ignore())
                .ForSourceMember(src => src.Language, dst => dst.Ignore())
                .ForSourceMember(src => src.IsFileUploaded, dst => dst.Ignore())
                .ForSourceMember(src => src.IsUploadedToBackEnd, dst => dst.Ignore())
                .ForSourceMember(src => src.UploadedByUserId, dst => dst.Ignore())
                .ForSourceMember(src => src.IsOpenInViewer, dst => dst.Ignore())
                .ForSourceMember(src => src.Id, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the document.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureFallback()
        {
            Mapper.CreateMap<DocumentFallbackDTO, FallbackSetting>()
                .ForMember(dst => dst.UserId, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanyId, opt => opt.Ignore())
                .ForMember(dst => dst.CompanyName, opt => opt.MapFrom(src => src.CompanyName))
                .ForMember(dst => dst.ActivationDate, opt => opt.MapFrom(src => src.ActivationDate));

            Mapper.CreateMap<FallbackSetting, DocumentFallbackDTO>()
                .ForMember(dst => dst.CompanyName, opt => opt.MapFrom(src => src.CompanyName))
                .ForMember(dst => dst.ActivationDate, opt => opt.MapFrom(src => src.ActivationDate))
                .ForMember(dst => dst.CompanyId, opt => opt.Ignore())
                .ForSourceMember(src => src.UserId, opt => opt.Ignore());

            Mapper.CreateMap<FallbackSetting, DocumentFallback>()
                .ForMember(dst => dst.ActivationDate, opt => opt.MapFrom(src => src.ActivationDate))
                .ForSourceMember(src => src.CompanyName, opt => opt.Ignore())
                .ForSourceMember(src => src.UserId, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the publisher.
        /// </summary>
        private static void ConfigurePublisher()
        {
            Mapper.CreateMap<Data.Entity.Publisher, PublisherDetail>()
                .ForMember(dst => dst.Id, opt => opt.MapFrom(src => src.ID));

            Mapper.CreateMap<PublisherDTO, PublisherData>()
                .ForMember(dst => dst.Id, opt => opt.MapFrom(src => src.ID));
        }

        /// <summary>
        /// Configures the company detail.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureCompanyDetail()
        {
            Mapper.CreateMap<Data.Entity.Company, CompanyDetail>()
                .ForMember(dst => dst.PrimaryContact, opt => opt.Ignore())
                .ForMember(dst => dst.ActualUsers, opt => opt.Ignore())
                .ForMember(dst => dst.FreeUsers, opt => opt.Ignore())
                .ForMember(dst => dst.CompanyOptions, opt => opt.Ignore())
                .ForMember(dst => dst.CompanySubSiteAccess, opt => opt.Ignore())
                .ForMember(dst => dst.Id, opt => opt.MapFrom(src => src.CompID))
                .ForMember(dst => dst.ContractStartDate, opt => opt.MapFrom(src => src.Contract_Start))
                .ForMember(dst => dst.ContractEndDate, opt => opt.MapFrom(src => src.Contract_End))
                .ForMember(dst => dst.LoggedInUserId, opt => opt.Ignore())
                .ForSourceMember(src => src.ModifiedOn, opt => opt.Ignore())
                .ForSourceMember(src => src.IsShowSeparateWidgetForCompanyInternalNews, opt => opt.Ignore())
                .ForSourceMember(src => src.EnableHelpDeskChatAtCompanyLevel, opt => opt.Ignore())
                .ForSourceMember(src => src.DateAdded, opt => opt.Ignore())
                .ForSourceMember(src => src.IsAllowNpsFeedbackCampaign, opt => opt.Ignore())
                .ForSourceMember(src => src.UniqueId, opt => opt.Ignore())
                .ForSourceMember(src => src.IsAllowReportingToPublisherSdu, opt => opt.Ignore())
                .ForSourceMember(src => src.RestrictMultipleLoginSessions, opt => opt.Ignore())
                .ForSourceMember(src => src.IsAllowReportingToPublisherBju, opt => opt.Ignore())
                .ForMember(dst => dst.CustomerSegmentsGroup, opt => opt.Ignore())
                .ForMember(src => src.MetadataDeliveryFormat, opt => opt.MapFrom(src => src.MetadataDeliveryFormat))
                .ForMember(src => src.BillingMethod, opt => opt.MapFrom(src => src.BillingMethod))
                .ForMember(src => src.BillingEmailAddress, opt => opt.MapFrom(src => src.BillingEmailAddress))
                .ForMember(src => src.AccountManager, opt => opt.MapFrom(src => src.AccountManager))
                .ForMember(dst => dst.SapIdBilling, opt => opt.MapFrom(src => src.SAPIdBilling))
                .ForMember(dst => dst.SapIdContactPerson, opt => opt.MapFrom(src => src.SAPIdContactPerson))
                .ForMember(dst => dst.SapIdSoldTo, opt => opt.MapFrom(src => src.SAPIdSoldTo))
                .ForMember(dst => dst.SapIdSoldTo, opt => opt.MapFrom(src => src.SAPIdSoldTo))
                .ForMember(dst => dst.CompanyLanguageAccesses, opt => opt.Ignore())
                .ForMember(dst => dst.BillingInformation, opt => opt.Ignore());

            Mapper.CreateMap<CompanyDetail, Data.Entity.Company>()
                .ForMember(dst => dst.CompID, opt => opt.MapFrom(src => src.Id))
                .ForMember(dst => dst.Contract_Start, opt => opt.MapFrom(src => src.ContractStartDate))
                .ForMember(dst => dst.Contract_End, opt => opt.MapFrom(src => src.ContractEndDate))
                .ForMember(dst => dst.MarkDeleted, dst => dst.Ignore())
                .ForMember(dst => dst.SendBlockNotification, opt => opt.MapFrom(src => src.CompanyOptions.SendBlockNotification))
                .ForMember(dst => dst.IsReportingtoPublisher, opt => opt.MapFrom(src => src.CompanyOptions.IsAllowReportingToPublisher))
                .ForMember(dst => dst.SubscriptionType, dst => dst.Ignore())
                .ForMember(dst => dst.NotifyInternalNews, opt => opt.MapFrom(src => src.CompanyOptions.NotifyInternalNews))
                .ForMember(dst => dst.IsUseKluwerEIP, opt => opt.MapFrom(src => src.CompanyOptions.IsUseKluwerEip))
                .ForMember(dst => dst.IsAllowInternalContent, opt => opt.MapFrom(src => src.CompanyOptions.IsAllowInternalContent))
                .ForMember(dst => dst.IsMailtoAdmins, opt => opt.MapFrom(src => src.CompanyOptions.IsMailtoAdmins))
                .ForMember(dst => dst.IsAllowAccountDeactivation, opt => opt.MapFrom(src => src.CompanyOptions.IsAllowAccountDeactivation))
                .ForMember(dst => dst.IsExcludeKluwerAccessRightsCheck, opt => opt.MapFrom(src => src.CompanyOptions.IsExcludeKluwerAccessRightsCheck))
                .ForMember(dst => dst.IsSendUserMailsForPilot, opt => opt.MapFrom(src => src.CompanyOptions.IsSendUserMailsForPilot))
                .ForMember(dst => dst.IsUserMailsSent, dst => dst.Ignore())
                .ForMember(dst => dst.IsNoAutocorrectKluwerAccessRights, opt => opt.MapFrom(src => src.CompanyOptions.IsNoAutocorrectKluwerAccessRights))
                .ForMember(dst => dst.DeletedOn, dst => dst.Ignore())
                .ForMember(dst => dst.EnableEnhancedInternalKnowHowAccess, opt => opt.MapFrom(src => src.CompanyOptions.EnableEnhancedInternalKnowhowAccess))
                .ForMember(dst => dst.AllowSelfService, opt => opt.MapFrom(src => src.CompanyOptions.IsAllowSelfService))
                .ForMember(dst => dst.IsDisplayKnowhowOnPhp, opt => opt.MapFrom(src => src.CompanyOptions.IsDisplayKnowhowOnPhp))
                .ForMember(dst => dst.AllowInterCompanyDossierSharing, opt => opt.MapFrom(src => src.CompanyOptions.AllowInterCompanyDossierSharing))
                .ForMember(dst => dst.EnableHelpDeskChat, opt => opt.MapFrom(src => src.CompanyOptions.EnableHelpdeskChat))
                .ForMember(dst => dst.IsInternalCompany, opt => opt.MapFrom(src => src.CompanyOptions.IsInternalCompany))
                .ForMember(dst => dst.CompanyDatas, dst => dst.Ignore())
                .ForMember(dst => dst.CompanySiteAccesses, dst => dst.Ignore())
                .ForMember(dst => dst.CompanyStatistics, dst => dst.Ignore())
                .ForMember(dst => dst.HomepageTemplates, dst => dst.Ignore())
                .ForMember(dst => dst.KnowhowCustomers, dst => dst.Ignore())
                .ForMember(dst => dst.RecentlyViewedCompanies, dst => dst.Ignore())
                .ForMember(dst => dst.SyncProgramRegistrationCodes, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSSODetails, dst => dst.Ignore())
                .ForMember(dst => dst.ExternalDossierEmailDomainWhitelists, dst => dst.Ignore())
                .ForMember(dst => dst.SelfServiceEmailSuffixes, dst => dst.Ignore())
                .ForMember(dst => dst.ConPerName, opt => opt.MapFrom(src => src.PrimaryContact.Name))
                .ForMember(dst => dst.Address, opt => opt.MapFrom(src => src.PrimaryContact.Address))
                .ForMember(dst => dst.Postcode, opt => opt.MapFrom(src => src.PrimaryContact.Postcode))
                .ForMember(dst => dst.City, opt => opt.MapFrom(src => src.PrimaryContact.City))
                .ForMember(dst => dst.PhoneNo, opt => opt.MapFrom(src => src.PrimaryContact.PhoneNo))
                .ForMember(dst => dst.PriContPerEmailAdd, opt => opt.MapFrom(src => src.PrimaryContact.EmailAddress))
                .ForMember(dst => dst.PriContPerFunction, opt => opt.MapFrom(src => src.PrimaryContact.FunctionArea))
                .ForMember(dst => dst.CustomerSSOConfigurations, dst => dst.Ignore())
                .ForMember(dst => dst.ModifiedOn, dst => dst.Ignore())
                .ForMember(dst => dst.LogVisitedDocumentAndSource, opt => opt.MapFrom(src => src.CompanyOptions.LogVisitedDocumentAndSource))
                .ForMember(dst => dst.IsShowSeparateWidgetForCompanyInternalNews, dst => dst.Ignore())
                .ForMember(dst => dst.EnableHelpDeskChatAtCompanyLevel, dst => dst.Ignore())
                .ForMember(dst => dst.DateAdded, dst => dst.Ignore())
                .ForMember(dst => dst.SourceAccessRightsChanges, dst => dst.Ignore())
                .ForMember(src => src.EnableNpsFeedbackCampaign, opt => opt.MapFrom(src => src.CompanyOptions.EnableNpsFeedbackCampaign))
                .ForMember(src => src.EnableNpsDashboard, opt => opt.MapFrom(src => src.CompanyOptions.EnableNpsDashboard))
                .ForMember(src => src.IsAllowNpsFeedbackCampaign, opt => opt.Ignore())
                .ForMember(dst => dst.CustomerSegment, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegmentId, dst => dst.Ignore())
                .ForMember(dst => dst.UniqueId, dst => dst.Ignore())
                .ForMember(src => src.IsAllowLibraryBooksViaAPI, opt => opt.MapFrom(src => src.CompanyOptions.IsAllowLibraryBooksViaApi))
                .ForMember(src => src.IsAllowAccessToLibraryCatalog, opt => opt.MapFrom(src => src.CompanyOptions.IsAllowAccessToLibraryCatalog))
                .ForSourceMember(src => src.CustomerSegmentsGroup, opt => opt.Ignore())
                .ForMember(dst => dst.BookContracts, dst => dst.Ignore())
                .ForMember(src => src.MetadataDeliveryFormat, opt => opt.MapFrom(src => src.MetadataDeliveryFormat))
                .ForMember(src => src.BillingMethod, opt => opt.MapFrom(src => src.BillingMethod))
                .ForMember(src => src.BillingEmailAddress, opt => opt.MapFrom(src => src.BillingEmailAddress))
                .ForMember(src => src.AccountManager, opt => opt.MapFrom(src => src.AccountManager))
                .ForMember(dst => dst.LibraryCredits, dst => dst.Ignore())
                .ForMember(dst => dst.LibraryBooks, dst => dst.Ignore())
                .ForMember(dst => dst.LibraryCatalogs, dst => dst.Ignore())
                .ForMember(dst => dst.NpsFeedbackCampaigns, opt => opt.Ignore())
                .ForMember(dst => dst.IsAllowReportingToPublisherSdu, opt => opt.MapFrom(src => src.CompanyOptions.IsAllowReportingToPublisherSdu))
                .ForMember(dst => dst.IsAllowReportingToPublisherBju, opt => opt.MapFrom(src => src.CompanyOptions.IsAllowReportingToPublisherBju))
                .ForMember(dst => dst.NpsFeedbackCampaignStatistics, opt => opt.Ignore())
                .ForMember(dst => dst.IsAllowToBorrowLibraryCatalog, opt => opt.MapFrom(src => src.CompanyOptions.IsAllowToBorrowLibraryCatalog))
                .ForMember(dst => dst.AllowAccessOfSourceUsageReportToPublisherAdmin, opt => opt.MapFrom(src => src.CompanyOptions.AllowAccessOfSourceUsageReportToPublisherAdmin))
                .ForMember(dst => dst.SAPId, opt => opt.MapFrom(src => src.SapId))
                .ForMember(src => src.IsAllowToUseDocumentApi, opt => opt.MapFrom(src => src.CompanyOptions.IsAllowToUseDocumentApi))
                .ForMember(src => src.IsAllowAccessToContentApi, opt => opt.MapFrom(src => src.CompanyOptions.IsAllowAccessToContentApi))
                .ForMember(src => src.AllowToLoginViaAutoLoginToken, opt => opt.MapFrom(src => src.CompanyOptions.AllowToLoginViaAutoLoginToken))
                .ForMember(src => src.IsAllowToGenerateAutomaticBookCode, opt => opt.MapFrom(src => src.CompanyOptions.IsAllowToGenerateAutomaticBookCode))
                .ForMember(dst => dst.ContentApiPublisherAccesses, opt => opt.Ignore())
                .ForMember(dst => dst.ContentApiWhitelistedIpAddresses, opt => opt.Ignore())
                .ForMember(dst => dst.LibraryCollectionAccesses, opt => opt.Ignore())
                .ForMember(dst => dst.IsAllowCheckInForUser, opt => opt.MapFrom(src => src.CompanyOptions.IsAllowCheckInForUser))
                .ForMember(dst => dst.RestrictMultipleLoginSessions, opt => opt.MapFrom(src => src.CompanyOptions.RestrictMultipleLoginSessions))
                .ForMember(dst => dst.LibraryCatalogTopics, opt => opt.Ignore())
                .ForMember(dst => dst.CompanyLanguageAccesses, opt => opt.Ignore())
                .ForMember(dst => dst.AllowAllUsersAccessToLibraryShop, opt => opt.MapFrom(src => src.CompanyOptions.AllowAllUsersAccessToLibraryShop))
                .ForMember(dst => dst.InvoiceAddress, opt => opt.MapFrom(src => src.BillingInformation.Address))
                .ForMember(dst => dst.InvoicePostCode, opt => opt.MapFrom(src => src.BillingInformation.Postcode))
                .ForMember(dst => dst.InvoiceCity, opt => opt.MapFrom(src => src.BillingInformation.City))
                .ForMember(dst => dst.InvoiceEmailAddress, opt => opt.MapFrom(src => src.BillingInformation.EmailAddress))
                .ForMember(dst => dst.InternalContents, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the company company option.CompanySettingData, Data.Entity.Company
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureCompanyCompanyOption()
        {
            Mapper.CreateMap<Data.Entity.Company, CompanyOption>()
                .ForMember(dst => dst.IsAllowSelfService, opt => opt.MapFrom(src => src.AllowSelfService))
                .ForMember(dst => dst.IsAllowReportingToPublisher, opt => opt.MapFrom(src => src.IsReportingtoPublisher))
                .ForMember(dst => dst.EnableNpsFeedbackCampaign, opt => opt.MapFrom(src => src.EnableNpsFeedbackCampaign))
                .ForSourceMember(src => src.DateAdded, opt => opt.Ignore())
                .ForSourceMember(src => src.IsAllowNpsFeedbackCampaign, opt => opt.Ignore())
                .ForSourceMember(src => src.BookCodeStartValue, opt => opt.Ignore())
                .ForMember(dst => dst.IsAllowReportingToPublisherSdu, opt => opt.MapFrom(src => src.IsAllowReportingToPublisherSdu))
                .ForMember(dst => dst.IsAllowReportingToPublisherBju, opt => opt.MapFrom(src => src.IsAllowReportingToPublisherBju));
        }

        /// <summary>
        /// Configures the company sub site access.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureCompanySubSiteAccess()
        {
            Mapper.CreateMap<CompanySiteAccess, CompanySubSiteAccess>()
                .ForMember(dst => dst.SubSiteId, opt => opt.MapFrom(src => src.SiteID))
                .ForMember(dst => dst.SubSiteName, opt => opt.Ignore())
                .ForMember(dst => dst.LogoImage, opt => opt.Ignore())
                .ForMember(dst => dst.LogoImageContentType, opt => opt.Ignore())
                .ForMember(dst => dst.IsLogoExists, opt => opt.Ignore())
                .ForSourceMember(src => src.LastModified, opt => opt.Ignore())
                .ForSourceMember(src => src.DateAdded, opt => opt.Ignore());

            Mapper.CreateMap<CompanySubSiteAccess, CompanySiteAccess>()
                .ForMember(dst => dst.SiteID, opt => opt.MapFrom(src => src.SubSiteId))
                .ForMember(dst => dst.ID, opt => opt.Ignore())
                .ForMember(dst => dst.CompID, opt => opt.Ignore())
                .ForMember(dst => dst.SiteInformation, opt => opt.Ignore())
                .ForMember(dst => dst.Company, opt => opt.Ignore())
                .ForMember(dst => dst.DateAdded, opt => opt.Ignore())
                .ForMember(dst => dst.LastModified, opt => opt.Ignore())
                .ForSourceMember(src => src.LogoImage, opt => opt.Ignore())
                .ForSourceMember(src => src.LogoImageContentType, opt => opt.Ignore())
                .ForSourceMember(src => src.IsLogoExists, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the external dossier report detail.
        /// </summary>
        private static void ConfigureExternalDossierReportDetail()
        {
            Mapper.CreateMap<ExternalDossierReportRequest, ExternalDossierReportCriteria>()
                .ForMember(dst => dst.SortOrder, opt => opt.MapFrom(src => src.Sort))
                .ForMember(dst => dst.PageSize, dst => dst.Ignore())
                .ForSourceMember(dst => dst.ReportHeader, opt => opt.Ignore())
                .ForSourceMember(dst => dst.GlobalPlaceholders, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the user overview criteria.
        /// </summary>
        private static void ConfigureUserOverviewCriteria()
        {
            Mapper.CreateMap<UserListRequest, UserOverviewCriteria>()
                .ForMember(dst => dst.StartIndex, opt => opt.Ignore())
                .ForMember(dst => dst.EndIndex, opt => opt.Ignore())
                .ForMember(dst => dst.UserActiveStatusToleranceMinutes, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the customer ip.
        /// </summary>
        private static void ConfigureCustomerIp()
        {
            Mapper.CreateMap<CustomerIP, CompanyIp>()
                .ForMember(dst => dst.Id, opt => opt.MapFrom(src => src.ID))
                .ForMember(dst => dst.CompanyId, opt => opt.MapFrom(src => src.CompID));

            Mapper.CreateMap<CompanyIp, CustomerIP>()
                .ForMember(dst => dst.ID, opt => opt.MapFrom(src => src.Id))
                .ForMember(dst => dst.CompID, opt => opt.MapFrom(src => src.CompanyId));
        }

        /// <summary>
        /// Configures the customer email suffix.
        /// </summary>
        private static void ConfigureCustomerEmailSuffix()
        {
            Mapper.CreateMap<CustomerEmailSuffix, CompanyEmailSuffix>()
                .ForMember(dst => dst.Id, opt => opt.MapFrom(src => src.ID))
                .ForMember(dst => dst.CompanyId, opt => opt.MapFrom(src => src.CompID));

            Mapper.CreateMap<CompanyEmailSuffix, CustomerEmailSuffix>()
                .ForMember(dst => dst.ID, opt => opt.MapFrom(src => src.Id))
                .ForMember(dst => dst.CompID, opt => opt.MapFrom(src => src.CompanyId));
        }

        /// <summary>
        /// Configures the customer detail sso.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureCustomerDetailSso()
        {
            Mapper.CreateMap<CustomerSSODetailDTO, CompanySso>()
                .ForMember(dst => dst.PartnerIdPId, opt => opt.MapFrom(src => src.PartnerIdPID))
                .ForMember(dst => dst.CompanyId, opt => opt.MapFrom(src => src.CompID))
                .ForMember(dst => dst.AllowAutoAccountCreation, opt => opt.MapFrom(src => src.AllowAutoAccCreation))
                .ForMember(dst => dst.CheckUserLimit, opt => opt.MapFrom(src => src.CheckUserLimit))
                .ForMember(dst => dst.ServerDetailType, opt => opt.MapFrom(src => src.ServerDetailType))
                .ForMember(dst => dst.SsoStatus, opt => opt.MapFrom(src => src.SSOStatus))
                .ForMember(dst => dst.FullSsoUrl, opt => opt.MapFrom(src => src.FullSSOURL))
                .ForMember(dst => dst.CompanyEmailSuffixes, opt => opt.Ignore())
                .ForMember(dst => dst.CompanyIps, opt => opt.Ignore())
                .ForMember(dst => dst.LoggedInUserId, opt => opt.Ignore())
                .ForMember(dst => dst.CustomerSsoConfiguration, opt => opt.Ignore())
                .ForSourceMember(src => src.Company, opt => opt.Ignore())
                .ForSourceMember(src => src.SSOID, opt => opt.Ignore())
                .ForSourceMember(src => src.AllowSelfService, opt => opt.Ignore());

            Mapper.CreateMap<CustomerSSODetail, CompanySso>()
                .ForMember(dst => dst.PartnerIdPId, opt => opt.MapFrom(src => src.PartnerIdPID))
                .ForMember(dst => dst.CompanyId, opt => opt.MapFrom(src => src.CompID))
                .ForMember(dst => dst.AllowAutoAccountCreation, opt => opt.MapFrom(src => src.AllowAutoAccCreation))
                .ForMember(dst => dst.CheckUserLimit, opt => opt.MapFrom(src => src.CheckUserLimit))
                .ForMember(dst => dst.ServerDetailType, opt => opt.MapFrom(src => src.ServerDetailType))
                .ForMember(dst => dst.SsoStatus, opt => opt.MapFrom(src => src.SSOStatus))
                .ForMember(dst => dst.FullSsoUrl, opt => opt.MapFrom(src => src.FullSSOURL))
                .ForMember(dst => dst.CompanyEmailSuffixes, opt => opt.Ignore())
                .ForMember(dst => dst.SubscriptionType, opt => opt.Ignore())
                .ForMember(dst => dst.CompanyIps, opt => opt.Ignore())
                .ForMember(dst => dst.LoggedInUserId, opt => opt.Ignore())
                .ForMember(dst => dst.CustomerSsoConfiguration, opt => opt.Ignore())
                .ForSourceMember(src => src.Company, opt => opt.Ignore())
                .ForSourceMember(src => src.UrlCode, opt => opt.Ignore())
                .ForSourceMember(src => src.SSOID, opt => opt.Ignore());


            Mapper.CreateMap<CompanySso, CustomerSSODetail>()
                .ForMember(dst => dst.PartnerIdPID, opt => opt.MapFrom(src => src.PartnerIdPId))
                .ForMember(dst => dst.CompID, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(dst => dst.AllowAutoAccCreation, opt => opt.MapFrom(src => src.AllowAutoAccountCreation))
                .ForMember(dst => dst.CheckUserLimit, opt => opt.MapFrom(src => src.CheckUserLimit))
                .ForMember(dst => dst.ServerDetailType, opt => opt.MapFrom(src => src.ServerDetailType))
                .ForMember(dst => dst.SSOStatus, opt => opt.MapFrom(src => src.SsoStatus))
                .ForMember(dst => dst.FullSSOURL, opt => opt.MapFrom(src => src.FullSsoUrl))
                .ForMember(dst => dst.Company, opt => opt.Ignore())
                .ForMember(dst => dst.SSOID, opt => opt.Ignore())
                .ForSourceMember(src => src.SubscriptionType, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanyEmailSuffixes, opt => opt.Ignore())
                .ForSourceMember(src => src.LoggedInUserId, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanyIps, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanyIps, opt => opt.Ignore())
                .ForSourceMember(src => src.CustomerSsoConfiguration, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the customer detail configuration.
        /// </summary>
        private static void ConfigureCustomerSsoConfiguration()
        {
            Mapper.CreateMap<CustomerSSOConfigurationDTO, CustomerSsoConfiguration>()
                .ForMember(dst => dst.CustomerSsoSetups, opt => opt.Ignore());

            Mapper.CreateMap<CustomerSsoConfiguration, CustomerSSOConfiguration>()
                .ForMember(dst => dst.MarkDeleted, opt => opt.Ignore())
                .ForMember(dst => dst.DateCreated, opt => opt.Ignore())
                .ForMember(dst => dst.DateModified, opt => opt.Ignore())
                .ForMember(dst => dst.Company, opt => opt.Ignore())
                .ForMember(dst => dst.CustomerSSOSetup, opt => opt.Ignore())
                .ForMember(dst => dst.DeletedOn, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the access rights profile.
        /// </summary>
        private static void ConfigureAccessRightsProfile()
        {
            Mapper.CreateMap<AccessRightProfileRequest, AccessRightsProfile>()
                .ForMember(dst => dst.ID, opt => opt.Ignore())
                .ForMember(dst => dst.PublisherID, opt => opt.MapFrom(src => src.PublisherId))
                .ForMember(dst => dst.ProfileName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dst => dst.SiteID, opt => opt.Ignore())
                .ForMember(dst => dst.ProfileType, opt => opt.Ignore())
                .ForSourceMember(src => src.Id, opt => opt.Ignore())
                .ForSourceMember(src => src.AccessRightProfileDetail, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the access rights profile details.
        /// </summary>
        private static void ConfigureAccessRightsProfileDetails()
        {
            Mapper.CreateMap<AccessRightProfileDetail, AccessRightsProfileDetail>()
                .ForMember(dst => dst.ID, opt => opt.Ignore())
                .ForMember(dst => dst.ProfileID, opt => opt.Ignore())
                .ForMember(src => src.AccessCode_PubTitle_ID, opt => opt.MapFrom(src => src.AccessCodePublicationTitleId));

            Mapper.CreateMap<AccessRightsProfileDetail, AccessRightProfileDetail>()
                .ForSourceMember(src => src.ID, opt => opt.Ignore())
                .ForMember(dst => dst.AccessCodeId, opt => opt.MapFrom(src => src.AccessCode_PubTitle_ID))
                .ForMember(dst => dst.ProfileId, opt => opt.MapFrom(src => src.ProfileID))
                .ForMember(src => src.AccessCodePublicationTitleId, opt => opt.MapFrom(src => src.AccessCode_PubTitle_ID));
        }

        /// <summary>
        /// Configures the company access code.
        /// </summary>
        private static void ConfigureCompanyAccessCode()
        {
            Mapper.CreateMap<CompanyAccessCode, CompanyAccess>()
                .ForMember(dst => dst.CompID, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(dst => dst.AccessCodeID, opt => opt.MapFrom(src => src.Id))
                .ForMember(dst => dst.IsAccessToAllUsers, opt => opt.MapFrom(src => src.HasAccessToAll))
                .ForMember(dst => dst.SiteID, opt => opt.MapFrom(src => src.SubSiteId))
                .ForMember(dst => dst.IsInactive, opt => opt.Ignore())
                .ForMember(dst => dst.LastModified, opt => opt.Ignore())
                .ForMember(dst => dst.DateAdded, opt => opt.Ignore())
                .ForSourceMember(src => src.PublicationTitleName, opt => opt.Ignore())
                .ForSourceMember(src => src.License, opt => opt.Ignore())
                .ForSourceMember(src => src.PublisherName, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the user access code.
        /// </summary>
        private static void ConfigureUserAccessCode()
        {
            Mapper.CreateMap<UserAccessCode, UserAccess>()
                .ForMember(dst => dst.UserID, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dst => dst.AccessCodeID, opt => opt.MapFrom(src => src.Id))
                .ForMember(dst => dst.SiteID, opt => opt.MapFrom(src => src.SubSiteId))
                .ForMember(dst => dst.IsAccess, opt => opt.MapFrom(src => src.IsAccess))
                .ForMember(dst => dst.LastModified, opt => opt.Ignore())
                .ForMember(dst => dst.DateAdded, opt => opt.Ignore())
                .ForSourceMember(src => src.PublicationTitleName, opt => opt.Ignore())
                .ForSourceMember(src => src.PublisherName, opt => opt.Ignore());
        }


        /// <summary>
        /// Configures the access right details.
        /// </summary>
        private static void ConfigureAccessRightDetails()
		{
			Mapper.CreateMap<AccessRightDetails, AccessRightsDetail>()
				.ForMember(dst => dst.ID, opt => opt.Ignore())
				.ForMember(dst => dst.PublisherID, opt => opt.MapFrom(src => src.PublisherId))
				.ForMember(dst => dst.CompID, opt => opt.MapFrom(src => src.CompanyId))
				.ForMember(dst => dst.UserID, opt => opt.MapFrom(src => src.UserId))
				.ForMember(dst => dst.InvoicingMethod, opt => opt.MapFrom(src => src.InvoiceMethod));
		}


        /// <summary>
        /// Configures the import user details.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        private static void ConfigureImportUserDetails()
        {
            Mapper.CreateMap<ImportUserDetails, Data.Entity.AppUser>()
                .ForMember(dest => dest.DocumentAnnotationHighlightedTexts, opt => opt.Ignore())
                .ForMember(dest => dest.DocumentAnnotations, opt => opt.Ignore())
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.CreateDate, opt => opt.Ignore())
                .ForMember(dest => dest.CompID, opt => opt.Ignore())
                .ForMember(dest => dest.CurrentLogIn, opt => opt.Ignore())
                .ForMember(dest => dest.LastLogIn, opt => opt.Ignore())
                .ForMember(dest => dest.BlockedOnDate, opt => opt.Ignore())
                .ForMember(dest => dest.DeactivationDate, opt => opt.Ignore())
                .ForMember(dest => dest.IsEmailVerified, opt => opt.Ignore())
                .ForMember(dest => dest.IsFree, opt => opt.Ignore())
                .ForMember(dest => dest.ActivationDate, opt => opt.Ignore())
                .ForMember(dest => dest.DeletedOn, opt => opt.Ignore())
                .ForMember(dest => dest.LastActivityOn, opt => opt.Ignore())
                .ForMember(dest => dest.SelfServiceUserLastActivatedOn, opt => opt.Ignore())
                .ForMember(dest => dest.LastLogOnBySso, opt => opt.Ignore())
                .ForMember(dest => dest.LogOnCount, opt => opt.Ignore())
                .ForMember(dest => dest.ApiSecretKey, opt => opt.Ignore())
                .ForMember(dest => dest.AppUserRoles, opt => opt.Ignore())
                .ForMember(dest => dest.DossierHeaderAlertMappings, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageAwarenesses, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageBronnens, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageDossiers, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageRssFeeds, opt => opt.Ignore())
                .ForMember(dest => dest.PreSelectionProfiles, opt => opt.Ignore())
                .ForMember(dest => dest.RecentlyViewedCompanies, opt => opt.Ignore())
                .ForMember(dest => dest.SharedAlerts, opt => opt.Ignore())
                .ForMember(dest => dest.SharedDossiers, opt => opt.Ignore())
                .ForMember(dest => dest.SharePreSelectionProfiles, opt => opt.Ignore())
                .ForMember(dest => dest.Alerts, opt => opt.Ignore())
                .ForMember(dest => dest.NewsletterRecipients, opt => opt.Ignore())
                .ForMember(dest => dest.NewsUserMappings, opt => opt.Ignore())
                .ForMember(dest => dest.ShareHomepageTemplateIndividuals, opt => opt.Ignore())
                .ForMember(dest => dest.UserPreferences, opt => opt.Ignore())
                .ForMember(dest => dest.Dossiers, opt => opt.Ignore())
                .ForMember(dest => dest.SSOStatus, opt => opt.Ignore())
                .ForMember(dest => dest.IsSsoPasswordGenerated, opt => opt.Ignore())
                .ForMember(dest => dest.Dossiers1, opt => opt.Ignore())
                .ForMember(dest => dest.UniqueId, opt => opt.Ignore())
                .ForMember(dest => dest.SharedDossiers1, opt => opt.Ignore())
                .ForMember(dest => dest.UserID, opt => opt.Ignore())
                .ForMember(dest => dest.InvLogOnCount, opt => opt.Ignore())
                .ForMember(dest => dest.MarkDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.ActiveStatus, opt => opt.Ignore())
                .ForMember(dest => dest.IsIgnoreSSO, opt => opt.Ignore())
                .ForMember(dest => dest.SAMLSubject, opt => opt.Ignore())
                .ForMember(dest => dest.IncludeInMailings, opt => opt.Ignore())
                .ForMember(dest => dest.AlternativeUserID, opt => opt.Ignore())
                .ForMember(dest => dest.UserGUID, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.IsAllowUserLevelPasswordGeneration, opt => opt.Ignore())
                .ForMember(dest => dest.StartDate, opt => opt.Ignore())
                .ForMember(dest => dest.EndDate, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageWidgetPositions, opt => opt.Ignore())
                .ForMember(dest => dest.SendSourceAccessRightsChangeReport, opt => opt.Ignore())
                .ForMember(dest => dest.WebsiteTourVisits, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageCustomLinks, opt => opt.Ignore())
                .ForMember(dest => dest.BookReadingLocks, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageKnowhowFilters, opt => opt.Ignore())
                .ForMember(dest => dest.DocumentBookmarks, opt => opt.Ignore())
                .ForMember(dest => dest.NpsFeedbackCampaignLogs, opt => opt.Ignore())
                .ForMember(dest => dest.NpsFeedbackCampaigns, opt => opt.Ignore())
                .ForMember(dest => dest.HelpCenterFeedbacks, opt => opt.Ignore())
                .ForMember(dest => dest.IsAllowApiAccessToDeactivatedUser, opt => opt.Ignore())
                .ForMember(dest => dest.IsExcludeUserFromDeactivation, opt => opt.Ignore())
                .ForMember(dest => dest.AutoLogOnKey, opt => opt.Ignore())
                .ForMember(dest => dest.AllowToGenerateAutoLoginToken, opt => opt.Ignore())
                .ForMember(dest => dest.AllowToCreateAccountViaAPI, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageLibraryCatalogs, opt => opt.Ignore())
                .ForMember(dest => dest.LogOnSession, opt => opt.Ignore())
                .ForMember(dest => dest.UserLevelAccesses, opt => opt.Ignore())
                .ForMember(dest => dest.BookshopBaskets, opt => opt.Ignore())
                .ForMember(dest => dest.Notifications, opt => opt.Ignore())
                .ForMember(dest => dest.AffiliationType, opt => opt.Ignore())
                .ForMember(dest => dest.FirstLogOn, opt => opt.Ignore())
                .ForMember(dest => dest.CitationAcknowledgments, opt => opt.Ignore())
                .ForMember(dest => dest.UniversityEmployeeType, opt => opt.Ignore())
                .ForMember(dest => dest.SsoAccountValidatedOn, opt => opt.Ignore())
                .ForMember(dest => dest.OldEmailAddress, opt => opt.Ignore())
                .ForMember(dest => dest.OldSAMLSubject, opt => opt.Ignore())
                .ForMember(dest => dest.UniversityCompanyId, opt => opt.Ignore())
                .ForMember(dest => dest.AccountMovedOn, opt => opt.Ignore())
                .ForMember(dest => dest.UserFields, opt => opt.Ignore())
                .ForMember(dest => dest.UserProfessionalRoles, opt => opt.Ignore())
                .ForMember(dest => dest.UserDiscipline, opt => opt.Ignore())
                .ForMember(dest => dest.UserDisciplineId, opt => opt.Ignore())
                .ForMember(dest => dest.AlumniUserMoveQueues, opt => opt.Ignore())
                .ForMember(dest => dest.BookshopBookPurchaseQuestionnaires, opt => opt.Ignore())
                .ForMember(dest => dest.ReportExportSchedules, opt => opt.Ignore())
                .ForMember(dest => dest.DocumentAnnotationDossierNoteMappings, opt => opt.Ignore());

            Mapper.CreateMap<ImportUserDetails, UserDetails>()
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.CompanyId, opt => opt.Ignore())
                .ForMember(dest => dest.SessionStatus, opt => opt.Ignore())
                .ForMember(dest => dest.IsIgnoreSso, opt => opt.Ignore())
                .ForMember(dest => dest.IncludeInMailings, opt => opt.Ignore())
                .ForMember(dest => dest.LastLoginDate, opt => opt.Ignore())
                .ForMember(dest => dest.CompanyType, opt => opt.Ignore())
                .ForMember(dest => dest.CompanyName, opt => opt.Ignore())
                .ForMember(dest => dest.UseAlternativeUserIdentification, opt => opt.Ignore())
                .ForMember(dest => dest.AlternativeUserId, opt => opt.Ignore())
                .ForMember(dest => dest.UserGuid, opt => opt.Ignore())
                .ForMember(dest => dest.SubscriptionType, opt => opt.Ignore())
                .ForMember(dest => dest.SsoExist, opt => opt.Ignore())
                .ForMember(dest => dest.AllowPasswordGeneration, opt => opt.Ignore())
                .ForMember(dest => dest.LoggedInUserId, opt => opt.Ignore())
                .ForMember(dest => dest.IsSso, opt => opt.Ignore())
                .ForMember(dest => dest.IsUniversityUser, opt => opt.Ignore())
                .ForMember(dest => dest.ActiveStatus, opt => opt.Ignore())
                .ForMember(dest => dest.SamlSubject, opt => opt.Ignore())
                .ForMember(dest => dest.LogOnCount, opt => opt.Ignore())
                .ForMember(dest => dest.MarkDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.ApiSecretKey, opt => opt.Ignore())
                .ForMember(dest => dest.UseUserLevelPasswordGeneration, opt => opt.Ignore())
                .ForMember(dest => dest.IsAllowUserLevelPasswordGeneration, opt => opt.Ignore())
                .ForMember(dest => dest.IsEnableEmailAddress, opt => opt.Ignore())
                .ForMember(dest => dest.IsAllowSaveAndNew, opt => opt.Ignore())
                .ForMember(dest => dest.IsImportUser, opt => opt.Ignore())
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.FinalStartDate))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.FinalEndDate))
                .ForMember(dest => dest.IsFree, opt => opt.Ignore())
                .ForMember(dest => dest.SsoPasswordGeneration, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.IsSelfRegister, opt => opt.Ignore())
                .ForMember(dest => dest.Url, opt => opt.Ignore())
                .ForMember(dest => dest.IsSourceAccessRightChangeReportSend, opt => opt.Ignore())
                .ForMember(dest => dest.LastActivityDate, opt => opt.Ignore())
                .ForMember(dest => dest.IsAllowApiAccessToDeactivatedUser, opt => opt.Ignore())
                .ForMember(dest => dest.AllowToLoginViaAutoLoginToken, opt => opt.Ignore())
                .ForMember(dest => dest.AllowToGenerateAutoLoginToken, opt => opt.Ignore())
                .ForMember(dest => dest.AllowToCreateAccountViaApi, opt => opt.Ignore())
                .ForMember(dest => dest.IsExcludeUserFromDeactivation, opt => opt.Ignore())
                .ForMember(dest => dest.EducationPersonAffiliation, opt => opt.Ignore())
                .ForMember(dest => dest.UniversityEmployeeType, opt => opt.Ignore())
                .ForMember(dest => dest.IsAutoLoginUserCreateRequest, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the import user request.
        /// </summary>
        private static void ConfigureImportUserRequest()
        {
            Mapper.CreateMap<ImportUserRequest, ImportUserResponse>()
                .ForMember(dst => dst.ImportUsersStatus, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the send external dossier whitelist.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        private static void ConfigureSendExternalDossierWhitelist()
        {
            Mapper.CreateMap<SendExternalDossierWhitelistRemoveData, DossierDTO>()
                .ForMember(dst => dst.ID, opt => opt.MapFrom(src => src.SharedDossierId))
                .ForMember(dst => dst.Name, opt => opt.MapFrom(src => src.DossierName))
                .ForMember(dst => dst.UserFullName, opt => opt.MapFrom(src => src.OwnerName))
                .ForMember(dst => dst.UserEmail, opt => opt.MapFrom(src => src.OwnerEmail))
                .ForMember(dst => dst.UserID, opt => opt.Ignore())
                .ForMember(dst => dst.LastChangedDate, opt => opt.Ignore())
                .ForMember(dst => dst.Remarks, opt => opt.Ignore())
                .ForMember(dst => dst.Type, opt => opt.Ignore())
                .ForMember(dst => dst.IsPublic, opt => opt.Ignore())
                .ForMember(dst => dst.MarkDeleted, opt => opt.Ignore())
                .ForMember(dst => dst.DateCreated, opt => opt.Ignore())
                .ForMember(dst => dst.UseBccToSendNewsletter, opt => opt.Ignore())
                .ForMember(dst => dst.SendNotification, opt => opt.Ignore())
                .ForMember(dst => dst.CompanyAccessRights, opt => opt.Ignore())
                .ForMember(dst => dst.SiteID, opt => opt.Ignore())
                .ForMember(dst => dst.LastNewsletterSentOn, opt => opt.Ignore())
                .ForMember(dst => dst.NewsletterDistributionListType, opt => opt.Ignore())
                .ForMember(dst => dst.EnableSharingWithExternalCompany, opt => opt.Ignore())
                .ForMember(dst => dst.ParentNewsletterId, opt => opt.Ignore())
                .ForMember(dst => dst.ArchiveCreatedBy, opt => opt.Ignore())
                .ForMember(dst => dst.DossierType, opt => opt.Ignore())
                .ForMember(dst => dst.AppUser, opt => opt.Ignore())
                .ForMember(dst => dst.AppUser1, opt => opt.Ignore())
                .ForMember(dst => dst.Dossier1, opt => opt.Ignore())
                .ForMember(dst => dst.Dossier2, opt => opt.Ignore())
                .ForMember(dst => dst.SiteInformation, opt => opt.Ignore())
                .ForMember(dst => dst.DossierDocs, opt => opt.Ignore())
                .ForMember(dst => dst.DossierHeaderAlertMappings, opt => opt.Ignore())
                .ForMember(dst => dst.DossierTagMappings, opt => opt.Ignore())
                .ForMember(dst => dst.HomepageTemplateDossiers, opt => opt.Ignore())
                .ForMember(dst => dst.NewsletterRecipients, opt => opt.Ignore())
                .ForMember(dst => dst.NewsletterRecipientDepts, opt => opt.Ignore())
                .ForMember(dst => dst.SharedDossiers, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanyName, src => src.Ignore())
                .ForSourceMember(src => src.UserEmail, src => src.Ignore())
                .ForSourceMember(src => src.GlobalPlaceholders, src => src.Ignore())
                .ForMember(src => src.IsDefaultNotesDossier, opt => opt.Ignore())
                .ForMember(dst => dst.SubscribeFrom, opt => opt.Ignore())
                .ForMember(dst => dst.SubscriptionFrequency, opt => opt.Ignore())
                .ForMember(dst => dst.NewsletterExternalRecipients, opt => opt.Ignore())
                .ForMember(dst => dst.DeletedOn, opt => opt.Ignore())
                .ForMember(dst => dst.IsAllowDeletionAfterNewsletterSent, opt => opt.Ignore());

            Mapper.CreateMap<DossierDTO, SendExternalDossierWhitelistRemoveData>()
                .ForMember(dst => dst.SharedDossierId, opt => opt.MapFrom(src => src.ID))
                .ForMember(dst => dst.DossierName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dst => dst.OwnerName, opt => opt.MapFrom(src => src.UserFullName))
                .ForMember(dst => dst.OwnerEmail, opt => opt.MapFrom(src => src.UserEmail))
                .ForMember(dst => dst.CompanyName, dst => dst.Ignore())
                .ForMember(dst => dst.UserEmail, dst => dst.Ignore())
                .ForMember(dst => dst.GlobalPlaceholders, dst => dst.Ignore())
                .ForSourceMember(src => src.UserID, opt => opt.Ignore())
                .ForSourceMember(src => src.LastChangedDate, opt => opt.Ignore())
                .ForSourceMember(src => src.Remarks, opt => opt.Ignore())
                .ForSourceMember(src => src.Type, opt => opt.Ignore())
                .ForSourceMember(src => src.IsPublic, opt => opt.Ignore())
                .ForSourceMember(src => src.MarkDeleted, opt => opt.Ignore())
                .ForSourceMember(src => src.DateCreated, opt => opt.Ignore())
                .ForSourceMember(src => src.UseBccToSendNewsletter, opt => opt.Ignore())
                .ForSourceMember(src => src.SendNotification, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanyAccessRights, opt => opt.Ignore())
                .ForSourceMember(src => src.SiteID, opt => opt.Ignore())
                .ForSourceMember(src => src.LastNewsletterSentOn, opt => opt.Ignore())
                .ForSourceMember(src => src.NewsletterDistributionListType, opt => opt.Ignore())
                .ForSourceMember(src => src.EnableSharingWithExternalCompany, opt => opt.Ignore())
                .ForSourceMember(src => src.ParentNewsletterId, opt => opt.Ignore())
                .ForSourceMember(src => src.ArchiveCreatedBy, opt => opt.Ignore())
                .ForSourceMember(src => src.DossierType, opt => opt.Ignore())
                .ForSourceMember(src => src.AppUser, opt => opt.Ignore())
                .ForSourceMember(src => src.AppUser1, opt => opt.Ignore())
                .ForSourceMember(src => src.Dossier1, opt => opt.Ignore())
                .ForSourceMember(src => src.Dossier2, opt => opt.Ignore())
                .ForSourceMember(src => src.SiteInformation, opt => opt.Ignore())
                .ForSourceMember(src => src.DossierDocs, opt => opt.Ignore())
                .ForSourceMember(src => src.DossierHeaderAlertMappings, opt => opt.Ignore())
                .ForSourceMember(src => src.DossierTagMappings, opt => opt.Ignore())
                .ForSourceMember(src => src.HomepageTemplateDossiers, opt => opt.Ignore())
                .ForSourceMember(src => src.NewsletterRecipients, opt => opt.Ignore())
                .ForSourceMember(src => src.NewsletterRecipientDepts, opt => opt.Ignore())
                .ForSourceMember(src => src.SharedDossiers, opt => opt.Ignore())
                .ForSourceMember(src => src.IsDefaultNotesDossier, opt => opt.Ignore())
                .ForSourceMember(src => src.SubscribeFrom, opt => opt.Ignore())
                .ForSourceMember(src => src.SubscriptionFrequency, opt => opt.Ignore())
                .ForSourceMember(src => src.NewsletterExternalRecipients, opt => opt.Ignore())
                .ForSourceMember(dst => dst.IsAllowDeletionAfterNewsletterSent, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the custom filter.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureCustomFilter()
        {
            Mapper.CreateMap<PinnedUnpinnedAwarenessFromHomepageRequest, PreSelectionProfileDTO>()
                .ForMember(dst => dst.UserID, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dst => dst.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(dst => dst.AwarenessId, opt => opt.MapFrom(src => src.AwarenessId))
                .ForMember(dst => dst.ID, dst => dst.Ignore())
                .ForMember(dst => dst.Name, dst => dst.Ignore())
                .ForMember(dst => dst.Remarks, dst => dst.Ignore())
                .ForMember(dst => dst.MarkDeleted, dst => dst.Ignore())
                .ForMember(dst => dst.MarkDeleted, dst => dst.Ignore())
                .ForMember(dst => dst.ProfileData, dst => dst.Ignore())
                .ForMember(dst => dst.SharingType, dst => dst.Ignore())
                .ForMember(dst => dst.SendNotification, dst => dst.Ignore())
                .ForMember(dst => dst.TextFilterData, dst => dst.Ignore())
                .ForMember(dst => dst.CreateDate, dst => dst.Ignore())
                .ForMember(dst => dst.LastUpdateDate, dst => dst.Ignore())
                .ForMember(dst => dst.GroupID, dst => dst.Ignore())
                .ForMember(dst => dst.SortingPrio, dst => dst.Ignore())
                .ForMember(dst => dst.AlertPreselectionProfileMappings, dst => dst.Ignore())
                .ForMember(dst => dst.PreselectionProfileGroup, dst => dst.Ignore())
                .ForMember(dst => dst.PreSelectionProfileSiteMappings, dst => dst.Ignore())
                .ForMember(dst => dst.SharePreSelectionProfileDepts, dst => dst.Ignore())
                .ForMember(dst => dst.SharePreSelectionProfiles, dst => dst.Ignore())
                .ForMember(dst => dst.AppUser, dst => dst.Ignore())
                .ForSourceMember(src => src.AwarenessType, src => src.Ignore())
                .ForSourceMember(src => src.HomepageAwarenessId, src => src.Ignore())
                .ForSourceMember(src => src.Department, src => src.Ignore())
                .ForSourceMember(src => src.FunctionArea, src => src.Ignore())
                .ForSourceMember(src => src.IsPinned, src => src.Ignore())
                .ForSourceMember(dst => dst.IsDeleted, opt => opt.Ignore())
                .ForMember(dst => dst.CompanyAccessRights, dst => dst.Ignore())
                .ForMember(dst => dst.DeletedOn, dst => dst.Ignore())
                .ForMember(dst => dst.UserFullName, dst => dst.Ignore())
                .ForMember(dst => dst.GroupSortingPriority, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the custom link.
        /// </summary>
        public static void ConfigureCustomLink()
        {
            Mapper.CreateMap<HomepageCustomLinkDTO, CustomLinkResponse>()
                .ForSourceMember(dest => dest.DateModified, opt => opt.Ignore())
                .ForSourceMember(dest => dest.UserId, opt => opt.Ignore())
                .ForSourceMember(dest => dest.Count, opt => opt.Ignore())
                .ForSourceMember(dest => dest.AppUser, opt => opt.Ignore());

            Mapper.CreateMap<CustomLinkRequest, HomepageCustomLink>()
                .ForMember(dest => dest.DateModified, opt => opt.Ignore())
                .ForMember(dest => dest.AppUser, opt => opt.Ignore());

            Mapper.CreateMap<CustomLinkTemplateRequest, HomepageTemplateCustomLink>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageTemplate, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the awareness on homepage request.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureAwarenessOnHomepageRequest()
        {
            Mapper.CreateMap<PinnedUnpinnedAwarenessFromHomepageRequest, HomepageAwareness>()
                .ForMember(dst => dst.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dst => dst.AwarenessType, opt => opt.MapFrom(src => src.AwarenessType))
                .ForMember(dst => dst.IsPinned, opt => opt.MapFrom(src => src.IsPinned))
                .ForMember(dst => dst.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
                .ForMember(dst => dst.Id, opt => opt.MapFrom(src => src.HomepageAwarenessId))
                .ForMember(dst => dst.AwarenessId, opt => opt.MapFrom(src => src.AwarenessId))
                .ForMember(dst => dst.ModifiedDate, opt => opt.Ignore())
                .ForMember(dst => dst.AppUser, opt => opt.Ignore())
                .ForSourceMember(src => src.Department, src => src.Ignore())
                .ForSourceMember(src => src.CompanyId, src => src.Ignore())
                .ForSourceMember(src => src.Department, src => src.Ignore())
                .ForSourceMember(src => src.FunctionArea, src => src.Ignore());
        }

        /// <summary>
        /// Configures the dossier on homepage request.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureDossierOnHomepageRequest()
        {
            Mapper.CreateMap<AddDossierOnHomepageRequest, HomepageDossier>()
                .ForMember(dst => dst.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dst => dst.IsPinned, opt => opt.MapFrom(src => src.IsPinned))
                .ForMember(dst => dst.ModifiedDate, opt => opt.MapFrom(src => src.ModifiedDate))
                .ForMember(dst => dst.SubDossierDocId, opt => opt.MapFrom(src => src.SubDossierDocId))
                .ForMember(dst => dst.IsDeleted, opt => opt.Ignore())
                .ForMember(dst => dst.AppUser, opt => opt.Ignore())
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.DossierId, opt => opt.Ignore())
                .ForMember(dst => dst.DossierDoc, opt => opt.Ignore())
                .ForMember(dst => dst.LastSearchDate, opt => opt.Ignore())
                .ForSourceMember(src => src.DossierItems, src => src.Ignore())
                .ForSourceMember(src => src.CompanyId, src => src.Ignore())
                .ForSourceMember(src => src.Department, src => src.Ignore())
                .ForSourceMember(src => src.FunctionArea, src => src.Ignore());

            Mapper.CreateMap<PinnedUnpinnedDossierFromHomepageRequest, HomepageDossier>()
                .ForMember(dst => dst.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dst => dst.IsPinned, opt => opt.MapFrom(src => src.IsPinned))
                .ForMember(dst => dst.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
                .ForMember(dst => dst.Id, opt => opt.MapFrom(src => src.HomepageDossierId))
                .ForMember(dst => dst.DossierId, opt => opt.MapFrom(src => src.DossierId))
                .ForMember(dst => dst.SubDossierDocId, opt => opt.MapFrom(src => src.SubDossierDocId))
                .ForMember(dst => dst.ModifiedDate, opt => opt.Ignore())
                .ForMember(dst => dst.AppUser, opt => opt.Ignore())
                .ForMember(dst => dst.DossierDoc, opt => opt.Ignore())
                .ForMember(dst => dst.LastSearchDate, opt => opt.Ignore())
                .ForSourceMember(src => src.Department, src => src.Ignore())
                .ForSourceMember(src => src.CompanyId, src => src.Ignore())
                .ForSourceMember(src => src.Department, src => src.Ignore())
                .ForSourceMember(src => src.FunctionArea, src => src.Ignore());
        }

        /// <summary>
        /// Configures the source on homepage request.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureSourceOnHomepageRequest()
        {
            Mapper.CreateMap<HomepageSourceResponse, HomepageBronnenDTO>()
                .ForMember(dst => dst.IsPinned, opt => opt.MapFrom(src => src.IsPinned))
                .ForMember(dst => dst.TitleId, opt => opt.MapFrom(src => src.TitleId))
                .ForMember(dst => dst.ModifiedDate, opt => opt.MapFrom(src => src.ModifiedDate))
                .ForMember(dst => dst.IsDeleted, opt => opt.Ignore())
                .ForMember(dst => dst.UserId, opt => opt.Ignore())
                .ForMember(dst => dst.AppUser, opt => opt.Ignore())
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.SiteInformation, opt => opt.Ignore())
                .ForMember(dst => dst.SiteId, opt => opt.Ignore())
                .ForMember(dst => dst.LastSearchDate, opt => opt.Ignore())
                .ForMember(dst => dst.Count, opt => opt.Ignore())
                .ForSourceMember(src => src.Title, src => src.Ignore())
                .ForSourceMember(src => src.DisplayCode, src => src.Ignore())
                .ForSourceMember(src => src.IsReference, src => src.Ignore())
                .ForSourceMember(src => src.PublisherName, src => src.Ignore())
                .ForSourceMember(src => src.SourceType, src => src.Ignore())
                .ForSourceMember(src => src.LawAreas, src => src.Ignore())
                .ForSourceMember(src => src.Description, src => src.Ignore());

            Mapper.CreateMap<PinnedUnpinnedSourceFromHomepageRequest, HomepageBronnen>()
                .ForMember(dst => dst.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dst => dst.IsPinned, opt => opt.MapFrom(src => src.IsPinned))
                .ForMember(dst => dst.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
                .ForMember(dst => dst.TitleId, opt => opt.MapFrom(src => src.HomepageSourceId))
                .ForMember(dst => dst.ModifiedDate, opt => opt.Ignore())
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.SiteInformation, opt => opt.Ignore())
                .ForMember(dst => dst.SiteId, opt => opt.Ignore())
                .ForMember(dst => dst.AppUser, opt => opt.Ignore())
                .ForMember(dst => dst.LastSearchDate, opt => opt.Ignore())
                .ForSourceMember(src => src.Department, src => src.Ignore())
                .ForSourceMember(src => src.CompanyId, src => src.Ignore())
                .ForSourceMember(src => src.Department, src => src.Ignore())
                .ForSourceMember(src => src.FunctionArea, src => src.Ignore());

            Mapper.CreateMap<HomepageSourceRequest, HomepageBronnen>()
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.SiteId, opt => opt.Ignore())
                .ForMember(dst => dst.SiteInformation, opt => opt.Ignore())
                .ForMember(dst => dst.AppUser, opt => opt.Ignore())
                .ForMember(dst => dst.TitleId, opt => opt.Ignore())
                .ForMember(dst => dst.LastSearchDate, opt => opt.Ignore())
                .ForMember(dst => dst.IsPinned, opt => opt.MapFrom(src => src.IsPinned))
                .ForMember(dst => dst.ModifiedDate, opt => opt.MapFrom(src => src.ModifiedDate));
        }

        /// <summary>
        /// Configures the annotation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureAnnotation()
        {
            Mapper.CreateMap<Record, Annotation>()
                .ForMember(dst => dst.DocumentId, opt => opt.Ignore())
                .ForMember(dst => dst.Quote, opt => opt.MapFrom(src => src.Text))
                .ForMember(dst => dst.Text, opt => opt.MapFrom(src => src.Title))
                .ForMember(dst => dst.Range, opt => opt.ResolveUsing(src => new Range { Start = src.StartPath, End = src.EndPath, StartOffset = src.StartOffset, EndOffset = src.EndOffset }))
                .ForSourceMember(src => src.Action, opt => opt.Ignore())
                .ForSourceMember(src => src.UserId, opt => opt.Ignore())
                .ForSourceMember(src => src.SpecialDocumentType, opt => opt.Ignore())
                .ForSourceMember(src => src.AccessCode, opt => opt.Ignore())
                .ForSourceMember(src => src.Title, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanyId, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanyName, opt => opt.Ignore())
                .ForSourceMember(src => src.UserEmail, opt => opt.Ignore())
                .ForSourceMember(src => src.Url, opt => opt.Ignore())
                .ForSourceMember(src => src.DateCreated, opt => opt.Ignore())
                .ForSourceMember(src => src.DateModified, opt => opt.Ignore())
                .ForSourceMember(src => src.ForDocumentId, opt => opt.Ignore())
                .ForSourceMember(src => src.Source, opt => opt.Ignore());

            Mapper.CreateMap<DeleteAnnotationRequest, AnnotationRequest>();
        }

        /// <summary>
        /// Configures the dossier.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureDossier()
        {
            Mapper.CreateMap<ChangeDossierRequest, Data.Entity.Dossier>()
                .ForMember(dst => dst.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dst => dst.Remarks, opt => opt.MapFrom(src => src.Remarks))
                .ForMember(dst => dst.ID, opt => opt.MapFrom(src => src.DossierId))
                .ForMember(dst => dst.UserID, opt => opt.MapFrom(src => src.OwnerId))
                .ForMember(dst => dst.LastChangedDate, opt => opt.Ignore())
                .ForMember(dst => dst.Type, opt => opt.Ignore())
                .ForMember(dst => dst.IsPublic, opt => opt.Ignore())
                .ForMember(dst => dst.AppUser, opt => opt.Ignore())
                .ForMember(dst => dst.MarkDeleted, opt => opt.Ignore())
                .ForMember(dst => dst.DateCreated, opt => opt.Ignore())
                .ForMember(dst => dst.SendNotification, opt => opt.Ignore())
                .ForMember(dst => dst.CompanyAccessRights, opt => opt.Ignore())
                .ForMember(dst => dst.SiteID, opt => opt.Ignore())
                .ForMember(dst => dst.LastNewsletterSentOn, opt => opt.Ignore())
                .ForMember(dst => dst.NewsletterDistributionListType, opt => opt.Ignore())
                .ForMember(dst => dst.EnableSharingWithExternalCompany, opt => opt.Ignore())
                .ForMember(dst => dst.ParentNewsletterId, opt => opt.Ignore())
                .ForMember(dst => dst.ArchiveCreatedBy, opt => opt.Ignore())
                .ForMember(dst => dst.DossierType, opt => opt.Ignore())
                .ForMember(dst => dst.AppUser1, opt => opt.Ignore())
                .ForMember(dst => dst.Dossier1, opt => opt.Ignore())
                .ForMember(dst => dst.Dossier2, opt => opt.Ignore())
                .ForMember(dst => dst.SiteInformation, opt => opt.Ignore())
                .ForMember(dst => dst.DossierDocs, opt => opt.Ignore())
                .ForMember(dst => dst.DossierHeaderAlertMappings, opt => opt.Ignore())
                .ForMember(dst => dst.DossierTagMappings, opt => opt.Ignore())
                .ForMember(dst => dst.HomepageTemplateDossiers, opt => opt.Ignore())
                .ForMember(dst => dst.NewsletterRecipients, opt => opt.Ignore())
                .ForMember(dst => dst.NewsletterRecipientDepts, opt => opt.Ignore())
                .ForMember(dst => dst.SharedDossiers, opt => opt.Ignore())
                .ForMember(dst => dst.IsDefaultNotesDossier, opt => opt.Ignore())
                .ForSourceMember(src => src.UserId, opt => opt.Ignore())
                .ForMember(dst => dst.SubscribeFrom, opt => opt.Ignore())
                .ForMember(dst => dst.SubscriptionFrequency, opt => opt.Ignore())
                .ForMember(dst => dst.NewsletterExternalRecipients, opt => opt.Ignore())
                .ForMember(dst => dst.UseBccToSendNewsletter, opt => opt.Ignore())
                .ForMember(dst => dst.DeletedOn, opt => opt.Ignore())
                .ForMember(dst => dst.IsAllowDeletionAfterNewsletterSent, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the recent search.
        /// </summary>
        private static void ConfigureRecentSearch()
        {
            Mapper.CreateMap<Model.BusinessModel.User.RecentSearch, Data.Entity.RecentSearch>()
                .ForMember(dst => dst.ID, opt => opt.MapFrom(src => src.Id))
                .ForMember(dst => dst.UserID, opt => opt.MapFrom(src => src.UserId));
        }

        /// <summary>
        /// Configures the publisher group.
        /// </summary>
        private static void ConfigurePublisherGroup()
        {
            ConfigurePublisherContractData();
            ConfigurePublisherContract();
            ConfigurePublisherContractTitle();
            ConfigurePublicationTitleContract();
            ConfigurePublisherContractHandler();
        }

        /// <summary>
        /// Configures the publisher contract handler.
        /// </summary>
        private static void ConfigurePublisherContractHandler()
        {
            Mapper.CreateMap<PublisherContractRequest, SavePublisherContractRequest>()
                .ForMember(dst => dst.AdminCompanyId, opt => opt.Ignore())
                .ForMember(dst => dst.AdminId, opt => opt.Ignore())
                .ForMember(dst => dst.PublicationChanged, opt => opt.Ignore())
                .ForMember(dst => dst.PublisherChanged, opt => opt.Ignore())
                .ForMember(dst => dst.PublishersContracts, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanyName, opt => opt.Ignore())
                .ForSourceMember(src => src.SiteCode, opt => opt.Ignore())
                .ForSourceMember(src => src.SiteName, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the publisher contract data.
        /// </summary>
        private static void ConfigurePublisherContractData()
        {
            Mapper.CreateMap<Model.BusinessModel.Publisher.PublisherContract, PublisherContractDTO>()
                .ForMember(dst => dst.PublisherID, opt => opt.MapFrom(src => src.Id))
                .ForMember(dst => dst.StartDate, opt => opt.MapFrom(src => src.ContractStartDate))
                .ForMember(dst => dst.EndDate, opt => opt.MapFrom(src => src.ContractEndDate))
                .ForMember(dst => dst.Remarks, opt => opt.MapFrom(src => src.Remarks))
                .ForMember(dst => dst.ContractType, opt => opt.MapFrom(src => src.ContractType))
                .ForMember(dst => dst.ID, opt => opt.Ignore())
                .ForMember(dst => dst.CompID, opt => opt.Ignore())
                .ForMember(dst => dst.SiteID, opt => opt.Ignore())
                .ForMember(dst => dst.PublisherName, opt => opt.Ignore())
                .ForSourceMember(src => src.Name, opt => opt.Ignore())
                .ForSourceMember(src => src.TitleContracts, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the publisher contract.
        /// </summary>
        private static void ConfigurePublisherContract()
        {
            Mapper.CreateMap<Model.BusinessModel.Publisher.PublisherContract, Data.Entity.PublisherContract>()
                .ForMember(dst => dst.PublisherID, opt => opt.MapFrom(src => src.Id))
                .ForMember(dst => dst.StartDate, opt => opt.MapFrom(src => src.ContractStartDate))
                .ForMember(dst => dst.EndDate, opt => opt.MapFrom(src => src.ContractEndDate))
                .ForMember(dst => dst.Remarks, opt => opt.MapFrom(src => src.Remarks))
                .ForMember(dst => dst.ContractType, opt => opt.MapFrom(src => src.ContractType))
                .ForMember(dst => dst.ID, opt => opt.Ignore())
                .ForMember(dst => dst.CompID, opt => opt.Ignore())
                .ForMember(dst => dst.SiteID, opt => opt.Ignore())
                .ForSourceMember(src => src.Name, opt => opt.Ignore())
                .ForSourceMember(src => src.TitleContracts, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the publisher contract title.
        /// </summary>
        private static void ConfigurePublisherContractTitle()
        {
            Mapper.CreateMap<Model.BusinessModel.Publisher.PublicationTitleContract, PubTitleContractDTO>()
                .ForMember(dst => dst.AccessCodeID, opt => opt.MapFrom(src => src.Id))
                .ForMember(dst => dst.StartDate, opt => opt.MapFrom(src => src.ContractStartDate))
                .ForMember(dst => dst.EndDate, opt => opt.MapFrom(src => src.ContractEndDate))
                .ForMember(dst => dst.Type, opt => opt.MapFrom(src => src.ContractType))
                .ForMember(dst => dst.ID, opt => opt.Ignore())
                .ForMember(dst => dst.CompID, opt => opt.Ignore())
                .ForMember(dst => dst.SiteID, opt => opt.Ignore())
                .ForMember(dst => dst.PublisherName, opt => opt.Ignore())
                .ForMember(dst => dst.PublicationTitle, opt => opt.Ignore())
                .ForSourceMember(src => src.Title, opt => opt.Ignore())
                .ForSourceMember(src => src.Code, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the publication title contract.
        /// </summary>
        private static void ConfigurePublicationTitleContract()
        {
            Mapper.CreateMap<Model.BusinessModel.Publisher.PublicationTitleContract, PubTitleContract>()
                .ForMember(dst => dst.AccessCodeID, opt => opt.MapFrom(src => src.Id))
                .ForMember(dst => dst.StartDate, opt => opt.MapFrom(src => src.ContractStartDate))
                .ForMember(dst => dst.EndDate, opt => opt.MapFrom(src => src.ContractEndDate))
                .ForMember(dst => dst.Type, opt => opt.MapFrom(src => src.ContractType))
                .ForMember(dst => dst.ID, opt => opt.Ignore())
                .ForMember(dst => dst.CompID, opt => opt.Ignore())
                .ForMember(dst => dst.SiteID, opt => opt.Ignore())
                .ForSourceMember(src => src.Title, opt => opt.Ignore())
                .ForSourceMember(src => src.Code, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the homepage RSS feed.
        /// </summary>
        private static void ConfigureHomepageRssFeed()
        {
            Mapper.CreateMap<HomepageRssFeedRequest, HomepageRssFeed>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.FeedUrl, opt => opt.MapFrom(src => src.FeedUrl))
                .ForMember(dest => dest.MaxFeed, opt => opt.MapFrom(src => src.MaxFeed))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.LastCheckOn, src => src.Ignore())
                .ForMember(dest => dest.AppUser, src => src.Ignore())
                .ForMember(dest => dest.FailureCount, src => src.Ignore())
                .ForMember(dest => dest.LastFailureOn, src => src.Ignore())
                .ForMember(dest => dest.IsEnabled, src => src.Ignore())
                .ForSourceMember(src => src.CompanyId, src => src.Ignore())
                .ForSourceMember(src => src.Department, src => src.Ignore())
                .ForSourceMember(src => src.FunctionArea, src => src.Ignore());
        }

        /// <summary>
        /// Configures the RSS feed detail.
        /// </summary>
        private static void ConfigureRssFeedDetail()
        {
            Mapper.CreateMap<HomepageRssFeedDTO, RssFeedDetail>()
                .ForMember(dest => dest.MaxFeeds, opt => opt.MapFrom(src => src.MaxFeed))
                .ForSourceMember(dest => dest.UserId, opt => opt.Ignore())
                .ForSourceMember(dest => dest.Id, opt => opt.Ignore())
                .ForSourceMember(dest => dest.Count, opt => opt.Ignore())
                .ForSourceMember(dest => dest.LastCheckOn, opt => opt.Ignore())
                .ForSourceMember(dest => dest.AppUser, opt => opt.Ignore());

            Mapper.CreateMap<HomepageRssFeedTemplateRequest, HomepageTemplateRssFeed>()
                .ForMember(dest => dest.HomepageTemplate, src => src.Ignore())
                .ForMember(dest => dest.Id, src => src.Ignore());
        }

        /// <summary>
        /// Configures the share via link request.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureShareViaLinkRequest()
        {
            Mapper.CreateMap<ShareViaLinkRequest, Data.Entity.Dossier>()
                .ForMember(dest => dest.ID, opt => opt.MapFrom(src => src.DossierId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Dossier))
                .ForMember(dest => dest.UserID, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.LastChangedDate, opt => opt.Ignore())
                .ForMember(dest => dest.Type, opt => opt.Ignore())
                .ForMember(dest => dest.IsPublic, opt => opt.Ignore())
                .ForMember(dest => dest.AppUser, opt => opt.Ignore())
                .ForMember(dest => dest.MarkDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.DateCreated, opt => opt.Ignore())
                .ForMember(dest => dest.SendNotification, opt => opt.Ignore())
                .ForMember(dest => dest.CompanyAccessRights, opt => opt.Ignore())
                .ForMember(dest => dest.SiteID, opt => opt.Ignore())
                .ForMember(dest => dest.LastNewsletterSentOn, opt => opt.Ignore())
                .ForMember(dest => dest.NewsletterDistributionListType, opt => opt.Ignore())
                .ForMember(dest => dest.EnableSharingWithExternalCompany, opt => opt.Ignore())
                .ForMember(dest => dest.ParentNewsletterId, opt => opt.Ignore())
                .ForMember(dest => dest.ArchiveCreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.DossierType, opt => opt.Ignore())
                .ForMember(dest => dest.AppUser1, opt => opt.Ignore())
                .ForMember(dest => dest.Dossier1, opt => opt.Ignore())
                .ForMember(dest => dest.Dossier2, opt => opt.Ignore())
                .ForMember(dest => dest.SiteInformation, opt => opt.Ignore())
                .ForMember(dest => dest.DossierDocs, opt => opt.Ignore())
                .ForMember(dest => dest.DossierHeaderAlertMappings, opt => opt.Ignore())
                .ForMember(dest => dest.DossierTagMappings, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageTemplateDossiers, opt => opt.Ignore())
                .ForMember(dest => dest.NewsletterRecipients, opt => opt.Ignore())
                .ForMember(dest => dest.NewsletterRecipientDepts, opt => opt.Ignore())
                .ForMember(dest => dest.SharedDossiers, opt => opt.Ignore())
                .ForMember(dest => dest.IsDefaultNotesDossier, opt => opt.Ignore())
                .ForMember(dest => dest.Remarks, opt => opt.Ignore())
                .ForSourceMember(dest => dest.CompanyId, opt => opt.Ignore())
                .ForMember(dest => dest.SubscribeFrom, opt => opt.Ignore())
                .ForMember(dest => dest.SubscriptionFrequency, opt => opt.Ignore())
                .ForMember(dest => dest.NewsletterExternalRecipients, opt => opt.Ignore())
                .ForMember(dest => dest.UseBccToSendNewsletter, opt => opt.Ignore())
                .ForMember(dest => dest.DeletedOn, opt => opt.Ignore())
                .ForMember(dest => dest.IsAllowDeletionAfterNewsletterSent, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the dossier request data.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureDossierRequestData()
        {
            Mapper.CreateMap<DossierRequest, Data.Entity.Dossier>()
                .ForMember(dest => dest.ID, opt => opt.Ignore())
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.DossierName))
                .ForMember(dest => dest.UserID, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.Type, opt => opt.Ignore())
                .ForMember(dest => dest.DossierType, opt => opt.MapFrom(src => src.DossierType))
                .ForMember(dest => dest.LastChangedDate, opt => opt.Ignore())
                .ForMember(dest => dest.Remarks, opt => opt.Ignore())
                .ForMember(dest => dest.IsPublic, opt => opt.Ignore())
                .ForMember(dest => dest.MarkDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.DateCreated, opt => opt.Ignore())
                .ForMember(dest => dest.SendNotification, opt => opt.Ignore())
                .ForMember(dest => dest.CompanyAccessRights, opt => opt.Ignore())
                .ForMember(dest => dest.SiteID, opt => opt.Ignore())
                .ForMember(dest => dest.LastNewsletterSentOn, opt => opt.Ignore())
                .ForMember(dest => dest.NewsletterDistributionListType, opt => opt.Ignore())
                .ForMember(dest => dest.EnableSharingWithExternalCompany, opt => opt.Ignore())
                .ForMember(dest => dest.ArchiveCreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.AppUser, opt => opt.Ignore())
                .ForMember(dest => dest.AppUser1, opt => opt.Ignore())
                .ForMember(dest => dest.Dossier1, opt => opt.Ignore())
                .ForMember(dest => dest.Dossier2, opt => opt.Ignore())
                .ForMember(dest => dest.SiteInformation, opt => opt.Ignore())
                .ForMember(dest => dest.DossierDocs, opt => opt.Ignore())
                .ForMember(dest => dest.DossierHeaderAlertMappings, opt => opt.Ignore())
                .ForMember(dest => dest.DossierTagMappings, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageTemplateDossiers, opt => opt.Ignore())
                .ForMember(dest => dest.NewsletterRecipients, opt => opt.Ignore())
                .ForMember(dest => dest.NewsletterRecipientDepts, opt => opt.Ignore())
                .ForMember(dest => dest.SharedDossiers, opt => opt.Ignore())
                .ForMember(dest => dest.SubscribeFrom, opt => opt.Ignore())
                .ForMember(dest => dest.SubscriptionFrequency, opt => opt.Ignore())
                .ForMember(dest => dest.NewsletterExternalRecipients, opt => opt.Ignore())
                .ForMember(dest => dest.UseBccToSendNewsletter, opt => opt.Ignore())
                .ForMember(dest => dest.DeletedOn, opt => opt.Ignore())
                .ForMember(dest => dest.IsAllowDeletionAfterNewsletterSent, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the features setting.
        /// </summary>
        private static void ConfigureFeaturesSetting()
        {
            ConfigureFeaturesAccessListData();
            ConfigureFeatureAccessSettingsContent();
            ConfigureFeatureAccessCompanyListResponse();
            ConfigureFeatureAccessUserListResponse();
            ConfigureFeatureAccessRolesListResponse();
            ConfigureFeatureCompanyAccessData();
            ConfigureFeatureRoleAccessData();
            ConfigureFeatureUserAccessData();
        }

        /// <summary>
        /// Configures the features access list data.
        /// </summary>
        private static void ConfigureFeaturesAccessListData()
        {
            Mapper.CreateMap<Feature, FeatureData>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.FeatureCode, opt => opt.MapFrom(src => src.Code))
                .ForMember(dest => dest.FeatureName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.IsEnabled, opt => opt.MapFrom(src => src.IsEnabled))
                .ForMember(dest => dest.Remarks, opt => opt.MapFrom(src => src.Remarks))
                .ForSourceMember(dest => dest.FeatureUserAccesses, opt => opt.Ignore())
                .ForSourceMember(dest => dest.FeatureRoleAccesses, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the content of the feature access settings.
        /// </summary>
        private static void ConfigureFeatureAccessSettingsContent()
        {
            Mapper.CreateMap<FeatureAccessSettingData, Feature>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.FeatureCode))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Feature))
                .ForMember(dest => dest.IsEnabled, opt => opt.MapFrom(src => src.IsEnabled))
                .ForMember(dest => dest.Remarks, opt => opt.MapFrom(src => src.Remarks))
                .ForMember(dest => dest.DateModified, opt => opt.MapFrom(src => src.ModifiedOn))
                .ForMember(dest => dest.ModifiedBy, opt => opt.MapFrom(src => src.ModifiedBy))
                .ForMember(dest => dest.FeatureUserAccesses, opt => opt.Ignore())
                .ForMember(dest => dest.FeatureRoleAccesses, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the feature access company list response.
        /// </summary>
        public static void ConfigureFeatureAccessCompanyListResponse()
        {
            Mapper.CreateMap<FeatureUserAccessDTO, FeatureCompanyAccess>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.CompanyName));
        }

        /// <summary>
        /// Configures the feature access user list response.
        /// </summary>
        public static void ConfigureFeatureAccessUserListResponse()
        {
            Mapper.CreateMap<FeatureUserAccessDTO, Model.BusinessModel.Settings.FeatureUserAccess>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.CompanyName))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName));
        }

        /// <summary>
        /// Configures the feature company access data.
        /// </summary>
        public static void ConfigureFeatureCompanyAccessData()
        {
            Mapper.CreateMap<FeatureCompanyAccessData, Data.Entity.FeatureUserAccess>()
                .ForMember(dest => dest.FeatureId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.LogOnUserId))
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.Feature, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the feature company access data.
        /// </summary>
        public static void ConfigureFeatureUserAccessData()
        {
            Mapper.CreateMap<FeatureUserAccessData, Data.Entity.FeatureUserAccess>()
                .ForMember(dest => dest.FeatureId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.LogOnUserId))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.Feature, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the feature access roles list response.
        /// </summary>
        public static void ConfigureFeatureAccessRolesListResponse()
        {
            Mapper.CreateMap<FeatureRoleAccessDTO, Model.BusinessModel.Settings.FeatureRoleAccess>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.CompanyName))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Role))
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.RoleName));
        }

        /// <summary>
        /// Configures the feature role access data.
        /// </summary>
        public static void ConfigureFeatureRoleAccessData()
        {
            Mapper.CreateMap<FeatureRoleAccessData, Data.Entity.FeatureRoleAccess>()
                .ForMember(dest => dest.FeatureId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
                .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.LogOnUserId))
                .ForMember(dest => dest.Feature, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => src.CreatedDate))
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role));
        }

        /// <summary>
        /// Configures the user preference.
        /// </summary>
        private static void ConfigureUserPreference()
        {
            ConfigureUserPreferenceResponse();
            ConfigureUserPreferenceRequest();
        }

        /// <summary>
        /// Configures the user preference response.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureUserPreferenceResponse()
        {
            Mapper.CreateMap<UserPreference, UserPreferenceResponse>()
                .ForMember(dest => dest.SendCombineAlertEmail, opt => opt.MapFrom(src => src.SendCombineAlertEmail))
                .ForMember(dest => dest.IsShowPhpSuggestion, opt => opt.MapFrom(src => src.IsShowPhpSuggestion))
                .ForMember(dest => dest.IsShowThreeColumnsOnPhp, opt => opt.MapFrom(src => src.IsShowThreeColumnsOnPhp))
                .ForMember(dest => dest.IsShowInternalKnowhowWidgetOnPhp, opt => opt.MapFrom(src => src.IsShowInternalKnowhowWidgetOnPhp))
                .ForMember(dest => dest.IsShowSourceWidgetOnPhp, opt => opt.MapFrom(src => src.IsShowSourceWidgetOnPhp))
                .ForMember(dest => dest.IsShowAlertWidgetOnPhp, opt => opt.MapFrom(src => src.IsShowAlertWidgetOnPhp))
                .ForMember(dest => dest.IsShowDossierWidgetOnPhp, opt => opt.MapFrom(src => src.IsShowDossierWidgetOnPhp))
                .ForMember(dest => dest.IsShowLastSearchWidgetOnPhp, opt => opt.MapFrom(src => src.IsShowLastSearchWidgetOnPhp))
                .ForMember(dest => dest.IsShowCustomFilterWidgetOnPhp, opt => opt.MapFrom(src => src.IsShowCustomFilterWidgetOnPhp))
                .ForMember(dest => dest.IsShowRssFeedWidgetOnPhp, opt => opt.MapFrom(src => src.IsShowRssFeedWidgetOnPhp))
                .ForMember(dest => dest.IsShowCustomLinkWidgetOnPhp, opt => opt.MapFrom(src => src.IsShowCustomLinkWidgetOnPhp))
                .ForMember(dest => dest.SendInternalNewsEmailForNewsCategory, opt => opt.MapFrom(src => src.SendInternalNewsEmailForNewsCategory))
                .ForMember(dest => dest.SendInternalNewsEmailForContentCategory, opt => opt.MapFrom(src => src.SendInternalNewsEmailForContentCategory))
                .ForMember(dest => dest.SendInternalNewsEmailForWebsiteCategory, opt => opt.MapFrom(src => src.SendInternalNewsEmailForWebsiteCategory))
                .ForMember(dest => dest.SendInternalNewsEmailForReleaseCategory, opt => opt.MapFrom(src => src.SendInternalNewsEmailForReleaseCategory))
                .ForSourceMember(dest => dest.SortingPreference, opt => opt.Ignore())
                .ForSourceMember(dest => dest.SortingBronnen, opt => opt.Ignore())
                .ForSourceMember(dest => dest.LastVisitedSiteID, opt => opt.Ignore())
                .ForSourceMember(dest => dest.ID, opt => opt.Ignore())
                .ForSourceMember(dest => dest.UserID, opt => opt.Ignore())
                .ForSourceMember(dest => dest.AppUser, opt => opt.Ignore())
                .ForSourceMember(dest => dest.SiteInformation, opt => opt.Ignore())
                .ForSourceMember(dest => dest.WebsiteTourPageLastVisitedOn, opt => opt.Ignore())
                .ForMember(dest => dest.IsShowAddKnowhowLinkOnPhp, opt => opt.Ignore())
                .ForSourceMember(dest => dest.MultiviewPreference, opt => opt.Ignore())
                .ForSourceMember(dest => dest.DefaultLanguage, opt => opt.Ignore())
                .ForMember(dest => dest.IsShowLibraryCatalogWidgetOnPhp, opt => opt.MapFrom(src => src.IsShowLibraryCatalogWidgetOnPhp))
                .ForSourceMember(dest => dest.IsNpsDisabled, opt => opt.Ignore())
                .ForSourceMember(dest => dest.WettenDocumentOpenPreference, opt => opt.Ignore())
                .ForSourceMember(dest => dest.RechtspraakDocumentOpenPreference, opt => opt.Ignore())
                .ForSourceMember(dest => dest.IsNpsEmailUnsubscribed, opt => opt.Ignore());
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureUserPreferenceRequest()
        {
            Mapper.CreateMap<UserPreferenceRequest, UserPreference>()
                .ForMember(dest => dest.ID, opt => opt.Ignore())
                .ForMember(dest => dest.UserID, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.SendCombineAlertEmail, opt => opt.MapFrom(src => src.IsSendCombineAlertEmail))
                .ForMember(dest => dest.LastVisitedSiteID, opt => opt.Ignore())
                .ForMember(dest => dest.SiteInformation, opt => opt.Ignore())
                .ForMember(dest => dest.WebsiteTourPageLastVisitedOn, opt => opt.Ignore())
                .ForMember(dest => dest.AppUser, opt => opt.Ignore())
                .ForMember(dest => dest.IsShowPhpSuggestion, opt => opt.MapFrom(src => src.IsShowPhpSuggestion))
                .ForMember(dest => dest.IsShowThreeColumnsOnPhp, opt => opt.MapFrom(src => src.IsShowThreeColumnsOnPhp))
                .ForMember(dest => dest.IsShowInternalKnowhowWidgetOnPhp, opt => opt.MapFrom(src => src.IsShowInternalKnowhowWidgetOnPhp))
                .ForMember(dest => dest.IsShowSourceWidgetOnPhp, opt => opt.MapFrom(src => src.IsShowSourceWidgetOnPhp))
                .ForMember(dest => dest.IsShowAlertWidgetOnPhp, opt => opt.MapFrom(src => src.IsShowAlertWidgetOnPhp))
                .ForMember(dest => dest.IsShowDossierWidgetOnPhp, opt => opt.MapFrom(src => src.IsShowDossierWidgetOnPhp))
                .ForMember(dest => dest.IsShowLastSearchWidgetOnPhp, opt => opt.MapFrom(src => src.IsShowLastSearchWidgetOnPhp))
                .ForMember(dest => dest.IsShowCustomFilterWidgetOnPhp, opt => opt.MapFrom(src => src.IsShowCustomFilterWidgetOnPhp))
                .ForMember(dest => dest.IsShowRssFeedWidgetOnPhp, opt => opt.MapFrom(src => src.IsShowRssFeedWidgetOnPhp))
                .ForMember(dest => dest.IsShowCustomLinkWidgetOnPhp, opt => opt.MapFrom(src => src.IsShowCustomLinkWidgetOnPhp))
                .ForMember(dest => dest.SortingPreference, opt => opt.MapFrom(src => src.SortingPreference))
                .ForMember(dest => dest.SortingBronnen, opt => opt.MapFrom(src => src.SortingBronnen))
                .ForMember(dest => dest.SortingDossier, opt => opt.MapFrom(src => src.SortingDossier))
                .ForMember(dest => dest.SortingAlert, opt => opt.MapFrom(src => src.SortingAlert))
                .ForMember(dest => dest.SendInternalNewsEmailForNewsCategory, opt => opt.MapFrom(src => src.IsSendInternalNewsEmailForNewsCategory))
                .ForMember(dest => dest.SendInternalNewsEmailForContentCategory, opt => opt.MapFrom(src => src.IsSendInternalNewsEmailForContentCategory))
                .ForMember(dest => dest.SendInternalNewsEmailForWebsiteCategory, opt => opt.MapFrom(src => src.IsSendInternalNewsEmailForWebsiteCategory))
                .ForMember(dest => dest.SendInternalNewsEmailForReleaseCategory, opt => opt.MapFrom(src => src.IsSendInternalNewsEmailForReleaseCategory))
                .ForMember(dest => dest.MultiviewPreference, opt => opt.MapFrom(src => src.MultiviewOptionPreference))
                .ForMember(dest => dest.DefaultLanguage, opt => opt.MapFrom(src => src.DefaultLanguage))
                .ForMember(dest => dest.IsShowLibraryCatalogWidgetOnPhp, opt => opt.MapFrom(src => src.IsShowLibraryCatalogWidgetOnPhp))
                .ForMember(dest => dest.IsNpsDisabled, opt => opt.Ignore())
                .ForMember(dest => dest.IsWettenDocumentOpenPreferenceSet, opt => opt.Ignore())
                .ForMember(dest => dest.IsNpsEmailUnsubscribed, opt => opt.Ignore());

        }

        /// <summary>
        /// Configures the homepage widget.
        /// </summary>
        private static void ConfigureHomepageWidget()
        {
            ConfigureHomepagePositionDTO();
            ConfigureHomepageWidgetPosition();
        }

        /// <summary>
        /// Configures the homepage template widget.
        /// </summary>
        private static void ConfigureHomepageTemplateWidget()
        {
            ConfigureHomepageTemplatePositionDTO();
            ConfigureHomepageWidgetTemplatePosition();
        }

        /// <summary>
        /// Configures the homepage template position dto.
        /// </summary>
        private static void ConfigureHomepageTemplatePositionDTO()
        {
            Mapper.CreateMap<HomepageTemplateWidgetPositionDTO, HomepageTemplateWidgetPosition>()
                .ForMember(dest => dest.WidgetName, opt => opt.MapFrom(src => src.Widget))
                .ForMember(dest => dest.RowNumber, opt => opt.MapFrom(src => src.RowNumber))
                .ForMember(dest => dest.ColumnNumber, opt => opt.MapFrom(src => src.ColumnNumber))
                .ForMember(dest => dest.IsEnable, opt => opt.Ignore())
                .ForMember(dest => dest.Priority, opt => opt.Ignore())
                .ForSourceMember(dest => dest.TemplateId, opt => opt.Ignore())
                .ForSourceMember(dest => dest.Id, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the homepage position dto.
        /// </summary>
        private static void ConfigureHomepagePositionDTO()
        {
            Mapper.CreateMap<HomepageWidgetPositionDTO, HomepageWidgetPosition>()
                .ForMember(dest => dest.WidgetName, opt => opt.MapFrom(src => src.Widget))
                .ForMember(dest => dest.RowNumber, opt => opt.MapFrom(src => src.RowNumber))
                .ForMember(dest => dest.ColumnNumber, opt => opt.MapFrom(src => src.ColumnNumber))
                .ForMember(dest => dest.IsEnable, opt => opt.Ignore())
                .ForMember(dest => dest.Priority, opt => opt.Ignore())
                .ForSourceMember(dest => dest.UserId, opt => opt.Ignore())
                .ForSourceMember(dest => dest.Id, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the homepage widget template position.
        /// </summary>
        private static void ConfigureHomepageWidgetTemplatePosition()
        {
            Mapper.CreateMap<HomepageTemplateWidgetPosition, TemplateWidgetPosition>()
                .ForMember(dest => dest.Widget, opt => opt.MapFrom(src => src.WidgetName))
                .ForMember(dest => dest.RowNumber, opt => opt.MapFrom(src => src.RowNumber))
                .ForMember(dest => dest.ColumnNumber, opt => opt.MapFrom(src => src.ColumnNumber))
                .ForMember(dest => dest.TemplateId, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageTemplate, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForSourceMember(dest => dest.IsEnable, opt => opt.Ignore())
                .ForSourceMember(dest => dest.Priority, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the homepage widget position.
        /// </summary>
        private static void ConfigureHomepageWidgetPosition()
        {
            Mapper.CreateMap<HomepageWidgetPosition, Data.Entity.HomepageWidgetPosition>()
                .ForMember(dest => dest.Widget, opt => opt.MapFrom(src => src.WidgetName))
                .ForMember(dest => dest.RowNumber, opt => opt.MapFrom(src => src.RowNumber))
                .ForMember(dest => dest.ColumnNumber, opt => opt.MapFrom(src => src.ColumnNumber))
                .ForMember(dest => dest.AppUser, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForSourceMember(dest => dest.IsEnable, opt => opt.Ignore())
                .ForSourceMember(dest => dest.Priority, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the search request.
        /// </summary>
        private static void ConfigureSearchRequest()
        {
            Mapper.CreateMap<SearchRequest, SearchRequest>();
        }

        /// <summary>
        /// Configures the text search auto complete group.
        /// </summary>
        private static void ConfigureTextSearchAutoCompleteGroup()
        {
            Mapper.CreateMap<Search.Data.AutoCompleteGroup, AutoCompleteGroup>();
            Mapper.CreateMap<Search.Data.AutoCompleteSuggestion, AutoCompleteSuggestion>();
        }

        /// <summary>
        /// Configures the website tour dto.
        /// </summary>
        private static void ConfigureWebsiteTourDTO()
        {
            Mapper.CreateMap<WebsiteTourDTO, WebsiteTourVisitDetail>()
                .ForSourceMember(dest => dest.Id, opt => opt.Ignore())
                .ForSourceMember(dest => dest.Code, opt => opt.Ignore())
                .ForSourceMember(dest => dest.IsNewFeature, opt => opt.Ignore())
                .ForSourceMember(dest => dest.AutoTrigger, opt => opt.Ignore())
                .ForSourceMember(dest => dest.ModifiedBy, opt => opt.Ignore())
                .ForSourceMember(dest => dest.DateModified, opt => opt.Ignore())
                .ForSourceMember(dest => dest.IsEnabled, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the website tour.
        /// </summary>
        private static void ConfigureWebsiteTour()
        {
            Mapper.CreateMap<Data.Entity.WebsiteTour, Model.BusinessModel.Content.WebsiteTour>()
                .ForSourceMember(src => src.DateModified, scr => scr.Ignore())
                .ForSourceMember(src => src.WebsiteTourVisits, scr => scr.Ignore())
                .ForMember(dest => dest.LogOnUserId, opt => opt.MapFrom(src => src.ModifiedBy))
                .ForMember(dest => dest.CategoryText, opt => opt.Ignore())
                .ForMember(dest => dest.Title, opt => opt.Ignore())
                .ForMember(dest => dest.Description, opt => opt.Ignore());

            Mapper.CreateMap<Model.BusinessModel.Content.WebsiteTour, Data.Entity.WebsiteTour>()
                .ForMember(dest => dest.ModifiedBy, opt => opt.MapFrom(src => src.LogOnUserId))
                .ForMember(dest => dest.DateModified, dest => dest.Ignore())
                .ForMember(dest => dest.WebsiteTourVisits, dest => dest.Ignore())
                .ForSourceMember(src => src.CategoryText, scr => scr.Ignore())
                .ForSourceMember(src => src.Title, scr => scr.Ignore())
                .ForSourceMember(src => src.Description, scr => scr.Ignore());

        }

        /// <summary>
        /// Configures the dossier alert mapping.
        /// </summary>
        private static void ConfigureDossierAlertMapping()
        {
            Mapper.CreateMap<DossierHeaderAlertMappingDTO, DossierLinkedAlert>()
                .ForMember(dst => dst.AlertId, opt => opt.MapFrom(src => src.AlertID))
                .ForMember(dst => dst.AlertId, opt => opt.MapFrom(src => src.AlertID))
                .ForMember(dest => dest.AlertInfo, opt => opt.Ignore())
                .ForMember(src => src.Deleted, opt => opt.Ignore())
                .ForSourceMember(src => src.SortingPriority, opt => opt.Ignore())
                .ForSourceMember(src => src.HeaderDocumentId, opt => opt.Ignore())
                .ForSourceMember(src => src.LastNewsletterSentOn, opt => opt.Ignore());
        }


        /// <summary>
        /// Configures the book license mapping.
        /// </summary>
        private static void ConfigureBookLicenseMapping()
        {
            Mapper.CreateMap<Data.Entity.BookLicense, Model.BusinessModel.AccessRights.BookLicense>()
                .ForMember(src => src.ExtendLicense, opt => opt.Ignore())
                .ForMember(src => src.IsExcluded, opt => opt.Ignore());
            Mapper.CreateMap<Model.BusinessModel.AccessRights.BookLicense, Data.Entity.BookLicense>();
            Mapper.CreateMap<Model.BusinessModel.AccessRights.BookLicense, BookLicenseDTO>()
                .ForMember(dst => dst.Price, opt => opt.Ignore())
                .ForMember(dst => dst.PurchasedDate, opt => opt.Ignore())
                .ForMember(dst => dst.CompanyName, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the book purchase mapping.
        /// </summary>
        private static void ConfigureBookPurchaseMapping()
        {
            Mapper.CreateMap<Data.Entity.BookPurchase, Model.BusinessModel.Publisher.BookPurchase>();
            Mapper.CreateMap<Model.BusinessModel.Publisher.BookPurchase, Data.Entity.BookPurchase>()
                .ForMember(dst => dst.BookPurchaseCreditTransactionMappings, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the homepage knowhow data mapping.
        /// </summary>
        private static void ConfigureHomepageKnowhowDataMapping()
        {
            Mapper.CreateMap<HomepageKnowhowFilterRequest, Data.Entity.HomepageKnowhowFilter>()
                .ForMember(dst => dst.Id, opt => opt.MapFrom(src => src.FilterId))
                .ForMember(dst => dst.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dst => dst.Filter, opt => opt.MapFrom(src => src.Filter))
                .ForMember(dst => dst.AppUser, opt => opt.Ignore())
                .ForMember(dst => dst.DateAdded, opt => opt.Ignore())
                .ForMember(dst => dst.DateVisited, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanyId, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the source access rights change mapping.
        /// </summary>
        private static void ConfigureSourceAccessRightsChangeMapping()
        {
            Mapper.CreateMap<SourceAccessRightsChangeDTO, Model.BusinessModel.Source.SourceAccessRightsChange>();
        }

        /// <summary>
        /// Configures the special feature mapping.
        /// </summary>
        private static void ConfigureSpecialFeatureMapping()
        {
            Mapper.CreateMap<Search.Data.SpecialFeatureLink, SpecialFeatureLink>()
                .ForMember(dst => dst.DisplayLabel, opt => opt.MapFrom(src => src.LabelOnSearchResultPage));
        }

        /// <summary>
        /// Configures the document bookmark mapping.
        /// </summary>
        private static void ConfigureDocumentBookmarkMapping()
        {
            Mapper.CreateMap<Data.Entity.DocumentBookmark, Model.BusinessModel.Documents.DocumentBookmark>();
            Mapper.CreateMap<Model.BusinessModel.Documents.DocumentBookmark, Data.Entity.DocumentBookmark>()
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.CreatedDate, opt => opt.Ignore())
                .ForMember(dst => dst.AppUser, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the help center topic list mapping.
        /// </summary>
        private static void ConfigureHelpCenterTopicListMapping()
        {
            Mapper.CreateMap<HelpCenterTopicsDTO, TopicDetail>()
                .ForMember(dest => dest.Count, opt => opt.MapFrom(src => src.SubtopicCount));
        }

        /// <summary>
        /// Configures the help center subtopics mapping.
        /// </summary>
        private static void ConfigureHelpCenterSubtopicsMapping()
        {
            Mapper.CreateMap<HelpCenterSubtopicDTO, SubtopicDetail>()
                .ForMember(dst => dst.StepsCount, opt => opt.MapFrom(src => src.StepsCount));

            Mapper.CreateMap<HelpCenterSubtopicDTO, Subtopic>()
                .ForSourceMember(src => src.HelpCenterTopic, scr => scr.Ignore())
                .ForSourceMember(src => src.HelpCenterSteps, scr => scr.Ignore());
            Mapper.CreateMap<Subtopic, HelpCenterSubtopic>()
                .ForSourceMember(src => src.TopicTitle, scr => scr.Ignore())
                .ForMember(dst => dst.HelpCenterTopic, opt => opt.Ignore())
                .ForMember(dst => dst.HelpCenterSteps, opt => opt.Ignore())
                .ForMember(dst => dst.HelpCenterFeedbacks, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the nps feedback campaign log mapping.
        /// </summary>
        private static void ConfigureNpsFeedbackCampaignLogMapping()
        {
            Mapper.CreateMap<NpsFeedbackCampaignLogRequest, NpsFeedbackCampaignLog>()
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.AppUser, opt => opt.Ignore())
                .ForMember(dst => dst.DateAdded, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the help center step.
        /// </summary>
        private static void ConfigureHelpCenterStep()
        {
            Mapper.CreateMap<HelpCenterStepDTO, StepDetail>();
        }

        /// <summary>
        /// Configures the help center topics mapping.
        /// </summary>
        private static void ConfigureHelpCenterTopicsMapping()
        {
            Mapper.CreateMap<HelpCenterTopic, Topic>()
                .ForSourceMember(src => src.HelpCenterSubtopics, scr => scr.Ignore());
            Mapper.CreateMap<Topic, HelpCenterTopic>()
                .ForMember(dst => dst.HelpCenterSubtopics, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the help center feedback.
        /// </summary>
        private static void ConfigureHelpCenterFeedback()
        {
            Mapper.CreateMap<Model.BusinessModel.HelpCenter.HelpCenterFeedback, Data.Entity.HelpCenterFeedback>()
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.DateAdded, opt => opt.Ignore())
                .ForMember(dst => dst.AppUser, opt => opt.Ignore())
                .ForMember(dst => dst.HelpCenterSubtopic, opt => opt.Ignore())
                .ForMember(dst => dst.HelpCenterSubtopicId, opt => opt.MapFrom(src => src.SubtopicId));
        }

        /// <summary>
        /// Configures the book contract mapping.
        /// </summary>
        private static void ConfigureBookContractMapping()
        {
            Mapper.CreateMap<Data.Entity.BookContract, Model.BusinessModel.AccessRights.BookContract>()
                .ForMember(dst => dst.IsApply, opt => opt.Ignore());
            Mapper.CreateMap<Model.BusinessModel.AccessRights.BookContract, Data.Entity.BookContract>()
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.Company, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the language mapping.
        /// </summary>
        private static void ConfigureLanguageMapping()
        {
            Mapper.CreateMap<Data.Entity.Language, Model.BusinessModel.Language.LanguageDetail>()
                .ForSourceMember(dst => dst.Id, opt => opt.Ignore());
            Mapper.CreateMap<Data.Entity.Language, Model.BusinessModel.Company.CompanyLanguageAccess>()
                .ForMember(dst => dst.IsAccess, opt => opt.Ignore())
                .ForMember(dst => dst.CompanyId, opt => opt.Ignore())
                .ForMember(dst => dst.LanguageId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dst => dst.IsDefault, opt => opt.Ignore());
            Mapper.CreateMap<CompanyLanguageAccessDTO, Model.BusinessModel.Language.LanguageDetail>()
                .ForSourceMember(dst => dst.Id, opt => opt.Ignore())
                .ForSourceMember(dst => dst.LanguageId, opt => opt.Ignore())
                .ForSourceMember(dst => dst.CompanyId, opt => opt.Ignore())
                .ForSourceMember(dst => dst.IsDefault, opt => opt.Ignore())
                .ForSourceMember(dst => dst.Company, opt => opt.Ignore())
                .ForSourceMember(dst => dst.Language, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the library credit mapping.
        /// </summary>
        private static void ConfigureLibraryCreditMapping()
        {
            Mapper.CreateMap<Data.Entity.LibraryCredit, Model.BusinessModel.Publisher.LibraryCredit>()
                .ForMember(src => src.BalanceAmount, scr => scr.Ignore());
            Mapper.CreateMap<Model.BusinessModel.Publisher.LibraryCredit, Data.Entity.LibraryCredit>()
                .ForMember(dst => dst.DateCreated, opt => opt.Ignore())
                .ForMember(dst => dst.DateModified, opt => opt.Ignore())
                .ForMember(dst => dst.Company, opt => opt.Ignore())
                .ForMember(dst => dst.LibraryCreditTransactions, opt => opt.Ignore())
                .ForMember(dst => dst.IsUsed, opt => opt.Ignore());
            Mapper.CreateMap<LibraryCreditDTO, Model.BusinessModel.Publisher.LibraryCredit>()
                .ForSourceMember(src => src.BalanceAmount, scr => scr.Ignore());
        }

        /// <summary>
        /// Configures the library book mapping.
        /// </summary>
        private static void ConfigureLibraryBookMapping()
        {
            Mapper.CreateMap<LibraryBookUploadRequest, LibraryBook>()
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.Company, opt => opt.Ignore())
                .ForMember(dst => dst.LibraryBookAuthors, opt => opt.Ignore())
                .ForMember(dst => dst.IsUploaded, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the library catalog mapping.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureLibraryCatalogMapping()
        {
            Mapper.CreateMap<LibraryCatalogDTO, LibraryCatalogDetail>()
                .ForMember(dst => dst.Authors, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanyId, scr => scr.Ignore())
                .ForSourceMember(src => src.MarkDeleted, scr => scr.Ignore())
                .ForMember(dst => dst.LawAreas, opt => opt.Ignore())
                .ForMember(dst => dst.Topics, opt => opt.Ignore())
                .ForMember(dst => dst.BookCode, opt => opt.Ignore());

            Mapper.CreateMap<LibraryCatalogDTO, LibraryCatalogDocument>()
                .ForMember(dst => dst.Author, opt => opt.Ignore())
                .ForMember(dst => dst.Keyword, opt => opt.Ignore())
                .ForMember(dst => dst.Urls, opt => opt.Ignore())
                .ForSourceMember(src => src.LibraryCatalogAuthors, scr => scr.Ignore())
                .ForSourceMember(src => src.LibraryCatalogInformations, scr => scr.Ignore())
                .ForSourceMember(src => src.Company, scr => scr.Ignore())
                .ForSourceMember(src => src.CompanyId, scr => scr.Ignore())
                .ForSourceMember(src => src.DocumentType, scr => scr.Ignore())
                .ForMember(dst => dst.LawAreas, opt => opt.Ignore());

            Mapper.CreateMap<LibraryCatalogInformationDTO, LibraryCatalogSearchInformation>()
                .ForMember(dst => dst.UserName, opt => opt.Ignore())
                .ForSourceMember(src => src.DateAdded, scr => scr.Ignore())
                .ForSourceMember(src => src.Email, scr => scr.Ignore())
                .ForSourceMember(src => src.UserName, scr => scr.Ignore())
                .ForSourceMember(src => src.DateModified, scr => scr.Ignore())
                .ForSourceMember(src => src.LibraryCatalog, scr => scr.Ignore())
                .ForSourceMember(src => src.LibraryCatalogId, scr => scr.Ignore())
                .ForSourceMember(src => src.ModifiedByUserId, scr => scr.Ignore())
                .ForSourceMember(src => src.BookCode, scr => scr.Ignore());

            Mapper.CreateMap<LibraryCatalogSaveRequest, LibraryCatalog>()
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.DocumentId, opt => opt.Ignore())
                .ForMember(dst => dst.IsUploaded, opt => opt.Ignore())
                .ForMember(dst => dst.MarkDeleted, opt => opt.Ignore())
                .ForMember(dst => dst.Company, opt => opt.Ignore())
                .ForMember(dst => dst.LibraryCatalogAuthors, opt => opt.Ignore())
                .ForMember(dst => dst.LibraryCatalogInformations, opt => opt.Ignore())
                .ForMember(dst => dst.LibraryCatalogLogs, opt => opt.Ignore())
                .ForMember(dst => dst.LibraryCatalogKeywords, opt => opt.Ignore())
                .ForMember(dst => dst.LibraryCatalogUrls, opt => opt.Ignore())
                .ForSourceMember(src => src.Id, scr => scr.Ignore())
                .ForSourceMember(src => src.Authors, scr => scr.Ignore())
                .ForSourceMember(src => src.Keywords, scr => scr.Ignore())
                .ForSourceMember(src => src.LibraryCatalogUrls, scr => scr.Ignore())
                .ForSourceMember(src => src.Action, scr => scr.Ignore())
                .ForSourceMember(src => src.ActionByUserId, scr => scr.Ignore())
                .ForMember(dst => dst.LibraryCatalogLawAreas, opt => opt.Ignore())
                .ForMember(dst => dst.LibraryCatalogTopicMappings, opt => opt.Ignore())
                .ForMember(dst => dst.AddedBy, opt => opt.Ignore())
                .ForMember(dst => dst.Timestamp, opt => opt.Ignore());

            Mapper.CreateMap<LibraryCatalogUrlDTO, LibraryCatalogUrl>()
                .ForSourceMember(src => src.Id, scr => scr.Ignore())
                .ForSourceMember(src => src.LibraryCatalogId, scr => scr.Ignore())
                .ForSourceMember(src => src.LibraryCatalog, scr => scr.Ignore());
        }

        /// <summary>
        /// Configures the library navigation mapping.
        /// </summary>
        private static void ConfigureLibraryNavigationMapping()
        {
            Mapper.CreateMap<NavigationItem, DigibiebNavigationItem>()
                .ForMember(src => src.NavigationType, opt => opt.Ignore());

            Mapper.CreateMap<NavigationGroup, DigibiebNavigationGroup>();
            Mapper.CreateMap<DigibiebNavigationItem, NavigationItem>()
                .ForSourceMember(src => src.NavigationType, opt => opt.Ignore());
            Mapper.CreateMap<DigibiebNavigationGroup, NavigationGroup>();
        }

        /// <summary>
        /// Configures the Nps feedback campaign mapping.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureNpsFeedbackCampaignMapping()
        {
            Mapper.CreateMap<CampaignData, NpsFeedbackCampaign>()
                .ForMember(dst => dst.CampaignDate, opt => opt.MapFrom(src => src.AddedDate))
                .ForMember(dst => dst.Contact, opt => opt.MapFrom(src => src.ContactInfo))
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.AppUser, opt => opt.Ignore())
                .ForMember(dst => dst.Company, opt => opt.Ignore())
                .ForMember(dst => dst.FeedbackCampaign, opt => opt.Ignore())
                .ForMember(dst => dst.FeedbackMailSentOn, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanyName, scr => scr.Ignore())
                .ForSourceMember(src => src.UserName, scr => scr.Ignore())
                .ForMember(dst => dst.NpsFeedbackCampaignDrivers, opt => opt.Ignore())
                .ForSourceMember(src => src.SurveyDrivers, opt => opt.Ignore());

            Mapper.CreateMap<NpsFeedbackCampaign, CampaignData>()
                .ForMember(dst => dst.AddedDate, opt => opt.MapFrom(src => src.CampaignDate))
                .ForMember(dst => dst.ContactInfo, opt => opt.MapFrom(src => src.Contact))
                .ForMember(dst => dst.CompanyName, scr => scr.Ignore())
                .ForMember(dst => dst.UserName, scr => scr.Ignore())
                .ForSourceMember(src => src.Id, opt => opt.Ignore())
                .ForSourceMember(src => src.FeedbackCampaign, opt => opt.Ignore())
                .ForSourceMember(src => src.AppUser, opt => opt.Ignore())
                .ForSourceMember(src => src.Company, opt => opt.Ignore())
                .ForSourceMember(src => src.NpsFeedbackCampaignDrivers, opt => opt.Ignore())
                .ForSourceMember(src => src.SendFeedbackMail, scr => scr.Ignore())
                .ForSourceMember(src => src.FeedbackMailSentOn, scr => scr.Ignore())
                .ForMember(dst => dst.SurveyDrivers, opt => opt.Ignore())
                .ForMember(dst => dst.Contact, opt => opt.Ignore());

            Mapper.CreateMap<NpsFeedbackCampaignDTO, CampaignData>()
                .ForMember(dst => dst.AddedDate, opt => opt.MapFrom(src => src.CampaignDate))
                .ForMember(dst => dst.ContactInfo, opt => opt.MapFrom(src => src.Contact))
                .ForSourceMember(src => src.Id, opt => opt.Ignore())
                .ForSourceMember(src => src.FeedbackCampaign, opt => opt.Ignore())
                .ForSourceMember(src => src.AppUser, opt => opt.Ignore())
                .ForSourceMember(src => src.Company, opt => opt.Ignore())
                .ForMember(dst => dst.SurveyDrivers, opt => opt.Ignore())
                .ForMember(dst => dst.Contact, opt => opt.Ignore());

            Mapper.CreateMap<NpsFeedbackCampaignDriver, NpsFeedbackCampaignDriverMetadata>()
                .ForSourceMember(src => src.Id, opt => opt.Ignore())
                .ForSourceMember(src => src.NpsFeedbackCampaign, opt => opt.Ignore())
                .ForSourceMember(src => src.NpsFeedbackCampaignId, opt => opt.Ignore());

            Mapper.CreateMap<NpsFeedbackCampaignDriverMetadata, NpsFeedbackCampaignDriver>()
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.NpsFeedbackCampaign, opt => opt.Ignore())
                .ForMember(dst => dst.NpsFeedbackCampaignId, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the nps feedback campaign statistic mapping.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureNpsFeedbackCampaignStatisticMapping()
        {
            Mapper.CreateMap<CompanyNetPromoterScoreData, NpsFeedbackCampaignStatistic>()
                .ForMember(dst => dst.PassiveScore, opt => opt.MapFrom(src => src.Passives))
                .ForMember(dst => dst.PromoterScore, opt => opt.MapFrom(src => src.Promoters))
                .ForMember(dst => dst.DetractorScore, opt => opt.MapFrom(src => src.Detractors))
                .ForMember(dst => dst.ResponseCount, opt => opt.MapFrom(src => src.Responses))
                .ForMember(dst => dst.Impression, opt => opt.MapFrom(src => src.Impressions))
                .ForMember(dst => dst.Nps, opt => opt.MapFrom(src => src.Score))
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.Company, opt => opt.Ignore())
                .ForMember(dst => dst.FeedbackCampaign, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanyName, scr => scr.Ignore())
                .ForSourceMember(src => src.ResponseRate, scr => scr.Ignore());

            Mapper.CreateMap<NpsFeedbackCampaignStatistic, CompanyNetPromoterScoreData>()
                .ForMember(dst => dst.Passives, opt => opt.MapFrom(src => src.PassiveScore))
                .ForMember(dst => dst.Promoters, opt => opt.MapFrom(src => src.PromoterScore))
                .ForMember(dst => dst.Detractors, opt => opt.MapFrom(src => src.DetractorScore))
                .ForMember(dst => dst.Responses, opt => opt.MapFrom(src => src.ResponseCount))
                .ForMember(dst => dst.Impressions, opt => opt.MapFrom(src => src.Impression))
                .ForMember(dst => dst.Score, opt => opt.MapFrom(src => src.Nps))
                .ForMember(src => src.CompanyName, scr => scr.Ignore())
                .ForMember(src => src.ResponseRate, scr => scr.Ignore())
                .ForSourceMember(dst => dst.FeedbackCampaignId, opt => opt.Ignore())
                .ForSourceMember(dst => dst.Id, opt => opt.Ignore())
                .ForSourceMember(dst => dst.Company, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the dossier response.
        /// </summary>
        private static void ConfigureDossierResponse()
        {
            Mapper.CreateMap<DossierDTO, ChangeDossierResponse>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.OwnerId, opt => opt.MapFrom(src => src.UserID))
                .ForMember(dest => dest.Remarks, opt => opt.MapFrom(src => src.Remarks));
        }

        /// <summary>
        /// Configures the newsletter request.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureNewsletterRequest()
        {
            Mapper.CreateMap<NewsletterDistributionRequest, Data.Entity.Dossier>()
                .ForMember(dest => dest.ID, opt => opt.MapFrom(src => src.NewsletterId))
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.UserID, opt => opt.Ignore())
                .ForMember(dest => dest.LastChangedDate, opt => opt.Ignore())
                .ForMember(dest => dest.Type, opt => opt.Ignore())
                .ForMember(dest => dest.IsPublic, opt => opt.Ignore())
                .ForMember(dest => dest.AppUser, opt => opt.Ignore())
                .ForMember(dest => dest.MarkDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.DateCreated, opt => opt.Ignore())
                .ForMember(dest => dest.SendNotification, opt => opt.Ignore())
                .ForMember(dest => dest.CompanyAccessRights, opt => opt.Ignore())
                .ForMember(dest => dest.SiteID, opt => opt.Ignore())
                .ForMember(dest => dest.LastNewsletterSentOn, opt => opt.Ignore())
                .ForMember(dest => dest.NewsletterDistributionListType, opt => opt.Ignore())
                .ForMember(dest => dest.EnableSharingWithExternalCompany, opt => opt.Ignore())
                .ForMember(dest => dest.ParentNewsletterId, opt => opt.Ignore())
                .ForMember(dest => dest.ArchiveCreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.DossierType, opt => opt.Ignore())
                .ForMember(dest => dest.AppUser1, opt => opt.Ignore())
                .ForMember(dest => dest.Dossier1, opt => opt.Ignore())
                .ForMember(dest => dest.Dossier2, opt => opt.Ignore())
                .ForMember(dest => dest.SiteInformation, opt => opt.Ignore())
                .ForMember(dest => dest.DossierDocs, opt => opt.Ignore())
                .ForMember(dest => dest.DossierHeaderAlertMappings, opt => opt.Ignore())
                .ForMember(dest => dest.DossierTagMappings, opt => opt.Ignore())
                .ForMember(dest => dest.HomepageTemplateDossiers, opt => opt.Ignore())
                .ForMember(dest => dest.NewsletterRecipients, opt => opt.Ignore())
                .ForMember(dest => dest.NewsletterRecipientDepts, opt => opt.Ignore())
                .ForMember(dest => dest.SharedDossiers, opt => opt.Ignore())
                .ForMember(dest => dest.IsDefaultNotesDossier, opt => opt.Ignore())
                .ForMember(dest => dest.Remarks, opt => opt.Ignore())
                .ForSourceMember(dest => dest.CompanyId, opt => opt.Ignore())
                .ForMember(dest => dest.SubscribeFrom, opt => opt.MapFrom(src => src.SubscribeFrom))
                .ForMember(dest => dest.SubscriptionFrequency, opt => opt.MapFrom(src => src.SubscriptionType))
                .ForMember(dest => dest.NewsletterExternalRecipients, opt => opt.Ignore())
                .ForMember(dest => dest.UseBccToSendNewsletter, opt => opt.MapFrom(src => src.UseBccToSendNewsletter))
                .ForMember(dest => dest.DeletedOn, opt => opt.Ignore())
                .ForMember(dest => dest.IsAllowDeletionAfterNewsletterSent, opt => opt.MapFrom(src => src.IsAllowDeletionAfterNewsletterSent));
        }

        /// <summary>
        /// Configures the awareness sent request.
        /// </summary>
        public static void ConfigureAwarenessSentRequest()
        {
            Mapper.CreateMap<AwarenessSentRequest, AwarenessSentDTO>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ViewId, opt => opt.Ignore())
                .ForMember(dest => dest.TimeSent, opt => opt.Ignore())
                .ForMember(dest => dest.DateCreated, opt => opt.Ignore());

            Mapper.CreateMap<AwarenessSentDTO, AwarenessSent>()
                .ForSourceMember(dst => dst.AllowAutoCreate, opt => opt.Ignore())
                .ForSourceMember(dst => dst.IsBookshelfAndDossierAlert, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the catalog on homepage request.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureCatalogOnHomepageRequest()
        {
            Mapper.CreateMap<HomepageCatalogRequest, HomepageLibraryCatalog>()
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.AppUser, opt => opt.Ignore())
                .ForMember(dst => dst.DocumentId, opt => opt.MapFrom(src => src.DocumentId))
                .ForMember(dst => dst.IsPinned, opt => opt.MapFrom(src => src.IsPinned))
                .ForMember(dst => dst.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted))
                .ForMember(dst => dst.ModifiedDate, opt => opt.MapFrom(src => src.ModifiedDate))
                .ForSourceMember(dst => dst.Department, opt => opt.Ignore())
                .ForSourceMember(dst => dst.FunctionArea, opt => opt.Ignore())
                .ForMember(dst => dst.UserId, opt => opt.MapFrom(src => src.UserId));

            Mapper.CreateMap<LibraryCatalogDTO, HomepageCatalogResponse>()
                .ForMember(dst => dst.DocumentId, opt => opt.MapFrom(src => src.DocumentId))
                .ForMember(dst => dst.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dst => dst.DocumentType, opt => opt.MapFrom(src => src.DocumentType))
                .ForMember(dst => dst.Publisher, opt => opt.MapFrom(src => src.Publisher))
                .ForMember(dst => dst.IsPinned, opt => opt.Ignore())
                .ForMember(dst => dst.ModifiedDate, opt => opt.Ignore());

            Mapper.CreateMap<PinnedUnpinnedCatalogFromHomepageRequest, HomepageLibraryCatalog>()
                .ForSourceMember(dst => dst.FunctionArea, opt => opt.Ignore())
                .ForSourceMember(dst => dst.Department, opt => opt.Ignore())
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.ModifiedDate, opt => opt.Ignore())
                .ForMember(dst => dst.AppUser, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the help center automatic complete list mapping.
        /// </summary>
        private static void ConfigureHelpCenterAutoCompleteListMapping()
        {
            Mapper.CreateMap<HelpCenterAutoCompleteDTO, HelpCenterAutoCompleteData>();
        }

        /// <summary>
        /// Configures the knowhow customer integration mapping.
        /// </summary>
        private static void ConfigureKnowhowCustomerIntegrationMapping()
        {
            Mapper.CreateMap<KnowhowCustomerIntegrationData, KnowhowCustomerIntegration>()
                .ForMember(dst => dst.KnowhowLibrarySystem, opt => opt.Ignore())
                .ForMember(dst => dst.BillingEmailAddress, opt => opt.Ignore())
                .ForMember(dst => dst.BillingMethod, opt => opt.Ignore())
                .ForMember(dst => dst.MetadataDeliveryFormat, opt => opt.Ignore())
                .ForMember(dst => dst.KnowhowCustomer, opt => opt.Ignore())
                .ForSourceMember(dst => dst.LibrarySystemName, opt => opt.Ignore())
                .ForSourceMember(dst => dst.Operation, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the general report.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureGeneralReport()
        {
            Mapper.CreateMap<GeneralReportRequest, NpsDashboardRequest>()
                .ForMember(dst => dst.CompanyId, opt => opt.Ignore())
                .ForMember(dst => dst.CustomerSegmentId, opt => opt.Ignore())
                .ForMember(dst => dst.Limit, opt => opt.Ignore())
                .ForMember(dst => dst.UserId, opt => opt.Ignore())
                .ForMember(dst => dst.IsCompanyAdmin, opt => opt.Ignore())
                .ForMember(dst => dst.UniqueId, opt => opt.Ignore())
                .ForMember(dst => dst.IsSalesGeneralReportRequest, opt => opt.Ignore())
                .ForSourceMember(dst => dst.SubSiteId, opt => opt.Ignore())
                .ForSourceMember(dst => dst.ApplicationId, opt => opt.Ignore())
                .ForSourceMember(dst => dst.ReportOption, opt => opt.Ignore())
                .ForSourceMember(dst => dst.IsApplyUniqueUser, opt => opt.Ignore())
                .ForSourceMember(dst => dst.EventId, opt => opt.Ignore())
                .ForSourceMember(dst => dst.SearchTypeId, opt => opt.Ignore())
                .ForSourceMember(dst => dst.AccountManagers, opt => opt.Ignore())
                .ForSourceMember(dst => dst.StartOffset, opt => opt.Ignore())
                .ForSourceMember(dst => dst.PageSize, opt => opt.Ignore())
                .ForSourceMember(dst => dst.CustomerSegmentUnitIds, opt => opt.Ignore())
                .ForSourceMember(dst => dst.AccountManagers, opt => opt.Ignore());

            Mapper.CreateMap<NetPromoterScoreChartResponse, GeneralReportData>()
                .ForMember(dst => dst.Applications, opt => opt.Ignore())
                .ForMember(dst => dst.SubSiteInformation, opt => opt.Ignore())
                .ForMember(dst => dst.CustomerSegmentItems, opt => opt.Ignore())
                .ForMember(dst => dst.Companies, opt => opt.Ignore())
                .ForMember(dst => dst.Charts, opt => opt.Ignore())
                .ForMember(dst => dst.UniqueUsers, opt => opt.Ignore())
                .ForMember(dst => dst.PreviousYearChartData, opt => opt.Ignore())
                .ForMember(dst => dst.CustomerSegmentUnitItems, opt => opt.Ignore())
                .ForMember(dst => dst.TotalRows, opt => opt.Ignore())
                .ForMember(dst => dst.PreviousYearScores, opt => opt.Ignore())
                .ForSourceMember(dst => dst.TotalScore, opt => opt.Ignore())
                .ForSourceMember(dst => dst.Responses, opt => opt.Ignore())
                .ForSourceMember(dst => dst.ReportPeriodType, opt => opt.Ignore())
                .ForSourceMember(dst => dst.Promoters, opt => opt.Ignore())
                .ForSourceMember(dst => dst.Passives, opt => opt.Ignore())
                .ForSourceMember(dst => dst.Detractors, opt => opt.Ignore())
                .ForSourceMember(dst => dst.IsResponse, opt => opt.Ignore());

            Mapper.CreateMap<GeneralReportRequest, UserVisitReportRequest>()
                .ForMember(dst => dst.ReportOption, opt => opt.Ignore())
                .ForSourceMember(dst => dst.EventId, opt => opt.Ignore())
                .ForSourceMember(dst => dst.SearchTypeId, opt => opt.Ignore())
                .ForSourceMember(dst => dst.AccountManagers, opt => opt.Ignore())
                .ForSourceMember(dst => dst.StartOffset, opt => opt.Ignore())
                .ForSourceMember(dst => dst.PageSize, opt => opt.Ignore())
                .ForSourceMember(dst => dst.CustomerSegmentUnitIds, opt => opt.Ignore())
                .ForSourceMember(dst => dst.AccountManagers, opt => opt.Ignore());

            Mapper.CreateMap<Model.BusinessModel.Reports.VisitUsageReportData, GeneralReportData>()
                .ForMember(dst => dst.Applications, opt => opt.Ignore())
                .ForMember(dst => dst.SubSiteInformation, opt => opt.Ignore())
                .ForMember(dst => dst.CustomerSegmentItems, opt => opt.Ignore())
                .ForMember(dst => dst.Companies, opt => opt.Ignore())
                .ForMember(dst => dst.UniqueUsers, opt => opt.MapFrom(scr => scr.UniqueUserData))
                .ForMember(dst => dst.Charts, opt => opt.MapFrom(scr => scr.ChartData))
                .ForMember(dst => dst.CustomerSegmentUnitItems, opt => opt.Ignore())
                .ForMember(dst => dst.TotalRows, opt => opt.Ignore())
                .ForMember(dst => dst.Scores, opt => opt.Ignore())
                .ForMember(dst => dst.PreviousYearScores, opt => opt.Ignore())
                .ForSourceMember(dst => dst.Applications, opt => opt.Ignore())
                .ForSourceMember(dst => dst.SubSiteInformation, opt => opt.Ignore())
                .ForSourceMember(dst => dst.TotalSearchType, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the wolters kluwer deviation report.
        /// </summary>
        private static void ConfigureWoltersKluwerDeviationReport()
        {
            Mapper.CreateMap<CompanyAccessDTO, CompanyAccessRight>()
                .ForMember(dst => dst.SubSiteId, opt => opt.MapFrom(scr => scr.SiteID))
                .ForMember(dst => dst.Operation, opt => opt.Ignore());

            Mapper.CreateMap<CompanyAccessDTO, CompanyAccess>()
                .ForSourceMember(dst => dst.PublicationTitleName, opt => opt.Ignore())
                .ForSourceMember(dst => dst.CompanyName, opt => opt.Ignore())
                .ForSourceMember(dst => dst.DisplayCode, opt => opt.Ignore())
                .ForSourceMember(dst => dst.PublisherName, opt => opt.Ignore());

        }

        /// <summary>
        /// Configures the alert preview mapping.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureAlertPreviewMapping()
        {
            Mapper.CreateMap<Awareness.Data.AlertDataRowToObjectModel, AlertPreviewResponse>()
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.SharingTypeId, src => src.MapFrom(x => x.SharingTypeId))
                .ForMember(dst => dst.SharingType, opt => opt.Ignore())
                .ForMember(dst => dst.IsEditableNote, opt => opt.Ignore())
                .ForMember(dst => dst.AlertInfo, opt => opt.Ignore())
                .ForMember(dst => dst.IsSubscribedForEmail, opt => opt.Ignore())
                .ForMember(dst => dst.ShowChangeOwner, opt => opt.Ignore())
                .ForMember(dst => dst.SharedUsers, opt => opt.Ignore())
                .ForMember(dst => dst.ShowSeparateCcMessage, opt => opt.Ignore())
                .ForMember(dst => dst.CompanyAccessRights, opt => opt.Ignore())
                .ForMember(dst => dst.LastViewId, opt => opt.Ignore())
                .ForMember(dst => dst.ShowEditTag, opt => opt.Ignore())
                .ForMember(dst => dst.ShowEmailOnOff, opt => opt.Ignore())
                .ForMember(dst => dst.ShowAllResults, opt => opt.Ignore())
                .ForMember(dst => dst.ShowNewResults, opt => opt.Ignore())
                .ForMember(dst => dst.ShowChangeSearchLink, opt => opt.Ignore())
                .ForMember(dst => dst.ShowAlertOnHomepage, opt => opt.Ignore())
                .ForMember(dst => dst.ShowDeleteAlertLink, opt => opt.Ignore())
                .ForMember(dst => dst.IsSharedAlert, opt => opt.Ignore())
                .ForMember(dst => dst.Status, opt => opt.Ignore())
                .ForMember(dst => dst.SharedUserCountWithAnotherCompany, opt => opt.Ignore())
                .ForMember(dst => dst.ShowMoreLink, opt => opt.Ignore())
                .ForMember(dst => dst.SentAlertsInfo, opt => opt.Ignore())
                .ForMember(dst => dst.Tags, opt => opt.Ignore())
                .ForMember(dst => dst.AdvanceFilters, opt => opt.Ignore())
                .ForMember(dst => dst.TotalAwarenessSent, opt => opt.Ignore())
                .ForSourceMember(dst => dst.SearchInfoXml, opt => opt.Ignore())
                .ForSourceMember(dst => dst.IsSeparateCc, opt => opt.Ignore())
                .ForSourceMember(dst => dst.EmailText, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the company language access.
        /// </summary>
        private static void ConfigureCompanyLanguageAccess()
        {
            Mapper.CreateMap<CompanyLanguageAccessDTO, Model.BusinessModel.Company.CompanyLanguageAccess>()
                .ForMember(dst => dst.IsAccess, opt => opt.Ignore());

            Mapper.CreateMap<Model.BusinessModel.Company.CompanyLanguageAccess, Data.Entity.CompanyLanguageAccess>()
                .ForSourceMember(dst => dst.IsAccess, opt => opt.Ignore())
                .ForSourceMember(dst => dst.Name, opt => opt.Ignore())
                .ForSourceMember(dst => dst.CultureCode, opt => opt.Ignore())
                .ForMember(dst => dst.Company, opt => opt.Ignore())
                .ForMember(dst => dst.Language, opt => opt.Ignore())
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.DateAdded, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the performance module mapping.
        /// </summary>
        private static void ConfigurePerformanceModuleMapping()
        {
            Mapper.CreateMap<PerformanceMetric, Model.BusinessModel.Performance.PerformanceMetric>()
                .ForSourceMember(dst => dst.PerformanceMetricDetails, opt => opt.Ignore());
            Mapper.CreateMap<Model.BusinessModel.Performance.PerformanceMetricDetailResponse, PerformanceMetricDetail>()
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.PerformanceMetric, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the library catalog topic mapping.
        /// </summary>
        private static void ConfigureLibraryCatalogTopicMapping()
        {
            Mapper.CreateMap<LibraryCatalogTopicRequest, Data.Entity.LibraryCatalogTopic>()
                .ForMember(dst => dst.Company, opt => opt.Ignore())
                .ForSourceMember(src => src.StartOffset, opt => opt.Ignore())
                .ForMember(src => src.Id, opt => opt.MapFrom(dst => dst.TopicId));
            Mapper.CreateMap<LibraryCatalogTopicDTO, Model.BusinessModel.Library.LibraryCatalogTopic>()
                .ForSourceMember(src => src.Company, opt => opt.Ignore())
                .ForSourceMember(src => src.AddedOn, opt => opt.Ignore())
                .ForMember(src => src.TopicId, opt => opt.MapFrom(dst => dst.Id));
        }

        /// <summary>
        /// Configures the search report.
        /// </summary>
        private static void ConfigureSearchReport()
        {
            Mapper.CreateMap<SearchReportRequest, ExportSearchReportEvent>();
            Mapper.CreateMap<ExportSearchReportEvent, SearchReportRequest>();
            Mapper.CreateMap<ExportSearchReportEvent, SearchReportResponse>()
                .ForSourceMember(src => src.CompanyIds, opt => opt.Ignore())
                .ForSourceMember(src => src.SubSiteId, opt => opt.Ignore())
                .ForSourceMember(src => src.StartDate, opt => opt.Ignore())
                .ForSourceMember(src => src.EndDate, opt => opt.Ignore())
                .ForSourceMember(src => src.ApplicationId, opt => opt.Ignore())
                .ForSourceMember(src => src.DisplayLimit, opt => opt.Ignore())
                .ForSourceMember(src => src.IsApplyUniqueUser, opt => opt.Ignore())
                .ForSourceMember(src => src.IsApplySearchPerformance, opt => opt.Ignore())
                .ForSourceMember(src => src.UserId, opt => opt.Ignore())
                .ForMember(dst => dst.SubSite, opt => opt.Ignore())
                .ForMember(dst => dst.ApplicationType, opt => opt.Ignore())
                .ForMember(dst => dst.Customers, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the application usage report.
        /// </summary>
        private static void ConfigureApplicationUsageReport()
        {
            Mapper.CreateMap<Model.BusinessModel.Reports.ApplicationUsageReportRequest, ExportClassicApplicationUsageReportEvent>();
            Mapper.CreateMap<ExportClassicApplicationUsageReportEvent, Model.BusinessModel.Reports.ApplicationUsageReportRequest>();
        }

        /// <summary>
        /// Configures the source usage report.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureSourceUsageReport()
        {
            Mapper.CreateMap<Model.BusinessModel.Reports.SourceUsageReportRequest, ExportClassicSourceUsageReportEvent>();
            Mapper.CreateMap<ExportClassicSourceUsageReportEvent, Model.BusinessModel.Reports.SourceUsageReportRequest>();
            Mapper.CreateMap<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest, ExportSourceUsageReportEvent>();
            Mapper.CreateMap<ExportSourceUsageReportEvent, Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>();
            Mapper.CreateMap<ExportSourceUsageReportEvent, Model.BusinessModel.Reports.SourceUsage.SourceUsageReportResponse>()
                .ForSourceMember(src => src.CompanyIds, opt => opt.Ignore())
                .ForSourceMember(src => src.SubSiteId, opt => opt.Ignore())
                .ForSourceMember(src => src.StartDate, opt => opt.Ignore())
                .ForSourceMember(src => src.EndDate, opt => opt.Ignore())
                .ForSourceMember(src => src.ApplicationId, opt => opt.Ignore())
                .ForSourceMember(src => src.IsApplyUniqueUser, opt => opt.Ignore())
                .ForSourceMember(src => src.UserId, opt => opt.Ignore())
                .ForSourceMember(src => src.CustomerSegmentIds, opt => opt.Ignore())
                .ForSourceMember(src => src.CustomerSegmentUnitIds, opt => opt.Ignore())
                .ForMember(dst => dst.SubSite, opt => opt.Ignore())
                .ForMember(dst => dst.ApplicationType, opt => opt.Ignore())
                .ForMember(dst => dst.Customers, opt => opt.Ignore())
                .ForMember(dst => dst.CustomerSegmentNames, opt => opt.Ignore())
                .ForMember(dst => dst.CustomerSegmentUnitNames, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the academic bookshop.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        private static void ConfigureAcademicBookshop()
        {
            Mapper.CreateMap<BookshopBasket, Basket>()
                .ForMember(dst => dst.Products, opt => opt.Ignore())
                .ForMember(dst => dst.ServiceStatus, opt => opt.Ignore())
                .ForMember(dst => dst.ProductCount, opt => opt.Ignore())
                .ForMember(dst => dst.IntershopOrderId, opt => opt.Ignore())
                .ForMember(dst => dst.CustomerOrderReference, opt => opt.Ignore())
                .ForMember(dst => dst.BookshopOrderId, opt => opt.Ignore());

            Mapper.CreateMap<BookshopBasketItem, Product>()
                .ForMember(dst => dst.IsNotAvailableForSale, opt => opt.Ignore())
                .ForMember(dst => dst.IsNotAvailableInShop, opt => opt.Ignore());

            Mapper.CreateMap<Product, BookshopBasketItem>()
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.BookshopBasketId, opt => opt.Ignore())
                .ForMember(dst => dst.DateAdded, opt => opt.Ignore())
                .ForMember(dst => dst.BookshopBasket, opt => opt.Ignore())
                .ForSourceMember(dst => dst.HasDiscount, opt => opt.Ignore())
                .ForSourceMember(dst => dst.IsNotAvailableForSale, opt => opt.Ignore())
                .ForSourceMember(dst => dst.IsNotAvailableInShop, opt => opt.Ignore());

            Mapper.CreateMap<Basket, BookshopOrder>()
                .ForMember(dst => dst.PaymentProviderId, opt => opt.Ignore())
                .ForMember(dst => dst.PaymentProviderName, opt => opt.Ignore())
                .ForMember(dst => dst.EmailAddress, opt => opt.Ignore())
                .ForMember(dst => dst.Status, opt => opt.Ignore())
                .ForMember(dst => dst.OrderDate, opt => opt.Ignore())
                .ForMember(dst => dst.IsConfirmedByIntershop, opt => opt.Ignore())
                .ForMember(dst => dst.IntershopConfirmedOn, opt => opt.Ignore())
                .ForMember(dst => dst.BookshopOrderItems, opt => opt.Ignore())
                .ForMember(dst => dst.BookshopPaymentCallbackTrackers, opt => opt.Ignore())
                .ForMember(dst => dst.OrderType, opt => opt.Ignore())
                .ForMember(dst => dst.IntershopOrderStatus, opt => opt.Ignore())
                .ForMember(dst => dst.UniversityUserType, opt => opt.Ignore());

            Mapper.CreateMap<BookshopBasketItem, Data.Entity.BookshopOrderItem>()
                .ForMember(dst => dst.BookshopOrderId, opt => opt.Ignore())
                .ForMember(dst => dst.BookshopOrder, opt => opt.Ignore());

            Mapper.CreateMap<Basket, Model.BusinessModel.AcademicBookshop.BookshopBasket>()
                .ForMember(dst => dst.StatusCode, opt => opt.MapFrom(src => src.ServiceStatus))
                .ForMember(dst => dst.BookshopBasketItems, opt => opt.MapFrom(src => src.Products))
                .ForSourceMember(src => src.Id, opt => opt.Ignore())
                .ForSourceMember(src => src.UserId, opt => opt.Ignore())
                .ForSourceMember(src => src.Token, opt => opt.Ignore())
                .ForSourceMember(src => src.IntershopBasketId, opt => opt.Ignore())
                .ForSourceMember(src => src.ExpiresAt, opt => opt.Ignore())
                .ForSourceMember(src => src.DateCreated, opt => opt.Ignore())
                .ForSourceMember(src => src.DateModified, opt => opt.Ignore())
                .ForSourceMember(src => src.IntershopOrderId, opt => opt.Ignore())
                .ForSourceMember(src => src.CustomerOrderReference, opt => opt.Ignore())
                .ForSourceMember(src => src.BookshopOrderId, opt => opt.Ignore());

            Mapper.CreateMap<Product, Model.BusinessModel.AcademicBookshop.BookshopBasketItem>()
                .ForMember(dst => dst.ProductTitle, opt => opt.MapFrom(src => src.ProductName))
                .ForMember(dst => dst.Isbn, opt => opt.MapFrom(src => src.ProductId))
                .ForSourceMember(src => src.TaxPercentage, opt => opt.Ignore())
                .ForSourceMember(src => src.Quantity, opt => opt.Ignore())
                .ForSourceMember(src => src.DocumentId, opt => opt.Ignore())
                .ForMember(dst => dst.IsNotAvailableForPurchase, opt => opt.Ignore());

            Mapper.CreateMap<BookshopTransactionReportRequest, Data.Repository.AcademicBookshop.BookshopReportRequest>();

            Mapper.CreateMap<BookshopOrder, BookshopOrderDetails>()
                .ForMember(dst => dst.OrderNumber, opt => opt.MapFrom(src => src.CustomerOrderReference))
                .ForMember(dst => dst.ToEmailAddress, opt => opt.MapFrom(src => src.EmailAddress))
                .ForMember(dst => dst.ShowPermalink, opt => opt.Ignore())
                .ForMember(dst => dst.OrderStatus, opt => opt.Ignore());

            Mapper.CreateMap<Data.Entity.BookshopOrderItem, BookshopOrderItem>()
                .ForMember(dst => dst.ProductTitle, opt => opt.MapFrom(src => src.ProductName))
                .ForMember(dst => dst.Isbn, opt => opt.MapFrom(src => src.ProductId));

            Mapper.CreateMap<Data.Entity.BookshopOrderItem, Model.BusinessModel.AcademicBookshop.BookshopOrderItem>()
                .ForMember(dst => dst.Authors, opt => opt.MapFrom(src => src.Authors))
                .ForMember(dst => dst.Isbn, opt => opt.MapFrom(src => src.ProductId));
            Mapper.CreateMap<BookshopOrder, Model.BusinessModel.AcademicBookshop.BookshopOrder>()
                .ForMember(dst => dst.StatusCode, opt => opt.Ignore())
                .ForMember(dst => dst.OrderStatus, opt => opt.Ignore());

            Mapper.CreateMap<Model.BusinessModel.AcademicBookshop.BookshopOrderItem, BookshopOrderItem>()
                .ForMember(dst => dst.ProductTitle, opt => opt.MapFrom(src => src.ProductName));

            Mapper.CreateMap<Model.BusinessModel.AcademicBookshop.BookshopOrder, BookshopOrderDetails>()
                .ForMember(dst => dst.OrderNumber, opt => opt.MapFrom(src => src.CustomerOrderReference))
                .ForMember(dst => dst.ToEmailAddress, opt => opt.MapFrom(src => src.EmailAddress))
                .ForMember(dst => dst.ShowPermalink, opt => opt.Ignore());

            Mapper.CreateMap<BookshopTransactionReportRequest, ExportBookshopTransactionReportEvent>()
                .ForMember(dst => dst.IsScheduledReportRequest, opt => opt.Ignore())
                .ForMember(dst => dst.Email, opt => opt.Ignore())
                .ForMember(dst => dst.ScheduleName, opt => opt.Ignore())
                .ForMember(dst => dst.ScheduleType, opt => opt.Ignore());
            Mapper.CreateMap<ExportBookshopTransactionReportEvent, BookshopReportRequest>();

            Mapper.CreateMap<ExportBookshopReportEvent, BookshopReportDataRequest>();
            Mapper.CreateMap<BookshopReportDataRequest, ExportBookshopReportEvent>();

            Mapper.CreateMap<ExportBookshopTeacherQuestionnaireReportEvent, BookshopReportRequest>()
                .ForMember(dst => dst.UserId, opt => opt.Ignore())
                .ForMember(dst => dst.BookTitle, opt => opt.Ignore())
                .ForMember(dst => dst.Isbn, opt => opt.Ignore())
                .ForMember(dst => dst.TransactionId, opt => opt.Ignore())
                .ForMember(dst => dst.Statuses, opt => opt.Ignore());

            Mapper.CreateMap<ExportBookshopTransactionReportEvent, BookshopTransactionReportResponse>()
                .ForSourceMember(src => src.ExportedBy, opt => opt.Ignore())
                .ForSourceMember(src => src.StartDate, opt => opt.Ignore())
                .ForSourceMember(src => src.EndDate, opt => opt.Ignore())
                .ForSourceMember(src => src.StartOffset, opt => opt.Ignore())
                .ForSourceMember(src => src.PageSize, opt => opt.Ignore());

            Mapper.CreateMap<BookshopReportRequest, Data.Repository.AcademicBookshop.BookshopReportRequest>();
            Mapper.CreateMap<ExportBookshopReportEvent, BookshopReportScheduleResponse>()
                .ForSourceMember(src => src.ExportedBy, opt => opt.Ignore())
                .ForSourceMember(src => src.StartDate, opt => opt.Ignore())
                .ForSourceMember(src => src.EndDate, opt => opt.Ignore())
                .ForSourceMember(src => src.ReportType, opt => opt.Ignore())
                .ForSourceMember(src => src.IsScheduledReportRequest, opt => opt.Ignore())
                .ForSourceMember(src => src.Email, opt => opt.Ignore())
                .ForSourceMember(src => src.ScheduleName, opt => opt.Ignore())
                .ForSourceMember(src => src.ScheduleType, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanyIds, opt => opt.Ignore())
                .ForMember(dst => dst.Customers, opt => opt.Ignore());

            Mapper.CreateMap<BookshopTeacherQuestionnaireReportRequest, ExportBookshopTeacherQuestionnaireReportEvent>()
                .ForMember(dst => dst.IsScheduledReportRequest, opt => opt.Ignore())
                .ForMember(dst => dst.Email, opt => opt.Ignore())
                .ForMember(dst => dst.ScheduleName, opt => opt.Ignore())
                .ForMember(dst => dst.ScheduleType, opt => opt.Ignore());

            Mapper.CreateMap<ExportBookshopTeacherQuestionnaireReportEvent, BookshopTeacherQuestionnaireReportResponse>()
                .ForSourceMember(src => src.IsScheduledReportRequest, opt => opt.Ignore())
                .ForSourceMember(src => src.Email, opt => opt.Ignore())
                .ForSourceMember(src => src.ScheduleName, opt => opt.Ignore())
                .ForSourceMember(src => src.ScheduleType, opt => opt.Ignore());

        }

        /// <summary>
        /// Configures the batch job data.
        /// </summary>
        private static void ConfigureBatchJobRunDetail()
        {
            Mapper.CreateMap<BatchJobRunDetail, BatchJobRunData>()
                .ForMember(dst => dst.BatchJobCode, opt => opt.Ignore())
                .ForMember(dst => dst.FileName, opt => opt.Ignore())
                .ForMember(dst => dst.IsFileUploaded, opt => opt.Ignore())
                .ForMember(dst => dst.DisplayPath, opt => opt.Ignore());
            Mapper.CreateMap<BatchJobRunData, BatchJobRunDetail>()
                .ForMember(dst => dst.BatchJob, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the law conversion table.
        /// </summary>
        private static void ConfigureLawConversionTable()
        {
            Mapper.CreateMap<LawConversionExcelData, LawConversionImportEntry>();
            Mapper.CreateMap<SaveLawConversionRequest, LawConversionImportEntry>();
        }

        /// <summary>
        /// Configures the product overview report.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureProductOverviewReport()
        {
            Mapper.CreateMap<ProductOverviewReportRequest, ExportProductOverviewReportEvent>();
            Mapper.CreateMap<ExportProductOverviewReportEvent, ProductOverviewReportRequest>();
            Mapper.CreateMap<SourceAccessRightsChangeReportRequest, ExportSourceAccessRightsChangeReportEvent>();
            Mapper.CreateMap<ExportSourceAccessRightsChangeReportEvent, SourceAccessRightsChangeReportRequest>();
            Mapper.CreateMap<ExportProductOverviewReportEvent, ProductOverviewReportData>()
             .ForSourceMember(src => src.SubSiteId, opt => opt.Ignore())
             .ForSourceMember(src => src.ExportedBy, opt => opt.Ignore())
             .ForSourceMember(src => src.CompanyId, opt => opt.Ignore())
             .ForSourceMember(src => src.PageSize, opt => opt.Ignore())
             .ForSourceMember(src => src.StartOffset, opt => opt.Ignore())
             .ForSourceMember(src => src.IsCompanyAdmin, opt => opt.Ignore())
             .ForSourceMember(src => src.IsExportReport, opt => opt.Ignore())
             .ForMember(dst => dst.PublicationName, opt => opt.Ignore())
             .ForMember(dst => dst.PublisherName, opt => opt.Ignore())
             .ForMember(dst => dst.SubSite, opt => opt.Ignore())
             .ForMember(dst => dst.Customer, opt => opt.Ignore())
             .ForMember(dst => dst.SourceId, opt => opt.Ignore())
             .ForMember(dst => dst.Id, opt => opt.Ignore())
             .ForMember(dst => dst.SecondaryTitle, opt => opt.Ignore())
             .ForMember(dst => dst.Authors, opt => opt.Ignore())
             .ForMember(dst => dst.Isbn, opt => opt.Ignore())
             .ForMember(dst => dst.PublicationDate, opt => opt.Ignore())
             .ForMember(dst => dst.IssueYear, opt => opt.Ignore())
             .ForMember(dst => dst.IssueNumber, opt => opt.Ignore())
             .ForMember(dst => dst.Summary, opt => opt.Ignore())
             .ForMember(dst => dst.Permalink, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the teacher user.
        /// </summary>
        private static void ConfigureTeacherUser()
        {
            Mapper.CreateMap<UserDisciplineDTO, UserDisciplineData>();
        }

        /// <summary>
        /// Configures the document annotation.
        /// </summary>
        private static void ConfigureDocumentAnnotation()
        {
            Mapper.CreateMap<DocumentAnnotationRequest, DocumentAnnotation>()
                .ForMember(src => src.Id, scr => scr.Ignore())
                .ForMember(src => src.AppUser, scr => scr.Ignore())
                .ForMember(src => src.DateAdded, scr => scr.Ignore());
        }

        /// <summary>
        /// Configures the library report.
        /// </summary>
        private static void ConfigureLibraryReport()
        {
            Mapper.CreateMap<LibraryReportRequest, ExportLibraryBookTotalUsageReportEvent>();
            Mapper.CreateMap<ExportLibraryBookTotalUsageReportEvent, LibraryReportRequest>();

            Mapper.CreateMap<LibraryBookSalesStatisticsReportRequest, ExportLibraryBookSalesStatisticsReportEvent>();
            Mapper.CreateMap<ExportLibraryBookSalesStatisticsReportEvent, LibraryBookSalesStatisticsReportRequest>();

            Mapper.CreateMap<LibraryShopPurchaseReportRequest, ExportLibraryShopPurchaseReportEvent>();
            Mapper.CreateMap<ExportLibraryShopPurchaseReportEvent, LibraryShopPurchaseReportRequest>();

            Mapper.CreateMap<LibraryShopPurchaseReportRequest, Data.Repository.Publisher.Request.LibraryShopPurchaseReportRequest>();
            Mapper.CreateMap<Data.Repository.Publisher.Request.LibraryShopPurchaseReportRequest, LibraryShopPurchaseReportRequest>()
                .ForMember(dst => dst.UserId, opt => opt.Ignore());

            Mapper.CreateMap<LibraryBookSalesStatisticsReportRequest, Data.Repository.Publisher.Request.LibraryBookSalesStatisticsReportRequest>();
            Mapper.CreateMap<Data.Repository.Publisher.Request.LibraryBookSalesStatisticsReportRequest, LibraryBookSalesStatisticsReportRequest>()
                .ForMember(dst => dst.UserId, opt => opt.Ignore())
                .ForMember(dst => dst.PageSize, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the users report.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureUsersReport()
        {
            Mapper.CreateMap<UsersReportRequest, ExportUsersReportEvent>()
                .ForMember(dst => dst.IsScheduledReportRequest, opt => opt.Ignore())
                .ForMember(dst => dst.Email, opt => opt.Ignore())
                .ForMember(dst => dst.ScheduleName, opt => opt.Ignore())
                .ForMember(dst => dst.ScheduleType, opt => opt.Ignore());
            Mapper.CreateMap<ExportUsersReportEvent, UsersReportRequest>();
            Mapper.CreateMap<ExportUserActivityMetricsReportEvent, UserActivityReportRequest>();
        }

        /// <summary>
        /// Configures the NPS report.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureNpsReport()
        {
            Mapper.CreateMap<NpsReportRequest, ExportNpsReportEvent>();
            Mapper.CreateMap<ExportNpsReportEvent, NpsReportRequest>();
            Mapper.CreateMap<NpsReportRequest, NpsFeedbackCampaignReportRequest>()
                 .ForSourceMember(dst => dst.CustomerSegmentIds, opt => opt.Ignore())
                 .ForSourceMember(dst => dst.CustomerSegmentUnitIds, opt => opt.Ignore())
                 .ForSourceMember(dst => dst.ReportOption, opt => opt.Ignore())
                 .ForSourceMember(dst => dst.ReportPeriod, opt => opt.Ignore())
                 .ForSourceMember(dst => dst.UserId, opt => opt.Ignore())
                 .ForSourceMember(dst => dst.ReportName, opt => opt.Ignore())
                 .ForSourceMember(dst => dst.PageSize, opt => opt.Ignore())
                 .ForSourceMember(dst => dst.ReportPeriod, opt => opt.Ignore());

            Mapper.CreateMap<ExportNpsReportEvent, NpsReportScheduleResponse>()
                .ForSourceMember(src => src.StartDate, opt => opt.Ignore())
                .ForSourceMember(src => src.EndDate, opt => opt.Ignore())
                .ForSourceMember(src => src.IsScheduledReportRequest, opt => opt.Ignore())
                .ForSourceMember(src => src.Email, opt => opt.Ignore())
                .ForSourceMember(src => src.ScheduleName, opt => opt.Ignore())
                .ForSourceMember(src => src.ScheduleType, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanyIds, opt => opt.Ignore())
                .ForSourceMember(src => src.CustomerSegmentIds, opt => opt.Ignore())
                .ForSourceMember(src => src.CustomerSegmentUnitIds, opt => opt.Ignore())
                .ForSourceMember(src => src.PageSize, opt => opt.Ignore())
                .ForSourceMember(src => src.StartOffset, opt => opt.Ignore())
                .ForSourceMember(src => src.UserType, opt => opt.Ignore())
                .ForSourceMember(src => src.UsageType, opt => opt.Ignore())
                .ForMember(dst => dst.Customers, opt => opt.Ignore())
                .ForMember(dst => dst.CustomerSegmentNames, opt => opt.Ignore())
                .ForMember(dst => dst.CustomerSegmentUnitNames, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the wolters kluwer collections report.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureWoltersKluwerCollectionsReport()
        {
            Mapper.CreateMap<WoltersKluwerCollectionsReportRequest, ExportWoltersKluwerCollectionsReportEvent>();
            Mapper.CreateMap<ExportWoltersKluwerCollectionsReportEvent, WoltersKluwerCollectionsReportRequest>();
            Mapper.CreateMap<PublicationTitleDTO, Model.BusinessModel.Reports.PublicationTitlesData>()
                 .ForMember(dst => dst.PublicationName, opt => opt.MapFrom(dst => dst.Name))
                 .ForMember(dst => dst.PublicationId, opt => opt.MapFrom(dst => dst.ID));
            Mapper.CreateMap<ExportWoltersKluwerCollectionsReportEvent, WoltersKluwerCollectionsReportData>()
             .ForSourceMember(src => src.SubSiteId, opt => opt.Ignore())
             .ForSourceMember(src => src.ExportedBy, opt => opt.Ignore())
             .ForSourceMember(src => src.CompanyId, opt => opt.Ignore())
             .ForSourceMember(src => src.PageNumber, opt => opt.Ignore())
             .ForSourceMember(src => src.IsCompanyAdministrator, opt => opt.Ignore())
             .ForSourceMember(src => src.PublicationTitleId, opt => opt.Ignore())
             .ForSourceMember(src => src.IsExportReport, opt => opt.Ignore())
             .ForMember(dst => dst.Publication, opt => opt.Ignore())
             .ForMember(dst => dst.CollectionName, opt => opt.Ignore())
             .ForMember(dst => dst.SubSite, opt => opt.Ignore())
             .ForMember(dst => dst.Customer, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the automatic complete report.
        /// </summary>
        private static void ConfigureAutoCompleteReport()
        {
            Mapper.CreateMap<AutoCompleteReportRequest, ExportAutoCompleteReportEvent>();
            Mapper.CreateMap<ExportAutoCompleteReportEvent, AutoCompleteReportRequest>();
        }

        /// <summary>
        /// Configures the catalog usage report.
        /// </summary>
        private static void ConfigureCatalogUsageReport()
        {
            Mapper.CreateMap<CatalogUsageReportRequest, ExportCatalogUsageReportEvent>()
                .ForSourceMember(src => src.CatalogTransactionType, opt => opt.Ignore());
            Mapper.CreateMap<ExportCatalogUsageReportEvent, CatalogUsageReportRequest>()
                .ForMember(dst => dst.CatalogTransactionType, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the user satisfaction score report.
        /// </summary>
        private static void ConfigureUserSatisfactionScoreReport()
        {
            Mapper.CreateMap<UserSatisfactionScoreReportRequest, ExportUserSatisfactionScoreReportEvent>();
            Mapper.CreateMap<ExportUserSatisfactionScoreReportEvent, UserSatisfactionScoreReportRequest>();
        }

        /// <summary>
        /// Configures the report export schedule.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureReportExportSchedule()
        {
            Mapper.CreateMap<ReportExportScheduleDto, Model.BusinessModel.Reports.ReportExportScheduleDetails>()
                .ForSourceMember(src => src.AppUser, opt => opt.Ignore())
                .ForSourceMember(src => src.MarkDeleted, opt => opt.Ignore())
                .ForSourceMember(src => src.Criteria, opt => opt.Ignore())
                .ForSourceMember(src => src.DateAdded, opt => opt.Ignore())
                .ForSourceMember(src => src.LastExecutedOn, opt => opt.Ignore())
                .ForSourceMember(src => src.DeletedOn, opt => opt.Ignore())
                .ForMember(dst => dst.ScheduledFor, opt => opt.Ignore());

            Mapper.CreateMap<Model.BusinessModel.Reports.ReportExportScheduleDetails, ReportExportSchedule>()
                .ForMember(dst => dst.AppUser, opt => opt.Ignore())
                .ForMember(dst => dst.MarkDeleted, opt => opt.Ignore())
                .ForMember(src => src.Criteria, opt => opt.Ignore())
                .ForMember(src => src.DateAdded, opt => opt.Ignore())
                .ForMember(src => src.LastExecutedOn, opt => opt.Ignore())
                .ForMember(src => src.DeletedOn, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the document annotation highlighted text.
        /// </summary>
        private static void ConfigureDocumentAnnotationHighlightedText()
        {
            Mapper.CreateMap<Model.BusinessModel.Documents.DocumentAnnotationHighlightedText.DocumentAnnotationHighlightedTextRequest, DocumentAnnotationHighlightedText>()
                .ForSourceMember(src => src.StartOffset, opt => opt.Ignore())
                .ForSourceMember(src => src.SearchText, opt => opt.Ignore())
                .ForSourceMember(src => src.Rows, opt => opt.Ignore())
                .ForMember(src => src.Id, scr => scr.Ignore())
                .ForMember(src => src.AppUser, scr => scr.Ignore())
                .ForMember(src => src.AddedDate, scr => scr.Ignore());
        }

        /// <summary>
        /// Configures the document annotation dossier note mapping.
        /// </summary>
        private static void ConfigureDocumentAnnotationDossierNoteMapping()
        {
            Mapper.CreateMap<DocumentAnnotationDossierNoteMappingRequest, DocumentAnnotationDossierNoteMapping>()
                .ForMember(dst => dst.Id, scr => scr.Ignore())
                .ForMember(dst => dst.AppUser, scr => scr.Ignore())
                .ForMember(dst => dst.CreatedDate, scr => scr.Ignore())
                .ForMember(dst => dst.DossierNote, scr => scr.Ignore());
        }

        /// <summary>
        /// Configures the query assistant module.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureQueryAssistantModule()
        {
            Mapper.CreateMap<QueryAssistantConfiguration, QueryAssistantConfigurationResponse>()
                .ForSourceMember(dst => dst.AddedBy, opt => opt.Ignore())
                .ForSourceMember(dst => dst.ModifiedBy, opt => opt.Ignore());
            Mapper.CreateMap<QueryAssistantConfigurationResponse, QueryAssistantConfiguration>()
                .ForMember(dst => dst.CreatedOn, opt => opt.Ignore())
                .ForMember(dst => dst.LastActivatedOn, opt => opt.Ignore())
                .ForMember(dst => dst.LastDeactivatedOn, opt => opt.Ignore())
                .ForMember(dst => dst.AddedBy, opt => opt.Ignore())
                .ForMember(dst => dst.ModifiedBy, opt => opt.Ignore());
            Mapper.CreateMap<QueryAssistantConfigurationRequest, QueryAssistantConfiguration>()
                .ForMember(dst => dst.CreatedOn, opt => opt.Ignore())
                .ForMember(dst => dst.LastActivatedOn, opt => opt.Ignore())
                .ForMember(dst => dst.LastDeactivatedOn, opt => opt.Ignore())
                .ForSourceMember(dst => dst.AddedBy, opt => opt.Ignore())
                .ForSourceMember(dst => dst.ModifiedBy, opt => opt.Ignore());
            Mapper.CreateMap<QueryAssistantConfiguration, QueryAssistantConfigurationRequest>()
                .ForMember(dst => dst.AddedBy, opt => opt.Ignore())
                .ForMember(dst => dst.ModifiedBy, opt => opt.Ignore());
            Mapper.CreateMap<QueryAssistantConfiguration, QueryAssistantConfigurationData>()
                .ForSourceMember(dst => dst.AddedBy, opt => opt.Ignore())
                .ForSourceMember(dst => dst.ModifiedBy, opt => opt.Ignore());
            Mapper.CreateMap<QueryAssistantConfigurationData, QueryAssistantConfiguration>()
                .ForMember(dst => dst.LastActivatedOn, opt => opt.Ignore())
                .ForMember(dst => dst.LastDeactivatedOn, opt => opt.Ignore())
                .ForMember(dst => dst.AddedBy, opt => opt.Ignore())
                .ForMember(dst => dst.ModifiedBy, opt => opt.Ignore())
                .ForMember(dst => dst.AssistantContent, opt => opt.Ignore())
                .ForMember(dst => dst.SystemContent, opt => opt.Ignore());
        }

        #endregion
    }
}