using System.Collections.Generic;

namespace LI.LibraryCatalogImporter.Parser.Data
{
    /// <summary>
    /// Library Catalog Class.
    /// </summary>
    public class LibraryCatalog
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCatalog"/> class.
        /// </summary>
        public LibraryCatalog()
        {
            Keywords = new List<string>();
            Authors = new List<string>();
            Urls = new List<LibraryCatalogUrl>();
            BookLocations = new List<LibraryCatalogInformation>();
            LawAreas = new List<string>();
            Topics = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the bibis code.
        /// </summary>
        /// <value>
        /// The bibis code.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibiscode")]
        public string Bibiscode { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the document type and material code.
        /// </summary>
        /// <value>
        /// The document type and material code.
        /// </value>
        public string DocumentTypeAndMaterialCode { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the issue year.
        /// </summary>
        /// <value>
        /// The issue year.
        /// </value>
        public int? IssueYear { get; set; }

        /// <summary>
        /// Gets or sets the catalog number.
        /// </summary>
        /// <value>
        /// The catalog number.
        /// </value>
        public string CatalogNumber { get; set; }

        /// <summary>
        /// Gets or sets the material code.
        /// </summary>
        /// <value>
        /// The material code.
        /// </value>
        public string MaterialCode { get; set; }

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
        /// Gets or sets the alternative publisher.
        /// </summary>
        /// <value>
        /// The alternative publisher.
        /// </value>
        public string AlternativePublisher { get; set; }

        /// <summary>
        /// Gets or sets the law area.
        /// </summary>
        /// <value>
        /// The law area.
        /// </value>
        public string LawArea { get; set; }

        /// <summary>
        /// Gets or sets the topic.
        /// </summary>
        /// <value>
        /// The topic.
        /// </value>
        public string Topic { get; set; }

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
        /// Gets or sets the cover image file.
        /// </summary>
        /// <value>
        /// The cover image file.
        /// </value>
        public string CoverImageFile { get; set; }

        /// <summary>
        /// Gets or sets the language.
        /// </summary>
        /// <value>
        /// The language.
        /// </value>
        public string Language { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the URL title.
        /// </summary>
        /// <value>
        /// The URL title.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string UrlTitle { get; set; }

        /// <summary>
        /// Gets or sets the annotation.
        /// </summary>
        /// <value>
        /// The annotation.
        /// </value>
        public string Annotation { get; set; }

        /// <summary>
        /// Gets or sets the number of pages.
        /// </summary>
        /// <value>
        /// The number of pages.
        /// </value>
        public string NumberOfPages { get; set; }

        /// <summary>
        /// Gets or sets the place of publication.
        /// </summary>
        /// <value>
        /// The place of publication.
        /// </value>
        public string PlaceOfPublication { get; set; }

        /// <summary>
        /// Gets or sets the name of the series.
        /// </summary>
        /// <value>
        /// The name of the series.
        /// </value>
        public string SeriesTitle { get; set; }

        /// <summary>
        /// Gets or sets the series number.
        /// </summary>
        /// <value>
        /// The series number.
        /// </value>
        public string SeriesNumber { get; set; }

        /// <summary>
        /// Gets or sets the author.
        /// </summary>
        /// <value>
        /// The author.
        /// </value>
        public string Author { get; set; }

        /// <summary>
        /// Gets or sets the other author.
        /// </summary>
        /// <value>
        /// The other author.
        /// </value>
        public string OtherAuthor { get; set; }

        /// 
        /// <summary>
        /// Gets or sets the keyword.
        /// </summary>
        /// <value>
        /// The keyword.
        /// </value>
        public string Keyword { get; set; }

        /// <summary>
        /// Gets or sets the other keyword.
        /// </summary>
        /// <value>
        /// The other keyword.
        /// </value>
        public string OtherKeyword { get; set; }

        /// <summary>
        /// Gets or sets the book code.
        /// </summary>
        /// <value>
        /// The book code.
        /// </value>
        public string BookCode { get; set; }

        /// <summary>
        /// Gets or sets the place.
        /// </summary>
        /// <value>
        /// The place.
        /// </value>
        public string Place { get; set; }

        /// <summary>
        /// Gets or sets the location code.
        /// </summary>
        /// <value>
        /// The location code.
        /// </value>
        public string LocationCode { get; set; }

        /// <summary>
        /// Gets or sets the row identifier.
        /// </summary>
        /// <value>
        /// The row identifier.
        /// </value>
        public int RowId { get; set; }

        /// <summary>
        /// Gets or sets the name of the column.
        /// </summary>
        /// <value>
        /// The name of the column.
        /// </value>
        public string ColumnName { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        public ICollection<LibraryCatalogUrl> Urls { get; private set; }

        /// <summary>
        /// Gets the library catalog information.
        /// </summary>
        /// <value>
        /// The library catalog information.
        /// </value>
        public ICollection<LibraryCatalogInformation> BookLocations { get; private set; }

        /// <summary>
        /// Gets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        public ICollection<string> Authors { get; private set; }

        /// <summary>
        /// Gets the keywords.
        /// </summary>
        /// <value>
        /// The keywords.
        /// </value>
        public ICollection<string> Keywords { get; private set; }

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
        /// Gets or sets the document.
        /// </summary>
        /// <value>
        /// The document.
        /// </value>
        public string Document { get; set; }

        #endregion
    }
}
