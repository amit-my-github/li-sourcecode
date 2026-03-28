using LI.Core.Common.Constants.Library;
using LI.Web.Areas.Administrator.Models.Library;
using LI.Web.Core.Exceptions;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;
using WebDav;

namespace LI.Web.Core.Library
{
    /// <summary>
    /// Web dav request handler class
    /// </summary>
    /// <seealso cref="IWebDavRequestHandler" />
    [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
    [ExcludeFromCodeCoverage]
    public class WebDavRequestHandler : IWebDavRequestHandler
    {

        #region Properties

        /// <summary>
        /// Gets or sets the remote path.
        /// </summary>
        /// <value>
        /// The remote path.
        /// </value>
        public string RemotePath { get; set; }

        /// <summary>
        /// Gets or sets the username.
        /// </summary>
        /// <value>
        /// The username.
        /// </value>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        /// <value>
        /// The password.
        /// </value>
        public string Password { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Puts the files.
        /// </summary>
        /// <param name="directoryName">Name of the directory.</param>
        /// <param name="libraryBookFiles">The library book files.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        /// <exception cref="WebException"></exception>
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "RemoteApplicationUrl")]
        public async Task<bool> PutFiles(string directoryName, ICollection<LibraryBookFile> libraryBookFiles)
        {
            var isSuccess = false;
            TrimRemotePath();
            using (var webDavClient = new WebDavClient(new WebDavClientParams { BaseAddress = new System.Uri(RemotePath), Credentials = new NetworkCredential(UserName, Password), Timeout = new TimeSpan(0,0,30,0)}))
            {
                var remoteDirectory = await webDavClient.Propfind(RemotePath);
                if (remoteDirectory.IsSuccessful && remoteDirectory.StatusCode == WebDavApiStatusCode.MultiStatus && IsDirectoryExist(remoteDirectory.Resources, RemotePath))
                {
                    var isDirectoryCreated = false;
                    if (!string.IsNullOrWhiteSpace(directoryName))
                    {
                        isDirectoryCreated = await CreateDirectory(webDavClient, directoryName);
                    }
                    if (isDirectoryCreated)
                    {
                        var uploadStatus = libraryBookFiles.Select(libraryBookFile => PutFile(webDavClient, libraryBookFile.FilePath, libraryBookFile.ContentType)).Select(uploadFileTask => uploadFileTask.Result).ToList();
                        isSuccess = uploadStatus.TrueForAll(x => x);
                    }
                }
                else
                {
                    throw GetWebDavException(remoteDirectory.StatusCode, "URL not exists/accessible");
                }
            }
            return isSuccess;
        }

        /// <summary>
        /// Puts the file.
        /// </summary>
        /// <param name="webDavClient">The web dav client.</param>
        /// <param name="filePath">The file path.</param>
        /// <param name="contentType">Type of the content.</param>
        /// <returns>
        /// Returns Task
        /// </returns>
        private async Task<bool> PutFile(WebDavClient webDavClient, string filePath, string contentType)
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                var remoteFilePath = $"{RemotePath}{Path.GetFileName(filePath)}";
                var fileUploadProcess = await webDavClient.PutFile(remoteFilePath, File.OpenRead(filePath), contentType);
                if (!fileUploadProcess.IsSuccessful || !(fileUploadProcess.IsSuccessful && (fileUploadProcess.StatusCode == (int)HttpStatusCode.NoContent || fileUploadProcess.StatusCode == (int)HttpStatusCode.Created)))
                {
                    throw GetWebDavException(fileUploadProcess.StatusCode, string.Concat("Failed to upload file.  ", remoteFilePath));
                }
                return fileUploadProcess.IsSuccessful;
            }
            return false;
        }
        
        /// <summary>
        /// Creates the directory.
        /// </summary>
        /// <param name="webDavClient">The web dav client.</param>
        /// <param name="directoryName">Name of the directory.</param>
        /// <returns>
        /// Returns Task
        /// </returns>
        private async Task<bool> CreateDirectory(WebDavClient webDavClient, string directoryName)
        {
            var isDirectoryExist = false;
            if (!string.IsNullOrWhiteSpace(directoryName))
            {
                var newVirtualDirectoryPath = string.Concat(RemotePath, directoryName, "/");
                var directoryInformation = await webDavClient.Propfind(newVirtualDirectoryPath);
                if (directoryInformation != null)
                {
                    if (directoryInformation.StatusCode == (int) HttpStatusCode.NotFound)
                    {
                        var createDirectory = await webDavClient.Mkcol(directoryName);
                        if (createDirectory.StatusCode == (int)HttpStatusCode.Created && createDirectory.IsSuccessful)
                        {
                            RemotePath = newVirtualDirectoryPath;
                            isDirectoryExist = true;
                        }
                        else
                        {
                            throw GetWebDavException(createDirectory.StatusCode, "Not able to create directory at " + newVirtualDirectoryPath);
                        }
                    }
                    else if (directoryInformation.IsSuccessful && directoryInformation.StatusCode == WebDavApiStatusCode.MultiStatus && IsDirectoryExist(directoryInformation.Resources, newVirtualDirectoryPath))
                    {
                        RemotePath = newVirtualDirectoryPath;
                        isDirectoryExist = true;
                    }
                    else
                    {
                        throw GetWebDavException(directoryInformation.StatusCode, "Url is not valid. " + newVirtualDirectoryPath);
                    }
                }
                else
                {
                    throw GetWebDavException((int)HttpStatusCode.NoContent, newVirtualDirectoryPath);
                }
            }
            return isDirectoryExist;
        }
        
        /// <summary>
        /// Determines whether is directory exist the specified resources.
        /// </summary>
        /// <param name="resources">The resources.</param>
        /// <param name="virtualDirectoryName">Name of the virtual directory.</param>
        /// <returns>
        ///   <c>true</c> if is directory exist the specified resources; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsDirectoryExist(IReadOnlyCollection<WebDavResource> resources, string virtualDirectoryName)
        {
            var isDirectoryExist = false;
            if (resources != null && resources.Count > 0 && virtualDirectoryName != null)
            {
                var allDirectories = resources.Where(x => x.IsCollection);
                var absolutePathOfExpectedDirectory = new System.Uri(virtualDirectoryName).AbsolutePath;
                isDirectoryExist = allDirectories.Any(x => string.Equals(x.Uri, absolutePathOfExpectedDirectory, StringComparison.OrdinalIgnoreCase));
            }

            return isDirectoryExist;
        }

        /// <summary>
        /// Trims the remote path.
        /// </summary>
        private void TrimRemotePath()
        {
            if (!string.IsNullOrWhiteSpace(RemotePath))
            {
                RemotePath = RemotePath.TrimEnd('/') + "/";
            }
        }

        /// <summary>
        /// Get the web dav exception.
        /// </summary>
        /// <param name="statusCode">The status code.</param>
        /// <param name="errorMessage">The error message.</param>
        /// <returns>
        /// Returns Web dav exception
        /// </returns>
        /// <exception cref="WebDavException"></exception>
        /// <exception cref="InvalidCredentialException"></exception>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
        private WebDavException GetWebDavException(int statusCode, string errorMessage)
        {
            var message = new StringBuilder(Environment.NewLine + "[WebDav Response]: " + errorMessage);
            message.AppendLine(Environment.NewLine + "[StatusCode]: " + statusCode.ToString(CultureInfo.InvariantCulture));
            message.AppendLine(Environment.NewLine + "[RemoteApplicationUrl]: " + RemotePath);
            return statusCode == (int)HttpStatusCode.Unauthorized
                ? new WebDavException(message.ToString(), new InvalidCredentialException(RemotePath))
                : new WebDavException(message.ToString());
        }

        #endregion
    }
}