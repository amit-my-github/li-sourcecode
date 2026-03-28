namespace LI.BusinessLayer.Document.Data
{
    /// <summary>
    /// Record response class
    /// </summary>
    public class RecordResponse
    {
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }
        
        /// <summary>
        /// Gets or sets the record.
        /// </summary>
        /// <value>
        /// The record.
        /// </value>
        public Record Record { get; set; }

    }
}
