using LI.Data.Repository.Awareness;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Awareness widget unit of work class
    /// </summary>
    public class AwarenessWidgetUnitOfWork : IAwarenessWidgetUnitOfWork
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AwarenessWidgetUnitOfWork" /> class.
        /// </summary>
        /// <param name="homepageAwarenessRepository">The homepage awareness repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="awarenessSentRepository">The awareness sent repository.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public AwarenessWidgetUnitOfWork(IHomepageAwarenessRepository homepageAwarenessRepository, IUserPreferencesRepository userPreferencesRepository, IAlertRepository alertRepository, IAwarenessSentRepository awarenessSentRepository, IDossierRepository dossierRepository, IAppUserRepository appUserRepository)
        {
            HomepageAwarenessRepository = homepageAwarenessRepository;
            UserPreferencesRepository = userPreferencesRepository;
            AwarenessSentRepository = awarenessSentRepository;
            AlertRepository = alertRepository;
            DossierRepository = dossierRepository;
            AppUserRepository = appUserRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the homepage awareness repository.
        /// </summary>
        /// <value>
        /// The homepage awareness repository.
        /// </value>
        public IHomepageAwarenessRepository HomepageAwarenessRepository { get; }

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        public IUserPreferencesRepository UserPreferencesRepository { get; }

        /// <summary>
        /// Gets the alert repository.
        /// </summary>
        /// <value>
        /// The alert repository.
        /// </value>
        public IAlertRepository AlertRepository { get; }

        /// <summary>
        /// Gets the awareness sent repository.
        /// </summary>
        /// <value>
        /// The awareness sent repository.
        /// </value>
        public IAwarenessSentRepository AwarenessSentRepository { get; }

        /// <summary>
        /// Gets the dossier repository.
        /// </summary>
        /// <value>
        /// The dossier repository.
        /// </value>
        public IDossierRepository DossierRepository { get; }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository { get; }

        #endregion
    }
}