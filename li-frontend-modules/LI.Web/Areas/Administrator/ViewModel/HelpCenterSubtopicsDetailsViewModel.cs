namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// HelpCenter Subtopics details viewmodel class.
    /// </summary>
    public class HelpCenterSubtopicsDetailsViewModel
    {
        /// <summary>
        /// Gets or sets the topic identifier.
        /// </summary>
        /// <value>
        /// The topic identifier.
        /// </value>
        public long SubtopicId { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the steps count.
        /// </summary>
        /// <value>
        /// The steps count.
        /// </value>
        public int StepsCount { get; set; }

    }
}