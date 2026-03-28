using LI.Web.Areas.Administrator.ViewModel.Content;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Document view model class
    /// </summary>
    public class DocumentViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the show message.
        /// </summary>
        /// <value>
        /// The show message.
        /// </value>
        public bool ShowMessage { get; set; }

        /// <summary>
        /// Gets or sets the redirect URL.
        /// </summary>
        /// <value>
        /// The redirect URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string RedirectUrl { get; set; }

        /// <summary>
        /// Gets or sets the content.
        /// </summary>
        /// <value>
        /// The content.
        /// </value>
        public string Content { get; set; }

        /// <summary>
        /// Gets or sets the tree source.
        /// </summary>
        /// <value>
        /// The tree source.
        /// </value>
        public string TreeSource { get; set; }

        /// <summary>
        /// Gets or sets the show local presentation.
        /// </summary>
        /// <value>
        /// The show local presentation.
        /// </value>
        public bool ShowLocalPresentation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show catalog presentation.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show catalog presentation otherwise <c>false</c>.
        /// </value>
        public bool ShowCatalogPresentation { get; set; }

        /// <summary>
        /// Gets or sets the star up script.
        /// </summary>
        /// <value>
        /// The star up script.
        /// </value>
        public string StartupScript { get; set; }

        /// <summary>
        /// Gets or sets the is law.
        /// </summary>
        /// <value>
        /// The is law.
        /// </value>
        public bool IsLaw { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the law document identifier.
        /// </summary>
        /// <value>
        /// The law document identifier.
        /// </value>
        public string LawDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the law identifier.
        /// </summary>
        /// <value>
        /// The law identifier.
        /// </value>
        public string LawId { get; set; }

        /// <summary>
        /// Gets or sets the name of the law.
        /// </summary>
        /// <value>
        /// The name of the law.
        /// </value>
        public string LawName { get; set; }

        /// <summary>
        /// Gets or sets the law name tool tip.
        /// </summary>
        /// <value>
        /// The law name tool tip.
        /// </value>
        public string LawNameToolTip { get; set; }

        /// <summary>
        /// Gets or sets the main date.
        /// </summary>
        /// <value>
        /// The main date.
        /// </value>
        public string MainDate { get; set; }

        /// <summary>
        /// Gets or sets the sub date.
        /// </summary>
        /// <value>
        /// The sub date.
        /// </value>
        public string SubDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to show law browser.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show law browser; otherwise, <c>false</c>.
        /// </value>
        public bool ShowLawBrowser { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the show cross reference link start milliseconds.
        /// </summary>
        /// <value>
        /// The show cross reference link start milliseconds.
        /// </value>
        public int ShowCrossRefLinkStartMilliseconds { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this annotation is enable.
        /// </summary>
        /// <value>
        /// <c>true</c> if annotation enable; otherwise, <c>false</c>.
        /// </value>
        public bool IsAnnotationEnable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is read view.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is read view; otherwise, <c>false</c>.
        /// </value>
        public bool IsReadView { get; set; }

        /// <summary>
        /// Gets or sets the browser information view model.
        /// </summary>
        /// <value>
        /// The browser information view model.
        /// </value>
        public BrowserInformationViewModel BrowserInformationViewModel { get; set; }

        /// <summary>
        /// Gets or sets the document catalog view model.
        /// </summary>
        /// <value>
        /// The document catalog view model.
        /// </value>
        public CatalogDocumentViewModel CatalogDocumentViewModel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether it should show internal content viewer or not.
        /// </summary>
        /// <value>
        /// True, if it shows internal content viewer; otherwise false.
        /// </value>
        public bool ShowInternalContentViewer { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show jurisprudence viewer.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show jurisprudence viewer; otherwise, <c>false</c>.
        /// </value>        
        public bool ShowJurisprudenceViewer { get; set; }

        /// <summary>
        /// Gets or sets the document title.
        /// </summary>
        /// <value>
        /// The document title.
        /// </value>
        public string DocumentTitle { get; set; }

        /// <summary>
        /// Gets or sets the internal content view model.
        /// </summary>
        /// <value>
        /// The internal content view model.
        /// </value>
        public InternalContentMetadataViewModel InternalContentViewModel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is advance mode.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is advance mode; otherwise, <c>false</c>.
        /// </value>
        public bool IsAdvanceMode { get; set; }

        /// <summary>
        /// Gets or sets the parallel precedents search session identifier.
        /// </summary>
        /// <value>
        /// The parallel precedents search session identifier.
        /// </value>
        public string ParallelPrecedentsSearchSessionId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is pb local presentation.
        /// </summary>
        /// <value>
        /// True, if it is pb local presentation; otherwise, false.
        /// </value>
        public bool IsPBLocalPresentation { get; set; }

        #endregion
    }
}