using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Shared newsletter response class
    /// </summary>
    public class NewsletterDistributionResponse
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="NewsletterDistributionResponse"/> class.
        /// </summary>
        public NewsletterDistributionResponse()
        {
            UserDistribution = new List<UserSharingData>();
            ExternalRecipients = new List<string>();
            PublicPendingNotesTitle = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name of the newsletter.
        /// </summary>
        /// <value>
        /// The name of the newsletter.
        /// </value>
        public string NewsletterName { get; set; }

        /// <summary>
        /// Gets or sets the type of the newsletter distribution list.
        /// </summary>
        /// <value>
        /// The type of the newsletter distribution list.
        /// </value>
        public int NewsletterDistributionListType { get; set; }

        /// <summary>
        /// Gets the user distribution.
        /// </summary>
        /// <value>
        /// The user distribution.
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
        /// Gets or sets the newsletter owner company identifier.
        /// </summary>
        /// <value>
        /// The newsletter owner company identifier.
        /// </value>
        public int NewsletterOwnerCompanyId { get; set; }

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
        /// Gets or sets a value indicating whether this instance is private note exist.
        /// </summary>
        /// <value>
        /// True, if private note exist; otherwise, false.
        /// </value>
        public bool IsPrivateNoteExist { get; set; }

        /// <summary>
        /// Gets or sets the last newsletter sent on.
        /// </summary>
        /// <value>
        /// The last newsletter sent on.
        /// </value>
        public DateTime? LastNewsletterSentOn { get; set; }

        /// <summary>
        /// Gets or sets the parent newsletter identifier.
        /// </summary>
        /// <value>
        /// The parent newsletter identifier.
        /// </value>
        public long? ParentNewsletterId { get; set; }

        /// <summary>
        /// Gets the public pending note titles.
        /// </summary>
        /// <value>
        /// The public pending note titles.
        /// </value>
        public ICollection<string> PublicPendingNotesTitle { get; private set; }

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