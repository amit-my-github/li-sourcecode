using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Digibieb book transaction history view model class
    /// </summary>
    public class DigibiebBookTransactionHistoryViewModel
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public DigibiebBookTransactionHistoryViewModel()
        {
            TransactionsHistories = new List<TransactionHistoryViewModel>();
        }

        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the transactions history.
        /// </summary>
        /// <value>
        /// The transactions history.
        /// </value>
        public ICollection<TransactionHistoryViewModel> TransactionsHistories { get; }

        /// <summary>
        /// Gets or sets the total count.
        /// </summary>
        /// <value>
        /// The total count.
        /// </value>
        public int TotalCount { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int? SourceId { get; set; }

        #endregion
    }
}