using System.Collections.Generic;

namespace LI.SolrClient.Results
{

    /// <summary>
    /// More like this match result class
    /// </summary>
    public class MoreLikeThisMatchResult
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MoreLikeThisMatchResult"/> class.
        /// </summary>
        public MoreLikeThisMatchResult()
        {
            Documents = new List<SolrDocument>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Total documents found
        /// </summary>
        /// <value>
        /// The number found.
        /// </value>
        public int NumberFound { get; set; }

        /// <summary>
        /// Gets or sets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        public IList<SolrDocument> Documents { get; private set; }

        #endregion
    }
}
