using LI.Data.Repository.Company;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Publisher sso authentication unit of work class
    /// </summary>
    public class PublisherSsoAuthenticationUnitOfWork : RepositoryBase, IPublisherSsoAuthenticationUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The company sso repository
        /// </summary>
        private readonly ICompanySsoRepository _companySsoRepository;

        /// <summary>
        /// The company sso saml data repository
        /// </summary>
        private readonly ICompanySsoSamlDataRepository _companySsoSamlDataRepository;

        /// <summary>
        /// The sso saml data repository
        /// </summary>
        private readonly ISsoSamlDataRepository _ssoSamlDataRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherSsoAuthenticationUnitOfWork"/> class.
        /// </summary>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="companySsoRepository">The company sso repository.</param>
        /// <param name="companySsoSamlDataRepository">The company sso saml data repository.</param>
        /// <param name="ssoSamlDataRepository">The sso saml data repository.</param>
        public PublisherSsoAuthenticationUnitOfWork(IAppUserRepository appUserRepository, ICompanySsoRepository companySsoRepository, ICompanySsoSamlDataRepository companySsoSamlDataRepository, ISsoSamlDataRepository ssoSamlDataRepository)
        {
            _appUserRepository = appUserRepository;
            _companySsoRepository = companySsoRepository;
            _companySsoSamlDataRepository = companySsoSamlDataRepository;
            _ssoSamlDataRepository = ssoSamlDataRepository;
        }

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
        /// Gets the company sso repository.
        /// </summary>
        /// <value>
        /// The company sso repository.
        /// </value>
        public ICompanySsoRepository CompanySsoRepository
        {
            get { return _companySsoRepository; }
        }

        /// <summary>
        /// Gets the company sso saml data repository.
        /// </summary>
        /// <value>
        /// The company sso saml data repository.
        /// </value>
        public ICompanySsoSamlDataRepository CompanySsoSamlDataRepository
        {
            get { return _companySsoSamlDataRepository; }
        }

        /// <summary>
        /// Gets the sso saml data repository.
        /// </summary>
        /// <value>
        /// The sso saml data repository.
        /// </value>
        public ISsoSamlDataRepository SsoSamlDataRepository
        {
            get { return _ssoSamlDataRepository; }
        }

        /// <summary>
        /// Sets the database connection string.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        public void SetDatabaseConnectionString(string connectionString)
        {
            AppUserRepository.ConnectionString = connectionString;
            CompanySsoRepository.ConnectionString = connectionString;
            CompanySsoSamlDataRepository.ConnectionString = connectionString;
            SsoSamlDataRepository.ConnectionString = connectionString;
        }

        #endregion
    }
}
