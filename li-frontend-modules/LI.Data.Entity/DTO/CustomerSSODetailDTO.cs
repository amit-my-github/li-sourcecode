using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Customer sso detail dto class
    /// </summary>
    /// <seealso cref="CustomerSSODetail" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "SSO")]
    [Serializable]
    // ReSharper disable once InconsistentNaming
    public class CustomerSSODetailDTO : CustomerSSODetail
    {
        /// <summary>
        /// Gets or sets the type of the subscription.
        /// </summary>
        /// <value>
        /// The type of the subscription.
        /// </value>
        public string SubscriptionType { get; set; }

        /// <summary>
        /// Gets or sets the allow self service.
        /// </summary>
        /// <value>
        /// The allow self service.
        /// </value>
        public bool? AllowSelfService { get; set; }
    }
}
