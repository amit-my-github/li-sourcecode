using Newtonsoft.Json;
using System.Collections.Generic;

namespace LI.PerformanceMetricDataCollector.Data.NewRelic
{
    /// <summary>
    /// Transaction error
    /// </summary>
    public class TransactionError
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionError"/> class.
        /// </summary>
        public TransactionError()
        {
            Locations = new List<Location>();
            Path = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the locations.
        /// </summary>
        /// <value>
        /// The locations.
        /// </value>
        [JsonProperty("locations")]
        public ICollection<Location> Locations { get; private set; }

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        [JsonProperty("message")]
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the path.
        /// </summary>
        /// <value>
        /// The path.
        /// </value>
        [JsonProperty("path")]
        public ICollection<string> Path { get; private set; }

        #endregion
    }
}
