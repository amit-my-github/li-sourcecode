using LI.Web.ViewModel;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Save library credit response view model class
    /// </summary>
    public class SaveLibraryCreditResponseViewModel
    {
        #region Properties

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

        #endregion
    }
}