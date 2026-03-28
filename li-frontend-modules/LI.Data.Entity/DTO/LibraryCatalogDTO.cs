using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Library catalog dto class
    /// </summary>
    /// <seealso cref="LibraryCatalog" />
    [Serializable]
    public class LibraryCatalogDTO : LibraryCatalog
    {
        #region Properties

        /// <summary>
        /// Gets or sets the library catalog information.
        /// </summary>
        /// <value>
        /// The library catalog information.
        /// </value>
        public LibraryCatalogInformationDTO LibraryCatalogInformation { get; set; }

        #endregion
    }
}
