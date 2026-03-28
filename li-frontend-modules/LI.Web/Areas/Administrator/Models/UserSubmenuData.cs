namespace LI.Web.Areas.Administrator.Models
{
    /// <summary>
    /// User submenu data class
    /// </summary>
    public class UserSubmenuData
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is user detail page.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is user detail page; otherwise, <c>false</c>.
        /// </value>
        public bool IsUserDetailPage { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }
    }
}