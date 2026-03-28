using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Homepage custom link dto class
    /// </summary>
    /// <seealso cref="HomepageCustomLink" />
    [Serializable]
    public class HomepageCustomLinkDTO : HomepageCustomLink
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
