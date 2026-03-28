using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Library;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Book contract unit of work class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IBookContractUnitOfWork" />
    public class BookContractUnitOfWork : RepositoryBase, IBookContractUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The book contract repository
        /// </summary>
        private readonly IBookContractRepository _bookContractRepository;

        /// <summary>
        /// The access code repository
        /// </summary>
        private readonly IAccessCodeRepository _accessCodeRepository;

        /// <summary>
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        /// <summary>
        /// The company access repository
        /// </summary>
        private readonly ICompanyAccessRepository _companyAccessRepository;

        /// <summary>
        /// The book license repository
        /// </summary>
        private readonly IBookLicenseRepository _bookLicenseRepository;

        /// <summary>
        /// The book purchase repository
        /// </summary>
        private readonly IBookPurchaseRepository _bookPurchaseRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The library collection access repository
        /// </summary>
        private readonly ILibraryCollectionAccessRepository _libraryCollectionAccessRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookContractUnitOfWork" /> class.
        /// </summary>
        /// <param name="bookContractRepository">The book contract repository.</param>
        /// <param name="accessCodeRepository">The access code repository.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="companyAccessRepository">The company access repository.</param>
        /// <param name="bookLicenseRepository">The book license repository.</param>
        /// <param name="bookPurchaseRepository">The book purchase repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="libraryCollectionAccessRepository">The library collection access repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public BookContractUnitOfWork(IBookContractRepository bookContractRepository, IAccessCodeRepository accessCodeRepository, ICompanySiteAccessRepository companySiteAccessRepository, ICompanyAccessRepository companyAccessRepository, IBookLicenseRepository bookLicenseRepository, IBookPurchaseRepository bookPurchaseRepository, ICompanyRepository companyRepository, ILibraryCollectionAccessRepository libraryCollectionAccessRepository, IAppUserRepository appUserRepository)
        {
            _bookContractRepository = bookContractRepository;
            _accessCodeRepository = accessCodeRepository;
            _companySiteAccessRepository = companySiteAccessRepository;
            _companyAccessRepository = companyAccessRepository;
            _bookLicenseRepository = bookLicenseRepository;
            _bookPurchaseRepository = bookPurchaseRepository;
            _companyRepository = companyRepository;
            _libraryCollectionAccessRepository = libraryCollectionAccessRepository;
            _appUserRepository = appUserRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the book contract repository.
        /// </summary>
        /// <value>
        /// The book contract repository.
        /// </value>
        public IBookContractRepository BookContractRepository => _bookContractRepository;

        /// <summary>
        /// Gets the access code repository.
        /// </summary>
        /// <value>
        /// The access code repository.
        /// </value>
        public IAccessCodeRepository AccessCodeRepository => _accessCodeRepository;

        /// <summary>
        /// Gets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        public ICompanySiteAccessRepository CompanySiteAccessRepository => _companySiteAccessRepository;

        /// <summary>
        /// Gets the company access repository.
        /// </summary>
        /// <value>
        /// The company access repository.
        /// </value>
        public ICompanyAccessRepository CompanyAccessRepository => _companyAccessRepository;

        /// <summary>
        /// Gets the book license repository.
        /// </summary>
        /// <value>
        /// The book license repository.
        /// </value>
        public IBookLicenseRepository BookLicenseRepository => _bookLicenseRepository;

        /// <summary>
        /// Gets the book purchase repository.
        /// </summary>
        /// <value>
        /// The book purchase repository.
        /// </value>
        public IBookPurchaseRepository BookPurchaseRepository => _bookPurchaseRepository;

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        public ICompanyRepository CompanyRepository => _companyRepository;

        /// <summary>
        /// The library collection access repository
        /// </summary>
        public ILibraryCollectionAccessRepository LibraryCollectionAccessRepository => _libraryCollectionAccessRepository;

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository => _appUserRepository;

        #endregion
    }
}
