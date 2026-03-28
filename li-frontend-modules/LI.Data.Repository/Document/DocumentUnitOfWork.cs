using LI.Data.Repository.Content;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.Library;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Document unit of work class
    /// </summary>
    /// <seealso cref="IDocumentUnitOfWork" />
    public class DocumentUnitOfWork : IDocumentUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The dossier document repository
        /// </summary>
        private readonly IDossierDocRepository _dossierDocRepository;

        /// <summary>
        /// The dossier note repository
        /// </summary>
        private readonly IDossierNoteRepository _dossierNoteRepository;

        /// <summary>
        /// The library catalog repository
        /// </summary>
        private readonly ILibraryCatalogRepository _libraryCatalogRepository;

        /// <summary>
        /// The internal content repository
        /// </summary>
        private readonly IInternalContentRepository _internalContentRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the dossier document repository.
        /// </summary>
        /// <value>
        /// The dossier document repository.
        /// </value>
        public IDossierDocRepository DossierDocRepository => _dossierDocRepository;

        /// <summary>
        /// Gets the dossier note repository.
        /// </summary>
        /// <value>
        /// The dossier note repository.
        /// </value>
        public IDossierNoteRepository DossierNoteRepository => _dossierNoteRepository;

        /// <summary>
        /// Gets the library catalog repository.
        /// </summary>
        /// <value>
        /// The library catalog repository.
        /// </value>
        public ILibraryCatalogRepository LibraryCatalogRepository => _libraryCatalogRepository;

        /// <summary>
        /// Gets the internal content repository.
        /// </summary>
        /// <value>
        /// The internal content repository.
        /// </value>
        public IInternalContentRepository InternalContentRepository => _internalContentRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentUnitOfWork" /> class.
        /// </summary>
        /// <param name="dossierDocRepository">The dossier document repository.</param>
        /// <param name="dossierNoteRepository">The dossier note repository.</param>
        /// <param name="libraryCatalogRepository">The library catalog repository.</param>
        /// <param name="internalContentRepository">The internal content repository.</param>

        public DocumentUnitOfWork(IDossierDocRepository dossierDocRepository, IDossierNoteRepository dossierNoteRepository, ILibraryCatalogRepository libraryCatalogRepository, IInternalContentRepository internalContentRepository)
        {
            _dossierDocRepository = dossierDocRepository;
            _dossierNoteRepository = dossierNoteRepository;
            _libraryCatalogRepository = libraryCatalogRepository;
            _internalContentRepository = internalContentRepository;
        }

        #endregion
    }
}
