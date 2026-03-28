namespace LI.Web.Core.General.WebConstants
{
    /// <summary>
    /// Common constants for LI.Web
    /// </summary>
    public static class CommonConstants
    {
        #region Common

        /// <summary>
        /// The constant for yes
        /// </summary>
        public const string ConstantsYes = "yes";

        /// <summary>
        /// The constant for  no
        /// </summary>
        public const string ConstantsNo = "no";

        /// <summary>
        /// The cookie date format
        /// </summary>
        public const string CookieDateFormat = "dd/MM/yyyy HH:mm:ss";

        /// <summary>
        /// The starts with HTTP
        /// </summary>
        public const string StartsWithHttp = "http://";

        /// <summary>
        /// The starts with HTTPS
        /// </summary>
        public const string StartsWithHttps = "https://";

        /// <summary>
        /// The onix date time format
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Onix")]
        public const string OnixDateTimeFormat = "yyyyMMddTHHmm";

        /// <summary>
        /// The onix date format
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Onix")]
        public const string OnixDateFormat = "yyyyMMdd";

        /// <summary>
        /// The sub dossier level limit
        /// </summary>
        public const int SubDossierLevelLimit = 4;

        /// <summary>
        /// The item type dossier
        /// </summary>
        public const string ItemTypeDossier = "Dossier";

        /// <summary>
        /// The item type search
        /// </summary>
        public const string ItemTypeSearch = "Search";

        /// <summary>
        /// The maximum records selected count
        /// </summary>
        public const string MaxRecordsSelectedCount = "@MaxRecordsSelectedCount@";

        /// <summary>
        /// The documents
        /// </summary>
        public const string Documents = "documents";

        /// <summary>
        /// The homepage template
        /// </summary>
        public const string HomepageTemplate = "HomepageTemplate";

        /// <summary>
        /// All company user
        /// </summary>
        public const string AllCompanyUser = "AllCompanyUser";

        /// <summary>
        /// The print date
        /// </summary>
        public const string PrintDate = "@Date@";

        /// <summary>
        /// The user name
        /// </summary>
        public const string UserName = "@UserName@";

        /// <summary>
        /// The company name
        /// </summary>
        public const string CompanyName = "@CompanyName@";

        /// <summary>
        /// The email
        /// </summary>
        public const string Email = "@Email@";

        #endregion

        #region UserProfile Home DropDown Value

        /// <summary>
        /// The culture information
        /// </summary>
        public const string CultureInfo = "en-US";

        /// <summary>
        /// The twitter
        /// </summary>
        public const string Twitter = "twitter";

        /// <summary>
        /// The linkedin
        /// </summary>
        public const string LinkedIn = "linkedin";

        /// <summary>
        /// The facebook
        /// </summary>
        public const string Facebook = "facebook";

        /// <summary>
        /// The document shared via
        /// </summary>
        public const string DocumentSharedVia = "Document shared via: ";

        #endregion

        #region ExpiryCache

        /// <summary>
        /// The logging cache
        /// </summary>
        public const string LoggingCache = "Logging Cache";

        /// <summary>
        /// The publisher saml data
        /// </summary>
        public const string PublisherSamlData = "Publisher SAML data cache";

        /// <summary>
        /// The fallback status
        /// </summary>
        public const string FallbackStatus = "Fallback Status";

        /// <summary>
        /// The expire objects
        /// </summary>
        public const string ExpireObjects = "expireobjects";

        /// <summary>
        /// All access code cache
        /// </summary>
        public const string AllAccessCodeCache = "All access code cache";

        /// <summary>
        /// The publisher code mapping
        /// </summary>
        public const string PublisherCodeMapping = "Publisher code mapping cache";

        /// <summary>
        /// The content text cache
        /// </summary>
        public const string ContentTextCache = "Content text cache";

        /// <summary>
        /// The site statistics script cache
        /// </summary>
        public const string SiteStatisticsScriptCache = "Site statistics script cache";

        /// <summary>
        /// The email placeholder cache
        /// </summary>
        public const string EmailPlaceholderCache = "Email placeholder cache";

        /// <summary>
        /// The email template cache
        /// </summary>
        public const string EmailTemplateCache = "Email template cache";

        /// <summary>
        /// The application setting cache
        /// </summary>
        public const string ApplicationSettingCache = "Application setting cache";

        /// <summary>
        /// The site information cache
        /// </summary>
        public const string SiteInformationCache = "Site information cache";

        /// <summary>
        /// The document URL fallback cache
        /// </summary>
        public const string DocumentUrlFallbackCache = "Document url fallback cache";

        /// <summary>
        /// The excluded sources solr filter cache
        /// </summary>
        public const string ExcludedSourcesSolrFilterCache = "Excluded sources Solr filter cache";

        /// <summary>
        /// The publisher and publication usage log cache
        /// </summary>
        public const string PublisherAndPublicationUsageLogCache = "Publisher and publication usage log cache";

        #endregion

        #region Dossier Navigation Filter Type

        /// <summary>
        /// The item type collection
        /// </summary>
        public const string ItemTypeCollection = "Collection";

        /// <summary>
        /// The linefeed
        /// </summary>
        public const string Linefeed = " <<LF>> ";

        #endregion

        #region Home

        /// <summary>
        /// The sso result token for generic
        /// </summary>
        public const string SsoResultTokenGeneric = "GENERIC_";

        #endregion

        #region Bookshop

        /// <summary>
        /// The continue shopping
        /// </summary>
        public const string ContinueShopping = "CONTINUE_SHOPPING";

        /// <summary>
        /// The go to cart
        /// </summary>
        public const string GoToCart = "GO_TO_CART";

        #endregion

        #region FileUploadHandler

        /// <summary>
        /// The invalid file type
        /// </summary>
        public const string InvalidFileType = "INVALIDFILETYPE";

        /// <summary>
        /// The dossier name mandatory
        /// </summary>
        public const string DossierNameMandatory = "DOSSIERNAMEMANDATORY";

        /// <summary>
        /// The file mandatory
        /// </summary>
        public const string FileMandatory = "FILEMANDATORY";

        /// <summary>
        /// The file size exceeded
        /// </summary>
        public const string FileSizeExceeded = "FILESIZEEXCEEDED";

        #endregion

    }
}