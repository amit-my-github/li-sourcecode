namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Homepage template view model class
    /// </summary>
    public class HomepageTemplateViewModel
    {

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is company admin.
        /// </summary>
        /// <value>
        /// is company admin.
        /// </value>
        public bool IsCompanyAdmin { get; set; }

        /// <summary>
        /// Gets or sets the company name.
        /// </summary>
        /// <value>
        /// The company name.
        /// </value>
        public string CompanyName { get; set; }
    }
}