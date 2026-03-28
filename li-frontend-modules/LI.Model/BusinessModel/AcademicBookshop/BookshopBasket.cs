using System.Collections.Generic;

namespace LI.Model.BusinessModel.AcademicBookshop
{

    /// <summary>
    /// Bookshop basket details
    /// </summary>
    public class BookshopBasket
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopBasket"/> class.
        /// </summary>
        public BookshopBasket()
        {
            BookshopBasketItems = new List<BookshopBasketItem>();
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
        public ICollection<BookshopBasketItem> BookshopBasketItems { get; private set; }

        /// <summary>
        /// Gets or sets the status code.
        /// </summary>
        /// <value>
        /// The status code.
        /// </value>
        public string StatusCode { get; set; }

        /// <summary>
        /// Gets or sets the product count.
        /// </summary>
        /// <value>
        /// The product count.
        /// </value>
        public int ProductCount { get; set; }

        #endregion
    }
}
