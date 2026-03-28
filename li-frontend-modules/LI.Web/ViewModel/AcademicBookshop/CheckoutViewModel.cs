using System.Collections.Generic;

namespace LI.Web.ViewModel.AcademicBookshop
{
    /// <summary>
    /// Checkout view model class.
    /// </summary>
    public class CheckoutViewModel
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CheckoutViewModel"/> class.
        /// </summary>
        public CheckoutViewModel()
        {
            BookshopBasketItems = new List<BasketItemViewModel>();
            Banks = new List<BankViewModel>();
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

        /// <summary>
        /// Gets the banks.
        /// </summary>
        /// <value>
        /// The banks.
        /// </value>
        public ICollection<BankViewModel> Banks { get; private set; }

        /// <summary>
        /// Gets or sets the bank.
        /// </summary>
        /// <value>
        /// The bank.
        /// </value>
        public string Bank { get; set; }

        /// <summary>
        /// Gets or sets the product count.
        /// </summary>
        /// <value>
        /// The product count.
        /// </value>
        public int ProductCount { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        #endregion
    }
}