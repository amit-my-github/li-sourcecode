using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Homepage custom filter item class
    /// </summary>
    public class HomepageCustomFilterItem
    {
        /// <summary>
        /// Gets or sets the homepage awareness identifier.
        /// </summary>
        /// <value>
        /// The homepage awareness identifier.
        /// </value>
        public int HomepageAwarenessId { get; set; }

        /// <summary>
        /// Gets or sets the awareness identifier.
        /// </summary>
        /// <value>
        /// The awareness identifier.
        /// </value>
        public int AwarenessId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the filter path.
        /// </summary>
        /// <value>
        /// The filter path.
        /// </value>
        public List<string> FilterPath { get; set; }

        /// <summary>
        /// Gets or sets the search query.
        /// </summary>
        /// <value>
        /// The search query.
        /// </value>
        public List<string> SearchQuery { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is preselection profile shared.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is preselection profile shared; otherwise, <c>false</c>.
        /// </value>
        public bool IsPreSelectionProfileShared { get; set; }

        /// <summary>
        /// Gets or sets the type of the sharing.
        /// </summary>
        /// <value>
        /// The type of the sharing.
        /// </value>
        public string SharingType { get; set; }

        /// <summary>
        /// Gets or sets the custom filter user identifier.
        /// </summary>
        /// <value>
        /// The custom filter user identifier.
        /// </value>
        public int CustomFilterUserId { get; set; }

        /// <summary>
        /// Gets or sets the name of the owner.
        /// </summary>
        /// <value>
        /// The name of the owner.
        /// </value>
        public string OwnerName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is pinned.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is pinned; otherwise, <c>false</c>.
        /// </value>
        public bool IsPinned { get; set; }

        /// <summary>
        /// Gets or sets the Modified date.
        /// </summary>
        /// <value>
        /// The Modified date.
        /// </value>
        public DateTime? ModifiedDate { get; set; }

        /// <summary>
        /// Gets or sets the is deleted.
        /// </summary>
        /// <value>
        /// The is deleted.
        /// </value>
        public bool? IsDeleted { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public string Description { get; set; }
    }
}
