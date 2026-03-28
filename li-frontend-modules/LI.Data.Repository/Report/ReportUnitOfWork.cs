using LI.Data.Repository.Application;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Source;

namespace LI.Data.Repository.Report
{
    /// <summary>
    /// Report unit of work class
    /// </summary>
    /// <seealso cref="IReportUnitOfWork" />
    public class ReportUnitOfWork : IReportUnitOfWork
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportUnitOfWork"/> class.
        /// </summary>
        /// <param name="applicationRepository">The application repository.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="publisherRepository">The publisher repository.</param>
        /// <param name="customerSegmentRepository">The customer segment repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="customerSegmentUnitRepository">The customer segment unit repository.</param>
        /// <param name="publicationTitlesRepository">The publication titles repository.</param>
        /// <param name="sourceAccessRightsChangeRepository">The source access rights change repository.</param>
#pragma warning disable S107 // Methods should not have too many parameters
        public ReportUnitOfWork(IApplicationRepository applicationRepository, ICompanySiteAccessRepository companySiteAccessRepository, IPublisherRepository publisherRepository, ICustomerSegmentRepository customerSegmentRepository, ICompanyRepository companyRepository, ICustomerSegmentUnitRepository customerSegmentUnitRepository, IPublicationTitlesRepository publicationTitlesRepository, ISourceAccessRightsChangeRepository sourceAccessRightsChangeRepository)
#pragma warning restore S107 // Methods should not have too many parameters
        {
            ApplicationRepository = applicationRepository;
            CompanySiteAccessRepository = companySiteAccessRepository;
            PublisherRepository = publisherRepository;
            CustomerSegmentRepository = customerSegmentRepository;
            CompanyRepository = companyRepository;
            CustomerSegmentUnitRepository = customerSegmentUnitRepository;
            PublicationTitlesRepository = publicationTitlesRepository;
            SourceAccessRightsChangeRepository = sourceAccessRightsChangeRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the application repository.
        /// </summary>
        /// <value>
        /// The application repository.
        /// </value>
        public IApplicationRepository ApplicationRepository { get; }

        /// <summary>
        /// Gets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        public ICompanySiteAccessRepository CompanySiteAccessRepository { get; }

        /// <summary>
        /// Gets the publisher repository.
        /// </summary>
        /// <value>
        /// The publisher repository.
        /// </value>
        public IPublisherRepository PublisherRepository { get; }

        /// <summary>
        /// Gets the customer segment repository.
        /// </summary>
        /// <value>
        /// The customer segment repository.
        /// </value>
        public ICustomerSegmentRepository CustomerSegmentRepository { get; }

        /// <summary>
        /// Gets or sets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        public ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets the customer segment unit repository.
        /// </summary>
        /// <value>
        /// The customer segment unit repository.
        /// </value>
        public ICustomerSegmentUnitRepository CustomerSegmentUnitRepository { get; }

        /// <summary>
        /// Gets the publication titles repository.
        /// </summary>
        /// <value>
        /// The publication titles repository.
        /// </value>
        public IPublicationTitlesRepository PublicationTitlesRepository { get; }

        /// <summary>
        /// Gets the source access rights change repository.
        /// </summary>
        /// <value>
        /// The source access rights change repository.
        /// </value>
        public ISourceAccessRightsChangeRepository SourceAccessRightsChangeRepository { get; }

        #endregion
    }
}
