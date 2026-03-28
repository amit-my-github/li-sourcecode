using Newtonsoft.Json;

namespace LI.BusinessLayer.AcademicBookshop.Data.Intershop.Request
{
    /// <summary>
    /// Payment method request
    /// </summary>
    public class PaymentRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the payment identifier.
        /// </summary>
        /// <value>
        /// The payment identifier.
        /// </value>
        public int PaymentId { get; set; }

        /// <summary>
        /// Gets or sets the name of the method.
        /// </summary>
        /// <value>
        /// The name of the method.
        /// </value>
        public string MethodName { get; set; }

        /// <summary>
        /// Gets or sets the payment method.
        /// </summary>
        /// <value>
        /// The payment method.
        /// </value>
        [JsonProperty("ProviderInformations")]
        public ProviderInformation ProviderInformation { get; set; } 

        #endregion

    }
}
