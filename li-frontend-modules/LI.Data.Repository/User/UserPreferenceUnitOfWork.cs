using LI.Data.Repository.Company;
using LI.Data.Repository.Content;
using LI.Data.Repository.PersonalHomepage;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// User preference unit of work class.
    /// </summary>
    public class UserPreferenceUnitOfWork : IUserPreferenceUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The content repository
        /// </summary>
        private readonly IContentRepository _contentRepository;

        /// <summary>
        /// The customer sso details repository
        /// </summary>
        private readonly ICustomerSsoDetailsRepository _customerSsoDetailsRepository;

        /// <summary>
        /// The customer email suffix repository
        /// </summary>
        private readonly ICustomerEmailSuffixRepository _customerEmailSuffixRepository;

        /// <summary>
        /// The homepage awareness repository
        /// </summary>
        private readonly IHomepageAwarenessRepository _homepageAwarenessRepository;

        /// <summary>
        /// The homepage dossier repository
        /// </summary>
        private readonly IHomepageDossierRepository _homepageDossierRepository;

        /// <summary>
        /// The homepage bronnen repository
        /// </summary>
        private readonly IHomepageBronnenRepository _homepageBronnenRepository;

        #endregion

        #region Properties 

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
        /// Gets the content repository.
        /// </summary>
        /// <value>
        /// The content repository.
        /// </value>
        public IContentRepository ContentRepository
        {
            get { return _contentRepository; }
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
        /// Gets the customer email suffix repository.
        /// </summary>
        /// <value>
        /// The customer email suffix repository.
        /// </value>
        public ICustomerEmailSuffixRepository CustomerEmailSuffixRepository
        {
            get { return _customerEmailSuffixRepository; }
        }

        /// <summary>
        /// Gets the homepage awareness repository.
        /// </summary>
        /// <value>
        /// The homepage awareness repository.
        /// </value>
        public IHomepageAwarenessRepository HomepageAwarenessRepository
        {
            get { return _homepageAwarenessRepository; }
        }

        /// <summary>
        /// Gets the homepage dossier repository.
        /// </summary>
        /// <value>
        /// The homepage dossier repository.
        /// </value>
        public IHomepageDossierRepository HomepageDossierRepository
        {
            get { return _homepageDossierRepository; }
        }

        /// <summary>
        /// Gets the homepage bronnen repository.
        /// </summary>
        /// <value>
        /// The homepage bronnen repository.
        /// </value>
        public IHomepageBronnenRepository HomepageBronnenRepository
        {
            get { return _homepageBronnenRepository; }
        }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserPreferenceUnitOfWork" /> class.
        /// </summary>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="contentRepository">The content repository.</param>
        /// <param name="customerSsoDetailsRepository">The customer sso details repository.</param>
        /// <param name="customerEmailSuffixRepository">The customer email suffix repository.</param>
        /// <param name="homepageAwarenessRepository">The homepage awareness repository.</param>
        /// <param name="homepageDossierRepository">The homepage dossier repository.</param>
        /// <param name="homepageBronnenRepository">The homepage bronnen repository.</param>
        public UserPreferenceUnitOfWork(IUserPreferencesRepository userPreferencesRepository, IAppUserRepository appUserRepository, IContentRepository contentRepository, ICustomerSsoDetailsRepository customerSsoDetailsRepository, ICustomerEmailSuffixRepository customerEmailSuffixRepository, IHomepageAwarenessRepository homepageAwarenessRepository, IHomepageDossierRepository homepageDossierRepository, IHomepageBronnenRepository homepageBronnenRepository)
        {
            _userPreferencesRepository = userPreferencesRepository;
            _appUserRepository = appUserRepository;
            _contentRepository = contentRepository;
            _customerSsoDetailsRepository = customerSsoDetailsRepository;
            _customerEmailSuffixRepository = customerEmailSuffixRepository;
            _homepageAwarenessRepository = homepageAwarenessRepository;
            _homepageDossierRepository = homepageDossierRepository;
            _homepageBronnenRepository = homepageBronnenRepository;
        }

        #endregion
    }
}
