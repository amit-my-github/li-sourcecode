using LI.BusinessLayer.Search.Data;
using LI.Model.BusinessModel.SearchV2;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Dossier
{
    /// <summary>
    /// Interface for dossier details provider.
    /// </summary>
    public interface IDossierDetailProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sets the dossier data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        void SetDossierData(SearchRequest request, SearchResponse response);

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns dossier documents.</returns>
        ICollection<DossierDocument> GetDossierDocuments(SearchRequest request);

        /// <summary>
        /// Sets the attached notes.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        void SetAttachedNotes(SearchRequest request, SearchResponse response);

        /// <summary>
        /// Plugs the sub dossiers.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        void PlugSubDossiers(SearchRequest request, SearchResponse response);

        #endregion
    }
}
