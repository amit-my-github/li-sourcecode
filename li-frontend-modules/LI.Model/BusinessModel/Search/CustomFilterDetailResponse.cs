using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Get custom filter response class
    /// </summary>
    public class CustomFilterDetailResponse
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterDetailResponse"/> class.
        /// </summary>
        public CustomFilterDetailResponse()
        {
            AccessibleSites = new Dictionary<int, string>();
            SelectedSites = new List<int>();
            Groups = new Dictionary<int, string>();
            CustomFilters = new Dictionary<int, string>();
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
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        public int SortingPriority { get; set; }

        /// <summary>
        /// Gets or sets the accessible sites.
        /// </summary>
        /// <value>
        /// The accessible sites.
        /// </value>
        public Dictionary<int, string> AccessibleSites { get; private set; }

        /// <summary>
        /// Gets or sets the selected sites.
        /// </summary>
        /// <value>
        /// The selected sites.
        /// </value>
        public List<int> SelectedSites { get; private set; }

        /// <summary>
        /// Gets or sets the groups.
        /// </summary>
        /// <value>
        /// The groups.
        /// </value>
        public Dictionary<int, string> Groups { get; private set; }

        /// <summary>
        /// Gets or sets the group identifier.
        /// </summary>
        /// <value>
        /// The group identifier.
        /// </value>
        public int? GroupId { get; set; }

        /// <summary>
        /// Gets or sets the group sorting priority.
        /// </summary>
        /// <value>
        /// The group sorting priority.
        /// </value>
        public int? GroupSortingPriority { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the custom filters.
        /// </summary>
        /// <value>
        /// The custom filters.
        /// </value>
        public Dictionary<int, string> CustomFilters { get; private set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        #endregion
    }
}