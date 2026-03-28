using LI.Model.BusinessModel.Documents;
using System;
using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    ///  Library catalog document viewModel
    /// </summary>
    public class LibraryCatalogDocumentViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCatalogDocumentViewModel"/> class.
        /// </summary>
        public LibraryCatalogDocumentViewModel()
        {
            Urls = new List<LibraryCatalogUrlInformation>();
            LibraryCatalogInformation= new List<LibraryCatalogDocumentInformation>();
            LawAreas = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the author.
        /// </summary>
        /// <value>
        /// The author.
        /// </value>
        public string Author { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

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
        /// Gets or sets the edition.
        /// </summary>
        /// <value>
        /// The edition.
        /// </value>
        public string Edition { get; set; }

        /// <summary>
        /// Gets or sets the topic.
        /// </summary>
        /// <value>
        /// The topic.
        /// </value>
        public string Topic { get; set; }

        /// <summary>
        /// Gets or sets the remark.
        /// </summary>
        /// <value>
        /// The remark.
        /// </value>
        public string Remark { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is uploaded.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is uploaded; otherwise, <c>false</c>.
        /// </value>
        public bool IsUploaded { get; set; }

        /// <summary>
        /// Gets or sets the cover image file.
        /// </summary>
        /// <value>
        /// The cover image file.
        /// </value>
        public string CoverImageFile { get; set; }

        /// <summary>
        /// Gets or sets the summary.
        /// </summary>
        /// <value>
        /// The summary.
        /// </value>
        public string Summary { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether document file uploaded.
        /// </summary>
        /// <value>
        ///   <c>true</c> if document file uploaded; otherwise, <c>false</c>.
        /// </value>
        public bool IsDocumentFileUploaded { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public string CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the type of the document.
        /// </summary>
        /// <value>
        /// The type of the document.
        /// </value>
        public string DocumentType { get; set; }

        /// <summary>
        /// Gets or sets the library catalog information.
        /// </summary>
        /// <value>
        /// The library catalog information.
        /// </value>
        public ICollection<LibraryCatalogDocumentInformation> LibraryCatalogInformation { get; private set; }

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
        /// Gets or sets the keyword.
        /// </summary>
        /// <value>
        /// The keyword.
        /// </value>
        public string Keyword { get; set; }

        /// <summary>
        /// Gets or sets the law area.
        /// </summary>
        /// <value>
        /// The law area.
        /// </value>
        public string LawArea { get; set; }

        /// <summary>
        /// Gets or sets the urls.
        /// </summary>
        /// <value>
        /// The urls.
        /// </value>
        public ICollection<LibraryCatalogUrlInformation> Urls { get; private set; }

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        public ICollection<string> LawAreas { get; private set; }

        #endregion
    }
}