using LI.Model.BusinessModel.SearchV2;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Source and catalog alert replay request class
    /// </summary>
    public class SourceAndCatalogAlertReplayRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceAndCatalogAlertReplayRequest"/> class.
        /// </summary>
        public SourceAndCatalogAlertReplayRequest()
        {
            Filters = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

        /// <summary>
        /// Gets or sets the rows.
        /// </summary>
        /// <value>
        /// The rows.
        /// </value>
        public int? Rows { get; set; }

        /// <summary>
        /// Gets or sets the sort by.
        /// </summary>
        /// <value>
        /// The sort by.
        /// </value>
        public string Sort { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        public ICollection<string> Filters { get; private set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the search option.
        /// </summary>
        /// <value>
        /// The search option.
        /// </value>
        public SearchOption SearchOption { get; set; }

        /// <summary>
        /// Gets or sets the alert search.
        /// </summary>
        /// <value>
        /// The alert search.
        /// </value>
        public AlertSearch AlertSearch { get; set; }

        /// <summary>
        /// Gets or sets the index of the search text.
        /// </summary>
        /// <value>
        /// The index of the search text.
        /// </value>
        public int? SearchTextIndex { get; set; }

        #endregion
    }
}
