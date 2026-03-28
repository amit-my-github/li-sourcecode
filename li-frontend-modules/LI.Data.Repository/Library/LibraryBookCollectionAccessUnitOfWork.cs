using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Publisher;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Library Book Collection Access UnitOfWork Class
    /// </summary>
    /// <seealso cref="ILibraryBookCollectionAccessUnitOfWork" />
    public class LibraryBookCollectionAccessUnitOfWork : ILibraryBookCollectionAccessUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The company access repository
        /// </summary>
        private readonly ICompanyAccessRepository _companyAccessRepository;

        /// <summary>
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        /// <summary>
        /// The access code repository
        /// </summary>
        private readonly IAccessCodeRepository _accessCodeRepository;

        /// <summary>
        /// The library collection access repository
        /// </summary>
        private readonly ILibraryCollectionAccessRepository _libraryCollectionAccessRepository;

        /// <summary>
        /// The publication titles repository
        /// </summary>
        private readonly IPublicationTitlesRepository _publicationTitlesRepository;

        /// <summary>
        /// The book purchase repository
        /// </summary>
        private readonly IBookPurchaseRepository _bookPurchaseRepository;

        /// <summary>
        /// The book license repository
        /// </summary>
        private readonly IBookLicenseRepository _bookLicenseRepository;

        /// <summary>
        /// The book reading lock repository
        /// </summary>
        private readonly IBookReadingLockRepository _bookReadingLockRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the library collection access repository.
        /// </summary>
        /// <value>
        /// The library collection access repository.
        /// </value>
        public ILibraryCollectionAccessRepository LibraryCollectionAccessRepository => _libraryCollectionAccessRepository;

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
        /// Gets the publication titles repository.
        /// </summary>
        /// <value>
        /// The publication titles repository.
        /// </value>
        public IPublicationTitlesRepository PublicationTitlesRepository => _publicationTitlesRepository;

        /// <summary>
        /// Gets the book purchase repository.
        /// </summary>
        /// <value>
        /// The book purchase repository.
        /// </value>
        public IBookPurchaseRepository BookPurchaseRepository => _bookPurchaseRepository;

        /// <summary>
        /// Gets the book license repository.
        /// </summary>
        /// <value>
        /// The book license repository.
        /// </value>
        public IBookLicenseRepository BookLicenseRepository => _bookLicenseRepository;

        /// <summary>
        /// Gets the book reading lock repository.
        /// </summary>
        /// <value>
        /// The book reading lock repository.
        /// </value>
        public IBookReadingLockRepository BookReadingLockRepository => _bookReadingLockRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryBookCollectionAccessUnitOfWork" /> class.
        /// </summary>
        /// <param name="companyAccessRepository">The company access repository.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="accessCodeRepository">The access code repository.</param>
        /// <param name="libraryCollectionAccessRepository">The library collection access repository.</param>
        /// <param name="publicationTitlesRepository">The publication titles repository.</param>
        /// <param name="bookPurchaseRepository">The book purchase repository.</param>
        /// <param name="bookLicenseRepository">The book license repository.</param>
        /// <param name="bookReadingLockRepository">The book reading lock repository.</param>
        public LibraryBookCollectionAccessUnitOfWork(ICompanyAccessRepository companyAccessRepository, ICompanySiteAccessRepository companySiteAccessRepository, IAccessCodeRepository accessCodeRepository, ILibraryCollectionAccessRepository libraryCollectionAccessRepository, IPublicationTitlesRepository publicationTitlesRepository, IBookPurchaseRepository bookPurchaseRepository, IBookLicenseRepository bookLicenseRepository, IBookReadingLockRepository bookReadingLockRepository)
        {
            _companyAccessRepository = companyAccessRepository;
            _companySiteAccessRepository = companySiteAccessRepository;
            _accessCodeRepository = accessCodeRepository;
            _libraryCollectionAccessRepository = libraryCollectionAccessRepository;
            _publicationTitlesRepository = publicationTitlesRepository;
            _bookPurchaseRepository = bookPurchaseRepository;
            _bookLicenseRepository = bookLicenseRepository;
            _bookReadingLockRepository = bookReadingLockRepository;
        }

        #endregion
    }
}
