using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel.Reports
{
    /// <summary>
    /// Bookshop transaction report response.
    /// </summary>
    public class BookshopTransactionReportResponse
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopTransactionReportResponse"/> class.
        /// </summary>
        public BookshopTransactionReportResponse()
        {
            BookshopTransactionDetails = new List<BookshopTransactionDetails>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the shop transaction details.
        /// </summary>
        /// <value>
        /// The shop transaction details.
        /// </value>
        public ICollection<BookshopTransactionDetails> BookshopTransactionDetails { get; private set; }

        /// <summary>
        /// Gets or sets the total rows.
        /// </summary>
        /// <value>
        /// The total rows.
        /// </value>
        public int TotalRows { get; set; }

        #endregion
    }
}