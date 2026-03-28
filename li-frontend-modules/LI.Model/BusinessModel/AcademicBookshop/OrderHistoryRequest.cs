using System.Collections.Generic;

namespace LI.Model.BusinessModel.AcademicBookshop
{
    /// <summary>
    /// Order History Request Class
    /// </summary>
    public class OrderHistoryRequest
    {
        #region Constructors & Finalizers
        
        /// <summary>
        /// Initializes a new instance of the <see cref="BooksRequest"/> class.
        /// </summary>
        public OrderHistoryRequest()
        {
            SelectedFilters = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the index of the current page.
        /// </summary>
        /// <value>
        /// The index of the current page.
        /// </value>
        public int PageNumber { get; set; }

        /// <summary>
        /// Gets the selected filters.
        /// </summary>
        /// <value>
        /// The selected filters.
        /// </value>
        public ICollection<string> SelectedFilters { get; private set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        #endregion
    }
}