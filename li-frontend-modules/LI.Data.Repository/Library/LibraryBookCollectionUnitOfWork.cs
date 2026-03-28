using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Library book collection unit of work class
    /// </summary>
    /// <seealso cref="ILibraryBookCollectionUnitOfWork" />
    public class LibraryBookCollectionUnitOfWork : ILibraryBookCollectionUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The library collection access repository
        /// </summary>
        private readonly ILibraryCollectionAccessRepository _libraryCollectionAccessRepository;

        /// <summary>
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        /// <summary>
        /// The publication title repository
        /// </summary>
        private readonly IPublicationTitlesRepository _publicationTitlesRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryBookCollectionUnitOfWork" /> class.
        /// </summary>
        /// <param name="libraryCollectionAccessRepository">The library collection access repository.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="publicationTitlesRepository">The publication titles repository.</param>
        public LibraryBookCollectionUnitOfWork(ILibraryCollectionAccessRepository libraryCollectionAccessRepository, ICompanySiteAccessRepository companySiteAccessRepository, IPublicationTitlesRepository publicationTitlesRepository)
        {
            _libraryCollectionAccessRepository = libraryCollectionAccessRepository;
            _companySiteAccessRepository = companySiteAccessRepository;
            _publicationTitlesRepository = publicationTitlesRepository;
        }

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
        /// Gets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        public ICompanySiteAccessRepository CompanySiteAccessRepository => _companySiteAccessRepository;

        /// <summary>
        /// Gets the publication titles repository.
        /// </summary>
        /// <value>
        /// The publication titles repository.
        /// </value>
        public IPublicationTitlesRepository PublicationTitlesRepository => _publicationTitlesRepository;

        #endregion
    }
}
