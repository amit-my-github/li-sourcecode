namespace WoltersKluwerAccessRightValidator.Logging
{
    /// <summary>
    /// Log data class
    /// </summary>
    public class LogData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the customer identifier.
        /// </summary>
        /// <value>
        /// The customer identifier.
        /// </value>
        public string CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the other details.
        /// </summary>
        /// <value>
        /// The other details.
        /// </value>
        public string OtherDetails { get; set; }

        #endregion
    }
}
