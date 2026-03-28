using LI.Model.BusinessModel.Library;
using System.Collections.Generic;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Interface for the library catalog manager.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ILibraryCatalogManager : IBusinessBase
    {
        #region Methods
        
        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns operation status with id</returns>
        LibraryCatalogSaveResponse Save(LibraryCatalogSaveRequest request);

        /// <summary>
        /// Saves the library catalog information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Library catalog information save response
        /// </returns>
        LibraryCatalogInformationSaveResponse SaveLibraryCatalogInformation(LibraryCatalogInformationSaveRequest request);

        /// <summary>
        /// Sends the crab request.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendCrabRequest(LibraryCatalogCrabRequest request);

        /// <summary>
        /// Deletes the specified catalogs.
        /// </summary>
        /// <param name="deleteCatalogsRequest">The delete catalogs request.</param>
        /// <returns>
        /// Returns list of document ids
        /// </returns>
        ICollection<string> Delete(DeleteCatalogsRequest deleteCatalogsRequest);

        /// <summary>
        /// Removes the catalog documents.
        /// </summary>
        /// <param name="deleteCatalogsRequest">The delete catalogs request.</param>
        void RemoveCatalogDocuments(DeleteCatalogsRequest deleteCatalogsRequest);

        /// <summary>
        /// Removes the file.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true if file has been removed; Otherwise, false.
        /// </returns>
        bool RemoveFile(RemoveFileRequest request);

        #endregion
    }
}
