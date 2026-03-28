using Newtonsoft.Json;

namespace LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response
{
    /// <summary>
    /// Submit order class
    /// </summary>
    public class SubmitOrder
    {
        #region Properties

        /// <summary>
        /// Gets or sets the order identifier.
        /// </summary>
        /// <value>
        /// The order identifier.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
        [JsonProperty("Id")]
        public string IntershopOrderId { get; set; }

        /// <summary>
        /// Gets or sets the customer order reference.
        /// </summary>
        /// <value>
        /// The customer order reference.
        /// </value>
        public string CustomerOrderReference { get; set; }

        /// <summary>
        /// Gets or sets the price information.
        /// </summary>
        /// <value>
        /// The price information.
        /// </value>
        [JsonProperty("PriceInfo")]
        public BasketPriceInformation PriceInformation { get; set; }
        
        #endregion
    }
}
