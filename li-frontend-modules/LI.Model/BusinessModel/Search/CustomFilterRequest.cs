using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Custom filter request class
    /// </summary>
    public class CustomFilterRequest
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterRequest"/> class.
        /// </summary>
        public CustomFilterRequest()
        {
            TextFilterData = new List<TextFilter>();
            CustomFilterSiteMapping = new List<int>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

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
        /// Gets or sets the custom filter site mapping.
        /// </summary>
        /// <value>
        /// The custom filter site mapping.
        /// </value>
        public ICollection<int> CustomFilterSiteMapping { get; private set; }

        /// <summary>
        /// Gets or sets the group identifier.
        /// </summary>
        /// <value>
        /// The group identifier.
        /// </value>
        public int? GroupId { get; set; }

        /// <summary>
        /// Gets or sets the name of the group.
        /// </summary>
        /// <value>
        /// The name of the group.
        /// </value>
        public string GroupName { get; set; }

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
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the text filter data.
        /// </summary>
        /// <value>
        /// The text filter data.
        /// </value>
        public ICollection<TextFilter> TextFilterData { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is over write.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is over write; otherwise, <c>false</c>.
        /// </value>
        public bool IsOverwrite { get; set; }

        /// <summary>
        /// Gets or sets the profile data.
        /// </summary>
        /// <value>
        /// The profile data.
        /// </value>
        public string ProfileData { get; set; }

        #endregion
    }
}