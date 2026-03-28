using LI.BusinessLayer.Document;
using LI.BusinessLayer.Library;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FileUpload;
using LI.Core.Common.Constants.Library;
using LI.Core.Extensions;
using LI.Core.FileUpload;
using LI.Core.FileUpload.Data;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Library;
using LibraryCatalogReindexTool.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using ApplicationSetting = LibraryCatalogReindexTool.Configuration.ApplicationSetting;
using ILogger = LibraryCatalogReindexTool.Logging.ILogger;

namespace LibraryCatalogReindexTool
{
    /// <summary>
    /// Processor class
    /// </summary>
    /// <seealso cref="IProcessor" />
    public class Processor : IProcessor
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The command line parser
        /// </summary>
        private readonly ICommandLineParser _commandLineParser;

        /// <summary>
        /// The library catalog manager
        /// </summary>
        private readonly ILibraryCatalogManager _libraryCatalogManager;

        /// <summary>
        /// The local content provider
        /// </summary>
        private readonly ILocalContentProvider _localContentProvider;

        /// <summary>
        /// The file uploader
        /// </summary>
        private readonly IFileUploader _fileUploader;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Processor" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="commandLineParser">The command line parser.</param>
        /// <param name="libraryCatalogManager">The library catalog manager.</param>
        /// <param name="localContentProvider">The local content provider.</param>
        /// <param name="fileUploader">The file uploader.</param>
        public Processor(ILogger logger, ICommandLineParser commandLineParser, ILibraryCatalogManager libraryCatalogManager, ILocalContentProvider localContentProvider, IFileUploader fileUploader)
        {
            _logger = logger;
            _commandLineParser = commandLineParser;
            _libraryCatalogManager = libraryCatalogManager;
            _localContentProvider = localContentProvider;
            _fileUploader = fileUploader;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the specified command line arguments.
        /// </summary>
        /// <param name="commandLineArguments">The command line arguments.</param>
        public void Process(IEnumerable<string> commandLineArguments)
        {
            var timer = Stopwatch.StartNew();
            _logger.InitializeLogging();
            try
            {
                _logger.Info(new LogData { Message = "Library catalog document re-index process has been started." });
                if (!_commandLineParser.Parse(commandLineArguments))
                {
                    return;
                }
                _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Request Parameter: [companyId] {0}", _commandLineParser.CompanyId > 0 ? _commandLineParser.CompanyId.ToString() : "Not set") });
                var companyIds = SetCompanyIds(_commandLineParser.CompanyId);
                if (companyIds.HasItem())
                {
                    _logger.Info(new LogData { Message = $"Number of companies have been found for processing: [{companyIds.Count}]" });
                    foreach (var companyId in companyIds)
                    {
                        var catalogInformation = GetLibraryCatalogInformation(companyId);
                        if (catalogInformation.HasData())
                        {
                            ProcessLibraryCatalogs(companyId, catalogInformation);
                        }
                        else
                        {
                            _logger.Info(new LogData { Message = $"No catalog document has been found for processing for the company. [CompanyId: {companyId}]" });
                        }
                    }
                }
                else
                {
                    _logger.Info(new LogData { Message = "No company has been found to process catalog documents." });
                }
                _logger.Info(new LogData { Message = "Library catalog document re-index process has been completed." });
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData { Message = ex.ToString() });
            }
            finally
            {
                _logger.Info(new LogData { Message = $"Total Time Elapsed: {timer.ElapsedMilliseconds}" });
            }
        }

        /// <summary>
        /// Sets the company ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company ids
        /// </returns>
        private static ICollection<int> SetCompanyIds(int companyId)
        {
            var catalogCompanyIds = new List<int>();
            if (companyId > 0)
            {
                catalogCompanyIds.Add(companyId);
            }
            else
            {
                var companyIds = GetCompanyIds();
                if (companyIds.HasData())
                {
                    foreach (DataRow compId in companyIds.Tables[0].Rows)
                    {
                        catalogCompanyIds.Add(Convert.ToInt32(compId["CompanyId"]));
                    }
                }
            }
            return catalogCompanyIds;
        }

        /// <summary>
        /// Processes the library catalogs.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="catalogInformation">The catalog information.</param>
        private void ProcessLibraryCatalogs(int companyId, DataSet catalogInformation)
        {
            var request = new LibraryCatalogCrabRequest { CompanyId = companyId };
            var totalRows = catalogInformation.Tables[0].Rows.Count;
            var skippedRows = 0;
            var skippedCatalogIds = new List<long>();
            _logger.Info(new LogData { Message = $"[Total: {totalRows}] records have been found for the company [CompanyId: {request.CompanyId}]" });
            foreach (DataRow catalog in catalogInformation.Tables[0].Rows)
            {
                request.CatalogId = Convert.ToInt64(catalog["Id"]);
                request.CompanyName = catalog["CompanyName"].ToString();
                if (catalog["UserId"] != DBNull.Value)
                {
                    request.UserId = Convert.ToInt32(catalog["UserId"]);
                    request.UserEmail = catalog["Email"].ToString();
                }
                else
                {
                    SetUserDetails(request);
                }
                try
                {
                    _logger.Info(new LogData { Message = $"Re-index process has been started for the catalog: [CatalogId: {request.CatalogId}], [CompanyId: {request.CompanyId}], [CompanyName: {request.CompanyName}], [UserId: {request.UserId}], [UserEmail: {request.UserEmail}]" });
                    if (Convert.ToBoolean(catalog["IsDocumentFileUploaded"]) && Convert.ToBoolean(catalog["IsUploaded"]) && !string.IsNullOrWhiteSpace(catalog["DocumentId"].ToString()) && string.IsNullOrWhiteSpace(catalog["FileLocation"].ToString()))
                    {
                        var uniqueId = catalog["UniqueId"] != DBNull.Value ? catalog["UniqueId"].ToString() : Guid.NewGuid().ToString();
                        ManageMissingAttachment(catalog["DocumentId"].ToString(), request.CompanyId, uniqueId, request.CatalogId);
                    }
                    _libraryCatalogManager.SendCrabRequest(request);
                    _logger.Info(new LogData { Message = $"Re-index process has been completed for the catalog: [CatalogId: {request.CatalogId}], [CompanyId: {request.CompanyId}], [CompanyName: {request.CompanyName}], [UserId: {request.UserId}], [UserEmail: {request.UserEmail}]" });
                }
                catch(Exception ex)
                {
                    _logger.Error(new LogData { Message = ex.ToString() });
                    skippedRows++;
                    skippedCatalogIds.Add(request.CatalogId);
                }
            }
            if (skippedRows > 0)
            {
                _logger.Warning(new LogData { Message = $"Total: [{skippedRows}/{totalRows}] records have been skipped for the company [CompanyId: {request.CompanyId}] [CatalogId(s): {string.Join(", ", skippedCatalogIds)}]" });
            }
            _logger.Info(new LogData { Message = $"Total:[{totalRows - skippedRows}/{totalRows}] records have been processed successfully for the company [CompanyId: {request.CompanyId}]" });
        }

        /// <summary>
        /// Sets the user details.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetUserDetails(LibraryCatalogCrabRequest request)
        {
            var userDetails = GetUserDetails(request.CatalogId);
            if (userDetails.HasData() && userDetails.Tables[0].Rows[0]["ActionByUserId"] != DBNull.Value)
            {
                request.UserId = Convert.ToInt32(userDetails.Tables[0].Rows[0]["ActionByUserId"]);
                request.UserEmail = userDetails.Tables[0].Rows[0]["Email"].ToString();
            }
            else
            {
                var catalogAdminUser = GetLibraryCatalogAdminUser(request.CompanyId);
                if (catalogAdminUser.HasData() && catalogAdminUser.Tables[0].Rows[0]["UserID"] != DBNull.Value)
                {
                    request.UserId = Convert.ToInt32(catalogAdminUser.Tables[0].Rows[0]["UserID"]);
                    request.UserEmail = catalogAdminUser.Tables[0].Rows[0]["Email"].ToString();
                }
            }
        }

        /// <summary>
        /// Gets the company ids.
        /// </summary>
        /// <returns>
        /// Returns company ids
        /// </returns>
        private static DataSet GetCompanyIds()
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT DISTINCT CompanyId ");
            sqlQuery.Append("FROM LibraryCatalog INNER JOIN Company ON Company.CompID = LibraryCatalog.CompanyId ");
            sqlQuery.Append("WHERE LibraryCatalog.MarkDeleted = 0 AND Company.MarkDeleted = '" + DeleteStatus.No + "' ");
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the library catalog information.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns library catalog information
        /// </returns>
        private static DataSet GetLibraryCatalogInformation(int companyId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT LibraryCatalog.Id, Company.Name AS CompanyName, LibraryCatalog.DocumentId, LibraryCatalog.IsDocumentFileUploaded, LibraryCatalog.IsUploaded, LibraryCatalog.FileLocation, LibraryCatalog.UniqueId, AppUser.UserID, AppUser.Email ");
            sqlQuery.Append("FROM LibraryCatalog INNER JOIN Company ON Company.CompID = LibraryCatalog.CompanyId ");
            sqlQuery.Append("LEFT JOIN AppUser ON AppUser.UserID = LibraryCatalog.AddedBy AND AppUser.MarkDeleted = '" + DeleteStatus.No + "' ");
            sqlQuery.Append("WHERE LibraryCatalog.CompanyId = @CompanyId AND LibraryCatalog.MarkDeleted = 0 AND Company.MarkDeleted = '" + DeleteStatus.No + "' ");
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <returns>
        /// Returns user details
        /// </returns>
        private static DataSet GetUserDetails(long catalogId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT LibraryCatalogLog.ActionByUserId, AppUser.Email ");
            sqlQuery.Append("FROM LibraryCatalogLog INNER JOIN AppUser ON AppUser.UserID = LibraryCatalogLog.ActionByUserId ");
            sqlQuery.Append("WHERE LibraryCatalogId = @LibraryCatalogId AND Action = '" + LibraryCatalogOperation.Add + "' AND AppUser.MarkDeleted = '" + DeleteStatus.No + "' ");
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@LibraryCatalogId", catalogId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the library catalog admin user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns library catalog admin user
        /// </returns>
        private static DataSet GetLibraryCatalogAdminUser(int companyId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT TOP 1 AppUser.UserID, AppUser.Email ");
            sqlQuery.Append("FROM AppUser INNER JOIN AppUserRole ON AppUserRole.UserID = AppUser.UserID ");
            sqlQuery.Append("INNER JOIN Company ON Company.CompID = AppUser.CompID ");
            sqlQuery.Append("WHERE Company.CompID = @CompanyId AND AppUserRole.Authority = '" + UserRole.LibraryCatalogAdministrator + "' AND Company.MarkDeleted = '" + DeleteStatus.No + "' AND AppUser.MarkDeleted = '" + DeleteStatus.No + "' ");
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Manages the missing attachment.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="uniqueId">The unique identifier.</param>
        /// <param name="catalogId">The catalog identifier.</param>
        private void ManageMissingAttachment(string documentId, int companyId, string uniqueId, long catalogId)
        {
            var request = new ContentRequest { DocumentId = documentId };
            var response = _localContentProvider.GetContent(request);
            if (response != null)
            {
                var data = response.Content;
                var contentType = response.ContentType;
                if (data.Length > 0 && string.Equals(contentType, ContentType.Pdf, StringComparison.OrdinalIgnoreCase))
                {
                    var fileName = string.Concat(uniqueId, FileExtension.Pdf);
                    var fileLocation = UploadFile(data, companyId, fileName);
                    if (!string.IsNullOrWhiteSpace(fileLocation))
                    {
                        SaveFileNameAndLocation(fileName, fileLocation, catalogId);
                        _logger.Info(new LogData { Message = $"Library catalog attached document has been uploaded to OwnCloud and associated record has been updated in the database. [FileName: {fileName}], [FileLocation: {fileLocation}], [DocumentId: {documentId}], [CatalogId: {catalogId}], [CompanyId: {companyId}]" });
                    }
                }
            }
        }

        /// <summary>
        /// Uploads the file.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns the uploaded file path.
        /// </returns>
        private string UploadFile(byte[] data, int companyId, string fileName)
        {
            var directories = new List<string> { companyId.ToString(CultureInfo.InvariantCulture), FileUploadBaseDirectory.Catalog };
            string fileUploadPath;
            try
            {
                var fileUploadRequest = new FileUploadRequest
                {
                    FileName = fileName,
                    Data = data,
                    BasePath = ApplicationSetting.OwnCloudPathForFileUpload,
                    UserName = ApplicationSetting.OwnCloudUserNameForFileUpload,
                    Password = ApplicationSetting.OwnCloudPasswordForFileUpload
                };
                fileUploadRequest.Directories.AddRange(directories);
                fileUploadPath = _fileUploader.Upload(fileUploadRequest);
            }
            catch (Exception)
            {
                _logger.Error(new LogData { Message = $"Catalog associated file couldn't be uploaded. [File name: {fileName}]" });
                throw;
            }
            return fileUploadPath;
        }

        /// <summary>
        /// Saves the file name and location.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="fileLocation">The file location.</param>
        /// <param name="catalogId">The catalog identifier.</param>
        private static void SaveFileNameAndLocation(string fileName, string fileLocation, long catalogId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("UPDATE LibraryCatalog SET FileLocation = @FileLocation, FileName = @FileName, Timestamp = @Timestamp WHERE Id = @CatalogId ");
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@CatalogId", catalogId);
                objDb.AddParameter("@FileLocation", fileLocation, DbType.AnsiString);
                objDb.AddParameter("@FileName", fileName, DbType.AnsiString);
                objDb.AddParameter("@Timestamp", DateTime.Now);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        #endregion
    }
}
