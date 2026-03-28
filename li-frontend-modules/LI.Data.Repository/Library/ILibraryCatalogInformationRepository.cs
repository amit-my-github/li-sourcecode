using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Interface for the library catalog information repository.
    /// </summary>
    public interface ILibraryCatalogInformationRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the library catalog information by document identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns catalog information</returns>
        ICollection<LibraryCatalogInformationDTO> GetLibraryCatalogInformation(string id, int companyId);

        /// <summary>
        /// Totals the library catalog book.
        /// </summary>
        /// <param name="libraryCatalogId">The library catalog identifier.</param>
        /// <returns>Return total count</returns>
        int TotalLibraryCatalogBook(long libraryCatalogId);

        /// <summary>
        /// Adds the specified library catalog information.
        /// </summary>
        /// <param name="libraryCatalogInformation">The library catalog information.</param>
        void Add(LibraryCatalogInformation libraryCatalogInformation);

        /// <summary>
        /// Updates the specified library catalog information.
        /// </summary>
        /// <param name="libraryCatalogInformation">The library catalog information.</param>
        void Update(LibraryCatalogInformation libraryCatalogInformation);

        /// <summary>
        /// Deletes the specified catalog identifier.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <param name="excludedIds">The excluded ids.</param>
        void Delete(long catalogId, ICollection<long> excludedIds);

        /// <summary>
        /// Checks the is borrow.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        bool IsCheckIn(long id);

        /// <summary>
        /// Checks the is check out user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return true if check out user otherwise,false</returns>
        bool IsCheckout(long id, int userId);

        /// <summary>
        /// Updates the is borrow status.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void UpdateBorrowStatus(long id, int? userId);

        /// <summary>
        /// Gets the catalog information by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        LibraryCatalogInformationDTO GetCatalogInformationById(long id);

        /// <summary>
        /// Is Book taken login user or not
        /// </summary>
        /// <param name="id">Catalog information id</param>
        /// <param name="userId">Login userid</param>
        /// <returns>Return true if book taken by current user otherwise false</returns>
        bool BookIsTakenCurrentUser(long id, int userId);

        /// <summary>
        /// Totals the borrowed book.
        /// </summary>
        /// <param name="libraryCatalogId">The library catalog identifier.</param>
        /// <returns></returns>
        int TotalBorrowedLibraryCatalogBook(long libraryCatalogId);

        /// <summary>
        /// Gets the library catalog by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Return library catalog info</returns>
        LibraryCatalogDTO GetLibraryCatalogById(long id);

        /// <summary>
        /// Gets the duplicate book codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="currentCatalogId">The current catalog identifier.</param>
        /// <param name="bookCodes">The book codes.</param>
        /// <param name="catalogIds">The catalog ids.</param>
        /// <returns>Return Duplicate book code</returns>
        ICollection<string> GetDuplicateBookCodes(int companyId, long currentCatalogId, ICollection<string> bookCodes, ICollection<long> catalogIds);

        /// <summary>
        /// Gets the library catalog information by book code.
        /// </summary>
        /// <param name="bookCode">The book code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return book code information</returns>
        LibraryCatalogInformationDTO GetLibraryCatalogInformationByBookCode(string bookCode, int companyId);

        /// <summary>
        /// Gets the library catalog document identifiers by book code.
        /// </summary>
        /// <param name="bookCode">The book code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return catalog document identifiers by book code</returns>
        ICollection<string> GetLibraryCatalogDocumentIdsByBookCode(string bookCode, int companyId);

        /// <summary>
        /// Gets the checkout identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Return checkout id</returns>
        int GetCheckoutId(long id);

        /// <summary>
        /// Gets the catalog book information.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <returns>Returns catalog information</returns>
        ICollection<LibraryCatalogInformationDTO> GetCatalogBookInformation(long catalogId);

        /// <summary>
        /// Determines whether is checkout book or not.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        ///   true, if is checkout book otherwise, false.
        /// </returns>
        bool IsCheckoutBook(long id);

        /// <summary>
        /// Automatics the fill book code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return maximum book code value.
        /// </returns>
        long? GetMaximumBookCode(int companyId);

        /// <summary>
        /// Gets the list of library catalog document identifier.
        /// </summary>
        /// <param name="borrower">The borrower.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns the list of library catalog document identifier</returns>
        ICollection<string> GetLibraryCatalogDocumentIds(string borrower, int companyId);

        /// <summary>
        /// Gets the book codes.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <returns>
        /// Returns the book codes
        /// </returns>
        ICollection<string> GetBookCodes(long catalogId);

        #endregion
    }
}