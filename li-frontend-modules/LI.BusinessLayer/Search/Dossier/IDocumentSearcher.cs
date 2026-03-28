using LI.BusinessLayer.Search.Data;
using System.Collections.Generic;
using System.Data;

namespace LI.BusinessLayer.Search.Dossier
{
    /// <summary>
    /// Interface for document searcher
    /// </summary>
    public interface IDocumentSearcher : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the documents having attached notes.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the documents having attached notes.</returns>
        ICollection<DossierDocument> GetDocumentsHavingAttachedNotes(DossierDocumentSearchRequest request);

        /// <summary>
        /// Gets the dossier headers.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns dossier headers.</returns>
        DataSet GetDossierHeaders(DossierDocumentSearchRequest request);

        /// <summary>
        /// Sets the attached notes.
        /// </summary>
        /// <param name="request">The request.</param>
        void SetAttachedNotes(DossierDocumentSearchRequest request);

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns dossier documents.</returns>
        ICollection<DossierDocument> GetDossierDocuments(DossierDocumentSearchRequest request);

        #endregion
    }
}