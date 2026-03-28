using Newtonsoft.Json;

namespace LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response
{
    /// <summary>
    /// Set payment method response
    /// </summary>
    public class SetPaymentMethod
    {
        #region Properties

        /// <summary>
        /// Gets or sets the payment method.
        /// </summary>
        /// <value>
        /// The payment method.
        /// </value>
        public int PaymentMethod { get; set; }

        /// <summary>
        /// Gets or sets the price information.
        /// </summary>
        /// <value>
        /// The price information.
        /// </value>
        [JsonProperty("PriceInfo")]
        public BasketPriceInformation PriceInformation { get; set; }

        /// <summary>
        /// Gets or sets the payment information.
        /// </summary>
        /// <value>
        /// The payment information.
        /// </value>
        [JsonProperty("PaymentInfo")]
        public PaymentInformation PaymentInformation { get;set;}
        
        #endregion
    }
}
