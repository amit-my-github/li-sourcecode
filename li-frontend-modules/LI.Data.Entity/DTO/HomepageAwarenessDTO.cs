using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Homepage awareness dto class.
    /// </summary>
    /// <seealso cref="HomepageAwareness" />
    [Serializable]
    public class HomepageAwarenessDTO : HomepageAwareness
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