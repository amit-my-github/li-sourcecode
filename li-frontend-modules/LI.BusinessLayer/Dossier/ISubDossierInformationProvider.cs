using LI.Model.BusinessModel.Dossier;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for sub dossier information provider.
    /// </summary>
    public interface ISubDossierInformationProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the sub dossier preview.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response
        /// </returns>
        SubDossierPreviewResponse GetSubDossierPreview(SubDossierPreviewRequest requestData);

        /// <summary>
        /// Gets the sub dossier name.
        /// </summary>
        /// <param name="subDossierId">The sub dossier identifier</param>
        /// <param name="dossierId">The dossier identifier</param>
        /// <param name="userId">The user identifier</param>
        /// <returns>
        /// Returns sub dossier name.
        /// </returns>
        string GetSubDossierName(long subDossierId, long dossierId, int userId);

        /// <summary>
        /// Gets the sub dossier document count.
        /// </summary>
        /// <param name="searchRequest">The search request.</param>
        /// <returns>Returns sub dossier document count, linked alert and sub dossiers in given sub dossier id.</returns>
        SubDossierDocumentCountResponse GetSubDossierDocumentCount(Model.BusinessModel.SearchV2.SearchRequest searchRequest);

        /// <summary>
        /// Gets the sub dossiers for save alert.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns the sub dossier details.</returns>
        SubDossierDetailsResponse GetSubDossiersForSaveAlert(long dossierId, int userId);

        #endregion
    }
}
