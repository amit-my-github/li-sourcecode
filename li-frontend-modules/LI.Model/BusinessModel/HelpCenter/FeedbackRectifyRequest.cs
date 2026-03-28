namespace LI.Model.BusinessModel.HelpCenter
{
    /// <summary>
    /// Feedback list request class
    /// </summary>
    public class FeedbackListRequest
    {
        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the feedback identifier.
        /// </summary>
        /// <value>
        /// The feedback identifier.
        /// </value>
        public long? FeedbackId { get; set; }
        
        /// <summary>
        /// Gets or sets the is happy.
        /// </summary>
        /// <value>
        /// The is happy.
        /// </value>
        public bool? IsHappy { get; set; }

        /// <summary>
        /// Gets or sets the sort order.
        /// </summary>
        /// <value>
        /// The sort order.
        /// </value>
        public string SortOrder { get; set; }
    }
}
