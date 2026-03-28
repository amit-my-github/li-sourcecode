using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Newsletter distribution request class
    /// </summary>
    public class NewsletterDistributionRequest
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public NewsletterDistributionRequest()
        {
            UserDistribution = new List<UserSharingData>();
            ExternalRecipients = new List<string>();
        }

        #endregion
        #region Methods

        /// <summary>
        /// Gets or sets the newsletter identifier.
        /// </summary>
        /// <value>
        /// The newsletter identifier.
        /// </value>
        public long NewsletterId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the type of the distribution.
        /// </summary>
        /// <value>
        /// The type of the distribution.
        /// </value>
        public int DistributionType { get; set; }

        /// <summary>
        /// Gets or sets the user distribution list.
        /// </summary>
        /// <value>
        /// The user distribution list.
        /// </value>
        public ICollection<UserSharingData> UserDistribution { get; private set; }

        /// <summary>
        /// Gets or sets the external recipients.
        /// </summary>
        /// <value>
        /// The external recipients.
        /// </value>
        public ICollection<string> ExternalRecipients { get; private set; }

        /// <summary>
        /// Gets or sets the subscribe from.
        /// </summary>
        /// <value>
        /// The subscribe from.
        /// </value>
        public DateTime? SubscribeFrom { get; set; }

        /// <summary>
        /// Gets or sets the type of the subscription.
        /// </summary>
        /// <value>
        /// The type of the subscription.
        /// </value>
        public string SubscriptionType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether use BCC to send newsletter.
        /// </summary>
        /// <value>
        ///  Return true if use BCC to send newsletter otherwise return false.
        /// </value>
        public bool UseBccToSendNewsletter { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance allows deletion after newsletter sent.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance allows deletion after newsletter sent; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowDeletionAfterNewsletterSent { get; set; }

        #endregion
    }
}
