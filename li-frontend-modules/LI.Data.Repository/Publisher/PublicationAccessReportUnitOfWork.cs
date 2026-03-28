using LI.Data.Repository.Company;
using LI.Data.Repository.Source;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Publication access report unit of work class
    /// </summary>
    public class PublicationAccessReportUnitOfWork : IPublicationAccessReportUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The publisher repository
        /// </summary>
        private readonly IPublisherRepository _publisherRepository;

        /// <summary>
        /// The publication title repository
        /// </summary>
        private readonly IPublicationTitleRepository _publicationTitleRepository;

        /// <summary>
        /// The publication title contract repository
        /// </summary>
        private readonly IPubTitleContractRepository _publicationTitleContractRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the PublicationAccessReportUnitOfWork class.
        /// </summary>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="publisherRepository">The publisher repository.</param>
        /// <param name="publicationTitleRepository">The publication title repository.</param>
        /// <param name="publicationTitleContractRepository">The publication title contract repository.</param>
        public PublicationAccessReportUnitOfWork(ICompanyRepository companyRepository,IPublisherRepository publisherRepository, IPublicationTitleRepository publicationTitleRepository, IPubTitleContractRepository publicationTitleContractRepository)
        {
            _companyRepository = companyRepository;
            _publisherRepository = publisherRepository;
            _publicationTitleRepository = publicationTitleRepository;
            _publicationTitleContractRepository = publicationTitleContractRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        public ICompanyRepository CompanyRepository
        {
            get { return _companyRepository; }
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
        /// Gets the publication title contract repository.
        /// </summary>
        /// <value>
        /// The publication title contract repository.
        /// </value>
        public IPubTitleContractRepository PublicationTitleContractRepository
        {
            get { return _publicationTitleContractRepository; }
        }
        #endregion
    }
}
