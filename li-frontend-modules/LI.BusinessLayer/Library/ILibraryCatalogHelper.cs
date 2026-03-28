using LI.BusinessLayer.Library.Request;
using LI.Model.BusinessModel.Library;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Interface for the library catalog helper.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ILibraryCatalogHelper : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Uploads the document.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="request">The request.</param>
        void UploadDocument(LibraryCatalogSaveResponse response, LibraryCatalogSaveRequest request);

        /// <summary>
        /// Deletes the file.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true if file has been deleted; otherwise false.
        /// </returns>
        bool DeleteFile(RemoveFileRequest request);

        /// <summary>
        /// Sends the crab request.
        /// </summary>
        /// <param name="libraryCatalogUploadRequest">The library catalog upload request.</param>
        /// <returns>
        /// Returns the document id
        /// </returns>
        string SendCrabRequest(LibraryCatalogUploadRequest libraryCatalogUploadRequest);

        #endregion
    }
}
