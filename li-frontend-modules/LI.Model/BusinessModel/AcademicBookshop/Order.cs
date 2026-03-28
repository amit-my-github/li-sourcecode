using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.AcademicBookshop
{

    /// <summary>
    /// Order Class
    /// </summary>
    public class Order
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Order"/> class.
        /// </summary>
        public Order()
        {
            OrderItems = new List<OrderItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the order identifier.
        /// </summary>
        /// <value>
        /// The order identifier.
        /// </value>
        public long OrderId { get; set; }

        /// <summary>
        /// Gets or sets the customer order reference.
        /// </summary>
        /// <value>
        /// The customer order reference.
        /// </value>
        public string CustomerOrderReference { get; set; }

        /// <summary>
        /// Gets or sets the order date.
        /// </summary>
        /// <value>
        /// The order date.
        /// </value>
        public DateTime OrderDate { get; set; }

        /// <summary>
        /// Gets or sets the order total.
        /// </summary>
        /// <value>
        /// The order total.
        /// </value>
        public decimal OrderTotal { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the formatted order total.
        /// </summary>
        /// <value>
        /// The formatted order total.
        /// </value>
        public string FormattedOrderTotal { get; set; }

        /// <summary>
        /// Gets or sets the order currency.
        /// </summary>
        /// <value>
        /// The order currency.
        /// </value>
        public string OrderCurrency { get; set; }

        /// <summary>
        /// Gets the order items.
        /// </summary>
        /// <value>
        /// The order items.
        /// </value>
        public ICollection<OrderItem> OrderItems { get; private set; }

        /// <summary>
        /// Gets or sets the items counts.
        /// </summary>
        /// <value>
        /// The items counts.
        /// </value>
        public int ItemsCounts { get; set; }

        /// <summary>
        /// Gets or sets the name of the payment provider.
        /// </summary>
        /// <value>
        /// The name of the payment provider.
        /// </value>
        public string PaymentProviderName { get; set; }

        /// <summary>
        /// Gets or sets the discount.
        /// </summary>
        /// <value>
        /// The discount.
        /// </value>
        public decimal Discount { get; set; }

        /// <summary>
        /// Gets or sets the formatted discount.
        /// </summary>
        /// <value>
        /// The formatted discount.
        /// </value>
        public string FormattedDiscount { get; set; }

        #endregion
    }
}