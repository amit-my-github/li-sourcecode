using LI.Data.Repository.Awareness;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Nps
{
    /// <summary>
    /// Nps Feedback Campaign Unit Of Work class
    /// </summary>
    /// <seealso cref="INpsFeedbackCampaignUnitOfWork" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public class NpsFeedbackCampaignUnitOfWork : INpsFeedbackCampaignUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The nps feedback campaign repository
        /// </summary>
        private readonly INpsFeedbackCampaignRepository _npsFeedbackCampaignRepository;

        /// <summary>
        /// The nps feedback campaign log repository
        /// </summary>
        private readonly INpsFeedbackCampaignLogRepository _npsFeedbackCampaignLogRepository;

        /// <summary>
        /// The application user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The dossier document repository
        /// </summary>
        private readonly IDossierDocRepository _dossierDocRepository;

        /// <summary>
        /// The NPS feedback campaign drivers repository
        /// </summary>
        private readonly INpsFeedbackCampaignDriversRepository _npsFeedbackCampaignDriversRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        /// <summary>
        /// The NPS feedback campaign statistic repository
        /// </summary>
        private readonly INpsFeedbackCampaignStatisticRepository _npsFeedbackCampaignStatisticRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsFeedbackCampaignUnitOfWork"/> class.
        /// </summary>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="npsFeedbackCampaignRepository">The NPS feedback campaign repository.</param>
        /// <param name="npsFeedbackCampaignLogRepository">The NPS feedback campaign log repository.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="dossierDocRepository">The dossier document repository.</param>
        /// <param name="npsFeedbackCampaignDriversRepository">The NPS feedback campaign drivers repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="npsFeedbackCampaignStatisticRepository">The NPS feedback campaign statistic repository.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
        public NpsFeedbackCampaignUnitOfWork(IAppUserRepository appUserRepository, INpsFeedbackCampaignRepository npsFeedbackCampaignRepository, INpsFeedbackCampaignLogRepository npsFeedbackCampaignLogRepository, IAppUserRoleRepository appUserRoleRepository, IAlertRepository alertRepository, IDossierRepository dossierRepository, IDossierDocRepository dossierDocRepository, INpsFeedbackCampaignDriversRepository npsFeedbackCampaignDriversRepository, IUserPreferencesRepository userPreferencesRepository, INpsFeedbackCampaignStatisticRepository npsFeedbackCampaignStatisticRepository)
        {
            _appUserRepository = appUserRepository;
            _npsFeedbackCampaignRepository = npsFeedbackCampaignRepository;
            _npsFeedbackCampaignLogRepository = npsFeedbackCampaignLogRepository;
            _appUserRoleRepository = appUserRoleRepository;
            _alertRepository = alertRepository;
            _dossierRepository = dossierRepository;
            _dossierDocRepository = dossierDocRepository;
            _npsFeedbackCampaignDriversRepository = npsFeedbackCampaignDriversRepository;
            _userPreferencesRepository = userPreferencesRepository;
            _npsFeedbackCampaignStatisticRepository = npsFeedbackCampaignStatisticRepository;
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
        /// Gets the NPS feedback campaign repository.
        /// </summary>
        /// <value>
        /// The NPS feedback campaign repository.
        /// </value>
        public INpsFeedbackCampaignRepository NpsFeedbackCampaignRepository => _npsFeedbackCampaignRepository;

        /// <summary>
        /// Gets the NPS feedback campaign log repository.
        /// </summary>
        /// <value>
        /// The NPS feedback campaign log repository.
        /// </value>
        public INpsFeedbackCampaignLogRepository NpsFeedbackCampaignLogRepository => _npsFeedbackCampaignLogRepository;

        /// <summary>
        /// Gets the application user role repository.
        /// </summary>
        /// <value>
        /// The application user role repository.
        /// </value>
        public IAppUserRoleRepository AppUserRoleRepository => _appUserRoleRepository;

        /// <summary>
        /// Gets the alert repository.
        /// </summary>
        /// <value>
        /// The alert repository.
        /// </value>
        public IAlertRepository AlertRepository => _alertRepository;

        /// <summary>
        /// Gets the dossier repository.
        /// </summary>
        /// <value>
        /// The dossier repository.
        /// </value>
        public IDossierRepository DossierRepository => _dossierRepository;

        /// <summary>
        /// Gets the dossier document repository.
        /// </summary>
        /// <value>
        /// The dossier document repository.
        /// </value>
        public IDossierDocRepository DossierDocRepository => _dossierDocRepository;

        /// <summary>
        /// Gets the NPS feedback campaign drivers repository.
        /// </summary>
        /// <value>
        /// The NPS feedback campaign drivers repository.
        /// </value>
        public INpsFeedbackCampaignDriversRepository NpsFeedbackCampaignDriversRepository => _npsFeedbackCampaignDriversRepository;

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        public IUserPreferencesRepository UserPreferencesRepository => _userPreferencesRepository;

        /// <summary>
        /// Gets the NPS feedback campaign statistic repository.
        /// </summary>
        /// <value>
        /// The NPS feedback campaign statistic repository.
        /// </value>
        public INpsFeedbackCampaignStatisticRepository NpsFeedbackCampaignStatisticRepository => _npsFeedbackCampaignStatisticRepository;   

        #endregion
    }
}
