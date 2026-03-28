namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for remove sharing notification helper
    /// </summary>
    public interface IRemoveSharingNotificationHelper : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the data for mail to shared users.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Data for mail to shared users of dossier
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MailTo", Justification = "Its not intended to use as single word like 'mailto'")]
        RemoveSharingNotificationData GetDataForMailToSharedUsers(long dossierId);

        #endregion
    }
}