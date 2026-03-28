using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.IO;
using LI.Core.IO.Data;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Settings;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace LI.BusinessLayer.Settings
{
    /// <summary>
    /// Batch job report uploader
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IBatchJobReportUploader" />
    public class BatchJobReportUploader : BusinessBase, IBatchJobReportUploader
    {
        #region Member variables

        /// <summary>
        /// The web dav request handler
        /// </summary>
        private readonly IWebDavRequestHandler _webDavRequestHandler;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchJobReportUploader"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="webDavRequestHandler">The web dav request handler.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
        public BatchJobReportUploader(string subSiteCode, IWebDavRequestHandler webDavRequestHandler)
        {
            _webDavRequestHandler = webDavRequestHandler;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Uploads the specified batch job report details.
        /// </summary>
        /// <param name="batchJobReportDetails">The batch job report details.</param>
        /// <returns>
        /// Returns the status as true if file has been uploaded otherwise false.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public bool Upload(BatchJobReportDetails batchJobReportDetails)
        {
            var isFileUploaded = false;
            if (batchJobReportDetails != null)
            {
                ApplicationLogManager.Logger.Info("Uploading of report has been started.");
                var basePath = ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudWebDavBasePathForBatchJobReport, SubSiteCode, string.Empty);
                var date = DateTime.Now;
                var fileName = batchJobReportDetails.FileName;
                var directories = new List<string> { batchJobReportDetails.BatchJobCode.ToUpper(CultureInfo.InvariantCulture), date.Year.ToString(CultureInfo.InvariantCulture), date.Month.ToString(CultureInfo.InvariantCulture), date.ToString(DateFormat.ApplicationDefaultShortDateReverse, CultureInfo.InvariantCulture) };
                var fileData = new MemoryStream(batchJobReportDetails.ReportData);
                var webDavRequestData = new WebDavRequestData { FileData = fileData, FilePath = fileName };
                var clientConnection = new WebDavClientConnection
                {
                    Credentials = new NetworkCredential
                    {
                        UserName = ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudUserNameForBatchJobReport, SubSiteCode, string.Empty),
                        Password = ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudPasswordForBatchJobReport, SubSiteCode, string.Empty)
                    },
                    Timeout = new TimeSpan(0, 0, 30, 0)
                };
                var fileUploadPath = string.Empty;
                if (!string.IsNullOrWhiteSpace(basePath))
                {
                    fileUploadPath = basePath.TrimEnd('/') + "/";
                }
                foreach (var directory in directories)
                {
					clientConnection.BaseAddress = new Uri(fileUploadPath);
					if (IsDirectoryCreated(clientConnection, directory, fileUploadPath))
					{
						fileUploadPath = $"{fileUploadPath}{directory}/";
					}
                }
                ApplicationLogManager.Logger.Info("Report directories has been created.");
                try
                {
                    if (!string.IsNullOrWhiteSpace(fileUploadPath))
                    {
                        clientConnection.BaseAddress = new Uri(fileUploadPath);
                        Task.Run(async () => { isFileUploaded = await _webDavRequestHandler.UploadFile(clientConnection, webDavRequestData, fileUploadPath); }).Wait();
                    }
                }
                catch (Exception ex)
                {
                    ApplicationLogManager.Logger.Error($"{fileName} couldn't be uploaded", ex);
                    throw;
                }
                
                ApplicationLogManager.Logger.Info(isFileUploaded ? $"{fileName} has been uploaded successfully." : $"{fileName} couldn't be uploaded.");
            }
            ApplicationLogManager.Logger.Info("Uploading of report has been completed");
            return isFileUploaded;
        }

		/// <summary>
		/// Determines whether directory is created or not for the specified client connection.
		/// </summary>
		/// <param name="clientConnection">The client connection.</param>
		/// <param name="directory">The directory.</param>
		/// <param name="basePath">The base path.</param>
		/// <returns>
		///  True, if directory is created for the specified client connection; otherwise false.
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