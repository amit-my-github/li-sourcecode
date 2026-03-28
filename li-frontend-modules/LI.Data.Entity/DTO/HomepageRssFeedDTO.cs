using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Homepage RSS feed dto class
    /// </summary>
    /// <seealso cref="HomepageRssFeed" />
    [Serializable]
    public class HomepageRssFeedDTO : HomepageRssFeed
    {
        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }
    }
}
