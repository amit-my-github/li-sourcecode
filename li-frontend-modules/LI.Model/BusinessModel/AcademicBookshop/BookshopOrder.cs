using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.AcademicBookshop
{
    /// <summary>
    /// Bookshop order details class
    /// </summary>
    public class BookshopOrder
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopOrder"/> class.
        /// </summary>
        public BookshopOrder()
        {
            BookshopOrderItems = new List<BookshopOrderItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the intershop order identifier.
        /// </summary>
        /// <value>
        /// The intershop order identifier.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
        public string IntershopOrderId { get; set; }

        /// <summary>
        /// Gets or sets the customer order reference.
        /// </summary>
        /// <value>
        /// The customer order reference.
        /// </value>
        public string CustomerOrderReference { get; set; }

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
        /// Gets or sets the order date.
        /// </summary>
        /// <value>
        /// The order date.
        /// </value>
        public DateTime OrderDate { get; set; }

        /// <summary>
        /// Gets or sets the status code.
        /// </summary>
        /// <value>
        /// The status code.
        /// </value>
        public string StatusCode { get; set; }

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