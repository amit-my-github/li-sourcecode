using LI.Model.BusinessModel.Search.SourceSearch;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText
{
    /// <summary>
    /// Document highlighted annotation response class
    /// </summary>
    public class DocumentAnnotationHighlightedTextResponse
    {
        #region Constructor and finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentAnnotationHighlightedTextResponse"/> class.
        /// </summary>
        public DocumentAnnotationHighlightedTextResponse()
        {
            AnnotationHighlightedTexts = new List<DocumentAnnotationHighlightedTextDetail>();
            Breadcrumb = new List<SourceBreadcrumb>();
            Navigation = new List<NavigationItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the breadcrumb.
        /// </summary>
        /// <value>
        /// The breadcrumb.
        /// </value>
        public ICollection<SourceBreadcrumb> Breadcrumb { get; private set; }

        /// <summary>
        /// Gets or sets the navigation.
        /// </summary>
        /// <value>
        /// The navigation.
        /// </value>
        public ICollection<NavigationItem> Navigation { get; private set; }

        /// <summary>
        /// Gets the annotation highlighted texts.
        /// </summary>
        /// <value>
        /// The annotation highlighted texts.
        /// </value>
        public ICollection<DocumentAnnotationHighlightedTextDetail> AnnotationHighlightedTexts { get; private set; }

        #endregion
    }
}
