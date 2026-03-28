using LI.Model.BusinessModel.Dossier;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier management interface.
    /// </summary>
    public interface IDossierManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Updates the dossier.
        /// </summary>
        /// <param name="changeDossierRequest">The change dossier request.</param>
        /// <returns>Returns the result status.</returns>
        string UpdateDossier(ChangeDossierRequest changeDossierRequest);

        /// <summary>
        /// Validates the dossier or create new dossier
        /// </summary>
        /// <param name="shareViaLinkRequest">The share via link request.</param>
        /// <returns>Returns ShareViaLink Response contains valid DossierId and Status</returns>
        ShareViaLinkResponse SaveContentInDossier(ShareViaLinkRequest shareViaLinkRequest);

        /// <summary>
        /// Creates the dossier.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// return create dossier response 
        /// </returns>
        CreateDossierResponse CreateDossier(DossierRequest request);

        /// <summary>
        /// Updates the shared dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        ///Returns the status
        /// </returns>
        string UpdateShareDossier(int userId, long dossierId);

        /// <summary>
        /// Deletes the dossier document.
        /// </summary>
        /// <param name="deleteDocumentRequest">The delete document request.</param>
        /// <returns>
        /// Returns the status
        /// </returns>
        string DeleteDossierDocument(DeleteDocumentRequest deleteDocumentRequest);

        #endregion

    }
}