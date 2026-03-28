using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// News dto class
    /// </summary>
    /// <seealso cref="News" />
    [Serializable]
    public class NewsDTO : News
    {
        /// <summary>
        /// Gets or sets the name of the created by user.
        /// </summary>
        /// <value>
        /// The name of the created by user.
        /// </value>
        public string CreatedByUserName { get; set; }
    }
}
