namespace LI.BusinessLayer.AcademicBookshop.Data
{
    /// <summary>
    /// Basket item class
    /// </summary>
    public class Product
    {
        #region Properties

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }
        
        /// <summary>
        /// Gets or sets the product identifier.
        /// </summary>
        /// <value>
        /// The product identifier.
        /// </value>
        public string ProductId { get; set; }

        /// <summary>
        /// Gets or sets the name of the product.
        /// </summary>
        /// <value>
        /// The name of the product.
        /// </value>
        public string ProductName { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        public string Authors { get; set; }
        
        /// <summary>
        /// Gets or sets the regular price.
        /// </summary>
        /// <value>
        /// The regular price.
        /// </value>
        public decimal RegularPrice { get; set; }

        /// <summary>
        /// Gets or sets the actual price.
        /// </summary>
        /// <value>
        /// The actual price.
        /// </value>
        public decimal ActualPrice { get; set; }

        /// <summary>
        /// Gets or sets the regular total price.
        /// </summary>
        /// <value>
        /// The regular total price.
        /// </value>
        public decimal RegularTotalPrice { get; set; }

        /// <summary>
        /// Gets or sets the actual total price.
        /// </summary>
        /// <value>
        /// The actual total price.
        /// </value>
        public decimal ActualTotalPrice { get; set; }
        
        /// <summary>
        /// Gets or sets the tax percentage.
        /// </summary>
        /// <value>
        /// The tax percentage.
        /// </value>
        public decimal TaxPercentage { get; set; }

        /// <summary>
        /// Gets or sets the quantity.
        /// </summary>
        /// <value>
        /// The quantity.
        /// </value>
        public int Quantity { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this product is not available for sale.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this product is not available for sale; otherwise, <c>false</c>.
        /// </value>
        public bool IsNotAvailableForSale { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is not available in shop.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is not available in shop; otherwise, <c>false</c>.
        /// </value>
        public bool IsNotAvailableInShop { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this product has discount.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this product has discount; otherwise, <c>false</c>.
        /// </value>
        public bool HasDiscount { get { return RegularPrice > ActualPrice; } }

        #endregion
    }
}
