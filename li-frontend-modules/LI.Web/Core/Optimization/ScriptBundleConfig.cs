using System.Web.Optimization;

namespace LI.Web.Core.Optimization
{
    /// <summary>
    /// JavaScript bundle configuration class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
    public static class ScriptBundleConfig
    {
        #region Member variables

        /// <summary>
        /// The jquery bundle
        /// </summary>
        public const string JqueryBundle = "~/bundles/jquery";

        /// <summary>
        /// The jstree local presentation bundle
        /// </summary>
        public const string JavaScriptTreeLocalPresentationBundle = "~/bundles/jstree-localpresentation-js";

        /// <summary>
        /// The jquery cookie bundle
        /// </summary>
        public const string JqueryCookieBundle = "~/bundles/jquerycookie-js";

        /// <summary>
        /// The infinite scroll local presentation bundle
        /// </summary>
        public const string InfiniteScrollLocalPresentationBundle = "~/bundles/infinitescroll-localpresentation-js";

        /// <summary>
        /// The scroll into view bundle
        /// </summary>
        public const string ScrollIntoViewBundle = "~/bundles/scrollIntoView-js";

        /// <summary>
        /// The print bundle
        /// </summary>
        public const string PrintBundle = "~/bundles/print-js";

        /// <summary>
        /// The share dossier bundle
        /// </summary>
        public const string ShareDossierBundle = "~/bundles/sharedossier-js";

        /// <summary>
        /// The share alert bundle
        /// </summary>
        public const string ShareAlertBundle = "~/bundles/sharealert-js";

        /// <summary>
        /// The share custom filter bundle
        /// </summary>
        public const string ShareCustomFilterBundle = "~/bundles/sharecustomfilter-js";

        /// <summary>
        /// The dossier events
        /// </summary>
        public const string DossierEvents = "~/bundles/dossier-events-js";

        /// <summary>
        /// The dossier common
        /// </summary>
        public const string DossierCommon = "~/bundles/dossier-common-js";

        /// <summary>
        /// The dossier search bundle
        /// </summary>
        public const string DossierSearchBundle = "~/bundles/dossiersearch-js";

        /// <summary>
        /// The dossier search view model bundle
        /// </summary>
        public const string DossierSearchViewModelBundle = "~/bundles/ViewModels/dossiersearchviewmodel-js";

        /// <summary>
        /// The knockout bundle
        /// </summary>
        public const string KnockoutBundle = "~/bundles/knockout-js";

        /// <summary>
        /// The infinite scroll bundle
        /// </summary>
        public const string InfiniteScrollBundle = "~/bundles/infinitescroll-js";

        /// <summary>
        /// The save document in dossier bundle
        /// </summary>
        public const string SaveDocumentInDossierBundle = "~/bundles/savedocumentindossier-js";

        /// <summary>
        /// The ck editor bundle
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "CkEditor")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Ck")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ck")]
        public const string CkEditorBundle = "~/bundles/ckeditor";

        /// <summary>
        /// The ck editor adapters bundle
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "CkEditor")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Ck")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ck")]
        public const string CkEditorAdapterBundle = "~/bundles/ckeditoradapters";

        /// <summary>
        /// The numeral bundle
        /// </summary>
        public const string NumeralBundle = "~/bundles/numeral-js";

        /// <summary>
        /// The jquery UI bundle
        /// </summary>
        public const string JqueryUiBundle = "~/bundles/jqueryui";

        /// <summary>
        /// The validate bundle
        /// </summary>
        public const string ValidateBundle = "~/bundles/validate-js";

        /// <summary>
        /// The global bundle
        /// </summary>
        public const string GlobalBundle = "~/bundles/global-js";

        /// <summary>
        /// The public page bundle
        /// </summary>
        public const string PublicPageBundle = "~/bundles/publicpage-js";

        /// <summary>
        /// The light box bundle
        /// </summary>
        public const string LightBoxBundle = "~/bundles/lightbox-js";

        /// <summary>
        /// The prevent double click bundle
        /// </summary>
        public const string PreventDoubleClickBundle = "~/bundles/prevent-doubleclick-js";

        /// <summary>
        /// The front end bundle
        /// </summary>
        public const string FrontEndBundle = "~/bundles/frontend-js";

        /// <summary>
        /// The expiry cache bundle
        /// </summary>
        public const string ExpiryCacheBundle = "~/bundles/expirycache-js";

        /// <summary>
        /// The automatic complete bundle
        /// </summary>
        public const string AutoCompleteBundle = "~/bundles/autocomplete-js";

        /// <summary>
        /// The dossier list bundle
        /// </summary>
        public const string DossierListBundle = "~/bundles/dossierlist-js";

        /// <summary>
        /// The dossier list view model bundle
        /// </summary>
        public const string DossierListViewModelBundle = "~/bundles/ViewModels/dossierlistviewmodel-js";

        /// <summary>
        /// The awareness list bundle
        /// </summary>
        public const string AwarenessListBundle = "~/bundles/awarenesslist-js";

        /// <summary>
        /// The awareness list view model bundle
        /// </summary>
        public const string AwarenessListViewModelBundle = "~/bundles/ViewModels/awarenesslistviewmodel-js";

        /// <summary>
        /// The custom filter bundle
        /// </summary>
        public const string CustomFilterBundle = "~/bundles/customfilter-js";

        /// <summary>
        /// The moment bundle
        /// </summary>
        public const string MomentBundle = "~/bundles/moment-js";

        /// <summary>
        /// The share result bundle
        /// </summary>
        public const string ShareResultBundle = "~/bundles/shareresult-js";

        /// <summary>
        /// The personal home page bundle
        /// </summary>
        public const string PersonalHomepageBundle = "~/bundles/php-js";

        /// <summary>
        /// The alert bundle
        /// </summary>
        public const string AlertBundle = "~/bundles/alert-js";

        /// <summary>
        /// The history bundle
        /// </summary>
        public const string HistoryBundle = "~/bundles/history-js";

        /// <summary>
        /// The sso user password bundle
        /// </summary>
        public const string SsoUserPasswordBundle = "~/bundles/ssouserpassword-js";

        /// <summary>
        /// The newsletter bundle
        /// </summary>
        public const string NewsletterBundle = "~/bundles/newsletter-js";

        /// <summary>
        /// The print result view model bundle
        /// </summary>
        public const string PrintResultViewModelBundle = "~/bundles/ViewModels/printresultviewmodel-js";

        /// <summary>
        /// The print search result view model bundle
        /// </summary>
        public const string PrintSearchResultViewModelBundle = "~/bundles/ViewModels/printsearchresultviewmodel-js";

        /// <summary>
        /// The source view model bundle
        /// </summary>
        public const string SourceViewModelBundle = "~/bundles/ViewModels/sourceviewmodel-js";

        /// <summary>
        /// The source bundle
        /// </summary>
        public const string SourceBundle = "~/bundles/source-js";

        /// <summary>
        /// The knowhow bundle
        /// </summary>
        public const string KnowhowBundle = "~/bundles/knowhowviewmodel-js";

        /// <summary>
        /// The homepage template bundle
        /// </summary>
        public const string HomepageTemplateBundle = "~/bundles/homepage-template-js";

        /// <summary>
        /// The share homepage template bundle
        /// </summary>
        public const string ShareHomepageTemplateBundle = "~/bundles/sharetemplateviewmodel-js";

        /// <summary>
        /// The homepage template view model bundle
        /// </summary>
        public const string HomepageTemplateViewModelBundle = "~/bundles/ViewModels/homepagetemplateviewmodel-js";

        /// <summary>
        /// The company list view model bundle
        /// </summary>
        public const string CompanyListViewModelBundle = "~/bundles/ViewModels/companylistviewmodel-js";

        /// <summary>
        /// The company list bundle
        /// </summary>
        public const string CompanyListBundle = "~/bundles/companylist-js";


        /// <summary>
        /// The color picker bundle
        /// </summary>
        public const string ColorPickerBundle = "~/bundles/colorpicker";

        /// <summary>
        /// The website content list view model bundle
        /// </summary>
        public const string WebsiteTextContentListViewModelBundle = "~/bundles/ViewModels/websitetextlistviewmodel-js";

        /// <summary>
        /// The website text content entry view model bundle
        /// </summary>
        public const string WebsiteTextContentEntryViewModelBundle = "~/bundles/ViewModels/websitetextentryviewmodel-js";

        /// <summary>
        /// The user ListView model bundle
        /// </summary>
        public const string UserListViewModelBundle = "~/bundles/ViewModels/userlistviewmodel-js";

        /// <summary>
        /// The user list bundle
        /// </summary>
        public const string UserListBundle = "~/bundles/userlist-js";

        /// <summary>
        /// The publisher sso list view model bundle
        /// </summary>
        public const string PublisherSsoListViewModelBundle = "~/bundles/ViewModels/publisherssolistviewmodel-js";

        /// <summary>
        /// The publisher sso create edit view model bundle
        /// </summary>
        public const string PublisherSsoCreateEditViewModelBundle = "~/bundles/ViewModels/savepublisherssoviewmodel-js";

        /// <summary>
        /// The company setting bundle
        /// </summary>
        public const string CompanySettingBundle = "~/bundles/companysetting-js";

        /// <summary>
        /// The user detail bundle
        /// </summary>
        public const string UserDetailBundle = "~/bundles/userdetail-js";

        /// <summary>
        /// The email placeholder list view model bundle
        /// </summary>
        public const string EmailPlaceholderListViewModelBundle = "~/bundles/ViewModels/emailplaceholderlistviewmodel-js";

        /// <summary>
        /// The news ListView model bundle
        /// </summary>
        public const string NewsListViewModelBundle = "~/bundles/ViewModels/newslistviewmodel-js";

        /// <summary>
        /// The news bundle
        /// </summary>
        public const string NewsBundle = "~/bundles/news-js";

        /// <summary>
        /// The steps bundle
        /// </summary>
        public const string StepsBundle = "~/bundles/steps-js";

        /// <summary>
        /// The solr edit instance bundle
        /// </summary>
        public const string EmailTemplateListViewModelBundle = "~/bundles/emailtemplatelistviewmodel-js";

        /// <summary>
        /// The dossier overview report view model bundle
        /// </summary>
        public const string DossierOverviewReportViewModelBundle = "~/bundles/ViewModels/dossieroverviewreportviewmodel-js";

        /// <summary>
        /// The invoice overview report bundle
        /// </summary>
        public const string InvoiceOverviewReportViewModelBundle = "~/bundles/ViewModels/invoiceoverviewreportviewmodel-js";

        /// <summary>
        /// The alert overview report view model bundle
        /// </summary>
        public const string AlertOverviewReportViewModelBundle = "~/bundles/ViewModels/alertoverviewreportviewmodel-js";

        /// <summary>
        /// The external dossier approval view model bundle
        /// </summary>
        public const string UserRoleAssignmentViewModelBundle = "~/bundles/ViewModels/userroleassignmentviewmodel-js";

        /// <summary>
        /// The user role assignment bundle
        /// </summary>
        public const string UserRoleAssignmentBundle = "~/bundles/userroleassignment-js";

        /// <summary>
        /// The external dossier approval view model bundle
        /// </summary>
        public const string ExternalDossierApprovalViewModelBundle = "~/bundles/ViewModels/externaldossierapprovalviewmodel-js";

        /// <summary>
        /// The sso account validation bundle
        /// </summary>
        public const string SsoAccountValidationBundle = "~/bundles/ssoaccountvalidation-js";

        /// <summary>
        /// The application usage bundle
        /// </summary>
        public const string ApplicationUsageBundle = "~/bundles/applicationusagereport-js";

        /// <summary>
        /// The view chart bundle
        /// </summary>
        public const string ViewChartBundle = "~/bundles/Chart-js";

        ///<summary>
        /// The upload file bundle
        /// </summary>
        public const string UploadFileBundle = "~/bundles/uploadfile-js";

        /// <summary>
        /// The fallback setting ListView model bundle
        /// </summary>
        public const string FallbackSettingListViewModelBundle = "~/bundles/ViewModels/fallbacksettinglistviewmodel-js";

        /// <summary>
        /// The batch job view model bundle
        /// </summary>
        public const string BatchJobViewModelBundle = "~/bundles/ViewModels/batchjobviewmodel-js";

        /// <summary>
        /// The internal content search bundle
        /// </summary>
        public const string InternalContentSearchBundle = "~/bundles/internalcontentsearch-js";

        /// <summary>
        /// The print document tree bundle
        /// </summary>
        public const string PrintDocumentTreeBundle = "~/bundles/print-document-tree-js";

        /// <summary>
        /// The audit trail report view model
        /// </summary>
        public const string AuditTrailReportViewModelBundle = "~/bundles/audittrailreportviewmodel-js";

        /// <summary>
        /// All company user ListView model bundle
        /// </summary>
        public const string AllCompanyUserListViewModelBundle = "~/bundles/ViewModels/allcompanyuserlistviewmodel-js";

        /// <summary>
        /// All company user list bundle
        /// </summary>
        public const string AllCompanyUserListBundle = "~/bundles/allcompanyuserlist-js";

        /// <summary>
        /// The source usage report bundle
        /// </summary>
        public const string SourceUsageReportBundle = "~/bundles/sourceusagereport-js";

        /// <summary>
        /// The visit report bundle
        /// </summary>
        public const string VisitReportBundle = "~/bundles/visitreport-js";

        /// <summary>
        /// The create edit company bundle
        /// </summary>
        public const string CreateEditCompanyBundle = "~/bundles/createeditcompany-js";

        /// <summary>
        /// The customer sso view model bundle
        /// </summary>
        public const string CompanySsoViewModelBundle = "~/bundles/ViewModels/companyssoviewmodel-js";

        /// <summary>
        /// The access right view model bundle
        /// </summary>
        public const string AccessRightViewModelBundle = "~/bundles/ViewModels/accessrightviewmodel-js";

        /// <summary>
        /// The user access right view model bundle
        /// </summary>
        public const string UserAccessRightViewModelBundle = "~/bundles/ViewModels/useraccessrightviewmodel-js";

        /// <summary>
        /// The add user access right view model bundle
        /// </summary>
        public const string AddUserAccessRightViewModelBundle = "~/bundles/ViewModels/adduseraccessrightviewmodel-js";

        /// <summary>
        /// The customize tab bundle
        /// </summary>
        public const string CustomizeTabBundle = "~/bundles/customize-tab-js";

        /// <summary>
        /// The company publisher sso view model bundle
        /// </summary>
        public const string CompanyPublisherSsoViewModelBundle = "~/bundles/ViewModels/companypublisherssoviewmodel-js";

        /// <summary>
        /// The search view model bundle
        /// </summary>
        public const string SearchViewModelBundle = "~/bundles/ViewModels/searchviewmodel-js";

        /// <summary>
        /// The search bundle
        /// </summary>
        public const string SearchBundle = "~/bundles/search-js";

        /// <summary>
        /// The horizontal scroll bundle
        /// </summary>
        public const string HorizontalScrollBundle = "~/bundles/horizontalscroll-js";

        /// <summary>
        /// The annotation bundle
        /// </summary>
        public const string AnnotationBundle = "~/bundles/annotation-js";

        /// <summary>
        /// The add document to dossier bundle
        /// </summary>
        public const string AddDocumentToDossierBundle = "~/bundles/add-document-to-dossier-js";

        /// <summary>
        /// The exclude public source access view model bundle
        /// </summary>
        public const string ExcludePublicSourceAccessViewModelBundle = "~/bundles/ViewModels/excludepublicsourceaccessdetailsviewmodel-js";

        /// <summary>
        /// The public source sub site mapping bundle
        /// </summary>
        public const string PublicSourceSubSiteMappingBundle = "~/bundles/publicsourcesubsitemapping-js";

        /// <summary>
        /// The paging bundle
        /// </summary>
        public const string PagingBundle = "~/bundles/simplepagination-js";

        /// <summary>
        /// The access rights profile bundle
        /// </summary>
        public const string AccessRightsProfileBundle = "~/bundles/accessrightsprofile-js";

        /// <summary>
        /// The paid access code sub site mapping bundle
        /// </summary>
        public const string PaidAccessCodeSubSiteMappingBundle = "~/bundles/paidaccesscodesubsitemapping-js";

        /// <summary>
        /// The publisher contract view model bundle
        /// </summary>
        public const string PublisherContractViewModelBundle = "~/bundles/ViewModels/publishercontractviewmodel-js";

        /// <summary>
        /// The comprehensive search view model bundle
        /// </summary>
        public const string ComprehensiveSearchViewModelBundle = "~/bundles/ViewModels/comprehensivesearchviewmodel-js";

        /// <summary>
        /// The features setting view model bundle
        /// </summary>
        public const string FeatureAccessSettingViewModelBundle = "~/bundles/ViewModels/featureaccesssettingviewmodel-js";

        /// <summary>
        /// The content viewer bundle
        /// </summary>
        public const string ContentViewerBundle = "~/bundles/contentviewer-js";

        /// <summary>
        /// The library catalog viewer bundle
        /// </summary>
        public const string LibraryCatalogViewerBundle = "~/bundles/librarycatalogviewer-js";

        /// <summary>
        /// The visited link
        /// </summary>
        public const string VisitedLinkBundle = "~/bundles/visitedlink-js";

        /// <summary>
        /// The new splitter bundle
        /// </summary>
        public const string NewSplitterBundle = "~/bundles/new-splitter-js";

        /// <summary>
        /// The select2 bundle
        /// </summary>
        public const string Select2Bundle = "~/bundles/select2-js";

        /// <summary>
        /// The text search automatic complete bundle
        /// </summary>
        public const string TextSearchAutoCompleteBundle = "~/bundles/textsearch-autocomplete-js";

        /// <summary>
        /// The website tour list view model bundle
        /// </summary>
        public const string WebsiteTourListViewModelBundle = "~/bundles/websitetourlistviewmodel-js";

        /// <summary>
        /// The intro js bundle
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Js")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Js")]
        public const string IntroJsBundle = "~/bundles/intro-js";

        /// <summary>
        /// The website tour bundle
        /// </summary>
        public const string WebsiteTourBundle = "~/bundles/website-tour-js";

        /// <summary>
        /// The digibieb access right view model bundle
        /// </summary>
        public const string DigibiebAccessRightViewModelBundle = "~/bundles/ViewModels/digibiebaccessrightviewmodel-js";

        /// <summary>
        /// The digibieb booklist view model bundle
        /// </summary>
        public const string DigibiebBooklistViewModelBundle = "~/bundles/ViewModels/digibiebbooklistviewmodel-js";

        /// <summary>
        /// The digibieb publisher booklist view model bundle
        /// </summary>
        public const string DigibiebPublisherBooklistViewModelBundle = "~/bundles/ViewModels/digibiebPublisherbooklistviewmodel-js";

        /// <summary>
        /// The digibieb bookorder view model bundle
        /// </summary>
        public const string DigibiebBookOrderViewModelBundle = "~/bundles/ViewModels/digibiebbookorderviewmodel-js";

        /// <summary>
        /// The search session logging bundle
        /// </summary>
        public const string SearchSessionLoggingBundle = "~/bundles/searchsession-js";

        /// <summary>
        /// The dwell time bundle
        /// </summary>
        public const string DwellTimeBundle = "~/bundles/dwell-time-js";

        /// <summary>
        /// The jquery win focus bundle
        /// </summary>
        public const string JqueryWinFocusBundle = "~/bundles/jquerywinfocus-js";

        /// <summary>
        /// The add knowhow filter view model bundle
        /// </summary>
        public const string AddKnowhowFilterViewModelBundle = "~/bundles/ViewModels/addknowhowfilterviewmodel-js";

        /// <summary>
        /// The search common bundle
        /// </summary>
        public const string SearchCommonBundle = "~/bundles/search-common-js";

        /// <summary>
        /// The source search common bundle
        /// </summary>
        public const string SourceSearchCommonBundle = "~/bundles/source-search-common-js";

        /// <summary>
        /// The nps feedback campaign bundle
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public const string NpsFeedbackCampaignBundle = "~/bundles/npsfeedbackcampaign-js";

        /// <summary>
        /// The Topics list view model bundle
        /// </summary>
        public const string TopicListViewModelBundle = "~/bundles/ViewModels/topicsviewmodel-js";

        /// <summary>
        /// The subtopics view model bundle
        /// </summary>
        public const string SubtopicsViewModelBundle = "~/bundles/ViewModels/subtopicsviewmodel-js";

        ///<summary>
        /// The help center step ListView model bundle
        /// </summary>
        public const string HelpCenterStepListViewModelBundle = "~/bundles/ViewModels/helpcentersteplistviewmodel-js";

        /// <summary>
        /// The create edit topic bundle
        /// </summary>
        public const string CreateEditTopicBundle = "~/bundles/createedittopic-js";

        /// <summary>
        /// The create edit subtopic bundle
        /// </summary>
        public const string CreateEditSubtopicBundle = "~/bundles/createeditsubtopic-js";

        /// <summary>
        /// The help center topics view model bundle
        /// </summary>
        public const string HelpCenterTopicsViewModelBundle = "~/bundles/ViewModels/helpcentertopicsviewmodel-js";

        /// <summary>
        /// The help center feedback bundle
        /// </summary>
        public const string HelpCenterFeedbackBundle = "~/bundles/helpcenterfeedback-js";

        /// <summary>
        /// The help center feedback view model bundle
        /// </summary>
        public const string HelpCenterFeedbackViewModelBundle = "~/bundles/ViewModels/helpcenterfeedbackviewmodel-js";

        ///<summary>
        /// The help center export bundle
        /// </summary>
        public const string HelpCenterExportBundle = "~/bundles/helpcenterexport-js";

        /// <summary>
        /// The library alert bundle
        /// </summary>
        public const string LibraryAlertBundle = "~/bundles/libraryalert-js";

        /// <summary>
        /// The NPS dashboard view model bundle
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public const string NpsDashboardViewModelBundle = "~/bundles/ViewModels/npsdashboardviewmodel-js";

        /// <summary>
        /// The library alertlist view model bundle
        /// </summary>
        public const string LibraryAlertListViewModelBundle = "~/bundles/ViewModels/libraryalertlistviewmodel-js";

        /// <summary>
        /// The library book upload view model bundle
        /// </summary>
        public const string LibraryBookUploadViewModelBundle = "~/bundles/ViewModels/librarybookuploadviewmodel-js";

        /// <summary>
        /// The library credit view model bundle
        /// </summary>
        public const string LibraryCreditViewModelBundle = "~/bundles/ViewModels/librarycreditviewmodel-js";

        /// <summary>
        /// The library catalog bundle
        /// </summary>
        public const string LibraryCatalogBundle = "~/bundles/librarycatalog-js";

        /// <summary>
        /// The library catalog bookshelf bundle
        /// </summary>
        public const string LibraryCatalogBookshelfBundle = "~/bundles/librarycatalogbookshelf-js";

        /// <summary>
        /// The library catalog public admin
        /// </summary>
        public const string LibraryCatalogPublicAdmin = "~/bundles/librarycatalogpublicadmin-js";

        /// <summary>
        /// The extend license view model bundle
        /// </summary>
        public const string ExtendLicenseViewModelBundle = "~/bundles/ViewModels/extendlicenseviewmodel-js";

        /// <summary>
        /// The library catalog search bundle
        /// </summary>
        public const string LibraryCatalogSearchBundle = "~/bundles/ViewModels/librarycatalogsearch-js";

        /// <summary>
        /// The transaction history view model bundle
        /// </summary>
        public const string TransactionHistoryViewModelBundle = "~/bundles/ViewModels/transactionhistoryviewmodel-js";

        /// <summary>
        /// The search report view model bundle
        /// </summary>
        public const string SearchReportViewModelBundle = "~/bundles/ViewModels/searchreportviewmodel-js";

        /// <summary>
        /// The high chart stock bundle
        /// </summary>
        public const string HighChartStockBundle = "~/bundles/highchartstock";

        /// <summary>
        /// The automatic complete report view model bundle
        /// </summary>
        public const string AutoCompleteReportViewModelBundle = "~/bundles/ViewModels/autocompletereportviewmodel-js";

        /// <summary>
        /// The content API rights bundle
        /// </summary>
        public const string ContentApiRightsBundle = "~/bundles/ViewModels/contentapiaccessrightsviewmodel-js";

        /// <summary>
        /// The language bundle
        /// </summary>
        public const string LanguageBundle = "~/bundles/language-js";

        /// <summary>
        /// The source usage report view model bundle
        /// </summary>
        public const string SourceUsageReportViewModelBundle = "~/bundles/ViewModels/sourceusagereportviewmodel-js";

        /// <summary>
        /// The library book collection view model bundle
        /// </summary>
        public const string LibraryBookCollectionViewModelBundle = "~/bundles/ViewModels/librarybookcollectionviewmodel-js";

        /// <summary>
        /// The general report view model bundle
        /// </summary>
        public const string GeneralReportViewModelBundle = "~/bundles/ViewModels/generalreportviewmodel-js";

        /// <summary>
        /// The help center automatic complete bundle
        /// </summary>
        public const string HelpCenterAutoCompleteBundle = "~/bundles/helpcenterautocomplete-js";

        /// <summary>
        /// The New PDF content viewer bundle
        /// </summary>
        public const string PdfContentViewerBundle = "~/bundles/pdfContentViewer-bundles";

        /// <summary>
        /// The NPS survey bundle
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public const string NpsSurveyBundle = "~/bundles/npssurvey-bundles";

        /// <summary>
        /// The library book price bundle
        /// </summary>
        public const string LibraryBookPriceBundle = "~/bundles/librarybookprice-js";

        /// <summary>
        /// The information panel bundle
        /// </summary>
        public const string InfoPanelBundle = "~/bundles/info-panel-js";

        /// <summary>
        /// The library catalog topic bundle
        /// </summary>
        public const string LibraryCatalogTopicBundle = "~/bundles/librarycatalogtopic-js";

        /// <summary>
        /// The library report view model bundle
        /// </summary>
        public const string LibraryReportViewModelBundle = "~/bundles/ViewModels/libraryreportviewmodel-js";

        /// <summary>
        /// The catalog usage report view model bundle
        /// </summary>
        public const string CatalogUsageReportViewModelBundle = "~/bundles/ViewModels/catalogusagereportviewmodel-js";

        /// <summary>
        /// The public page menu bundle
        /// </summary>
        public const string PublicPageMenuBundle = "~/bundles/public-page-menu-js";

        /// <summary>
        /// The Bookshop view model bundle
        /// </summary>
        public const string BookshopViewModelBundle = "~/bundles/ViewModels/bookshopviewmodel-js";

        /// <summary>
        /// The bookshop add to cart view model bundle
        /// </summary>
        public const string BookshopAddToCartViewModelBundle = "~/bundles/ViewModels/bookshopaddtocartviewmodel-js";

        /// <summary>
        /// The basket view model bundle
        /// </summary>
        public const string BasketViewModelBundle = "~/bundles/ViewModels/basketviewmodel-js";

        /// <summary>
        /// The bookshop email verification view model bundle
        /// </summary>
        public const string BookshopEmailVerificationViewModelBundle = "~/bundles/ViewModels/bookshopemailverificationviewmodel-js";

        /// <summary>
        /// The checkout view model bundle
        /// </summary>
        public const string CheckoutViewModelBundle = "~/bundles/ViewModels/checkoutviewmodel-js";

        /// <summary>
        /// The bookshop order history view model bundle
        /// </summary>
        public const string BookshopOrderHistoryViewModelBundle = "~/bundles/ViewModels/bookshoporderhistoryviewmodel-js";

        /// <summary>
        /// The bookshop order items view model bundle
        /// </summary>
        public const string BookshopOrderItemsViewModelBundle = "~/bundles/ViewModels/bookshoporderitemsviewmodel-js";

        /// <summary>
        /// The order confirmation view model bundle
        /// </summary>
        public const string OrderConfirmationViewModelBundle = "~/bundles/ViewModels/orderconfirmationciewmodel-js";

        /// <summary>
        /// The library report view model bundle
        /// </summary>
        public const string BookshopReportViewModelBundle = "~/bundles/ViewModels/bookshopreportviewmodel-js";

        /// <summary>
        /// The toastr bundle
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Toastr")]
        public const string ToastrBundle = "~/bundles/toastr-js";

        /// <summary>
        /// The toastr bundle custom
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Toastr")]
        public const string ToastrBundleCustom = "~/bundles/customize-toastr-js";

        /// <summary>
        /// The application notification
        /// </summary>
        public const string AppNotification = "~/bundles/app-notification-js";

        /// <summary>
        /// The open access book ListView model bundle
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "BookList")]
        public const string OpenAccessBookListViewModelBundle = "~/bundles/openaccessbookviewmodel-js";

        /// <summary>
        /// The bookshop open access view model bundle
        /// </summary>
        public const string BookshopOpenAccessViewModelBundle = "~/bundles/ViewModels/bookshopopenaccessviewmodel-js";

        /// <summary>
        /// The batch job detail view model bundle
        /// </summary>
        public const string BatchJobDetailViewModelBundle = "~/bundles/batchjobdetailviewmodel-js";

        /// <summary>
        /// The law conversion view model bundle
        /// </summary>
        public const string LawConversionViewModelBundle = "~/bundles/ViewModels/lawconversionviewmodel-js";

        /// <summary>
        /// The file uploader view model bundle
        /// </summary>
        public const string FileUploaderViewModelBundle = "~/bundles/fileuploaderviewmodel-js";

        /// <summary>
        /// The product overview report view model bundle
        /// </summary>
        public const string ProductOverviewReportViewModelBundle = "~/bundles/ViewModels/productoverviewreportviewmodel-js";

        /// <summary>
        /// The users report view model bundle
        /// </summary>
        public const string UsersReportViewModelBundle = "~/bundles/ViewModels/usersreportviewmodel-js";

        /// <summary>
        /// The NPS report view model bundle
        /// </summary>
        public const string NpsReportViewModelBundle = "~/bundles/ViewModels/npsreportviewmodel-js";

        /// <summary>
        /// The wolters kluwer collections report view model bundle
        /// </summary>
        public const string WoltersKluwerCollectionsReportViewModelBundle = "~/bundles/ViewModels/wolterskluwercollectionsreportviewmodel-js";

        /// <summary>
        /// The clipboard helper bundle
        /// </summary>
        public const string ClipboardHelperBundle = "~/bundles/clipboard-helper-js";

        /// <summary>
        /// The user satisfaction score report view model bundle
        /// </summary>
        public const string UserSatisfactionScoreReportViewModelBundle = "~/bundles/ViewModels/usersatisfactionscorereportviewmodel-js";

        /// <summary>
        /// The content view model bundle
        /// </summary>
        public const string ContentViewModelBundle = "~/bundles/contentviewmodel-js";

        /// <summary>
        /// The report export schedule view model bundle
        /// </summary>
        public const string ReportExportScheduleViewModelBundle = "~/bundles/ViewModels/reportexportscheduleviewmodel-js";

        /// <summary>
        /// The alert report view model bundle
        /// </summary>
        public const string AlertReportViewModelBundle = "~/bundles/ViewModels/alertreportviewmodel-js";

        /// <summary>
        /// The document annotation highlighted text view model bundle
        /// </summary>
        public const string DocumentAnnotationHighlightedTextViewModelBundle = "~/bundles/ViewModels/documenthighlightedannotationviewmodel-js";

        /// <summary>
        /// The save annotation in dossier note bundle
        /// </summary>
        public const string SaveAnnotationInDossierNoteBundle = "~/bundles/li-saveannotationindossiernote-js";

        /// <summary>
        /// The dossier report view model bundle
        /// </summary>
        public const string DossierReportViewModelBundle = "~/bundles/ViewModels/dossierreportviewmodel-js";

        /// <summary>
        /// The query assistant
        /// </summary>
        public const string QueryAssistant = "~/bundles/query-assistant-js";

        /// <summary>
        /// The advance jurisprudence view bundle
        /// </summary>
        public const string AdvanceJurisprudenceViewBundle = "~/bundles/advancejurisprudenceviewer-js";

        /// <summary>
        /// The query assistant configuration view model bundle
        /// </summary>
        public const string QueryAssistantConfigurationViewModelBundle = "~/bundles/ViewModels/queryassistantconfigurationviewmodel-js";

        /// <summary>
        /// The pb local presentation bundle
        /// </summary>
        public const string PBLocalPresentationBundle = "~/bundles/pb-local-presentation-js";

        #endregion

        #region Methods

        /// <summary>
        /// Adds/Registers the JavaScript bundles
        /// </summary>
        /// <param name="bundles">The bundles collection object in Asp.Net application.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle(JqueryBundle).Include(
                "~/Scripts/jquery-{version}.js", "~/Scripts/jquery-migrate-{version}.js"));

            bundles.Add(new ScriptBundle(JqueryUiBundle).Include(
                "~/Content/jqueryui/jquery-ui.js",
                "~/Content/jqueryui/lang/datepicker-nl.js",
                "~/Content/jqueryui/lang/datepicker-fr.js",
                "~/Content/jqueryui/lang/datepicker-nl-BE.js"));

            bundles.Add(new ScriptBundle(ValidateBundle).Include(
                "~/Scripts/jquery.validate.js",
                "~/Scripts/jquery.validate.unobtrusive.js",
                "~/Scripts/custom-validate-unobtrusive.js"
                            ));

            bundles.Add(new ScriptBundle(JavaScriptTreeLocalPresentationBundle).Include("~/Scripts/jquery.jstree_localpresentation.js"));
            bundles.Add(new ScriptBundle(JqueryCookieBundle).Include("~/Scripts/jquery.cookie.js"));
            bundles.Add(new ScriptBundle(InfiniteScrollLocalPresentationBundle).Include("~/Scripts/jquery.infinitescroll-localpresentation.js"));
            bundles.Add(new ScriptBundle(ScrollIntoViewBundle).Include("~/Scripts/jquery.scrollIntoView.js"));
            bundles.Add(new Bundle(CkEditorBundle).Include("~/Content/ckeditor/ckeditor.js"));
            bundles.Add(new Bundle(CkEditorAdapterBundle).Include("~/Content/ckeditor/adapters/jquery.js"));
            bundles.Add(new ScriptBundle(GlobalBundle).Include("~/Scripts/global.js"));
            bundles.Add(new ScriptBundle(PublicPageBundle).Include("~/Scripts/publicpage.js"));
            bundles.Add(new ScriptBundle(LightBoxBundle).Include("~/Scripts/lightbox.js"));
            bundles.Add(new ScriptBundle(PreventDoubleClickBundle).Include("~/Scripts/prevent-doubleclick.js"));
            bundles.Add(new ScriptBundle(FrontEndBundle).Include("~/Scripts/frontend.js"));
            bundles.Add(new ScriptBundle(ExpiryCacheBundle).Include("~/Scripts/expirycache.js"));
            bundles.Add(new ScriptBundle(KnockoutBundle).Include("~/Scripts/knockout-3.5.1.js", "~/Scripts/knockout.mapping-latest.js"));
            bundles.Add(new ScriptBundle(InfiniteScrollBundle).Include("~/Scripts/jquery.infinitescroll.js"));
            bundles.Add(new ScriptBundle(PrintBundle).Include("~/Scripts/printThis.js"));
            bundles.Add(new ScriptBundle(SaveDocumentInDossierBundle).Include("~/Scripts/savedocumentindossier.js"));
            bundles.Add(new ScriptBundle(AutoCompleteBundle).Include("~/Scripts/autocomplete.js"));
            bundles.Add(new ScriptBundle(ShareDossierBundle).Include("~/Scripts/ViewModels/sharedossierviewmodel.js", "~/Scripts/sharingcommon.js"));
            bundles.Add(new ScriptBundle(ShareAlertBundle).Include("~/Scripts/ViewModels/sharealertviewmodel.js", "~/Scripts/sharingcommon.js"));
            bundles.Add(new ScriptBundle(ShareCustomFilterBundle).Include("~/Scripts/ViewModels/sharecustomfilterviewmodel.js", "~/Scripts/sharingcommon.js"));
            bundles.Add(new ScriptBundle(DossierListBundle).Include("~/Scripts/dossierlist.js", "~/Scripts/scroll-navigation.js"));
            bundles.Add(new ScriptBundle(DossierListViewModelBundle).Include("~/Scripts/ViewModels/dossierlistviewmodel.js"));
            bundles.Add(new ScriptBundle(NumeralBundle).Include("~/Scripts/numeral.js", "~/Scripts/numeral-locales.js"));
            bundles.Add(new ScriptBundle(AwarenessListBundle).Include("~/Scripts/awarenesslist.js", "~/Scripts/scroll-navigation.js"));
            bundles.Add(new ScriptBundle(AwarenessListViewModelBundle).Include("~/Scripts/ViewModels/awarenesslistviewmodel.js"));
            bundles.Add(new ScriptBundle(CustomFilterBundle).Include("~/Scripts/customfilter.js"));
            bundles.Add(new ScriptBundle(MomentBundle).Include("~/Scripts/moment-with-locales.js"));
            bundles.Add(new ScriptBundle(ShareResultBundle).Include("~/Scripts/shareresult.js"));
            bundles.Add(new ScriptBundle(DossierEvents).Include("~/Scripts/dossier-events.js"));
            bundles.Add(new ScriptBundle(DossierCommon).Include("~/Scripts/dossier-common.js"));
            bundles.Add(new ScriptBundle(DossierSearchBundle).Include("~/Scripts/searchbreadcrumb.js", "~/Scripts/dossiersearch.js", "~/Scripts/scroll-navigation.js", "~/Scripts/preview.js"));
            bundles.Add(new ScriptBundle(DossierSearchViewModelBundle).Include("~/Scripts/ViewModels/dossiersearchviewmodel.js", "~/Scripts/searchnavigation.js"));
            bundles.Add(new ScriptBundle(PersonalHomepageBundle).Include("~/Scripts/php.js", "~/Scripts/ViewModels/phpviewmodel.js"));
            bundles.Add(new ScriptBundle(AlertBundle).Include("~/Scripts/alert.js"));
            bundles.Add(new ScriptBundle(HistoryBundle).Include("~/Scripts/jquery.history.js"));
            bundles.Add(new ScriptBundle(SsoUserPasswordBundle).Include("~/Scripts/ssouserpassword.js"));
            bundles.Add(new ScriptBundle(NewsletterBundle).Include("~/Scripts/ViewModels/newsletterdistributionviewmodel.js", "~/Scripts/sharingcommon.js"));
            bundles.Add(new ScriptBundle(PrintResultViewModelBundle).Include("~/Scripts/ViewModels/printresultviewmodel.js"));
            bundles.Add(new ScriptBundle(PrintSearchResultViewModelBundle).Include("~/Scripts/ViewModels/printsearchresultviewmodel.js"));
            bundles.Add(new ScriptBundle(SourceBundle).Include("~/Scripts/source.js", "~/Scripts/scroll-navigation.js"));
            bundles.Add(new ScriptBundle(SourceViewModelBundle).Include("~/Scripts/ViewModels/sourceviewmodel.js"));
            bundles.Add(new ScriptBundle(SourceViewModelBundle).Include("~/Scripts/ViewModels/sourceviewmodel.js"));
            bundles.Add(new ScriptBundle(KnowhowBundle).Include("~/Scripts/ko-protected-observable.js", "~/Scripts/Administrator/ViewModels/knowhowviewmodel.js"));
            bundles.Add(new ScriptBundle(HomepageTemplateBundle).Include("~/Scripts/Administrator/homepage-template.js", "~/Scripts/Administrator/php.js"));
            bundles.Add(new ScriptBundle(HomepageTemplateViewModelBundle).Include("~/Scripts/Administrator/ViewModels/homepagetemplateviewmodel.js"));
            bundles.Add(new ScriptBundle(ShareHomepageTemplateBundle).Include("~/Scripts/sharingcommon.js", "~/Scripts/Administrator/ViewModels/sharetemplateviewmodel.js"));
            bundles.Add(new ScriptBundle(CompanyListViewModelBundle).Include("~/Scripts/Administrator/ViewModels/companylistviewmodel.js"));
            bundles.Add(new ScriptBundle(CompanyListBundle).Include("~/Scripts/Administrator/companylist.js"));
            bundles.Add(new ScriptBundle(ColorPickerBundle).Include("~/Content/colorpicker/js/colorpicker.js"));
            bundles.Add(new ScriptBundle(UserListViewModelBundle).Include("~/Scripts/Administrator/ViewModels/userlistviewmodel.js"));
            bundles.Add(new ScriptBundle(UserListBundle).Include("~/Scripts/Administrator/userlist.js"));
            bundles.Add(new ScriptBundle(WebsiteTextContentListViewModelBundle).Include("~/Scripts/Administrator/ViewModels/websitetextlistviewmodel.js"));
            bundles.Add(new ScriptBundle(WebsiteTextContentEntryViewModelBundle).Include("~/Scripts/Administrator/ViewModels/websitetextentryviewmodel.js"));
            bundles.Add(new ScriptBundle(EmailPlaceholderListViewModelBundle).Include("~/Scripts/Administrator/ViewModels/emailplaceholderlistviewmodel.js"));
            bundles.Add(new ScriptBundle(EmailTemplateListViewModelBundle).Include("~/Scripts/Administrator/ViewModels/emailtemplatelistviewmodel.js"));
            bundles.Add(new ScriptBundle(PublisherSsoListViewModelBundle).Include("~/Scripts/Administrator/ViewModels/publisherssolistviewmodel.js"));
            bundles.Add(new ScriptBundle(PublisherSsoCreateEditViewModelBundle).Include("~/Scripts/Administrator/ViewModels/savepublisherssoviewmodel.js"));
            bundles.Add(new ScriptBundle(CompanySettingBundle).Include("~/Scripts/Administrator/companysetting.js"));
            bundles.Add(new ScriptBundle(UserDetailBundle).Include("~/Scripts/Administrator/userdetail.js"));
            bundles.Add(new ScriptBundle(CompanySettingBundle).Include("~/Scripts/Administrator/companysetting.js"));
            bundles.Add(new ScriptBundle(NewsListViewModelBundle).Include("~/Scripts/Administrator/ViewModels/newslistviewmodel.js"));
            bundles.Add(new ScriptBundle(NewsBundle).Include("~/Scripts/Administrator/news.js"));
            bundles.Add(new ScriptBundle(StepsBundle).Include("~/Scripts/Administrator/steps.js"));
            bundles.Add(new ScriptBundle(ExternalDossierApprovalViewModelBundle).Include("~/Scripts/Administrator/ViewModels/externaldossierapprovalviewmodel.js"));
            bundles.Add(new ScriptBundle(UserRoleAssignmentViewModelBundle).Include("~/Scripts/Administrator/ViewModels/userroleassignmentviewmodel.js"));
            bundles.Add(new ScriptBundle(UserRoleAssignmentBundle).Include("~/Scripts/Administrator/userroleassignment.js"));
            bundles.Add(new ScriptBundle(SsoAccountValidationBundle).Include("~/Scripts/ssoaccountvalidation.js"));
            bundles.Add(new ScriptBundle(DossierOverviewReportViewModelBundle).Include("~/Scripts/Administrator/ViewModels/dossieroverviewreportviewmodel.js"));
            bundles.Add(new ScriptBundle(InvoiceOverviewReportViewModelBundle).Include("~/Scripts/Administrator/ViewModels/invoiceoverviewreportviewmodel.js"));
            bundles.Add(new ScriptBundle(AlertOverviewReportViewModelBundle).Include("~/Scripts/Administrator/ViewModels/alertoverviewreportviewmodel.js"));
            bundles.Add(new ScriptBundle(ApplicationUsageBundle).Include("~/Scripts/Administrator/applicationusagereport.js", "~/Scripts/report-common.js"));
            bundles.Add(new ScriptBundle(VisitReportBundle).Include("~/Scripts/Administrator/visitreport.js"));
            bundles.Add(new ScriptBundle(ViewChartBundle).Include("~/Scripts/Administrator/chart.js"));
            bundles.Add(new ScriptBundle(UploadFileBundle).Include("~/Scripts/Administrator/uploadfile.js"));
            bundles.Add(new ScriptBundle(SourceUsageReportBundle).Include("~/Scripts/Administrator/sourceusagereport.js", "~/Scripts/report-common.js"));
            bundles.Add(new ScriptBundle(PrintDocumentTreeBundle).Include("~/Scripts/print-document-tree.js"));
            bundles.Add(new ScriptBundle(InternalContentSearchBundle).Include("~/Scripts/Administrator/internalcontentsearch.js"));
            bundles.Add(new ScriptBundle(FallbackSettingListViewModelBundle).Include("~/Scripts/Administrator/ViewModels/fallbacksettinglistviewmodel.js"));
            bundles.Add(new ScriptBundle(BatchJobViewModelBundle).Include("~/Scripts/Administrator/ViewModels/batchjobviewmodel.js"));
            bundles.Add(new ScriptBundle(PrintDocumentTreeBundle).Include("~/Scripts/print-document-tree.js"));
            bundles.Add(new ScriptBundle(AuditTrailReportViewModelBundle).Include("~/Scripts/Administrator/ViewModels/audittrailreportviewmodel.js"));
            bundles.Add(new ScriptBundle(CreateEditCompanyBundle).Include("~/Scripts/Administrator/createeditcompany.js"));
            bundles.Add(new ScriptBundle(AllCompanyUserListViewModelBundle).Include("~/Scripts/Administrator/ViewModels/allcompanyuserlistviewmodel.js"));
            bundles.Add(new ScriptBundle(AllCompanyUserListBundle).Include("~/Scripts/Administrator/allcompanyuserlist.js"));
            bundles.Add(new ScriptBundle(CompanySsoViewModelBundle).Include("~/Scripts/Administrator/ViewModels/companyssoviewmodel.js"));
            bundles.Add(new ScriptBundle(CompanyPublisherSsoViewModelBundle).Include("~/Scripts/Administrator/ViewModels/companypublisherssoviewmodel.js"));
            bundles.Add(new ScriptBundle(AccessRightViewModelBundle).Include("~/Scripts/Administrator/ViewModels/accessrightviewmodel.js"));
            bundles.Add(new ScriptBundle(UserAccessRightViewModelBundle).Include("~/Scripts/Administrator/ViewModels/useraccessrightviewmodel.js"));
            bundles.Add(new ScriptBundle(AddUserAccessRightViewModelBundle).Include("~/Scripts/Administrator/ViewModels/adduseraccessrightviewmodel.js"));
            bundles.Add(new ScriptBundle(CustomizeTabBundle).Include("~/Scripts/customize-tab.js"));
            bundles.Add(new ScriptBundle(SearchViewModelBundle).Include("~/Scripts/ViewModels/searchviewmodel.js", "~/Scripts/searchbreadcrumb.js", "~/Scripts/searchnavigation.js"));
            bundles.Add(new ScriptBundle(SearchBundle).Include("~/Scripts/scroll-navigation.js"));
            bundles.Add(new ScriptBundle(HorizontalScrollBundle).Include("~/Scripts/jquery.mousewheel.js"));
            bundles.Add(new ScriptBundle(AnnotationBundle).Include("~/Scripts/annotator.js"));
            bundles.Add(new ScriptBundle(AddDocumentToDossierBundle).Include("~/Scripts/add-document-to-dossier.js"));
            bundles.Add(new ScriptBundle(ExcludePublicSourceAccessViewModelBundle).Include("~/Scripts/Administrator/ViewModels/excludepublicsourceaccessdetailsviewmodel.js"));
            bundles.Add(new ScriptBundle(PublicSourceSubSiteMappingBundle).Include("~/Scripts/Administrator/publicsourcesubsitemapping.js"));
            bundles.Add(new ScriptBundle(PagingBundle).Include("~/Scripts/jquery.simplePagination.js"));
            bundles.Add(new ScriptBundle(AccessRightsProfileBundle).Include("~/Scripts/Administrator/accessrightsprofile.js"));
            bundles.Add(new ScriptBundle(PaidAccessCodeSubSiteMappingBundle).Include("~/Scripts/Administrator/paidaccesscodesubsitemapping.js"));
            bundles.Add(new ScriptBundle(PublisherContractViewModelBundle).Include("~/Scripts/Administrator/ViewModels/publishercontractviewmodel.js"));
            bundles.Add(new ScriptBundle(ComprehensiveSearchViewModelBundle).Include("~/Scripts/ViewModels/comprehensivesearchviewmodel.js", "~/Scripts/searchnavigation.js", "~/Scripts/searchbreadcrumb.js", "~/Scripts/scroll-navigation.js"));
            bundles.Add(new ScriptBundle(FeatureAccessSettingViewModelBundle).Include("~/Scripts/Administrator/ViewModels/featureaccesssettingviewmodel.js"));
            bundles.Add(new ScriptBundle(LibraryCatalogViewerBundle).Include("~/Scripts/librarycatalogviewer.js"));
            bundles.Add(new ScriptBundle(ContentViewerBundle).Include("~/Scripts/contentviewer.js", "~/Scripts/contentviewer.loader.js"));
            bundles.Add(new ScriptBundle(VisitedLinkBundle).Include("~/Scripts/visitedlink.js"));
            bundles.Add(new ScriptBundle(NewSplitterBundle).Include("~/Scripts/split.js"));
            bundles.Add(new Bundle(PdfContentViewerBundle).Include("~/Content/PdfContentViewer_v10_2_3_r1/webviewer.min.js", "~/Content/PdfContentViewer_v10_2_3_r1/li-pdfcontentviewer.js"));
            bundles.Add(new ScriptBundle(Select2Bundle).Include("~/Content/Select2/js/select2.full.min.js"));
            bundles.Add(new ScriptBundle(TextSearchAutoCompleteBundle).Include("~/Scripts/textsearch-autocomplete.js"));
            bundles.Add(new ScriptBundle(WebsiteTourListViewModelBundle).Include("~/Scripts/Administrator/ViewModels/websitetourlistviewmodel.js"));
            bundles.Add(new Bundle(IntroJsBundle).Include("~/Content/introjs/intro.min.js"));
            bundles.Add(new ScriptBundle(WebsiteTourBundle).Include("~/Scripts/website-tour.js"));
            bundles.Add(new ScriptBundle(DigibiebAccessRightViewModelBundle).Include("~/Scripts/Administrator/ViewModels/digibiebaccessrightviewmodel.js"));
            bundles.Add(new ScriptBundle(DigibiebBooklistViewModelBundle).Include("~/Scripts/Administrator/ViewModels/digibiebbooklistviewmodel.js"));
            bundles.Add(new ScriptBundle(DigibiebPublisherBooklistViewModelBundle).Include("~/Scripts/Administrator/ViewModels/digibiebpublisherbooklistviewmodel.js"));
            bundles.Add(new ScriptBundle(DigibiebBookOrderViewModelBundle).Include("~/Scripts/Administrator/ViewModels/digibiebbookorderviewmodel.js"));
            bundles.Add(new ScriptBundle(SearchSessionLoggingBundle).Include("~/Scripts/searchsessionlogging.js"));
            bundles.Add(new ScriptBundle(DwellTimeBundle).Include("~/Scripts/dwell-time.js"));
            bundles.Add(new ScriptBundle(JqueryWinFocusBundle).Include("~/Scripts/jquery.winfocus.js"));
            bundles.Add(new ScriptBundle(AddKnowhowFilterViewModelBundle).Include("~/Scripts/ViewModels/addknowhowfilterviewmodel.js"));
            bundles.Add(new ScriptBundle(SearchCommonBundle).Include("~/Scripts/search-common.js"));
            bundles.Add(new ScriptBundle(SourceSearchCommonBundle).Include("~/Scripts/source-search-common.js"));
            bundles.Add(new ScriptBundle(TopicListViewModelBundle).Include("~/Scripts/ViewModels/topicsviewmodel.js"));
            bundles.Add(new ScriptBundle(SubtopicsViewModelBundle).Include("~/Scripts/Administrator/ViewModels/subtopicsviewmodel.js"));
            bundles.Add(new ScriptBundle(CreateEditSubtopicBundle).Include("~/Scripts/Administrator/createeditsubtopic.js"));
            bundles.Add(new ScriptBundle(TopicListViewModelBundle).Include("~/Scripts/Administrator/ViewModels/topicsviewmodel.js"));
            bundles.Add(new ScriptBundle(CreateEditTopicBundle).Include("~/Scripts/Administrator/createedittopic.js"));
            bundles.Add(new ScriptBundle(NpsFeedbackCampaignBundle).Include("~/Scripts/npsfeedbackcampaign.js"));
            bundles.Add(new ScriptBundle(HelpCenterStepListViewModelBundle).Include("~/Scripts/Administrator/ViewModels/helpcentersteplistviewmodel.js"));
            bundles.Add(new ScriptBundle(HelpCenterTopicsViewModelBundle).Include("~/Scripts/ViewModels/helpcentertopicsviewmodel.js"));
            bundles.Add(new ScriptBundle(HelpCenterExportBundle).Include("~/Scripts/helpcenterexport.js"));
            bundles.Add(new ScriptBundle(HelpCenterFeedbackBundle).Include("~/Scripts/helpcenterfeedback.js"));
            bundles.Add(new ScriptBundle(HelpCenterFeedbackViewModelBundle).Include("~/Scripts/Administrator/ViewModels/helpcenterfeedbackviewmodel.js"));
            bundles.Add(new ScriptBundle(NpsDashboardViewModelBundle).Include("~/Scripts/Administrator/ViewModels/npsdashboardviewmodel.js"));
            bundles.Add(new ScriptBundle(LibraryAlertBundle).Include("~/Scripts/Administrator/libraryalert.js"));
            bundles.Add(new ScriptBundle(LibraryAlertListViewModelBundle).Include("~/Scripts/Administrator/ViewModels/libraryalertlistviewmodel.js"));
            bundles.Add(new ScriptBundle(LibraryCatalogBundle).Include("~/Scripts/Administrator/loadlibrarycatalog.js"));
            bundles.Add(new ScriptBundle(LibraryCatalogBookshelfBundle).Include("~/Scripts/Administrator/librarycatalogbookshelf.js", "~/Scripts/Administrator/ViewModels/librarycatalogviewmodel.js", "~/Scripts/moment.js"));
            bundles.Add(new ScriptBundle(LibraryCreditViewModelBundle).Include("~/Scripts/Administrator/ViewModels/librarycreditviewmodel.js"));
            bundles.Add(new ScriptBundle(LibraryBookUploadViewModelBundle).Include("~/Scripts/Administrator/ViewModels/librarybookuploadviewmodel.js"));
            bundles.Add(new ScriptBundle(ExtendLicenseViewModelBundle).Include("~/Scripts/Administrator/ViewModels/extendlicenseviewmodel.js"));
            bundles.Add(new ScriptBundle(LibraryCatalogSearchBundle).Include("~/Scripts/Administrator/librarycatalogsearch.js"));
            bundles.Add(new ScriptBundle(TransactionHistoryViewModelBundle).Include("~/Scripts/Administrator/ViewModels/transactionhistoryviewmodel.js"));
            bundles.Add(new ScriptBundle(SearchReportViewModelBundle).Include("~/Scripts/Administrator/ViewModels/searchreportviewmodel.js", "~/Scripts/report-common.js"));
            bundles.Add(new Bundle(HighChartStockBundle).Include("~/Content/highchartstock/js/highstock.src.js", "~/Content/highchartstock/js/modules/drilldown.src.js", "~/Content/highchartstock/js/modules/sunburst.src.js", "~/Content/highchartstock/js/modules/exporting.src.js", "~/Content/highchartstock/js/modules/accessibility.src.js"));
            bundles.Add(new ScriptBundle(AutoCompleteReportViewModelBundle).Include("~/Scripts/Administrator/ViewModels/autocompletereportviewmodel.js", "~/Scripts/report-common.js"));
            bundles.Add(new ScriptBundle(ContentApiRightsBundle).Include("~/Scripts/Administrator/ViewModels/contentapiaccessrightsviewmodel.js"));
            bundles.Add(new ScriptBundle(LanguageBundle).Include("~/Scripts/language.js"));
            bundles.Add(new ScriptBundle(LibraryCatalogPublicAdmin).Include("~/Scripts/Administrator/librarycatalogpublicadmin.js"));
            bundles.Add(new ScriptBundle(SourceUsageReportViewModelBundle).Include("~/Scripts/Administrator/ViewModels/sourceusagereportviewmodel.js", "~/Scripts/report-common.js"));
            bundles.Add(new ScriptBundle(LibraryBookCollectionViewModelBundle).Include("~/Scripts/Administrator/ViewModels/librarybookcollectionaccessviewmodel.js"));
            bundles.Add(new ScriptBundle(GeneralReportViewModelBundle).Include("~/Scripts/Administrator/ViewModels/generalreportviewmodel.js", "~/Scripts/report-common.js"));
            bundles.Add(new ScriptBundle(HelpCenterAutoCompleteBundle).Include("~/Scripts/helpcenterautocomplete.js"));
            bundles.Add(new ScriptBundle(NpsSurveyBundle).Include("~/Content/NpsSurvey/npssurvey.js"));
            bundles.Add(new ScriptBundle(LibraryBookPriceBundle).Include("~/Scripts/Administrator/librarybookprice.js"));
            bundles.Add(new ScriptBundle(InfoPanelBundle).Include("~/Scripts/info-panel.js"));
            bundles.Add(new ScriptBundle(LibraryCatalogTopicBundle).Include("~/Scripts/Administrator/librarycatalogtopic.js"));
            bundles.Add(new ScriptBundle(LibraryReportViewModelBundle).Include("~/Scripts/Administrator/ViewModels/libraryreportviewmodel.js", "~/Scripts/report-common.js"));
            bundles.Add(new ScriptBundle(CatalogUsageReportViewModelBundle).Include("~/Scripts/Administrator/ViewModels/catalogusagereportviewmodel.js", "~/Scripts/report-common.js"));
            bundles.Add(new ScriptBundle(PublicPageMenuBundle).Include("~/Scripts/public-page-menu.js"));
            bundles.Add(new Bundle(ToastrBundle).Include("~/Content/toastr/toastr.min.js"));
            bundles.Add(new ScriptBundle(ToastrBundleCustom).Include("~/Scripts/customize-toastr.js"));
            bundles.Add(new ScriptBundle(BookshopViewModelBundle).Include("~/Scripts/ViewModels/bookshoporderviewmodel.js"));
            bundles.Add(new ScriptBundle(BookshopAddToCartViewModelBundle).Include("~/Scripts/ViewModels/bookshopaddtocartviewmodel.js"));
            bundles.Add(new ScriptBundle(BasketViewModelBundle).Include("~/Scripts/ViewModels/basketviewmodel.js"));
            bundles.Add(new ScriptBundle(BookshopEmailVerificationViewModelBundle).Include("~/Scripts/ViewModels/bookshopemailverificationviewmodel.js"));
            bundles.Add(new ScriptBundle(BookshopReportViewModelBundle).Include("~/Scripts/Administrator/ViewModels/bookshopreportviewmodel.js", "~/Scripts/report-common.js"));
            bundles.Add(new ScriptBundle(CheckoutViewModelBundle).Include("~/Scripts/ViewModels/checkoutviewmodel.js"));
            bundles.Add(new ScriptBundle(BookshopOrderHistoryViewModelBundle).Include("~/Scripts/ViewModels/bookshoporderhistoryviewmodel.js"));
            bundles.Add(new ScriptBundle(BookshopOrderItemsViewModelBundle).Include("~/Scripts/ViewModels/bookshoporderitemsviewmodel.js"));
            bundles.Add(new ScriptBundle(OrderConfirmationViewModelBundle).Include("~/Scripts/ViewModels/orderconfirmationviewmodel.js"));
            bundles.Add(new ScriptBundle(AppNotification).Include("~/Scripts/app-notification.js"));
            bundles.Add(new ScriptBundle(OpenAccessBookListViewModelBundle).Include("~/Scripts/Administrator/ViewModels/openaccessbookviewmodel.js"));
            bundles.Add(new ScriptBundle(BookshopOpenAccessViewModelBundle).Include("~/Scripts/ViewModels/bookshopopenaccessviewmodel.js"));
            bundles.Add(new ScriptBundle(BatchJobDetailViewModelBundle).Include("~/Scripts/Administrator/ViewModels/batchjobdetailviewmodel.js"));
            bundles.Add(new ScriptBundle(LawConversionViewModelBundle).Include("~/Scripts/Administrator/ViewModels/lawconversionviewmodel.js"));
            bundles.Add(new ScriptBundle(FileUploaderViewModelBundle).Include("~/Scripts/fileuploaderviewmodel.js"));
            bundles.Add(new ScriptBundle(ProductOverviewReportViewModelBundle).Include("~/Scripts/Administrator/ViewModels/productoverviewreportviewmodel.js"));
            bundles.Add(new ScriptBundle(UsersReportViewModelBundle).Include("~/Scripts/Administrator/ViewModels/usersreportviewmodel.js", "~/Scripts/report-common.js"));
            bundles.Add(new ScriptBundle(NpsReportViewModelBundle).Include("~/Scripts/Administrator/ViewModels/npsreportviewmodel.js", "~/Scripts/report-common.js"));
            bundles.Add(new ScriptBundle(WoltersKluwerCollectionsReportViewModelBundle).Include("~/Scripts/Administrator/ViewModels/wolterskluwercollectionsreportviewmodel.js"));
            bundles.Add(new ScriptBundle(ClipboardHelperBundle).Include("~/Scripts/clipboard-helper.js"));
            bundles.Add(new ScriptBundle(UserSatisfactionScoreReportViewModelBundle).Include("~/Scripts/Administrator/ViewModels/usersatisfactionscorereportviewmodel.js", "~/Scripts/report-common.js"));
            bundles.Add(new ScriptBundle(ContentViewModelBundle).Include("~/Scripts/Administrator/ViewModels/uploadinternalcontentviewmodel.js"));
            bundles.Add(new ScriptBundle(ReportExportScheduleViewModelBundle).Include("~/Scripts/Administrator/ViewModels/reportexportscheduleviewmodel.js"));
            bundles.Add(new ScriptBundle(AlertReportViewModelBundle).Include("~/Scripts/Administrator/ViewModels/alertreportviewmodel.js", "~/Scripts/report-common.js"));
            bundles.Add(new ScriptBundle(DocumentAnnotationHighlightedTextViewModelBundle).Include("~/Scripts/ViewModels/documenthighlightedannotationviewmodel.js", "~/Scripts/scroll-navigation.js"));
            bundles.Add(new ScriptBundle(SaveAnnotationInDossierNoteBundle).Include("~/Content/PdfContentViewer_v10_2_3_r1/li-saveannotationindossiernote.js"));
            bundles.Add(new ScriptBundle(DossierReportViewModelBundle).Include("~/Scripts/Administrator/ViewModels/dossierreportviewmodel.js", "~/Scripts/report-common.js"));
            bundles.Add(new ScriptBundle(QueryAssistant).Include("~/Scripts/query-assistant.js"));
            bundles.Add(new ScriptBundle(AdvanceJurisprudenceViewBundle).Include("~/Scripts/advance-jurisprudence-viewer.js"));
            bundles.Add(new ScriptBundle(QueryAssistantConfigurationViewModelBundle).Include("~/Scripts/Administrator/ViewModels/queryassistantconfigurationviewmodel.js"));
            bundles.Add(new ScriptBundle(PBLocalPresentationBundle).Include("~/Scripts/pb-local-presentation.js"));
        }

        #endregion
    }
}