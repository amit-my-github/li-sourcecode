using System.Collections.Generic;

namespace LI.Model.BusinessModel.Library
{
    /// <summary>
    /// Library catalog information save response class
    /// </summary>
    public class LibraryCatalogInformationSaveResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the duplicate book code.
        /// </summary>
        /// <value>
        /// The duplicate book code.
        /// </value>
        public ICollection<string> DuplicateBookCode { get; set; }

        #endregion
    }
}
