using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Help center topics dto class
    /// </summary>
    /// <seealso cref="HelpCenterTopic" />
    [Serializable]
    public class HelpCenterTopicsDTO : HelpCenterTopic
    {
        /// <summary>
        /// Gets or sets the subtopic count.
        /// </summary>
        /// <value>
        /// The subtopic count.
        /// </value>
        public long SubtopicCount { get; set; }
    }
}
