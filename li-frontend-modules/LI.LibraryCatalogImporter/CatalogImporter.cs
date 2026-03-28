using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Library;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FileUpload;
using LI.Core.Common.Constants.Library;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Core.FileUpload;
using LI.Core.FileUpload.Data;
using LI.Core.IO;
using LI.LibraryCatalogImporter.Common;
using LI.LibraryCatalogImporter.Log;
using LI.LibraryCatalogImporter.Parser.Data;
using LI.Model.BusinessModel.Library;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using ConfigKeys = LI.LibraryCatalogImporter.Common.ConfigKeys;

namespace LI.LibraryCatalogImporter
{
    /// <summary>
    /// Catalog Importer Class.
    /// </summary>
    public class CatalogImporter : ICatalogImporter
    {
        #region Member variables

        /// <summary>
        /// The library catalog management
        /// </summary>
        private readonly ILibraryCatalogManager _libraryCatalogManager;

        /// <summary>
        /// The library catalog provider
        /// </summary>
        private readonly ILibraryCatalogProvider _libraryCatalogProvider;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The directory wrapper
        /// </summary>
        private readonly IDirectoryWrapper _directoryWrapper;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

        /// <summary>
        /// The application setting manager
        /// </summary>
        private readonly IAppSettingManager _appSettingManager;

        /// <summary>
        /// The file uploader
        /// </summary>
        private readonly IFileUploader _fileUploader;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogImporter" /> class.
        /// </summary>
        /// <param name="libraryCatalogManager">The library catalog manager.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="libraryCatalogProvider">The library catalog provider.</param>
        /// <param name="directoryWrapper">The directory wrapper.</param>
        /// <param name="fileWrapper">The file wrapper.</param>
        /// <param name="appSettingManager">The application setting manager.</param>
        /// <param name="fileUploader">The file uploader.</param>
        public CatalogImporter(ILibraryCatalogManager libraryCatalogManager, ILogger logger, ILibraryCatalogProvider libraryCatalogProvider, IDirectoryWrapper directoryWrapper, IFileWrapper fileWrapper, IAppSettingManager appSettingManager, IFileUploader fileUploader)
        {
            _libraryCatalogManager = libraryCatalogManager;
            _logger = logger;
            _libraryCatalogProvider = libraryCatalogProvider;
            _directoryWrapper = directoryWrapper;
            _fileWrapper = fileWrapper;
            _appSettingManager = appSettingManager;
            _fileUploader = fileUploader;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Imports the specified library catalogs.
        /// </summary>
        /// <param name="libraryCatalogs">The library catalogs.</param>
        /// <param name="imageLookupPath">The image lookup path.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="pdfLookupPath">The PDF lookup path.</param>
        /// <param name="importType">Type of the import.</param>
        /// <returns>
        /// Push catalog information to database and solr one by one.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Log.LogData.set_Message(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public void Import(ICollection<LibraryCatalog> libraryCatalogs, string imageLookupPath, string fileName, string pdfLookupPath, string importType)
        {
            if (libraryCatalogs != null && libraryCatalogs.HasItem())
            {
                var count = 0;
                _logger.FileName = fileName;
                _logger.Info(new LogData { Message = "Import process is started:" });
                foreach (var libraryCatalog in libraryCatalogs)
                {
                    try
                    {
                        libraryCatalog.IssueYear = libraryCatalog.IssueYear.HasValue && libraryCatalog.IssueYear > 0 ? libraryCatalog.IssueYear : null;
                        var request = Mapper.Map<LibraryCatalog, LibraryCatalogSaveRequest>(libraryCatalog);
                        var catalogDetail = _libraryCatalogProvider.GetLibraryCatalog(new LibraryCatalogExistingRequest { Title = libraryCatalog.Title, CompanyId = GlobalSetting.CompanyId, Publisher = libraryCatalog.Publisher, Isbn = libraryCatalog.Isbn, BibisCode = string.Equals(importType, ParseType.BibisVanTraa, StringComparison.OrdinalIgnoreCase) ? libraryCatalog.Bibiscode : string.Empty });
                        var isUpdate = catalogDetail?.Id > 0;
                        var uniqueId = catalogDetail != null && !string.IsNullOrWhiteSpace(catalogDetail.UniqueId) ? catalogDetail.UniqueId : Guid.NewGuid().ToString();
                        request.CompanyId = GlobalSetting.CompanyId;
                        request.UniqueId = uniqueId;
                        request.Summary = libraryCatalog?.Summary;
                        request.Action = isUpdate ? LibraryCatalogOperation.Update : LibraryCatalogOperation.Add;
                        request.CompanyName = GlobalSetting.CompanyName;
                        request.UserEmail = GlobalSetting.UserEmail;
                        if (libraryCatalog != null && libraryCatalog.Urls.HasItem())
                        {
                            var data = Mapper.Map<ICollection<Parser.Data.LibraryCatalogUrl>, ICollection<Model.BusinessModel.Library.LibraryCatalogUrl>>(libraryCatalog.Urls);
                            request.LibraryCatalogUrls.AddRange(data);
                        }
                        if (isUpdate)
                        {
                            request.Id = catalogDetail.Id;
                            request.CoverImageFile = catalogDetail.CoverImageFile;
                        }
                        if (libraryCatalog != null && libraryCatalog.BookLocations.HasItem())
                        {
                            request.BookCode = string.Join("; ", libraryCatalog.BookLocations.Where(x => !string.IsNullOrWhiteSpace(x.BookCode)).Select(x => x.BookCode.Trim()));
                        }
                        request.FileName = !string.IsNullOrWhiteSpace(libraryCatalog.Document) ? libraryCatalog.Document : string.Empty;
                        request.FileLocation = UploadFile(libraryCatalog.Document, request.Id, pdfLookupPath, request.UniqueId, catalogDetail?.FileLocation);
                        request.IsDocumentFileUploaded = !string.IsNullOrWhiteSpace(request.FileLocation);
                        request.CoverImageFile = SaveCoverImage(libraryCatalog.CoverImageFile, uniqueId, isUpdate ? request.CoverImageFile : string.Empty, imageLookupPath, libraryCatalog.Isbn);
                        var response = _libraryCatalogManager.Save(request);
                        if (response != null && string.Equals(response.Status, ResponseStatus.Success, StringComparison.Ordinal) && response.CatalogId.HasValue)
                        {
                            SaveLibraryCatalogInformation(libraryCatalog, response.CatalogId ?? 0);
                            count++;
                            _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: of excel has been processed successfully", libraryCatalog.RowId), DocumentId = response.DocumentId, Title = libraryCatalog.Title, Action = request.Action, Uuid = request.UniqueId, CatalogId = catalogDetail?.Id.ToString(CultureInfo.InvariantCulture) });
                        }
                    }
                    catch (Exception e)
                    {
                        _logger.Error(new LogData { Message = e.Message + Environment.NewLine + e.StackTrace });
                    }
                }
                _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Total [{0}/{1}] number of records has been processed successfully:", count, libraryCatalogs.Count) });
                _logger.Info(new LogData { Message = "Import process is completed:" });
            }
        }

        /// <summary>
        /// Saves the cover image.
        /// </summary>
        /// <param name="primaryImage">The primary image.</param>
        /// <param name="uniqueId">The unique identifier.</param>
        /// <param name="existingCoverImageFile">The existing cover image file.</param>
        /// <param name="imageLookupPath">The image lookup path.</param>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns cover image name
        /// </returns>
        private string SaveCoverImage(string primaryImage, string uniqueId, string existingCoverImageFile, string imageLookupPath, string isbn)
        {
            var fileName = string.Empty;
            var filesInDir = new string[0];
            if (_directoryWrapper.Exists(imageLookupPath))
            {
                if (!string.IsNullOrWhiteSpace(primaryImage))
                {
                    filesInDir = _directoryWrapper.GetFiles(imageLookupPath, primaryImage);
                }
                if (filesInDir.Length == 0 && !string.IsNullOrWhiteSpace(isbn))
                {
                    var fileNameToSearch = GetTextWithoutSpecialCharacter(isbn);
                    filesInDir = _directoryWrapper.GetFiles(imageLookupPath, fileNameToSearch + "*.*");
                    if (filesInDir.Length == 0)
                    {
                        _logger.Warning(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Catalog associated cover image file not found at {0} location. Catalog Information => [ISBN]: {1} [Lookup file name]: {2}", imageLookupPath, isbn, fileNameToSearch) });
                    }
                }
                if (filesInDir.Length > 0)
                {
                    var file = filesInDir[0];
                    fileName = uniqueId + Path.GetExtension(file);
                    var libraryCatalogCoverImagePath = GetLibraryCatalogCoverImageUploadPath();
                    if (!_directoryWrapper.Exists(libraryCatalogCoverImagePath))
                    {
                        _directoryWrapper.CreateDirectory(libraryCatalogCoverImagePath);
                    }
                    if (!string.IsNullOrWhiteSpace(existingCoverImageFile))
                    {
                        DeleteImageFile(existingCoverImageFile);
                    }
                    var fileSavePath = string.Format(CultureInfo.InvariantCulture, @"{0}{1}", libraryCatalogCoverImagePath, fileName);
                    _fileWrapper.Copy(file, fileSavePath);
                }
            }
            return fileName;
        }

        /// <summary>
        /// Deletes the image file.
        /// </summary>
        /// <param name="coverImageFile">The cover image file.</param>
        private void DeleteImageFile(string coverImageFile)
        {
            var filePath = string.Format(CultureInfo.InvariantCulture, @"{0}{1}", GetLibraryCatalogCoverImageUploadPath(), coverImageFile);
            if (_fileWrapper.Exists(filePath))
            {
                _fileWrapper.Delete(filePath);
            }
        }

        /// <summary>
        /// Gets the library catalog cover image path.
        /// </summary>
        /// <returns>
        /// Returns catalog cover image path
        /// </returns>
        private string GetLibraryCatalogCoverImageUploadPath()
        {
            return _appSettingManager.GetKeyInternal<string>(ConfigKeys.LibraryCatalogCoverImageUploadPath).TrimEnd('\\') + @"\";
        }

        /// <summary>
        /// Gets the text without special character.
        /// </summary>
        /// <param name="word">The word.</param>
        /// <returns>Returns without special character string.</returns>
        private static string GetTextWithoutSpecialCharacter(string word)
        {
            return Regex.Replace(word, FileRegex.ValidFileName, "", RegexOptions.None, TimeSpan.FromSeconds(60));
        }

        /// <summary>
        /// Uploads the file.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <param name="pdfLookupPath">The PDF lookup path.</param>
        /// <param name="uniqueId">The unique identifier.</param>
        /// <param name="existingFileLocation">The existing file location.</param>
        /// <returns>
        /// Returns the uploaded file path.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Log.LogData.set_Message(System.String)")]
        private string UploadFile(string document, long? catalogId, string pdfLookupPath, string uniqueId, string existingFileLocation)
        {
            var fileUploadPath = string.Empty;
            if (_directoryWrapper.Exists(pdfLookupPath))
            {
                if (!string.IsNullOrWhiteSpace(existingFileLocation) && catalogId.HasValue)
                {
                    var isFileRemoved = _libraryCatalogManager.RemoveFile(new RemoveFileRequest { CatalogId = catalogId.Value, CompanyId = GlobalSetting.CompanyId, FileLocation = existingFileLocation });
                    if (!isFileRemoved)
                    {
                        _logger.Warning(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Could not able to remove catalog associated file. [FileLocation]: {0}", existingFileLocation) });
                    }
                }
                if (!string.IsNullOrWhiteSpace(document))
                {
                    var filesInDir = _directoryWrapper.GetFiles(pdfLookupPath, document);
                    if (filesInDir.Length > 0)
                    {
                        var file = filesInDir[0];
                        var fileName = string.Concat(uniqueId, Path.GetExtension(file));
                        var data = _fileWrapper.ReadAllBytes(file);
                        var directories = new List<string> { GlobalSetting.CompanyId.ToString(CultureInfo.InvariantCulture), FileUploadBaseDirectory.Catalog };
                        try
                        {
                            var fileUploadRequest = new FileUploadRequest
                            {
                                FileName = fileName,
                                Data = data,
                                BasePath = ApplicationConfigurationManager.GetKey(Core.Common.Constants.ConfigKeys.OwnCloudPathForFileUpload, GlobalSetting.DefaultSiteCode, string.Empty),
                                UserName = ApplicationConfigurationManager.GetKey(Core.Common.Constants.ConfigKeys.OwnCloudUserNameForFileUpload, GlobalSetting.DefaultSiteCode, string.Empty),
                                Password = ApplicationConfigurationManager.GetKey(Core.Common.Constants.ConfigKeys.OwnCloudPasswordForFileUpload, GlobalSetting.DefaultSiteCode, string.Empty)
                            };
                            fileUploadRequest.Directories.AddRange(directories);
                            fileUploadPath = _fileUploader.Upload(fileUploadRequest);
                        }
                        catch (Exception ex)
                        {
                            _logger.Error(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Catalog associated file couldn't be uploaded. [File name]: {0} [Unique id]: {1}{2}{3}", document, uniqueId, Environment.NewLine, ex) });
                            throw;
                        }
                    }
                    else
                    {
                        _logger.Warning(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Catalog associated file not found at {0} location. [Lookup file name]: {1}", pdfLookupPath, document) });
                    }
                }
            }
            return fileUploadPath;
        }

        /// <summary>
        /// Saves the library catalog information.
        /// </summary>
        /// <param name="libraryCatalog">The library catalog.</param>
        /// <param name="catalogId">The catalog identifier.</param>
        private void SaveLibraryCatalogInformation(LibraryCatalog libraryCatalog, long catalogId)
        {
            var bookRequest = new LibraryCatalogInformationSaveRequest
            {
                CatalogId = catalogId,
                ModifiedByUserId = GlobalSetting.UserId
            };
            if (libraryCatalog != null && libraryCatalog.BookLocations.HasItem())
            {
                var data = Mapper.Map<ICollection<Parser.Data.LibraryCatalogInformation>, ICollection<Model.BusinessModel.Library.LibraryCatalogInformation>>(libraryCatalog.BookLocations);
                bookRequest.LibraryCatalogInformation.AddRange(data);
                _libraryCatalogManager.SaveLibraryCatalogInformation(bookRequest);
            }
        }

        #endregion
    }
}