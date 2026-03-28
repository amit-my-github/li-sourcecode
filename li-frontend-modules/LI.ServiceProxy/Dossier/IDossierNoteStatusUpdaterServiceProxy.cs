namespace LI.ServiceProxy.Dossier
{
    /// <summary>
    /// Interface for dossier note status updater service proxy.
    /// </summary>
    public interface IDossierNoteStatusUpdaterServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Updates status of pending notes of the given specified user identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        void Update(long dossierId);

        #endregion
    }
}
