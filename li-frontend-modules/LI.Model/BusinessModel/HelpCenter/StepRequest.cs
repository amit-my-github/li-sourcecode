namespace LI.Model.BusinessModel.HelpCenter
{
    /// <summary>
    /// Step request class
    /// </summary>
    public class StepRequest
    {
        /// <summary>
        /// Gets or sets the subtopic identifier.
        /// </summary>
        /// <value>
        /// The subtopic identifier.
        /// </value>
        public long SubtopicId { get; set; }

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show all.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show all; otherwise, <c>false</c>.
        /// </value>
        public bool ShowAll { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int? UserId { get; set; }
    }
}
