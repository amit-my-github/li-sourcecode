using Newtonsoft.Json;

namespace LI.PerformanceMetricDataCollector.Data.NewRelic
{
    /// <summary>
    /// Percentile at a point
    /// </summary>
    public class PercentileAtPoint
    {
        #region Properties

        /// <summary>
        /// Gets or sets the eighty.
        /// </summary>
        /// <value>
        /// The eighty.
        /// </value>
        [JsonProperty("80")]
        public decimal? Eighty { get; set; }

        #endregion
    }
}
