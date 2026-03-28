using System.Collections.Generic;
using LI.SolrClient.Search.Parameters;

namespace LI.SolrClient.Results
{
    /// <summary>
    /// Grouped result class
    /// </summary>
    public class GroupedResult
    {
        #region Properties

        /// <summary>
        /// Returns the number of unique matching documents that are grouped.
        /// </summary>
        /// <value>
        /// The matches.
        /// </value>
        public int Matches { get; set; }

        /// <summary>
        /// Grouped documents result when group.format=grouped
        /// </summary>
        /// <value>
        /// The groups.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<Group> Groups { get; set; }

        /// <summary>
        /// Flat documents result when group.format=simple
        /// </summary>
        /// <value>
        /// The flat result.
        /// </value>
        public Group FlatResult { get; set; }

        /// <summary>
        /// Number of groups that have matched the query.
        /// Only available if <see cref="GroupingParameters.Ngroups" /> is true
        /// </summary>
        /// <value>
        /// The ngroups.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ngroups")]
        public int? Ngroups { get; set; }

        #endregion
    }
}
