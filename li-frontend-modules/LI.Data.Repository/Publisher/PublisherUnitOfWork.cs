using LI.Data.Repository.Company;
using LI.Data.Repository.Settings;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Publisher unit of work class
    /// </summary>
    public class PublisherUnitOfWork : IPublisherUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The company access repository
        /// </summary>
        private readonly ICompanyAccessRepository _companyAccessRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The publisher contract repository
        /// </summary>
        private readonly IPublisherContractRepository _publisherContractRepository;

        /// <summary>
        /// The publication title contract repository
        /// </summary>
        private readonly IPubTitleContractRepository _publisherTitleContractRepository;

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The user access repository
        /// </summary>
        private readonly IUserAccessRepository _userAccessRepository;

        /// <summary>
        /// The publication titles
        /// </summary>
        private readonly IPublicationTitlesRepository _publicationTitlesRepository;

        /// <summary>
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        /// <summary>
        /// The batch job repository
        /// </summary>
        private readonly IBatchJobRepository _batchJobRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the PublisherUnitOfWork class.
        /// </summary>
        /// <param name="companyAccessRepository">The company access repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="publisherContractRepository">The publisher contract repository.</param>
        /// <param name="publisherTitleContractRepository">The publisher title contract repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="userAccessRepository">The user access repository.</param>
        /// <param name="publicationTitlesRepository">The publication titles repository.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="batchJobRepository">The batch job repository.</param>
        public PublisherUnitOfWork(ICompanyAccessRepository companyAccessRepository, ICompanyRepository companyRepository, IPublisherContractRepository publisherContractRepository, IPubTitleContractRepository publisherTitleContractRepository, IAppUserRepository appUserRepository, IUserAccessRepository userAccessRepository, IPublicationTitlesRepository publicationTitlesRepository, ICompanySiteAccessRepository companySiteAccessRepository, IBatchJobRepository batchJobRepository)
        {
            _companyAccessRepository = companyAccessRepository;
            _companyRepository = companyRepository;
            _publisherContractRepository = publisherContractRepository;
            _publisherTitleContractRepository = publisherTitleContractRepository;
            _appUserRepository = appUserRepository;
            _userAccessRepository = userAccessRepository;
            _publicationTitlesRepository = publicationTitlesRepository;
            _companySiteAccessRepository = companySiteAccessRepository;
            _batchJobRepository = batchJobRepository;
        }

        #endregion

        #region Properties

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
        /// Gets the publication titles.
        /// </summary>
        /// <value>
        /// The publication titles.
        /// </value>
        public IPublicationTitlesRepository PublicationTitlesRepository
        {
            get { return _publicationTitlesRepository; }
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
        public IBatchJobRepository BatchJobRepository => _batchJobRepository;

        #endregion
    }
}