using LI.Web.ViewModel;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel.Library
{
    /// <summary>
    /// Bookshelf view model class
    /// </summary>
    public class BookshelfViewModel
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshelfViewModel"/> class.
        /// </summary>
        public BookshelfViewModel()
        {
            Materials = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the library catalog information.
        /// </summary>
        /// <value>
        /// The library catalog information.
        /// </value>
        public ICollection<LibraryCatalogInformationViewModel> LibraryCatalogInformation { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow to borrow library catalog.
        /// </summary>
        /// <value>
        ///   true, if this instance is allow to borrow library catalog; otherwise, false.
        /// </value>
        public bool? IsAllowToBorrowLibraryCatalog { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the materials.
        /// </summary>
        /// <value>
        /// The materials.
        /// </value>
        public ICollection<SelectListItem> Materials { get; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow to automatic generate book code.
        /// </summary>
        /// <value>
        /// True if this instance is allow to automatic generate book code; otherwise, False.
        /// </value>
        public bool IsAllowToAutoGenerateBookCode { get; set; }

        #endregion
    }
}