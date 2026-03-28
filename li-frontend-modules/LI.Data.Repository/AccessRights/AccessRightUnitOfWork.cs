using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;

namespace LI.Data.Repository.AccessRights
{
    /// <summary>
    /// Access right unit of work class
    /// </summary>
    public class AccessRightUnitOfWork : RepositoryBase, IAccessRightUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        /// <summary>
        /// The company access repository
        /// </summary>
        private readonly ICompanyAccessRepository _companyAccessRepository;

        /// <summary>
        /// The user level access right repository
        /// </summary>
        private readonly IUserLevelAccessRepository _userLevelAccessRepository;

        /// <summary>
        /// The access code repository
        /// </summary>
        private readonly IAccessCodeRepository _accessCodeRepository;

        /// <summary>
        /// The publisher repository
        /// </summary>
        private readonly IPublisherRepository _publisherRepository;

        /// <summary>
        /// The access rights detail repository
        /// </summary>
        private readonly IAccessRightsDetailRepository _accessRightsDetailRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The publisher contract repository
        /// </summary>
        private readonly IPublisherContractRepository _publisherContractRepository;

        /// <summary>
        /// The site access code mapping repository
        /// </summary>
        private readonly ISiteAccessCodeMappingRepository _siteAccessCodeMappingRepository;

        /// <summary>
        /// The access rights profile repository
        /// </summary>
        private readonly IAccessRightsProfileRepository _accessRightsProfileRepository;

        /// <summary>
        /// The access rights profile detail repository
        /// </summary>
        private readonly IAccessRightsProfileDetailRepository _accessRightsProfileDetailRepository;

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
        /// The app user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        /// <summary>
        /// The book license repository
        /// </summary>
        private readonly IBookLicenseRepository _bookLicenseRepository;

        /// <summary>
        /// The publication title repository
        /// </summary>
        private readonly IPublicationTitleRepository _publicationTitleRepository;

        /// <summary>
        /// The book reading lock repository
        /// </summary>
        private readonly IBookReadingLockRepository _bookReadingLockRepository;

        /// <summary>
        /// The book purchase repository
        /// </summary>
        private readonly IBookPurchaseRepository _bookPurchaseRepository;

        /// <summary>
        /// The book contract repository
        /// </summary>
        private readonly IBookContractRepository _bookContractRepository;

        /// <summary>
        /// The library credit repository
        /// </summary>
        private readonly ILibraryCreditRepository _libraryCreditRepository;

        /// <summary>
        /// The library credit transaction repository
        /// </summary>
        private readonly ILibraryCreditTransactionRepository _libraryCreditTransactionRepository;

        /// <summary>
        /// The book purchase credit transaction mapping repository
        /// </summary>
        private readonly IBookPurchaseCreditTransactionMappingRepository _bookPurchaseCreditTransactionMappingRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRightUnitOfWork" /> class.
        /// </summary>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="companyAccessRepository">The company access repository.</param>
        /// <param name="userLevelAccessRepository">The user level access repository.</param>
        /// <param name="accessCodeRepository">The access code repository.</param>
        /// <param name="publisherRepository">The publisher repository.</param>
        /// <param name="accessRightsDetailRepository">The access rights detail repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="publisherContractRepository">The publisher contract repository.</param>
        /// <param name="siteAccessCodeMappingRepository">The site access code mapping repository.</param>
        /// <param name="accessRightsProfileRepository">The access rights profile repository.</param>
        /// <param name="accessRightsProfileDetailRepository">The access rights profile detail repository.</param>
        /// <param name="publisherTitleContractRepository">The publisher title contract repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="userAccessRepository">The user access repository.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="publicationTitleRepository">The publication title repository.</param>
        /// <param name="bookLicenseRepository">The book license repository.</param>
        /// <param name="bookReadingLockRepository">The book reading lock repository.</param>
        /// <param name="bookPurchaseRepository">The book purchase repository.</param>
        /// <param name="bookContractRepository">The book contract repository.</param>
        /// <param name="libraryCreditRepository">The library credit repository.</param>
        /// <param name="libraryCreditTransactionRepository">The library credit transaction repository.</param>
        /// <param name="bookPurchaseCreditTransactionMappingRepository">The book purchase credit transaction mapping repository.</param>
        public AccessRightUnitOfWork(ICompanySiteAccessRepository companySiteAccessRepository, ICompanyAccessRepository companyAccessRepository,IUserLevelAccessRepository userLevelAccessRepository, IAccessCodeRepository accessCodeRepository, IPublisherRepository publisherRepository, IAccessRightsDetailRepository accessRightsDetailRepository, ICompanyRepository companyRepository, IPublisherContractRepository publisherContractRepository, ISiteAccessCodeMappingRepository siteAccessCodeMappingRepository, IAccessRightsProfileRepository accessRightsProfileRepository, IAccessRightsProfileDetailRepository accessRightsProfileDetailRepository, IPubTitleContractRepository publisherTitleContractRepository, IAppUserRepository appUserRepository, IUserAccessRepository userAccessRepository, IAppUserRoleRepository appUserRoleRepository, IPublicationTitleRepository publicationTitleRepository, IBookLicenseRepository bookLicenseRepository, IBookReadingLockRepository bookReadingLockRepository, IBookPurchaseRepository bookPurchaseRepository, IBookContractRepository bookContractRepository, ILibraryCreditRepository libraryCreditRepository, ILibraryCreditTransactionRepository libraryCreditTransactionRepository, IBookPurchaseCreditTransactionMappingRepository bookPurchaseCreditTransactionMappingRepository)
        {
            _companySiteAccessRepository = companySiteAccessRepository;
            _companyAccessRepository = companyAccessRepository;
            _accessCodeRepository = accessCodeRepository;
            _publisherRepository = publisherRepository;
            _accessRightsDetailRepository = accessRightsDetailRepository;
            _companyRepository = companyRepository;
            _userLevelAccessRepository = userLevelAccessRepository;
            _publisherContractRepository = publisherContractRepository;
            _siteAccessCodeMappingRepository = siteAccessCodeMappingRepository;
            _accessRightsProfileRepository = accessRightsProfileRepository;
            _accessRightsProfileDetailRepository = accessRightsProfileDetailRepository;
            _publisherTitleContractRepository = publisherTitleContractRepository;
            _appUserRepository = appUserRepository;
            _userAccessRepository = userAccessRepository;
            _appUserRoleRepository = appUserRoleRepository;
            _publicationTitleRepository = publicationTitleRepository;
            _bookLicenseRepository = bookLicenseRepository;
            _bookReadingLockRepository = bookReadingLockRepository;
            _bookPurchaseRepository = bookPurchaseRepository;
            _bookContractRepository = bookContractRepository;
            _libraryCreditRepository = libraryCreditRepository;
            _libraryCreditTransactionRepository = libraryCreditTransactionRepository;
            _bookPurchaseCreditTransactionMappingRepository = bookPurchaseCreditTransactionMappingRepository;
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
        /// Gets the user level access repository.
        /// </summary>
        /// <value>
        /// The user level access repository.
        /// </value>
        public IUserLevelAccessRepository UserLevelAccessRepository
        {
            get { return _userLevelAccessRepository; }
        }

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
        /// Gets the publisher repository.
        /// </summary>
        /// <value>
        /// The publisher repository.
        /// </value>
        public IPublisherRepository PublisherRepository
        {
            get { return _publisherRepository; }
        }

        /// <summary>
        /// Gets the access rights detail repository.
        /// </summary>
        /// <value>
        /// The access rights detail repository.
        /// </value>
        public IAccessRightsDetailRepository AccessRightsDetailRepository
        {
            get { return _accessRightsDetailRepository; }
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
        /// Gets the access rights profile repository.
        /// </summary>
        /// <value>
        /// The access rights profile repository.
        /// </value>
        public IAccessRightsProfileRepository AccessRightsProfileRepository
        {
            get { return _accessRightsProfileRepository; }
        }

        /// <summary>
        /// Gets the access rights profile detail repository.
        /// </summary>
        /// <value>
        /// The access rights profile detail repository.
        /// </value>
        public IAccessRightsProfileDetailRepository AccessRightsProfileDetailRepository
        {
            get { return _accessRightsProfileDetailRepository; }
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
        /// Gets the application user role repository.
        /// </summary>
        /// <value>
        /// The application user role repository.
        /// </value>
        public IAppUserRoleRepository AppUserRoleRepository
        {
            get { return _appUserRoleRepository; }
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
        /// Gets the book license repository.
        /// </summary>
        /// <value>
        /// The book license repository.
        /// </value>
        public IBookLicenseRepository BookLicenseRepository
        {
            get { return _bookLicenseRepository; }
        }

        /// <summary>
        /// Gets the book reading lock repository.
        /// </summary>
        /// <value>
        /// The book reading lock repository.
        /// </value>
        public IBookReadingLockRepository BookReadingLockRepository
        {
            get { return _bookReadingLockRepository; }
        }

        /// <summary>
        /// Gets the book purchase repository.
        /// </summary>
        /// <value>
        /// The book purchase repository.
        /// </value>
        public IBookPurchaseRepository BookPurchaseRepository
        {
            get { return _bookPurchaseRepository; }
        }

        /// <summary>
        /// Gets the book contract repository.
        /// </summary>
        /// <value>
        /// The book contract repository.
        /// </value>
        public IBookContractRepository BookContractRepository
        {
            get { return _bookContractRepository; }
        }

        /// <summary>
        /// Gets the library credit repository.
        /// </summary>
        /// <value>
        /// The library credit repository.
        /// </value>
        public ILibraryCreditRepository LibraryCreditRepository
        {
            get { return _libraryCreditRepository; }
        }


        /// <summary>
        /// Gets the library credit transaction repository.
        /// </summary>
        /// <value>
        /// The library credit transaction repository.
        /// </value>
        public ILibraryCreditTransactionRepository LibraryCreditTransactionRepository
        {
            get { return _libraryCreditTransactionRepository; }
        }


        /// <summary>
        /// Gets the book purchase credit transaction mapping.
        /// </summary>
        /// <value>
        /// The book purchase credit transaction mapping.
        /// </value>
        public IBookPurchaseCreditTransactionMappingRepository BookPurchaseCreditTransactionMapping
        {
            get { return _bookPurchaseCreditTransactionMappingRepository; }
        }
        
        /// <summary>
        /// Sets the database connection string.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        public void SetDatabaseConnectionString(string connectionString)
        {
            CompanySiteAccessRepository.ConnectionString = connectionString;
            CompanyAccessRepository.ConnectionString = connectionString;
            UserLevelAccessRepository.ConnectionString = connectionString;
            AccessCodeRepository.ConnectionString = connectionString;
            PublisherRepository.ConnectionString = connectionString;
            CompanyRepository.ConnectionString = connectionString;
            PublisherContractRepository.ConnectionString = connectionString;
            UserAccessRepository.ConnectionString = connectionString;
            PublicationTitleContractRepository.ConnectionString = connectionString;
            AppUserRepository.ConnectionString = connectionString;
            AppUserRoleRepository.ConnectionString = connectionString;
            PublicationTitleRepository.ConnectionString = connectionString;
            BookLicenseRepository.ConnectionString = connectionString;
            BookReadingLockRepository.ConnectionString = connectionString;
            BookPurchaseRepository.ConnectionString = connectionString;
            LibraryCreditTransactionRepository.ConnectionString = connectionString;
            BookPurchaseCreditTransactionMapping.ConnectionString = connectionString;
        }

        #endregion
    }
}