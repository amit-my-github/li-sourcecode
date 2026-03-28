using System.Collections.Generic;

namespace LI.BusinessLayer.AcademicBookshop.Data
{
    /// <summary>
    /// Bookshop order details class
    /// </summary>
    public class BookshopOrderDetails
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopOrderDetails"/> class.
        /// </summary>
        public BookshopOrderDetails()
        {
            BookshopOrderItems = new List<BookshopOrderItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the order number.
        /// </summary>
        /// <value>
        /// The order number.
        /// </value>
        public string OrderNumber { get; set; }

        /// <summary>
        /// Gets or sets the order total.
        /// </summary>
        /// <value>
        /// The order total.
        /// </value>
        public decimal OrderTotal { get; set; }

        /// <summary>
        /// Gets or sets the discount.
        /// </summary>
        /// <value>
        /// The discount.
        /// </value>
        public decimal Discount { get; set; }
        
        /// <summary>
        /// Gets or sets the order currency.
        /// </summary>
        /// <value>
        /// The order currency.
        /// </value>
        public string OrderCurrency { get; set; }

        /// <summary>
        /// Gets the bookshop product items.
        /// </summary>
        /// <value>
        /// The bookshop product items.
        /// </value>
        public ICollection<BookshopOrderItem> BookshopOrderItems { get; private set; }

        /// <summary>
        /// Converts to email address.
        /// </summary>
        /// <value>
        /// To email address.
        /// </value>
        public string ToEmailAddress { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show permalink.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show permalink; otherwise, <c>false</c>.
        /// </value>
        public bool ShowPermalink { get; set; }

        /// <summary>
        /// Gets or sets the order status.
        /// </summary>
        /// <value>
        /// The order status.
        /// </value>
        public string OrderStatus { get; set; }

        #endregion

    }
}