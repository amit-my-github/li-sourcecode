using LI.Data.Repository.Company;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// News access unit of work class
    /// </summary>
    /// <seealso cref="INewsAccessUnitOfWork" />
    public class NewsAccessUnitOfWork : INewsAccessUnitOfWork
    {
        #region Member variables
        
        /// <summary>
        /// The app user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        /// <summary>
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        /// <summary>
        /// The news security role repository
        /// </summary>
        private readonly INewsSecurityRoleRepository _newsSecurityRoleRepository;

        /// <summary>
        /// The news access code repository
        /// </summary>
        private readonly INewsAccessCodeRepository _newsAccessCodeRepository;

        /// <summary>
        /// The news customer segment repository
        /// </summary>
        private readonly INewsCustomerSegmentRepository _newsCustomerSegmentRepository;

        /// <summary>
        /// The news user mapping repository
        /// </summary>
        private readonly INewsUserMappingRepository _newsUserMappingRepository;
        
        /// <summary>
        /// The news language mapping repository
        /// </summary>
        private readonly INewsLanguageMappingRepository _newsLanguageMappingRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NewsAccessUnitOfWork"/> class.
        /// </summary>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="newsSecurityRoleRepository">The news security role repository.</param>
        /// <param name="newsAccessCodeRepository">The news access code repository.</param>
        /// <param name="newsCustomerSegmentRepository">The news customer segment repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="newsUserMappingRepository">The news user mapping repository.</param>
        /// <param name="newsLanguageMappingRepository">The news language mapping repository.</param>
        public NewsAccessUnitOfWork(IAppUserRoleRepository appUserRoleRepository, ICompanySiteAccessRepository companySiteAccessRepository, INewsSecurityRoleRepository newsSecurityRoleRepository, INewsAccessCodeRepository newsAccessCodeRepository, INewsCustomerSegmentRepository newsCustomerSegmentRepository, IAppUserRepository appUserRepository, INewsUserMappingRepository newsUserMappingRepository, INewsLanguageMappingRepository newsLanguageMappingRepository)
        {
            _appUserRoleRepository = appUserRoleRepository;
            _companySiteAccessRepository = companySiteAccessRepository;
            _newsSecurityRoleRepository = newsSecurityRoleRepository;
            _newsAccessCodeRepository = newsAccessCodeRepository;
            _newsCustomerSegmentRepository = newsCustomerSegmentRepository;
            _appUserRepository = appUserRepository;
            _newsUserMappingRepository = newsUserMappingRepository;
            _newsLanguageMappingRepository = newsLanguageMappingRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// The application user role repository.
        /// </summary>
        public IAppUserRoleRepository AppUserRoleRepository
        {
            get { return _appUserRoleRepository; }
        }

        /// <summary>
        /// The company site access repository.
        /// </summary>
        public ICompanySiteAccessRepository CompanySiteAccessRepository
        {
            get { return _companySiteAccessRepository; }
        }

        /// <summary>
        /// The news access code repository.
        /// </summary>
        public INewsAccessCodeRepository NewsAccessCodeRepository
        {
            get { return _newsAccessCodeRepository; }
        }
        
        /// <summary>
        /// The news security role repository.
        /// </summary>
        public INewsSecurityRoleRepository NewsSecurityRoleRepository
        {
            get { return _newsSecurityRoleRepository; }
        }

        /// <summary>
        /// The news customer segment repository.
        /// </summary>
        public INewsCustomerSegmentRepository NewsCustomerSegmentRepository
        {
            get { return _newsCustomerSegmentRepository; }
        }

        /// <summary>
        /// Gets the news user mapping repository.
        /// </summary>
        /// <value>
        /// The news user mapping repository.
        /// </value>
        public INewsUserMappingRepository NewsUserMappingRepository
        {
            get { return _newsUserMappingRepository; }
        }

        /// <summary>
        /// Gets the news language mapping repository.
        /// </summary>
        /// <value>
        /// The news language mapping repository.
        /// </value>
        public INewsLanguageMappingRepository NewsLanguageMappingRepository
        {
            get { return _newsLanguageMappingRepository; }
        }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository
        {
            get { return _appUserRepository; }
        }

        #endregion
    }
}