namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Alert mapped class
    /// </summary>
    public class MappedAlert
    {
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
        /// Gets or sets a value indicating whether this instance has write access.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance has write access; otherwise, <c>false</c>.
        /// </value>
        public bool HasWriteAccess { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is selected.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is selected; otherwise, <c>false</c>.
        /// </value>
        public bool IsSelected { get; set; }
    }
}
