using System;
using Renci.SshNet;

namespace LI.BusinessLayer.Ftp
{

    /// <summary>
    /// Sftp Client Interface
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sftp")]
    [CLSCompliant(false)]
    public interface ISftpClient : IBusinessBase
    {
        #region Methods
        
        /// <summary>
        /// Uploads the specified file path.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        /// <param name="directoryPath">The directory path.</param>
        /// <param name="connInfo">The connection information.</param>
        void Upload(string filePath, string directoryPath, ConnectionInfo connInfo);

        #endregion
    }
}
