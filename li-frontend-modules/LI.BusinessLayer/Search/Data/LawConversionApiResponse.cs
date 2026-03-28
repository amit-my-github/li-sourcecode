using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Data
{
    /// <summary>
    /// Law conversion API response class
    /// </summary>
    public class LawConversionApiResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the number of results.
        /// </summary>
        /// <value>
        /// The number of results.
        /// </value>
        [Newtonsoft.Json.JsonProperty("nrOfResults")]
        public int NumberOfResults { get; set; }

        /// <summary>
        /// Gets or sets the results.
        /// </summary>
        /// <value>
        /// The results.
        /// </value>
        [Newtonsoft.Json.JsonProperty("results")]
        public ICollection<LawConversionApiResponseItem> Results { get; set; }

        #endregion
    }
}
