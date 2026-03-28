using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document.Data;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.IO;
using LI.Model.BusinessModel.Content;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Library book cache manager class
    /// </summary>
    public class LibraryBookCacheManager : BusinessBase, ILibraryBookCacheManager
    {
        #region Member variables

        /// <summary>
        /// The file locker
        /// </summary>
        private static readonly ReaderWriterLockSlim FileLocker = new ReaderWriterLockSlim();

        /// <summary>
        /// The directory wrapper
        /// </summary>
        private readonly IDirectoryWrapper _directoryWrapper;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

        /// <summary>
        /// The file information wrapper
        /// </summary>
        private readonly IFileInfoWrapper _fileInfoWrapper;
        
        /// <summary>
        /// The local content provider
        /// </summary>
        private readonly ILocalContentProvider _localContentProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryBookCacheManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="directoryWrapper">The directory wrapper.</param>
        /// <param name="fileWrapper">The file wrapper.</param>
        /// <param name="fileInfoWrapper">The file information wrapper.</param>
        /// <param name="localContentProvider">The local content provider.</param>
        public LibraryBookCacheManager(string subSiteCode, IDirectoryWrapper directoryWrapper, IFileWrapper fileWrapper, IFileInfoWrapper fileInfoWrapper, ILocalContentProvider localContentProvider)
        {
            _directoryWrapper = directoryWrapper;
            _fileWrapper = fileWrapper;
            _fileInfoWrapper = fileInfoWrapper;
            _localContentProvider = localContentProvider;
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
            _localContentProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _localContentProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Clears the library book cache.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        public void ClearLibraryBookCache(string documentId)
        {
            if (!string.IsNullOrWhiteSpace(documentId))
            {
                var documentCachePath = ApplicationConfigurationManager.GetKey(ConfigKeys.DocumentOpenFileCachePath, SubSiteCode, string.Empty);
                if (!string.IsNullOrWhiteSpace(documentCachePath))
                {
                    var libraryBookCacheFolderPath = GetLibraryBookCacheFolderPath(LibraryBookCacheConfiguration.NoOfFilesInFolder, documentId);
                    documentCachePath = documentCachePath + libraryBookCacheFolderPath;
                    if (_directoryWrapper.Exists(documentCachePath))
                    {
                        var libraryFile = documentCachePath + documentId + ".xod";
                        var fileInfo = new FileInfo(libraryFile);
                        if (_fileInfoWrapper.Exists(fileInfo))
                        {
                            DeleteFile(fileInfo);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets the library book cache folder path.
        /// </summary>
        /// <param name="noOfFiles">The no of files.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns folder path.
        /// </returns>
        public string GetLibraryBookCacheFolderPath(string noOfFiles, string documentId)
        {
            var folderPath = string.Empty;
            if (!string.IsNullOrWhiteSpace(noOfFiles) && !string.IsNullOrWhiteSpace(documentId))
            {
                var folderLevel = noOfFiles.Trim().Length - 1;
                if (folderLevel > 0 && documentId.Length > folderLevel)
                {
                    var length = documentId.Length - folderLevel;
                    var path = documentId.Substring(0, length);
                    folderPath = path.Aggregate(@"\", (current, character) => current + character + @"\");
                }
            }
            return folderPath;
        }

        /// <summary>
        /// Deletes the file.
        /// </summary>
        /// <param name="fileInfo">The file information.</param>
        public void DeleteFile(FileInfo fileInfo)
        {
            FileLocker.EnterWriteLock();
            try
            {
                if (fileInfo != null && _fileWrapper.Exists(fileInfo.FullName))
                {
                    _fileInfoWrapper.Delete(fileInfo);
                }
            }
            finally
            {
                FileLocker.ExitWriteLock();
            }
        }

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Library book cache response
        /// </returns>
        [ExcludeFromCodeCoverage]
        public LibraryBookCacheResponse GetContent(LibraryBookCacheRequest request)
        {
            LibraryBookCacheResponse response = null;
            var pdfContentViewerFilePath = ApplicationConfigurationManager.GetKey(ConfigKeys.DocumentOpenFileCachePath, SubSiteCode, string.Empty);
            if (!string.IsNullOrWhiteSpace(pdfContentViewerFilePath) && request != null && !string.IsNullOrWhiteSpace(request.DocumentId))
            {
                var path = GetLibraryBookCacheFolderPath(LibraryBookCacheConfiguration.NoOfFilesInFolder, request.DocumentId);
                pdfContentViewerFilePath = pdfContentViewerFilePath + path;
                if (!_directoryWrapper.Exists(pdfContentViewerFilePath))
                {
                    _directoryWrapper.CreateDirectory(pdfContentViewerFilePath);
                }

                var contentRequest = new ContentRequest { DocumentId = request.DocumentId, DocumentUrl = request.DocumentUrl, IsFragment = request.Fragment };
                var fileName = $"{pdfContentViewerFilePath}{request.DocumentId}.xod";
                var fileInfo = new FileInfo(fileName);
                if (_fileInfoWrapper.Exists(fileInfo))
                {
                    if (DateTime.Now.Subtract(fileInfo.CreationTime).Days > LibraryBookCacheConfiguration.FileCacheDurationInDays)
                    {
                        DeleteFile(fileInfo);
                        WriteContentToFile(fileName, contentRequest);
                    }
                }
                else
                {
                    WriteContentToFile(fileName, contentRequest);
                }
                response = new LibraryBookCacheResponse();
                if (request.IsRequestedFromPdfTron)
                {
                    fileInfo = new FileInfo(fileName);
                    if (_fileInfoWrapper.Exists(fileInfo))
                    {
                        response.FileLength = fileInfo.Length;
                        response.Data = GetPartialFileContent(fileName, request.StartByteRange, request.EndByteRange);
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Writes the content to file.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="contentRequest">The content request.</param>
        [ExcludeFromCodeCoverage]
        private void WriteContentToFile(string fileName, ContentRequest contentRequest)
        {
            FileLocker.EnterWriteLock();
            try
            {
                if (!_fileWrapper.Exists(fileName))
                {
                    var fileData = _localContentProvider.GetContent(contentRequest);
                    if (fileData != null)
                    {
                        _fileWrapper.WriteAllBytes(fileName, fileData.Content);
                    }
                }
            }
            finally
            {
                FileLocker.ExitWriteLock();
            }
        }

        /// <summary>
        /// Gets the partial content of the file.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        /// <param name="startByteRange">The start byte range.</param>
        /// <param name="endByteRange">The end byte range.</param>
        /// <returns>
        /// Returns bytes
        /// </returns>
        [ExcludeFromCodeCoverage]
        private static byte[] GetPartialFileContent(string filePath, long startByteRange, long endByteRange)
        {
            using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                long numBytesToRead;
                long numBytesRead;
                if (startByteRange < 0L)
                {
                    numBytesRead = fileStream.Length + startByteRange;
                    numBytesToRead = numBytesRead - startByteRange - 1L;
                }
                else
                {
                    numBytesRead = startByteRange;
                    numBytesToRead = endByteRange;
                }
                var rangeStartIndex = numBytesRead;
                var rangeEndIndex = numBytesToRead;
                fileStream.Seek(rangeStartIndex, SeekOrigin.Begin);
                var bytesRemaining = Convert.ToInt32(rangeEndIndex - rangeStartIndex) + 1;
                var partialContent = new byte[bytesRemaining];
                while (bytesRemaining > 0)
                {
                    var bytesRead = fileStream.Read(partialContent, 0, bytesRemaining);
                    bytesRemaining -= bytesRead;
                }
                return partialContent;
            }
        }

        #endregion
    }
}
