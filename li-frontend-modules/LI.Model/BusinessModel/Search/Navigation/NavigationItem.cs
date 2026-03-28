using System.Runtime.Serialization;

namespace LI.Model.BusinessModel.Search.Navigation
{
    /// <summary>
    /// Navigation item class
    /// </summary>
    [DataContract]
    public class NavigationItem
    {
        /// <summary>
        /// Gets or sets the display text.
        /// </summary>
        /// <value>
        /// The display text.
        /// </value>
        [DataMember]
        public string DisplayText { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [DataMember]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        [DataMember]
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        public double SortingPriority { get; set; }
    }
}
