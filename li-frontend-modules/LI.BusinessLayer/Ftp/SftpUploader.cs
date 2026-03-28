using LI.Core.IO;
using Renci.SshNet;
using System;

namespace LI.BusinessLayer.Ftp
{
    /// <summary>
    /// Sftp Uploader Class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sftp")]
    [CLSCompliant(false)]
    public class SftpUploader : BusinessBase, ISftpUploader
    {
        #region Member variables

        /// <summary>
        /// The SFTP client
        /// </summary>
        private readonly ISftpClient _sftpClient;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SftpUploader" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="sftpClient">The SFTP client.</param>
        /// <param name="fileWrapper">The file wrapper.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "sftp")]
        public SftpUploader(string subSiteCode, ISftpClient sftpClient, IFileWrapper fileWrapper)
        {
            _sftpClient = sftpClient;
            _fileWrapper = fileWrapper;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the username.
        /// </summary>
        /// <value>
        /// The username.
        /// </value>
        public string Username { get; set; }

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
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _sftpClient.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _sftpClient.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Uploads the specified file path.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        public void Upload(string filePath)
        {
            if (!string.IsNullOrWhiteSpace(filePath) && _fileWrapper.Exists(filePath))
            {
                var parseUrl = new Uri(Url);
                var connInfo = new ConnectionInfo(parseUrl.Host, parseUrl.Port, Username, new PasswordAuthenticationMethod(Username, Password));
                var directoryPath = parseUrl.LocalPath;
                if (!directoryPath.EndsWith(@"/", StringComparison.Ordinal))
                {
                    directoryPath += @"/";
                }
                _sftpClient.Upload(filePath, directoryPath, connInfo);
            }
        }

        #endregion
    }
}