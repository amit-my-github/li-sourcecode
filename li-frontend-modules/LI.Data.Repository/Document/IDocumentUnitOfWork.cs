using LI.Data.Repository.Content;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.Library;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Interface for the document unit of work.
    /// </summary>
    public interface IDocumentUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the dossier document repository.
        /// </summary>
        /// <value>
        /// The dossier document repository.
        /// </value>
        IDossierDocRepository DossierDocRepository { get; }

        /// <summary>
        /// Gets the dossier note repository.
        /// </summary>
        /// <value>
        /// The dossier note repository.
        /// </value>
        IDossierNoteRepository DossierNoteRepository { get; }

        /// <summary>
        /// Gets the library catalog repository.
        /// </summary>
        /// <value>
        /// The library catalog repository.
        /// </value>
        ILibraryCatalogRepository LibraryCatalogRepository { get; }

        /// <summary>
        /// Gets the internal content repository.
        /// </summary>
        /// <value>
        /// The internal content repository.
        /// </value>
        IInternalContentRepository InternalContentRepository { get; }

        #endregion
    }
}
