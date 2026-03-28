using LI.Model.BusinessModel.Library;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel.Library
{
    /// <summary>
    /// LibraryCatalog bookCode validation viewModel class.
    /// </summary>
    public class LibraryCatalogBookCodeValidationViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the LibraryCatalogBookCodeValidationRequest class.
        /// </summary>
        public LibraryCatalogBookCodeValidationViewModel()
        {
            LibraryBookCodeInformation = new List<LibraryBookCode>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the library catalog identifier.
        /// </summary>
        /// <value>
        /// The library catalog identifier.
        /// </value>
        public int LibraryCatalogId { get; set; }

        /// <summary>
        /// Gets the library book code information.
        /// </summary>
        /// <value>
        /// The library book code information.
        /// </value>
        public ICollection<LibraryBookCode> LibraryBookCodeInformation { get; private set; }

        #endregion
    }
}