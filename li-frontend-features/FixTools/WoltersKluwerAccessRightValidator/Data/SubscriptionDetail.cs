using Newtonsoft.Json;
using System.Collections.Generic;

namespace WoltersKluwerExternalCodeValidator.Data
{
    /// <summary>
    /// Subscription details
    /// </summary>
    public class SubscriptionDetail
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SubscriptionDetail"/> class.
        /// </summary>
        public SubscriptionDetail()
        {
            SubscriptionCodes = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the schemas.
        /// </summary>
        /// <value>
        /// The schemas.
        /// </value>
        [JsonProperty("subscriptions")]
        public ICollection<string> SubscriptionCodes { get; private set; }

        #endregion
    }
}