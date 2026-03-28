using LI.Data.Repository.Company;
using LI.Data.Repository.Settings;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Activate user account unit of work class
    /// </summary>
    /// <seealso cref="IActivateUserAccountUnitOfWork" />
    public class ActivateUserAccountUnitOfWork : IActivateUserAccountUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        /// <summary>
        /// The batch job repository
        /// </summary>
        private readonly IBatchJobRepository _batchJobRepository;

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
        /// Gets the batch job repository.
        /// </summary>
        /// <value>
        /// The batch job repository.
        /// </value>
        public IBatchJobRepository BatchJobRepository
        {
            get { return _batchJobRepository; }
        }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ActivateUserAccountUnitOfWork" /> class.
        /// </summary>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="batchJobRepository">The batch job repository.</param>
        public ActivateUserAccountUnitOfWork(IAppUserRepository appUserRepository, ICompanySiteAccessRepository companySiteAccessRepository, IBatchJobRepository batchJobRepository)
        {
            _appUserRepository = appUserRepository;
            _companySiteAccessRepository = companySiteAccessRepository;
            _batchJobRepository = batchJobRepository;
        }

        #endregion
    }
}
