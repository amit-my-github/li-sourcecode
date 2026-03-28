using LI.SolrClient.Query;
using System.Collections.Generic;

namespace LI.SolrClient.Search.Parameters
{
    /// <summary>
    /// Result expanding parameters class
    /// </summary>
    public class ResultExpandingParameters
    {
        #region Properties

        /// <summary>
        /// The number of rows to display in each group. Minimum value: 1, Default: 5
        /// </summary>
        /// <value>
        /// The rows.
        /// </value>
        public int? Rows { get; set; }

        /// <summary>
        /// Orders the documents within the expanded groups. Default: score desc 
        /// </summary>
        /// <value>
        /// The order by.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<SortOrder> OrderBy { get; set; }

        /// <summary>
        /// Overrides the main q parameter, determines which documents to include in the main group.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        public ISolrQuery Query { get; set; }

        /// <summary>
        /// Overrides main fq's, determines which documents to include in the main group.
        /// </summary>
        /// <value>
        /// The filter queries.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<ISolrQuery> FilterQueries { get; set; }

        #endregion
    }
}
