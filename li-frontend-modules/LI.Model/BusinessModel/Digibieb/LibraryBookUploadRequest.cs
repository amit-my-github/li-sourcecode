using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Digibieb
{
    /// <summary>
    /// Library book upload request class
    /// </summary>
    public class LibraryBookUploadRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryBookUploadRequest"/> class.
        /// </summary>
        public LibraryBookUploadRequest()
        {
            Authors = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the UUID.
        /// </summary>
        /// <value>
        /// The UUID.
        /// </value>
        public string Uuid { get; set; }

        /// <summary>
        /// Gets or sets the publisher company identifier.
        /// </summary>
        /// <value>
        /// The publisher company identifier.
        /// </value>
        public int PublisherCompanyId { get; set; }

        /// <summary>
        /// Gets or sets the series number.
        /// </summary>
        /// <value>
        /// The series number.
        /// </value>
        public string SeriesNumber { get; set; }

        /// <summary>
        /// Gets or sets the title text of series.
        /// </summary>
        /// <value>
        /// The title text of series.
        /// </value>
        public string TitleTextOfSeries { get; set; }

        /// <summary>
        /// Gets or sets the title text of book.
        /// </summary>
        /// <value>
        /// The title text of book.
        /// </value>
        public string TitleTextOfBook { get; set; }

        /// <summary>
        /// Gets or sets the subtitle text of book.
        /// </summary>
        /// <value>
        /// The subtitle text of book.
        /// </value>
        public string SubtitleTextOfBook { get; set; }

        /// <summary>
        /// Gets or sets the edition number.
        /// </summary>
        /// <value>
        /// The edition number.
        /// </value>
        public string EditionNumber { get; set; }

        /// <summary>
        /// Gets or sets the summary.
        /// </summary>
        /// <value>
        /// The summary.
        /// </value>
        public string Summary { get; set; }

        /// <summary>
        /// Gets or sets the sku.
        /// </summary>
        /// <value>
        /// The sku.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sku")]
        public string Sku { get; set; }

        /// <summary>
        /// Gets or sets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public string Isbn { get; set; }

        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }

        /// <summary>
        /// Gets or sets the issue year.
        /// </summary>
        /// <value>
        /// The issue year.
        /// </value>
        public string IssueYear { get; set; }

        /// <summary>
        /// Gets or sets the publication date.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        public DateTime PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the city of publication.
        /// </summary>
        /// <value>
        /// The city of publication.
        /// </value>
        public string CityOfPublication { get; set; }

        /// <summary>
        /// Gets or sets the law area.
        /// </summary>
        /// <value>
        /// The law area.
        /// </value>
        public string LawArea { get; set; }

        /// <summary>
        /// Gets or sets the publishing status.
        /// </summary>
        /// <value>
        /// The publishing status.
        /// </value>
        public string PublishingStatus { get; set; }

        /// <summary>
        /// Gets or sets the pages.
        /// </summary>
        /// <value>
        /// The pages.
        /// </value>
        public int? Pages { get; set; }

        /// <summary>
        /// Gets or sets the price.
        /// </summary>
        /// <value>
        /// The price.
        /// </value>
        public decimal? Price { get; set; }

        /// <summary>
        /// Gets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        public ICollection<string> Authors { get; }

        /// <summary>
        /// Gets or sets the uploaded by user identifier.
        /// </summary>
        /// <value>
        /// The uploaded by user identifier.
        /// </value>
        public int UploadedByUserId { get; set; }

        /// <summary>
        /// Gets or sets the uploaded on date time.
        /// </summary>
        /// <value>
        /// The uploaded on date time.
        /// </value>
        public DateTime UploadedOnDateTime { get; set; }

        /// <summary>
        /// Gets or sets the name of the collection name.
        /// </summary>
        /// <value>
        /// The name of the collection name.
        /// </value>
        public string CollectionName { get; set; }

        #endregion
    }
}
