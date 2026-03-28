using LI.BusinessLayer.Search.Data;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.SearchV2;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Dossier
{
    /// <summary>
    /// Interface for the i alert executor helper.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IAlertExecutorHelper : IBusinessBase
    {

        #region Methods

        /// <summary>
        /// Sets the dossier detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        void SetDossierDetail(SearchRequest request, SearchResponse response);

        /// <summary>
        /// Updates the dossier note status.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        void UpdateDossierNoteStatus(long dossierId);

        /// <summary>
        /// Gets the dossier information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <returns>
        /// Returns Dossier information
        /// </returns>
        DossierInformation GetDossierInformation(SearchRequest request, Alert alertInfo);

        /// <summary>
        /// Gets the tag navigation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documentsId">The documents identifier.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <returns>
        /// Returns Navigation group
        /// </returns>
        NavigationGroup GetTagNavigation(SearchRequest request, ICollection<string> documentsId, Alert alertInfo);

        /// <summary>
        /// Parses the dossier documents.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        void ParseDossierDocuments(ICollection<Model.BusinessModel.SearchV2.Document> documents, long dossierId);

        #endregion

    }
}