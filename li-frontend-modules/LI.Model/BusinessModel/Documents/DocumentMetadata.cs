using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Document metadata class
    /// </summary>
    public class DocumentMetadata
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentMetadata"/> class.
        /// </summary>
        public DocumentMetadata()
        {
            LawArea = new List<string>();
            Sources = new List<string>();
            Authors = new List<string>();
            DocumentTypes = new List<string>();
            SearchNumbers = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Unique identifier of document.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public string Id { get; set; }

        /// <summary>
        /// Permalink url of document.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the primary title.
        /// </summary>
        /// <value>
        /// The primary title.
        /// </value>
        public string PrimaryTitle { get; set; }

        /// <summary>
        /// Gets or sets the secondary title.
        /// </summary>
        /// <value>
        /// The secondary title.
        /// </value>
        public string SecondaryTitle { get; set; }

        /// <summary>
        /// Title of document.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string TitleText { get; set; }

        /// <summary>
        /// Summary of document.
        /// </summary>
        /// <value>
        /// The summary.
        /// </value>
        public string Summary { get; set; }

        /// <summary>
        /// Jurisdiction of document.
        /// </summary>
        /// <value>
        /// The jurisdiction.
        /// </value>
        public string Jurisdiction { get; set; }

        /// <summary>
        /// Document type of document.
        /// </summary>
        /// <value>
        /// The type of the document.
        /// </value>
        public ICollection<string> DocumentTypes { get; private set; }

        /// <summary>
        /// Law area of document.
        /// </summary>
        /// <value>
        /// The law area.
        /// </value>
        public ICollection<string> LawArea { get; private set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Source of document.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public ICollection<string> Sources { get; private set; }

        /// <summary>
        /// Issuing institution of document.
        /// </summary>
        /// <value>
        /// The issuing institution.
        /// </value>
        public string IssuingInstitution { get; set; }

        /// <summary>
        /// Publication number of document.
        /// </summary>
        /// <value>
        /// The publication number.
        /// </value>
        public string PublicationNumber { get; set; }

        /// <summary>
        /// Issue number of document.
        /// </summary>
        /// <value>
        /// The issue number.
        /// </value>
        public string IssueNumber { get; set; }

        /// <summary>
        /// Case number of document.
        /// </summary>
        /// <value>
        /// The case number.
        /// </value>
        public string CaseNumber { get; set; }

        /// <summary>
        /// Publication date of document. Format: yyyyMMdd.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        public int? PublicationDate { get; set; }

        /// <summary>
        /// Enactment date of document. Format: yyyyMMdd.
        /// </summary>
        /// <value>
        /// The enactment date.
        /// </value>
        public int? EnactmentDate { get; set; }

        /// <summary>
        /// Date when document added in LI. Format: yyyyMMdd.
        /// </summary>
        /// <value>
        /// The date added.
        /// </value>
        public int? DateAdded { get; set; }

        /// <summary>
        /// Gets or sets the date modification.
        /// </summary>
        /// <value>
        /// The date modification.
        /// </value>
        public DateTime? DateModification { get; set; }

        /// <summary>
        /// Gets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        public ICollection<string> Authors { get; private set; }

        /// <summary>
        /// Gets or sets the type of the source.
        /// </summary>
        /// <value>
        /// The type of the source.
        /// </value>
        public string SourceType { get; set; }

        /// <summary>
        /// Case number of document.
        /// </summary>
        /// <value>
        /// The case number.
        /// </value>
        public string Text { get; set; }

        /// <summary>
        /// Gets the search numbers.
        /// </summary>
        /// <value>
        /// The search numbers.
        /// </value>
        public ICollection<string> SearchNumbers { get; private set; }

        #endregion
    }
}
