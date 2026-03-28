using LI.Model.BusinessModel.AcademicBookshop;
using LI.Model.BusinessModel.AcademicBookshop.Navigation;
using System.Collections.Generic;

namespace LI.Web.ViewModel.AcademicBookshop
{

    /// <summary>
    /// Bookshop Order History View Model Class
    /// </summary>
    public class BookshopOrderHistoryViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopOrderViewModel"/> class.
        /// </summary>
        public BookshopOrderHistoryViewModel()
        {
            Orders = new List<Order>();
            Filters = new List<FilterGroup>();
            SelectedFilters = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the orders.
        /// </summary>
        /// <value>
        /// The orders.
        /// </value>
        public ICollection<Order> Orders { get; private set; }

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
        /// Gets or sets the selected filters.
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
        /// Gets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        public ICollection<FilterGroup> Filters { get; private set; }
        
        
        #endregion

    }
}