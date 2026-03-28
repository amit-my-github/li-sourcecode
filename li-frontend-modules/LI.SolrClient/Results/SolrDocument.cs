using System.Collections.Generic;

namespace LI.SolrClient.Results
{
    /// <summary>
    /// Solr document class
    /// </summary>
    public class SolrDocument
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrDocument"/> class.
        /// </summary>
        public SolrDocument()
        {
            Fields = new List<DocumentField>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the fields.
        /// </summary>
        /// <value>
        /// The fields.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public IList<DocumentField> Fields { get; set; }

        /// <summary>
        /// Gets or sets the boost.
        /// </summary>
        /// <value>
        /// The boost.
        /// </value>
        public double? Boost { get; set; }

        #endregion
    }
}
