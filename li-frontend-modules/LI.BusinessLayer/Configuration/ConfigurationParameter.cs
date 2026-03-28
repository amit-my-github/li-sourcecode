using System.Diagnostics.CodeAnalysis;
using System.Web;

namespace LI.BusinessLayer.Configuration
{
    /// <summary>
    /// Class, maintaining configuration parameters
    /// </summary>
    [ExcludeFromCodeCoverage]
    public static class ConfigurationParameter
    {
        #region Member variables

        /// <summary>
        /// The page size for search results
        /// </summary>
        public const int PageSizeForSearchResults = 20;

        /// <summary>
        /// The dossier name length
        /// </summary>
        public const int DossierNameLength = 60;

        /// <summary>
        /// The date fields (usually, Solr date fields)
        /// </summary>
        public const string DateFields = "DatePublication|DateEnactment|DateAdd|DateCommencement|DateWithdrawal";

        /// <summary>
        /// Threshold for grouping the navigation items
        /// </summary>
        public const int GroupNavigationItemsThreshold = 30;

        /// <summary>
        /// Flag to enable/disable auto-click feature on navigation items
        /// </summary>
        public static readonly bool AutoClickEnabled = true;

        /// <summary>
        /// Threshold for max. number of auto clicks to serve
        /// </summary>
        public const int AutoClickThreshold = 10;
        
        /// <summary>
        /// Maximum number of documents allowed inside a dossier
        /// </summary>
        public const int MaxDossierDocuments = 5000;

        /// <summary>
        /// The maximum results allowed to share via multiple selection
        /// </summary>
        public const int MaxResultsAllowedToShareViaMultipleSelection = 500;

        /// <summary>
        /// Indicates whether access code filters should be optimized with wild cards 
        /// </summary>
        public static readonly bool OptimizeAccessCodes = true;

        /// <summary>
        /// These meta data values are not displayed in search results, document profile meta data, for example
        /// </summary>
        public const string InvalidMetaFieldValues = "0|Onbekend|Niet van toepassing";

        /// <summary>
        /// Number, by which character truncation is avoided even if max length for element is reached
        /// </summary>
        public const int IncreaseCharMaxLengthBy = 4;

        /// <summary>
        /// Solr request timeout in milliseconds (0=Infinite)
        /// </summary>
        public const int SolrRequestTimeout = 90000;

        /// <summary>
        /// Dossier Note URL format/suffix
        /// </summary>
        public const string DossierNoteUrlFormat = "/Permalink.aspx?dnid={0}";

        /// <summary>
        /// Path to Backend/Crab service where dossier note is posted
        /// </summary>
        public const string CrabServicePathForDossierNote = "/content/upload/dossiernote/{customer_name}/{userid}/{action}";

        /// <summary>
        /// Unsafe characters to prevent from crab request/post
        /// </summary>
        private static readonly string[] CrabServiceUnsafeCharactersForPost = { "/", "&", "?", "\\", " " };

        /// <summary>
        /// Assemblies that should be used for compiling code while invoking publisher sso Soap service
        /// </summary>
        private static readonly string[] PublisherSsoAssembliesForCompilation = { "System.dll", "System.Xml.dll", "System.Web.Services.dll", "System.Data.dll", "System.Net.dll", "System.Security.dll" };

        /// <summary>
        /// Supported file types for highlighting
        /// </summary>
        private static readonly string[] FileExtensionsForHighlighting = { ".htm", ".html", ".asp", ".aspx", ".php", ".pl", ".pdf", ".shtml", ".shtm", ".jsp", ".ashx" };

        /// <summary>
        /// Regex pattern for protected content documents
        /// </summary>
        public const string ProtectedContentUrlPattern = "legalintelligence.com/protectedcontent/";

        /// <summary>
        /// The local content URL pattern
        /// </summary>
        public const string LocalContentUrlPattern = "/documents/local";

        /// <summary>
        /// Rows to fetch Audit trail (Solr) records in smaller slots instead of fetching the entire result-set in a single fetch
        /// </summary>
        public const int SolrRowsForAuditTrailReport = 300;

        /// <summary>
        /// Max. number of alerts allowed per user (as owner)
        /// </summary>
        public const int MaxAllowedAlerts = 1000;

        /// <summary>
        /// Max. number of dossiers allowed per user (as owner)
        /// </summary>
        public const int MaxAllowedDossiers = 500;

        /// <summary>
        /// Solr filter for Search operation
        /// </summary>
        public const string SearchVisibilityFilter = "(DocumentVisibility:(\"DEFAULT\" OR \"CATALOGUS\") AND ValidRange:[NOW/DAY TO NOW/DAY])";

        /// <summary>
        /// The date, used to find consolidated version of the law - format yyyymmdd
        /// </summary>
        public const string MinEffectiveDate = "20020501";

        /// <summary>
        /// User's active status tolerance minutes - User is shown as logged-in in UM part if last-activity of the user is reported within following minutes of tolerance
        /// </summary>
        public const int UserActiveStatusToleranceMinutes = 240;

        /// <summary>
        /// Top level navigation group name for internal content. This value is replaced by company name in navigation. 
        /// </summary>
        public const string InternalContentTopLevelNavigationGroupName = "Intern";

        /// <summary>
        /// Maximum number of email addresses to be stored in database for search result email
        /// </summary>
        public const int MaxEmailAddressToStoreForSearchResult = 10;

        /// <summary>
        /// Bunch size of documents, posted for indexing in Awareness box
        /// </summary>
        public const int AwarenessBoxIndexingBunchSize = 50;

        /// <summary>
        /// Max number of items display in autocomplete list
        /// </summary>
        public const int AutoCompleteSuggestionMaxCount = 40;

        /// <summary>
        /// Maximum Rss feed result elements can be added on home page
        /// </summary>
        public const int MaxRssFeedOnHomepage = 10;

        /// <summary>
        /// Request timeout (ms) for fetching rss feed details on home page
        /// </summary>
        public const int RssRequestTimeout = 15000;

        /// <summary>
        /// Maximum length for dossier note subtitle
        /// </summary>
        public const int DossierNoteSubtitleMaxLength = 250;

        /// <summary>
        /// Maximum number of custom filters that can be added by user
        /// </summary>
        public const int MaxCustomFilters = 75;

        /// <summary>
        /// Maximum length for rss feed description
        /// </summary>
        public const int MaxLengthRssFeedDescription = 100;

        /// <summary>
        /// Maximum number of news shown on home page
        /// </summary>
        public const int MaxNewsShownOnHomepage = 5;

        /// <summary>
        /// Maximum number of recent searches shown on home page
        /// </summary>
        public const int MaxRecentSearchesShownOnHomepage = 5;

        /// <summary>
        /// The sso user account validation days
        /// </summary>
        public const int SsoUserAccountValidationDays = 28;

        /// <summary>
        /// No. of dossiers shown in Recently Used section
        /// </summary>
        public const int RecentDossierListCount = 5;

        /// <summary>
        /// Maximum text length to display for (sub)dossier name, in PDF
        /// </summary>
        public const int MaxDossierNameTextLengthForPdf = 50;

        /// <summary>
        /// Solr request timeout for source usage report export in millisecond (0=Infinite)
        /// </summary>
        public const int SolrRequestTimeoutForSourceUsageReportExport = 900000;

        /// <summary>
        /// Maximum multiple recipient email list limit
        /// </summary>
        public const int MaximumEmailRecipientLimit = 40;

        /// <summary>
        /// The page size for Administration module pages
        /// </summary>
        public const int PageSizeForAdminModule = 50;

        /// <summary>
        /// Threshold, used to check availability of (KLI) Sync program registration limit. Mail is sent if this limit reached
        /// </summary>
        public const int SyncProgramRegistrationThreshold = 5;

        /// <summary>
        /// The document summary text maximum length
        /// </summary>
        public const int DocumentSummaryTextMaxLength = 600;

        /// <summary>
        /// The document sub title maximum length
        /// </summary>
        public const int DocumentSubtitleMaxLength = 600;

        /// <summary>
        /// The subtitle and summary comparison length
        /// </summary>
        public const int SubtitleAndSummaryComparisonLength = 100;

        /// <summary>
        /// The search ids for cross reference search
        /// </summary>
        public const string SearchIdsForCrossReferenceSearch = "37,38,39,40,41,49";

        /// <summary>
        /// The search ids for text search
        /// </summary>
        public const string SearchIdsForTextSearch = "1,22,23,54";

        /// <summary>
        /// Maximum number of pinned sources that can be added on home page
        /// </summary>
        public const int MaxPinnedSourcesOnHomepage = 25;

        /// <summary>
        /// Maximum number of pinned dossiers that can be added on home page
        /// </summary>
        public const int MaxPinnedDossiersOnHomepage = 25;

        /// <summary>
        /// Maximum number of pinned alerts/awareness that can be added on home page
        /// </summary>
        public const int MaxPinnedAwarenessOnHomepage = 20;

        /// <summary>
        /// Maximum number of unpinned sources that can be added on home page
        /// </summary>
        public const int MaxUnpinnedSourcesOnHomepage = 3;

        /// <summary>
        /// Maximum number of unpinned dossiers that can be added on home page
        /// </summary>
        public const int MaxUnpinnedDossiersOnHomepage = 3;

        /// <summary>
        /// Maximum number of unpinned alerts/awareness that can be added on home page
        /// </summary>
        public const int MaxUnpinnedAwarenessOnHomepage = 3;

        /// <summary>
        /// Annotation URL format/suffix
        /// </summary>
        public const string AnnotationUrlFormat = "/Permalink?annotationId={0}";

        /// <summary>
        /// Alert process: Retry interval after solr query timeout in milliseconds
        /// </summary>
        public const int RetryIntervalAfterSolrQueryTimeoutForAlertProcess = 300000;

        /// <summary>
        /// Parameter to set document download request timeout in millisecond (0=Infinite), this parameter must be less than service time-out value configured at client application
        /// </summary>
        public const int DocumentDownloadRequestTimeout = 45000;

        /// <summary>
        /// Flag to enable/disable results grouping feature, for book records
        /// </summary>
        public static readonly bool EnableResultsGroupingForBooks = true;

        /// <summary>
        /// The maximum pinned custom filters on homepage
        /// </summary>
        public const int MaxPinnedCustomFiltersOnHomepage = 10;

        /// <summary>
        /// The publication date limit
        /// </summary>
        public const int PublicationDateLimit = 28;

        /// <summary>
        /// The date added limit
        /// </summary>
        public const int DateAddedLimit = 14;

        /// <summary>
        /// The maximum custom links on homepage
        /// </summary>
        public const int MaximumCustomLinksOnHomepage = 100;

        /// <summary>
        /// The text search auto complete suggestions request timeout
        /// </summary>
        public const int TextSearchAutoCompleteSuggestionsRequestTimeout = 15000;

        /// <summary>
        /// The search auto complete suggestions request timeout
        /// </summary>
        public const int SearchAutoCompleteSuggestionsRequestTimeout = 15000;

        /// <summary>
        /// The special feature reference link request timeout
        /// </summary>
        public const int SpecialFeatureReferenceLinkRequestTimeout = 10000;

        /// <summary>
        /// The digibieb content URL pattern
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        public const string DigibiebContentUrlPattern = "/documents/digibieb";

        /// <summary>
        /// The catalog content URL pattern
        /// </summary>
        public const string CatalogContentUrlPattern = "/catalogs/";

        /// <summary>
        /// The digibieb lock period in minutes
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        public const int DigibiebLockPeriodInMinutes = 15;

        /// <summary>
        /// The digibieb terminating period in minutes
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        public const int DigibiebTerminatingPeriodInMinutes = 5;

        /// <summary>
        /// The word separators
        /// </summary>
        public static readonly string WordSeparators = @"<TAB><LF><CR><SPC>!""#%&'()*+,-/:;<=>?[\]^_\{|\}~‘’§«».`""" + HttpUtility.HtmlDecode("&#8221;") + HttpUtility.HtmlDecode("&#8220;");

        /// <summary>
        /// The maximum knowhow filters
        /// </summary>
        public const int MaxKnowhowFilters = 25;

        /// <summary>
        /// The selection criteria days
        /// </summary>
        public const int SelectionCriteriaDays = 60;

        /// <summary>
        /// The solr import request timeout
        /// </summary>
        public const int SolrImportRequestTimeout = 900000;

        /// <summary>
        /// The solr delete request timeout
        /// </summary>
        public const int SolrDeleteRequestTimeout = 900000;

        /// <summary>
        /// The waiting period to get import status - in milliseconds.
        /// </summary>
        public const int WaitingPeriodImportStatus = 60000;

        /// <summary>
        /// The sub dossier maximum level
        /// </summary>
        public const int SubDossierMaxLevel = 4;

        /// <summary>
        /// The maximum degree of parallelism for Parallel loop
        /// </summary>
        public const int MaxDegreeOfParallelism = 20;

        /// <summary>
        /// The content viewer service request timeout in milliseconds.
        /// </summary>
        public const int ContentViewerServiceRequestTimeout = 10000;

        /// <summary>
        /// The author search auto complete suggestions request timeout
        /// </summary>
        public const int AuthorSearchAutoCompleteSuggestionsRequestTimeout = 15000;

        /// <summary>
        /// The maximum pinned catalogs on homepage
        /// </summary>
        public const int MaxPinnedCatalogsOnHomepage = 25;

        /// <summary>
        /// The user deactivation days
        /// </summary>
        public const int UserDeactivationDays = 90;
        
        /// <summary>
        /// The decaf request timeout
        /// </summary>
        public const int DecafRequestTimeout = 10000;

        /// <summary>
        /// The library book price update API request timeout
        /// </summary>
        public const int LibraryBookPriceUpdateApiRequestTimeout = 10000;

        /// <summary>
        /// The maximum recent searches
        /// </summary>
        public const int MaxRecentSearches = 20;

        /// <summary>
        /// The maximum recent searches shown in autocomplete
        /// </summary>
        public const int MaxRecentSearchesShownInAutoComplete = 3;

        /// <summary>
        /// The page size for academic bookshop
        /// </summary>
        public const int PageSizeForAcademicBookshop = 20;

        /// <summary>
        /// The first log on selection criteria days
        /// </summary>
        public const int FirstLogOnSelectionCriteriaDays = 30;
        
        /// <summary>
        /// Path to Backend/Crab service where internal content is posted
        /// </summary>
        public const string CrabServicePathForInternalContent = "/content/upload/customer/{customer_name}/{action}";

        /// <summary>
        /// The crab service path for library catalog
        /// </summary>
        public const string CrabServicePathForLibraryCatalog = "/content/upload/catalog/{customer_name}/{action}";
                
        /// <summary>
        /// The internal content crab request timeout
        /// </summary>
        public const int InternalContentCrabRequestTimeout = 120000;

        /// <summary>
        /// The maximum recent visited documents shown on homepage
        /// </summary>
        public const int MaxRecentVisitedDocumentsShownOnHomepage = 5;

        /// <summary>
        /// The maximum documents count
        /// </summary>
        public const int MaxDocumentsCount = 50;

        #endregion

        #region Methods

        /// <summary>
        /// Gets the file extensions for highlighting.
        /// </summary>
        public static string[] GetFileExtensionsForHighlighting()
        {
            return FileExtensionsForHighlighting;
        }

        /// <summary>
        /// Gets the unsafe characters to prevent from crab request/post
        /// </summary>
        public static string[] GetCrabServiceUnsafeCharactersForPost()
        {
            return CrabServiceUnsafeCharactersForPost;
        }

        /// <summary>
        /// Gets the assemblies that should be used for compiling code while invoking publisher sso Soap service.
        /// </summary>
        public static string[] GetPublisherSsoAssembliesForCompilation()
        {
            return PublisherSsoAssembliesForCompilation;
        }
       
        #endregion
    }
}