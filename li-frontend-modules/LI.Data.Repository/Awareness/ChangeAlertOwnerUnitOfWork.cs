using LI.Data.Repository.User;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Change alert owner unit of work class
    /// </summary>
    public class ChangeAlertOwnerUnitOfWork : IChangeAlertOwnerUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The alert repository.
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The app user repository.
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The shared alert repository.
        /// </summary>
        private readonly ISharedAlertRepository _sharedAlertRepository;

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        /// <summary>
        /// The application user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeAlertOwnerUnitOfWork" /> class.
        /// </summary>
        /// <param name="alertRepository">The alert repository class.</param>
        /// <param name="appUserRepository">The app user repository class.</param>
        /// <param name="sharedAlertRepository">The shared alert class.</param>
        /// <param name="userPreferencesRepository">The shared userPreferencesRepository class.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        public ChangeAlertOwnerUnitOfWork(IAlertRepository alertRepository, IAppUserRepository appUserRepository, ISharedAlertRepository sharedAlertRepository, IUserPreferencesRepository userPreferencesRepository, IAppUserRoleRepository appUserRoleRepository)
        {
            _appUserRepository = appUserRepository;
            _alertRepository = alertRepository;
            _sharedAlertRepository = sharedAlertRepository;
            _userPreferencesRepository = userPreferencesRepository;
            _appUserRoleRepository = appUserRoleRepository;
        }

       #endregion

        #region Properties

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
        /// Gets the appUser repository.
        /// </summary>
        /// <value>
        /// The appUser repository.
        /// </value>
        public IAppUserRepository AppUserRepository
        {
            get { return _appUserRepository; }
        }

        /// <summary>
        /// Gets the Shared alert repository.
        /// </summary>
        /// <value>
        /// The shared alert repository.
        /// </value>
        public ISharedAlertRepository SharedAlertRepository
        {
            get { return _sharedAlertRepository; }
        }

        /// <summary>
        /// Gets the User Preferences repository.
        /// </summary>
        /// <value>
        /// The User Preferences repository.
        /// </value>
        public IUserPreferencesRepository UserPreferencesRepository
        {
            get { return _userPreferencesRepository; }
        }

        /// <summary>
        /// Gets the application user role repository.
        /// </summary>
        /// <value>
        /// The application user role repository.
        /// </value>
        public IAppUserRoleRepository AppUserRoleRepository => _appUserRoleRepository;

        #endregion
    }
}