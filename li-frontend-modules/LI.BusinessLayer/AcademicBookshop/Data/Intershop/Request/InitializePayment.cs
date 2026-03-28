using Newtonsoft.Json;
using System;

namespace LI.BusinessLayer.AcademicBookshop.Data.Intershop.Request
{
    /// <summary>
    /// Initialize payment class
    /// </summary>
    [Serializable]
    public class InitializePayment
    {
        #region Properties

        /// <summary>
        /// Gets or sets the order confirmation.
        /// </summary>
        /// <value>
        /// The order confirmation.
        /// </value>
        [JsonProperty("request")]
        public OrderConfirmation OrderConfirmation { get; set; }

        #endregion
    }
}
