using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search.SourceSearch
{
    /// <summary>
    /// Source preview response class
    /// </summary>
    public class SourcePreviewResponse
    {
        /// <summary>
        /// Initializes a new instance of the SourcePreviewResponse class.
        /// </summary>
        public SourcePreviewResponse()
        {
            Snippets = new List<string>();
        }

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
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public string SourceId { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the publication start.
        /// </summary>
        /// <value>
        /// The publication start.
        /// </value>
        public string PublicationStart { get; set; }

        /// <summary>
        /// Gets or sets the publication end.
        /// </summary>
        /// <value>
        /// The publication end.
        /// </value>
        public string PublicationEnd { get; set; }

        /// <summary>
        /// Gets or sets the summary.
        /// </summary>
        /// <value>
        /// The summary.
        /// </value>
        public string Summary { get; set; }

        /// <summary>
        /// Gets or sets the formatted issue number.
        /// </summary>
        /// <value>
        /// The formatted issue number.
        /// </value>
        public string FormattedIssueNumber { get; set; }

        /// <summary>
        /// Gets or sets the formatted publication date.
        /// </summary>
        /// <value>
        /// The formatted publication date.
        /// </value>
        public string FormattedPublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        public ICollection<string> LawAreas { get; set; }

        /// <summary>
        /// Gets or sets the show all results link.
        /// </summary>
        /// <value>
        /// The show all results link.
        /// </value>
        public bool? ShowAllResultsLink { get; set; }

        /// <summary>
        /// Gets or sets the show alert link.
        /// </summary>
        /// <value>
        /// The show alert link.
        /// </value>
        public bool? ShowAlertLink { get; set; }

        /// <summary>
        /// Gets or sets the hierarchy breadcrumb.
        /// </summary>
        /// <value>
        /// The hierarchy breadcrumb.
        /// </value>
        public List<string> HierarchyBreadcrumb { get; set; }

        /// <summary>
        /// Gets or sets the related collections.
        /// </summary>
        /// <value>
        /// The related collections.
        /// </value>
        public ICollection<RelatedDossier> RelatedCollections { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this  fall back on or off.
        /// </summary>
        /// <value>
        /// true instance indicate fallback is on otherwise false
        /// </value>
        public bool IsFallbackOn { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is book.
        /// </summary>
        /// <value>
        /// true indicate source type fall in book category
        /// </value>
        public bool IsBook { get; set; }

        /// <summary>
        /// The isbn issn
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Issn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public string IsbnIssn  { get; set;}

        /// <summary>
        /// Gets or sets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        public IEnumerable<string> Authors { get; set; }

        /// <summary>
        /// Gets or sets the snippets.
        /// </summary>
        /// <value>
        /// The snippets.
        /// </value>
        public ICollection<string> Snippets { get; }

    }
}