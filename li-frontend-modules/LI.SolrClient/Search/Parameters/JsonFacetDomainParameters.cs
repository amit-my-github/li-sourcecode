using System.Collections.Generic;

namespace LI.SolrClient.Search.Parameters
{
    /// <summary>
    /// Json facet domain parameters class
    /// </summary>
    public class JsonFacetDomainParameters
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JsonFacetDomainParameters"/> class.
        /// </summary>
        public JsonFacetDomainParameters()
        {
            ExcludedTags = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the excluded tags. Ref: https://lucene.apache.org/solr/guide/7_4/json-facet-api.html#filter-exclusions
        /// </summary>
        /// <value>
        /// The excluded tags.
        /// </value>
        public ICollection<string> ExcludedTags { get; private set; }

        #endregion
    }
}
