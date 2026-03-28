using AutoMapper;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.Library;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using LI.Model.BusinessModel.Reports.AuditTrail;
using LI.Model.BusinessModel.Reports.AutoComplete;
using LI.Model.BusinessModel.Reports.Dossier;
using LI.Model.BusinessModel.Reports.GeneralReport;
using LI.Model.BusinessModel.Reports.Search;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;
using LI.Model.BusinessModel.Settings;
using LI.Model.BusinessModel.Source;
using LI.Model.BusinessModel.SubSite;
using LI.Model.BusinessModel.User;
using LI.Web.Areas.Administrator.Models.Library;
using LI.Web.Areas.Administrator.Models.Report;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Areas.Administrator.ViewModel.AcademicBookshop;
using LI.Web.Areas.Administrator.ViewModel.Content;
using LI.Web.Areas.Administrator.ViewModel.Digibieb;
using LI.Web.Areas.Administrator.ViewModel.Library;
using LI.Web.Areas.Administrator.ViewModel.Reports;
using LI.Web.ViewModel;
using BookshopReportDataRequest = LI.Web.Areas.Administrator.Models.Report.BookshopReportDataRequest;
using BookshopTransactionReportRequest = LI.Web.Areas.Administrator.Models.Report.BookshopTransactionReportRequest;
using ChartData = LI.Model.BusinessModel.Reports.ChartData;
using CompanyAccessCode = LI.Model.BusinessModel.AccessRights.CompanyAccessCode;
using GeneralReportRequest = LI.Web.Areas.Administrator.Models.Report.GeneralReportRequest;
using HelpCenterStepDetailViewModel = LI.Web.Areas.Administrator.ViewModel.HelpCenterStepDetailViewModel;
using HelpCenterStepViewModel = LI.Web.Areas.Administrator.ViewModel.HelpCenterStepViewModel;
using ProductOverviewReportRequest = LI.Web.Areas.Administrator.Models.Report.ProductOverviewReportRequest;
using PublicationTitle = LI.Model.BusinessModel.Source.PublicationTitle;
using PublisherSso = LI.Model.BusinessModel.Publisher.PublisherSso;
using SourceUsageReportRequest = LI.Web.Areas.Administrator.Models.Report.SourceUsageReportRequest;
using SourceUsageReportResponse = LI.Web.Areas.Administrator.Models.Report.SourceUsageReportResponse;
using SourceUsageReportViewModel = LI.Web.Areas.Administrator.ViewModel.Reports.SourceUsageReportViewModel;
using SubSiteMapper = LI.Model.BusinessModel.Source.SubSiteMapper;
using UsersReportRequest = LI.Web.Areas.Administrator.Models.Report.UsersReportRequest;
using UserActivityReportRequest = LI.Web.Areas.Administrator.Models.Report.UserActivityReportRequest;
using BookshopTeacherQuestionnaireReportRequest = LI.Web.Areas.Administrator.Models.Report.BookshopTeacherQuestionnaireReportRequest;

namespace LI.Web.Core.Mapping
{
    /// <summary>
    /// Administrator Profile class used for auto mapper.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public static class AdministratorProfile
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        public static void Configure()
        {
            ConfigureHomepageTemplateRequestViewModel();
            ConfigureCompanySettingRequestViewModel();
            ConfigureUserCountViewModel();
            ConfigureUserListViewModel();
            ConfigureRemoveUserViewModel();
            ConfigureUserDetailsViewModel();
            ConfigureNewsViewModel();
            ConfigureSsoSaml();
            ExternalDossierApprovalViewModel();
            ConfigureUserDetailViewModel();
            ConfigureApplicationUsageReportViewModel();
            ConfigureSourceUsageReportViewModel();
            ConfigureCompanyStatisticsCountsViewModel();
            ConfigureDossierOverviewReportRequestViewModel();
            ConfigureAlertOverviewReportRequestViewModel();
            PublisherSsoMapViewModel();
            ConfigureSourceDataViewModel();
            ConfigureFallbackSettingViewModel();
            ConfigureCompanyDetail();
            ConfigureCompanySubSiteAccess();
            ConfigureCompanyDetailsViewModel();
            ConfigureAuditTrailViewModel();
            ConfigureExternalDossierOverviewReportRequestViewModel();
            ConfigureCustomerSsoDetailViewModel();
            ConfigureAccessRightDetailRequestViewModel();
            ConfigureImportUsersViewModel();
            ConfigureImportUsersViewModel();
            ConfigurePublisherSsoSetting();
            ConfigureAccessRightViewModel();
            ConfigureExcludePublicSourceAccessDetailsViewModel();
            ConfigurePublicSourceViewModel();
            ConfigurePaidAccessCodeSubSiteMappingViewModel();
            ConfigureExportUserRequestViewModel();
            ConfigureDigibiebAccessRightViewModel();
            ConfigureSourceAccessRightChangeReportViewModel();
            ConfigureHelpCenterTopicDetailViewModel();
            ConfigureHelpCenterSubtopicDetailViewModel();
            ConfigureHelpCenterStepViewModel();
            ConfigureHelpCenterListStepViewModel();
            ConfigureVisitReportViewModel();
            ConfigureFeedbackListRequest();
            ConfigureLibraryCredit();
            ConfigureLibraryBook();
            ConfigureLibraryCatalog();
            ConfigureSearchReportViewModel();
            ConfigureAutoCompleteReportViewModel();
            ConfigureUserEmailViewModel();
            ConfigureLibraryBookCollection();
            ConfigureLibraryCatalogTopicViewModel();
            ConfigureAcademicBookshopViewModel();
            ConfigureReportingModule();
            ConfigureUsersReport();
            ConfigureNpsReport();
            ConfigureUserSatisfactionScoreReport();
            ConfigureInternalContentModule();
            ConfigureReportExportScheduleModule();
            ConfigureQueryAssistantModule();

            //Configuration validation - NOTHING SHOULD BE PUT AFTER THIS LINE
            Mapper.AssertConfigurationIsValid();
        }

        /// <summary>
        /// Configures the user count view model.
        /// </summary>
        private static void ConfigureUserCountViewModel()
        {
            Mapper.CreateMap<CompanyDataWithUserCounts, CompanyDataWithUserCountsViewModel>()
                .ForMember(dest => dest.FilterOptions, dest => dest.Ignore())
                .ForMember(dest => dest.AllowMoveOperation, dest => dest.Ignore())
                .ForMember(dest => dest.IsCompanyAdmin, dest => dest.Ignore());
        }

        /// <summary>
        /// Configures the publisher sso setting.
        /// </summary>
        private static void ConfigurePublisherSsoSetting()
        {
            Mapper.CreateMap<SavePublisherSsoRequestViewModel, SavePublisherSsoRequest>();
        }

        /// <summary>
        /// Configures the homepage template request view model.
        /// </summary>
        private static void ConfigureHomepageTemplateRequestViewModel()
        {
            Mapper.CreateMap<ShareTemplateViewModel, HomepageTemplateRequest>()
                  .ForSourceMember(src => src.Id, src => src.Ignore());
        }

        /// <summary>
        /// Configures the user detail view model.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureUserDetailViewModel()
        {
            Mapper.CreateMap<UserDetails, UserDetailViewModel>()
                .ForMember(dest => dest.DisplayStatus, opt => opt.Ignore())
                .ForMember(dest => dest.HighlightedStatusValue, opt => opt.Ignore())
                .ForMember(dest => dest.FrontEndActionMessageViewModel, opt => opt.Ignore())
                .ForMember(dest => dest.IsSaveNew, opt => opt.Ignore())
                .ForMember(dest => dest.IsFromAllCompanyUserList, opt => opt.Ignore())
                .ForMember(dest => dest.FilterName, opt => opt.Ignore())
                .ForSourceMember(src => src.IsSelfRegister, opt => opt.Ignore())
                .ForSourceMember(src => src.Url, opt => opt.Ignore())
                .ForSourceMember(src => src.EducationPersonAffiliation, opt => opt.Ignore())
                .ForSourceMember(src => src.UniversityEmployeeType, opt => opt.Ignore())
                .ForSourceMember(src => src.IsAutoLoginUserCreateRequest, opt => opt.Ignore())
                .ForMember(dest => dest.ShowUserId, opt => opt.Ignore())
                .ForMember(dest => dest.EducationAffiliation, opt => opt.Ignore());

            Mapper.CreateMap<UserDetailViewModel, UserDetails>()
                .ForSourceMember(src => src.EducationAffiliation, opt => opt.Ignore())
                .ForMember(dest => dest.LoggedInUserId, opt => opt.Ignore())
                .ForMember(dest => dest.IsUniversityUser, opt => opt.Ignore())
                .ForMember(dest => dest.ActiveStatus, opt => opt.Ignore())
                .ForMember(dest => dest.SamlSubject, opt => opt.Ignore())
                .ForMember(dest => dest.LogOnCount, opt => opt.Ignore())
                .ForMember(dest => dest.StartDate, opt => opt.Ignore())
                .ForMember(dest => dest.EndDate, opt => opt.Ignore())
                .ForMember(dest => dest.IsSso, opt => opt.Ignore())
                .ForMember(dest => dest.MarkDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.LastLoginDate, opt => opt.Ignore())
                .ForMember(dest => dest.IsSelfRegister, opt => opt.Ignore())
                .ForMember(dest => dest.Url, opt => opt.Ignore())
                .ForMember(dest => dest.EducationPersonAffiliation, opt => opt.Ignore())
                .ForMember(dest => dest.UniversityEmployeeType, opt => opt.Ignore())
                .ForMember(dest => dest.IsImportUser, opt => opt.Ignore())
                .ForMember(dest => dest.LastActivityDate, opt => opt.Ignore())
                .ForMember(dest => dest.IsAutoLoginUserCreateRequest, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the company site setting request view model.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureCompanySettingRequestViewModel()
        {
            Mapper.CreateMap<CompanySettingSiteConfigurationViewModel, CompanySettingSiteConfiguration>()
                  .ForSourceMember(src => src.File, src => src.Ignore());

            Mapper.CreateMap<CompanySettingSiteConfiguration, CompanySettingSiteConfigurationViewModel>()
                  .ForMember(dst => dst.File, dst => dst.Ignore());

            Mapper.CreateMap<CompanySettingData, CompanySettingViewModel>()
                .ForMember(dst => dst.Place, opt => opt.MapFrom(src => src.City))
                .ForMember(dst => dst.EmailAddress, opt => opt.MapFrom(src => src.ContactPersonEmailAddress))
                .ForMember(dst => dst.LogVisitedDocumentAndSource, opt => opt.MapFrom(src => src.LogVisitedDocumentAndSource))
                .ForMember(dst => dst.CompanySettingTextOnFeedbackPage, opt => opt.MapFrom(src => src.FeedbackText))
                .ForMember(dst => dst.HelpdeskAvailable, opt => opt.MapFrom(src => src.IsHelpdesk))
                .ForMember(dst => dst.CompanySettingSiteConfigurationViewModel, opt => opt.MapFrom(src => src.CompanySettingSiteConfiguration))
                .ForMember(dst => dst.FrontEndActionMessageViewModel, dst => dst.Ignore())
                .ForSourceMember(src => src.Id, src => src.Ignore())
                .ForSourceMember(src => src.UserId, src => src.Ignore())
                .ForSourceMember(src => src.ModifiedOn, src => src.Ignore());

            Mapper.CreateMap<CompanySettingViewModel, CompanySettingData>()
                .ForMember(dst => dst.City, opt => opt.MapFrom(src => src.Place))
                .ForMember(dst => dst.ContactPersonEmailAddress, opt => opt.MapFrom(src => src.EmailAddress))
                .ForMember(dst => dst.LogVisitedDocumentAndSource, opt => opt.MapFrom(src => src.LogVisitedDocumentAndSource))
                .ForMember(dst => dst.FeedbackText, opt => opt.MapFrom(src => src.CompanySettingTextOnFeedbackPage))
                .ForMember(dst => dst.IsHelpdesk, opt => opt.MapFrom(src => src.HelpdeskAvailable))
                .ForMember(dst => dst.CompanySettingSiteConfiguration, opt => opt.MapFrom(src => src.CompanySettingSiteConfigurationViewModel))
                .ForMember(dst => dst.Id, dst => dst.Ignore())
                .ForSourceMember(src => src.FrontEndActionMessageViewModel, src => src.Ignore())
                .ForMember(dst => dst.UserId, dst => dst.Ignore())
                .ForMember(dst => dst.ModifiedOn, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the news view model.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureNewsViewModel()
        {
            Mapper.CreateMap<News, NewsViewModel>()
                .ForMember(dst => dst.CompanyName, opt => opt.Ignore())
                .ForMember(dst => dst.SubSiteInformation, opt => opt.Ignore())
                .ForMember(dst => dst.CompanyTypeInformation, opt => opt.Ignore())
                .ForMember(dst => dst.AccessCodeInformation, opt => opt.Ignore())
                .ForMember(dst => dst.LanguageDetails, opt => opt.Ignore())
                .ForMember(dst => dst.File, opt => opt.Ignore())
                .ForMember(dst => dst.FrontEndActionMessageViewModel, opt => opt.Ignore())
                .ForMember(dst => dst.EditorContent, opt => opt.MapFrom(src => src.Content))
                .ForMember(dst => dst.SecurityRoles, opt => opt.Ignore())
                .ForMember(dst => dst.SelectedRoles, opt => opt.MapFrom(src => src.SelectedRoles))
                .ForMember(dst => dst.Categories, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegments, opt => opt.Ignore());

            Mapper.CreateMap<NewsViewModel, News>()
                .ForMember(dest => dest.LoggedInUserId, opt => opt.Ignore())
                .ForMember(dest => dest.CompanyId, opt => opt.Ignore())
                .ForMember(dest => dest.UserDetails, opt => opt.Ignore())
                .ForMember(dst => dst.SelectedRoles, opt => opt.MapFrom(src => src.SelectedRoles))
                .ForSourceMember(src => src.SecurityRoles, opt => opt.Ignore())
                .ForSourceMember(src => src.LanguageDetails, opt => opt.Ignore())
                .ForSourceMember(src => src.AccessCodeInformation, opt => opt.Ignore());

        }

        /// <summary>
        /// Configures the user ListView model.
        /// </summary>
        private static void ConfigureUserListViewModel()
        {
            Mapper.CreateMap<UserData, UserDetailsViewModel>()
                  .ForMember(dest => dest.CanBeActivated, dest => dest.Ignore())
                  .ForMember(dest => dest.CanBeUnBlocked, dest => dest.Ignore())
                  .ForMember(dest => dest.IsExpired, dest => dest.Ignore())
                  .ForMember(dest => dest.IsNotYetActive, dest => dest.Ignore())
                  .ForMember(dest => dest.CompanyName, dest => dest.Ignore());

            Mapper.CreateMap<AllCompanyUserData, AllCompanyUserDetailsViewModel>();
        }

        /// <summary>
        /// Configures the user details view model.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Refactoring is not possible.")]
        private static void ConfigureUserDetailsViewModel()
        {
            Mapper.CreateMap<AppUser, UserDetailsViewModel>()
                  .ForMember(dst => dst.Name, opt => opt.MapFrom(z => z.FullName))
                  .ForMember(dst => dst.Status, opt => opt.MapFrom(z => z.UserStatus))
                  .ForMember(dst => dst.LastLoginDate, opt => opt.Ignore())
                  .ForMember(dst => dst.LastActivityDate, opt => opt.Ignore())
                  .ForMember(dst => dst.IsAdmin, opt => opt.Ignore())
                  .ForMember(dst => dst.BlockedOnDate, opt => opt.Ignore())
                  .ForMember(dst => dst.DeactivationDate, opt => opt.Ignore())
                  .ForMember(dst => dst.LastActivityOn, opt => opt.Ignore())
                  .ForMember(dst => dst.IsEmailVerified, opt => opt.Ignore())
                  .ForMember(dst => dst.IsFree, opt => opt.Ignore())
                  .ForMember(dst => dst.StartDate, opt => opt.Ignore())
                  .ForMember(dst => dst.EndDate, opt => opt.Ignore())
                  .ForMember(dst => dst.CanBeActivated, opt => opt.Ignore())
                  .ForMember(dst => dst.CanBeUnBlocked, opt => opt.Ignore())
                  .ForMember(dst => dst.AllowPasswordGeneration, opt => opt.Ignore())
                  .ForMember(dst => dst.SubscriptionType, opt => opt.Ignore())
                  .ForMember(dst => dst.IsIgnoreSso, opt => opt.Ignore())
                  .ForMember(dst => dst.AllowSelfService, opt => opt.Ignore())
                  .ForMember(dst => dst.CompanySsoStatus, opt => opt.Ignore())
                  .ForMember(dst => dst.IsCurrentlyLoggedIn, opt => opt.Ignore())
                  .ForMember(dst => dst.IsExpired, opt => opt.Ignore())
                  .ForMember(dst => dst.IsNotYetActive, opt => opt.Ignore())
                  .ForMember(dst => dst.CompanyName, opt => opt.Ignore())
                  .ForMember(dst => dst.DeletedOn, opt => opt.Ignore())
                  .ForMember(dst => dst.IsDeleted, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the remove user view model.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Refactoring is not possible.")]
        private static void ConfigureRemoveUserViewModel()
        {
            Mapper.CreateMap<DossierTypeDetails, DossierTypeDetailsViewModel>();
            Mapper.CreateMap<RemoveUserResponse, RemoveUserViewModel>()
                .ForMember(dest => dest.UserDetailsViewModel, opt => opt.Ignore())
                .ForMember(dest => dest.AlertIds, opt => opt.Ignore())
                .ForMember(dest => dest.DossierIds, opt => opt.Ignore())
                .ForMember(dest => dest.ShareProfileIds, opt => opt.Ignore())
                .ForMember(dest => dest.UserIds, opt => opt.Ignore())
                .ForMember(dest => dest.CompanyId, opt => opt.Ignore());
            Mapper.CreateMap<RemoveUserViewModel, RemoveUserRequest>()
                  .ForSourceMember(dest => dest.DossierTypeDetails, opt => opt.Ignore())
                  .ForSourceMember(dest => dest.HasUsers, opt => opt.Ignore())
                  .ForSourceMember(dest => dest.UserDetailsViewModel, opt => opt.Ignore())
                  .ForSourceMember(dest => dest.HasSsoUser, opt => opt.Ignore())
                  .ForSourceMember(dest => dest.HasAdminUser, opt => opt.Ignore())
                  .ForMember(dst => dst.CurrentLoggedInUserId, opt => opt.Ignore())
                  .ForMember(dst => dst.DossierIds, opt => opt.Ignore())
                  .ForMember(dst => dst.AlertIds, opt => opt.Ignore())
                  .ForMember(dst => dst.ShareProfileIds, opt => opt.Ignore())
                  .ForMember(dst => dst.NewOwnerUserId, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the external dossier email domain view model.
        /// </summary>
        private static void ExternalDossierApprovalViewModel()
        {
            Mapper.CreateMap<ExternalDossierEmailDomainWhitelist, ExternalDossierApprovalViewModel>()
                  .ForMember(dst => dst.FrontEndActionMessageViewModel, dst => dst.Ignore())
                  .ForSourceMember(src => src.CreatedBy, src => src.Ignore())
                  .ForSourceMember(src => src.CompanyId, src => src.Ignore())
                  .ForSourceMember(src => src.SendExternalDossierWhitelistRemoveData, src => src.Ignore())
                  .ForMember(dst => dst.ExternalDossierViewModel, opt => opt.Ignore());

            Mapper.CreateMap<ExternalDossierApprovalViewModel, ExternalDossierEmailDomainWhitelist>()
                  .ForSourceMember(src => src.FrontEndActionMessageViewModel, src => src.Ignore())
                  .ForMember(dst => dst.CreatedBy, dst => dst.Ignore())
                  .ForMember(dst => dst.CompanyId, dst => dst.Ignore())
                  .ForMember(dst => dst.SendExternalDossierWhitelistRemoveData, dst => dst.Ignore());
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureApplicationUsageReportViewModel()
        {
            Mapper.CreateMap<ApplicationUsageReportViewModel, ApplicationUsageReportData>()
                  .ForMember(dst => dst.SubSiteInformation, opt => opt.MapFrom(src => src.SubSites))
                  .ForMember(dst => dst.TotalSearchType, dst => dst.Ignore())
                  .ForMember(dst => dst.Years, dst => dst.Ignore())
                  .ForMember(dst => dst.ChartData, dst => dst.Ignore())
                  .ForMember(dst => dst.UniqueUserData, dst => dst.Ignore())
                  .ForSourceMember(src => src.CompanyId, src => src.Ignore())
                  .ForSourceMember(src => src.SearchTypeName, src => src.Ignore())
                  .ForSourceMember(src => src.TotalTimeLimit, src => src.Ignore())
                  .ForSourceMember(src => src.SubSiteId, src => src.Ignore())
                  .ForSourceMember(src => src.Department, src => src.Ignore())
                  .ForSourceMember(src => src.Function, src => src.Ignore())
                  .ForSourceMember(src => src.StartDate, src => src.Ignore())
                  .ForSourceMember(src => src.EndDate, src => src.Ignore())
                  .ForSourceMember(src => src.ApplicationId, src => src.Ignore())
                  .ForSourceMember(src => src.ReportPeriod, src => src.Ignore())
                  .ForSourceMember(src => src.CompanyName, src => src.Ignore())
                  .ForSourceMember(src => src.SubSiteIds, src => src.Ignore())
                  .ForSourceMember(src => src.SearchTypeId, src => src.Ignore());

            Mapper.CreateMap<ApplicationUsageReportData, ApplicationUsageReportViewModel>()
                  .ForMember(dst => dst.SubSites, opt => opt.MapFrom(dst => dst.SubSiteInformation))
                  .ForSourceMember(src => src.TotalSearchType, src => src.Ignore())
                  .ForSourceMember(src => src.Years, src => src.Ignore())
                  .ForSourceMember(src => src.ChartData, src => src.Ignore())
                  .ForSourceMember(src => src.UniqueUserData, src => src.Ignore())
                  .ForMember(dst => dst.TotalTimeLimit, dst => dst.Ignore())
                  .ForMember(dst => dst.SubSiteId, dst => dst.Ignore())
                  .ForMember(dst => dst.CompanyId, dst => dst.Ignore())
                  .ForMember(dst => dst.SubSiteIds, dst => dst.Ignore())
                  .ForMember(dst => dst.SearchTypeName, dst => dst.Ignore())
                  .ForMember(dst => dst.Department, dst => dst.Ignore())
                  .ForMember(dst => dst.Function, dst => dst.Ignore())
                  .ForMember(dst => dst.CompanyName, dst => dst.Ignore())
                  .ForMember(dst => dst.StartDate, dst => dst.Ignore())
                  .ForMember(dst => dst.EndDate, dst => dst.Ignore())
                  .ForMember(dst => dst.ApplicationId, dst => dst.Ignore())
                  .ForMember(dst => dst.ReportPeriod, dst => dst.Ignore())
                  .ForMember(dst => dst.SearchTypeId, dst => dst.Ignore())
                  .ForMember(dst => dst.SearchType, dst => dst.Ignore());
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureVisitReportViewModel()
        {
            Mapper.CreateMap<VisitReportViewModel, ApplicationUsageReportData>()
                  .ForMember(dst => dst.SubSiteInformation, opt => opt.MapFrom(src => src.SubSites))
                  .ForMember(dst => dst.TotalSearchType, dst => dst.Ignore())
                  .ForMember(dst => dst.Years, dst => dst.Ignore())
                  .ForMember(dst => dst.ChartData, dst => dst.Ignore())
                  .ForMember(dst => dst.UniqueUserData, dst => dst.Ignore())
                  .ForSourceMember(src => src.CompanyId, src => src.Ignore())
                  .ForSourceMember(src => src.SearchTypeName, src => src.Ignore())
                  .ForSourceMember(src => src.TotalTimeLimit, src => src.Ignore())
                  .ForSourceMember(src => src.CustomerSegments, src => src.Ignore())
                  .ForSourceMember(src => src.SubSiteId, src => src.Ignore())
                  .ForSourceMember(src => src.Department, src => src.Ignore())
                  .ForSourceMember(src => src.Function, src => src.Ignore())
                  .ForSourceMember(src => src.StartDate, src => src.Ignore())
                  .ForSourceMember(src => src.EndDate, src => src.Ignore())
                  .ForSourceMember(src => src.ApplicationId, src => src.Ignore())
                  .ForSourceMember(src => src.SegmentName, src => src.Ignore())
                  .ForSourceMember(src => src.Segment, src => src.Ignore())
                  .ForSourceMember(src => src.ReportPeriod, src => src.Ignore())
                  .ForSourceMember(src => src.CompanyName, src => src.Ignore())
                  .ForSourceMember(src => src.SubSiteIds, src => src.Ignore())
                  .ForSourceMember(src => src.SearchTypeId, src => src.Ignore())
                  .ForSourceMember(src => src.FrontEndActionMessageViewModel, src => src.Ignore());

            Mapper.CreateMap<VisitUsageReportData, VisitReportViewModel>()
                  .ForMember(dst => dst.SubSites, opt => opt.MapFrom(dst => dst.SubSiteInformation))
                  .ForSourceMember(src => src.TotalSearchType, src => src.Ignore())
                  .ForSourceMember(src => src.Years, src => src.Ignore())
                  .ForSourceMember(src => src.ChartData, src => src.Ignore())
                  .ForSourceMember(src => src.UniqueUserData, src => src.Ignore())
                  .ForMember(dst => dst.TotalTimeLimit, dst => dst.Ignore())
                  .ForMember(dst => dst.SubSiteId, dst => dst.Ignore())
                  .ForMember(dst => dst.CompanyId, dst => dst.Ignore())
                  .ForMember(dst => dst.SubSiteIds, dst => dst.Ignore())
                  .ForMember(dst => dst.SearchTypeName, dst => dst.Ignore())
                  .ForMember(dst => dst.Department, dst => dst.Ignore())
                  .ForMember(dst => dst.Function, dst => dst.Ignore())
                  .ForMember(dst => dst.CompanyName, dst => dst.Ignore())
                  .ForMember(dst => dst.StartDate, dst => dst.Ignore())
                  .ForMember(dst => dst.EndDate, dst => dst.Ignore())
                  .ForMember(dst => dst.ApplicationId, dst => dst.Ignore())
                  .ForMember(dst => dst.Segment, dst => dst.Ignore())
                  .ForMember(dst => dst.SegmentName, dst => dst.Ignore())
                  .ForMember(dst => dst.CustomerSegments, dst => dst.Ignore())
                  .ForMember(dst => dst.ReportPeriod, dst => dst.Ignore())
                  .ForMember(dst => dst.SearchTypeId, dst => dst.Ignore())
                  .ForMember(dst => dst.SearchType, dst => dst.Ignore())
                  .ForMember(src => src.FrontEndActionMessageViewModel, src => src.Ignore());
        }

        /// <summary>
        /// Configures the source usage report view model.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureSourceUsageReportViewModel()
        {
            Mapper.CreateMap<Areas.Administrator.ViewModel.SourceUsageReportViewModel, SourceUsageReportCriteria>()
                .ForMember(dst => dst.SubSites, opt => opt.MapFrom(dst => dst.SubSites))
                .ForMember(dst => dst.SourceTypes, dst => dst.Ignore())
                .ForSourceMember(src => src.CompanyId, src => src.Ignore())
                .ForSourceMember(src => src.IsPublisher, src => src.Ignore())
                .ForSourceMember(src => src.Publisher, src => src.Ignore())
                .ForSourceMember(src => src.Publication, src => src.Ignore())
                .ForSourceMember(src => src.ReportPeriod, src => src.Ignore())
                .ForSourceMember(src => src.TotalTimeLimit, src => src.Ignore())
                .ForSourceMember(src => src.SubSiteId, src => src.Ignore())
                .ForSourceMember(src => src.Department, src => src.Ignore())
                .ForSourceMember(src => src.Function, src => src.Ignore())
                .ForSourceMember(src => src.StartDate, src => src.Ignore())
                .ForSourceMember(src => src.EndDate, src => src.Ignore())
                .ForSourceMember(src => src.ApplicationId, src => src.Ignore())
                .ForSourceMember(src => src.CompanyName, src => src.Ignore())
                .ForSourceMember(src => src.SourceTypesDisplay, src => src.Ignore())
                .ForSourceMember(src => src.SourceTypes, src => src.Ignore())
                .ForSourceMember(src => src.FrontEndActionMessageViewModel, src => src.Ignore());

            Mapper.CreateMap<SourceUsageReportCriteria, Areas.Administrator.ViewModel.SourceUsageReportViewModel>()
                .ForSourceMember(dst => dst.SourceTypes, dst => dst.Ignore())
                .ForMember(dst => dst.SubSites, opt => opt.MapFrom(dst => dst.SubSites))
                .ForMember(dst => dst.CompanyId, dst => dst.Ignore())
                .ForMember(dst => dst.Publisher, dst => dst.Ignore())
                .ForMember(dst => dst.IsPublisher, dst => dst.Ignore())
                .ForMember(dst => dst.Publication, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriod, dst => dst.Ignore())
                .ForMember(dst => dst.TotalTimeLimit, dst => dst.Ignore())
                .ForMember(dst => dst.SubSiteId, dst => dst.Ignore())
                .ForMember(dst => dst.Department, dst => dst.Ignore())
                .ForMember(dst => dst.Function, dst => dst.Ignore())
                .ForMember(dst => dst.CompanyName, dst => dst.Ignore())
                .ForMember(dst => dst.StartDate, dst => dst.Ignore())
                .ForMember(dst => dst.EndDate, dst => dst.Ignore())
                .ForMember(dst => dst.ApplicationId, dst => dst.Ignore())
                .ForMember(dst => dst.SourceTypesDisplay, dst => dst.Ignore())
                .ForMember(dst => dst.SourceTypes, dst => dst.Ignore())
                .ForMember(dst => dst.FrontEndActionMessageViewModel, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the dossier overview report request view model.
        /// </summary>
        private static void ConfigureDossierOverviewReportRequestViewModel()
        {
            Mapper.CreateMap<DossierOverviewReportRequestViewModel, ReportRequest>()
            .ForMember(dst => dst.ShowDossierId, dst => dst.Ignore())
            .ForMember(dst => dst.ExportedBy, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the alert overview report request view model.
        /// </summary>
        private static void ConfigureAlertOverviewReportRequestViewModel()
        {
            Mapper.CreateMap<AlertOverviewReportRequestViewModel, LI.Model.BusinessModel.Reports.Alert.ReportRequest>()
                .ForMember(dst => dst.ExportedBy, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the company statistics counts view model.
        /// </summary>
        private static void ConfigureCompanyStatisticsCountsViewModel()
        {
            Mapper.CreateMap<CompanyStatisticsDataCounts, CompanyStatisticsCountsViewModel>();
        }

        /// <summary>
        /// Publishers the sso map view model.
        /// </summary>
        private static void PublisherSsoMapViewModel()
        {
            Mapper.CreateMap<PublisherSso, SavePublisherSsoViewModel>()
                  .ForMember(dst => dst.FrontEndActionMessageViewModel, dst => dst.Ignore());

            Mapper.CreateMap<SavePublisherSsoViewModel, PublisherSso>()
                  .ForSourceMember(src => src.FrontEndActionMessageViewModel, src => src.Ignore());
        }

        /// <summary>
        /// Configures the source data view model.
        /// </summary>
        private static void ConfigureSourceDataViewModel()
        {
            Mapper.CreateMap<SourceData, SourceDataViewModel>();
        }

        /// <summary>
        /// Configures the fallback setting view model.
        /// </summary>
        private static void ConfigureFallbackSettingViewModel()
        {
            Mapper.CreateMap<FallbackSetting, FallbackSettingDetailViewModel>()
                  .ForSourceMember(src => src.UserId, src => src.Ignore())
                  .ForSourceMember(src => src.CompanyName, src => src.Ignore())
                  .ForSourceMember(src => src.ActivationDate, src => src.Ignore());

            Mapper.CreateMap<SaveFallbackSettingViewModel, FallbackSetting>()
                  .ForMember(dst => dst.UserId, dst => dst.Ignore())
                  .ForMember(dst => dst.CompanyName, dst => dst.Ignore())
                  .ForMember(dst => dst.ActivationDate, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the company detail.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureCompanyDetail()
        {
            Mapper.CreateMap<CompanyOption, CompanyOptionViewModel>();
            Mapper.CreateMap<CompanyOptionViewModel, CompanyOption>();

            Mapper.CreateMap<CompanyContactDetail, CompanyPrimaryContactDetailViewModel>();
            Mapper.CreateMap<CompanyPrimaryContactDetailViewModel, CompanyContactDetail>();

            Mapper.CreateMap<CompanyDetail, CompanyDetailViewModel>()
                  .ForMember(dst => dst.CompanyTypeOptions, dst => dst.Ignore())
                  .ForMember(dst => dst.SubSiteAccessViewModel, opt => opt.Ignore())
                  .ForMember(dst => dst.Publishers, dst => dst.Ignore())
                  .ForMember(dest => dest.FrontEndActionMessageViewModel, opt => opt.Ignore())
                  .ForMember(dest => dest.CompanyOptions, opt => opt.MapFrom(src => src.CompanyOptions))
                  .ForMember(dst => dst.KnowhowStatus, dst => dst.Ignore())
                  .ForMember(dst => dst.PilotTypeOptions, dst => dst.Ignore())
                  .ForMember(dst => dst.CustomerSegmentItems, dst => dst.Ignore())
                  .ForMember(dest => dest.BillingMethod, opt => opt.MapFrom(src => src.BillingMethod))
                  .ForMember(dest => dest.BillingEmailAddress, opt => opt.MapFrom(src => src.BillingEmailAddress))
                  .ForMember(dest => dest.MetadataDeliveryFormat, opt => opt.MapFrom(src => src.MetadataDeliveryFormat))
                  .ForMember(dst => dst.MetadataDeliveryFormats, dst => dst.Ignore())
                  .ForMember(dst => dst.BillingMethods, dst => dst.Ignore())
                  .ForMember(dst => dst.CompanyLanguageAccesses, dst => dst.Ignore());

            Mapper.CreateMap<CompanyDetailViewModel, CompanyDetail>()
                .ForMember(dest => dest.PrimaryContact, opt => opt.MapFrom(src => src.PrimaryContact))
                .ForMember(dest => dest.CompanyOptions, opt => opt.MapFrom(src => src.CompanyOptions))
                .ForMember(dest => dest.ContractStartDate, opt => opt.Ignore())
                .ForMember(dest => dest.ContractEndDate, opt => opt.Ignore())
                .ForMember(dest => dest.SelfServiceEmailSuffixes, opt => opt.Ignore())
                .ForMember(dest => dest.CompanySubSiteAccess, opt => opt.Ignore())
                .ForMember(dest => dest.CustomerSegmentsGroup, opt => opt.Ignore())
                .ForMember(dest => dest.BillingMethod, opt => opt.MapFrom(src => src.BillingMethod))
                .ForMember(dest => dest.BillingEmailAddress, opt => opt.MapFrom(src => src.BillingEmailAddress))
                .ForMember(dest => dest.MetadataDeliveryFormat, opt => opt.MapFrom(src => src.MetadataDeliveryFormat))
                .ForMember(dest => dest.CompanyLanguageAccesses, opt => opt.Ignore());

            Mapper.CreateMap<SubSiteAccessViewModel, CompanySubSiteAccess>()
                  .ForSourceMember(src => src.IsAccess, src => src.Ignore())
                  .ForSourceMember(src => src.File, src => src.Ignore());

            Mapper.CreateMap<BillingInformation, BillingInformationViewModel>()
                .ForMember(dest => dest.FrontEndActionMessageViewModel, opt => opt.Ignore());
            Mapper.CreateMap<BillingInformationViewModel, BillingInformation>()
                .ForMember(dest => dest.CompanyId, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the company sub site access.
        /// </summary>
        private static void ConfigureCompanySubSiteAccess()
        {
            Mapper.CreateMap<CompanySubSiteAccess, SubSiteAccessViewModel>()
                  .ForMember(dst => dst.IsAccess, dst => dst.Ignore())
                  .ForMember(src => src.File, src => src.Ignore());
        }

        /// <summary>
        /// Configures the company details view model.
        /// </summary>
        private static void ConfigureCompanyDetailsViewModel()
        {
            Mapper.CreateMap<CompanyData, CompanyDetailsViewModel>()
                  .ForMember(dst => dst.Id, opt => opt.MapFrom(src => src.CompanyId))
                  .ForMember(dst => dst.Name, opt => opt.MapFrom(src => src.CompanyName));
        }

        /// <summary>
        /// Configures the audit trail view model.
        /// </summary>
        private static void ConfigureAuditTrailViewModel()
        {
            Mapper.CreateMap<AuditTrailReportViewModel, AuditTrailRequest>()
                  .ForSourceMember(src => src.CompanyDetails, src => src.Ignore())
                  .ForSourceMember(src => src.ReportType, src => src.Ignore())
                  .ForSourceMember(src => src.AuditTrails, src => src.Ignore())
                  .ForMember(dest => dest.StartDate, opt => opt.Ignore())
                  .ForMember(dest => dest.EndDate, opt => opt.Ignore())
                  .ForMember(dest => dest.Rows, opt => opt.Ignore())
                  .ForMember(dest => dest.UserId, opt => opt.Ignore())
                  .ForMember(dest => dest.PageSize, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the external dossier overview report request view model.
        /// </summary>
        private static void ConfigureExternalDossierOverviewReportRequestViewModel()
        {
            Mapper.CreateMap<ExternalDossierReportRequestViewModel, ExternalDossierReportRequest>()
                  .ForMember(des => des.GlobalPlaceholders, opt => opt.Ignore())
                  .ForMember(des => des.ReportHeader, opt => opt.Ignore())
                  .ForMember(des => des.CompanyId, opt => opt.Ignore())
                  .ForMember(des => des.IsCompanyAdmin, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the customer sso detail view model.
        /// </summary>
        private static void ConfigureCustomerSsoDetailViewModel()
        {
            Mapper.CreateMap<CompanySso, CompanySsoDetailViewModel>()
                  .ForMember(dst => dst.CompanyName, opt => opt.Ignore())
                  .ForMember(dst => dst.IsNewRecord, opt => opt.Ignore())
                  .ForMember(dst => dst.PasswordGenerationOptions, opt => opt.Ignore())
                  .ForMember(dst => dst.CompanySsoConfiguration, opt => opt.Ignore())
                  .ForSourceMember(opt => opt.CustomerSsoConfiguration, opt => opt.Ignore());
            Mapper.CreateMap<CustomerSsoConfiguration, CompanySsoConfigurationViewModel>()
                  .ForMember(dst => dst.CustomerSsoSetups, opt => opt.Ignore());
            Mapper.CreateMap<CompanySsoConfigurationViewModel, CustomerSsoConfiguration>()
                  .ForMember(dst => dst.Id, opt => opt.Ignore())
                  .ForMember(dst => dst.CompanyId, opt => opt.Ignore())
                  .ForMember(dst => dst.CustomerSsoSetups, opt => opt.Ignore());
            Mapper.CreateMap<SaveCompanySsoViewModel, CompanySso>()
                .ForMember(dst => dst.LoggedInUserId, opt => opt.Ignore())
                .ForMember(dst => dst.CustomerSsoConfiguration, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the access right detail request view model.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureAccessRightDetailRequestViewModel()
        {

            Mapper.CreateMap<AccessRightProfileDetailViewModel, AccessRightProfileDetail>()
                  .ForMember(dst => dst.AccessCodePublicationTitleId, opt => opt.MapFrom(dst => dst.AccessCodePublicationTitleId))
                  .ForMember(dst => dst.IsAccessToAllUsers, opt => opt.MapFrom(dst => dst.IsAccessToAllUsers))
                  .ForMember(dst => dst.IsExcluded, opt => opt.MapFrom(dst => dst.IsExcluded))
                  .ForMember(dst => dst.ProfileId, opt => opt.Ignore())
                  .ForMember(dst => dst.AccessCodeId, opt => opt.Ignore());

            Mapper.CreateMap<AccessRightProfileViewModel, AccessRightProfileRequest>()
                  .ForMember(dst => dst.AccessRightProfileDetail, opt => opt.MapFrom(dst => dst.AccessRightProfileDetailViewModel))
                  .ForMember(dst => dst.Id, opt => opt.MapFrom(dst => dst.Id))
                  .ForSourceMember(src => src.Message, src => src.Ignore())
                  .ForSourceMember(src => src.MessageStatus, src => src.Ignore())
                  .ForSourceMember(src => src.Profiles, src => src.Ignore());
        }

        /// <summary>
        /// Configures the import users view model.B
        /// </summary>
        public static void ConfigureImportUsersViewModel()
        {
            Mapper.CreateMap<ImportUserDetailsViewModel, ImportUserDetails>()
                  .ForMember(dst => dst.FinalStartDate, opt => opt.Ignore())
                  .ForMember(dst => dst.FinalEndDate, opt => opt.Ignore());

            Mapper.CreateMap<ImportUsersViewModel, ImportUserRequest>()
                  .ForMember(dst => dst.IsConfirm, opt => opt.Ignore());

            Mapper.CreateMap<ImportUserDetails, ImportUserDetailsViewModel>();
            Mapper.CreateMap<ImportUserResponse, ImportUsersViewModel>()
                  .ForMember(dst => dst.File, opt => opt.Ignore())
                  .ForMember(dst => dst.CompanyName, opt => opt.Ignore())
                  .ForMember(dst => dst.CompanyId, opt => opt.Ignore())
                  .ForMember(dst => dst.LoggedInUserId, opt => opt.Ignore())
                  .ForMember(dst => dst.IsShowSaveButton, opt => opt.Ignore())
                  .ForMember(dst => dst.FrontEndActionMessageViewModel, opt => opt.Ignore());

        }

        /// <summary>
        /// Configures the sso saml.
        /// </summary>
        private static void ConfigureSsoSaml()
        {
            Mapper.CreateMap<CompanyPublisherSsoViewModel, LI.Model.BusinessModel.Company.PublisherSso>();
            Mapper.CreateMap<SaveSsoSamlRequestViewModel, SaveSsoSamlRequest>();
            Mapper.CreateMap<CompanySsoSamlData, CompanySsoSamlDataViewModel>();
            Mapper.CreateMap<CompanySsoSamlDataViewModel, CompanySsoSamlData>();
        }

        /// <summary>
        /// Configures the access right view model.
        /// </summary>
        private static void ConfigureAccessRightViewModel()
        {
            Mapper.CreateMap<AccessCode, AccessCodeViewModel>()
                  .ForMember(dst => dst.ContractMessage, dst => dst.Ignore())
                  .ForSourceMember(src => src.ContractStartDate, src => src.Ignore())
                  .ForSourceMember(src => src.ContractEndDate, src => src.Ignore());

            Mapper.CreateMap<AccessCodeDeviation, AccessCodeDeviationViewModel>();
            Mapper.CreateMap<CompanyAccessCode, CompanyAccessCodeViewModel>()
                .ForSourceMember(src => src.License, src => src.Ignore());
            Mapper.CreateMap<CompanyAccessCodeViewModel, CompanyAccessCode>()
                .ForMember(src => src.License, src => src.Ignore());
            Mapper.CreateMap<AccessCodeDeviationViewModel, AccessCodeDeviation>();
            Mapper.CreateMap<UserLevelAccessCode, UserLevelAccessCodeViewModel>();
        }

        /// <summary>
        /// Configures the exclude public source access details view model.
        /// </summary>
        private static void ConfigureExcludePublicSourceAccessDetailsViewModel()
        {
            Mapper.CreateMap<ExcludePublicSourceAccess, ExcludePublicSourceAccessViewModel>()
                  .ForMember(dst => dst.ExcludePublicSourceAccessDetailViewModels, opt => opt.MapFrom(dst => dst.ExcludePublicSourceAccessDetails));

            Mapper.CreateMap<ExcludePublicSourceAccessDetail, ExcludePublicSourcesAccessDetailViewModel>();
        }

        /// <summary>
        /// Configures the public source view model.
        /// </summary>
        public static void ConfigurePublicSourceViewModel()
        {
            Mapper.CreateMap<PublicSourceDetails, PublicSourceDetailsViewModel>()
                .ForMember(dst => dst.PublicationTitles, opt => opt.MapFrom(src => src.PublicationTitles));
            Mapper.CreateMap<PublicationTitle, PublicationTitleViewModel>()
                .ForMember(dst => dst.SubSites, opt => opt.MapFrom(src => src.SubSites))
                .ForMember(dst => dst.Languages, opt => opt.MapFrom(src => src.Languages));
            Mapper.CreateMap<SubSiteMapper, SubSiteMapperViewModel>();
            Mapper.CreateMap<LanguageMapping, LanguageMappingViewModel>();

            Mapper.CreateMap<PublicSourceDetailsViewModel, PublicSourceDetails>()
                .ForMember(dst => dst.PublicationTitles, opt => opt.MapFrom(src => src.PublicationTitles));
            Mapper.CreateMap<PublicationTitleViewModel, PublicationTitle>()
                .ForMember(dst => dst.SubSites, opt => opt.MapFrom(src => src.SubSites))
                .ForMember(dst => dst.Languages, opt => opt.MapFrom(src => src.Languages));
            Mapper.CreateMap<SubSiteMapperViewModel, SubSiteMapper>();
            Mapper.CreateMap<LanguageMappingViewModel, LanguageMapping>();
        }

        /// <summary>
        /// Configures the paid access code sub site mapping view model.
        /// </summary>
        public static void ConfigurePaidAccessCodeSubSiteMappingViewModel()
        {
            Mapper.CreateMap<AccessCodeSubSiteMappingDetail, AccessCodeSubSiteMappingDetailViewModel>()
                .ForMember(dst => dst.AccessCodeDetailViewModels, opt => opt.MapFrom(src => src.AccessCodeDetails));
            Mapper.CreateMap<AccessCodeDetail, AccessCodeDetailViewModel>()
                .ForMember(dst => dst.SubSites, opt => opt.MapFrom(src => src.SubSites));
            Mapper.CreateMap<LI.Model.BusinessModel.AccessRights.SubSiteMapper, SubSiteMapperViewModel>();

            Mapper.CreateMap<AccessCodeSubSiteMappingDetailViewModel, AccessCodeSubSiteMappingDetail>()
                .ForMember(dst => dst.AccessCodeDetails, opt => opt.MapFrom(src => src.AccessCodeDetailViewModels));
            Mapper.CreateMap<AccessCodeDetailViewModel, AccessCodeDetail>()
                .ForMember(dst => dst.SubSites, opt => opt.MapFrom(src => src.SubSites));
            Mapper.CreateMap<SubSiteMapperViewModel, LI.Model.BusinessModel.AccessRights.SubSiteMapper>();


            Mapper.CreateMap<AccessCodeSubSiteMappingRequestViewModel, AccessCodeSubSiteMappingRequest>()
                .ForMember(dst => dst.AccessCodeSubSiteMappingRequestDetails, opt => opt.MapFrom(src => src.AccessCodeSubSiteMappingRequestDetailViewModels));
            Mapper.CreateMap<AccessCodeSubSiteMappingRequestDetailViewModel, AccessCodeSubSiteMappingRequestDetail>();
        }

        /// <summary>
        /// Configures the export user request view model.
        /// </summary>
        private static void ConfigureExportUserRequestViewModel()
        {
            Mapper.CreateMap<ExportUserRequestViewModel, UserListRequest>()
                .ForMember(dest => dest.StartOffset, dest => dest.Ignore());
        }

        /// <summary>
        /// Configures the digibieb access right view model.
        /// </summary>
        private static void ConfigureDigibiebAccessRightViewModel()
        {
            Mapper.CreateMap<ImportDigibiebAccessCodesViewModel, DigibiebImportItem>();
            Mapper.CreateMap<ImportDigibiebAccessViewModel, ImportDigibiebAccessRequest>();
            Mapper.CreateMap<DigibiebImportItem, ImportDigibiebAccessCodesViewModel>();
        }

        /// <summary>
        /// Configures the source access right change report view model.
        /// </summary>
        private static void ConfigureSourceAccessRightChangeReportViewModel()
        {
            Mapper.CreateMap<SourceAccessRightsChange, SourceAccessRightChangeViewModel>();
        }

        /// <summary>
        /// Configures the help center step view model.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureHelpCenterStepViewModel()
        {
            Mapper.CreateMap<HelpCenterStepViewModel, StepInformation>()
                .ForSourceMember(dest => dest.File, opt => opt.Ignore())
                .ForSourceMember(dest => dest.TopicId, opt => opt.Ignore())
                .ForSourceMember(dest => dest.IsSaveNew, opt => opt.Ignore())
                .ForSourceMember(dest => dest.FrontEndActionMessageViewModel, opt => opt.Ignore());

            Mapper.CreateMap<StepInformation, HelpCenterStepViewModel>()
                .ForMember(dest => dest.File, opt => opt.Ignore())
                .ForMember(dest => dest.TopicId, opt => opt.Ignore())
                .ForMember(dest => dest.IsSaveNew, opt => opt.Ignore())
                .ForMember(dest => dest.SubtopicTitle, opt => opt.Ignore())
                .ForMember(dest => dest.TopicTitle, opt => opt.Ignore())
                .ForMember(dest => dest.FrontEndActionMessageViewModel, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the help center list step view model.
        /// </summary>
        private static void ConfigureHelpCenterListStepViewModel()
        {
            Mapper.CreateMap<StepDetail, HelpCenterStepDetailViewModel>();
            Mapper.CreateMap<StepBreadcrumb, HelpCenterStepViewModel>()
                .ForMember(dest => dest.Id, dest => dest.Ignore())
                .ForMember(dest => dest.Description, dest => dest.Ignore())
                .ForMember(dest => dest.StepImage, dest => dest.Ignore())
                .ForMember(dest => dest.StepImageContentType, dest => dest.Ignore())
                .ForMember(dest => dest.SortingPriority, dest => dest.Ignore())
                .ForMember(dest => dest.TopicId, dest => dest.Ignore())
                .ForMember(dest => dest.IsSaveNew, dest => dest.Ignore())
                .ForMember(dest => dest.FrontEndActionMessageViewModel, dest => dest.Ignore())
                .ForMember(dest => dest.File, dest => dest.Ignore())
                .ForMember(dest => dest.SubtopicId, dest => dest.Ignore())
                .ForMember(dest => dest.IsEnabled, dest => dest.Ignore());
        }

        /// <summary>
        /// Configures the help center subtopic detail view model.
        /// </summary>
        private static void ConfigureHelpCenterSubtopicDetailViewModel()
        {
            Mapper.CreateMap<Subtopic, SubtopicDetailViewModel>()
                .ForMember(dst => dst.FrontEndActionMessageViewModel, opt => opt.Ignore())
                .ForMember(src => src.File, src => src.Ignore());

            Mapper.CreateMap<SubtopicDetailViewModel, Subtopic>()
                .ForSourceMember(dst => dst.FrontEndActionMessageViewModel, opt => opt.Ignore())
                .ForSourceMember(dst => dst.File, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the help center topic detail view model.
        /// </summary>
        private static void ConfigureHelpCenterTopicDetailViewModel()
        {
            Mapper.CreateMap<Topic, HelpCenterTopicDetailViewModel>()
                .ForMember(dst => dst.FrontEndActionMessageViewModel, opt => opt.Ignore())
                .ForMember(src => src.File, src => src.Ignore())
                .ForMember(src => src.Languages, src => src.Ignore());

            Mapper.CreateMap<HelpCenterTopicDetailViewModel, Topic>()
                .ForSourceMember(dst => dst.FrontEndActionMessageViewModel, opt => opt.Ignore())
                .ForSourceMember(dst => dst.File, opt => opt.Ignore())
                .ForSourceMember(src => src.Languages, src => src.Ignore());
        }

        /// <summary>
        /// Configures the feedback list request.
        /// </summary>
        private static void ConfigureFeedbackListRequest()
        {
            Mapper.CreateMap<FeedbackListRequestViewModel, FeedbackListRequest>();
        }

        /// <summary>
        /// Configures the library credit.
        /// </summary>
        private static void ConfigureLibraryCredit()
        {
            Mapper.CreateMap<LI.Model.BusinessModel.Publisher.LibraryCredit, LibraryCreditDetailViewModel>()
                .ForMember(dst => dst.CreditStartDate, opt => opt.Ignore())
                .ForMember(dst => dst.CreditEndDate, opt => opt.Ignore())
                .ForMember(dst => dst.BookAmount, opt => opt.Ignore())
                .ForMember(dst => dst.IsActive, opt => opt.Ignore());
            Mapper.CreateMap<LibraryCreditDetailViewModel, LI.Model.BusinessModel.Publisher.LibraryCredit>()
                .ForMember(dst => dst.BalanceAmount, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the library book collection.
        /// </summary>
        private static void ConfigureLibraryBookCollection()
        {
            Mapper.CreateMap<SubSiteAccess, LibraryBookSubSiteAccessViewModel>()
                .ForMember(dst => dst.IsAccess, opt => opt.MapFrom(src => src.HasAccess))
                .ForSourceMember(dst => dst.IsDefault, opt => opt.Ignore())
                .ForSourceMember(dst => dst.IsExclude, opt => opt.Ignore());
            Mapper.CreateMap<LibraryBookCollectionAccessDetail, LibraryBookAccessDetailViewModel>();
        }

        /// <summary>
        /// Configures the library book.
        /// </summary>
        private static void ConfigureLibraryBook()
        {
            Mapper.CreateMap<LibraryBookUploadViewModel, LibraryBookUploadRequest>()
                .ForMember(dst => dst.UploadedOnDateTime, opt => opt.Ignore())
                .ForMember(dst => dst.UploadedByUserId, opt => opt.Ignore())
                .ForMember(dst => dst.PublisherCompanyId, opt => opt.Ignore())
                .ForMember(dst => dst.PublicationDate, opt => opt.Ignore())
                .ForMember(dst => dst.Uuid, opt => opt.Ignore())
                .ForMember(dst => dst.Price, opt => opt.Ignore())
                .ForMember(dst => dst.Authors, opt => opt.MapFrom(src => src.Authors))
                .ForSourceMember(dst => dst.CoverImage, opt => opt.Ignore())
                .ForSourceMember(dst => dst.Document, opt => opt.Ignore())
                .ForSourceMember(dst => dst.LibraryCollectionNames, opt => opt.Ignore())
                .ForSourceMember(dst => dst.HasValidKnowhowConfiguration, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the library catalog.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        private static void ConfigureLibraryCatalog()
        {
            Mapper.CreateMap<LibraryCatalogDocument, LibraryCatalogDocumentViewModel>()
                .ForMember(dst => dst.LibraryCatalogInformation, opt => opt.Ignore())
                .ForMember(dst => dst.LawArea, opt => opt.Ignore())
                .ForMember(dst => dst.Topic, opt => opt.Ignore());

            Mapper.CreateMap<LibraryCatalogDetail, LibraryCatalogViewModel>()
                .ForMember(dst => dst.Document, opt => opt.Ignore())
                .ForMember(dst => dst.CoverImage, opt => opt.Ignore())
                .ForMember(dst => dst.DocumentTypes, opt => opt.Ignore())
                .ForMember(dst => dst.FrontEndActionMessageViewModel, opt => opt.Ignore())
                .ForMember(dst => dst.LawAreaList, opt => opt.Ignore())
                .ForMember(dst => dst.Publishers, opt => opt.Ignore())
                .ForMember(dst => dst.PublicationDate, opt => opt.Ignore())
                .ForMember(dst => dst.Keywords, opt => opt.MapFrom(dst => dst.Keywords))
                .ForMember(dst => dst.LibraryCatalogUrls, opt => opt.MapFrom(dst => dst.LibraryCatalogUrls))
                .ForMember(dst => dst.IsbnSearch, opt => opt.Ignore())
                .ForMember(dst => dst.IsLibraryBookCoverImage, opt => opt.Ignore())
                .ForSourceMember(dst => dst.DocumentId, opt => opt.Ignore())
                .ForSourceMember(dst => dst.UniqueId, opt => opt.Ignore())
                .ForSourceMember(dst => dst.IsUploaded, opt => opt.Ignore())
                .ForSourceMember(dst => dst.PublicationDate, opt => opt.Ignore())
                .ForMember(dst => dst.TopicList, opt => opt.Ignore())
                .ForMember(dst => dst.FileOperation, opt => opt.Ignore())
                .ForMember(dst => dst.CoverImageOperation, opt => opt.Ignore())
                .ForMember(dst => dst.IsCoverImageUploaded, opt => opt.Ignore())
                .ForMember(dst => dst.PdfDocumentUrl, opt => opt.Ignore());

            Mapper.CreateMap<LibraryCatalogViewModel, LibraryCatalogSaveRequest>()
                .ForMember(dst => dst.CompanyId, opt => opt.Ignore())
                .ForMember(dst => dst.UniqueId, opt => opt.Ignore())
                .ForMember(dst => dst.PublicationDate, opt => opt.Ignore())
                .ForMember(dst => dst.CoverImageFile, opt => opt.Ignore())
                .ForMember(dst => dst.Action, opt => opt.Ignore())
                .ForMember(dst => dst.IssueYear, opt => opt.Ignore())
                .ForMember(dst => dst.ActionByUserId, opt => opt.Ignore())
                .ForMember(dst => dst.Keywords, opt => opt.MapFrom(dst => dst.Keywords))
                .ForMember(dst => dst.LibraryCatalogUrls, opt => opt.MapFrom(dst => dst.LibraryCatalogUrls))
                .ForSourceMember(dst => dst.PublicationDate, opt => opt.Ignore())
                .ForSourceMember(dst => dst.Publishers, opt => opt.Ignore())
                .ForSourceMember(dst => dst.LawAreas, opt => opt.Ignore())
                .ForSourceMember(dst => dst.DocumentTypes, opt => opt.Ignore())
                .ForSourceMember(dst => dst.CoverImage, opt => opt.Ignore())
                .ForSourceMember(dst => dst.Document, opt => opt.Ignore())
                .ForSourceMember(dst => dst.FrontEndActionMessageViewModel, opt => opt.Ignore())
                .ForSourceMember(dst => dst.IsbnSearch, opt => opt.Ignore())
                .ForSourceMember(dst => dst.IsLibraryBookCoverImage, opt => opt.Ignore())
                .ForMember(dst => dst.BibisCode, opt => opt.Ignore())
                .ForMember(dst => dst.FileName, opt => opt.Ignore())
                .ForMember(dst => dst.FileLocation, opt => opt.Ignore())
                .ForMember(dst => dst.CompanyName, opt => opt.Ignore())
                .ForMember(dst => dst.UserEmail, opt => opt.Ignore())
                .ForMember(dst => dst.BookCode, opt => opt.Ignore());

            Mapper.CreateMap<LibraryCatalogInformation, LibraryCatalogInformationViewModel>()
                .ForMember(dst => dst.HideCheckInAndCheckout, opt => opt.Ignore());
            Mapper.CreateMap<LibraryCatalogInformationViewModel, LibraryCatalogInformation>()
                .ForSourceMember(src => src.HideCheckInAndCheckout, opt => opt.Ignore());
            Mapper.CreateMap<LibraryCatalogUrlViewModel, LibraryCatalogUrl>().ReverseMap();
            Mapper.CreateMap<BookMetadata, BookMetadataResponse>()
                .ForMember(dst => dst.Authors, opt => opt.MapFrom(dst => dst.Authors))
                .ForMember(dst => dst.LawAreas, opt => opt.MapFrom(dst => dst.LawAreas))
                .ForMember(dst => dst.DocumentTypes, opt => opt.MapFrom(dst => dst.DocumentTypes))
                .ForMember(dst => dst.Keywords, opt => opt.MapFrom(dst => dst.Keywords))
                .ForMember(dst => dst.Topics, opt => opt.MapFrom(dst => dst.Topics));
            Mapper.CreateMap<LibraryCatalogRequest, LibraryCatalogExportRequest>()
                .ForMember(dst => dst.UserId, opt => opt.Ignore())
                .ForMember(dst => dst.CompanyId, opt => opt.Ignore());
            Mapper.CreateMap<LibraryCatalogExportRequest, LibraryCatalogRequest>()
                .ForMember(dst => dst.CatalogFilter, opt => opt.Ignore())
                .ForMember(dst => dst.CatalogSearchBy, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the search report view model.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureSearchReportViewModel()
        {
            Mapper.CreateMap<SearchReportData, SearchReportViewModel>()
                .ForMember(dst => dst.SubSites, opt => opt.MapFrom(dst => dst.SubSiteInformation))
                .ForMember(dst => dst.ReportPeriods, dst => dst.Ignore())
                .ForMember(dst => dst.SubSiteId, dst => dst.Ignore())
                .ForMember(dst => dst.SearchText, dst => dst.Ignore())
                .ForMember(dst => dst.Department, dst => dst.Ignore())
                .ForMember(dst => dst.StartDate, dst => dst.Ignore())
                .ForMember(dst => dst.EndDate, dst => dst.Ignore())
                .ForMember(dst => dst.ApplicationId, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriod, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegments, dst => dst.Ignore())
                .ForMember(dst => dst.Companies, dst => dst.Ignore())
                .ForMember(dst => dst.DisplayLimit, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegmentUnits, dst => dst.Ignore())
                .ForMember(dst => dst.IsFromSalesReportPage, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the automatic complete report view model.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureAutoCompleteReportViewModel()
        {
            Mapper.CreateMap<AutoCompleteReportData, AutoCompleteReportViewModel>()
                .ForMember(dst => dst.SubSites, opt => opt.MapFrom(dst => dst.SubSiteInformation))
                .ForMember(dst => dst.SubSiteId, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriods, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriod, dst => dst.Ignore())
                .ForMember(dst => dst.StartDate, dst => dst.Ignore())
                .ForMember(dst => dst.EndDate, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegmentNames, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegments, dst => dst.Ignore())
                .ForMember(dst => dst.CompanyIds, dst => dst.Ignore())
                .ForMember(dst => dst.Companies, dst => dst.Ignore())
                .ForMember(dst => dst.ReportOption, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegmentUnits, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegmentUnitNames, dst => dst.Ignore())
                .ForMember(dst => dst.ReportName, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the user email view model.
        /// </summary>
        private static void ConfigureUserEmailViewModel()
        {
            Mapper.CreateMap<EmailToUsersRequest, EmailToUserViewModel>()
                .ForMember(dst => dst.CompanyName, opt => opt.Ignore())
                .ForMember(dst => dst.UserGroups, opt => opt.Ignore())
                .ForMember(dst => dst.FrontEndActionMessageViewModel, opt => opt.Ignore())
                .ForMember(dst => dst.EditorContent, opt => opt.MapFrom(src => src.EmailText));

            Mapper.CreateMap<EmailToUserViewModel, EmailToUsersRequest>()
                .ForMember(src => src.EmailTemplateData, opt => opt.Ignore())
                .ForMember(src => src.LoggedInUserId, opt => opt.Ignore())
                .ForMember(src => src.EmailText, opt => opt.MapFrom(src => src.EditorContent));
        }

        /// <summary>
        /// Configures the library catalog topic view model.
        /// </summary>
        private static void ConfigureLibraryCatalogTopicViewModel()
        {
            Mapper.CreateMap<LibraryCatalogTopicRequest, LibraryCatalogTopicViewModel>()
                .ForMember(src => src.FrontEndActionMessageViewModel, opt => opt.Ignore());
            Mapper.CreateMap<LibraryCatalogTopicViewModel, LibraryCatalogTopicRequest>()
                .ForMember(src => src.StartOffset, opt => opt.Ignore())
                .ForMember(src => src.AddedOn, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the academic bookshop view model.
        /// </summary>
        private static void ConfigureAcademicBookshopViewModel()
        {
            Mapper.CreateMap<OpenAccessBook, OpenAccessBookViewModel>()
                .ForMember(dst => dst.AccessTypeText, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the reporting module.
        /// </summary>
        private static void ConfigureReportingModule()
        {
            ConfigureCoreFiltersData();
            ConfigureChartData();
            ConfigureCatalogUsageReport();
            ConfigureSourceUsageReport();
            ConfigureGeneralReport();
            ConfigureLibraryReport();
            ConfigureBookshopReport();
            ConfigureSearchReport();
            ConfigureProductOverviewReport();
            ConfigureWoltersKluwerCollectionsReport();
        }


        /// <summary>
        /// Configures the core filters data.
        /// </summary>
        private static void ConfigureCoreFiltersData()
        {
            Mapper.CreateMap<Application, ApplicationViewModel>();
            Mapper.CreateMap<SubSiteInformation, SubSiteInformationViewModel>()
                .ForSourceMember(src => src.Code, src => src.Ignore())
                .ForSourceMember(src => src.DefaultTheme, src => src.Ignore())
                .ForSourceMember(src => src.IsDefault, src => src.Ignore());
        }

        /// <summary>
        /// Configures the models used in catalog usage reports.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureCatalogUsageReport()
        {
            Mapper.CreateMap<LI.Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportData, CatalogUsageReportViewModel>()
                .ForMember(dst => dst.SubSites, opt => opt.MapFrom(dst => dst.SubSiteInformation))
                .ForMember(dst => dst.Applications, opt => opt.MapFrom(dst => dst.Applications))
                .ForMember(dst => dst.SubSiteId, dst => dst.Ignore())
                .ForMember(dst => dst.ApplicationId, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegments, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegmentUnits, dst => dst.Ignore())
                .ForMember(dst => dst.StartDate, dst => dst.Ignore())
                .ForMember(dst => dst.EndDate, dst => dst.Ignore())
                .ForMember(dst => dst.Companies, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriods, dst => dst.Ignore())
                .ForMember(dst => dst.CatalogTransactionTypes, dst => dst.Ignore())
                .ForMember(dst => dst.CatalogTransactionType, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriod, dst => dst.Ignore());

            Mapper.CreateMap<CatalogUsageReportRequest, LI.Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportRequest>()
                .ForMember(dst => dst.UserId, dst => dst.Ignore());

            Mapper.CreateMap<LI.Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportResponse, CatalogUsageReportResponse>();
        }

        /// <summary>
        /// Configures the source usage report.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureSourceUsageReport()
        {
            Mapper.CreateMap<LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportData, SourceUsageReportViewModel>()
                .ForMember(dst => dst.SubSites, opt => opt.MapFrom(dst => dst.SubSiteInformation))
                .ForMember(dst => dst.Applications, opt => opt.MapFrom(dst => dst.Applications))
                .ForMember(dst => dst.Publishers, opt => opt.MapFrom(dst => dst.Publishers))
                .ForMember(dst => dst.SubSiteId, dst => dst.Ignore())
                .ForMember(dst => dst.StartDate, dst => dst.Ignore())
                .ForMember(dst => dst.EndDate, dst => dst.Ignore())
                .ForMember(dst => dst.ApplicationId, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegments, dst => dst.Ignore())
                .ForMember(dst => dst.Companies, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriods, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriod, dst => dst.Ignore())
                .ForMember(dst => dst.IsFromSalesReportPage, dst => dst.Ignore())
                .ForMember(src => src.Publisher, dst => dst.Ignore())
                .ForMember(src => src.CompanyId, dst => dst.Ignore())
                .ForMember(src => src.CompanyName, dst => dst.Ignore())
                .ForMember(src => src.OtherFilters, dst => dst.Ignore());

            Mapper.CreateMap<SourceUsageReportRequest, LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>()
                .ForMember(dst => dst.CompanyIds, opt => opt.MapFrom(dst => dst.CompanyIds))
                .ForMember(dst => dst.CustomerSegmentIds, opt => opt.MapFrom(dst => dst.CustomerSegmentIds))
                .ForMember(dst => dst.CustomerSegmentUnitIds, opt => opt.MapFrom(dst => dst.CustomerSegmentUnitIds))
                .ForMember(dst => dst.Publishers, opt => opt.MapFrom(dst => dst.Publishers))
                .ForMember(dst => dst.PublicationTitles, opt => opt.MapFrom(dst => dst.PublicationTitles))
                .ForMember(dst => dst.AccountManagers, opt => opt.MapFrom(dst => dst.AccountManagers))
                .ForMember(dst => dst.UserId, opt => opt.MapFrom(dst => dst.UserId))
                .ForSourceMember(src => src.IsFromSalesReportPage, dst => dst.Ignore())
                .ForSourceMember(src => src.Publisher, dst => dst.Ignore())
                .ForMember(dst => dst.IsScheduledReportRequest, dst => dst.Ignore())
                .ForMember(dst => dst.Email, dst => dst.Ignore())
                .ForMember(dst => dst.ScheduleType, dst => dst.Ignore())
                .ForMember(dst => dst.ScheduleName, dst => dst.Ignore());

            Mapper.CreateMap<SourceUsageReportData, SourceUsageReportResponse>()
                .ForMember(dst => dst.Charts, opt => opt.MapFrom(dst => dst.Charts))
                .ForMember(dst => dst.PreviousYearChartData, opt => opt.MapFrom(dst => dst.PreviousYearChartData))
                .ForMember(dst => dst.UniqueUsers, opt => opt.MapFrom(dst => dst.UniqueUsers))
                .ForMember(dst => dst.Years, opt => opt.MapFrom(dst => dst.Years));
        }

        /// <summary>
        /// Configures the general report.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureGeneralReport()
        {
            Mapper.CreateMap<GeneralReportData, GeneralReportViewModel>()
                .ForMember(dst => dst.SubSites, opt => opt.MapFrom(dst => dst.SubSiteInformation))
                .ForMember(dst => dst.Applications, opt => opt.MapFrom(dst => dst.Applications))
                .ForMember(dst => dst.SubSiteId, dst => dst.Ignore())
                .ForMember(dst => dst.StartDate, dst => dst.Ignore())
                .ForMember(dst => dst.EndDate, dst => dst.Ignore())
                .ForMember(dst => dst.ApplicationId, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegments, dst => dst.Ignore())
                .ForMember(dst => dst.Companies, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriods, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriod, dst => dst.Ignore())
                .ForMember(dst => dst.SearchTypeIds, dst => dst.Ignore())
                .ForMember(dst => dst.EventIds, dst => dst.Ignore())
                .ForMember(dst => dst.IsFromSalesReportPage, dst => dst.Ignore())
                .ForMember(dst => dst.AccountManagers, dst => dst.Ignore())
                .ForSourceMember(src => src.TotalRows, dst => dst.Ignore());

            Mapper.CreateMap<GeneralReportData, GeneralReportResponse>()
                .ForMember(dst => dst.Charts, opt => opt.MapFrom(dst => dst.Charts))
                .ForMember(dst => dst.PreviousYearChartData, opt => opt.MapFrom(dst => dst.PreviousYearChartData))
                .ForMember(dst => dst.UniqueUsers, opt => opt.MapFrom(dst => dst.UniqueUsers))
                .ForMember(dst => dst.Years, opt => opt.MapFrom(dst => dst.Years))
                .ForMember(dst => dst.TotalSearchType, dst => dst.Ignore())
                .ForSourceMember(src => src.TotalRows, dst => dst.Ignore());

            Mapper.CreateMap<GeneralReportRequest, LI.Model.BusinessModel.Reports.GeneralReport.GeneralReportRequest>()
                .ForMember(dst => dst.CompanyIds, opt => opt.MapFrom(dst => dst.CompanyIds))
                .ForMember(dst => dst.CustomerSegmentIds, opt => opt.MapFrom(dst => dst.CustomerSegmentIds))
                .ForMember(dst => dst.CustomerSegmentUnitIds, opt => opt.MapFrom(dst => dst.CustomerSegmentUnitIds))
                .ForMember(dst => dst.AccountManagers, opt => opt.MapFrom(dst => dst.AccountManagers))
                .ForMember(dst => dst.UserId, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the chart data.
        /// </summary>
        private static void ConfigureChartData()
        {
            Mapper.CreateMap<ChartData, Areas.Administrator.Models.Report.ChartData>()
                .ForSourceMember(src => src.Drilldown, src => src.Ignore())
                .ForSourceMember(src => src.Level, src => src.Ignore());
        }

        /// <summary>
        /// Configures the library report.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureLibraryReport()
        {
            Mapper.CreateMap<LI.Model.BusinessModel.Reports.Library.LibraryReportData, LibraryReportViewModel>()
                .ForMember(dst => dst.SubSites, opt => opt.MapFrom(dst => dst.SubSiteInformation))
                .ForMember(dst => dst.Applications, opt => opt.MapFrom(dst => dst.Applications))
                .ForMember(dst => dst.SubSiteId, dst => dst.Ignore())
                .ForMember(dst => dst.StartDate, dst => dst.Ignore())
                .ForMember(dst => dst.EndDate, dst => dst.Ignore())
                .ForMember(dst => dst.ApplicationId, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegments, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegmentUnits, dst => dst.Ignore())
                .ForMember(dst => dst.Companies, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriods, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriod, dst => dst.Ignore())
                .ForMember(dst => dst.OrderTypes, dst => dst.Ignore())
                .ForMember(src => src.Publisher, dst => dst.Ignore())
                .ForMember(src => src.CompanyId, dst => dst.Ignore())
                .ForMember(src => src.CompanyName, dst => dst.Ignore());

            Mapper.CreateMap<LibraryReportRequest, LI.Model.BusinessModel.Reports.Library.LibraryReportRequest>()
                .ForMember(dst => dst.UserId, dst => dst.Ignore());

            Mapper.CreateMap<LibraryBookSalesStatisticsReportRequest, LI.Model.BusinessModel.Reports.Library.LibraryBookSalesStatisticsReportRequest>()
                .ForMember(dst => dst.UserId, dst => dst.Ignore());

            Mapper.CreateMap<LibraryReportData, LibraryReportResponse>();
            Mapper.CreateMap<LI.Model.BusinessModel.Reports.Library.LibraryBookSalesStatisticsData, LibraryBookSalesStatisticsData>();
            Mapper.CreateMap<LI.Model.BusinessModel.Reports.Library.LibraryBookSalesStatistics, LibraryBookSalesStatistics>();

            Mapper.CreateMap<LibraryShopPurchaseReportRequest, LI.Model.BusinessModel.Reports.Library.LibraryShopPurchaseReportRequest>();
        }

        /// <summary>
        /// Configures the bookshop report.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureBookshopReport()
        {
            Mapper.CreateMap<BookshopTransactionReportRequest, LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopTransactionReportRequest>()
                .ForMember(dst => dst.ExportedBy, dst => dst.Ignore());
            Mapper.CreateMap<BookshopReportData, Areas.Administrator.ViewModel.Reports.BookshopTransactionReportResponse>();
            Mapper.CreateMap<LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopTransactionDetails, Areas.Administrator.ViewModel.Reports.BookshopTransactionDetails>();
            Mapper.CreateMap<BookshopReportData, BookshopReportViewModel>()
                .ForMember(dst => dst.StartDate, dst => dst.Ignore())
                .ForMember(dst => dst.EndDate, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriods, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriod, dst => dst.Ignore())
                .ForMember(dst => dst.Publisher, dst => dst.Ignore())
                .ForMember(dst => dst.CompanyId, dst => dst.Ignore())
                .ForMember(dst => dst.CompanyName, dst => dst.Ignore())
                .ForMember(dst => dst.Companies, dst => dst.Ignore())
                .ForMember(dst => dst.Statuses, dst => dst.Ignore())
                .ForSourceMember(src => src.TotalRows, dst => dst.Ignore())
                .ForSourceMember(src => src.BookshopTransactionDetails, dst => dst.Ignore());

            Mapper.CreateMap<BookshopReportDataRequest, LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopReportDataRequest>()
                .ForMember(dst => dst.ExportedBy, dst => dst.Ignore())
                .ForMember(dst => dst.IsScheduledReportRequest, dst => dst.Ignore())
                .ForMember(dst => dst.Email, dst => dst.Ignore())
                .ForMember(dst => dst.ScheduleType, dst => dst.Ignore())
                .ForMember(dst => dst.ScheduleName, dst => dst.Ignore());
            Mapper.CreateMap<LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopReportResponse, Areas.Administrator.Models.Report.BookshopReportResponse>();
            Mapper.CreateMap<BookshopTeacherQuestionnaireReportRequest, LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopTeacherQuestionnaireReportRequest>()
                .ForMember(dst => dst.ExportedBy, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the search report.
        /// </summary>
        private static void ConfigureSearchReport()
        {
            Mapper.CreateMap<Areas.Administrator.Models.Report.SearchReportRequest, LI.Model.BusinessModel.Reports.Search.SearchReportRequest>()
                .ForMember(dst => dst.UserId, dst => dst.Ignore())
                .ForMember(dst => dst.IsApplySearchPerformance, dst => dst.Ignore())
                .ForMember(dst => dst.IsScheduledReportRequest, dst => dst.Ignore())
                .ForMember(dst => dst.Email, dst => dst.Ignore())
                .ForMember(dst => dst.ScheduleType, dst => dst.Ignore())
                .ForMember(dst => dst.ScheduleName, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the product overview report.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureProductOverviewReport()
        {
            Mapper.CreateMap<LI.Model.BusinessModel.Reports.ProductOverview.ProductOverviewReportFilterData, ProductOverviewReportViewModel>()
                .ForMember(dst => dst.SubSites, opt => opt.MapFrom(dst => dst.SubSiteInformation))
                .ForMember(dst => dst.SubSiteId, dst => dst.Ignore())
                .ForMember(dst => dst.AccessType, dst => dst.Ignore())
                .ForMember(dst => dst.LawAreaOptions, dst => dst.Ignore())
                .ForMember(dst => dst.IsFromSalesReportPage, dst => dst.Ignore())
                .ForMember(dst => dst.Companies, dst => dst.Ignore())
                .ForMember(dst => dst.SourceAccessRightsChangeData, opt => opt.Ignore())
                .ForSourceMember(src => src.SourceAccessRightsChangeData, opt => opt.Ignore())
                .ForMember(dst => dst.SalesReportPageHashCode, opt => opt.Ignore());
            Mapper.CreateMap<LI.Model.BusinessModel.Reports.ProductOverview.ProductOverviewReportData, ProductOverviewReportData>();
            Mapper.CreateMap<LI.Model.BusinessModel.Reports.ProductOverview.ProductOverviewReportResponse, ProductOverviewReportResponse>()
                .ForMember(dst => dst.ProductOverviewReportData, opt => opt.MapFrom(dst => dst.ProductOverviewReportData));
            Mapper.CreateMap<ProductOverviewReportRequest, LI.Model.BusinessModel.Reports.ProductOverview.ProductOverviewReportRequest>()
                .ForMember(dst => dst.IsExportReport, opt => opt.Ignore())
                .ForSourceMember(src => src.IsFromSalesReportPage, dst => dst.Ignore())
                .ForMember(dst => dst.IsScheduledReportRequest, dst => dst.Ignore())
                .ForMember(dst => dst.Email, dst => dst.Ignore())
                .ForMember(dst => dst.ScheduleType, dst => dst.Ignore())
                .ForMember(dst => dst.ScheduleName, dst => dst.Ignore())
                .ForSourceMember(dst => dst.SalesReportPageHashCode, opt => opt.Ignore());
            Mapper.CreateMap<SourceAccessRightsChangeReportRequest, LI.Model.BusinessModel.Reports.ProductOverview.SourceAccessRightsChangeReportRequest>()
                .ForSourceMember(dst => dst.CompanyId, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the users report.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureUsersReport()
        {
            Mapper.CreateMap<LI.Model.BusinessModel.Reports.Users.UsersReportData, UsersReportViewModel>()
                .ForMember(dst => dst.SubSites, opt => opt.MapFrom(dst => dst.SubSiteInformation))
                .ForMember(dst => dst.SubSiteId, dst => dst.Ignore())
                .ForMember(dst => dst.StartDate, dst => dst.Ignore())
                .ForMember(dst => dst.EndDate, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegments, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegmentUnits, dst => dst.Ignore())
                .ForMember(dst => dst.CompanyId, dst => dst.Ignore())
                .ForMember(dst => dst.Companies, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriods, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriod, dst => dst.Ignore());

            Mapper.CreateMap<UsersReportRequest, LI.Model.BusinessModel.Reports.Users.UsersReportRequest>();

            Mapper.CreateMap<LI.Model.BusinessModel.Reports.Users.UsersReportChartData, UsersReportChartData>();

            Mapper.CreateMap<LI.Model.BusinessModel.Reports.Users.UsersReportResponse, UsersReportResponse>();

            Mapper.CreateMap<UserActivityReportRequest, LI.Model.BusinessModel.Reports.Users.UserActivityReportRequest>()
            .ForMember(dest => dest.IsScheduledReportRequest, opt => opt.Ignore())
            .ForMember(dest => dest.Email, opt => opt.Ignore())
            .ForMember(dest => dest.ScheduleType, opt => opt.Ignore())
            .ForMember(dest => dest.ScheduleName, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the NPS report.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureNpsReport()
        {
            Mapper.CreateMap<LI.Model.BusinessModel.Reports.Nps.NpsReportData, NpsReportViewModel>()
                .ForMember(dst => dst.SubSites, opt => opt.MapFrom(dst => dst.SubSiteInformation))
                .ForMember(dst => dst.SubSiteId, dst => dst.Ignore())
                .ForMember(dst => dst.StartDate, dst => dst.Ignore())
                .ForMember(dst => dst.EndDate, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegments, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegmentUnits, dst => dst.Ignore())
                .ForMember(dst => dst.CompanyId, dst => dst.Ignore())
                .ForMember(dst => dst.Companies, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriods, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriod, dst => dst.Ignore())
                .ForMember(dst => dst.UserType, dst => dst.Ignore())
                .ForMember(dst => dst.UsageType, dst => dst.Ignore())
                .ForMember(dst => dst.Years, dst => dst.Ignore())
                .ForMember(dst => dst.ReportYear, dst => dst.Ignore());

            Mapper.CreateMap<NpsReportRequest, LI.Model.BusinessModel.Reports.Nps.NpsReportRequest>()
                .ForMember(dst => dst.CompanyIds, opt => opt.MapFrom(dst => dst.CompanyIds))
                .ForMember(dst => dst.UserId, dst => dst.Ignore())
                .ForMember(dst => dst.IsScheduledReportRequest, dst => dst.Ignore())
                .ForMember(dst => dst.Email, dst => dst.Ignore())
                .ForMember(dst => dst.ScheduleType, dst => dst.Ignore())
                .ForMember(dst => dst.ScheduleName, dst => dst.Ignore());

            Mapper.CreateMap<LI.Model.BusinessModel.Reports.Nps.NpsReportChartData, NpsReportChartData>();

            Mapper.CreateMap<LI.Model.BusinessModel.Reports.Nps.NpsResponsesReportData, NpsResponsesReportData>();

            Mapper.CreateMap<LI.Model.BusinessModel.Reports.Nps.NpsReportResponse, NpsReportResponse>();

            Mapper.CreateMap<LI.Model.BusinessModel.Reports.Nps.NpsUsageTypeReportResponse, NpsUsageTypeReportResponse>();

            Mapper.CreateMap<LI.Model.BusinessModel.Reports.Nps.NpsUserMetadata, NpsUserMetadataViewModel>();
        }

        /// <summary>
        /// Configures the wolters kluwer collections report.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureWoltersKluwerCollectionsReport()
        {
            Mapper.CreateMap<WoltersKluwerCollectionsReportFilterData, WoltersKluwerCollectionsReportViewModel>()
                .ForMember(dst => dst.SubSites, opt => opt.MapFrom(dst => dst.SubSiteInformation))
                .ForMember(dst => dst.SubSiteId, dst => dst.Ignore())
                .ForMember(dst => dst.LawAreaOptions, dst => dst.Ignore())
                .ForMember(dst => dst.Collections, dst => dst.Ignore())
                .ForMember(dst => dst.Companies, dst => dst.Ignore())
                .ForMember(dst => dst.IsFromSalesReportPage, opt => opt.Ignore())
                .ForMember(dst => dst.SalesReportPageHashCode, opt => opt.Ignore());
            Mapper.CreateMap<Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportRequest, LI.Model.BusinessModel.Reports.WoltersKluwerCollections.WoltersKluwerCollectionsReportRequest>()
                .ForMember(dst => dst.IsExportReport, opt => opt.Ignore())
                .ForMember(dst => dst.ExportedBy, opt => opt.Ignore())
                .ForSourceMember(dst => dst.IsFromSalesReportPage, opt => opt.Ignore())
                .ForMember(dst => dst.IsScheduledReportRequest, dst => dst.Ignore())
                .ForMember(dst => dst.Email, dst => dst.Ignore())
                .ForMember(dst => dst.ScheduleType, dst => dst.Ignore())
                .ForMember(dst => dst.ScheduleName, dst => dst.Ignore())
                .ForSourceMember(dst => dst.SalesReportPageHashCode, opt => opt.Ignore());

            Mapper.CreateMap<WoltersKluwerCollectionsReportViewModel, WoltersKluwerCollectionsReportFilterData>()
                .ForMember(dst => dst.Collections, opt => opt.Ignore())
                .ForMember(dst => dst.Companies, opt => opt.Ignore())
                .ForSourceMember(dst => dst.IsFromSalesReportPage, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the user satisfaction score report.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureUserSatisfactionScoreReport()
        {
            Mapper.CreateMap<LI.Model.BusinessModel.Reports.UserSatisfactionScore.UserSatisfactionScoreData, UserSatisfactionScoreReportViewModel>()
                .ForMember(dst => dst.StartDate, dst => dst.Ignore())
                .ForMember(dst => dst.EndDate, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegments, dst => dst.Ignore())
                .ForMember(dst => dst.CustomerSegmentUnits, dst => dst.Ignore())
                .ForMember(dst => dst.Companies, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriods, dst => dst.Ignore())
                .ForMember(dst => dst.ReportPeriod, dst => dst.Ignore());

            Mapper.CreateMap<UserSatisfactionScoreReportRequest, LI.Model.BusinessModel.Reports.UserSatisfactionScore.UserSatisfactionScoreReportRequest>()
                .ForMember(dst => dst.CompanyIds, opt => opt.MapFrom(dst => dst.CompanyIds))
                .ForMember(dst => dst.UserId, dst => dst.Ignore());

            Mapper.CreateMap<LI.Model.BusinessModel.Reports.UserSatisfactionScore.UserSatisfactionScoreData, UserSatisfactionScoreReportResponse>()
                .ForSourceMember(src => src.Companies, opt => opt.Ignore())
                .ForSourceMember(src => src.CustomerSegmentUnitItems, opt => opt.Ignore())
                .ForSourceMember(src => src.CustomerSegmentItems, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the internal content module.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureInternalContentModule()
        {
            Mapper.CreateMap<InternalContentViewModel, SaveInternalContentRequest>()
                .ForMember(dst => dst.CompanyId, opt => opt.Ignore())
                .ForMember(dst => dst.UploadedByUserId, opt => opt.Ignore())
                .ForMember(dst => dst.Text, opt => opt.Ignore())
                .ForMember(dst => dst.IsOpenInViewer, opt => opt.MapFrom(dst => !dst.IsOpenPdfDocument))
                .ForMember(dst => dst.UploadedFileName, opt => opt.Ignore())
                .ForMember(dst => dst.PublicationDate, opt => opt.Ignore())
                .ForMember(dst => dst.EnactmentDate, opt => opt.Ignore())
                .ForMember(dst => dst.UserId, opt => opt.Ignore())
                .ForMember(dst => dst.Id, opt => opt.Ignore())
                .ForMember(dst => dst.Action, opt => opt.Ignore())
                .ForMember(dst => dst.UniqueId, opt => opt.Ignore())
                .ForMember(dst => dst.FileLocation, opt => opt.Ignore())
                .ForMember(dst => dst.IsFileUploaded, opt => opt.Ignore())
                .ForMember(dst => dst.IsUploadedToBackEnd, opt => opt.Ignore());

            Mapper.CreateMap<InternalContentDetail, InternalContentViewModel>()
                .ForMember(dst => dst.DocumentRelationOptions, opt => opt.Ignore())
                .ForMember(dst => dst.LawAreaOptions, opt => opt.Ignore())
                .ForMember(dst => dst.IsOpenPdfDocument, opt => opt.MapFrom(dst => !dst.IsOpenInViewer))
                .ForMember(dst => dst.LawOptions, opt => opt.Ignore())
                .ForMember(dst => dst.Document, opt => opt.Ignore())
                .ForMember(dst => dst.FileOperation, opt => opt.Ignore())
                .ForMember(dst => dst.PdfDocumentUrl, opt => opt.Ignore())
                .ForMember(dst => dst.FrontEndActionMessageViewModel, opt => opt.Ignore())
                .ForMember(dst => dst.Summary, opt => opt.MapFrom(dst => dst.Text));

            Mapper.CreateMap<InternalContentDetail, InternalContentMetadataViewModel>()
                .ForMember(dst => dst.DocumentRelationOptions, opt => opt.Ignore())
                .ForMember(dst => dst.LawAreaOptions, opt => opt.Ignore())
                .ForMember(dst => dst.IsOpenPdfDocument, opt => opt.MapFrom(dst => !dst.IsOpenInViewer))
                .ForMember(dst => dst.LawOptions, opt => opt.Ignore())
                .ForMember(dst => dst.Document, opt => opt.Ignore())
                .ForMember(dst => dst.FileOperation, opt => opt.Ignore())
                .ForMember(dst => dst.PdfDocumentUrl, opt => opt.Ignore())
                .ForMember(dst => dst.FrontEndActionMessageViewModel, opt => opt.Ignore())
                .ForMember(dst => dst.Summary, opt => opt.MapFrom(dst => dst.Text))
                .ForMember(dst => dst.Author, opt => opt.Ignore())
                .ForMember(dst => dst.LawArea, opt => opt.Ignore())
                .ForMember(dst => dst.Keyword, opt => opt.Ignore())
                .ForMember(dst => dst.FileLocation, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the report export schedule module.
        /// </summary>
        private static void ConfigureReportExportScheduleModule()
        {
            Mapper.CreateMap<Areas.Administrator.Models.Report.ReportExportScheduleData<Areas.Administrator.Models.Report.SearchReportRequest>, LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.Search.SearchReportRequest>>()
                .ForMember(dst => dst.ScheduledFor, opt => opt.Ignore());
            Mapper.CreateMap<Areas.Administrator.Models.Report.ReportExportScheduleData<SourceUsageReportRequest>, LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>>()
                .ForMember(dst => dst.ScheduledFor, opt => opt.Ignore());
            Mapper.CreateMap<Areas.Administrator.Models.Report.ReportExportScheduleData<ProductOverviewReportRequest>, LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.ProductOverview.ProductOverviewReportRequest>>()
                .ForMember(dst => dst.ScheduledFor, opt => opt.Ignore());
            Mapper.CreateMap<Areas.Administrator.Models.Report.ReportExportScheduleData<Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportRequest>, LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.WoltersKluwerCollections.WoltersKluwerCollectionsReportRequest>>()
                .ForMember(dst => dst.ScheduledFor, opt => opt.Ignore());
            Mapper.CreateMap<Areas.Administrator.Models.Report.ReportExportScheduleData<BookshopTransactionReportRequest>, LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopTransactionReportRequest>>()
                .ForMember(dst => dst.ScheduledFor, opt => opt.Ignore());
            Mapper.CreateMap<Areas.Administrator.Models.Report.ReportExportScheduleData<BookshopReportDataRequest>, LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopReportDataRequest>>()
                .ForMember(dst => dst.ScheduledFor, opt => opt.Ignore());
            Mapper.CreateMap<Areas.Administrator.Models.Report.ReportExportScheduleData<NpsReportRequest>, LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.Nps.NpsReportRequest>>()
                .ForMember(dst => dst.ScheduledFor, opt => opt.Ignore());
            Mapper.CreateMap<Areas.Administrator.Models.Report.ReportExportScheduleData<BookshopTeacherQuestionnaireReportRequest>, LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopTeacherQuestionnaireReportRequest>>()
                .ForMember(dst => dst.ScheduledFor, opt => opt.Ignore());
            Mapper.CreateMap<Areas.Administrator.Models.Report.ReportExportScheduleData<UserActivityReportRequest>, LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.Users.UserActivityReportRequest>>()
                .ForMember(dst => dst.ScheduledFor, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the query assistant module.
        /// </summary>
        private static void ConfigureQueryAssistantModule()
        {
            Mapper.CreateMap<QueryAssistantConfigurationRequest, QueryAssistantConfigurationViewModel>()
                .ForSourceMember(dst => dst.AddedBy, opt => opt.Ignore())
                .ForSourceMember(dst => dst.ModifiedBy, opt => opt.Ignore())
                .ForMember(dst => dst.FrontEndActionMessageViewModel, opt => opt.Ignore());
            Mapper.CreateMap<QueryAssistantConfigurationViewModel, QueryAssistantConfigurationRequest>()
                .ForMember(dst => dst.AddedBy, opt => opt.Ignore())
                .ForMember(dst => dst.ModifiedBy, opt => opt.Ignore());
            Mapper.CreateMap<QueryAssistantConfigurationViewModel, QueryAssistantConfigurationResponse>();
            Mapper.CreateMap<QueryAssistantConfigurationResponse, QueryAssistantConfigurationViewModel>()
                .ForMember(dst => dst.FrontEndActionMessageViewModel, opt => opt.Ignore());
            Mapper.CreateMap<Areas.Administrator.Models.QueryAssistantConfigurationData, QueryAssistantConfigurationData>()
                .ForMember(dst => dst.CreatedOn, opt => opt.Ignore());
            Mapper.CreateMap<QueryAssistantConfigurationData, Areas.Administrator.Models.QueryAssistantConfigurationData>()
                .ForMember(dst => dst.DisplayDate, opt => opt.Ignore());

        }
        #endregion
    }
}