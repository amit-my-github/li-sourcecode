using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.AcademicBookshop
{
    /// <summary>
    /// Bookshop transaction report response class
    /// </summary>
    public class BookshopTransactionReportResponse : IScheduleCriteriaData
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopTransactionReportResponse"/> class.
        /// </summary>
        public BookshopTransactionReportResponse()
        {
            Statuses = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the book title.
        /// </summary>
        /// <value>
        /// The book title.
        /// </value>
        public string BookTitle { get; set; }

        /// <summary>
        /// Gets or sets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public string Isbn { get; set; }

        /// <summary>
        /// Gets or sets the transaction identifier.
        /// </summary>
        /// <value>
        /// The transaction identifier.
        /// </value>
        public string TransactionId { get; set; }

        /// <summary>
        /// Gets the statuses.
        /// </summary>
        /// <value>
        /// The statuses.
        /// </value>
        public ICollection<string> Statuses { get; private set; }

        #endregion
    }
}
