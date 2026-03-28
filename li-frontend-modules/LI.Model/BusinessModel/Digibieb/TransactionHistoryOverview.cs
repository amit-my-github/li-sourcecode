using System.Collections.Generic;

namespace LI.Model.BusinessModel.Digibieb
{
    /// <summary>
    /// Transaction history overview class
    /// </summary>
    public class TransactionHistoryOverview
    {
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public TransactionHistoryOverview()
        {
            TransactionHistories = new List<DigibiebBookTransactionHistory>();
        }

        /// <summary>
        /// Gets or sets the total count.
        /// </summary>
        /// <value>
        /// The total count.
        /// </value>
        public int TotalCount { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the transaction history.
        /// </summary>
        /// <value>
        /// The transaction history.
        /// </value>
        public ICollection<DigibiebBookTransactionHistory> TransactionHistories { get; }
    }
}
