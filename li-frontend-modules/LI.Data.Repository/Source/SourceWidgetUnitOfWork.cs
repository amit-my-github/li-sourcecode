using LI.Data.Repository.Company;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Source widget unit of work class
    /// </summary>
    public class SourceWidgetUnitOfWork : ISourceWidgetUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The homepage bronnen repository
        /// </summary>
        private readonly IHomepageBronnenRepository _homepageBronnenRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceWidgetUnitOfWork"/> class.
        /// </summary>
        /// <param name="homepageBronnenRepository">The homepage bronnen repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public SourceWidgetUnitOfWork(IHomepageBronnenRepository homepageBronnenRepository, ICompanyRepository companyRepository, IUserPreferencesRepository userPreferencesRepository, IAppUserRepository appUserRepository)
        {
            _homepageBronnenRepository = homepageBronnenRepository;
            _companyRepository = companyRepository;
            _userPreferencesRepository = userPreferencesRepository;
            _appUserRepository = appUserRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// The company repository.
        /// </summary>
        public ICompanyRepository CompanyRepository
        {
            get { return _companyRepository; }
        }

        /// <summary>
        /// The homepage bronnen repository.
        /// </summary>
        public IHomepageBronnenRepository HomepageBronnenRepository
        {
            get { return _homepageBronnenRepository; }
        }

        /// <summary>
        /// The user preferences repository.
        /// </summary>
        public IUserPreferencesRepository UserPreferencesRepository
        { 
            get { return _userPreferencesRepository; }
        }

        /// <summary>
        /// The application user repository.
        /// </summary>
        public IAppUserRepository AppUserRepository
        {
            get { return _appUserRepository; }
        }

        #endregion
    }
}
