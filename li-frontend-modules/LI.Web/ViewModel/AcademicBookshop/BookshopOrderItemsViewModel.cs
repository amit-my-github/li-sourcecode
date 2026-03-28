using LI.Web.Model;

namespace LI.Web.ViewModel.AcademicBookshop
{

    /// <summary>
    /// Bookshop Order items View Model
    /// </summary>
    public class BookshopOrderItemsViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopOrderItemsViewModel"/> class.
        /// </summary>
        public BookshopOrderItemsViewModel()
        {
            OrderInformation = new Order();
        }

        #region Properties

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }
        
        /// <summary>
        /// Gets or sets the order identifier.
        /// </summary>
        /// <value>
        /// The order identifier.
        /// </value>
        public long OrderId { get; set; }

        /// <summary>
        /// Gets or sets the order information.
        /// </summary>
        /// <value>
        /// The order information.
        /// </value>
        public Order OrderInformation { get; set; }
        
        #endregion

    }
}
