using Newtonsoft.Json;
using System.Collections.Generic;

namespace LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response
{
    /// <summary>
    /// Basket class
    /// </summary>
    public class Basket
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Basket"/> class.
        /// </summary>
        public Basket()
        {
            Products = new List<BasketProduct>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the products.
        /// </summary>
        /// <value>
        /// The products.
        /// </value>
        [JsonProperty("Order_orderLines")]
        public ICollection<BasketProduct> Products{ get; private set; }

        /// <summary>
        /// Gets or sets the basket identifier.
        /// </summary>
        /// <value>
        /// The basket identifier.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
        [JsonProperty("BasketId")]
        public string IntershopBasketId { get; set; }

        /// <summary>
        /// Gets or sets the order currency.
        /// </summary>
        /// <value>
        /// The order currency.
        /// </value>
        public string OrderCurrency { get; set; }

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
