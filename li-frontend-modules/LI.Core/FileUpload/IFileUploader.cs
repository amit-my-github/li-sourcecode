using LI.Core.FileUpload.Data;

namespace LI.Core.FileUpload
{
    /// <summary>
    /// Interface for the file uploader.
    /// </summary>
    public interface IFileUploader
    {
        #region Methods

        /// <summary>
        /// Uploads the specified file.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the uploaded file path.
        /// </returns>
        string Upload(FileUploadRequest request);

        #endregion
    }
}