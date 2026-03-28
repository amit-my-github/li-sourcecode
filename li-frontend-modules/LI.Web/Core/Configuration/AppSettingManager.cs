using LI.Configuration.Web;
using System;

namespace LI.Web.Core.Configuration
{
    /// <summary>
    /// Application setting manager class
    /// </summary>
    public static class AppSettingManager
    {
        #region Member variables

        private static IAppSettingManager _manager;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes the <see cref="AppSettingManager"/> class.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline")]
#pragma warning disable S3963 // "static" fields should be initialized inline
        static AppSettingManager()
#pragma warning restore S3963 // "static" fields should be initialized inline
        {
            LI.Configuration.Web.AppSettingManager.LogFilePath = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\Logs\ApplicationLog.txt";
            LI.Configuration.Web.AppSettingManager.AppSettingFilePath = AppDomain.CurrentDomain.BaseDirectory + @"Config\";
            _manager = new LI.Configuration.Web.AppSettingManager();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the service base address.
        /// </summary>
        /// <value>
        /// The service base address.
        /// </value>
        public static string ServiceBaseAddress
        {
            get { return GetKey("ServiceBaseAddress", string.Empty, true); }
        }

        /// <summary>
        /// Gets the service timeout.
        /// </summary>
        /// <value>
        /// The service timeout.
        /// </value>
        public static double ServiceTimeout
        {
            get { return GetKey<double>("ServiceTimeout", 300, true); }
        }

        /// <summary>
        /// Gets the sub site code for URL routing.
        /// </summary>
        /// <value>
        /// The sub site code for URL routing.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string SubSiteCodeForUrlRouting
        {
            get { return GetKey("SubSiteCodeForUrlRouting", string.Empty); }
        }

        /// <summary>
        /// Gets the website base address.
        /// </summary>
        /// <value>
        /// The website base address.
        /// </value>
        public static string WebsiteBaseAddress
        {
            get { return GetKey("WebsiteBaseAddress", string.Empty); }
        }

        /// <summary>
        /// Gets the session health check Url.
        /// </summary>
        /// <value>
        /// The session health check Url.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string SessionHealthCheckUrl
        {
            get { return GetKey("SessionHealthCheckUrl", string.Empty); }
        }

        /// <summary>
        /// Gets the ping federate URL for universities.
        /// </summary>
        /// <value>
        /// The ping federate URL for universities.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string PingFederateUrlForUniversities
        {
            get { return GetKey("PingFederateURLForUniversities", string.Empty); }
        }

        /// <summary>
        /// Gets the content version.
        /// </summary>
        /// <value>
        /// The content version.
        /// </value>
        public static string ContentVersion
        {
            get { return GetKey("ContentVersion", string.Empty); }
        }

        /// <summary>
        /// Gets the view log token.
        /// </summary>
        /// <value>
        /// The view log token.
        /// </value>
        public static string ViewLogToken
        {
            get { return GetKey("ViewLogToken", string.Empty); }
        }

        /// <summary>
        /// Gets the ping federate identity provider base Url.
        /// </summary>
        /// <value>
        /// The ping federate identity provider base Url.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string PingFederateIdPBaseUrl
        {
            get { return GetKey("PingFederateIdPBaseUrl", string.Empty); }
        }

        /// <summary>
        /// Gets the agent configuration file.
        /// </summary>
        /// <value>
        /// The agent configuration file.
        /// </value>
        public static string AgentConfigFile
        {
            get { return GetKey("AgentConfigFile", string.Empty); }
        }

        /// <summary>
        /// Gets the ping federate spurl.
        /// </summary>
        /// <value>
        /// The ping federate spurl.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Spurl")]
        public static string PingFederateSpurl
        {
            get { return GetKey("PingFederateSpUrl", string.Empty); }
        }

        /// <summary>
        /// Gets the in error resource.
        /// </summary>
        /// <value>
        /// The in error resource.
        /// </value>
        public static string InErrorResource
        {
            get { return GetKey("InErrorResource", string.Empty); }
        }

        /// <summary>
        /// Gets the Expiry Cache User Token
        /// </summary>
        /// <value>
        ///  The User Token
        /// </value>
        public static string ExpiryCacheToken
        {
            get { return GetKey("ExpiryCacheToken", string.Empty); }
        }

        /// <summary>
        /// Gets the social twitter post URL.
        /// </summary>
        /// <value>
        /// The social twitter post URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string SocialTwitterPostUrl
        {
            get { return GetKey("SocialTwitterPostURL", string.Empty); }
        }

        /// <summary>
        /// Gets the social facebook post URL.
        /// </summary>
        /// <value>
        /// The social facebook post URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string SocialFacebookPostUrl
        {
            get { return GetKey("SocialFacebookPostURL", string.Empty); }
        }

        /// <summary>
        /// Gets the social linkedin post URL.
        /// </summary>
        /// <value>
        /// The social linkedin post URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string SocialLinkedInPostUrl
        {
            get { return GetKey("SocialLinkedinPostURL", string.Empty); }
        }

        /// <summary>
        /// Gets a value indicating whether [highlight from email enabled].
        /// </summary>
        /// <value>
        /// <c>true</c> if [highlight from email enabled]; otherwise, <c>false</c>.
        /// </value>
        public static bool HighlightFromEmailEnabled
        {
            get { return GetKey("HighlightFromEmailEnabled", false); }
        }

        /// <summary>
        /// Gets the crab base URL.
        /// </summary>
        /// <value>
        /// The crab base URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string CrabBaseUrl
        {
            get { return GetKey("CrabBaseUrl", string.Empty); }
        }

        /// <summary>
        /// Gets the local presentation health check URL.
        /// </summary>
        /// <value>
        /// The local presentation health check URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string LocalPresentationHealthCheckUrl
        {
            get { return GetKey("LocalPresentationHealthCheckUrl", string.Empty); }
        }

        /// <summary>
        /// Gets the Upload file path.
        /// </summary>
        /// <value>
        /// The Upload file path.
        /// </value>
        public static string UploadPath
        {
            get { return GetKey("UploadPath", string.Empty); }
        }

        /// <summary>
        /// Gets the temporary library book content upload path.
        /// </summary>
        /// <value>
        /// The temporary library book content upload path.
        /// </value>
        public static string LibraryBookContentUploadPath
        {
            get { return GetKey("LibraryBookContentUploadPath", string.Empty); }
        }

        /// <summary>
        /// Gets a value indicating whether annotation enabled.
        /// </summary>
        /// <value>
        ///   <c>true</c> if annotation enabled; otherwise, <c>false</c>.
        /// </value>
        public static bool AnnotationEnabled
        {
            get { return GetKey("AnnotationEnabled", false); }

        }

        /// <summary>
        /// Gets the health check token.
        /// </summary>
        /// <value>
        /// The health check token.
        /// </value>
        public static string HealthCheckToken
        {
            get { return GetKey("HealthCheckToken", string.Empty); }
        }

        /// <summary>
        /// Gets the pdftron password.
        /// </summary>
        /// <value>
        /// The pdftron password.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pdftron")]
        public static string PdftronPassword => GetKey("PdftronPassword", string.Empty);

        /// <summary>
        /// Gets the try now link for word press new design.
        /// </summary>
        /// <value>
        /// The try now link for word press new design.
        /// </value>
        public static string TryNowLinkForWordPressNewDesign
        {
            get { return GetKey("TryNowLinkForWordPressNewDesign", string.Empty); }
        }

        /// <summary>
        /// Gets the word press new design no account.
        /// </summary>
        /// <value>
        /// The word press new design no account.
        /// </value>
        public static string WordPressNewDesignNoAccount
        {
            get { return GetKey("WordPressNewDesignNoAccount", string.Empty); }
        }

        /// <summary>
        /// Gets the organization information email address.
        /// </summary>
        /// <value>
        /// The organization information email address.
        /// </value>
        public static string OrganizationInfoEmailAddress
        {
            get { return GetKey("OrganizationInfoEmailAddress", string.Empty); }
        }

        /// <summary>
        /// Gets the catalog document types.
        /// </summary>
        /// <value>
        /// The catalog document types.
        /// </value>
        public static string CatalogDocumentTypes => GetKey("CatalogDocumentTypes", string.Empty);

        /// <summary>
        /// Gets the catalog material types.
        /// </summary>
        /// <value>
        /// The catalog material types.
        /// </value>
        public static string CatalogMaterialTypes => GetKey("CatalogMaterialTypes", string.Empty);

        /// <summary>
        /// Gets the library catalog material values to disable check in check out.
        /// </summary>
        /// <value>
        /// The library catalog material values to disable check in check out.
        /// </value>
        public static string LibraryCatalogMaterialValuesToDisableCheckInCheckout => GetKey("LibraryCatalogMaterialValuesToDisableCheckInCheckout", string.Empty);

        /// <summary>
        /// Gets the library catalog place values to disable check in check out.
        /// </summary>
        /// <value>
        /// The library catalog place values to disable check in check out.
        /// </value>
        public static string LibraryCatalogPlaceValuesToDisableCheckInCheckout => GetKey("LibraryCatalogPlaceValuesToDisableCheckInCheckout", string.Empty);

        /// <summary>
        /// Gets the library catalog cover image path.
        /// </summary>
        /// <value>
        /// The library catalog cover image path.
        /// </value>
        public static string LibraryCatalogCoverImagePath
        {
            get { return GetKey("LibraryCatalogCoverImagePath", string.Empty); }
        }

        /// <summary>
        /// Gets the NPS survey link.
        /// </summary>
        /// <value>
        /// Link to NPS Survey information/help.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NPS")]
        // ReSharper disable once InconsistentNaming
        public static string NPSSurveyLink
        {
            get { return GetKey("NPSSurveyLink", string.Empty); }
        }

        /// <summary>
        /// Gets a value indicating whether force HTTPS.
        /// </summary>
        /// <value>
        ///   <c>true</c> if force HTTPS; otherwise, <c>false</c>.
        /// </value>
        public static bool ForceHttps
        {
            get { return GetKey("ForceHttps", false); }
        }

        /// <summary>
        /// Gets the information panel values.
        /// </summary>
        /// <value>
        /// The information panel values.
        /// </value>
        public static string InfoPanelValues => GetKey("InfoPanelValues", string.Empty);

        /// <summary>
        /// Gets the word press base URL.
        /// </summary>
        /// <value>
        /// The word press base URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string WordPressBaseUrl => GetKey("WordPressBaseUrl", string.Empty);

        /// <summary>
        /// Gets a value indicating whether it enable wolters kluwer GTM or not.
        /// </summary>
        /// <value>
        /// <c>true</c> if it enables wolters kluwer GTM; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Gtm")]
        public static bool EnableWoltersKluwerGtm => GetKey("EnableWoltersKluwerGTM", false);

        /// <summary>
        /// Gets the public page video link.
        /// </summary>
        /// <value>
        /// The public page video link.
        /// </value>
        public static string PublicPageVideoLink => GetKey("PublicPageVideoLink", string.Empty);

        /// <summary>
        /// Gets the citation extraction crab URL.
        /// </summary>
        /// <value>
        /// The citation extraction crab URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string CitationExtractionCrabUrl
        {
            get { return GetKey("CitationExtractionCrabUrl", string.Empty); }
        }



        /// <summary>
        /// Gets the size of the citation extraction maximum file.
        /// </summary>
        /// <value>
        /// The size of the citation extraction maximum file.
        /// </value>
        public static int CitationExtractionMaximumFileSize => GetKey("CitationExtractionMaximumFileSize", 5);

        /// <summary>
        /// Gets the own cloud path for file upload.
        /// </summary>
        /// <value>
        /// The own cloud path for file upload.
        /// </value>
        public static string OwnCloudPathForFileUpload => GetKey("OwnCloudPathForFileUpload", string.Empty);

        /// <summary>
        /// Gets the own cloud user name for file upload.
        /// </summary>
        /// <value>
        /// The own cloud user name for file upload.
        /// </value>
        public static string OwnCloudUserNameForFileUpload => GetKey("OwnCloudUserNameForFileUpload", string.Empty);

        /// <summary>
        /// Gets the own cloud password for file upload.
        /// </summary>
        /// <value>
        /// The own cloud password for file upload.
        /// </value>
        public static string OwnCloudPasswordForFileUpload => GetKey("OwnCloudPasswordForFileUpload", string.Empty);

        /// <summary>
        /// Gets the law conversion table navigator link.
        /// </summary>
        /// <value>
        /// The law conversion table navigator link.
        /// </value>
        public static string LawConversionTableNavigatorLink => GetKey("LawConversionTableNavigatorLink", string.Empty);

        /// <summary>
        /// Gets the law conversion table InView link.
        /// </summary>
        /// <value>
        /// The law conversion table InView link.
        /// </value>
        public static string LawConversionTableInViewLink => GetKey("LawConversionTableInViewLink", string.Empty);

        #endregion

        #region Methods

        /// <summary>
        /// Sets the application setting manager.
        /// </summary>
        /// <param name="appManager">The application manager.</param>
        public static void SetAppSettingManager(IAppSettingManager appManager)
        {
            _manager = appManager;
        }

        /// <summary>
        /// Reloads this instance.
        /// </summary>
        public static void Reload()
        {
            _manager.ReloadConfig();
        }

        /// <summary>
        /// Gets the key.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="defaultValue">The default value.</param><returns>
        /// Returns T
        /// </returns>
        private static T GetKey<T>(string key, T defaultValue)
        {
            return _manager.GetKeyInternal(key, defaultValue);
        }

        /// <summary>
        /// Gets the key.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <param name="useDefaultOnError">if set to <c>true</c> [use default on error].</param><returns>
        /// Returns T
        /// </returns>
        private static T GetKey<T>(string key, T defaultValue, bool useDefaultOnError)
        {
            return _manager.GetKeyInternal(key, defaultValue, useDefaultOnError);
        }

        #endregion
    }
}