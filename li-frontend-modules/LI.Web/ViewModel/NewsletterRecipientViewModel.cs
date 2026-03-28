using LI.Web.Core.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Newsletter recipient view model class
    /// </summary>
    public class NewsletterRecipientViewModel
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="NewsletterRecipientViewModel"/> class.
        /// </summary>
        public NewsletterRecipientViewModel()
        {
            PublicPendingNotesTitle = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the newsletter identifier.
        /// </summary>
        /// <value>
        /// The newsletter identifier.
        /// </value>
        public long NewsletterId { get; set; }

        /// <summary>
        /// Gets or sets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }

        /// <summary>
        /// Gets or sets the name of the newsletter.
        /// </summary>
        /// <value>
        /// The name of the newsletter.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = "Name")]
        public string NewsletterName { get; set; }

        /// <summary>
        /// Gets or sets the type of the distribution.
        /// </summary>
        /// <value>
        /// The type of the distribution.
        /// </value>
        public int DistributionType { get; set; }

        /// <summary>
        /// Gets the user distribution.
        /// </summary>
        /// <value>
        /// The user distribution.
        /// </value>
        public ICollection<UserSharingDataViewModel> UserDistribution { get; set; }

        /// <summary>
        /// Gets or sets the is add external recipient.
        /// </summary>
        /// <value>
        /// The is add external recipient.
        /// </value>
        public bool? IsAddExternalRecipient { get; set; }

        /// <summary>
        /// Gets or sets the recipients.
        /// </summary>
        /// <value>
        /// The recipients.
        /// </value>
        public ICollection<string> Recipients { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is read only mode.
        /// </summary>
        /// <value>
        /// true if this instance is read only mode; otherwise false .
        /// </value>
        public bool IsReadOnlyMode { get; set; }

        /// <summary>
        /// Gets or sets the subscribe from.
        /// </summary>
        /// <value>
        /// The subscribe from.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = "NewsletterSubscribeFrom")]
        public string SubscribeFrom { get; set; }

        /// <summary>
        /// Gets or sets the subscribe from label.
        /// </summary>
        /// <value>
        /// The subscribe from label.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = "NewsletterSubscribeFrom")]
        public string SubscribeFromLabel { get; set; }

        /// <summary>
        /// Gets or sets the type of the subscription.
        /// </summary>
        /// <value>
        /// The type of the subscription.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = "NewsletterRepeat")]
        public string SubscriptionType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is edit mode.
        /// </summary>
        /// <value>
        /// True, if edit mode; otherwise, false.
        /// </value>
        public bool IsEditMode { get; set; }

        /// <summary>
        /// Gets or sets the previous subscribe date.
        /// </summary>
        /// <value>
        /// The previous subscribe date.
        /// </value>
        public string PreviousSubscribeDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is private note exist.
        /// </summary>
        /// <value>
        /// True, if private note exist; otherwise, false.
        /// </value>
        public bool IsPrivateNoteExist { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether use BCC to send newsletter.
        /// </summary>
        /// <value>
        ///  Return true if use BCC to send newsletter otherwise return false.
        /// </value>
        public bool UseBccToSendNewsletter { get; set; }

        /// <summary>
        /// Gets or sets the last newsletter sent on.
        /// </summary>
        /// <value>
        /// The last newsletter sent on.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = "SendNewsletterLastSentNewsletter")]
        public DateTime? LastNewsletterSentOn { get; set; }

        /// <summary>
        /// Gets or sets the parent newsletter identifier.
        /// </summary>
        /// <value>
        /// The parent newsletter identifier.
        /// </value>
        public long? ParentNewsletterId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether send newsletter is for preview.
        /// </summary>
        /// <value>
        /// True, if send dossier is for preview; otherwise, false.
        /// </value>
        public bool IsPreview { get; set; }

        /// <summary>
        /// Gets or sets the public pending note titles.
        /// </summary>
        /// <value>
        /// The public pending note titles.
        /// </value>
        public ICollection<string> PublicPendingNotesTitle { get; private set; }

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