using LI.Logging.Log4NetLogger;
using Renci.SshNet;
using Renci.SshNet.Common;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace LI.BusinessLayer.Ftp
{
    /// <summary>
    /// Sftp Client Class 
    /// </summary>
    [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sftp")]
    [ExcludeFromCodeCoverage]
    [CLSCompliant(false)]
    public class SftpClient : BusinessBase, ISftpClient
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SftpClient" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public SftpClient(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Uploads the file.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        /// <param name="directoryPath">The directory path.</param>
        /// <param name="connInfo">The connection information.</param>
        public void Upload(string filePath, string directoryPath, ConnectionInfo connInfo)
        {
            Renci.SshNet.SftpClient sftp = null;
            try
            {
                var fileName = Path.GetFileName(filePath);
                sftp = new Renci.SshNet.SftpClient(connInfo);
                sftp.Connect();
                if (sftp.IsConnected)
                {
                    var fileStream = new FileStream(filePath, FileMode.Open);
                    if (!sftp.Exists(directoryPath))
                    {
                        sftp.CreateDirectory(directoryPath);
                    }
                    sftp.UploadFile(fileStream, directoryPath + fileName);
                    ApplicationLogManager.Logger.Info($"{fileName} has been uploaded successfully");
                    sftp.Disconnect();
                }
            }
            catch (Exception ex)
            {
                if (ex is SshAuthenticationException)
                {
                    ApplicationLogManager.Logger.Error($"Sftp Credential is not correct");
                }
                throw;
            }
            finally
            {
                sftp?.Dispose();
            }
        }

        #endregion
    }
}