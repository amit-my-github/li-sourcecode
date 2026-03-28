using Newtonsoft.Json;

namespace LI.PerformanceMetricDataCollector.Data.NewRelic
{
    /// <summary>
    /// Actor class
    /// </summary>
    public class Actor
    {
        #region Properties

        /// <summary>
        /// Gets or sets the account.
        /// </summary>
        /// <value>
        /// The account.
        /// </value>
        [JsonProperty("account")]
        public Account Account { get; set; } 

        #endregion
    }
}
