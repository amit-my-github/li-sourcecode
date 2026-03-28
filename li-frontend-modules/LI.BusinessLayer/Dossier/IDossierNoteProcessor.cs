namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier note processor interface class
    /// </summary>
    public interface IDossierNoteProcessor : IBusinessBase
    {

        #region Methods

        /// <summary>
        /// Processes the dossier note.
        /// </summary>
        /// <returns>
        /// Returns response status
        /// </returns>
        string ProcessDossierNote();

        #endregion

    }
}
