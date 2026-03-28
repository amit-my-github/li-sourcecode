using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Library;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Interface for the book contract unit of work.
    /// </summary>
    public interface IBookContractUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the book contract repository.
        /// </summary>
        /// <value>
        /// The book contract repository.
        /// </value>
        IBookContractRepository BookContractRepository { get; }

        /// <summary>
        /// Gets the access code repository.
        /// </summary>
        /// <value>
        /// The access code repository.
        /// </value>
        IAccessCodeRepository AccessCodeRepository { get; }

        /// <summary>
        /// Gets the company site access repository.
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
        /// Gets the book license repository.
        /// </summary>
        /// <value>
        /// The book license repository.
        /// </value>
        IBookLicenseRepository BookLicenseRepository { get; }

        /// <summary>
        /// Gets the book purchase repository.
        /// </summary>
        /// <value>
        /// The book purchase repository.
        /// </value>
        IBookPurchaseRepository BookPurchaseRepository { get; }

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// The library collection access repository
        /// </summary>
        ILibraryCollectionAccessRepository LibraryCollectionAccessRepository { get; }
        
        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        IAppUserRepository AppUserRepository { get; }

        #endregion
    }
}
