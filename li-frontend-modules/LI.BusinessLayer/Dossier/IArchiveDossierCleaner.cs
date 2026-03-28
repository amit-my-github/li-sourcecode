namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface archive dossier cleaner class
    /// </summary>
    public interface IArchiveDossierCleaner : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Clean up the archived dossiers.
        /// </summary>
        /// <returns>
        /// Returns response status.
        /// </returns>
        string Cleanup();

        #endregion
    }
}
