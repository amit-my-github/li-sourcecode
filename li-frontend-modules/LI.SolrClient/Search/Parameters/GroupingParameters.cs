using LI.SolrClient.Query;
using System.Collections.Generic;

namespace LI.SolrClient.Search.Parameters
{
    /// <summary>
    /// Grouping parameters class
    /// </summary>
    public class GroupingParameters
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupingParameters"/> class.
        /// </summary>
        public GroupingParameters()
        {
            Format = GroupingFormat.Grouped;
        }

        #endregion

        #region Properties


        /// <summary>
        /// Group based on the unique values of a field. 
        /// The field must currently be single-valued and must be either indexed, or be another field type that has a value source and works in a function query - such as ExternalFileField.
        /// </summary>
        /// <value>
        /// The fields.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<string> Fields { get; set; }

        /// <summary>
        /// The number of results (documents) to return for each group. Defaults to 1.
        /// </summary>
        /// <value>
        /// The limit.
        /// </value>
        public int? Limit { get; set; }

        /// <summary>
        /// The offset into the document list of each group.
        /// </summary>
        /// <value>
        /// The offset.
        /// </value>
        public int? Offset { get; set; }

        /// <summary>
        /// How to sort documents within a single group. Defaults to the same value as the sort parameter.
        /// </summary>
        /// <value>
        /// The order by.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<SortOrder> OrderBy { get; set; }

        /// <summary>
        /// If true, the result of the first field grouping command is used as the main result list in the response, using group.format=simple
        /// default is false
        /// </summary>
        /// <value>
        /// The main.
        /// </value>
        public bool? Main { get; set; }

        /// <summary>
        /// Return a single group of documents that also match the given query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<ISolrQuery> Query { get; set; }

        /// <summary>
        /// Group based on the unique values of a function query.
        /// </summary>
        /// <value>
        /// The function.
        /// </value>
        public string Func { get; set; }

        /// <summary>
        /// Includes the number of groups that have matched the query. Default is false.
        /// </summary>
        /// <value>
        /// The ngroups.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ngroups")]
        public bool? Ngroups { get; set; }

        /// <summary>
        /// Controls the way the group is formatted in the output
        /// </summary>
        /// <value>
        /// The format.
        /// </value>
        public GroupingFormat Format { get; set; }

        /// <summary>
        /// If true, facet counts are based on the most relevant document of each group matching the query. Same applies for StatsComponent. Default is false.
        /// </summary>
        /// <value>
        /// The truncate.
        /// </value>
        public bool? Truncate { get; set; }

        /// <summary>
        /// If &gt; 0 enables grouping cache. Grouping is executed actual two searches. This option caches the second search. A value of 0 disables grouping caching. Default is 0.
        /// </summary>
        /// <value>
        /// The cache percent.
        /// </value>
        public int? CachePercent { get; set; }

        #endregion
    }
}
