using System;
using System.Collections.Generic;

namespace LI.Web.ViewModel.AcademicBookshop
{
    /// <summary>
    /// Order confirmation viewmodel
    /// </summary>
    public class OrderConfirmationViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderConfirmationViewModel"/> class.
        /// </summary>
        public OrderConfirmationViewModel()
        {
            BookshopOrderItems = new List<BookshopOrderItemViewModel>();
        }

        #endregion

        #region Properties
        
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
        public ICollection<BookshopOrderItemViewModel> BookshopOrderItems { get; private set; }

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