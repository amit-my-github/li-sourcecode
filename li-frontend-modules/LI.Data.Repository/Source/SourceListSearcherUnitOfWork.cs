using LI.Data.Repository.Awareness;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Source list searcher unit of work class
    /// </summary>
    /// <seealso cref="ISourceListSearcherUnitOfWork" />
    public class SourceListSearcherUnitOfWork : ISourceListSearcherUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The shared alert repository
        /// </summary>
        private readonly ISharedAlertRepository _sharedAlertRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceListSearcherUnitOfWork"/> class.
        /// </summary>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="sharedAlertRepository">The shared alert repository.</param>
        public SourceListSearcherUnitOfWork(IAppUserRepository appUserRepository, IAlertRepository alertRepository, ISharedAlertRepository sharedAlertRepository)
        {
            _appUserRepository = appUserRepository;
            _alertRepository = alertRepository;
            _sharedAlertRepository = sharedAlertRepository;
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
        /// Gets the shared alert repository.
        /// </summary>
        /// <value>
        /// The shared alert repository.
        /// </value>
        public ISharedAlertRepository SharedAlertRepository
        {
            get { return _sharedAlertRepository; }
        }

        #endregion
    }
}
