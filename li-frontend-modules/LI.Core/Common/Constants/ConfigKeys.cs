namespace LI.Core.Common.Constants
{
    /// <summary>
    /// Config keys class
    /// </summary>
    public static class ConfigKeys
    {
        #region Constants

        /// <summary>
        /// The connection string to be used
        /// </summary>
        public const string ConnectionString = "ConnString";

        /// <summary>
        /// The entity framework database connection string
        /// </summary>
        public const string EntityFrameworkDatabaseConnectionString = "EntityFrameworkDatabaseConnectionString";

        /// <summary>
        /// The solr fixed parameters
        /// </summary>
        public const string SolrFixedParams = "SolrFixedParams";

        /// <summary>
        /// The stop words file
        /// </summary>
        public const string StopWordsFile = "StopwordsFile";

        /// <summary>
        /// The website base URL
        /// </summary>
        public const string WebsiteBaseUrl = "WebsiteBaseURL";

        /// <summary>
        /// The access code template upload for internal contents uploaded by user
        /// </summary>
        public const string AccessCodeTemplateUpload = "AccessCodeTemplate_Upload";

        /// <summary>
        /// The kluwer publisher ids (comma seprated)
        /// </summary>
        public const string KluwerPublisherIds = "KluwerPublisherIDs";

        /// <summary>
        /// The access code template dossier note
        /// </summary>
        public const string AccessCodeTemplateDossierNote = "AccessCodeTemplate_DossierNote";

        /// <summary>
        /// The kluwer gasso details identifier
        /// </summary>
        public const string KluwerSsoDetailsId = "KluwerGASSODetailsID";

        /// <summary>
        /// Info from email address
        /// </summary>
        public const string InfoFromEmailAddress = "InfoFromEmailAddress";

        /// <summary>
        /// The inquiry email send to
        /// </summary>
        public const string InquiryEmailSendTo = "InquiryEmailSendTo";

        /// <summary>
        /// From email name
        /// </summary>
        public const string FromEmailName = "FromEmailName";

        /// <summary>
        /// The feedback email send to
        /// </summary>
        public const string FeedbackEmailSendTo = "FeedbackEmailSendTo";

        /// <summary>
        /// The MSMQ log path
        /// </summary>
        public const string MsmqLogPath = "MsmqLogPath";

        /// <summary>
        /// The no reply from email address
        /// </summary>
        public const string NoReplyFromEmailAddress = "NoReplyFromEmailAddress";

        /// <summary>
        /// The local presentation health check URL
        /// </summary>
        public const string LocalPresentationHealthCheckUrl = "LocalPresentationHealthCheckUrl";

        /// <summary>
        /// It department email address
        /// </summary>
        public const string ItDepartmentEmailAddress = "ITDepartmentEmailAddress";

        /// <summary>
        /// The admin operation report to email address
        /// </summary>
        public const string AdminOperationReportToEmailAddress = "AdminOperationReport_ToEmailAddress";

        /// <summary>
        /// The local presentation service URL
        /// </summary>
        public const string LocalPresentationServiceUrl = "LocalPresentationServiceUrl";

        /// <summary>
        /// The document meta data crab URL
        /// </summary>
        public const string DocumentMetadataCrabUrl = "DocumentMetaDataCrabUrl";

        /// <summary>
        /// The access code template annotation
        /// </summary>
        public const string AccessCodeTemplateAnnotation = "AccessCodeTemplate_Annotation";

        /// <summary>
        /// The sales email address
        /// </summary>
        public const string SalesEmailAddress = "SalesEmailAddress";

        /// <summary>
        /// The document open enable kluwer highlighting data logging
        /// </summary>
        public const string DocumentOpenEnableKluwerHighlightingDataLogging = "DocumentOpen_EnableKluwerHighlightingDataLogging";

        /// <summary>
        /// The document open enable trace
        /// </summary>
        public const string DocumentOpenEnableTrace = "DocumentOpen_EnableTrace";

        /// <summary>
        /// The document open kluwer highlighting data log folder
        /// </summary>
        public const string DocumentOpenKluwerHighlightingDataLogFolder = "DocumentOpen_KluwerHighlightingDataLogFolder";

        /// <summary>
        /// The admin operation report save path
        /// </summary>
        public const string AdminOperationReportSavePath = "AdminOperationReport_SavePath";

        /// <summary>
        /// The admin operation report from email address
        /// </summary>
        public const string AdminOperationReportFromEmailAddress = "AdminOperationReport_FromEmailAddress";

        /// <summary>
        /// The crab service base URL
        /// </summary>
        public const string CrabServiceBaseUrl = "CrabServiceBaseURL";

        /// <summary>
        /// The solr join score local parameter
        /// Used in solr join query to specify score local param. Possible values are: none|avg|max|total. Local param will not be included if value is blank
        /// </summary>
        public const string SolrJoinScoreLocalParameter = "SolrJoinScoreLocalParam";

        /// <summary>
        /// The sdu sso URL
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
        public const string SduSsoUrl = "SduSsoUrl";

        /// <summary>
        /// The text search auto complete API URL
        /// </summary>
        public const string TextSearchAutoCompleteApiUrl = "TextSearchAutoCompleteApiUrl";

        /// <summary>
        /// The special feature request URL
        /// </summary>
        public const string SpecialFeatureRequestUrl = "SpecialFeatureRequestUrl";

        /// <summary>
        /// The text search auto complete parameters
        /// </summary>
        public const string TextSearchAutoCompleteParams = "TextSearchAutoCompleteParams";

        /// <summary>
        /// The author search auto complete parameters
        /// </summary>
        public const string AuthorSearchAutoCompleteParams = "AuthorSearchAutoCompleteParams";

        /// <summary>
        /// The document open file cache path
        /// </summary>
        public const string DocumentOpenFileCachePath = "DocumentOpen_FileCachePath";

        /// <summary>
        /// The document open rechtspraak highlighting data log folder
        /// </summary>
        public const string DocumentOpenRechtspraakHighlightingDataLogFolder = "DocumentOpen_RechtspraakHighlightingDataLogFolder";

        /// <summary>
        /// The document open enable rechtspraak highlighting data logging
        /// </summary>
        public const string DocumentOpenEnableRechtspraakHighlightingDataLogging = "DocumentOpen_EnableRechtspraakHighlightingDataLogging";


        /// <summary>
        /// The access code template library catalog
        /// </summary>
        public const string AccessCodeTemplateLibraryCatalog = "AccessCodeTemplate_LibraryCatalog";

        /// <summary>
        /// The document URL template for library catalog
        /// </summary>
        public const string DocumentUrlTemplateLibraryCatalog = "DocumentUrlTemplate_LibraryCatalog";

        /// <summary>
        /// The content viewer service URL
        /// </summary>
        public const string ContentViewerServiceUrl = "ContentViewerServiceUrl";

        /// <summary>
        /// The jira API base URL
        /// </summary>
        public const string JiraApiBaseUrl = "JiraAPIBaseUrl";

        /// <summary>
        /// The jira API user name
        /// </summary>
        public const string JiraApiUserName = "JiraAPIUserName";

        /// <summary>
        /// The jira API password
        /// </summary>
        public const string JiraApiPassword = "JiraAPIPassword";

        /// <summary>
        /// The jira search base URL
        /// </summary>
        public const string JiraSearchBaseUrl = "JiraSearchBaseUrl";

        /// <summary>
        /// The microsoft teams URL for help center feedback
        /// </summary>
        public const string MicrosoftTeamsUrlForHelpCenterFeedback = "MicrosoftTeamsUrlForHelpCenterFeedback";

        /// <summary>
        /// The juridisch economisch lexicon API URL
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Juridisch")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Economisch")]
        public const string JuridischEconomischLexiconApiUrl = "JuridischEconomischLexiconApiUrl";

        /// <summary>
        /// The library book mismatch report cc email addresses
        /// </summary>
        public const string LibraryBookMismatchReportCcEmailAddresses = "LibraryBookMismatchReport_CcEmailAddresses";

        /// <summary>
        /// The decaf request URL
        /// </summary>
        public const string DecafRequestUrl = "DecafRequestUrl";

        /// <summary>
        /// The in view request URL
        /// </summary>
        public const string InViewRequestUrl = "InViewRequestUrl";

        /// <summary>
        /// The library book price update API URL
        /// </summary>
        public const string LibraryBookPriceUpdateApiUrl = "LibraryBookPriceUpdateApiUrl";

        /// <summary>
        /// The scim token URL
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Scim")]
        public const string ScimTokenUrl = "SCIM_TokenUrl";

        /// <summary>
        /// The scim email URL
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Scim")]
        public const string ScimEmailUrl = "SCIM_EmailUrl";

        /// <summary>
        /// The scim client identifier
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Scim")]
        public const string ScimClientId = "SCIM_ClientId";

        /// <summary>
        /// The scim client secret
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Scim")]
        public const string ScimClientSecret = "SCIM_ClientSecret";

        /// <summary>
        /// The scim scope
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Scim")]
        public const string ScimScope = "SCIM_Scope";

        /// <summary>
        /// The source autocomplete parameters
        /// </summary>
        public const string SourceAutoCompleteParams = "SourceAutoCompleteParams";

        /// <summary>
        /// The solr cloud search core URL
        /// </summary>
        public const string SolrCloudSearchCoreUrl = "SolrCloudSearchCoreUrl";

        /// <summary>
        /// The solr cloud usage log core URL
        /// </summary>
        public const string SolrCloudUsageLogCoreUrl = "SolrCloudUsageLogCoreUrl";

        /// <summary>
        /// The solr cloud security log core URL
        /// </summary>
        public const string SolrCloudSecurityLogCoreUrl = "SolrCloudSecurityLogCoreUrl";

        /// <summary>
        /// The solr cloud awareness box core URL
        /// </summary>
        public const string SolrCloudAwarenessBoxCoreUrl = "SolrCloudAwarenessBoxCoreUrl";

        /// <summary>
        /// The solr cloud awareness box collection name
        /// </summary>
        public const string SolrCloudAwarenessBoxCollectionName = "SolrCloudAwarenessBoxCollectionName";

        /// <summary>
        /// Creates new relic api base url.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Api")]
        public const string NewRelicApiBaseUrl = "NewRelicApiBaseUrl";

        /// <summary>
        /// The graph query language endpoint
        /// </summary>
        public const string GraphQLEndpoint = "GraphQLEndpoint";

        /// <summary>
        /// Creates new relic account identifier.
        /// </summary>
        public const string NewRelicAccountId = "NewRelicAccountId";

        /// <summary>
        /// Creates new relic api user key.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Api")]
        public const string NewRelicApiUserKey = "NewRelicApiUserKey";

        /// <summary>
        /// The old navigator urls
        /// </summary>
        public const string OldNavigatorUrlCollection = "OldNavigatorUrlCollection";

        /// <summary>
        /// Creates new navigator url.
        /// </summary>
        public const string NewNavigatorUrl = "NewNavigatorUrl";

        /// <summary>
        /// The Sdu publisher ids (comma separated)
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
        public const string SduPublisherIds = "SDUPublisherIDs";

        /// <summary>
        /// The solr shards for alert process
        /// </summary>
        public const string SolrShardsForAlertProcess = "SolrShardsForAlertProcess";

        /// <summary>
        /// The logging index shards
        /// </summary>
        public const string LoggingIndexShards = "LoggingIndexShards";

        /// <summary>
        /// The temporary directory base path
        /// </summary>
        public const string TempDirectoryBasePath = "TempDirectoryBasePath";

        /// <summary>
        /// The intershop service URL
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
        public const string IntershopServiceUrl = "IntershopServiceUrl";

        /// <summary>
        /// The intershop order status service admin token
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
        public const string IntershopOrderStatusServiceAdminToken = "IntershopOrderStatusServiceAdminToken";

        /// <summary>
        /// The library bookshop SFTP URL
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sftp")]
        public const string LibraryBookshopSftpUrl = "LibraryBookshopSftpUrl";

        /// <summary>
        /// The library bookshop SFTP user name
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sftp")]
        public const string LibraryBookshopSftpUserName = "LibraryBookshopSftpUserName";

        /// <summary>
        /// The library bookshop SFTP password
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sftp")]
        public const string LibraryBookshopSftpPassword = "LibraryBookshopSftpPassword";

        /// <summary>
        /// The NPS SFTP URL
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sftp")]
        public const string NpsSftpUrl = "NPSSftpUrl";

        /// <summary>
        /// The NPS SFTP user name
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sftp")]
        public const string NpsSftpUserName = "NPSSftpUserName";

        /// <summary>
        /// The NPS SFTP password
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sftp")]
        public const string NpsSftpPassword = "NPSSftpPassword";

        /// <summary>
        /// The academic bookshop SFTP URL
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sftp")]
        public const string AcademicBookshopSftpUrl = "AcademicBookshopSftpUrl";

        /// <summary>
        /// The academic bookshop SFTP user name
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sftp")]
        public const string AcademicBookshopSftpUserName = "AcademicBookshopSftpUserName";

        /// <summary>
        /// The academic bookshop SFTP password
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sftp")]
        public const string AcademicBookshopSftpPassword = "AcademicBookshopSftpPassword";

        /// <summary>
        /// The library book price update service authorization token
        /// </summary>
        public const string LibraryBookPriceUpdateServiceAuthorizationToken = "LibraryBookPriceUpdateServiceAuthorizationToken";

        /// <summary>
        /// The own cloud web dav base path for batch job report
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
        public const string OwnCloudWebDavBasePathForBatchJobReport = "OwnCloudWebDAVBasePathForBatchJobReport";

        /// <summary>
        /// The own cloud web base URL for batch job report
        /// </summary>
        public const string OwnCloudWebBaseUrlForBatchJobReport = "OwnCloudWebBaseUrlForBatchJobReport";

        /// <summary>
        /// The own cloud user name for batch job report
        /// </summary>
        public const string OwnCloudUserNameForBatchJobReport = "OwnCloudUserNameForBatchJobReport";

        /// <summary>
        /// The own cloud password for batch job report
        /// </summary>
        public const string OwnCloudPasswordForBatchJobReport = "OwnCloudPasswordForBatchJobReport";

        /// <summary>
        /// The decaf token URL
        /// </summary>
        public const string DecafTokenUrl = "Decaf_TokenUrl";

        /// <summary>
        /// The decaf client identifier
        /// </summary>
        public const string DecafClientId = "Decaf_ClientId";

        /// <summary>
        /// The decaf client secret
        /// </summary>
        public const string DecafClientSecret = "Decaf_ClientSecret";

        /// <summary>
        /// The decaf scope
        /// </summary>
        public const string DecafScope = "Decaf_Scope";

        /// <summary>
        /// The own cloud path for file upload
        /// </summary>
        public const string OwnCloudPathForFileUpload = "OwnCloudPathForFileUpload";

        /// <summary>
        /// The own cloud user name for file upload
        /// </summary>
        public const string OwnCloudUserNameForFileUpload = "OwnCloudUserNameForFileUpload";

        /// <summary>
        /// The own cloud password for file upload
        /// </summary>
        public const string OwnCloudPasswordForFileUpload = "OwnCloudPasswordForFileUpload";

        /// <summary>
        /// The law search automatic complete parameters
        /// </summary>
        public const string LawSearchAutoCompleteParams = "LawSearchAutoCompleteParams";

        /// <summary>
        /// The old wolters kluwer platform URL collection
        /// </summary>
        public const string OldWoltersKluwerPlatformUrlCollection = "OldWoltersKluwerPlatformUrlCollection";

        /// <summary>
        /// Creates new inview url.
        /// </summary>
        public const string NewInViewUrl = "NewInViewUrl";

        /// <summary>
        /// The query assistant API URL
        /// </summary>
        public const string QueryAssistantApiUrl = "QueryAssistantApiUrl";

        /// <summary>
        /// The query assistant subscription key
        /// </summary>
        public const string QueryAssistantSubscriptionKey = "QueryAssistantSubscriptionKey";

        /// <summary>
        /// The query assistant user identifier
        /// </summary>
        public const string QueryAssistantUserId = "QueryAssistantUserId";

        /// <summary>
        /// The query assistant query regex
        /// </summary>
        public const string QueryAssistantQueryRegex = "QueryAssistantQueryRegex";

        /// <summary>
        /// The query assistant law area regex
        /// </summary>
        public const string QueryAssistantLawAreaRegex = "QueryAssistantLawAreaRegex";

        /// <summary>
        /// The apryse PDF net license
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Apryse")]
        public const string AprysePDFNetLicense = "AprysePDFNetLicense";

        /// <summary>
        /// The cleanup citation documents before hours
        /// </summary>
        public const string CleanupCitationDocumentsBeforeHours = "CleanupCitationDocumentsBeforeHours";

        /// <summary>
        /// The similar documents service URL
        /// </summary>
        public const string SimilarDocumentsServiceUrl = "SimilarDocumentsServiceUrl";

        #endregion
    }
}