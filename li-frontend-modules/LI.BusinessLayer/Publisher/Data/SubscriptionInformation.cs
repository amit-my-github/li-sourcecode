using System.Collections.Generic;

namespace LI.BusinessLayer.Publisher.Data
{
    /// <summary>
    /// Subscription information class
    /// </summary>
    public class SubscriptionInformation
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the subscription codes.
        /// </summary>
        /// <value>
        /// The subscription codes.
        /// </value>
        public ICollection<SubscriptionCode>  SubscriptionCodes { get; set; }

    }
}
