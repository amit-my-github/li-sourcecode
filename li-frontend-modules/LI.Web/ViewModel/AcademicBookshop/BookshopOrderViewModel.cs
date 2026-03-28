using LI.Model.BusinessModel.AcademicBookshop;
using LI.Model.BusinessModel.AcademicBookshop.Navigation;
using System.Collections.Generic;

namespace LI.Web.ViewModel.AcademicBookshop
{

    /// <summary>
    /// 
    /// </summary>
    public class BookshopOrderViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopOrderViewModel"/> class.
        /// </summary>
        public BookshopOrderViewModel()
        {
            Books = new List<Book>();
            Filters = new List<FilterGroup>();
            NavigationFilter = new List<string>();
            SortOptions = new Dictionary<string, string>();
        }

        #endregion

        #region Properties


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
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }
        
        /// <summary>
        /// Gets the navigation filter.
        /// </summary>
        /// <value>
        /// The navigation filter.
        /// </value>
        public ICollection<string> NavigationFilter { get; private set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }
        
        /// <summary>
        /// Gets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        public ICollection<FilterGroup> Filters { get; private set; }

        
        /// <summary>
        /// Gets or sets the sort.
        /// </summary>
        /// <value>
        /// The sort.
        /// </value>
        public string Sort { get; set; }

        /// <summary>
        /// Gets or sets the sort options.
        /// </summary>
        /// <value>
        /// The sort options.
        /// </value>
        public Dictionary<string, string> SortOptions { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether automatic launch academic bookshop tour..
        /// </summary>
        /// <value>
        /// True if automatic launch alert page tour otherwise false.
        /// </value>
        public bool AutoLaunchAcademicBookshopTour { get; set; }

        #endregion

    }
}