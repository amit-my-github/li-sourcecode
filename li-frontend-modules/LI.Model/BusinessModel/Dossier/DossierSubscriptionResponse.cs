namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier subscription response class.
    /// </summary>
    public class DossierSubscriptionResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the name of the dossier.
        /// </summary>
        /// <value>
        /// The name of the dossier.
        /// </value>
        public string DossierName { get; set; }

        /// <summary>
        /// Gets or sets the owner identifier.
        /// </summary>
        /// <value>
        /// The owner identifier.
        /// </value>
        public int OwnerId { get; set; }

        /// <summary>
        /// Gets or sets the owner email.
        /// </summary>
        /// <value>
        /// The owner email.
        /// </value>
        public string OwnerEmail { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether dossier has recipient.
        /// </summary>
        /// <value>
        /// True, if dossier has recipient; otherwise, false.
        /// </value>
        public bool IsDossierHasRecipient { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to send newsletter.
        /// </summary>
        /// <value>
        /// true, if send newsletter; otherwise, false.
        /// </value>
        public bool IsSendNewsletter { get; set; }

        /// <summary>
        /// Gets or sets the sub site code.
        /// </summary>
        /// <value>
        /// The sub site code.
        /// </value>
        public string SubSiteCode { get; set; }

        /// <summary>
        /// Gets or sets the type of the subscription.
        /// </summary>
        /// <value>
        /// The type of the subscription.
        /// </value>
        public string SubscriptionType { get; set; }

        #endregion
    }
}