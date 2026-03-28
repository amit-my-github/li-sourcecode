using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Publisher;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Library Book Collection Access UnitOfWork Interface
    /// </summary>
    public interface ILibraryBookCollectionAccessUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the library collection access repository.
        /// </summary>
        /// <value>
        /// The library collection access repository.
        /// </value>
        ILibraryCollectionAccessRepository LibraryCollectionAccessRepository { get; }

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
        /// Gets the publication titles repository.
        /// </summary>
        /// <value>
        /// The publication titles repository.
        /// </value>
        IPublicationTitlesRepository PublicationTitlesRepository { get; }

        /// <summary>
        /// Gets the book purchase repository.
        /// </summary>
        /// <value>
        /// The book purchase repository.
        /// </value>
        IBookPurchaseRepository BookPurchaseRepository { get; }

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

        #endregion
    }
}