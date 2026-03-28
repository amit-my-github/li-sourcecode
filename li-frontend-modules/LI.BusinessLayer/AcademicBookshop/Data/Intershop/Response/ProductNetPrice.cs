using Newtonsoft.Json;

namespace LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response
{
    /// <summary>
    /// Product net price
    /// </summary>
    public class ProductNetPrice
    {
        #region Properties

        /// <summary>
        /// Gets or sets the price.
        /// </summary>
        /// <value>
        /// The price.
        /// </value>
        [JsonProperty("RegularPrice")]
        public decimal Price { get; set; }

        #endregion
    }
}
