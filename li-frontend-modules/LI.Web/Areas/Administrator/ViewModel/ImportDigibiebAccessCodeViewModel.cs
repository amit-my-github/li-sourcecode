using LI.Web.ViewModel;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Import digibieb access code view model class
    /// </summary>
    public class ImportDigibiebAccessCodeViewModel
    {
        #region Properties


        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or Sets the error message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndErrorActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the success.
        /// </summary>
        /// <value>
        /// The success.
        /// </value>
        public bool Success { get; set; }

        
        #endregion
    }
}