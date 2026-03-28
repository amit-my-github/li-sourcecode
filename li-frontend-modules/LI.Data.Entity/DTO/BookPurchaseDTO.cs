using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Book purchase dto class
    /// </summary>
    /// <seealso cref="BookPurchase" />
    [Serializable]
    public class BookPurchaseDTO : BookPurchase
    {
        /// <summary>
        /// Gets or sets the book price.
        /// </summary>
        /// <value>
        /// The book price.
        /// </value>
        public decimal? BookPrice { get; set; }

        /// <summary>
        /// Gets or sets the purchase on.
        /// </summary>
        /// <value>
        /// The purchase on.
        /// </value>
        public DateTime? PurchaseOn { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the name of the customer.
        /// </summary>
        /// <value>
        /// The name of the customer.
        /// </value>
        public string CustomerName { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }
    }
}
