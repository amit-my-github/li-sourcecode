using CsvHelper;
using CsvHelper.Configuration;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Document;
using LI.Core.Extensions;
using LI.Core.IO;
using LI.Logging.Log4NetLogger;
using LI.Resources.Localization;
using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.IO.Compression;

namespace LI.BusinessLayer.Nps
{

    /// <summary>
    /// Nps feedback campaign data generator class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="INpsFeedbackCampaignReportGenerator" />
    [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    [ExcludeFromCodeCoverage]
    public class NpsFeedbackCampaignReportGenerator : BusinessBase, INpsFeedbackCampaignReportGenerator
    {
        #region Member variables

        /// <summary>
        /// The directory wrapper
        /// </summary>
        private readonly IDirectoryWrapper _directoryWrapper;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

        /// <summary>
        /// The NPS directory
        /// </summary>
        private const string NpsDirectory = "Nps";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsFeedbackCampaignReportGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="directoryWrapper">The directory wrapper.</param>
        /// <param name="fileWrapper">The file wrapper.</param>
        public NpsFeedbackCampaignReportGenerator(string subSiteCode, IDirectoryWrapper directoryWrapper, IFileWrapper fileWrapper)
        {
            _directoryWrapper = directoryWrapper;
            _fileWrapper = fileWrapper;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Generates the report.
        /// </summary>
        /// <param name="npsFeedbackCampaignDetails">The NPS feedback campaign details.</param>
        /// <returns>
        /// Returns file path.
        /// </returns>
        public string GenerateReport(DataSet npsFeedbackCampaignDetails)
        {
            var filePath = string.Empty;
            var baseDirectory = ApplicationConfigurationManager.GetKey(ConfigKeys.TempDirectoryBasePath, SubSiteCode, string.Empty);
            var directoryLocation = Path.Combine(baseDirectory, NpsDirectory);
            var uploadDirectoryName = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", "LI_NPS", DateTime.Now.ToString(DateFormat.ApplicationDateTimeWithoutSecond, CultureInfo.InvariantCulture));
            try
            {
                filePath = SaveReport(npsFeedbackCampaignDetails, directoryLocation, uploadDirectoryName);
            }
            catch (FileNotFoundException e)
            {
                ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "{0} ", "File not found exception occurred " + e));
            }
            finally
            {
                Cleanup(directoryLocation, uploadDirectoryName);
            }

            return filePath;
        }

        /// <summary>
        /// Saves the report.
        /// </summary>
        /// <param name="npsFeedbackCampaignDetails">The NPS feedback campaign details.</param>
        /// <param name="directoryLocation">The directory location.</param>
        /// <param name="uploadDirectoryName">Name of the upload directory.</param>
        /// <returns>
        /// Returns the response.
        /// </returns>
        private string SaveReport(DataSet npsFeedbackCampaignDetails, string directoryLocation, string uploadDirectoryName)
        {
            var reportData = GenerateCsvReport(npsFeedbackCampaignDetails);
            if (reportData.HasItem())
            {
                var uploadDirectoryPath = GetUploadDirectoryPath(directoryLocation, uploadDirectoryName);
                var fileName = string.Format(CultureInfo.InvariantCulture, "Campaign{0}", ContentTypeHelper.GetExtension(ContentType.Csv));
                _fileWrapper.WriteAllBytes(string.Format(CultureInfo.InvariantCulture, @"{0}\{1}", uploadDirectoryPath, fileName), reportData);
            }
            var response = CreateZip(directoryLocation, uploadDirectoryName);
            return response;
        }

        /// <summary>
        /// Generates the CSV report.
        /// </summary>
        /// <param name="npsFeedbackCampaignExportData">The NPS feedback campaign export data.</param>
        /// <returns>
        /// Returns report.
        /// </returns>
        private byte[] GenerateCsvReport(DataSet npsFeedbackCampaignExportData)
        {
            byte[] reportData = null;
            if (npsFeedbackCampaignExportData != null && npsFeedbackCampaignExportData.HasData())
            {
                using (var memoryStream = new MemoryStream())
                {
                    var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                    {
                        Delimiter = "|",
                        NewLine = "\n",
                        ShouldQuote = args => true,
                        Quote = '"'
                    };
                    var writer = new StreamWriter(memoryStream);
                    var csv = new CsvWriter(writer, config);
                    csv.WriteField("Id");
                    csv.WriteField("Campaign date");
                    csv.WriteField("Nps score");
                    csv.WriteField("Nps comment");
                    csv.WriteField("Customer segment");
                    csv.WriteField("Customer subsegment");
                    csv.WriteField("Customer name");
                    csv.WriteField("User country");
                    csv.WriteField("Campaign name");
                    csv.WriteField("Contact");
                    csv.NextRecord();
                    foreach (DataRow record in npsFeedbackCampaignExportData.Tables[0].Rows)
                    {
                        if(record.Field<string>("TrackingId") != null)
                        {
                            csv.WriteField(record.Field<string>("TrackingId"));
                        }
                        else
                        {
                            var statisticId = record.Field<long>("ID").ToString(CultureInfo.InvariantCulture).PadLeft(5, '0');
                            var date = record.Field<DateTime>("CampaignDate").ToString(DateFormat.ApplicationDateTime, CultureInfo.InvariantCulture);
                            var newTrackingId = string.Format(CultureInfo.InvariantCulture, "ID-{0}-{1}", statisticId, date);
                            csv.WriteField(newTrackingId);
                        }

                        var campaignDate = record.Field<DateTime>("CampaignDate").ToString(DateFormat.UtcWithoutMillisecond, CultureInfo.InvariantCulture);
                        csv.WriteField(campaignDate);
                        csv.WriteField(record.Field<short?>("Score"));
                        csv.WriteField(record.Field<string>("Comment"));
                        csv.WriteField(record.Field<string>("CustomerSegment"));
                        csv.WriteField(record.Field<string>("CustomerSubsegment"));
                        csv.WriteField(record.Field<string>("CustomerName"));
                        csv.WriteField(record.Field<string>("Country"));
                        csv.WriteField(record.Field<string>("CampaignName"));
						csv.WriteField(record.Field<bool>("AllowContactToUser") ? TextResourceManager.GetResource(TextResourceKeys.Yes, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.No, UiCultureCode));
                        csv.NextRecord();
                    }

                    writer.Flush();
                    reportData = memoryStream.ToArray();
                }
            }
            return reportData;
        }

        /// <summary>
        /// Creates the zip.
        /// </summary>
        /// <param name="rootPath">The root path.</param>
        /// <param name="uploadDirectoryName">Name of the upload directory.</param>
        /// <returns>
        /// Returns zip path
        /// </returns>
        private string CreateZip(string rootPath, string uploadDirectoryName)
        {
            var zipFileName = string.Format(CultureInfo.InvariantCulture, @"{0}.zip", uploadDirectoryName);
            var uploadDirectoryPath = GetUploadDirectoryPath(rootPath, uploadDirectoryName);
            var zipFilePath = Path.Combine(rootPath, zipFileName);
            if (_fileWrapper.Exists(zipFilePath))
            {
                _fileWrapper.Delete(zipFilePath);
            }
            ZipFile.CreateFromDirectory(uploadDirectoryPath, zipFilePath, CompressionLevel.Fastest, false, new CompressFileEncoding());
            return _fileWrapper.Exists(zipFilePath) ? zipFilePath : string.Empty;
        }

        /// <summary>
        /// Gets the upload directory path.
        /// </summary>
        /// <param name="rootPath">The root path.</param>
        /// <param name="uploadDirectoryName">Name of the upload directory.</param>
        /// <returns>
        /// Returns directory path
        /// </returns>
        private string GetUploadDirectoryPath(string rootPath, string uploadDirectoryName)
        {
            var baseUploadPath = Path.Combine(rootPath, uploadDirectoryName);
            if (!_directoryWrapper.Exists(baseUploadPath))
            {
                _directoryWrapper.CreateDirectory(baseUploadPath);
            }
            return baseUploadPath;
        }

        /// <summary>
        /// Cleanups the specified root path.
        /// </summary>
        /// <param name="rootPath">The root path.</param>
        /// <param name="uploadDirectoryName">Name of the upload directory.</param>
        private void Cleanup(string rootPath, string uploadDirectoryName)
        {
            var baseUploadPath = Path.Combine(rootPath, uploadDirectoryName);
            if (_directoryWrapper.Exists(baseUploadPath))
            {
                foreach (var fileName in _directoryWrapper.GetFiles(baseUploadPath))
                {
                    _fileWrapper.Delete(fileName);
                }
                _directoryWrapper.Delete(baseUploadPath);
            }
        }

        #endregion

    }
}
