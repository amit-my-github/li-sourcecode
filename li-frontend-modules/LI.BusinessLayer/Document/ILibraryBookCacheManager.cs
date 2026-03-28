using LI.BusinessLayer.Document.Data;
using System.IO;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the library book cache manager.
    /// </summary>
    public interface ILibraryBookCacheManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Clears the library book cache.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        void ClearLibraryBookCache(string documentId);

        /// <summary>
        /// Gets the library book cache folder path.
        /// </summary>
        /// <param name="noOfFiles">The no of files.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns folder path.
        /// </returns>
        string GetLibraryBookCacheFolderPath(string noOfFiles, string documentId);

        /// <summary>
        /// Deletes the file.
        /// </summary>
        /// <param name="fileInfo">The file information.</param>
        void DeleteFile(FileInfo fileInfo);

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Library book cache response
        /// </returns>
        LibraryBookCacheResponse GetContent(LibraryBookCacheRequest request);

        #endregion
    }
}
