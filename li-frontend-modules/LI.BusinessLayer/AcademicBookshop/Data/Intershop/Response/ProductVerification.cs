using Newtonsoft.Json;

namespace LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response
{
    /// <summary>
    /// Product verification
    /// </summary>
    public class ProductVerification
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
        /// Gets or sets the net price.
        /// </summary>
        /// <value>
        /// The net price.
        /// </value>
        [JsonProperty("PriceInfo")]
        public ProductNetPrice NetPrice { get; set; }
        
        #endregion
    }
}
