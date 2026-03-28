using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Help center step dto class
    /// </summary>
    /// <seealso cref="HelpCenterStep" />
    [Serializable]
    public class HelpCenterStepDTO : HelpCenterStep
    {
        /// <summary>
        /// Gets or sets the topic title.
        /// </summary>
        /// <value>
        /// The topic title.
        /// </value>
        public string TopicTitle { get; set; }

        /// <summary>
        /// Gets or sets the subtopic title.
        /// </summary>
        /// <value>
        /// The subtopic title.
        /// </value>
        public string SubtopicTitle { get; set; }
    }
}
