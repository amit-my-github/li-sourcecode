using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Alert sender unit of work class
    /// </summary>
    /// <seealso cref="IAlertSenderUnitOfWork" />
    public class AlertSenderUnitOfWork : IAlertSenderUnitOfWork
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertSenderUnitOfWork"/> class.
        /// </summary>
        /// <param name="dossierDocRepository">The dossier document repository.</param>
        /// <param name="dossierNoteRepository">The dossier note repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="dossierHeaderRepository">The dossier header repository.</param>
        /// <param name="awarenessSentRepository">The awareness sent repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        public AlertSenderUnitOfWork(IDossierDocRepository dossierDocRepository, IDossierNoteRepository dossierNoteRepository, IAppUserRepository appUserRepository, IDossierHeaderRepository dossierHeaderRepository, IAwarenessSentRepository awarenessSentRepository, IUserPreferencesRepository userPreferencesRepository, ICompanyRepository companyRepository)
        {
            DossierDocRepository = dossierDocRepository;
            DossierNoteRepository = dossierNoteRepository;
            AppUserRepository = appUserRepository;
            DossierHeaderRepository = dossierHeaderRepository;
            AwarenessSentRepository = awarenessSentRepository;
            UserPreferencesRepository = userPreferencesRepository;
            CompanyRepository = companyRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the dossier document repository.
        /// </summary>
        /// <value>
        /// The dossier document repository.
        /// </value>
        public IDossierDocRepository DossierDocRepository { get; }

        /// <summary>
        /// Gets the dossier note repository.
        /// </summary>
        /// <value>
        /// The dossier note repository.
        /// </value>
        public IDossierNoteRepository DossierNoteRepository { get; }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the dossier header repository.
        /// </summary>
        /// <value>
        /// The dossier header repository.
        /// </value>
        public IDossierHeaderRepository DossierHeaderRepository { get; }

        /// <summary>
        /// Gets the awareness sent repository.
        /// </summary>
        /// <value>
        /// The awareness sent repository.
        /// </value>
        public IAwarenessSentRepository AwarenessSentRepository { get; }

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

        #endregion
    }
}
