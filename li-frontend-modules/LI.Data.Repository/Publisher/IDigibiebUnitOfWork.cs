using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Interface for the digibieb unit of work.
    /// </summary>
    public interface IDigibiebUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the book license repository.
        /// </summary>
        /// <value>
        /// The book license repository.
        /// </value>
        IBookLicenseRepository BookLicenseRepository { get; }

        /// <summary>
        /// Gets the company access repository.
        /// </summary>
        /// <value>
        /// The company access repository.
        /// </value>
        ICompanyAccessRepository CompanyAccessRepository { get; }

        /// <summary>
        /// Gets the book reading lock repository.
        /// </summary>
        /// <value>
        /// The book reading lock repository.
        /// </value>
        IBookReadingLockRepository BookReadingLockRepository { get; }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets the book purchase repository.
        /// </summary>
        /// <value>
        /// The book purchase repository.
        /// </value>
        IBookPurchaseRepository BookPurchaseRepository { get; }

        /// <summary>
        /// Gets or sets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        ICompanySiteAccessRepository CompanySiteAccessRepository { get; }

        /// <summary>
        /// Gets or sets the access code repository.
        /// </summary>
        /// <value>
        /// The access code repository.
        /// </value>
        IAccessCodeRepository AccessCodeRepository { get; }

        /// <summary>
        /// Gets the knowhow customer integration repository.
        /// </summary>
        /// <value>
        /// The knowhow customer integration repository.
        /// </value>
        IKnowhowCustomerIntegrationRepository KnowhowCustomerIntegrationRepository { get; }

        /// <summary>
        /// Gets the publisher repository.
        /// </summary>
        /// <value>
        /// The publisher repository.
        /// </value>
        IPublisherRepository PublisherRepository { get; }

        /// <summary>
        /// Gets the library credit repository.
        /// </summary>
        /// <value>
        /// The library credit repository.
        /// </value>
        ILibraryCreditRepository LibraryCreditRepository { get; }

        /// <summary>
        /// Gets the book contract repository.
        /// </summary>
        /// <value>
        /// The book contract repository.
        /// </value>
        IBookContractRepository BookContractRepository { get; }

        /// <summary>
        /// Sets the database connection string.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        void SetDatabaseConnectionString(string connectionString);

        #endregion
    }
}
