using System.Collections.Generic;
using LI.Web.ViewModel;

namespace LI.Web.Areas.Administrator.ViewModel.Library
{
    /// <summary>
    /// Library Book Collection Access View Model Class
    /// </summary>
    public class LibraryBookCollectionAccessViewModel
    {
        /// <summary>
        /// Initializes a new instance of the LibraryBookAccessCollectionViewModel class.
        /// </summary>
        public LibraryBookCollectionAccessViewModel()
        {
            LibraryBookCollectionsAccess = new List<LibraryBookAccessDetailViewModel>();
        }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int  CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the book access.
        /// </summary>
        /// <value>
        /// The book access.
        /// </value>
        public ICollection<LibraryBookAccessDetailViewModel> LibraryBookCollectionsAccess { get; private set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }


    }
}