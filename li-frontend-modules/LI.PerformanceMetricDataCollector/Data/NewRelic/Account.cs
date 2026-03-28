using Newtonsoft.Json;

namespace LI.PerformanceMetricDataCollector.Data.NewRelic
{
    /// <summary>
    /// Account class
    /// </summary>
    public class Account
    {
        #region Properties 
        
        /// <summary>
        /// Creates new relic query result.
        /// </summary>
        /// <value>
        /// The new relic query result.
        /// </value>
        [JsonProperty("nrql")]
        public NewRelicQueryResult NewRelicQueryResult { get; set; } 

        #endregion
    }
}
