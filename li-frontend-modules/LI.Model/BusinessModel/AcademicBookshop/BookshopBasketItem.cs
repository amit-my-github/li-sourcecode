namespace LI.Model.BusinessModel.AcademicBookshop
{
    /// <summary>
    /// Bookshop basket items
    /// </summary>
    public class BookshopBasketItem
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the product title.
        /// </summary>
        /// <value>
        /// The product title.
        /// </value>
        public string ProductTitle { get; set; }

        /// <summary>
        /// Gets or sets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        public string Authors { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher  { get; set; }

        /// <summary>
        /// Gets or sets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public string Isbn { get; set; }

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
        /// Gets or sets a value indicating whether this instance has discount.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance has discount; otherwise, <c>false</c>.
        /// </value>
        public bool HasDiscount { get; set; }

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
        /// Gets or sets a value indicating whether this instance is not available for purchase.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is not available for purchase; otherwise, <c>false</c>.
        /// </value>
        public bool IsNotAvailableForPurchase { get; set; }

        #endregion
    }
}
