using LI.Web.ViewModel;

namespace LI.Web.Areas.Administrator.ViewModel.ContentApiAccess
{
    /// <summary>
    /// Save Content Api Access Rights Response ViewModel Class.
    /// </summary>
    public class SaveContentApiAccessRightsResponseViewModel
    {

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
    }
}