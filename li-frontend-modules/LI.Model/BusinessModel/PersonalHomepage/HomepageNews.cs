using System;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Homepage news class
    /// </summary>
    public class HomepageNews
    {
        /// <summary>
        /// Gets or sets the news identifier.
        /// </summary>
        /// <value>
        /// The news identifier.
        /// </value>
        public int NewsId { get; set; }

        /// <summary>
        /// Gets or sets the news title.
        /// </summary>
        /// <value>
        /// The news title.
        /// </value>
        public string NewsTitle { get; set; }

        /// <summary>
        /// Gets or sets the news description.
        /// </summary>
        /// <value>
        /// The news description.
        /// </value>
        public string NewsDescription { get; set; }

        /// <summary>
        /// Gets or sets the timestamp.
        /// </summary>
        /// <value>
        /// The timestamp.
        /// </value>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Gets or sets the category.
        /// </summary>
        /// <value>
        /// The category.
        /// </value>
        public string Category { get; set; }

    }
}
