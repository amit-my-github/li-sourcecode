using LI.Web.ViewModel;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Search access code response view model class
    /// </summary>
    public class SearchAccessCodeResponseViewModel
    {
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the user access codes.
        /// </summary>
        /// <value>
        /// The user access codes.
        /// </value>
        public ICollection<UserLevelAccessCodeViewModel> UserAccessCodes { get; set; }

        /// <summary>
        /// Gets or Sets the error message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndErrorActionMessageViewModel { get; set; }
    }
}