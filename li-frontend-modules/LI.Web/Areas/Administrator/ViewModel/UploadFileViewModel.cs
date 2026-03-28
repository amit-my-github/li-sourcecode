using LI.Web.ViewModel;
using System.Web;
namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Upload file view model class
    /// </summary>
    public class UploadFileViewModel
    {
        /// <summary>
        /// Gets or sets the file.
        /// </summary>
        /// <value>
        /// The file.
        /// </value>
        public HttpPostedFileBase File { get; set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }
    }
}