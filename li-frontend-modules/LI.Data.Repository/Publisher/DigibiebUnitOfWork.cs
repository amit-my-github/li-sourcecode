using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Digibieb unit of work class
    /// </summary>
    public class DigibiebUnitOfWork : RepositoryBase, IDigibiebUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The book license repository
        /// </summary>
        private readonly IBookLicenseRepository _bookLicenseRepository;

        /// <summary>
        /// The company access repository
        /// </summary>
        private readonly ICompanyAccessRepository _companyAccessRepository;

        /// <summary>
        /// The book reading lock repository
        /// </summary>
        private readonly IBookReadingLockRepository _bookReadingLockRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The book purchase repository
        /// </summary>
        private readonly IBookPurchaseRepository _bookPurchaseRepository;

        /// <summary>
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        /// <summary>
        /// The access code repository
        /// </summary>
        private readonly IAccessCodeRepository _accessCodeRepository;

        /// <summary>
        /// The knowhow customer integration repository
        /// </summary>
        private readonly IKnowhowCustomerIntegrationRepository _knowhowCustomerIntegrationRepository;

        /// <summary>
        /// The publisher repository
        /// </summary>
        private readonly IPublisherRepository _publisherRepository;

        /// <summary>
        /// The library credit repository
        /// </summary>
        private readonly ILibraryCreditRepository _libraryCreditRepository;

        /// <summary>
        /// The book contract repository
        /// </summary>
        private readonly IBookContractRepository _bookContractRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebUnitOfWork"/> class.
        /// </summary>
        /// <param name="bookLicenseRepository">The book license repository.</param>
        /// <param name="companyAccessRepository">The company access repository.</param>
        /// <param name="bookReadingLockRepository">The book reading lock repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="bookPurchaseRepository">The book purchase repository.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="accessCodeRepository">The access code repository.</param>
        /// <param name="knowhowCustomerIntegrationRepository">The knowhow customer integration repository.</param>
        /// <param name="publisherRepository">The publisher repository.</param>
        /// <param name="libraryCreditRepository">The library credit repository.</param>
        /// <param name="bookContractRepository">The book contract repository.</param>
        public DigibiebUnitOfWork(IBookLicenseRepository bookLicenseRepository, ICompanyAccessRepository companyAccessRepository, IBookReadingLockRepository bookReadingLockRepository, IAppUserRepository appUserRepository, ICompanyRepository companyRepository, IBookPurchaseRepository bookPurchaseRepository, ICompanySiteAccessRepository companySiteAccessRepository, IAccessCodeRepository accessCodeRepository, IKnowhowCustomerIntegrationRepository knowhowCustomerIntegrationRepository, IPublisherRepository publisherRepository, ILibraryCreditRepository libraryCreditRepository, IBookContractRepository bookContractRepository)
        {
            _bookLicenseRepository = bookLicenseRepository;
            _companyAccessRepository = companyAccessRepository;
            _bookReadingLockRepository = bookReadingLockRepository;
            _appUserRepository = appUserRepository;
            _companyRepository = companyRepository;
            _bookPurchaseRepository = bookPurchaseRepository;
            _companySiteAccessRepository = companySiteAccessRepository;
            _accessCodeRepository = accessCodeRepository;
            _publisherRepository = publisherRepository;
            _knowhowCustomerIntegrationRepository = knowhowCustomerIntegrationRepository;
            _libraryCreditRepository = libraryCreditRepository;
            _bookContractRepository = bookContractRepository;
        }
        #endregion

        #region Properties

        /// <summary>
        /// Gets the book license repository.
        /// </summary>
        /// <value>
        /// The book license repository.
        /// </value>
        public IBookLicenseRepository BookLicenseRepository => _bookLicenseRepository;

        /// <summary>
        /// Gets the company access repository.
        /// </summary>
        /// <value>
        /// The company access repository.
        /// </value>
        public ICompanyAccessRepository CompanyAccessRepository => _companyAccessRepository;

        /// <summary>
        /// Gets the book reading lock repository.
        /// </summary>
        /// <value>
        /// The book reading lock repository.
        /// </value>
        public IBookReadingLockRepository BookReadingLockRepository => _bookReadingLockRepository;

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository => _appUserRepository;

        /// <summary>
        /// Gets the i company repository.
        /// </summary>
        /// <value>
        /// The i company repository.
        /// </value>
        public ICompanyRepository CompanyRepository => _companyRepository;

        /// <summary>
        /// Gets the book purchase repository.
        /// </summary>
        /// <value>
        /// The book purchase repository.
        /// </value>
        public IBookPurchaseRepository BookPurchaseRepository => _bookPurchaseRepository;

        /// <summary>
        /// Gets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        public ICompanySiteAccessRepository CompanySiteAccessRepository => _companySiteAccessRepository;

        /// <summary>
        /// Gets or sets the access code repository.
        /// </summary>
        /// <value>
        /// The access code repository.
        /// </value>
        public IAccessCodeRepository AccessCodeRepository => _accessCodeRepository;

        /// <summary>
        /// Gets the knowhow customer integration repository.
        /// </summary>
        /// <value>
        /// The knowhow customer integration repository.
        /// </value>
        public IKnowhowCustomerIntegrationRepository KnowhowCustomerIntegrationRepository => _knowhowCustomerIntegrationRepository;

        /// <summary>
        /// Gets the publisher repository.
        /// </summary>
        /// <value>
        /// The publisher repository.
        /// </value>
        public IPublisherRepository PublisherRepository => _publisherRepository;

        /// <summary>
        /// Gets the library credit repository.
        /// </summary>
        /// <value>
        /// The library credit repository.
        /// </value>
        public ILibraryCreditRepository LibraryCreditRepository => _libraryCreditRepository;

        /// <summary>
        /// Gets the book contract repository.
        /// </summary>
        /// <value>
        /// The book contract repository.
        /// </value>
        public IBookContractRepository BookContractRepository => _bookContractRepository;

        /// <summary>
        /// Sets the database connection string.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        public void SetDatabaseConnectionString(string connectionString)
        {
            CompanySiteAccessRepository.ConnectionString = connectionString;
            CompanyAccessRepository.ConnectionString = connectionString;
            AccessCodeRepository.ConnectionString = connectionString;
            PublisherRepository.ConnectionString = connectionString;
            CompanyRepository.ConnectionString = connectionString;
            AppUserRepository.ConnectionString = connectionString;
            BookLicenseRepository.ConnectionString = connectionString;
            BookReadingLockRepository.ConnectionString = connectionString;
            BookPurchaseRepository.ConnectionString = connectionString;
            LibraryCreditRepository.ConnectionString = connectionString;
            KnowhowCustomerIntegrationRepository.ConnectionString = connectionString;
        }


        #endregion
    }
}
