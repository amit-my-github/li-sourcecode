using System;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.Models.Library
{
    /// <summary>
    /// Book metadata response class
    /// </summary>
    public class BookMetadataResponse
    {
        #region Constructor and Finalizers
        
        /// <summary>
        /// Initializes a new instance of the <see cref="BookMetadataResponse"/> class.
        /// </summary>
        public BookMetadataResponse()
        {
            Authors = new List<string>();
            LawAreas = new List<string>();
            DocumentTypes = new List<string>();
            Keywords = new List<string>();
            Topics = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        public ICollection<string> Authors { get; }

        /// <summary>
        /// Gets or sets the name of the series.
        /// </summary>
        /// <value>
        /// The name of the series.
        /// </value>
        public string SeriesName { get; set; }

        /// <summary>
        /// Gets or sets the publication number.
        /// </summary>
        /// <value>
        /// The publication number.
        /// </value>
        public string PublicationNumber { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the edition.
        /// </summary>
        /// <value>
        /// The edition.
        /// </value>
        public string Edition { get; set; }

        /// <summary>
        /// Gets or sets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public string Isbn { get; set; }

        /// <summary>
        /// Gets or sets the publication date.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        public DateTime? PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the issue year.
        /// </summary>
        /// <value>
        /// The issue year.
        /// </value>
        public int? IssueYear { get; set; }

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        public ICollection<string> LawAreas { get; }

        /// <summary>
        /// Gets the document types.
        /// </summary>
        /// <value>
        /// The document types.
        /// </value>
        public ICollection<string> DocumentTypes { get; }

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <value>
        /// The topics.
        /// </value>
        public ICollection<string> Topics { get; }

        /// <summary>
        /// Gets the keywords.
        /// </summary>
        /// <value>
        /// The keywords.
        /// </value>
        public ICollection<string> Keywords { get; }

        /// <summary>
        /// Gets or sets the summary.
        /// </summary>
        /// <value>
        /// The summary.
        /// </value>
        public string Summary { get; set; }

        /// <summary>
        /// Gets or sets the library book cover image document identifier.
        /// </summary>
        /// <value>
        /// The library book cover image document identifier.
        /// </value>
        public string LibraryBookCoverImageDocumentId { get; set; }

        #endregion
    }
}