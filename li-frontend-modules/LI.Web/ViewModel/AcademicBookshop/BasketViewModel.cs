using System.Collections.Generic;

namespace LI.Web.ViewModel.AcademicBookshop
{
    /// <summary>
    /// Basket view model class.
    /// </summary>
    public class BasketViewModel
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BasketViewModel"/> class.
        /// </summary>
        public BasketViewModel()
        {
            BookshopBasketItems = new List<BasketItemViewModel>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the discount.
        /// </summary>
        /// <value>
        /// The discount.
        /// </value>
        public decimal? Discount { get; set; }

        /// <summary>
        /// Gets or sets the order total.
        /// </summary>
        /// <value>
        /// The order total.
        /// </value>
        public decimal? OrderTotal { get; set; }

        /// <summary>
        /// Gets or sets the order currency.
        /// </summary>
        /// <value>
        /// The order currency.
        /// </value>
        public string OrderCurrency { get; set; }

        /// <summary>
        /// Gets the bookshop basket items.
        /// </summary>
        /// <value>
        /// The bookshop basket items.
        /// </value>
        public ICollection<BasketItemViewModel> BookshopBasketItems { get; private set; }

        /// <summary>
        /// Gets or sets the status code.
        /// </summary>
        /// <value>
        /// The status code.
        /// </value>
        public string StatusCode { get; set; }

        #endregion
    }
}