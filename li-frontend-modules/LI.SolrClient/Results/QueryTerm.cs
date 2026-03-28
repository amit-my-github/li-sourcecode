using System.Collections.Generic;

namespace LI.SolrClient.Results
{
    /// <summary>
    /// Query term class
    /// </summary>
    public class QueryTerm
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryTerm"/> class.
        /// </summary>
        public QueryTerm()
        {
            Concepts = new List<Concept>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the concepts.
        /// </summary>
        /// <value>
        /// The concepts.
        /// </value>
        public ICollection<Concept> Concepts { get; private set; }

        #endregion
    }
}
