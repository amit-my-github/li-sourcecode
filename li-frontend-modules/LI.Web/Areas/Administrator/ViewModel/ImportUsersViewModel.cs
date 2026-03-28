using LI.Web.ViewModel;
using System.Collections.Generic;
using System.Web;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Import users view model.
    /// </summary>
    public class ImportUsersViewModel
    {
        /// <summary>
        /// Gets or sets the user details.
        /// </summary>
        /// <value>
        /// The user details.
        /// </value>
        public List<ImportUserDetailsViewModel> UserDetails { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the upload file.
        /// </summary>
        /// <value>
        /// The upload file.
        /// </value>
        public HttpPostedFileBase File { get; set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the logged in user identifier.
        /// </summary>
        /// <value>
        /// The logged in user identifier.
        /// </value>
        public int? LoggedInUserId { get; set; }

        /// <summary>
        /// Gets or sets the import users status.
        /// </summary>
        /// <value>
        /// The import users status.
        /// </value>
        public string ImportUsersStatus { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show save button.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show save button; otherwise, <c>false</c>.
        /// </value>
        public bool IsShowSaveButton { get; set; }

    }
}