using System.Collections.Generic;

namespace LI.Model.BusinessModel.Library
{
    /// <summary>
    ///  LibraryCatalog bookCode validation request
    /// </summary>
    public class LibraryCatalogBookCodeValidationRequest
    {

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
        public ICollection<LibraryBookCode> LibraryBookCodeInformation { get; set; }

        #endregion
    }
}
