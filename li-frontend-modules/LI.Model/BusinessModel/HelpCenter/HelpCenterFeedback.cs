namespace LI.Model.BusinessModel.HelpCenter
{
    /// <summary>
    /// HelpCenter Feedback Class
    /// </summary>
    public class HelpCenterFeedback
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is happy.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is happy; otherwise, <c>false</c>.
        /// </value>
        public bool IsHappy { get; set; }
        
        /// <summary>
        /// Gets or sets the feedback text.
        /// </summary>
        /// <value>
        /// The feedback text.
        /// </value>
        public string FeedbackText { get; set; }

        /// <summary>
        /// Gets or sets the subtopic identifier.
        /// </summary>
        /// <value>
        /// The subtopic identifier.
        /// </value>
        public long SubtopicId { get; set; }
        
        #endregion
    }
}
