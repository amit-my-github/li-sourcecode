using System.Collections.Generic;

namespace LI.SolrClient.Results
{
    /// <summary>
    /// Expanded result class
    /// </summary>
    public class ExpandedResult
    {
        #region Properties

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public IList<SolrDocument> Documents { get; set; }

        #endregion
    }
}
