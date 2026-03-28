namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Help center subtopic request view model.
    /// </summary>
    public class HelpCenterSubtopicRequestViewModel
    {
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
    }
}