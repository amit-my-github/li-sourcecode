using Newtonsoft.Json;

namespace LI.PerformanceMetricDataCollector.Data.NewRelic
{
    /// <summary>
    /// Location class
    /// </summary>
    public class Location
    {
        #region Properties

        /// <summary>
        /// Gets or sets the column.
        /// </summary>
        /// <value>
        /// The column.
        /// </value>
        [JsonProperty("column")]
        public int Column { get; set; }

        /// <summary>
        /// Gets or sets the line.
        /// </summary>
        /// <value>
        /// The line.
        /// </value>
        [JsonProperty("line")]
        public int Line { get; set; } 

        #endregion
    }
}
