namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Bookshop order item dto class
    /// </summary>
    /// <seealso cref="BookshopOrderItem" />
    public class BookshopOrderItemDto : BookshopOrderItem
    {
        /// <summary>
        /// Gets or sets the customer order reference.
        /// </summary>
        /// <value>
        /// The customer order reference.
        /// </value>
        public string CustomerOrderReference { get; set; }
    }
}
