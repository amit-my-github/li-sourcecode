using System;

namespace LI.Model.BusinessModel.Content
{
    /// <summary>
    /// News list item class 
    /// </summary>
    public class NewsListItem
    {

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the header.
        /// </summary>
        /// <value>
        /// The header.
        /// </value>
        public string Header { get; set; }

        /// <summary>
        /// Gets or sets the date added.
        /// </summary>
        /// <value>
        /// The date added.
        /// </value>
        public DateTime? DateAdded { get; set; }

        /// <summary>
        /// Gets or sets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public string CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enable.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is enable; otherwise, <c>false</c>.
        /// </value>
        public bool IsEnable { get; set; }

        /// <summary>
        /// Gets or sets the expiry days.
        /// </summary>
        /// <value>
        /// The expiry days.
        /// </value>
        public int? ExpiryDays { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is news expired.
        /// </summary>
        /// <value>
        /// Returns true if news is expired otherwise false.
        /// </value>
        public bool IsExpired { get; set; }

        /// <summary>
        /// Gets or sets the category.
        /// </summary>
        /// <value>
        /// The category.
        /// </value>
        public string Category { get; set; }

    }
}
