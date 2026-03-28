using LI.Data.Repository.Company;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Source access rights change unit of work class
    /// </summary>
    public class SourceAccessRightsChangeUnitOfWork : ISourceAccessRightsChangeUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The source access rights change repository
        /// </summary>
        private readonly ISourceAccessRightsChangeRepository _sourceAccessRightsChangeRepository;

        /// <summary>
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceAccessRightsChangeUnitOfWork"/> class.
        /// </summary>
        /// <param name="sourceAccessRightsChangeRepository">The source access rights change repository.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public SourceAccessRightsChangeUnitOfWork(ISourceAccessRightsChangeRepository sourceAccessRightsChangeRepository, ICompanySiteAccessRepository companySiteAccessRepository, IAppUserRepository appUserRepository)
        {
            _sourceAccessRightsChangeRepository = sourceAccessRightsChangeRepository;
            _companySiteAccessRepository = companySiteAccessRepository;
            _appUserRepository = appUserRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// The source access rights change repository
        /// </summary>
        public ISourceAccessRightsChangeRepository SourceAccessRightsChangeRepository
        {
            get { return _sourceAccessRightsChangeRepository; }
        }

        /// <summary>
        /// The company site access repository
        /// </summary>
        public ICompanySiteAccessRepository CompanySiteAccessRepository
        {
            get { return _companySiteAccessRepository; }
        }

        /// <summary>
        /// The application user repository
        /// </summary>
        public IAppUserRepository AppUserRepository
        {
            get { return _appUserRepository; }
        }

        #endregion
    }
}
