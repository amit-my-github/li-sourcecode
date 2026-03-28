using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel.Digibieb
{
    /// <summary>
    /// Library alert view model class
    /// </summary>
    public class LibraryAlertListViewModel
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryAlertListViewModel"/> class.
        /// </summary>
        public LibraryAlertListViewModel()
        {
            DigibiebAlerts = new List<Models.Library.LibraryAlertData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the total alert count.
        /// </summary>
        /// <value>
        /// The total alert count.
        /// </value>
        public int TotalAlertCount { get; set; }


        /// <summary>
        /// Gets the digibieb alerts.
        /// </summary>
        /// <value>
        /// The digibieb alerts.
        /// </value>
        public ICollection<Models.Library.LibraryAlertData> DigibiebAlerts { get; private set; }

        /// <summary>
        /// Gets or sets the sort.
        /// </summary>
        /// <value>
        /// The sort.
        /// </value>
        public string Sort { get; set; }

        #endregion
    }
}