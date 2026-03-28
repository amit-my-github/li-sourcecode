using System;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// New homepage suggestion class
    /// </summary>
    public class HomepageSuggestion
    {
        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the timestamp.
        /// </summary>
        /// <value>
        /// The timestamp.
        /// </value>
        public DateTime? Timestamp { get; set; }
    }
}
