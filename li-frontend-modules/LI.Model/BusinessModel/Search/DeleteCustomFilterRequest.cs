using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Delete custom filter request class
    /// </summary>
    public class DeleteCustomFilterRequest
    {
        /// <summary>
        /// Gets or sets the custom filter ids.
        /// </summary>
        /// <value>
        /// The custom filter ids.
        /// </value>
        public ICollection<int> CustomFilterIds { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }
        
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is send notification email to user.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is send notification email to user; otherwise, <c>false</c>.
        /// </value>
        public bool IsSendNotificationEmailToSharedUsers { get; set; }
    }
}