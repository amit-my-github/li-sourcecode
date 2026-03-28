using System;

namespace LI.SolrClient.Schema
{
    /// <summary>
    /// Solr field type class
    /// </summary>
    public class SolrFieldType
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrFieldType"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="solrType">Type of the solr.</param>
        /// <exception cref="ArgumentNullException">
        /// name
        /// or
        /// solrType
        /// </exception>
        public SolrFieldType(string name, string solrType)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentNullException(nameof(name));
            if (string.IsNullOrWhiteSpace(solrType))
                throw new ArgumentNullException(nameof(solrType));
            Name = name;
            SolrType = solrType;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; private set; }

        /// <summary>
        /// Gets the type of the solr.
        /// </summary>
        /// <value>
        /// The type of the solr.
        /// </value>
        public string SolrType { get; private set; }
        
        #endregion
    }
}
