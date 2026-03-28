using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Crab;
using LI.BusinessLayer.Library.Request;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Library;
using LI.Core.Extensions;
using LI.Core.IO;
using LI.Core.IO.Data;
using LI.Data.Entity;
using LI.Data.Repository.Library;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Library;
using System;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Library catalog helper class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ILibraryCatalogHelper" />
    public class LibraryCatalogHelper : BusinessBase, ILibraryCatalogHelper
    {
        #region Member variables

        /// <summary>
        /// The library catalog unit of work
        /// </summary>
        private readonly ILibraryCatalogUnitOfWork _libraryCatalogUnitOfWork;

        /// <summary>
        /// The indexer
        /// </summary>
        private readonly IIndexer _indexer;

        /// <summary>
        /// The web dav request handler
        /// </summary>
        private readonly IWebDavRequestHandler _webDavRequestHandler;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCatalogManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="libraryCatalogUnitOfWork">The library catalog unit of work.</param>
        /// <param name="indexer">The indexer.</param>
        /// <param name="webDavRequestHandler">The web dav request handler.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
        public LibraryCatalogHelper(string subSiteCode, ILibraryCatalogUnitOfWork libraryCatalogUnitOfWork, IIndexer indexer, IWebDavRequestHandler webDavRequestHandler)
        {
            _libraryCatalogUnitOfWork = libraryCatalogUnitOfWork;
            _indexer = indexer;
            _webDavRequestHandler = webDavRequestHandler;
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
            _indexer.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _indexer.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Uploads the document.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="request">The request.</param>
        public void UploadDocument(LibraryCatalogSaveResponse response, LibraryCatalogSaveRequest request)
        {
            var documentId = string.Empty;
            if (request.Id.HasValue)
            {
                var libraryCatalog = _libraryCatalogUnitOfWork.LibraryCatalogRepository.GetLibraryCatalog(request.Id.Value, request.CompanyId);
                if (libraryCatalog != null && !string.IsNullOrWhiteSpace(libraryCatalog.DocumentId))
                {
                    documentId = libraryCatalog.DocumentId;
                }
            }
            var libraryCatalogUploadRequest = SetLibraryCatalogUploadRequest(response, request, documentId);
            string docId = SendCrabRequest(libraryCatalogUploadRequest);
            response.DocumentId = !string.IsNullOrWhiteSpace(docId) ? docId : documentId;
            response.Status = ResponseStatus.Success;
            if (string.Equals(libraryCatalogUploadRequest.Action, LibraryCatalogOperation.Add, StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(docId))
            {
                response.Status = ResponseStatus.Failure;
                ApplicationLogManager.Logger.Warn(string.Format(CultureInfo.InvariantCulture, "DocumentId is missing for the catalog! [CatalogId]: {0} [CompanyId]: {1}", request.Id, request.CompanyId));
            }
        }

        /// <summary>
        /// Deletes the file.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true if file has been deleted; otherwise false.
        /// </returns>
        public bool DeleteFile(RemoveFileRequest request)
        {
            var isFileDeleted = false;
            if (request != null && !string.IsNullOrWhiteSpace(request.FileLocation))
            {
                var fileName = request.FileLocation.Split(new[] {'/'}, StringSplitOptions.RemoveEmptyEntries).LastOrDefault();
                var baseUrl = string.Format(CultureInfo.InvariantCulture, "{0}{1}/{2}", ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudPathForFileUpload, SubSiteCode, string.Empty), request.CompanyId.ToString(CultureInfo.InvariantCulture), Core.Common.Constants.FileUpload.FileUploadBaseDirectory.Catalog);
                var clientConnection = new WebDavClientConnection { Credentials = new NetworkCredential { UserName = ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudUserNameForFileUpload, SubSiteCode, string.Empty), Password = ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudPasswordForFileUpload, SubSiteCode, string.Empty) }, Timeout = new TimeSpan(0, 0, 30, 0), BaseAddress = new Uri(request.FileLocation) };
                Task.Run(async () => { isFileDeleted = await _webDavRequestHandler.DeleteFile(clientConnection, baseUrl, fileName); }).Wait();
                if (!isFileDeleted)
                {
                    ApplicationLogManager.Logger.Warn(string.Format(CultureInfo.InvariantCulture, "Could not able to remove catalog associated file. [FileLocation]: {0}", request.FileLocation));
                }
            }
            return isFileDeleted;
        }

        /// <summary>
        /// Sends the crab request.
        /// </summary>
        /// <param name="libraryCatalogUploadRequest">The library catalog upload request.</param>
        /// <returns>
        /// Returns the document id
        /// </returns>
        public string SendCrabRequest(LibraryCatalogUploadRequest libraryCatalogUploadRequest)
        {
            var xml = LibraryCatalogXmlGenerator.Generate(libraryCatalogUploadRequest);
            var documentId = _indexer.PostData(xml, libraryCatalogUploadRequest.Action, null, libraryCatalogUploadRequest.CompanyName);
            if (!string.IsNullOrWhiteSpace(documentId))
            {
                _libraryCatalogUnitOfWork.LibraryCatalogRepository.UpdateUploadStatus(new LibraryCatalog { Id = libraryCatalogUploadRequest.CatalogId, CompanyId = libraryCatalogUploadRequest.CompanyId, DocumentId = documentId, IsUploaded = true });
            }
            return documentId;
        }

        /// <summary>
        /// Sets the library catalog upload request.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="request">The request.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns Library catalog upload request
        /// </returns>
        private static LibraryCatalogUploadRequest SetLibraryCatalogUploadRequest(LibraryCatalogSaveResponse response, LibraryCatalogSaveRequest request, string documentId)
        {
            var separator = string.IsNullOrWhiteSpace(request.OtherPublisher) || string.IsNullOrWhiteSpace(request.Annotation) ? string.Empty : "; ";
            var libraryCatalogUploadRequest = new LibraryCatalogUploadRequest
            {
                CatalogId = response.CatalogId ?? 0,
                CompanyId = request.CompanyId,
                UserId = request.ActionByUserId ?? 0,
                CompanyName = request.CompanyName,
                UserEmail = request.UserEmail,
                AccessCode = response.AccessCode,
                DocumentId = documentId,
                UniqueId = request.UniqueId,
                Title = request.Title,
                Edition = request.Edition,
                PublicationDate = request.PublicationDate,
                Isbn = request.Isbn,
                Publisher = request.Publisher,
                DocumentType = request.DocumentType,
                Action = !string.IsNullOrWhiteSpace(documentId) ? LibraryCatalogOperation.Update : LibraryCatalogOperation.Add,
                Url = response.DocumentUrl,
                SeriesName = request.SeriesName,
                PublicationNumber = request.PublicationNumber,
                IssueYear = request.IssueYear,
                SearchTerms = string.Join(separator, request.OtherPublisher, request.Annotation),
                FileLocation = request.FileLocation,
                BookCode = request.BookCode
            };
            if (request.Authors != null && request.Authors.Count > 0)
            {
                libraryCatalogUploadRequest.Authors.AddRange(request.Authors);
            }
            if (request.Keywords != null && request.Keywords.Count > 0)
            {
                libraryCatalogUploadRequest.Keywords.AddRange(request.Keywords);
            }
            if (!string.IsNullOrWhiteSpace(request.Summary))
            {
                libraryCatalogUploadRequest.Summary = request.Summary.RemoveHtml().ReplaceNewLine(" ");
            }
            if (request.LawAreas != null && request.LawAreas.Count > 0)
            {
                libraryCatalogUploadRequest.LawAreas.AddRange(request.LawAreas);
            }
            if (request.Topics != null && request.Topics.Count > 0)
            {
                libraryCatalogUploadRequest.Topics.AddRange(request.Topics);
            }
            return libraryCatalogUploadRequest;
        }

        #endregion
    }
}
