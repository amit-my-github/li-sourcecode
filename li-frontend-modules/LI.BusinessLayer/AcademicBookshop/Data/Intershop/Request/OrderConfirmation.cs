using Newtonsoft.Json;
using System;

namespace LI.BusinessLayer.AcademicBookshop.Data.Intershop.Request
{
    /// <summary>
    /// Order confirmation
    /// </summary>
    [Serializable]
    public class OrderConfirmation
    {
        #region Properties

        /// <summary>
        /// Gets or sets the order identifier.
        /// </summary>
        /// <value>
        /// The order identifier.
        /// </value>
        public string OrderId { get; set; }

        /// <summary>
        /// Gets or sets the order confirmation redirection.
        /// </summary>
        /// <value>
        /// The order confirmation redirection.
        /// </value>
        [JsonProperty("Data")]
        public OrderConfirmationRedirection OrderConfirmationRedirection { get; set; }

        #endregion
    }
}
