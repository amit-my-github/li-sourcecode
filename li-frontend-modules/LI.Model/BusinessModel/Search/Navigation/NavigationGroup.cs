using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.Model.BusinessModel.Search.Navigation
{
    /// <summary>
    /// Navigation group class
    /// </summary>
    [DataContract]
    public class NavigationGroup
    {
        /// <summary>
        /// Gets or sets the type of the group.
        /// </summary>
        /// <value>
        /// The type of the group.
        /// </value>
        [DataMember]
        public string Field { get; set; }

        /// <summary>
        /// Gets or sets the display text.
        /// </summary>
        /// <value>
        /// The display text.
        /// </value>
        [DataMember]
        public string DisplayText { get; set; }

        /// <summary>
        /// Gets or sets the navigation items.
        /// </summary>
        /// <value>
        /// The navigation items.
        /// </value>
        [DataMember]
        public ICollection<NavigationItem> NavigationItems { get; set; }

        /// <summary>
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        public double SortingPriority { get; set; }
    }
}
