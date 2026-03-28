using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;

namespace LI.Web.ViewModel.Document
{
    /// <summary>
    /// PDF content viewer model class
    /// </summary>
    public class PdfContentViewerModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PdfContentViewerModel"/> class.
        /// </summary>
        public PdfContentViewerModel()
        {
            HighlightTerms = new List<string>();
            ScopedSearcherResult = new List<ScopedSearcherResult>();
            Bookmarks = new List<DocumentBookmarkViewModel>();
            DocumentChapterDetail = new List<DocumentChapterDetailViewModel>();
            UrlPrefixes = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        /// <value>
        /// The page number.
        /// </value>
        public int PageNumber { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the title text.
        /// </summary>
        /// <value>
        /// The title text.
        /// </value>
        public string TitleText { get; set; }

        /// <summary>
        /// Gets or sets the book status.
        /// </summary>
        /// <value>
        /// The book status.
        /// </value>
        public string BookStatus { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the highlight terms.
        /// </summary>
        /// <value>
        /// The highlight terms.
        /// </value>
        public ICollection<string> HighlightTerms { get; private set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the browser information view model.
        /// </summary>
        /// <value>
        /// The browser information view model.
        /// </value>
        public BrowserInformationViewModel BrowserInformationViewModel { get; set; }

        /// <summary>
        /// Gets or sets the show message.
        /// </summary>
        /// <value>
        /// The show message.
        /// </value>
        public bool ShowMessage { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the scoped searcher result.
        /// </summary>
        /// <value>
        /// The scoped searcher result.
        /// </value>
        public ICollection<ScopedSearcherResult> ScopedSearcherResult { get; private set; }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        /// <value>
        /// The password.
        /// </value>
        public string Password { get; set; }

        /// <summary>
        /// Gets the bookmarks.
        /// </summary>
        /// <value>
        /// The bookmarks.
        /// </value>
        public ICollection<DocumentBookmarkViewModel> Bookmarks { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether show bookmark pane.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show bookmark pane; otherwise, <c>false</c>.
        /// </value>
        public bool ShowBookmarkPane { get; set; }

        /// <summary>
        /// Gets the document chapter detail.
        /// </summary>
        /// <value>
        /// The document chapter detail.
        /// </value>
        public ICollection<DocumentChapterDetailViewModel> DocumentChapterDetail { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow user level access right.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is allow user level access right; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowUserLevelAccessRight { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether hide print option.
        /// </summary>
        /// <value>
        /// True, if hide print option; otherwise, false.
        /// </value>
        public bool HidePrintOption { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int? SourceId { get; set; }

        /// <summary>
        /// Gets or sets the URL parameters.
        /// </summary>
        /// <value>
        /// The URL parameters.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string UrlParameters { get; set; }

        /// <summary>
        /// Gets or sets the URL prefixes.
        /// </summary>
        /// <value>
        /// The URL prefixes.
        /// </value>
        public ICollection<string> UrlPrefixes { get; private set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        public string Authors { get; set; }

        /// <summary>
        /// Gets or sets the publication year.
        /// </summary>
        /// <value>
        /// The publication year.
        /// </value>
        public string PublicationYear { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether open annotation panel.
        /// </summary>
        /// <value>
        /// True, if open annotation panel; otherwise, false.
        /// </value>
        public bool OpenAnnotationPanel { get; set; }

        /// <summary>
        /// Gets or sets the annotation identifier.
        /// </summary>
        /// <value>
        /// The annotation identifier.
        /// </value>
        public string AnnotationId { get; set; }

        #endregion
    }
}