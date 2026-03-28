namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Transaction information class
    /// </summary>
    public class TransactionInformation
    {
        #region Properties

        /// <summary>
        /// Gets or sets the type of the transaction.
        /// </summary>
        /// <value>
        /// The type of the transaction.
        /// </value>
        public string TransactionType { get; set; }

        /// <summary>
        /// Gets or sets the type of the parent transaction.
        /// </summary>
        /// <value>
        /// The type of the parent transaction.
        /// </value>
        public string ParentTransactionType { get; set; }

        /// <summary>
        /// Gets or sets the duration.
        /// </summary>
        /// <value>
        /// The duration.
        /// </value>
        public long Duration { get; set; }

        /// <summary>
        /// Gets or sets the level.
        /// </summary>
        /// <value>
        /// The level.
        /// </value>
        public int Level { get; set; }

        #endregion
    }
}
