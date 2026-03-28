using LI.Data.Repository.Company;
using LI.Data.Repository.Settings;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Interface for the publisher unit of work.
    /// </summary>
    public interface IPublisherUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the company access repository.
        /// </summary>
        /// <value>
        /// The company access repository.
        /// </value>
        ICompanyAccessRepository CompanyAccessRepository { get; }

        /// <summary>
        /// The company repository
        /// </summary>
        ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets the publisher contract repository.
        /// </summary>
        /// <value>
        /// The publisher contract repository.
        /// </value>
        IPublisherContractRepository PublisherContractRepository { get; }

        /// <summary>
        /// Gets the pub title contract repository.
        /// </summary>
        /// <value>
        /// The pub title contract repository.
        /// </value>
        IPubTitleContractRepository PublicationTitleContractRepository { get; }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the user access repository.
        /// </summary>
        /// <value>
        /// The user access repository.
        /// </value>
        IUserAccessRepository UserAccessRepository { get; }

      
        /// <summary>
        /// Gets the publication titles.
        /// </summary>
        /// <value>
        /// The publication titles.
        /// </value>
        IPublicationTitlesRepository PublicationTitlesRepository { get; }

        /// <summary>
        /// Gets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        ICompanySiteAccessRepository CompanySiteAccessRepository { get; }

        /// <summary>
        /// Gets the batch job repository.
        /// </summary>
        /// <value>
        /// The batch job repository.
        /// </value>
        IBatchJobRepository BatchJobRepository { get; }

        #endregion
    }
}