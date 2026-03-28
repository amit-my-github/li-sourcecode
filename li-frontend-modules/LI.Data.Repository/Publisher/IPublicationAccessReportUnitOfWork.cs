using LI.Data.Repository.Company;
using LI.Data.Repository.Source;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Interface for the publication access report unit of work.
    /// </summary>
    public interface IPublicationAccessReportUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets the publisher repository.
        /// </summary>
        /// <value>
        /// The publisher repository.
        /// </value>
        IPublisherRepository PublisherRepository { get; }

        /// <summary>
        /// Gets the publication title repository.
        /// </summary>
        /// <value>
        /// The publication title repository.
        /// </value>
        IPublicationTitleRepository PublicationTitleRepository { get; }

        /// <summary>
        /// Gets the publication title contract repository.
        /// </summary>
        /// <value>
        /// The publication title contract repository.
        /// </value>
        IPubTitleContractRepository PublicationTitleContractRepository { get; }

        #endregion
    }
}
