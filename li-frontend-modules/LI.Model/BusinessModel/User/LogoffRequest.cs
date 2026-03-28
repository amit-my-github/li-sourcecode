namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Logoff request class
    /// </summary>
    public class LogOffRequest
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the logoff mode.
        /// </summary>
        /// <value>
        /// The logoff mode.
        /// </value>
        public string LogOffMode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is originated from application.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is originated from application; otherwise, <c>false</c>.
        /// </value>
        public bool IsOriginatedFromApp { get; set; }
        
    }
}