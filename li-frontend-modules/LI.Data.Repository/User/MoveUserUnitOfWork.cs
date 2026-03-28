using LI.Data.Repository.Company;
using LI.Data.Repository.Settings;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Move user unit of work class
    /// </summary>
    public class MoveUserUnitOfWork : IMoveUserUnitOfWork
    {
        #region Member Variables

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The access rights details repository
        /// </summary>
        private readonly IAccessRightsDetailsRepository _accessRightsDetailsRepository;

        /// <summary>
        /// The user access repository
        /// </summary>
        private readonly IUserAccessRepository _userAccessRepository;

        /// <summary>
        /// The feature user access repository
        /// </summary>
        private readonly IFeatureUserAccessRepository _featureUserAccessRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        /// <summary>
        /// The company language access repository
        /// </summary>
        private readonly ICompanyLanguageAccessRepository _companyLanguageAccessRepository;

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
        /// Gets the access rights details repository.
        /// </summary>
        /// <value>
        /// The access rights details repository.
        /// </value>
        public IAccessRightsDetailsRepository AccessRightsDetailsRepository
        {
            get { return _accessRightsDetailsRepository; }
        }

        /// <summary>
        /// Gets the user access repository.
        /// </summary>
        /// <value>
        /// The user access repository.
        /// </value>
        public IUserAccessRepository UserAccessRepository
        {
            get { return _userAccessRepository; }
        }

        /// <summary>
        /// Gets the feature user access repository.
        /// </summary>
        /// <value>
        /// The feature user access repository.
        /// </value>
        public IFeatureUserAccessRepository FeatureUserAccessRepository
        {
            get { return _featureUserAccessRepository; }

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
        /// Gets the company language access repository.
        /// </summary>
        /// <value>
        /// The company language access repository.
        /// </value>
        public ICompanyLanguageAccessRepository CompanyLanguageAccessRepository
        {
            get { return _companyLanguageAccessRepository; }
        }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MoveUserUnitOfWork" /> class.
        /// </summary>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="accessRightsDetailsRepository">The access rights details repository.</param>
        /// <param name="userAccessRepository">The user access repository.</param>
        /// <param name="featureUserAccessRepository">The feature user access repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="companyLanguageAccessRepository">The company language access repository.</param>
        public MoveUserUnitOfWork(IAppUserRepository appUserRepository, ICompanyRepository companyRepository, IAccessRightsDetailsRepository accessRightsDetailsRepository, IUserAccessRepository userAccessRepository, IFeatureUserAccessRepository featureUserAccessRepository, IUserPreferencesRepository userPreferencesRepository, ICompanyLanguageAccessRepository companyLanguageAccessRepository)
        {
            _appUserRepository = appUserRepository;
            _companyRepository = companyRepository;
            _accessRightsDetailsRepository = accessRightsDetailsRepository;
            _userAccessRepository = userAccessRepository;
            _featureUserAccessRepository = featureUserAccessRepository;
            _userPreferencesRepository = userPreferencesRepository;
            _companyLanguageAccessRepository = companyLanguageAccessRepository;
        }

        #endregion
    }
}
