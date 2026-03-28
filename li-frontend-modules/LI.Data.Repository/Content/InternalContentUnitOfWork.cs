using LI.Data.Repository.Company;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Internal content unit of work class
    /// </summary>
    /// <seealso cref="IInternalContentUnitOfWork" />
    public class InternalContentUnitOfWork : IInternalContentUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The internal content repository
        /// </summary>
        private readonly IInternalContentRepository _internalContentRepository;

        /// <summary>
        /// Up internal content author repository
        /// </summary>
        private readonly IInternalContentAuthorRepository _internalContentAuthorRepository;

        /// <summary>
        /// The internal content keyword repository
        /// </summary>
        private readonly IInternalContentKeywordRepository _internalContentKeywordRepository;

        /// <summary>
        /// The internal content law area repository
        /// </summary>
        private readonly IInternalContentLawAreaRepository _internalContentLawAreaRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="InternalContentUnitOfWork" /> class.
        /// </summary>
        /// <param name="internalContentRepository">The internal content repository.</param>
        /// <param name="internalContentAuthorRepository">The internal content author repository.</param>
        /// <param name="internalContentKeywordRepository">The internal content keyword repository.</param>
        /// <param name="internalContentLawAreaRepository">The internal content law area repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        public InternalContentUnitOfWork(IInternalContentRepository internalContentRepository, IInternalContentAuthorRepository internalContentAuthorRepository, IInternalContentKeywordRepository internalContentKeywordRepository, IInternalContentLawAreaRepository internalContentLawAreaRepository, IAppUserRepository appUserRepository, ICompanyRepository companyRepository)
        {
            _internalContentRepository = internalContentRepository;
            _internalContentAuthorRepository = internalContentAuthorRepository;
            _internalContentKeywordRepository = internalContentKeywordRepository;
            _internalContentLawAreaRepository = internalContentLawAreaRepository;
            _appUserRepository = appUserRepository;
            _companyRepository = companyRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the internal content repository.
        /// </summary>
        /// <value>
        /// The internal content repository.
        /// </value>
        public IInternalContentRepository InternalContentRepository => _internalContentRepository;

        /// <summary>
        /// Gets the internal content author repository.
        /// </summary>
        /// <value>
        /// The internal content author repository.
        /// </value>
        public IInternalContentAuthorRepository InternalContentAuthorRepository => _internalContentAuthorRepository;

        /// <summary>
        /// Gets the internal content keyword repository.
        /// </summary>
        /// <value>
        /// The internal content keyword repository.
        /// </value>
        public IInternalContentKeywordRepository InternalContentKeywordRepository => _internalContentKeywordRepository;

        /// <summary>
        /// Gets the internal content law area repository.
        /// </summary>
        /// <value>
        /// The internal content law area repository.
        /// </value>
        public IInternalContentLawAreaRepository InternalContentLawAreaRepository => _internalContentLawAreaRepository;

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository => _appUserRepository;

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        public ICompanyRepository CompanyRepository => _companyRepository;

        #endregion
    }
}
