using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Library;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Interface for the library catalog management.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ILibraryCatalogManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the document catalog detail.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The userId identifier.</param>
        /// <returns>Return document catalog details</returns>
        LibraryCatalogDocumentResponse GetCatalogDocumentDetails(string documentId, int companyId, int userId);

        /// <summary>
        /// Removes the cover image.
        /// </summary>
        /// <param name="request">The request.</param>
        void RemoveCoverImage(RemoveCoverImageRequest request);

        /// <summary>
        /// Gets the duplicate book code.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return response with duplicate book code</returns>
        LibraryCatalogInformationSaveResponse GetDuplicateBookCode(LibraryCatalogBookCodeValidationRequest request);

        /// <summary>
        /// Gets the catalog information by book code.
        /// </summary>
        /// <param name="bookCode">The book code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return book code detail</returns>
        LibraryCatalogSearchInformation GetCatalogInformationByBookCode(string bookCode, int companyId);

        /// <summary>
        /// Gets the user automatic complete list for catalog.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return user auto  complete list</returns>
        ICollection<LibraryCatalogAutoCompleteData> GetUserAutoCompleteListForCatalog(string searchText, int companyId);

        #endregion
    }
}
