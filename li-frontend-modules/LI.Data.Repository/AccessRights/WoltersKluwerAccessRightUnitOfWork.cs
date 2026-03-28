using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;

namespace LI.Data.Repository.AccessRights
{
    /// <summary>
    /// Access right unit of work class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
    public class WoltersKluwerAccessRightUnitOfWork : RepositoryBase, IWoltersKluwerAccessRightUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The company access repository
        /// </summary>
        private readonly ICompanyAccessRepository _companyAccessRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        /// <summary>
        /// The excluded publisher codes repository
        /// </summary>
        private readonly IExcludedPublisherCodesRepository _excludedPublisherCodesRepository;
        
        /// <summary>
        /// The publication title code repository
        /// </summary>
        private readonly IPublicationTitleCodeRepository _publicationTitleCodeRepository;

        /// <summary>
        /// The publication title contract repository
        /// </summary>
        private readonly IPubTitleContractRepository _publisherTitleContractRepository;

        /// <summary>
        /// The publication title repository
        /// </summary>
        private readonly IPublicationTitleRepository _publicationTitleRepository;
        
        /// <summary>
        /// The publisher contract repository
        /// </summary>
        private readonly IPublisherContractRepository _publisherContractRepository;
        
        /// <summary>
        /// The site access code mapping repository
        /// </summary>
        private readonly ISiteAccessCodeMappingRepository _siteAccessCodeMappingRepository;

        /// <summary>
        /// The user access repository
        /// </summary>
        private readonly IUserAccessRepository _userAccessRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WoltersKluwerAccessRightUnitOfWork" /> class.
        /// </summary>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="companyAccessRepository">The company access repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="publisherContractRepository">The publisher contract repository.</param>
        /// <param name="siteAccessCodeMappingRepository">The site access code mapping repository.</param>
        /// <param name="publisherTitleContractRepository">The publisher title contract repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="userAccessRepository">The user access repository.</param>
        /// <param name="publicationTitleRepository">The publication title repository.</param>
        /// <param name="excludedPublisherCodesRepository">The excluded publisher codes repository.</param>
        /// <param name="publicationTitleCodeRepository">The publication title code repository.</param>
        public WoltersKluwerAccessRightUnitOfWork(ICompanySiteAccessRepository companySiteAccessRepository, ICompanyAccessRepository companyAccessRepository, ICompanyRepository companyRepository, IPublisherContractRepository publisherContractRepository, ISiteAccessCodeMappingRepository siteAccessCodeMappingRepository,  IPubTitleContractRepository publisherTitleContractRepository, IAppUserRepository appUserRepository, IUserAccessRepository userAccessRepository, IPublicationTitleRepository publicationTitleRepository, IExcludedPublisherCodesRepository excludedPublisherCodesRepository, IPublicationTitleCodeRepository publicationTitleCodeRepository)
        {
            _companySiteAccessRepository = companySiteAccessRepository;
            _companyAccessRepository = companyAccessRepository;
            _companyRepository = companyRepository;
            _publisherContractRepository = publisherContractRepository;
            _siteAccessCodeMappingRepository = siteAccessCodeMappingRepository;
            _publisherTitleContractRepository = publisherTitleContractRepository;
            _appUserRepository = appUserRepository;
            _userAccessRepository = userAccessRepository;
            _publicationTitleRepository = publicationTitleRepository;
            _excludedPublisherCodesRepository = excludedPublisherCodesRepository;
            _publicationTitleCodeRepository = publicationTitleCodeRepository;
        }

        #endregion

        #region Properties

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
        /// The company repository
        /// </summary>
        public ICompanyRepository CompanyRepository
        {
            get { return _companyRepository; }

        }

        /// <summary>
        /// Gets the publisher contract repository.
        /// </summary>
        /// <value>
        /// The publisher contract repository.
        /// </value>
        public IPublisherContractRepository PublisherContractRepository
        {
            get { return _publisherContractRepository; }

        }

        /// <summary>
        /// Gets the site access code mapping repository.
        /// </summary>
        /// <value>
        /// The site access code mapping repository.
        /// </value>
        public ISiteAccessCodeMappingRepository SiteAccessCodeMappingRepository
        {
            get { return _siteAccessCodeMappingRepository; }
        }
        
        /// <summary>
        /// Gets the pub title contract repository.
        /// </summary>
        /// <value>
        /// The publication title contract repository.
        /// </value>
        public IPubTitleContractRepository PublicationTitleContractRepository
        {
            get { return _publisherTitleContractRepository; }
        }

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
        /// Gets the user access repository.
        /// </summary>
        /// <value>
        /// The user access repository.
        /// </value>
        public IUserAccessRepository UserAccessRepository
        {
            get { return _userAccessRepository; }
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
        /// Gets the excluded publisher codes repository.
        /// </summary>
        /// <value>
        /// The excluded publisher codes repository.
        /// </value>
        public IExcludedPublisherCodesRepository ExcludedPublisherCodesRepository => _excludedPublisherCodesRepository;

        /// <summary>
        /// Gets the publication title code repository.
        /// </summary>
        /// <value>
        /// The publication title code repository.
        /// </value>
        public IPublicationTitleCodeRepository PublicationTitleCodeRepository => _publicationTitleCodeRepository;

        /// <summary>
        /// Sets the database connection string.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        public void SetDatabaseConnectionString(string connectionString)
        {
            CompanySiteAccessRepository.ConnectionString = connectionString;
            CompanyAccessRepository.ConnectionString = connectionString;
            CompanyRepository.ConnectionString = connectionString;
            PublisherContractRepository.ConnectionString = connectionString;
            UserAccessRepository.ConnectionString = connectionString;
            PublicationTitleContractRepository.ConnectionString = connectionString;
            AppUserRepository.ConnectionString = connectionString;
            PublicationTitleRepository.ConnectionString = connectionString;
            PublicationTitleCodeRepository.ConnectionString = connectionString;
        }

        #endregion
    }
}