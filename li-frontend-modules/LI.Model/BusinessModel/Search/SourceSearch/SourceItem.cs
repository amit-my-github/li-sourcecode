using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search.SourceSearch
{
    /// <summary>
    /// Source item class
    /// </summary>
    public class SourceItem
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceItem"/> class.
        /// </summary>
        public SourceItem()
        {
            SourceTypes = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the display code.
        /// </summary>
        /// <value>
        /// The display code.
        /// </value>
        public string DisplayCode { get; set; }

        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }

        /// <summary>
        /// Gets or sets the formatted issue number.
        /// </summary>
        /// <value>
        /// The formatted issue number.
        /// </value>
        public string FormattedIssueNumber { get; set; }

        /// <summary>
        /// Gets or sets the issue number.
        /// </summary>
        /// <value>
        /// The issue number.
        /// </value>
        public string IssueNumber { get; set; }

        /// <summary>
        /// Gets or sets the formatted publication date.
        /// </summary>
        /// <value>
        /// The formatted publication date.
        /// </value>
        public string FormattedPublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the publication date.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        public DateTime? PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the source types.
        /// </summary>
        /// <value>
        /// The source types.
        /// </value>
        public List<string> SourceTypes { get; private set; }

        /// <summary>
        /// Gets or sets the show document.
        /// </summary>
        /// <value>
        /// The show document.
        /// </value>
        public bool? ShowDocument { get; set; }

        /// <summary>
        /// Gets or sets the allow search.
        /// </summary>
        /// <value>
        /// The allow search.
        /// </value>
        public bool? AllowSearch { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the summary.
        /// </summary>
        /// <value>
        /// The summary.
        /// </value>
        public string Summary { get; set; }

        /// <summary>
        /// Gets or sets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        public IEnumerable<string> LawAreas { get; set; }

        /// <summary>
        /// Gets or sets the isbn issn.
        /// </summary>
        /// <value>
        /// The isbn issn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Issn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public string IsbnIssn { get; set; }

        /// <summary>
        /// Gets or sets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        public IEnumerable<string> Authors { get; set; }

        /// <summary>
        /// Gets or sets the type of the result document.
        /// </summary>
        /// <value>
        /// The type of the result document.
        /// </value>
        public string ResultDocumentType { get; set; }

        /// <summary>
        /// Gets or sets the permalink URL.
        /// </summary>
        /// <value>
        /// The permalink URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string PermalinkUrl { get; set; }

        /// <summary>
        /// Gets or sets the issue year.
        /// </summary>
        /// <value>
        /// The issue year.
        /// </value>
        public string IssueYear { get; set; }

        /// <summary>
        /// Gets or sets the type of the source.
        /// </summary>
        /// <value>
        /// The type of the source.
        /// </value>
        public string SourceType { get; set; }

        /// <summary>
        /// Gets or sets the publication year.
        /// </summary>
        /// <value>
        /// The type of the publication year.
        /// </value>
        public string PublicationYear { get; set; }

        /// <summary>
        /// Gets or sets the author text.
        /// </summary>
        /// <value>
        /// The author text.
        /// </value>
        public string AuthorText { get; set; }

        #endregion

    }
}
