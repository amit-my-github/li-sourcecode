namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Security role class
    /// </summary>
    public class SecurityRole
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// Security Role Name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        /// <value>
        /// Security Role Code.
        /// </value>
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// Security Role Description.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is assigned.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is assigned; otherwise, <c>false</c>.
        /// </value>
        public bool IsAssigned { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enable.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is enable; otherwise, <c>false</c>.
        /// </value>
        public bool IsEnable { get; set; }
    }
}
