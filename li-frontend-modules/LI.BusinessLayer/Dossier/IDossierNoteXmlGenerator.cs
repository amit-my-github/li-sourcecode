using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for the dossier note XML generator.
    /// </summary>
    public interface IDossierNoteXmlGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Generates the XML for add dossier note.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <returns>
        /// Returns xml string
        /// </returns>
        string GenerateXmlForAddDossierNote(List<DossierNoteDocument> documents);

        /// <summary>
        /// Generates the XML for update dossier note.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <returns>
        /// Returns xml string
        /// </returns>
        string GenerateXmlForUpdateDossierNote(List<DossierNoteDocument> documents);

        /// <summary>
        /// Generates the XML for delete dossier note.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns xml string
        /// </returns>
        string GenerateXmlForDeleteDossierNote(List<string> documentIds);

        #endregion
    }
}
