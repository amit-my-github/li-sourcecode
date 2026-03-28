using Newtonsoft.Json;
using System.Collections.Generic;

namespace LI.PerformanceMetricDataCollector.Data.NewRelic
{
    /// <summary>
    /// New relic transaction class
    /// </summary>
    public class NewRelicTransaction
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NewRelicTransaction"/> class.
        /// </summary>
        public NewRelicTransaction()
        {
            TransactionErrors = new List<TransactionError>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the statistics.
        /// </summary>
        /// <value>
        /// The statistics.
        /// </value>
        [JsonProperty("data")]
        public Statistics Statistics { get; set; }

        /// <summary>
        /// Gets or sets the transaction errors.
        /// </summary>
        /// <value>
        /// The transaction errors.
        /// </value>
        [JsonProperty("errors")]
        public ICollection<TransactionError> TransactionErrors { get; private set; }

        #endregion
    }
}
