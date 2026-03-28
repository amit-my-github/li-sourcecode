using LI.Data.Repository.Company;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;

namespace LI.Data.Repository.AccessCode
{
    /// <summary>
    /// Access code unit of work class
    /// </summary>
    public class AccessCodeUnitOfWork : RepositoryBase, IAccessCodeUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The access code repository
        /// </summary>
        private readonly IAccessCodeRepository _accessCodeRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The user access repository
        /// </summary>
        private readonly IUserAccessRepository _userAccessRepository;

        /// <summary>
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The app user extra data repository
        /// </summary>
        private readonly IAppUserExtraDataRepository _appUserExtraDataRepository;

        /// <summary>
        /// The publication title repository
        /// </summary>
        private readonly IPublicationTitleRepository _publicationTitleRepository;

        /// <summary>
        /// The company access repository
        /// </summary>
        private readonly ICompanyAccessRepository _companyAccessRepository;

        /// <summary>
        /// The user level access repository
        /// </summary>
        private readonly IUserLevelAccessRepository _userLevelAccessRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessCodeUnitOfWork" /> class.
        /// </summary>
        /// <param name="accessCodeRepository">The access code repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="userAccessRepository">The user access repository.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="appUserExtraDataRepository">The application user extra data repository.</param>
        /// <param name="publicationTitleRepository">The publication title repository.</param>
        /// <param name="companyAccessRepository">The company access repository.</param>
        /// <param name="userLevelAccessRepository">The user level access repository.</param>
        public AccessCodeUnitOfWork(IAccessCodeRepository accessCodeRepository, ICompanyRepository companyRepository, IUserAccessRepository userAccessRepository, ICompanySiteAccessRepository companySiteAccessRepository, IAppUserRepository appUserRepository, IAppUserExtraDataRepository appUserExtraDataRepository, IPublicationTitleRepository publicationTitleRepository, ICompanyAccessRepository companyAccessRepository, IUserLevelAccessRepository userLevelAccessRepository)
        {
            _accessCodeRepository = accessCodeRepository;
            _companyRepository = companyRepository;
            _userAccessRepository = userAccessRepository;
            _companySiteAccessRepository = companySiteAccessRepository;
            _appUserRepository = appUserRepository;
            _appUserExtraDataRepository = appUserExtraDataRepository;
            _publicationTitleRepository = publicationTitleRepository;
            _companyAccessRepository = companyAccessRepository;
            _userLevelAccessRepository = userLevelAccessRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the access code repository.
        /// </summary>
        /// <value>
        /// The access code repository.
        /// </value>
        public IAccessCodeRepository AccessCodeRepository
        {
            get { return _accessCodeRepository; }
        }

        /// <summary>
        /// Gets or sets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        public ICompanyRepository CompanyRepository
        {
            get { return _companyRepository; }
        }

        /// <summary>
        /// Gets or sets the user access repository.
        /// </summary>
        /// <value>
        /// The user access repository.
        /// </value>
        public IUserAccessRepository UserAccessRepository
        {
            get { return _userAccessRepository; }
        }

        /// <summary>
        /// Gets or sets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        public ICompanySiteAccessRepository CompanySiteAccessRepository
        {
            get { return _companySiteAccessRepository; }
        }

        /// <summary>
        /// Gets or sets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository
        {
            get { return _appUserRepository; }
        }

        /// <summary>
        /// Gets or sets the application user extra data repository.
        /// </summary>
        /// <value>
        /// The application user extra data repository.
        /// </value>
        public IAppUserExtraDataRepository AppUserExtraDataRepository
        {
            get { return _appUserExtraDataRepository; }
        }

        /// <summary>
        /// Gets the publication title repository.
        /// </summary>
        /// <value>
        /// The publication title repository.
        /// </value>
        public IPublicationTitleRepository PublicationTitleRepository
        {
            get { return _publicationTitleRepository; }
        }

        /// <summary>
        /// Gets the company access repository.
        /// </summary>
        /// <value>
        /// The company access repository.
        /// </value>
        public ICompanyAccessRepository CompanyAccessRepository
        {
            get { return _companyAccessRepository; }
        }

        /// <summary>
        /// Gets the user level access repository.
        /// </summary>
        /// <value>
        /// The user level access repository.
        /// </value>
        public IUserLevelAccessRepository UserLevelAccessRepository
        {
            get { return _userLevelAccessRepository; }
        }

        #endregion
    }
}
