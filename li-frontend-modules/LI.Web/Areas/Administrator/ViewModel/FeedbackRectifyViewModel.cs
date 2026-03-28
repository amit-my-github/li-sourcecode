namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Feedback list request view model class
    /// </summary>
    public class FeedbackListRequestViewModel
    {
        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

        /// <summary>
        /// Gets or sets the company.
        /// </summary>
        /// <value>
        /// The company.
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
        /// Gets or sets a value indicating whether feedback type is happy or unhappy.
        /// </summary>
        /// <value>
        ///   <c>true</c> if feedback type is happy; otherwise, <c>false</c>.
        /// </value>
        public bool? IsHappy { get; set; }

        /// <summary>Gets or sets a value indicating whether feedback is sort.</summary>
        /// <value>
        ///   <c>true</c> if sort; otherwise, <c>false</c>.</value>
        public string SortOrder { get; set; }

    }
}