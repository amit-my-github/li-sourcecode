namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// User sub menu view model class
    /// </summary>
    public class UserSubmenuViewModel{

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show import.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show import; otherwise, <c>false</c>.
        /// </value>
        public bool ShowImport { get; set; }
    }
}