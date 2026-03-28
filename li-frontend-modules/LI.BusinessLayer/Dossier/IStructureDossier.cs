using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;
using System.Data;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for the structure dossier functionality.
    /// </summary>
    public interface IStructureDossier : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the subdossier details for move.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>
        /// Returns response of sub dossier details for move
        /// </returns>
        SubDossierDetailsForMoveResponse GetSubDossierDetailsForMove(long dossierId, long subDossierId);

        /// <summary>
        /// Gets the existing dossier list.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="excludedDossierId">The excluded dossier identifier.</param>
        /// <param name="isCollection">if collection then true else false</param>
        /// <param name="isOnlyNoteMove">if only note move set true otherwise false.</param>
        /// <returns>
        /// Returns Existing dossiers data
        /// </returns>
        ExistingDossiersData GetExistingDossierList(int userId, long? excludedDossierId, bool isCollection, bool isOnlyNoteMove);

        /// <summary>
        /// Fills the archive dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="archiveDossierId">The archive dossier identifier.</param>
        /// <param name="isAllowDeletionAfterNewsletterSent">is allow deletion after newsletter sent is set to <c>true</c>.</param>
        void FillArchiveDossier(long dossierId, long archiveDossierId, bool isAllowDeletionAfterNewsletterSent);

        /// <summary>
        /// Removes the empty sub dossier.
        /// </summary>
        /// <param name="isExportDossierCall">if set to True, if is export dossier call otherwise, false.</param>
        /// <param name="dossierHeaderData">The dossier header data.</param>
        /// <param name="documents">The documents.</param>
        /// <returns>Returns result after removing empty sub dossier.</returns>
        DataSet RemoveEmptySubDossier(bool isExportDossierCall, DataSet dossierHeaderData, ICollection<Model.BusinessModel.SearchV2.Document> documents);

        /// <summary>
        /// Gets the existing dossiers summary.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="excludedDossierId">The excluded dossier identifier.</param>
        /// <param name="isOnlyNoteMove">if set to <c>true</c> it is only note move.</param>
        /// <returns>
        /// Returns Existing dossiers summary
        /// </returns>
        ExistingDossiersSummary GetExistingDossiersSummary(int userId, long? excludedDossierId, bool isOnlyNoteMove);

        /// <summary>
        /// Moves the dossier document.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Return the status of document is move or not</returns>
        string MoveDossierDocument(MoveDossierDocumentRequest requestData);

        #endregion
    }
}