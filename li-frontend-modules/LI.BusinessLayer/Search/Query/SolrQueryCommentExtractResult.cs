using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Query
{
    /// <summary>
    /// Solr query comment extract result class
    /// </summary>
    public class SolrQueryCommentExtractResult
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrQueryCommentExtractResult"/> class.
        /// </summary>
        public SolrQueryCommentExtractResult()
        {
            Comments = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        public string Query { get; set; }

        /// <summary>
        /// Gets the comments.
        /// </summary>
        /// <value>
        /// The comments.
        /// </value>
        public ICollection<string> Comments { get; private set; } 

        #endregion
    }
}
