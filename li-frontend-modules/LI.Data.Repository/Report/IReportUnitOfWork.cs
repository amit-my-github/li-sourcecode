using LI.Data.Repository.Application;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Source;

namespace LI.Data.Repository.Report
{
    /// <summary>
    /// Interface for the interface report unit of work.
    /// </summary>
    public interface IReportUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the application repository.
        /// </summary>
        /// <value>
        /// The application repository.
        /// </value>
        IApplicationRepository ApplicationRepository { get; }

        /// <summary>
        /// Gets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        ICompanySiteAccessRepository CompanySiteAccessRepository { get; }

        /// <summary>
        /// Gets the publisher repository.
        /// </summary>
        /// <value>
        /// The publisher repository.
        /// </value>
        IPublisherRepository PublisherRepository { get; }

        /// <summary>
        /// Gets the customer segment repository.
        /// </summary>
        /// <value>
        /// The customer segment repository.
        /// </value>
        ICustomerSegmentRepository CustomerSegmentRepository { get; }

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets the customer segment unit repository.
        /// </summary>
        /// <value>
        /// The customer segment unit repository.
        /// </value>
        ICustomerSegmentUnitRepository CustomerSegmentUnitRepository { get; }

        /// <summary>
        /// Gets the publication titles repository.
        /// </summary>
        /// <value>
        /// The publication titles repository.
        /// </value>
        IPublicationTitlesRepository PublicationTitlesRepository { get;  }

        /// <summary>
        /// Gets the source access rights change repository.
        /// </summary>
        /// <value>
        /// The source access rights change repository.
        /// </value>
        ISourceAccessRightsChangeRepository SourceAccessRightsChangeRepository { get; }

        #endregion
    }
}
