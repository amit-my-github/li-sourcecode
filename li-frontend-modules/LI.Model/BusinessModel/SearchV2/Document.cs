using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Search;
using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.SearchV2
{
    /// <summary>
    /// Document class
    /// </summary>
    public class Document
    {

        #region  Constructor and Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="Document"/> class.
        /// </summary>
        public Document()
        {
            SpecialFeatureLinks = new List<SpecialFeatureLink>();
            SearchNumbers = new List<string>();
            Topics = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the type of the result document.
        /// </summary>
        /// <value>
        /// The type of the result document.
        /// </value>
        public string ResultDocumentType { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the display title.
        /// </summary>
        /// <value>
        /// The display title.
        /// </value>
        public string DisplayTitle { get; set; }

        /// <summary>
        /// Gets or sets the display subtitle.
        /// </summary>
        /// <value>
        /// The display subtitle.
        /// </value>
        public string DisplaySubtitle { get; set; }

        /// <summary>
        /// Gets or sets the summary.
        /// </summary>
        /// <value>
        /// The summary.
        /// </value>
        public string Summary { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the original URL.
        /// </summary>
        /// <value>
        /// The original URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string OriginalUrl { get; set; }

        /// <summary>
        /// Gets or sets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public ICollection<string> Sources { get; set; }

        /// <summary>
        /// Gets or sets the jurisdiction.
        /// </summary>
        /// <value>
        /// The jurisdiction.
        /// </value>
        public string Jurisdiction { get; set; }

        /// <summary>
        /// Gets or sets the type of the document.
        /// </summary>
        /// <value>
        /// The type of the document.
        /// </value>
        public string DocumentType { get; set; }

        /// <summary>
        /// Gets or sets the law area.
        /// </summary>
        /// <value>
        /// The law area.
        /// </value>
        public ICollection<string> LawArea { get; set; }

        /// <summary>
        /// Gets or sets the issuing institution.
        /// </summary>
        /// <value>
        /// The issuing institution.
        /// </value>
        public string IssuingInstitution { get; set; }

        /// <summary>
        /// Gets or sets the case number.
        /// </summary>
        /// <value>
        /// The case number.
        /// </value>
        public string CaseNumber { get; set; }

        /// <summary>
        /// Gets or sets the publication number.
        /// </summary>
        /// <value>
        /// The publication number.
        /// </value>
        public string PublicationNumber { get; set; }

        /// <summary>
        /// Gets or sets the issue number.
        /// </summary>
        /// <value>
        /// The issue number.
        /// </value>
        public string IssueNumber { get; set; }

        /// <summary>
        /// Gets or sets the formatted issue number.
        /// </summary>
        /// <value>
        /// The formatted issue number.
        /// </value>
        public string FormattedIssueNumber { get; set; }

        /// <summary>
        /// Gets or sets the numeric publication date.
        /// </summary>
        /// <value>
        /// The numeric publication date.
        /// </value>
        public int? NumericPublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the numeric enactment date.
        /// </summary>
        /// <value>
        /// The numeric enactment date.
        /// </value>
        public int? NumericEnactmentDate { get; set; }

        /// <summary>
        /// Gets or sets the date added.
        /// </summary>
        /// <value>
        /// The date added.
        /// </value>
        public int? NumericDateAdded { get; set; }

        /// <summary>
        /// Gets or sets the timestamp.
        /// </summary>
        /// <value>
        /// The timestamp.
        /// </value>
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// Gets or sets the group information.
        /// </summary>
        /// <value>
        /// The group information.
        /// </value>
        public GroupInformation GroupInformation { get; set; }

        /// <summary>
        /// Gets or sets the is preferred.
        /// </summary>
        /// <value>
        /// The is preferred.
        /// </value>
        public bool? IsPreferred { get; set; }

        /// <summary>
        /// Gets or sets the search number.
        /// </summary>
        /// <value>
        /// The search number.
        /// </value>
        public string SearchNumber { get; set; }

        /// <summary>
        /// Gets the search numbers.
        /// </summary>
        /// <value>
        /// The search numbers.
        /// </value>
        public ICollection<string> SearchNumbers { get; }

        /// <summary>
        /// Gets or sets the is case law status.
        /// </summary>
        /// <value>
        /// The is case law status.
        /// </value>
        public bool IsCaseLaw { get; set; }

        /// <summary>
        /// Gets or sets the dossier search information.
        /// </summary>
        /// <value>
        /// The dossier search information.
        /// </value>
        public DossierSearchInformation DossierSearchInformation { get; set; }

        /// <summary>
        /// Gets or sets the special feature links.
        /// </summary>
        /// <value>
        /// The special feature links.
        /// </value>
        public ICollection<SpecialFeatureLink> SpecialFeatureLinks { get; }

        /// <summary>
        /// Gets or sets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        public ICollection<string> Authors { get; set; }

        /// <summary>
        /// Gets or sets the book price.
        /// </summary>
        /// <value>
        /// The book price.
        /// </value>
        public float? BookPrice { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public string Isbn { get; set; }

        /// <summary>
        /// Gets or sets the access codes.
        /// </summary>
        /// <value>
        /// The access codes.
        /// </value>
        public ICollection<string> AccessCode { get; set; }


        /// <summary>
        /// Gets or sets the cover image document identifier.
        /// </summary>
        /// <value>
        /// The cover image document identifier.
        /// </value>
        public string CoverImageDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the text query weight.
        /// </summary>
        /// <value>
        /// The text query weight.
        /// </value>
        public int TextQueryWeight { get; set; }

        /// <summary>
        /// Gets or sets the date boost weight.
        /// </summary>
        /// <value>
        /// The date boost weight.
        /// </value>
        public int DateBoostWeight { get; set; }

        /// <summary>
        /// Gets or sets the bibliometric boost weight.
        /// </summary>
        /// <value>
        /// The bibliometric boost weight.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibliometric")]
        public int BibliometricBoostWeight { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int? SourceId { get; set; }

        /// <summary>
        /// Gets or sets the display summary.
        /// </summary>
        /// <value>
        /// The display summary.
        /// </value>
        public string DisplaySummary { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this document has access.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this document has access; otherwise, <c>false</c>.
        /// </value>
        public bool HasAccess { get; set; }

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <value>
        /// The topics.
        /// </value>
        public ICollection<string> Topics { get; private set; }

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
