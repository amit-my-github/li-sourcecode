using LI.SolrClient.Query;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// 
    /// </summary>
    public class PublishedBookFilter
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublishedBookFilter"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="filter">The filter.</param>
        public PublishedBookFilter(string name, ISolrQuery filter)
        {
            Name = name;
            Filter = filter;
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


        #endregion
    }
}
