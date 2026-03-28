namespace LI.Model.BusinessModel.Library
{
    /// <summary>
    /// Library catalog export item class
    /// </summary>
    public class LibraryCatalogExportItem
    {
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
        public string Authors { get; set; }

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
        /// Gets or sets the publication date.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        public string PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the issue year.
        /// </summary>
        /// <value>
        /// The issue year.
        /// </value>
        public int? IssueYear { get; set; }

        /// <summary>
        /// Gets the document types.
        /// </summary>
        /// <value>
        /// The document types.
        /// </value>
        public string DocumentType { get; set; }

        /// <summary>
        /// Gets or sets the location.
        /// </summary>
        /// <value>
        /// The location.
        /// </value>
        public string Location { get; set; }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the checked out date.
        /// </summary>
        /// <value>
        /// The checked out date.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "OutDate")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "CheckOut")]
        public string CheckOutDate { get; set; }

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
        /// Gets or sets a value indicating whether this <see cref="LibraryCatalogExportItem"/> is depot.
        /// </summary>
        /// <value>
        /// If book available in warehouse then True; otherwise, False.
        /// </value>
        public bool Depot { get; set; }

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
        /// Gets or sets the other publisher.
        /// </summary>
        /// <value>
        /// The other publisher.
        /// </value>
        public string OtherPublisher { get; set; }

        /// <summary>
        /// Gets or sets the place code.
        /// </summary>
        /// <value>
        /// The place code.
        /// </value>
        public string PlaceCode { get; set; }

        #endregion
    }
}
