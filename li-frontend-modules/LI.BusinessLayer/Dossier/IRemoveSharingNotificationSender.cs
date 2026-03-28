namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for remove sharing notification sender
    /// </summary>
    public interface IRemoveSharingNotificationSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Mails to shared users.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MailTo", Justification = "Its not intended to use as single word like 'mailto'")]
        void MailToSharedUsers(long dossierId);

        #endregion
    }
}