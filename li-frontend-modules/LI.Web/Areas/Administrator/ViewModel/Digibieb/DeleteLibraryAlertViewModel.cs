using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel.Digibieb
{
    /// <summary>
    /// 
    /// </summary>
    public class DeleteLibraryAlertViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteLibraryAlertViewModel" /> class.
        /// </summary>
        public DeleteLibraryAlertViewModel()
        {
            SelectedAlerts = new Dictionary<int, string>();
        }

        /// <summary>
        /// Gets or sets the selected alerts.
        /// </summary>
        /// <value>
        /// The selected alerts.
        /// </value>
        public Dictionary<int, string> SelectedAlerts { get; private set; }

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        public string Message { get; set; }

    }
}