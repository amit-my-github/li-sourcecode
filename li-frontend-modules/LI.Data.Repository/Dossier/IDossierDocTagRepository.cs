using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Interface for the dossier document tag repository.
    /// </summary>
    public interface IDossierDocTagRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the associated tags.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns tags
        /// </returns>
        DataSet GetAssociatedTags(long dossierId, string documentId);

        /// <summary>
        /// Gets the document tags.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="clickedTagIds">The clicked tag ids.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="pendingNoteIds">The pending note ids.</param>
        /// <param name="isTextSearch">True, if is text search otherwise false.</param>
        /// <returns>Returns the document tags of documents.</returns>
        DataSet GetDocumentTags(long dossierId, ICollection<long> clickedTagIds, ICollection<string> documentIds, ICollection<string> pendingNoteIds, bool isTextSearch);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the tags attached with note.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        void DeleteByDossierDocId(long noteId, long dossierId);

        /// <summary>
        /// Deletes the by dossier note ids.
        /// </summary>
        /// <param name="noteIds">The note ids.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        void DeleteByDossierNoteIds(ICollection<long> noteIds, long dossierId);

        /// <summary>
        /// Delete by document ids.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        void DeleteByDocumentIds(ICollection<string> documentIds, long dossierId);

        #endregion
    }
}