using AutoMapper;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.Library;
using LI.Model.BusinessModel.Nps;
using LI.Model.BusinessModel.Publisher;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.Lexicon;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.Model.BusinessModel.Search.Suggestion;
using LI.Model.BusinessModel.Settings;
using LI.Model.BusinessModel.Source;
using LI.Model.BusinessModel.User;
using LI.Web.Areas.Administrator.Models.Library;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Areas.Administrator.ViewModel.Reports;
using LI.Web.Model;
using LI.Web.Model.Document;
using LI.Web.ViewModel;
using LI.Web.ViewModel.AcademicBookshop;
using LI.Web.ViewModel.Document;
using LI.Web.ViewModel.HelpCenter;
using LI.Web.ViewModel.Lexicon;
using LI.Web.ViewModel.Logging;
using LI.Web.ViewModel.Search;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using AutoCompleteSuggestion = LI.Model.BusinessModel.Search.AutoCompleteSuggestion;
using DecafMetadata = LI.Web.Model.DecafMetadata;
using DigibiebPublisherBooksProviderRequest = LI.Web.Areas.Administrator.Models.Library.DigibiebPublisherBooksProviderRequest;
using LawConversion = LI.Model.BusinessModel.Settings.LawConversion;
using LawConversionResponse = LI.Model.BusinessModel.Settings.LawConversionResponse;
using OrderConfirmationRequest = LI.Web.Model.OrderConfirmationRequest;
using PublisherContract = LI.Model.BusinessModel.Publisher.PublisherContract;
using SourcePreviewRequest = LI.Model.BusinessModel.Search.SourceSearch.SourcePreviewRequest;
using SourcePreviewWebRequest = LI.Web.Model.SourcePreviewRequest;
using StepDetailViewModel = LI.Web.ViewModel.HelpCenter.StepDetailViewModel;
using StepViewModel = LI.Web.ViewModel.HelpCenter.StepViewModel;
using TopicDetailViewModel = LI.Web.ViewModel.HelpCenter.TopicDetailViewModel;

namespace LI.Web.Core.Mapping
{
    /// <summary>
    /// Default Profile class used for auto mapper.
    /// </summary>
    [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class DefaultProfile : Profile
    {
        #region Methods

        /// <summary>
        /// Override this method in a derived class and call the CreateMap method to associate that map with this profile.
        ///             Avoid calling the 
        /// <see cref="T:AutoMapper.Mapper" /> class from this method.
        /// </summary>
        protected override void Configure()
        {
            ConfigureFeedbackViewModel();
            ConfigureForgotPasswordViewModel();
            ConfigureRegistrationViewModel();
            ConfigureUniversityDetailViewModel();
            ConfigureSaveDocumentInDossierViewModel();
            ConfigureSaveNewDocumentViewModel();
            ConfigureUserSharingDataViewModel();
            ConfigureAppUserWithSiteSelection();
            ConfigureKnowhowCustomerIntegrationDataViewModel();
            ConfigureAnnotationViewModel();
            ConfigurePublisherContractViewModel();
            ConfigureAdvanceFiltersViewModel();
            ConfigureAlertNewsletterViewModel();
            ConfigureSubDossierLinkedAlertViewModel();
            ConfigureDocumentOptionViewModel();
            ConfigureInterestingTermViewModel();
            ConfigureTextSearchAutoCompleteSuggestion();
            ConfigureAlertOptionViewModel();
            ConfigureCustomFilterOptionViewModel();
            ConfigureDossierOptionViewModel();
            ConfigureDossierResultOptionViewModel();
            ConfigureSourceOptionViewModel();
            ConfigureScopedSearcher();
            ConfigureSpecialFeatureLinkAccess();
            ConfigureDocumentBookmarkViewModel();
            ConfigureDigibiebViewModel();
            ConfigureHelpCenterTopicViewModel();
            ConfigureHelpCenterSubtopicViewModel();
            ConfigureHelpCenterStepViewModel();
            ConfigureHelpCenterTopicExportViewModel();
            ConfigureHelpCenterSubtopicExportViewModel();
            ConfigureSourcePreviewRequest();
            ConfigureLibraryAlertModel();
            ConfigureJelViewModel();
            ConfigureDocumentChapterDetailViewModel();
            ConfigureBookshopModule();
            ConfigureBatchJobDetailViewModel();
            ConfigureLawConversionTable();
            ConfigureDecafModel();
            ConfigureDocumentAnnotationViewModel();
            ConfigureTeacherModule();
            ConfigureNpsModule();
            ConfigureNavigationFilterViewModel();
            ConfigureReportScheduleModule();
            ConfigureDocumentHighlightedAnnotationViewModel();
            ConfigureDocumentAnnotationDossierNoteMapping();
            ConfigureBookOrder();

            //Configuration validation - NOTHING SHOULD BE PUT AFTER THIS LINE
            AdministratorProfile.Configure();
            Mapper.AssertConfigurationIsValid();
        }

        /// <summary>
        /// Configures the feedback view model.
        /// </summary>
        private static void ConfigureFeedbackViewModel()
        {
            Mapper.CreateMap<ViewModel.FeedbackViewModel, LI.Model.BusinessModel.Content.Feedback>()
                .ForMember(dst => dst.CompanyId, dst => dst.Ignore())
                .ForMember(dst => dst.EmailTemplateData, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the forgot password view model
        /// </summary>
        private static void ConfigureForgotPasswordViewModel()
        {
            Mapper.CreateMap<ForgotPasswordViewModel, ForgotPasswordRequest>()
                  .ForMember(dst => dst.BaseUrl, dst => dst.Ignore())
                  .ForMember(dst => dst.EmailTemplateData, dst => dst.Ignore())
                  .ForSourceMember(src => src.IsViewHomeButton, src => src.Ignore())
                  .ForSourceMember(src => src.FrontEndActionMessageViewModel, src => src.Ignore());
        }

        /// <summary>
        /// Configures the registration view model.
        /// </summary>
        private static void ConfigureRegistrationViewModel()
        {
            Mapper.CreateMap<RegistrationViewModel, RegistrationRequest>()
                  .ForMember(dst => dst.EmailTemplateData, dst => dst.Ignore())
                  .ForMember(dst => dst.IgnoreAutoSso, dst => dst.Ignore())
                  .ForSourceMember(src => src.IsRegistrationProcessed, src => src.Ignore())
                  .ForSourceMember(src => src.IgnoreAutoSso, src => src.Ignore())
                  .ForSourceMember(src => src.Captcha, src => src.Ignore());
        }

        /// <summary>
        /// Configures the university detail view model.
        /// </summary>
        private static void ConfigureUniversityDetailViewModel()
        {
            Mapper.CreateMap<UserInformationViewModel, UpdateUserInformationRequest>()
                  .ForMember(dst => dst.EmailTemplateData, dst => dst.Ignore())
                  .ForMember(dst => dst.UserStatus, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the save in dossier view model.
        /// </summary>
        private static void ConfigureSaveDocumentInDossierViewModel()
        {
            Mapper.CreateMap<SaveDocumentInDossierViewModel, SaveDocumentInDossierRequest>()
                  .ForSourceMember(src => src.FrontEndActionMessageViewModel, src => src.Ignore())
                  .ForSourceMember(src => src.ExistingDossiers, src => src.Ignore())
                  .ForSourceMember(src => src.DocumentId, src => src.Ignore());
        }

        /// <summary>
        /// Configures the save new document view model.
        /// </summary>
        private static void ConfigureSaveNewDocumentViewModel()
        {
            Mapper.CreateMap<SaveDocumentInDossierViewModel, DossierRequest>()
                .ForMember(dst => dst.ParentNewsletterId, dst => dst.Ignore())
                .ForMember(dst => dst.NewsletterOwnerId, dst => dst.Ignore())
                .ForSourceMember(src => src.CompanyId, src => src.Ignore())
                .ForSourceMember(src => src.CurrentlyOpenedDossierId, src => src.Ignore())
                .ForSourceMember(src => src.DocumentId, src => src.Ignore())
                .ForSourceMember(src => src.DossierDocuments, src => src.Ignore())
                .ForSourceMember(src => src.DossierId, src => src.Ignore())
                .ForSourceMember(src => src.ExistingDossiers, src => src.Ignore())
                .ForMember(src => src.IsDefaultNotesDossier, src => src.Ignore())
                .ForSourceMember(src => src.FrontEndActionMessageViewModel, src => src.Ignore());
        }

        /// <summary>
        /// Configures the user sharing data view model.
        /// </summary>
        private static void ConfigureUserSharingDataViewModel()
        {
            Mapper.CreateMap<UserSharingDataViewModel, UserSharingData>();
            Mapper.CreateMap<UserSharingData, UserSharingDataViewModel>();
        }

        /// <summary>
        /// Configures the application user with site selection.
        /// </summary>
        private static void ConfigureAppUserWithSiteSelection()
        {
            var mapExpression = Mapper.CreateMap<SiteSelection, AppUser>();
            IgnoreAppUserData(mapExpression);
            IgnoreSiteSelectionData(mapExpression);
        }

        /// <summary>
        /// Ignores the application user data.
        /// </summary>
        /// <param name="mapExpression">The map expression.</param>
        [SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Can't Refactor as it is mapped from single destination class")]
        private static void IgnoreAppUserData(IMappingExpression<SiteSelection, AppUser> mapExpression)
        {
            mapExpression.ForMember(dst => dst.Email, opt => opt.MapFrom(src => src.EmailAddress))
                      .ForMember(dst => dst.ActiveStatus, dst => dst.Ignore())
                      .ForMember(dst => dst.AlternativeUserId, dst => dst.Ignore())
                      .ForMember(dst => dst.CompanyId, dst => dst.Ignore())
                      .ForMember(dst => dst.IsUniversityUser, dst => dst.Ignore())
                      .ForMember(dst => dst.SamlSubject, dst => dst.Ignore())
                      .ForMember(dst => dst.Telephone, dst => dst.Ignore())
                      .ForMember(dst => dst.UseAlternativeUserId, dst => dst.Ignore())
                      .ForMember(dst => dst.UserRoles, dst => dst.Ignore())
                      .ForMember(dst => dst.UseAlternativeUserIdentification, dst => dst.Ignore())
                      .ForMember(dst => dst.Password, dst => dst.Ignore())
                      .ForMember(dst => dst.IsSsoPasswordGenerated, dst => dst.Ignore())
                      .ForMember(dst => dst.IsUpdateSsoUserLastActivateDate, dst => dst.Ignore())
                      .ForMember(dst => dst.SsoStatus, dst => dst.Ignore())
                      .ForMember(dst => dst.FinalEmail, dest => dest.Ignore())
                      .ForMember(dst => dst.VerifiedEmail, dest => dest.Ignore());
        }

        /// <summary>
        /// Ignores the site selection data.
        /// </summary>
        /// <param name="mapExpression">The map expression.</param>
        private static void IgnoreSiteSelectionData(IMappingExpression<SiteSelection, AppUser> mapExpression)
        {
            mapExpression.ForSourceMember(src => src.ShowNoAccessMessage, src => src.Ignore())
                  .ForSourceMember(src => src.IsFirstTimeLogOn, src => src.Ignore())
                  .ForSourceMember(src => src.IsRememberMe, src => src.Ignore())
                  .ForSourceMember(src => src.IsSsoLogOn, src => src.Ignore())
                  .ForSourceMember(src => src.IsUniversity, src => src.Ignore())
                  .ForSourceMember(src => src.ReturnUrl, src => src.Ignore())
                  .ForSourceMember(src => src.UseAlternativeUserId, src => src.Ignore())
                  .ForSourceMember(src => src.UseAlternativeUserId, src => src.Ignore())
                  .ForSourceMember(src => src.UserStatus, src => src.Ignore());
        }

        /// <summary>
        /// Configures the knowhow customer integration data view model.
        /// </summary>
        private static void ConfigureKnowhowCustomerIntegrationDataViewModel()
        {
            Mapper.CreateMap<KnowhowCustomerIntegrationDataViewModel, KnowhowCustomerIntegrationData>();
            Mapper.CreateMap<KnowhowCustomerIntegrationData, KnowhowCustomerIntegrationDataViewModel>();
        }

        /// <summary>
        /// Configures the annotation view model.
        /// </summary>
        private static void ConfigureAnnotationViewModel()
        {
            Mapper.CreateMap<SaveAnnotationViewModel, SaveAnnotationRequest>()
                  .ForMember(dst => dst.UserId, dst => dst.Ignore())
                  .ForMember(dst => dst.CompanyId, dst => dst.Ignore())
                  .ForMember(dst => dst.DateCreated, dst => dst.Ignore())
                  .ForMember(dst => dst.DateModified, dst => dst.Ignore())
                  .ForMember(dst => dst.Range, opt => opt.MapFrom(src => src.Range));

            Mapper.CreateMap<RangeViewModel, Range>();
        }

        /// <summary>
        /// Configures the publisher contract view model.
        /// </summary>
        private static void ConfigurePublisherContractViewModel()
        {
            Mapper.CreateMap<SavePublisherContractViewModel, PublisherContract>()
                 .ForSourceMember(src => src.PublicationTitleContracts, src => src.Ignore())
                 .ForMember(dst => dst.Id, opt => opt.MapFrom(src => src.Id))
                 .ForMember(dst => dst.ContractStartDate, opt => opt.MapFrom(src => !string.IsNullOrWhiteSpace(src.StartDate) ? DateTime.ParseExact(src.StartDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture) : (DateTime?)null))
                 .ForMember(dst => dst.ContractEndDate, opt => opt.MapFrom(src => !string.IsNullOrWhiteSpace(src.EndDate) ? DateTime.ParseExact(src.EndDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture) : (DateTime?)null))
                 .ForMember(dst => dst.ContractType, opt => opt.MapFrom(src => src.ContractType))
                 .ForMember(dst => dst.Remarks, opt => opt.MapFrom(src => src.Remarks))
                 .ForMember(dst => dst.Name, dst => dst.Ignore())
                 .ForMember(dst => dst.TitleContracts, dst => dst.Ignore());
            ConfigurePublicationContractViewModel();
        }


        /// <summary>
        /// Configures the publication contract view model.
        /// </summary>
        private static void ConfigurePublicationContractViewModel()
        {
            Mapper.CreateMap<SavePublicationTitleContractViewModel, PublicationTitleContract>()
                       .ForMember(dst => dst.Id, opt => opt.MapFrom(src => src.Id))
                       .ForMember(dst => dst.PublisherId, opt => opt.MapFrom(src => src.PublisherId))
                       .ForMember(dst => dst.ContractStartDate, opt => opt.MapFrom(src => !string.IsNullOrWhiteSpace(src.StartDate) ? DateTime.ParseExact(src.StartDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture) : (DateTime?)null))
                       .ForMember(dst => dst.ContractEndDate, opt => opt.MapFrom(src => !string.IsNullOrWhiteSpace(src.EndDate) ? DateTime.ParseExact(src.EndDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture) : (DateTime?)null))
                       .ForMember(dst => dst.Title, dst => dst.Ignore())
                       .ForMember(dst => dst.Code, dst => dst.Ignore())
                       .ForMember(dst => dst.ContractType, opt => opt.MapFrom(src => src.Type));
        }

        /// <summary>
        /// Configures the advance filters view model.
        /// </summary>
        private static void ConfigureAdvanceFiltersViewModel()
        {
            Mapper.CreateMap<AdvanceFilterViewModel, AdvanceFilter>();
        }

        /// <summary>
        /// Configures the alert newsletter view model.
        /// </summary>
        private static void ConfigureAlertNewsletterViewModel()
        {
            Mapper.CreateMap<AlertNewsletterViewModel, DossierAlertMappingDetails>();
            Mapper.CreateMap<DossierAlertMappingDetails, AlertNewsletterViewModel>();
        }

        /// <summary>
        /// Configures the sub dossier linked alert view model.
        /// </summary>
        private static void ConfigureSubDossierLinkedAlertViewModel()
        {
            Mapper.CreateMap<LinkedAlertViewModel, DossierLinkedAlert>()
                       .ForMember(dst => dst.AlertInfo, dst => dst.Ignore());
            Mapper.CreateMap<DossierLinkedAlert, LinkedAlertViewModel>()
                       .ForMember(dst => dst.AlertInfo, dst => dst.Ignore());
        }

        /// <summary>
        /// Configures the document option view model.
        /// </summary>
        private static void ConfigureDocumentOptionViewModel()
        {
            Mapper.CreateMap<DocumentOptionMetadata, DocumentOptionRequestMetadata>();
            Mapper.CreateMap<DocumentOptionViewModel, DocumentOptionRequest>()
                .ForMember(dst => dst.DocumentOptionRequestMetadata, opt => opt.MapFrom(src => src.DocumentOptionMetadata))
                .ForMember(dst => dst.DossierId, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the text search auto complete suggestion.
        /// </summary>
        private static void ConfigureTextSearchAutoCompleteSuggestion()
        {
            Mapper.CreateMap<AutoCompleteSuggestion, TextSearchAutoCompleteSuggestion>();
            Mapper.CreateMap<AutoCompleteGroup, TextSearchAutoCompleteGroup>()
                .ForMember(dst => dst.Label, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the alert option view model.
        /// </summary>
        private static void ConfigureAlertOptionViewModel()
        {
            Mapper.CreateMap<AlertOptionViewModel, AlertOptionRequest>()
                .ForMember(dst => dst.CompanyId, opt => opt.Ignore())
                .ForMember(dst => dst.UserId, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the custom filter option view model.
        /// </summary>
        private static void ConfigureCustomFilterOptionViewModel()
        {
            Mapper.CreateMap<CustomFilterOptionViewModel, CustomFilterOptionRequest>();
        }

        /// <summary>
        /// Configures the dossier option view model.
        /// </summary>
        private static void ConfigureDossierOptionViewModel()
        {
            Mapper.CreateMap<DossierOptionViewModel, DossierOptionRequest>()
                .ForMember(dst => dst.CompanyId, opt => opt.Ignore())
                .ForMember(dst => dst.UserId, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the dossier result option view model.
        /// </summary>
        public static void ConfigureDossierResultOptionViewModel()
        {
            Mapper.CreateMap<DossierResultOptionViewModel, DossierResultOptionRequest>()
                .ForSourceMember(src => src.DossierHash, src => src.Ignore())
                .ForMember(src => src.IsShowMoveOption, src => src.Ignore());
        }

        /// <summary>
        /// Configures the source option view model.
        /// </summary>
        private static void ConfigureSourceOptionViewModel()
        {
            Mapper.CreateMap<SourceOptionMetadata, SourceOptionRequestMetadata>();
            Mapper.CreateMap<SourceOptionViewModel, SourceOptionRequest>()
                .ForMember(dst => dst.SourceOptionRequestMetadata, opt => opt.MapFrom(src => src.SourceOptionMetadata));
        }

        /// <summary>
        /// Configures the scoped searcher.
        /// </summary>
        private static void ConfigureScopedSearcher()
        {
            Mapper.CreateMap<ScopedSearcherRequestViewModel, ScopedSearcherRequest>();
            Mapper.CreateMap<ScopedSearcherResult, ScopedSearcherResultViewModel>();
        }

        /// <summary>
        /// Configures the digibieb view model.
        /// </summary>
        private static void ConfigureDigibiebViewModel()
        {
            Mapper.CreateMap<DigibiebBookTransactionHistory, TransactionHistoryViewModel>();
        }

        private static void ConfigureInterestingTermViewModel()
        {
            Mapper.CreateMap<InterestingTermViewModel, InterestingTermRequest>()
                .ForMember(dst => dst.UserId, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the special feature link access.
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        private static void ConfigureSpecialFeatureLinkAccess()
        {
            Mapper.CreateMap<SpecialFeatureRedirectViewModel, SpecialFeatureDataRequest>()
                .ForMember(dst => dst.UserId, opt => opt.Ignore())
                .ForMember(dst => dst.Name, opt => opt.MapFrom(src => src.SpecialFeatureName));
            Mapper.CreateMap<SpecialFeatureSearchViewModel, SpecialFeatureSearch>();
        }

        /// <summary>
        /// Configures the document bookmark view model.
        /// </summary>
        private static void ConfigureDocumentBookmarkViewModel()
        {
            Mapper.CreateMap<DocumentBookmark, DocumentBookmarkViewModel>()
                .ForSourceMember(src => src.UserId, src => src.Ignore());

            Mapper.CreateMap<DocumentBookmarkRequest, DocumentBookmark>()
                .ForMember(dst => dst.UserId, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the help center topic view model.
        /// </summary>
        private static void ConfigureHelpCenterTopicViewModel()
        {
            Mapper.CreateMap<TopicDetail, TopicDetailViewModel>();
        }

        /// <summary>
        /// Configures the help center subtopic view model.
        /// </summary>
        private static void ConfigureHelpCenterSubtopicViewModel()
        {
            Mapper.CreateMap<SubtopicDetail, ViewModel.HelpCenter.SubtopicDetailViewModel>();
            Mapper.CreateMap<SubtopicsListResponse, SubtopicViewModel>()
                .ForMember(dst => dst.Subtopics, opt => opt.MapFrom(src => src.SubtopicsList));
        }

        /// <summary>
        /// Configures the help center step view model.
        /// </summary>
        private static void ConfigureHelpCenterStepViewModel()
        {
            Mapper.CreateMap<StepDetail, StepDetailViewModel>();
            Mapper.CreateMap<StepResponse, StepViewModel>()
                .ForMember(dst => dst.Steps, opt => opt.MapFrom(src => src.Steps));
        }

        /// <summary>
        /// Configures the help center topic export view model.
        /// </summary>
        private static void ConfigureHelpCenterTopicExportViewModel()
        {
            Mapper.CreateMap<TopicDetail, HelpCenterExportViewModel>()
                .ForSourceMember(src => src.Count, src => src.Ignore())
                .ForSourceMember(src => src.Description, src => src.Ignore())
                .ForSourceMember(src => src.Icon, src => src.Ignore())
                .ForSourceMember(src => src.IsEnabled, src => src.Ignore())
                .ForSourceMember(src => src.SortingPriority, src => src.Ignore());
        }

        /// <summary>
        /// Configures the help center subtopic export view model.
        /// </summary>
        private static void ConfigureHelpCenterSubtopicExportViewModel()
        {
            Mapper.CreateMap<SubtopicDetail, HelpCenterExportViewModel>()
                .ForSourceMember(src => src.TopicId, src => src.Ignore())
                .ForSourceMember(src => src.StepsCount, src => src.Ignore())
                .ForSourceMember(src => src.Icon, src => src.Ignore())
                .ForSourceMember(src => src.IsEnabled, src => src.Ignore());

        }

        /// <summary>
        /// Configures the source preview request.
        /// </summary>
        private static void ConfigureSourcePreviewRequest()
        {
            Mapper.CreateMap<SourcePreviewWebRequest, SourcePreviewRequest>()
                .ForMember(dst => dst.UserId, opt => opt.Ignore())
                .ForSourceMember(dst => dst.ResultDocumentType, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the library alert model.
        /// </summary>
        private static void ConfigureLibraryAlertModel()
        {
            Mapper.CreateMap<Areas.Administrator.Models.CompanyAccessCode, LI.Model.BusinessModel.AccessRights.CompanyAccessCode>()
                .ForMember(src => src.CompanyId, src => src.Ignore())
                .ForMember(src => src.HasAccessToAll, src => src.Ignore())
                .ForMember(src => src.IsExcluded, src => src.Ignore());
            Mapper.CreateMap<Areas.Administrator.Models.Library.BookPurchase, LI.Model.BusinessModel.Publisher.BookPurchase>();
            Mapper.CreateMap<LibraryNavigationRequest, DigibiebNavigationRequest>();
            Mapper.CreateMap<LibraryBooklistRequest, DigibiebBookListRequest>()
                .ForMember(dst => dst.IsLiAdmin, opt => opt.Ignore())
                .ForMember(dst => dst.IsHideData, opt => opt.Ignore())
                .ForMember(dst => dst.IsSearchTriggered, opt => opt.Ignore());
            Mapper.CreateMap<LibraryAccessCodeRemoveRequest, RemoveDigibiebAccessCodeRequest>()
                .ForMember(src => src.CompanyId, src => src.Ignore())
                .ForMember(src => src.AdminUserId, src => src.Ignore());
            Mapper.CreateMap<DigibiebPublisherBooksProviderRequest, LI.Model.BusinessModel.Digibieb.DigibiebPublisherBooksProviderRequest>()
                .ForMember(src => src.IsExport, opt => opt.Ignore())
                .ForMember(src => src.CompanyAdminId, opt => opt.Ignore())
                .ForMember(dst => dst.IsCompanySelected, opt => opt.Ignore())
                .ForMember(dst => dst.IsSearchTriggered, opt => opt.Ignore());
        }


        /// <summary>
        /// Configures the jel view model.
        /// </summary>
        private static void ConfigureJelViewModel()
        {
            Mapper.CreateMap<JelTextSearchSuggestionResponse, JelTextSearchSuggestionViewModel>()
                .ForMember(src => src.FrontEndActionMessageViewModel, opt => opt.Ignore())
                .ForMember(src => src.SearchTexts, opt => opt.Ignore());
            Mapper.CreateMap<JelResult, JelResultViewModel>();
            Mapper.CreateMap<JelDictionary, JelDictionaryViewModel>();
        }

        /// <summary>
        /// Configures the document chapter detail view model.
        /// </summary>
        private static void ConfigureDocumentChapterDetailViewModel()
        {
            Mapper.CreateMap<DocumentChapterDetail, DocumentChapterDetailViewModel>();
        }

        /// <summary>
        /// Configures the bookshop module.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureBookshopModule()
        {
            Mapper.CreateMap<BookshopBasket, CheckoutViewModel>()
                .ForMember(dst => dst.Banks, dst => dst.Ignore())
                .ForMember(dst => dst.Bank, dst => dst.Ignore())
                .ForMember(dst => dst.FrontEndActionMessageViewModel, dst => dst.Ignore());
            Mapper.CreateMap<BookshopBasketItem, BasketItemViewModel>();
            Mapper.CreateMap<Bank, BankViewModel>();
            Mapper.CreateMap<BookshopBasket, BasketViewModel>();
            Mapper.CreateMap<OrderConfirmationRequest, LI.Model.BusinessModel.AcademicBookshop.OrderConfirmationRequest>()
                .ForMember(dst => dst.UserId, dst => dst.Ignore());
            Mapper.CreateMap<BookshopOrderItem, BookshopOrderItemViewModel>()
                .ForMember(dst => dst.ProductTitle, opt => opt.MapFrom(dst => dst.ProductName));
            Mapper.CreateMap<BookshopOrder, OrderConfirmationViewModel>();
            Mapper.CreateMap<AddToCartViewModel, BookshopBookPurchaseQuestionnaireRequest>()
                .ForMember(dst => dst.StartDate, dst => dst.Ignore())
                .ForMember(dst => dst.UserId, dst => dst.Ignore())
                .ForMember(dst => dst.Reasons, dst => dst.Ignore())
                .ForMember(dst => dst.StudyYears, dst => dst.Ignore())
                .ForMember(dst => dst.Semesters, dst => dst.Ignore())
                .ForSourceMember(src => src.Status, src => src.Ignore())
                .ForSourceMember(src => src.BookDetails, src => src.Ignore())
                .ForSourceMember(src => src.FrontEndActionMessageViewModel, src => src.Ignore())
                .ForSourceMember(src => src.IsTeacher, src => src.Ignore())
                .ForSourceMember(src => src.ReasonList, src => src.Ignore())
                .ForSourceMember(src => src.Reasons, src => src.Ignore())
                .ForSourceMember(src => src.StudyYearList, src => src.Ignore())
                .ForSourceMember(src => src.StudyYears, src => src.Ignore())
                .ForSourceMember(src => src.SemesterList, src => src.Ignore())
                .ForSourceMember(src => src.Semesters, src => src.Ignore())
                .ForSourceMember(src => src.StartDate, src => src.Ignore());
        }


        /// <summary>
        /// Configures the batch job detail view model.
        /// </summary>
        private static void ConfigureBatchJobDetailViewModel()
        {
            Mapper.CreateMap<BatchJobRunData, BatchJobRunDetail>();
            Mapper.CreateMap<BatchJobData, BatchJobDetailViewModel>()
                .ForMember(dst => dst.BatchJobId, dst => dst.MapFrom(src => src.Id))
                .ForMember(dst => dst.BatchJobRunDetails, dst => dst.Ignore())
                .ForMember(dst => dst.FrontEndActionMessageViewModel, opt => opt.Ignore())
                .ForMember(dst => dst.IsShowConfigTab, opt => opt.Ignore());
            Mapper.CreateMap<BatchJobDetailViewModel, BatchJobData>()
                .ForMember(dst => dst.Id, opt => opt.MapFrom(src => src.BatchJobId))
                .ForMember(dst => dst.Status, opt => opt.Ignore())
                .ForMember(dst => dst.LastUpdatedOn, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the law conversion table.
        /// </summary>
        private static void ConfigureLawConversionTable()
        {
            Mapper.CreateMap<LawConversionExcelDataViewModel, LawConversionExcelData>()
                .ForSourceMember(src => src.FrontEndActionMessageViewModel, opt => opt.Ignore());
            Mapper.CreateMap<LawConversionResponse, LawConversionViewModel>()
                .ForMember(dst => dst.FrontEndActionMessageViewModel, opt => opt.Ignore());
            Mapper.CreateMap<LawConversion, LawConversionDetailViewModel>()
                .ForSourceMember(src => src.FromType, opt => opt.Ignore())
                .ForSourceMember(src => src.ToType, opt => opt.Ignore())
                .ForSourceMember(src => src.Comment, opt => opt.Ignore())
                .ForSourceMember(src => src.Subject, opt => opt.Ignore());
            Mapper.CreateMap<LawConversion, EditLawConversionViewModel>()
                .ForMember(dst => dst.FrontEndActionMessageViewModel, opt => opt.Ignore());
            Mapper.CreateMap<EditLawConversionViewModel, SaveLawConversionRequest>()
                .ForSourceMember(src => src.FrontEndActionMessageViewModel, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the decaf model.
        /// </summary>
        private static void ConfigureDecafModel()
        {
            Mapper.CreateMap<DecafMetadata, DecafDetail>();
            Mapper.CreateMap<DecafMetadata, DecafData>()
               .ForMember(src => src.DecafDetails, opt => opt.MapFrom(src => src.DecafDetail));
            Mapper.CreateMap<DecafData, DecafMetadata>()
               .ForMember(src => src.DecafDetail, opt => opt.MapFrom(src => src.DecafDetails));
            Mapper.CreateMap<DecafDetail, DecafDetails>();
            Mapper.CreateMap<DecafDetails, DecafDetail>();
            Mapper.CreateMap<LI.Model.BusinessModel.Documents.DecafMetadata, Model.DecafInformation>()
                .ForMember(src => src.DecafMetadata, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the navigation filter view model.
        /// </summary>
        private static void ConfigureNavigationFilterViewModel()
        {
            Mapper.CreateMap<CollectionNavigationFilterDetail, CollectionNavigationFilterViewModel>();
            Mapper.CreateMap<CustomFilterSearchNavigation, CustomFilterSearchNavigationViewModel>();
        }

        /// <summary>
        /// Configures the document annotation view model.
        /// </summary>
        private static void ConfigureDocumentAnnotationViewModel()
        {
            Mapper.CreateMap<DocumentAnnotationViewModel, DocumentAnnotationRequest>()
                .ForMember(dst => dst.UserId, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the teacher module.
        /// </summary>
        private static void ConfigureTeacherModule()
        {
            Mapper.CreateMap<RegisterAsTeacherViewModel, RegisterAsTeacherRequest>()
                .ForMember(dst => dst.UserId, opt => opt.Ignore())
                .ForSourceMember(src => src.Disciplines, opt => opt.Ignore())
                .ForSourceMember(src => src.IsAgreed, opt => opt.Ignore())
                .ForSourceMember(src => src.CompanyName, opt => opt.Ignore())
                .ForSourceMember(src => src.FrontEndActionMessageViewModel, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the NPS module.
        /// </summary>
        private static void ConfigureNpsModule()
        {
            Mapper.CreateMap<NpsFeedbackCampaignDriverMetadata, NpsFeedbackCampaignDriverData>();
            Mapper.CreateMap<NpsFeedbackCampaignDriverData, NpsFeedbackCampaignDriverMetadata>();
            Mapper.CreateMap<NpsFeedbackCampaignLogViewModel, NpsFeedbackCampaignLogRequest>()
                .ForMember(dst => dst.UserId, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the report schedule module.
        /// </summary>
        private static void ConfigureReportScheduleModule()
        {
            Mapper.CreateMap<ReportExportScheduleViewModel, ReportExportScheduleDetails>()
                .ForSourceMember(src => src.IsEdit, opt => opt.Ignore())
                .ForSourceMember(src => src.ReportPeriods, opt => opt.Ignore())
                .ForMember(src => src.UserId, opt => opt.Ignore())
                .ForMember(src => src.ScheduledFor, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the document highlighted annotation view model.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void ConfigureDocumentHighlightedAnnotationViewModel()
        {
            Mapper.CreateMap<HighlightedAnnotationRequest, DocumentHighlightViewModel>()
                .ForMember(src => src.StartOffset, opt => opt.Ignore())
                .ForMember(src => src.SearchText, opt => opt.Ignore())
                .ForMember(src => src.AnnotationId, opt => opt.Ignore())
                .ForMember(src => src.SourceId, opt => opt.Ignore())
                .ForMember(src => src.ValidationMessage, opt => opt.Ignore());

            Mapper.CreateMap<DocumentHighlightedAnnotationRequest, LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText.DocumentAnnotationHighlightedTextRequest>()
                .ForMember(src => src.StartOffset, opt => opt.Ignore())
                .ForMember(src => src.SearchText, opt => opt.Ignore())
                .ForMember(src => src.Rows, opt => opt.Ignore())
                .ForMember(dst => dst.UserId, opt => opt.Ignore());

            Mapper.CreateMap<DocumentHighlightViewModel, LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText.DocumentAnnotationHighlightedTextRequest>()
                .ForSourceMember(src => src.Source, opt => opt.Ignore())
                .ForMember(src => src.UserId, opt => opt.Ignore())
                .ForMember(src => src.PageNumber, opt => opt.Ignore())
                .ForMember(src => src.HighlightedText, opt => opt.Ignore())
                .ForMember(src => src.Rows, opt => opt.Ignore())
                .ForMember(dst => dst.AnnotationId, opt => opt.Ignore());

            Mapper.CreateMap<DocumentHighlightViewModel, LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText.DocumentAnnotationHighlightedTextPreviewRequest>()
                .ForSourceMember(src => src.StartOffset, opt => opt.Ignore())
                .ForSourceMember(src => src.SearchText, opt => opt.Ignore())
                .ForMember(src => src.UserId, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the document annotation dossier note mapping.
        /// </summary>
        private static void ConfigureDocumentAnnotationDossierNoteMapping()
        {
            Mapper.CreateMap<DocumentAnnotationDossierNoteMappingViewModel, DocumentAnnotationDossierNoteMappingRequest>()
                .ForMember(dst => dst.UserId, opt => opt.Ignore())
                .ForSourceMember(src => src.Hash, opt => opt.Ignore());
        }

        /// <summary>
        /// Configures the book order.
        /// </summary>
        private static void ConfigureBookOrder()
        {
            Mapper.CreateMap<BookOrderViewModel, BookOrderRequest>()
                .ForMember(dst => dst.CompanyName, opt => opt.Ignore())
                .ForMember(dst => dst.CompanyId, opt => opt.Ignore());
        }

        #endregion
    }
}