using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.ModelBinder;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Model
{
    /// <summary>
    /// Document request class
    /// </summary>
    [ModelBinder(typeof(AliasModelBinder))]
    public class DocumentRequest
    {
        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        [BindAlias("docId")]
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the open from.
        /// </summary>
        /// <value>
        /// The open from.
        /// </value>
        [BindAlias("srcfrm")]
        public string OpenFrom { get; set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int? AlertId { get; set; }

        /// <summary>
        /// Gets or sets the highlight.
        /// </summary>
        /// <value>
        /// The highlight.
        /// </value>
        [BindAlias("hl")]
        public string Highlight { get; set; }

        /// <summary>
        /// Gets or sets is call from PHP.
        /// </summary>
        /// <value>
        /// Is call from PHP.
        /// </value>
        public string IsFromPhp { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        [BindAlias("source")]
        public ICollection<string> Sources { get; set; }

        /// <summary>
        /// Gets or sets is tree call.
        /// </summary>
        /// <value>
        /// Is tree call.
        /// </value>
        [BindAlias("tree")]
        public string IsTreeCall { get; set; }

        /// <summary>
        /// Gets or sets the fragment.
        /// </summary>
        /// <value>
        /// The fragment.
        /// </value>
        public string Fragment { get; set; }

        /// <summary>
        /// Gets or sets the enable fallback.
        /// </summary>
        /// <value>
        /// The enable fallback.
        /// </value>
        [BindAlias("fb")]
        public string EnableFallback { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        [BindAlias("stext")]
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the tree source.
        /// </summary>
        /// <value>
        /// The tree source.
        /// </value>
        public string TreeSource { get; set; }

        /// <summary>
        /// Gets or sets the sub site code.
        /// </summary>
        /// <value>
        /// The sub site code.
        /// </value>
        [BindAlias("scode")]
        public string SubSiteCode { get; set; }

        /// <summary>
        /// Gets or sets is boolean wildcard search.
        /// </summary>
        /// <value>
        /// Is boolean wildcard search.
        /// </value>
        [BindAlias("bws")]
        public string IsBooleanWildcardSearch { get; set; }

        /// <summary>
        /// Gets or sets the authentication status.
        /// </summary>
        /// <value>
        /// The authentication status.
        /// </value>
        [BindAlias("authStatus")]
        public string AuthenticationStatus { get; set; }

        /// <summary>
        /// Gets or sets the index of the document.
        /// </summary>
        /// <value>
        /// The index of the document.
        /// </value>
        [BindAlias("docIndex")]
        public int? DocumentIndex { get; set; }

        /// <summary>
        /// Gets or sets the is from awareness.
        /// </summary>
        /// <value>
        /// The is from awareness.
        /// </value>
        [BindAlias("fromAwareness")]
        public bool? IsFromAwareness { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is browse mode.
        /// </summary>
        /// <value>
        /// true indicate browse mode otherwise false
        /// </value>
        [BindAlias("bm")]
        public bool? IsBrowseMode { get; set; }

        /// <summary>
        /// Gets or sets the without fallback.
        /// </summary>
        /// <value>
        /// The without fallback.
        /// </value>
        [BindAlias("wf")]
        public bool? WithoutFallback { get; set; }

        /// <summary>
        /// Gets or sets the automatic log on token.
        /// </summary>
        /// <value>
        /// The automatic log on token.
        /// </value>
        [BindAlias("alt")]
        public string AutoLogOnToken { get; set; }

        /// <summary>
        /// Gets or sets the is digibieb.
        /// </summary>
        /// <value>
        /// The is digibieb.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        public string IsDigibieb { get; set; }

        /// <summary>
        /// Gets or sets the name of the application.
        /// </summary>
        /// <value>
        /// The name of the application.
        /// </value>
        [BindAlias("app")]
        public string ApplicationName { get; set; }

        /// <summary>
        /// Gets or sets the URL check sum.
        /// </summary>
        /// <value>
        /// The URL check sum.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [BindAlias("ucs")]
        public string UrlChecksum { get; set; }

        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        /// <value>
        /// The page number.
        /// </value>
        [BindAlias("pn")]
        public int PageNumber { get; set; }

        /// <summary>
        /// Gets or sets the request identifier.
        /// </summary>
        /// <value>
        /// The request identifier.
        /// </value>
        [BindAlias("rid")]
        public string RequestId { get; set; }

        /// <summary>
        /// Gets or sets the prevent catalog.
        /// </summary>
        /// <value>
        /// The prevent catalog.
        /// </value>
        public bool PreventCatalog { get; set; }

        /// <summary>
        /// Gets or sets the result clicked.
        /// </summary>
        /// <value>
        /// The result clicked.
        /// </value>
        public string ResultClicked { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether from public page.
        /// </summary>
        /// <value>
        ///   true, if from public page otherwise,false.
        /// </value>
        public bool FromPublicPage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether from catalog admin page.
        /// </summary>
        /// <value>
        ///   true, if from catalog admin page otherwise return, false.
        /// </value>
        public bool FromCatalogAdminPage { get; set; }

        /// <summary>
        /// Gets or sets the sso email.
        /// </summary>
        /// <value>
        /// The sso email.
        /// </value>
        public string SsoEmail { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether clear cache.
        /// </summary>
        /// <value>
        ///   <c>true</c> if clear cache; otherwise, <c>false</c>.
        /// </value>
        public bool ClearCache { get; set; }

        /// <summary>
        /// Gets or sets the wolters kluwer tracker.
        /// </summary>
        /// <value>
        /// The wolters kluwer tracker.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
        [BindAlias("wktk")]
        public string WoltersKluwerTracker { get; set; }

        /// <summary>
        /// Gets or sets the sso email.
        /// </summary>
        /// <value>
        /// The sso email.
        /// </value>
        [BindAlias("sso")]
        public string SsoCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether it would prevent viewer from opening or not.
        /// </summary>
        /// <value>
        /// True, if it prevents; otherwise false.
        /// </value>
        public bool PreventViewer { get; set; }

        /// <summary>
        /// Gets or sets the special feature.
        /// </summary>
        /// <value>
        /// The special feature.
        /// </value>
        [BindAlias("sf")]
        public string SpecialFeature { get; set; }

        /// <summary>
        /// Gets or sets the annotation identifier.
        /// </summary>
        /// <value>
        /// The annotation identifier.
        /// </value>
        [BindAlias("aid")]
        public string AnnotationId { get; set; }

        /// <summary>
        /// Gets or sets the is advance mode.
        /// </summary>
        /// <value>
        /// The is advance mode.
        /// </value>
        [BindAlias("pp.advance")]
        public bool? IsAdvanceMode { get; set; }

        /// <summary>
        /// Gets or sets the parallel precedents search session identifier.
        /// </summary>
        /// <value>
        /// The parallel precedents search session identifier.
        /// </value>
        [BindAlias("pp.ssid")]
        public string ParallelPrecedentsSearchSessionId { get; set; }
    }
}