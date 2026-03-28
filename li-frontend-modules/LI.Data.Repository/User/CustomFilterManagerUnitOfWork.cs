using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Custom filter manager unit of work class
    /// </summary>
    /// <seealso cref="ICustomFilterManagerUnitOfWork" />
    public class CustomFilterManagerUnitOfWork : ICustomFilterManagerUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The homepage awareness repository
        /// </summary>
        private readonly IHomepageAwarenessRepository _homepageAwarenessRepository;

        /// <summary>
        /// The homepage template awareness repository
        /// </summary>
        private readonly IHomepageTemplateAwarenessRepository _homepageTemplateAwarenessRepository;

        /// <summary>
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        /// <summary>
        /// The pre selection profiles repository
        /// </summary>
        private readonly IPreSelectionProfilesRepository _preSelectionProfilesRepository;

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The share pre selection profiles repository
        /// </summary>
        private readonly ISharePreSelectionProfilesRepository _sharePreSelectionProfilesRepository;

        /// <summary>
        /// The share pre selection profile department repository
        /// </summary>
        private readonly ISharePreSelectionProfileDepartmentRepository _sharePreSelectionProfileDepartmentRepository;

        /// <summary>
        /// The alert preselection profile mapping repository
        /// </summary>
        private readonly IAlertPreSelectionProfileMappingRepository _alertPreselectionProfileMappingRepository;

        /// <summary>
        /// The pre selection profile repository
        /// </summary>
        private readonly ISharePreSelectionProfileRepository _sharePreSelectionProfileRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The pre selection profile group repository
        /// </summary>
        private readonly IPreSelectionProfileGroupRepository _preSelectionProfileGroupRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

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
        /// Gets the pre selection profile group repository.
        /// </summary>
        /// <value>
        /// The pre selection profile group repository.
        /// </value>
        public IPreSelectionProfileGroupRepository PreSelectionProfileGroupRepository
        {
            get { return _preSelectionProfileGroupRepository; }
        }

        /// <summary>
        /// The application user repository
        /// </summary>
        public IAppUserRepository AppUserRepository
        {
            get { return _appUserRepository; }
        }

        /// <summary>
        /// The company repository
        /// </summary>
        public ICompanyRepository CompanyRepository
        {
            get { return _companyRepository; }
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
        /// Gets the homepage template awareness repository.
        /// </summary>
        /// <value>
        /// The homepage template awareness repository.
        /// </value>
        public IHomepageTemplateAwarenessRepository HomepageTemplateAwarenessRepository
        {
            get { return _homepageTemplateAwarenessRepository; }
        }

        /// <summary>
        /// Gets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        public ICompanySiteAccessRepository CompanySiteAccessRepository
        {
            get { return _companySiteAccessRepository; }
        }

        /// <summary>
        /// Gets the pre selection profiles repository.
        /// </summary>
        /// <value>
        /// The pre selection profiles repository.
        /// </value>
        public IPreSelectionProfilesRepository PreSelectionProfilesRepository
        {
            get { return _preSelectionProfilesRepository; }
        }

        /// <summary>
        /// Gets the alert repository.
        /// </summary>
        /// <value>
        /// The alert repository.
        /// </value>
        public IAlertRepository AlertRepository
        {
            get { return _alertRepository; }
        }

        /// <summary>
        /// Gets the share pre selection profiles repository.
        /// </summary>
        /// <value>
        /// The share pre selection profiles repository.
        /// </value>
        public ISharePreSelectionProfilesRepository SharePreSelectionProfilesRepository
        {
            get { return _sharePreSelectionProfilesRepository; }
        }

        /// <summary>
        /// Gets the share pre selection profile department repository.
        /// </summary>
        /// <value>
        /// The share pre selection profile department repository.
        /// </value>
        public ISharePreSelectionProfileDepartmentRepository SharePreSelectionProfileDepartmentRepository
        {
            get { return _sharePreSelectionProfileDepartmentRepository; }
        }

        /// <summary>
        /// Gets the alert pre selection profile mapping repository.
        /// </summary>
        /// <value>
        /// The alert pre selection profile mapping repository.
        /// </value>
        public IAlertPreSelectionProfileMappingRepository AlertPreSelectionProfileMappingRepository
        {
            get { return _alertPreselectionProfileMappingRepository; }

        }

        /// <summary>
        /// Gets the share pre selection profile repository.
        /// </summary>
        /// <value>
        /// The share pre selection profile repository.
        /// </value>
        public ISharePreSelectionProfileRepository SharePreSelectionProfileRepository
        {
            get { return _sharePreSelectionProfileRepository; }
        }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterManagerUnitOfWork"/> class.
        /// </summary>
        /// <param name="homepageAwarenessRepository">The homepage awareness repository.</param>
        /// <param name="homepageTemplateAwarenessRepository">The homepage template awareness repository.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="preSelectionProfilesRepository">The pre selection profiles repository.</param>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="sharePreSelectionProfilesRepository">The share pre selection profiles repository.</param>
        /// <param name="sharePreSelectionProfileDepartmentRepository">The share pre selection profile department repository.</param>
        /// <param name="alertPreSelectionProfileMappingRepository">The alert pre selection profile mapping repository.</param>
        /// <param name="sharePreSelectionProfileRepository">The share pre selection profile repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="preSelectionProfileGroupRepository">The pre selection profile group repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        public CustomFilterManagerUnitOfWork(IHomepageAwarenessRepository homepageAwarenessRepository, IHomepageTemplateAwarenessRepository homepageTemplateAwarenessRepository, ICompanySiteAccessRepository companySiteAccessRepository, IPreSelectionProfilesRepository preSelectionProfilesRepository, IAlertRepository alertRepository, ISharePreSelectionProfilesRepository sharePreSelectionProfilesRepository, ISharePreSelectionProfileDepartmentRepository sharePreSelectionProfileDepartmentRepository, IAlertPreSelectionProfileMappingRepository alertPreSelectionProfileMappingRepository, ISharePreSelectionProfileRepository sharePreSelectionProfileRepository, ICompanyRepository companyRepository, IAppUserRepository appUserRepository, IPreSelectionProfileGroupRepository preSelectionProfileGroupRepository, IUserPreferencesRepository userPreferencesRepository)
        {
            _homepageAwarenessRepository = homepageAwarenessRepository;
            _homepageTemplateAwarenessRepository = homepageTemplateAwarenessRepository;
            _companySiteAccessRepository = companySiteAccessRepository;
            _preSelectionProfilesRepository = preSelectionProfilesRepository;
            _alertRepository = alertRepository;
            _sharePreSelectionProfilesRepository = sharePreSelectionProfilesRepository;
            _sharePreSelectionProfileDepartmentRepository = sharePreSelectionProfileDepartmentRepository;
            _alertPreselectionProfileMappingRepository = alertPreSelectionProfileMappingRepository;
            _sharePreSelectionProfileRepository = sharePreSelectionProfileRepository;
            _companyRepository = companyRepository;
            _appUserRepository = appUserRepository;
            _preSelectionProfileGroupRepository = preSelectionProfileGroupRepository;
            _userPreferencesRepository = userPreferencesRepository;
        }

        #endregion

    }
}
