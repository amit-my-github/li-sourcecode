namespace LI.Web.Areas.Administrator.Models
{
    /// <summary>
    /// Company submenu data class
    /// </summary>
    public class CompanySubmenuData
    {
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is company detail page.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is company detail page; otherwise, <c>false</c>.
        /// </value>
        public bool IsCompanyDetailPage { get; set; }
    }
}