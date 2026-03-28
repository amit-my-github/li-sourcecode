using LI.Core.FileUpload.Data;
using LI.Core.IO;
using LI.Core.IO.Data;
using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace LI.Core.FileUpload
{
    /// <summary>
    /// File uploader class.
    /// </summary>
    /// <seealso cref="FileUploader" />
    public class FileUploader : IFileUploader
    {
        #region Member variables

        /// <summary>
        /// The web dav request handler
        /// </summary>
        private readonly IWebDavRequestHandler _webDavRequestHandler;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FileUploader"/> class.
        /// </summary>
        /// <param name="webDavRequestHandler">The web dav request handler.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
        public FileUploader(IWebDavRequestHandler webDavRequestHandler)
        {
            _webDavRequestHandler = webDavRequestHandler;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Uploads the specified file.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the uploaded file path.
        /// </returns>
        public string Upload(FileUploadRequest request)
        {
            var isFileUploaded = false;
            var fileUploadPath = string.Empty;
            if (request == null) return fileUploadPath;
            var basePath = request.BasePath;
            using (var fileData = new MemoryStream(request.Data))
            {
                var webDavRequestData = new WebDavRequestData { FileData = fileData, FilePath = request.FileName };
                var clientConnection = new WebDavClientConnection
                {
                    Credentials = new NetworkCredential
                    {
                        UserName = request.UserName,
                        Password = request.Password
                    },
                    Timeout = new TimeSpan(0, 0, 30, 0)
                };
                if (!string.IsNullOrWhiteSpace(basePath))
                {
                    fileUploadPath = basePath.TrimEnd('/') + "/";
                }
                foreach (var directory in request.Directories)
                {
                    fileUploadPath = GetFileUploadedUrl(clientConnection, directory, fileUploadPath);
                }
                if (!string.IsNullOrWhiteSpace(fileUploadPath))
                {
                    clientConnection.BaseAddress = new Uri(fileUploadPath);
                    Task.Run(async () => { isFileUploaded = await _webDavRequestHandler.UploadFile(clientConnection, webDavRequestData, fileUploadPath); }).Wait();
                }
            }
            return isFileUploaded && !string.IsNullOrWhiteSpace(fileUploadPath) ? Path.Combine(fileUploadPath, request.FileName) : string.Empty;
        }

        /// <summary>
        /// Gets the file uploaded URL.
        /// </summary>
        /// <param name="clientConnection">The client connection.</param>
        /// <param name="directory">The directory.</param>
        /// <param name="basePath">The base path.</param>
        /// <returns>
        /// Returns the file uploaded url
        /// </returns>
        private string GetFileUploadedUrl(WebDavClientConnection clientConnection, string directory, string basePath)
        {
            var fileUploadPath = string.Empty;
            clientConnection.BaseAddress = new Uri(basePath);
            if (IsDirectoryCreated(clientConnection, directory, basePath))
            {
                fileUploadPath = $"{basePath}{directory}/";
            }
            return fileUploadPath;
        }

        /// <summary>
        /// Determines whether the directory is created for the specified client connection.
        /// </summary>
        /// <param name="clientConnection">The client connection.</param>
        /// <param name="directory">The directory.</param>
        /// <param name="basePath">The base path.</param>
        /// <returns>
        /// Returns true, if directory created; otherwise, false.
        /// </returns>
        private bool IsDirectoryCreated(WebDavClientConnection clientConnection, string directory, string basePath)
        {
            var isDirectoryCreated = false;
            Task.Run(async () => { isDirectoryCreated = await _webDavRequestHandler.CreateDirectory(clientConnection, directory, basePath); }).Wait();
            return isDirectoryCreated;
        }

        #endregion
    }
}