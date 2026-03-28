namespace DocumentAnnotationXMLParserTool.Logging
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

        public int SourceId { get; set; }

        public int UserId { get; set; } 

        public string AnnotationId { get; set; }

        #endregion
    }
}
