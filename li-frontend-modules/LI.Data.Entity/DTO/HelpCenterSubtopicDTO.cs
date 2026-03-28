using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Help center subtopic dto class
    /// </summary>
    /// <seealso cref="HelpCenterSubtopic" />
    [Serializable]
    public class HelpCenterSubtopicDTO : HelpCenterSubtopic
    {
        /// <summary>
        /// Gets or sets the topic title.
        /// </summary>
        /// <value>
        /// The topic title.
        /// </value>
        public string TopicTitle { get; set; }

        /// <summary>
        /// Gets or sets the steps count.
        /// </summary>
        /// <value>
        /// The steps count.
        /// </value>
        public long StepsCount { get; set; }
    }
}
