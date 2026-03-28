using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Ftp;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.IO;
using LI.Data.Repository.Nps;
using LI.Logging.Log4NetLogger;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;

namespace LI.BusinessLayer.Nps
{
    /// <summary>
    /// Nps feedback campaign report uploader class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="INpsFeedbackCampaignReportUploader" />
    [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public class NpsFeedbackCampaignReportUploader : BusinessBase, INpsFeedbackCampaignReportUploader
    {
        #region Member variables

        /// <summary>
        /// The batch job provider
        /// </summary>
        private readonly IBatchJobProvider _batchJobProvider;

        /// <summary>
        /// The SFTP uploader
        /// </summary>
        private readonly ISftpUploader _sftpUploader;

        /// <summary>
        /// The NPS feedback campaign report generator
        /// </summary>
        private readonly INpsFeedbackCampaignReportGenerator _npsFeedbackCampaignReportGenerator;

        /// <summary>
        /// The NPS feedback campaign repository
        /// </summary>
        private readonly INpsFeedbackCampaignRepository _npsFeedbackCampaignRepository;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

        /// <summary>
        /// The NPS directory
        /// </summary>
        private const string NpsDirectory = "Nps";

        /// <summary>
        /// The completed text
        /// </summary>
        private const string CompletedText = "Klaar";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsFeedbackCampaignReportUploader"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="batchJobProvider">The batch job provider.</param>
        /// <param name="sftpUploader">The SFTP uploader.</param>
        /// <param name="npsFeedbackCampaignReportGenerator">The NPS feedback campaign report generator.</param>
        /// <param name="npsFeedbackCampaignRepository">The NPS feedback campaign repository.</param>
        /// <param name="fileWrapper">The file wrapper.</param>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "sftp")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
        public NpsFeedbackCampaignReportUploader(string subSiteCode, IBatchJobProvider batchJobProvider, ISftpUploader sftpUploader, INpsFeedbackCampaignReportGenerator npsFeedbackCampaignReportGenerator, INpsFeedbackCampaignRepository npsFeedbackCampaignRepository, IFileWrapper fileWrapper)
        {
            _batchJobProvider = batchJobProvider;
            _sftpUploader = sftpUploader;
            _npsFeedbackCampaignReportGenerator = npsFeedbackCampaignReportGenerator;
            _npsFeedbackCampaignRepository = npsFeedbackCampaignRepository;
            _fileWrapper = fileWrapper;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _batchJobProvider.SubSiteCode = subSiteCode;
            _sftpUploader.SubSiteCode = subSiteCode;
            _npsFeedbackCampaignReportGenerator.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _batchJobProvider.UiCultureCode = uiCultureCode;
            _sftpUploader.UiCultureCode = uiCultureCode;
            _npsFeedbackCampaignReportGenerator.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Determines whether batch job is active or not.
        /// </summary>
        /// <returns>
        /// <c>true</c> if batch job is active; otherwise, <c>false</c>.
        /// </returns>
        public bool IsBatchJobActive()
        {
            return _batchJobProvider.GetStatus(BatchJobCodes.NpsResultsUploadService);
        }

        /// <summary>
        /// Uploads Nps feedback campaign data.
        /// </summary>
        /// <param name="from">From.</param>
        /// <param name="to">To.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        public string Upload(string from, string to)
        {
            _npsFeedbackCampaignRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            DateTime? startDate = null;
            DateTime? endDate = null;
            if (!string.IsNullOrWhiteSpace(from) || !string.IsNullOrWhiteSpace(to))
            {
                if (DateTime.TryParseExact(from, DateFormat.YearMonthDay, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parseDate))
                {
                    startDate = parseDate;
                }
                else
                {
                    ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Invalid start date: {0}", from));
                    return ResponseStatus.InvalidStartDate;
                }
                if (DateTime.TryParseExact(to, DateFormat.YearMonthDay, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parseEndDate))
                {
                    endDate = parseEndDate;
                }
                else
                {
                    ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Invalid end date: {0}", to));
                    return ResponseStatus.InvalidEndDate;
                }
            }
            var npsFeedbackCampaignDetails = _npsFeedbackCampaignRepository.GetNpsFeedbackCampaignDetails(startDate, endDate);
            if (!npsFeedbackCampaignDetails.HasData())
            {
                var date = CultureHelper.GetShortDate(UiCultureCode, DateTime.Now);
                ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "No nps data found for {0} date", date));
                return ResponseStatus.NoDataFound;
            }
            var filePath = _npsFeedbackCampaignReportGenerator.GenerateReport(npsFeedbackCampaignDetails);
            if (string.IsNullOrWhiteSpace(filePath))
            {
                ApplicationLogManager.Logger.Info("No file has been found for uploading");
                return ResponseStatus.NotFound;
            }
            var baseDirectory = ApplicationConfigurationManager.GetKey(ConfigKeys.TempDirectoryBasePath, SubSiteCode, string.Empty);
            var directoryLocation = Path.Combine(baseDirectory, NpsDirectory);
            var emptyFilePath = CreateEmptyFile(directoryLocation);
            UploadFile(filePath, emptyFilePath);
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Uploads the file to ftp.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        /// <param name="emptyFilePath">The empty file path.</param>
        private void UploadFile(string filePath, string emptyFilePath)
        {
            _sftpUploader.Url = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NpsSftpUrl, SubSiteCode);
            _sftpUploader.Username = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NpsSftpUserName, SubSiteCode);
            _sftpUploader.Password = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NpsSftpPassword, SubSiteCode);
            _sftpUploader.Upload(filePath);
            _sftpUploader.Upload(emptyFilePath);
            ApplicationLogManager.Logger.Info("Zip File has been uploaded successfully on sftp location");
        }

        /// <summary>
        /// Creates empty file.
        /// </summary>
        /// <param name="rootPath">The root path.</param>
        private string CreateEmptyFile(string rootPath)
        {
            var fileName = string.Format(CultureInfo.InvariantCulture, @"{0}.txt", CompletedText);
            var filepath = Path.Combine(rootPath, fileName);
            if (_fileWrapper.Exists(filepath))
            {
                _fileWrapper.Delete(filepath);
            }
            _fileWrapper.WriteAllText(filepath, "");
            return filepath;
        }

        #endregion
    }
}
