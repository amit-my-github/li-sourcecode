using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel.Library
{
    /// <summary>
    /// Library Book Collection Save Request View Model Class
    /// </summary>
    public class LibraryBookCollectionSaveRequestViewModel
    {
        /// <summary>
        /// Initializes a new instance of the LibraryBookCollectionSaveRequestViewModel class.
        /// </summary>
        public LibraryBookCollectionSaveRequestViewModel()
        {
            LibraryCollectionsAccess = new List<LibraryCollectionAccessViewModel>();
        }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the library book collections access.
        /// </summary>
        /// <value>
        /// The library book collections access.
        /// </value>
        public ICollection<LibraryCollectionAccessViewModel> LibraryCollectionsAccess { get; private set; }

    }
}