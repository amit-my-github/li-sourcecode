using Newtonsoft.Json;
using System;

namespace LI.BusinessLayer.HealthCheck
{
    /// <summary>
    /// Rabbit mq health check response.
    /// </summary>
    [Serializable]
    public class RabbitMqHealthCheckResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        [JsonProperty("status")]
        public string Status { get; set; }

        #endregion
    }
}
