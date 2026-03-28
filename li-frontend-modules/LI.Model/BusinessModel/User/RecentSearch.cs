using System;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Recent search class.
    /// </summary>
    public class RecentSearch
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the search date.
        /// </summary>
        /// <value>
        /// The search date.
        /// </value>
        public DateTime? SearchDate { get; set; }
    }
}
