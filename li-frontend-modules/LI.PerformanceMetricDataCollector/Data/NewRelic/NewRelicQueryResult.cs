using Newtonsoft.Json;
using System.Collections.Generic;

namespace LI.PerformanceMetricDataCollector.Data.NewRelic
{
    /// <summary>
    /// New relic query result
    /// </summary>
    public class NewRelicQueryResult
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NewRelicQueryResult"/> class.
        /// </summary>
        public NewRelicQueryResult()
        {
            Results = new List<Result>();
        } 

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the results.
        /// </summary>
        /// <value>
        /// The results.
        /// </value>
        [JsonProperty("results")]
        public ICollection<Result> Results { get;private set; }

        #endregion
    }
}
