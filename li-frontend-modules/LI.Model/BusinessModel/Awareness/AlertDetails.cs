using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Alert details class
    /// </summary>
    public class AlertDetails
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertDetails" /> class.
        /// </summary>
        public AlertDetails()
        {
            ExcludedFilterQueries = new List<string>();
            FilterQueriesItem = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the sort by.
        /// </summary>
        /// <value>
        /// The sort by.
        /// </value>
        public string SortBy { get; set; }

        /// <summary>
        /// Gets or sets the filter queries item.
        /// </summary>
        /// <value>
        /// The filter queries item.
        /// </value>
        public ICollection<string> FilterQueriesItem { get; private set; }

        /// <summary>
        /// Gets or sets the excluded filter queries.
        /// </summary>
        /// <value>
        /// The excluded filter queries.
        /// </value>
        public ICollection<string> ExcludedFilterQueries { get; private set; }

        /// <summary>
        /// Gets or sets the note.
        /// </summary>
        /// <value>
        /// The note.
        /// </value>
        public string Note { get; set; }

        #endregion
    }
}