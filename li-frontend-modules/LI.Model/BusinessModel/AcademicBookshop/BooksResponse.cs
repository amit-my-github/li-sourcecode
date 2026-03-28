using LI.Model.BusinessModel.AcademicBookshop.Navigation;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.AcademicBookshop
{
    /// <summary>
    /// Books Response Class
    /// </summary>
    public class BooksResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BooksResponse"/> class.
        /// </summary>
        public BooksResponse()
        {
            Books = new List<Book>();
            Filters = new List<FilterGroup>();
        }

        #endregion

        /// <summary>
        /// Gets the books.
        /// </summary>
        /// <value>
        /// The books.
        /// </value>
        public ICollection<Book> Books { get; private set; }

        /// <summary>
        /// Gets or sets the total search count.
        /// </summary>
        /// <value>
        /// The total search count.
        /// </value>
        public int TotalCount { get; set; }

        /// <summary>
        /// Gets the navigation group.
        /// </summary>
        /// <value>
        /// The navigation group.
        /// </value>
        public ICollection<FilterGroup> Filters { get; private set; }
        
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

    }
}