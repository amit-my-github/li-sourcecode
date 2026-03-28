using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.Models.Library
{
    /// <summary>
    /// Library catalog request class
    /// </summary>
    public class LibraryCatalogRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCatalogRequest"/> class.
        /// </summary>
        public LibraryCatalogRequest()
        {
            DocumentIds = new List<string>();
            Filters = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the document ids.
        /// </summary>
        /// <value>
        /// The document ids.
        /// </value>
        public ICollection<string> DocumentIds { get; private set; }

        /// <summary>
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        public ICollection<string> Filters { get; private set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the catalog filter.
        /// </summary>
        /// <value>
        /// The catalog filter.
        /// </value>
        public string CatalogFilter { get; set; }

        /// <summary>
        /// Gets or sets the catalog search by.
        /// </summary>
        /// <value>
        /// The catalog search by.
        /// </value>
        public string CatalogSearchBy { get; set; }

        #endregion
    }
}