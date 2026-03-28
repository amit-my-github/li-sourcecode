    using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Alert owner response class
    /// </summary>
    public class AlertOwnerResponse
    {
        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int  AlertId { get; set; }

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
        public Dictionary<int, string> Owners { get; set; }

        /// <summary>
        /// Gets or sets a true or false value indicating whether this instance has write access.
        /// </summary>
        /// <value>
        /// if this instance has write access <c>true</c>; otherwise, <c>false</c>.
        /// </value>
        public bool HasWriteAccess { get; set; }
    }
}