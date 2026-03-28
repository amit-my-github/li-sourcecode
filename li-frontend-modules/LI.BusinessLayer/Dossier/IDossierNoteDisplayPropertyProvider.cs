using System;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for the dossier note display property provider.
    /// </summary>
    public interface IDossierNoteDisplayPropertyProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the dossier note sub title.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="dateUpdated">The date updated.</param>
        /// <param name="checkForMaxLength">Is required to check maximum length for dossiernote subtitle.</param>
        /// <returns>
        /// Returns dossier note subtitle
        /// </returns>
        string GetDossierNoteSubtitle(string text, DateTime dateUpdated, bool checkForMaxLength);

        /// <summary>
        /// Gets the dossier note summary.
        /// </summary>
        /// <param name="summary">The summary.</param>
        /// <param name="dateUpdated">The date updated.</param>
        /// <param name="checkForMaxLength">Is required to check maximum length for dossier note summary.</param>
        /// <returns>
        /// Returns dossier note summary.
        /// </returns>
        string GetDossierNoteSummary(string summary, DateTime dateUpdated, bool checkForMaxLength);

        #endregion

    }
}
