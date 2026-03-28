namespace CustomerSegmentUpdaterTool.Logging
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
        public string CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName{ get; set; }
        
        /// <summary>
        /// Gets or sets the customer segment unit.
        /// </summary>
        /// <value>
        /// The customer segment unit.
        /// </value>
        public string CustomerSegmentUnit { get; set; }
        
        /// <summary>
        /// Gets or sets the name of the customer segment.
        /// </summary>
        /// <value>
        /// The name of the customer segment.
        /// </value>
        public string CustomerSegmentName { get; set; }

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
