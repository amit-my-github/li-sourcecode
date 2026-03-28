using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Delete user unique identifier view model class
    /// </summary>
    public class DeleteUserGuidViewModel
    {
        /// <summary>
        /// Gets or sets the selected users.
        /// </summary>
        /// <value>
        /// The selected users.
        /// </value>
        public Dictionary<int, string> SelectedUsers { get; set; }
    }
}