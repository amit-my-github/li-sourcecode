using Newtonsoft.Json;

namespace LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response
{
    /// <summary>
    /// Product metadata class
    /// </summary>
    public class ProductMetadata
    {
        #region Properties

        /// <summary>
        /// Gets or sets the product identifier.
        /// </summary>
        /// <value>
        /// The product identifier.
        /// </value>
        [JsonProperty("Id")]
        public string ProductId { get; set; }

        /// <summary>
        /// Gets or sets the name of the product.
        /// </summary>
        /// <value>
        /// The name of the product.
        /// </value>
        [JsonProperty("Name")]
        public string ProductName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this product has promotional offer.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this product has promotional offer; otherwise, <c>false</c>.
        /// </value>
        [JsonProperty("IsPromotion")]
        public bool HasPromotionalOffer { get; set; }
        
        #endregion
    }
}
