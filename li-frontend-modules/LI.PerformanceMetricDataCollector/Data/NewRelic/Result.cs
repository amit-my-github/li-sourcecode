using Newtonsoft.Json;

namespace LI.PerformanceMetricDataCollector.Data.NewRelic
{
    /// <summary>
    /// Result class
    /// </summary>
    public class Result
    {
        #region Properties

        /// <summary>
        /// Gets or sets the Percentile at 80.
        /// </summary>
        /// <value>
        /// The P80.
        /// </value>
        [JsonProperty("P80")]
        public PercentileAtPoint P80 { get; set; }

        /// <summary>
        /// Gets or sets the average duration.
        /// </summary>
        /// <value>
        /// The average duration.
        /// </value>
        [JsonProperty("average.duration")]
        public decimal? AverageDuration { get; set; } 

        #endregion
    }
}
