namespace LI.Model.BusinessModel.AcademicBookshop
{
    /// <summary>
    /// Bookshop order items class
    /// </summary>
    public class BookshopOrderItem
    {

        #region Properties

        /// <summary>
        /// Gets or sets the name of the product.
        /// </summary>
        /// <value>
        /// The name of the product.
        /// </value>
        public string ProductName { get; set; }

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
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public string Isbn { get; set; }

        /// <summary>
        /// Gets or sets the actual price.
        /// </summary>
        /// <value>
        /// The actual price.
        /// </value>
        public decimal ActualPrice { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has discount.
        /// </summary>
        /// <value>
        /// True, If this product has discount; otherwise, False.
        /// </value>
        public bool HasDiscount { get { return RegularPrice > ActualPrice; } }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the actual total price.
        /// </summary>
        /// <value>
        /// The actual total price.
        /// </value>
        public decimal ActualTotalPrice { get; set; }

        /// <summary>
        /// Gets or sets the regular price.
        /// </summary>
        /// <value>
        /// The regular price.
        /// </value>
        public decimal RegularPrice { get; set; }

        /// <summary>
        /// Gets or sets the regular total price.
        /// </summary>
        /// <value>
        /// The regular total price.
        /// </value>
        public decimal RegularTotalPrice { get; set; }
        
        #endregion

    }
}