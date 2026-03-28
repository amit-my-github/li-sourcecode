using LI.Model.BusinessModel.AcademicBookshop.Navigation;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.AcademicBookshop
{
    /// <summary>
    /// Order History Response Class
    /// </summary>
    public class OrderHistoryResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderHistoryResponse"/> class.
        /// </summary>
        public OrderHistoryResponse()
        {
            Orders = new List<Order>();
            Filters = new List<FilterGroup>();
        }

        #endregion

        #region MyRegion

        /// <summary>
        /// Gets the orders history.
        /// </summary>
        /// <value>
        /// The orders history.
        /// </value>
        public ICollection<Order> Orders { get; private set; }

        /// <summary>
        /// Gets or sets the total count.
        /// </summary>
        /// <value>
        /// The total count.
        /// </value>
        public int TotalCount { get; set; }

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