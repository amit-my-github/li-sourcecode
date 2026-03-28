using System;

namespace LI.BusinessLayer.AcademicBookshop.Data
{
    /// <summary>
    /// Book metadata class
    /// </summary>
    public class BookMetadata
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
        /// Gets or sets the summary.
        /// </summary>
        /// <value>
        /// The summary.
        /// </value>
        public string Summary { get; set; }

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
        /// Gets or sets the date added.
        /// </summary>
        /// <value>
        /// The date added.
        /// </value>
        public DateTime? DateAdded { get; set; }

        /// <summary>
        /// Gets or sets the date publication.
        /// </summary>
        /// <value>
        /// The date publication.
        /// </value>
        public DateTime? DatePublication { get; set; }

        /// <summary>
        /// Gets or sets the external code.
        /// </summary>
        /// <value>
        /// The external code.
        /// </value>
        public string ExternalCode { get; set; }

        #endregion
    }
}