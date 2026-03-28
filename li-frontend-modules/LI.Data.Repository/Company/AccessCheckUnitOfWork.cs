using LI.Data.Repository.User;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Access check unit of work class
    /// </summary>
    /// <seealso cref="IAccessCheckUnitOfWork" />
    public class AccessCheckUnitOfWork : IAccessCheckUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The content API white-listed ip address repository
        /// </summary>
        private readonly IContentApiWhitelistedIpAddressRepository _contentApiWhitelistedIpAddressRepository;

        /// <summary>
        /// The content API publisher access repository
        /// </summary>
        private readonly IContentApiPublisherAccessRepository _contentApiPublisherAccessRepository;

        /// <summary>
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessCheckUnitOfWork" /> class.
        /// </summary>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="contentApiWhitelistedIpAddressRepository">The content API white-listed ip address repository.</param>
        /// <param name="contentApiPublisherAccessRepository">The content API publisher access repository.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        public AccessCheckUnitOfWork(IAppUserRepository appUserRepository, ICompanyRepository companyRepository, IContentApiWhitelistedIpAddressRepository contentApiWhitelistedIpAddressRepository, IContentApiPublisherAccessRepository contentApiPublisherAccessRepository, ICompanySiteAccessRepository companySiteAccessRepository, IUserPreferencesRepository userPreferencesRepository)
        {
            _appUserRepository = appUserRepository;
            _companyRepository = companyRepository;
            _contentApiWhitelistedIpAddressRepository = contentApiWhitelistedIpAddressRepository;
            _contentApiPublisherAccessRepository = contentApiPublisherAccessRepository;
            _companySiteAccessRepository = companySiteAccessRepository;
            _userPreferencesRepository = userPreferencesRepository;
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
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        public ICompanyRepository CompanyRepository => _companyRepository;

        /// <summary>
        /// Gets the content API whitelisted ip address repository.
        /// </summary>
        /// <value>
        /// The content API whitelisted ip address repository.
        /// </value>
        public IContentApiWhitelistedIpAddressRepository ContentApiWhitelistedIpAddressRepository => _contentApiWhitelistedIpAddressRepository;
        /// <summary>
        /// Gets the content API publisher access repository.
        /// </summary>
        /// <value>
        /// The content API publisher access repository.
        /// </value>
        public IContentApiPublisherAccessRepository ContentApiPublisherAccessRepository => _contentApiPublisherAccessRepository;

        /// <summary>
        /// Gets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        public ICompanySiteAccessRepository CompanySiteAccessRepository => _companySiteAccessRepository;

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        public IUserPreferencesRepository UserPreferencesRepository => _userPreferencesRepository;

        #endregion
    }
}
