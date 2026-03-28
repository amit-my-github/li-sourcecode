using LI.Data.Repository.Company;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// User management unit of work class
    /// </summary>
    public class UserManagementUnitOfWork : IUserManagementUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The customer sso details repository
        /// </summary>
        private readonly ICustomerSsoDetailsRepository _customerSsoDetailsRepository;
        
        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The app user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        /// <summary>
        /// The self service email suffix repository
        /// </summary>
        private readonly ISelfServiceEmailSuffixRepository _selfServiceEmailSuffixRepository;

        /// <summary>
        /// The customer segment repository
        /// </summary>
        private readonly ICustomerSegmentRepository _customerSegmentRepository;

        /// <summary>
        /// The company site accesses repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessesRepository;

        /// <summary>
        /// The search result email history repository
        /// </summary>
        private readonly ISearchResultEmailHistoryRepository _searchResultEmailHistoryRepository;

        /// <summary>
        /// The user field repository
        /// </summary>
        private readonly IUserFieldRepository _userFieldRepository;

        /// <summary>
        /// The user professional role repository
        /// </summary>
        private readonly IUserProfessionalRoleRepository _userProfessionalRoleRepository;

        #endregion

        #region Properties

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

        /// <summary>
        /// Gets the customer sso details repository.
        /// </summary>
        /// <value>
        /// The customer sso details repository.
        /// </value>
        public ICustomerSsoDetailsRepository CustomerSsoDetailsRepository
        {
            get { return _customerSsoDetailsRepository; }
        }

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        public ICompanyRepository CompanyRepository
        {
            get { return _companyRepository; }
        }

        /// <summary>
        /// Gets the application user role repository.
        /// </summary>
        /// <value>
        /// The application user role repository.
        /// </value>
        public IAppUserRoleRepository AppUserRoleRepository
        {
            get { return _appUserRoleRepository; }
        }

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        public IUserPreferencesRepository UserPreferencesRepository
        {
            get { return _userPreferencesRepository; }
        }

        /// <summary>
        /// Gets the self service email suffix repository.
        /// </summary>
        /// <value>
        /// The self service email suffix repository.
        /// </value>
        public ISelfServiceEmailSuffixRepository SelfServiceEmailSuffixRepository
        {
            get { return _selfServiceEmailSuffixRepository; }
        }

        /// <summary>
        /// Gets the customer segment repository.
        /// </summary>
        /// <value>
        /// The customer segment repository.
        /// </value>
        public ICustomerSegmentRepository CustomerSegmentRepository
        {
            get { return _customerSegmentRepository; }
        }

        /// <summary>
        /// Gets the company site accesses repository.
        /// </summary>
        /// <value>
        /// The company site accesses repository.
        /// </value>
        public ICompanySiteAccessRepository CompanySiteAccessesRepository
        {
            get { return _companySiteAccessesRepository; }
        }

        /// <summary>
        /// Gets the search result email history repository.
        /// </summary>
        /// <value>
        /// The search result email history repository.
        /// </value>
        public ISearchResultEmailHistoryRepository SearchResultEmailHistoryRepository
        {
            get { return _searchResultEmailHistoryRepository; }
        }

        /// <summary>
        /// Gets the user field repository.
        /// </summary>
        /// <value>
        /// The user field repository.
        /// </value>
        public IUserFieldRepository UserFieldRepository
        {
            get { return _userFieldRepository; }
        }

        /// <summary>
        /// Gets the user professional role repository.
        /// </summary>
        /// <value>
        /// The user professional role repository.
        /// </value>
        public IUserProfessionalRoleRepository UserProfessionalRoleRepository
        {
            get { return _userProfessionalRoleRepository; }
        }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserManagementUnitOfWork" /> class.
        /// </summary>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="customerSsoDetailsRepository">The customer sso details repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="selfServiceEmailSuffixRepository">The self service email suffix repository.</param>
        /// <param name="customerSegmentRepository">The customer segment repository.</param>
        /// <param name="companySiteAccessesRepository">The company site accesses repository.</param>
        /// <param name="searchResultEmailHistoryRepository">The search result email history repository.</param>
        /// <param name="userFieldRepository">The user field repository.</param>
        /// <param name="userProfessionalRoleRepository">The user professional role repository.</param>
        public UserManagementUnitOfWork(IAppUserRepository appUserRepository, ICustomerSsoDetailsRepository customerSsoDetailsRepository, ICompanyRepository companyRepository, IAppUserRoleRepository appUserRoleRepository, IUserPreferencesRepository userPreferencesRepository, ISelfServiceEmailSuffixRepository selfServiceEmailSuffixRepository, ICustomerSegmentRepository customerSegmentRepository, ICompanySiteAccessRepository companySiteAccessesRepository, ISearchResultEmailHistoryRepository searchResultEmailHistoryRepository, IUserFieldRepository userFieldRepository, IUserProfessionalRoleRepository userProfessionalRoleRepository)
        {
            _appUserRepository = appUserRepository;
            _customerSsoDetailsRepository = customerSsoDetailsRepository;
            _companyRepository = companyRepository;
            _appUserRoleRepository = appUserRoleRepository;
            _userPreferencesRepository = userPreferencesRepository;
            _selfServiceEmailSuffixRepository = selfServiceEmailSuffixRepository;
            _customerSegmentRepository = customerSegmentRepository;
            _companySiteAccessesRepository = companySiteAccessesRepository;
            _searchResultEmailHistoryRepository = searchResultEmailHistoryRepository;
            _userFieldRepository = userFieldRepository;
            _userProfessionalRoleRepository = userProfessionalRoleRepository;
        }

        #endregion
    }
}
