namespace LI.Web.ViewModel.AcademicBookshop
{
    /// <summary>
    /// Bookshop User Email Verification View Model Class
    /// </summary>
    public class BookshopUserEmailVerificationViewModel
    {
        #region  Properties
        
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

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