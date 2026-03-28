using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace LI.Core.IO
{
    /// <summary>
    /// File information wrapper class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class FileInfoWrapper : IFileInfoWrapper
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified file information exists.
        /// </summary>
        /// <param name="fileInfo">The file information to check.</param>
        /// <returns>
        /// Returns true if the file exists; false if the file does not exist or if the file is a directory.
        /// </returns>
        public bool Exists(FileInfo fileInfo)
        {
            return fileInfo.Exists;
        }
        /// <summary>
        /// Deletes the specified file information.
        /// </summary>
        /// <param name="fileInfo">The file information.</param>
        public void Delete(FileInfo fileInfo)
        {
            fileInfo.Delete();
        }

        #endregion
    }
}
