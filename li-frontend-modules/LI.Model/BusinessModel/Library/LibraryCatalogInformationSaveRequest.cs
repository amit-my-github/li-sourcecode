using System.Collections.Generic;

namespace LI.Model.BusinessModel.Library
{
    /// <summary>
    /// Library catalog information save request class
    /// </summary>
    public class LibraryCatalogInformationSaveRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCatalogInformationSaveRequest"/> class.
        /// </summary>
        public LibraryCatalogInformationSaveRequest()
        {
            LibraryCatalogInformation = new List<LibraryCatalogInformation>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the catalog identifier.
        /// </summary>
        /// <value>
        /// The catalog identifier.
        /// </value>
        public long CatalogId { get; set; }

        /// <summary>
        /// Gets the library catalog information.
        /// </summary>
        /// <value>
        /// The library catalog information.
        /// </value>
        public ICollection<LibraryCatalogInformation> LibraryCatalogInformation { get; private set; }

        /// <summary>
        /// Gets or sets the modified by user identifier.
        /// </summary>
        /// <value>
        /// The modified by user identifier.
        /// </value>
        public int ModifiedByUserId { get; set; }

        #endregion
    }
}
