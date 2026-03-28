using LI.Web.ViewModel;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Save access right response view model class
    /// </summary>
    public class SaveAccessRightResponseViewModel
    {
        /// <summary>
        /// Gets or sets the user deviation access codes.
        /// </summary>
        /// <value>
        /// The user deviation access codes.
        /// </value>
        public ICollection<string> AccessCodes { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or Sets the error message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndErrorActionMessageViewModel { get; set; }

    }
}