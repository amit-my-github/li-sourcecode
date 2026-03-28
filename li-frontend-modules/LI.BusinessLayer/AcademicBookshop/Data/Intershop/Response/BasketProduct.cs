using Newtonsoft.Json;

namespace LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response
{
    /// <summary>
    /// Basket product class
    /// </summary>
    public class BasketProduct
    {
        #region Properties

        /// <summary>
        /// Gets or sets the product metadata.
        /// </summary>
        /// <value>
        /// The product metadata.
        /// </value>
        [JsonProperty("Product")]
        public ProductMetadata ProductMetadata{ get; set; }

        /// <summary>
        /// Gets or sets the quantity.
        /// </summary>
        /// <value>
        /// The quantity.
        /// </value>
        [JsonProperty("Quantity")]
        public int Quantity { get; set; }

        /// <summary>
        /// Gets or sets the product order price information.
        /// </summary>
        /// <value>
        /// The product order price information.
        /// </value>
        [JsonProperty("PriceInfo")]
        public BasketProductPriceInformation ProductOrderPriceInformation { get; set; }

        #endregion
    }
}
