using Newtonsoft.Json;
using System.Collections.Generic;

namespace WoltersKluwerExternalCodeValidator.Data
{
    /// <summary>
    /// Subscription class
    /// </summary>
    public class Subscription
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Subscription"/> class.
        /// </summary>
        public Subscription()
        {
            Resources = new List<SubscriptionDetail>();    
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        [JsonProperty("totalResults")]
        public int TotalResult { get; set; }
     
        /// <summary>
        /// Gets or sets the license.
        /// </summary>
        /// <value>
        /// The license.
        /// </value>
        [JsonProperty("Resources")]
        public ICollection<SubscriptionDetail> Resources { get; private set; }

        #endregion
    }
}