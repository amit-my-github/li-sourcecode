using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Alert tag request class
    /// </summary>
    public class AlertTagRequest
    {

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the tags.
        /// </summary>
        /// <value>
        /// The tags.
        /// </value>
        public ICollection<string> Tags { get; set; }

        /// <summary>
        /// Gets or sets the selected tags item.
        /// </summary>
        /// <value>
        /// The selected tags item.
        /// </value>
        public ICollection<int> SelectedTags { get; set; }
    }
}