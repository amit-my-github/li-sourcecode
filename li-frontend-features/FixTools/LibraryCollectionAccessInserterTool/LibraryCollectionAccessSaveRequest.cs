using System;

namespace LibraryCollectionAccessInserterTool
{
    /// <summary>
    /// Library collection access save request class
    /// </summary>
    public class LibraryCollectionAccessSaveRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the library collection identifier.
        /// </summary>
        /// <value>
        /// The library collection identifier.
        /// </value>
        public long LibraryCollectionId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the site identifier.
        /// </summary>
        /// <value>
        /// The site identifier.
        /// </value>
        public int SiteId { get; set; }

        /// <summary>
        /// Gets or sets the license.
        /// </summary>
        /// <value>
        /// The license.
        /// </value>
        public int License { get; set; }

        /// <summary>
        /// Gets or sets the date created.
        /// </summary>
        /// <value>
        /// The date created.
        /// </value>
        public DateTime DateCreated { get; set; }

        #endregion
    }
}