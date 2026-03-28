using System.Collections.Generic;
using LI.SolrClient.Core.DataType;

namespace LI.SolrClient.Search.Facet
{
    /// <summary>
    /// Solr facet pivot class
    /// </summary>
    public class SolrFacetPivot : ISolrFacet
    {
        #region Properties

        /// <summary>
        /// A list of fields to pivot. Multiple values will create multiple sections in the response.
        /// </summary>
        /// <value>
        /// The fields.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<PivotFieldCollection> Fields { get; set; }

        /// <summary>
        /// The minimum number of documents that need to match for the result to show up in the results. Default value is 1
        /// </summary>
        /// <value>
        /// The minimum count.
        /// </value>
        public int? MinCount { get; set; }

        #endregion
    }
}
