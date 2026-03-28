using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Library
{
    /// <summary>
    /// Library catalog save request class
    /// </summary>
    public class LibraryCatalogSaveRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCatalogSaveRequest"/> class.
        /// </summary>
        public LibraryCatalogSaveRequest()
        {
            Authors = new List<string>();
            Keywords = new List<string>();
            LibraryCatalogUrls = new List<LibraryCatalogUrl>();
            LawAreas = new List<string>();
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
        public long? Id { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier.
        /// </summary>
        /// <value>
        /// The unique identifier.
        /// </value>
        public string UniqueId { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the edition.
        /// </summary>
        /// <value>
        /// The edition.
        /// </value>
        public string Edition { get; set; }
        
        /// <summary>
        /// Gets or sets the publication date.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        public DateTime? PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public string Isbn { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the type of the document.
        /// </summary>
        /// <value>
        /// The type of the document.
        /// </value>
        public string DocumentType { get; set; }

        /// <summary>
        /// Gets or sets the summary.
        /// </summary>
        /// <value>
        /// The summary.
        /// </value>
        public string Summary { get; set; }

        /// <summary>
        /// Gets or sets the remark.
        /// </summary>
        /// <value>
        /// The remark.
        /// </value>
        public string Remark { get; set; }

        /// <summary>
        /// Gets or sets the cover image file.
        /// </summary>
        /// <value>
        /// The cover image file.
        /// </value>
        public string CoverImageFile { get; set; }

        /// <summary>
        /// Gets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        public ICollection<string> Authors { get; private set; }

        /// <summary>
        /// Gets or sets the action.
        /// </summary>
        /// <value>
        /// The action.
        /// </value>
        public string Action { get; set; }

        /// <summary>
        /// Gets or sets the action by user identifier.
        /// </summary>
        /// <value>
        /// The action by user identifier.
        /// </value>
        public int? ActionByUserId { get; set; }

        /// <summary>
        /// Gets or sets the name of the series.
        /// </summary>
        /// <value>
        /// The name of the series.
        /// </value>
        public string SeriesName { get; set; }

        /// <summary>
        /// Gets or sets the series number.
        /// </summary>
        /// <value>
        /// The series number.
        /// </value>
        public string SeriesNumber { get; set; }

        /// <summary>
        /// Gets or sets the publication number.
        /// </summary>
        /// <value>
        /// The publication number.
        /// </value>
        public string PublicationNumber { get; set; }

        /// <summary>
        /// Gets or sets the issue year.
        /// </summary>
        /// <value>
        /// The issue year.
        /// </value>
        public int? IssueYear { get; set; }

        /// <summary>
        /// Gets or sets the other publisher.
        /// </summary>
        /// <value>
        /// The other publisher.
        /// </value>
        public string OtherPublisher { get; set; }

        /// <summary>
        /// Gets or sets the place of publication.
        /// </summary>
        /// <value>
        /// The place of publication.
        /// </value>
        public string PlaceOfPublication { get; set; }

        /// <summary>
        /// Gets or sets the number of pages.
        /// </summary>
        /// <value>
        /// The number of pages.
        /// </value>
        public string NumberOfPages { get; set; }

        /// <summary>
        /// Gets or sets the language.
        /// </summary>
        /// <value>
        /// The language.
        /// </value>
        public string Language { get; set; }

        /// <summary>
        /// Gets or sets the annotation.
        /// </summary>
        /// <value>
        /// The annotation.
        /// </value>
        public string Annotation { get; set; }

        /// <summary>
        /// Gets the keywords.
        /// </summary>
        /// <value>
        /// The keywords.
        /// </value>
        public ICollection<string> Keywords { get; }

        /// <summary>
        /// Gets the library catalog urls.
        /// </summary>
        /// <value>
        /// The library catalog urls.
        /// </value>
        public ICollection<LibraryCatalogUrl> LibraryCatalogUrls { get; }

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        public ICollection<string> LawAreas { get; private set; }

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <value>
        /// The topics.
        /// </value>
        public ICollection<string> Topics { get; private set; }

        /// <summary>
        /// Gets or sets the bibis code.
        /// </summary>
        /// <value>
        /// The bibis code.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibis")]
        public string BibisCode { get; set; }

        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        /// <value>
        /// The name of the file.
        /// </value>
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets the file location.
        /// </summary>
        /// <value>
        /// The file location.
        /// </value>
        public string FileLocation { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the user email.
        /// </summary>
        /// <value>
        /// The user email.
        /// </value>
        public string UserEmail { get; set; }

        /// <summary>
        /// Gets or sets the book code.
        /// </summary>
        /// <value>
        /// The book code.
        /// </value>
        public string BookCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether document file uploaded.
        /// </summary>
        /// <value>
        ///   <c>true</c> if document file uploaded; otherwise, <c>false</c>.
        /// </value>
        public bool IsDocumentFileUploaded { get; set; }

        #endregion
    }
}
