using LI.Data.Repository.Company;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Excluded public source unit of work class.
    /// </summary>
    public class ExcludedPublicSourceUnitOfWork : IExcludedPublicSourceUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The publication title repository
        /// </summary>
        private readonly IPublicationTitleRepository _publicationTitleRepository;

        /// <summary>
        /// The excluded public source repository
        /// </summary>
        private readonly IExcludedPublicSourceRepository _excludedPublicSourceRepository;

        /// <summary>
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        /// <summary>
        /// The access rights profile repository
        /// </summary>
        private readonly IAccessRightsProfileRepository _accessRightsProfileRepository;

        /// <summary>
        /// The access rights profile detail repository
        /// </summary>
        private readonly IAccessRightsProfileDetailRepository _accessRightsProfileDetailRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExcludedPublicSourceUnitOfWork"/> class.
        /// </summary>
        /// <param name="publicationTitleRepository">The publication title repository.</param>
        /// <param name="excludedPublicSourceRepository">The excluded public source repository.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="accessRightsProfileRepository">The access rights profile repository.</param>
        /// <param name="accessRightsProfileDetailRepository">The access rights profile detail repository.</param>
        public ExcludedPublicSourceUnitOfWork(IPublicationTitleRepository publicationTitleRepository, IExcludedPublicSourceRepository excludedPublicSourceRepository, ICompanySiteAccessRepository companySiteAccessRepository, IAccessRightsProfileRepository accessRightsProfileRepository, IAccessRightsProfileDetailRepository accessRightsProfileDetailRepository)
        {
            _publicationTitleRepository = publicationTitleRepository;
            _excludedPublicSourceRepository = excludedPublicSourceRepository;
            _companySiteAccessRepository = companySiteAccessRepository;
            _accessRightsProfileRepository = accessRightsProfileRepository;
            _accessRightsProfileDetailRepository = accessRightsProfileDetailRepository;
        }

        #endregion

        #region Properties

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
        /// Gets the excluded public source repository.
        /// </summary>
        /// <value>
        /// The excluded public source repository.
        /// </value>
        public IExcludedPublicSourceRepository ExcludedPublicSourceRepository
        {
            get { return _excludedPublicSourceRepository; }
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

        #endregion
    }
}
