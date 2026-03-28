using LI.SolrClient.Query;

namespace LI.BusinessLayer.Search.Navigation
{
    /// <summary>
    /// Publication year group class
    /// </summary>
    public class PublicationYearGroup
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicationYearGroup" /> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="filter">The filter.</param>
        /// <param name="sortingPriority">The sorting priority.</param>
        /// <param name="includeInFacet">if set to <c>true</c> include in facet.</param>
        public PublicationYearGroup(string name, ISolrQuery filter, int sortingPriority, bool includeInFacet)
        {
            Name = name;
            Filter = filter;
            SortingPriority = sortingPriority;
            IncludeInFacet = includeInFacet;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the filter.
        /// </summary>
        /// <value>
        /// The filter.
        /// </value>
        public ISolrQuery Filter { get; set; }

        /// <summary>
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        public int SortingPriority { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether include in facet.
        /// </summary>
        /// <value>
        ///   <c>true</c> if include in facet; otherwise, <c>false</c>.
        /// </value>
        public bool IncludeInFacet { get; set; }

        #endregion
    }
}
