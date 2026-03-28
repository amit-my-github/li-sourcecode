using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;

namespace LI.Data.Repository.AccessRights
{
    /// <summary>
    /// Interface for the access right unit of work.
    /// </summary>
    public interface IAccessRightUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets or sets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        ICompanySiteAccessRepository CompanySiteAccessRepository { get; }

        /// <summary>
        /// Gets the company access repository.
        /// </summary>
        /// <value>
        /// The company access repository.
        /// </value>
        ICompanyAccessRepository CompanyAccessRepository { get; }

        /// <summary>
        /// Gets the user level access repository.
        /// </summary>
        /// <value>
        /// The user level access repository.
        /// </value>
        IUserLevelAccessRepository UserLevelAccessRepository { get; }

        /// <summary>
        /// Gets or sets the access code repository.
        /// </summary>
        /// <value>
        /// The access code repository.
        /// </value>
        IAccessCodeRepository AccessCodeRepository { get; }

        /// <summary>
        /// Gets the publisher repository.
        /// </summary>
        /// <value>
        /// The publisher repository.
        /// </value>
        IPublisherRepository PublisherRepository { get; }

        /// <summary>
        /// Gets the access rights detail repository.
        /// </summary>
        /// <value>
        /// The access rights detail repository.
        /// </value>
        IAccessRightsDetailRepository AccessRightsDetailRepository { get; }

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
        /// Gets the site access code mapping repository.
        /// </summary>
        /// <value>
        /// The site access code mapping repository.
        /// </value>
        ISiteAccessCodeMappingRepository SiteAccessCodeMappingRepository { get; }

        /// <summary>
        /// Gets the access rights profile repository.
        /// </summary>
        /// <value>
        /// The access rights profile repository.
        /// </value>
        IAccessRightsProfileRepository AccessRightsProfileRepository { get; }

        /// <summary>
        /// Gets the access rights profile detail repository.
        /// </summary>
        /// <value>
        /// The access rights profile detail repository.
        /// </value>
        IAccessRightsProfileDetailRepository AccessRightsProfileDetailRepository { get; }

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
        /// Gets the application user role repository.
        /// </summary>
        /// <value>
        /// The application user role repository.
        /// </value>
        IAppUserRoleRepository AppUserRoleRepository { get; }

        /// <summary>
        /// Gets the publication title repository.
        /// </summary>
        /// <value>
        /// The publication title repository.
        /// </value>
        IPublicationTitleRepository PublicationTitleRepository { get; }

        /// <summary>
        /// Gets the book license repository.
        /// </summary>
        /// <value>
        /// The book license repository.
        /// </value>
        IBookLicenseRepository BookLicenseRepository { get; }


        /// <summary>
        /// Gets the book reading lock repository.
        /// </summary>
        /// <value>
        /// The book reading lock repository.
        /// </value>
        IBookReadingLockRepository BookReadingLockRepository { get; }


        /// <summary>
        /// Gets the book purchase repository.
        /// </summary>
        /// <value>
        /// The book purchase repository.
        /// </value>
        IBookPurchaseRepository BookPurchaseRepository { get; }

        /// <summary>
        /// Gets the book contract repository.
        /// </summary>
        /// <value>
        /// The book contract repository.
        /// </value>
        IBookContractRepository BookContractRepository { get; }

        /// <summary>
        /// Gets the library credit repository.
        /// </summary>
        /// <value>
        /// The library credit repository.
        /// </value>
        ILibraryCreditRepository LibraryCreditRepository { get; }

        /// <summary>
        /// Gets the library credit transaction repository.
        /// </summary>
        /// <value>
        /// The library credit transaction repository.
        /// </value>
        ILibraryCreditTransactionRepository LibraryCreditTransactionRepository { get; }

        /// <summary>
        /// Gets the book purchase credit transaction mapping.
        /// </summary>
        /// <value>
        /// The book purchase credit transaction mapping.
        /// </value>
        IBookPurchaseCreditTransactionMappingRepository BookPurchaseCreditTransactionMapping { get; }
        
        /// <summary>
        /// Sets the database connection string.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        void SetDatabaseConnectionString(string connectionString);

        #endregion
    }
}