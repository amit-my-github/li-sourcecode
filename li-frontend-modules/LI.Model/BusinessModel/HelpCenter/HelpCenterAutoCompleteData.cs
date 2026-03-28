namespace LI.Model.BusinessModel.HelpCenter
{
    /// <summary>
    /// Help center automatic complete data class
    /// </summary>
    public class HelpCenterAutoCompleteData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the name of the topic.
        /// </summary>
        /// <value>
        /// The name of the topic.
        /// </value>
        public string TopicName { get; set; }

        /// <summary>
        /// Gets or sets the topic identifier.
        /// </summary>
        /// <value>
        /// The topic identifier.
        /// </value>
        public long TopicId { get; set; }

        /// <summary>
        /// Gets or sets the name of the sub topic.
        /// </summary>
        /// <value>
        /// The name of the sub topic.
        /// </value>
        public string SubtopicName { get; set; }

        /// <summary>
        /// Gets or sets the sub topic identifier.
        /// </summary>
        /// <value>
        /// The sub topic identifier.
        /// </value>
        public long SubtopicId { get; set; }

        #endregion
    }
}
