namespace LI.Model.BusinessModel.HelpCenter
{
    /// <summary>
    /// Subtopics Request class.
    /// </summary>
    public class SubtopicsRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

        /// <summary>
        /// Gets or sets the topic identifier.
        /// </summary>
        /// <value>
        /// The topic identifier.
        /// </value>
        public long TopicId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show all.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show all; otherwise, <c>false</c>.
        /// </value>
        public bool ShowAll { get; set; }

        #endregion
    }
}
