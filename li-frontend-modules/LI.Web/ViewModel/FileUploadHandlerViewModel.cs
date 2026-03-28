namespace LI.Web.ViewModel
{

    /// <summary>
    /// File Upload Handler View Model Class
    /// </summary>
    public class FileUploadHandlerViewModel : BaseViewModel
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public bool Success { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        #endregion
    }
}