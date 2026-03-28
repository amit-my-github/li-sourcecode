using LI.Data.Repository.Company;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Access check unit of work class
    /// </summary>
    /// <seealso cref="IDocumentSearcherUnitOfWork" />
    public class DocumentSearcherUnitOfWork : IDocumentSearcherUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The content API publisher access repository
        /// </summary>
        private readonly IContentApiPublisherAccessRepository _contentApiPublisherAccessRepository;

        /// <summary>
        /// The document metadata repository
        /// </summary>
        private readonly IDocumentMetadataRepository _documentMetadataRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentSearcherUnitOfWork" /> class.
        /// </summary>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="contentApiPublisherAccessRepository">The content API publisher access repository.</param>
        /// <param name="documentMetadataRepository">The document metadata repository.</param>
        public DocumentSearcherUnitOfWork(IAppUserRepository appUserRepository, IContentApiPublisherAccessRepository contentApiPublisherAccessRepository, IDocumentMetadataRepository documentMetadataRepository)
        {
            _appUserRepository = appUserRepository;
            _contentApiPublisherAccessRepository = contentApiPublisherAccessRepository;
            _documentMetadataRepository = documentMetadataRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository => _appUserRepository;

        /// <summary>
        /// Gets the content API publisher access repository.
        /// </summary>
        /// <value>
        /// The content API publisher access repository.
        /// </value>
        public IContentApiPublisherAccessRepository ContentApiPublisherAccessRepository => _contentApiPublisherAccessRepository;

        /// <summary>
        /// Gets the document metadata repository.
        /// </summary>
        /// <value>
        /// The document metadata repository.
        /// </value>
        public IDocumentMetadataRepository DocumentMetadataRepository => _documentMetadataRepository;

        #endregion
    }
}
