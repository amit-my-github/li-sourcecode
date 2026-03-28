using Newtonsoft.Json;

namespace LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response
{
    /// <summary>
    /// Product order price information
    /// </summary>
    public class BasketProductPriceInformation
    {
        #region Properies

        /// <summary>
        /// Gets or sets the regular price.
        /// </summary>
        /// <value>
        /// The regular price which does not include discount and excluding tax.
        /// </value>
        [JsonProperty("RegularItemPrice")]
        public decimal RegularPrice { get; set; }

        /// <summary>
        /// Gets or sets the actual price.
        /// </summary>
        /// <value>
        /// The actual price which does include discount and excluding tax.
        /// </value>
        [JsonProperty("ActualItemPrice")]
        public decimal ActualPrice { get; set; }

        /// <summary>
        /// Gets or sets the regular total price.
        /// </summary>
        /// <value>
        /// The regular total price which does not include discount and including tax.
        /// </value>
        public decimal RegularTotalPrice { get; set; }

        /// <summary>
        /// Gets or sets the actual total price.
        /// </summary>
        /// <value>
        /// The actual total price which does include discount and including tax.
        /// </value>
        public decimal ActualTotalPrice { get; set; }

        /// <summary>
        /// Gets or sets the tax percentage.
        /// </summary>
        /// <value>
        /// The tax percentage.
        /// </value>
        [JsonProperty("Tax")]
        public decimal TaxPercentage { get; set; }
        
        #endregion

    }
}
