using Newtonsoft.Json;

namespace LI.PerformanceMetricDataCollector.Data.NewRelic
{
    /// <summary>
    /// Statistics class
    /// </summary>
    public class Statistics
    {
        #region Properties 

        /// <summary>
        /// Gets or sets the actor.
        /// </summary>
        /// <value>
        /// The actor.
        /// </value>
        [JsonProperty("actor")]
        public Actor Actor { get; set; } 

        #endregion
    }
}
