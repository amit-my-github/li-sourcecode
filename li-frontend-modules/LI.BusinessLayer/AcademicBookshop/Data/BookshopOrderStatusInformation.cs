using LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response;
using System.Collections.Generic;

namespace LI.BusinessLayer.AcademicBookshop.Data
{
    /// <summary>
    /// Bookshop order status information
    /// </summary>
    public class BookshopOrderStatusInformation
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopOrderStatusInformation"/> class.
        /// </summary>
        public BookshopOrderStatusInformation()
        {
            Orders = new List<OrderInformation>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the response status.
        /// </summary>
        /// <value>
        /// The response status.
        /// </value>
        public string ResponseStatus { get; set; }

        /// <summary>
        /// Gets the orders.
        /// </summary>
        /// <value>
        /// The orders.
        /// </value>
        public ICollection<OrderInformation> Orders { get; private set; }

        #endregion
    }
}
