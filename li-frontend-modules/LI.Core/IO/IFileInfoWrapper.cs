using System.IO;

namespace LI.Core.IO
{
    /// <summary>
    /// Interface for the file information wrapper.
    /// </summary>
    public interface IFileInfoWrapper
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified file information exists.
        /// </summary>
        /// <param name="fileInfo">The file information to check.</param>
        /// <returns>
        /// Returns true if the file exists; false if the file does not exist or if the file is a directory.
        /// </returns>
        bool Exists(FileInfo fileInfo);

        /// <summary>
        /// Deletes the specified file information.
        /// </summary>
        /// <param name="fileInfo">The file information.</param>
        void Delete(FileInfo fileInfo);

        #endregion
    }
}
