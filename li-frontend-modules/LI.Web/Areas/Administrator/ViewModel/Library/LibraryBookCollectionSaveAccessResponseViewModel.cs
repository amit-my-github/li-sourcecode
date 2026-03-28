using LI.Web.ViewModel;

namespace LI.Web.Areas.Administrator.ViewModel.Library
{
    /// <summary>
    /// Library Book Collection Save Access Response View Model Class
    /// </summary>
    public class LibraryBookCollectionSaveAccessResponseViewModel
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