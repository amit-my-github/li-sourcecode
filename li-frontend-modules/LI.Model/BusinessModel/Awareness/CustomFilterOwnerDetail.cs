using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Custom filter owner detail
    /// </summary>
    public class CustomFilterOwnerDetail
    {
        /// <summary>
        /// Gets or sets the custom filter identifier.
        /// </summary>
        /// <value>
        /// The custom filter identifier.
        /// </value>
        public int CustomFilterId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the owners.
        /// </summary>
        /// <value>
        /// The owners.
        /// </value>
        public IDictionary<int, string> Owners { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has access.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance has access; otherwise, <c>false</c>.
        /// </value>
        public bool HasAccess { get; set; }
    }
}