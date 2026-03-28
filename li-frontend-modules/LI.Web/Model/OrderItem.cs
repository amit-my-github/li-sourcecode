namespace LI.Web.Model
{
    /// <summary>
    /// Order Item Class
    /// </summary>
    public class OrderItem
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        public string Authors { get; set; }

        /// <summary>
        /// Gets or sets the product identifier.
        /// </summary>
        /// <value>
        /// The product identifier.
        /// </value>
        public string ProductId { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the actual price.
        /// </summary>
        /// <value>
        /// The actual price.
        /// </value>
        public decimal ActualPrice { get; set; }

        /// <summary>
        /// Gets or sets the formatted actual price.
        /// </summary>
        /// <value>
        /// The formatted actual price.
        /// </value>
        public string FormattedActualPrice { get; set; }

        /// <summary>
        /// Gets or sets the name of the product.
        /// </summary>
        /// <value>
        /// The name of the product.
        /// </value>
        public string ProductName { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the regular price.
        /// </summary>
        /// <value>
        /// The regular price.
        /// </value>
        public decimal RegularPrice { get; set; }

        /// <summary>
        /// Gets or sets the formatted regular price.
        /// </summary>
        /// <value>
        /// The formatted regular price.
        /// </value>
        public string FormattedRegularPrice { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has discount.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance has discount; otherwise, <c>false</c>.
        /// </value>
        public bool HasDiscount { get; set; }

        #endregion

    }
}
