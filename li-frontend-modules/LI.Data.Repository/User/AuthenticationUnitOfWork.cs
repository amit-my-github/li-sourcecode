using LI.Data.Repository.Company;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Authentication unit of work class
    /// </summary>
    /// <seealso cref="IAuthenticationUnitOfWork" />
    public class AuthenticationUnitOfWork : IAuthenticationUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the customer sso details repository.
        /// </summary>
        /// <value>
        /// The customer sso details repository.
        /// </value>
        public ICustomerSsoDetailsRepository CustomerSsoDetailsRepository { get; }

        /// <summary>
        /// Gets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        public ICompanySiteAccessRepository CompanySiteAccessRepository { get; }

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        public IUserPreferencesRepository UserPreferencesRepository { get; }

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        public ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets the customer email suffix repository.
        /// </summary>
        /// <value>
        /// The customer email suffix repository.
        /// </value>
        public ICustomerEmailSuffixRepository CustomerEmailSuffixRepository { get; }

        /// <summary>
        /// Gets the application user extra data repository.
        /// </summary>
        /// <value>
        /// The application user extra data repository.
        /// </value>
        public IAppUserExtraDataRepository AppUserExtraDataRepository { get; }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthenticationUnitOfWork" /> class.
        /// </summary>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="customerSsoDetailsRepository">The customer sso details repository.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="customerEmailSuffixRepository">The customer email suffix repository.</param>
        /// <param name="appUserExtraDataRepository">The application user extra data repository.</param>
        public AuthenticationUnitOfWork(IAppUserRepository appUserRepository, ICustomerSsoDetailsRepository customerSsoDetailsRepository, ICompanySiteAccessRepository companySiteAccessRepository, IUserPreferencesRepository userPreferencesRepository, ICompanyRepository companyRepository, ICustomerEmailSuffixRepository customerEmailSuffixRepository, IAppUserExtraDataRepository appUserExtraDataRepository)
        {
            AppUserRepository = appUserRepository;
            CustomerSsoDetailsRepository = customerSsoDetailsRepository;
            CompanySiteAccessRepository = companySiteAccessRepository;
            UserPreferencesRepository = userPreferencesRepository;
            CompanyRepository = companyRepository;
            CustomerEmailSuffixRepository = customerEmailSuffixRepository;
            AppUserExtraDataRepository = appUserExtraDataRepository;
        }

        #endregion
    }
}
