using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Search;
using System.Collections.Generic;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for the dossier sharing type .
    /// </summary>
    public interface IDossierProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the dossier sharing information.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return sharing information
        /// </returns>
        SharingInformation GetSharingInformation(long dossierId, int userId);

        /// <summary>
        /// Gets the last dossier identifier by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return last dossier id
        /// </returns>
        long GetLastDossierIdByUserId(int userId);

        /// <summary>
        /// Gets the dossier for update.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Return the dossier information.
        /// </returns>
        ChangeDossierResponse GetDossierForUpdate(int userId, long dossierId);

        /// <summary>
        /// Gets the dossiers for user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Dossier response
        /// </returns>
        DossierResponse GetDossiersForUser(DossierListRequest requestData);

        /// <summary>
        /// Gets the dossier names.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns list of dossier names for specific user</returns>
        ICollection<string> GetDossierNames(string searchText, int userId, int companyId);

        /// <summary>
        /// Gets the shared dossier details.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Shared dossier details.
        /// </returns>
        SharedDossierResponse GetSharedDossierDetails(long dossierId, int companyId);


        /// <summary>
        /// Gets the dossier owner information.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns dossier owner information</returns>
        ICollection<DossierOwnerResponse> GetDossierOwnerInformation(DossierOwnerRequest requestData);

        /// <summary>
        /// Gets the document tag details.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns Document tag response</returns>
        DocumentTagResponse GetDocumentTagDetails(DocumentTagRequest requestData);

        /// <summary>
        /// Saves the document tag.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns response status</returns>
        string SaveDocumentTag(DocumentTagRequest requestData);

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns dossiers.</returns>
        IDictionary<long, string> GetDossiers(int userId);

        /// <summary>
        /// Gets the collection navigation filters.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns collection navigation filter list.
        /// </returns>
        ICollection<CollectionNavigationFilterDetail> GetCollectionNavigationFilters(int userId);

    }
}
