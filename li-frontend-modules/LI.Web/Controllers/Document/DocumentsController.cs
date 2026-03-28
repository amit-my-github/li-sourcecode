using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Content;
using LI.Core.Common.Constants.Document;
using LI.Core.Common.Constants.Search;
using LI.Core.Document;
using LI.Core.Extensions;
using LI.Core.IO;
using LI.Core.Net;
using LI.Core.Security;
using LI.Core.Solr.Data;
using LI.Core.Text;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Library;
using LI.Model.BusinessModel.Logging;
using LI.Resources.Localization;
using LI.ServiceProxy.AccessRights;
using LI.ServiceProxy.Awareness;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Document;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Library;
using LI.ServiceProxy.Logging;
using LI.ServiceProxy.Publisher;
using LI.ServiceProxy.Search;
using LI.ServiceProxy.User;
using LI.Web.Areas.Administrator.Controllers.Content;
using LI.Web.Areas.Administrator.ViewModel.Content;
using LI.Web.Areas.Administrator.ViewModel.Library;
using LI.Web.Controllers.Common;
using LI.Web.Core.Attributes;
using LI.Web.Core.Configuration;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Core.Security;
using LI.Web.Core.Services;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.Model.Document;
using LI.Web.Services.DocumentOpen;
using LI.Web.ViewModel;
using LI.Web.ViewModel.Document;
using StructureMap;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.SessionState;
using static System.FormattableString;
using ContentResult = LI.Web.Infrastructure.Results.ContentResult;
using DocumentOpenRequest = LI.Web.Services.DocumentOpen.DocumentOpenRequest;
using PdfRequest = LI.Web.Services.DocumentOpen.PdfRequest;

namespace LI.Web.Controllers.Document
{
    /// <summary>
    /// Document controller class
    /// </summary>
    [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [SessionState(SessionStateBehavior.ReadOnly)]
    public class DocumentsController : Controller
    {
        #region Member variables

        /// <summary>
        /// The result service proxy
        /// </summary>
        private IResultServiceProxy _resultService;

        /// <summary> 
        /// The alert service proxy
        /// </summary>
        private IAlertServiceProxy _alertService;

        /// <summary>
        /// The document open service manager
        /// </summary>
        private IDocumentOpenServiceManager _documentOpenServiceManager;

        /// <summary>
        /// The automatic log on token verification service
        /// </summary>
        private IAutoLogOnTokenVerificationServiceProxy _autoLogOnTokenVerificationService;

        /// <summary>
        ///The user setting service proxy
        /// </summary>
        private IUserSettingServiceProxy _userSettingService;

        /// <summary>
        /// The logging service proxy
        /// </summary>
        private ILoggingServiceProxy _loggingService;

        /// <summary>
        /// The document information service
        /// </summary>
        private IDocumentInformationServiceProxy _documentInformationService;

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;

        /// <summary>
        /// The source type service service
        /// </summary>
        private ISourceTypeServiceProxy _sourceTypeService;

        /// <summary>
        /// The book reading lock service
        /// </summary>
        private IBookReadingLockServiceProxy _bookReadingLockService;

        /// <summary>
        /// The scoped searcher service
        /// </summary>
        private IScopedSearcherServiceProxy _scopedSearcherService;

        /// <summary>
        /// The document bookmark service
        /// </summary>
        private IDocumentBookmarkServiceProxy _documentBookmarkService;

        /// <summary>
        /// The library catalog service proxy
        /// </summary>
        private ILibraryCatalogServiceProxy _libraryCatalogServiceProxy;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private IFileWrapper _fileWrapper;

        /// <summary>
        /// The document view logger service
        /// </summary>
        private IDocumentViewLoggerServiceProxy _documentViewLoggerService;

        /// <summary>
        /// The user level access right service
        /// </summary>
        private IUserLevelAccessRightServiceProxy _userLevelAccessRightService;

        /// <summary>
        /// The document annotation service proxy
        /// </summary>
        private IDocumentAnnotationServiceProxy _documentAnnotationServiceProxy;

        /// <summary>
        /// The publisher sso service
        /// </summary>
        private IPublisherSsoServiceProxy _publisherSsoService;

        /// <summary>
        /// The internal content service
        /// </summary>
        private IInternalContentServiceProxy _internalContentService;

        /// <summary>
        /// The book order service
        /// </summary>
        private IBookOrderServiceProxy _bookOrderService;

        /// <summary>
        /// The access code rights service
        /// </summary>
        private IAccessCodeRightsServiceProxy _accessCodeRightsService;

        #endregion

        #region Property

        /// <summary>
        /// Gets or sets the file wrapper.
        /// </summary>
        /// <value>
        /// The file wrapper.
        /// </value>
        public IFileWrapper FileWrapper
        {
            get { return _fileWrapper ?? (_fileWrapper = ObjectFactory.Container.GetInstance<IFileWrapper>()); }
            set { _fileWrapper = value; }
        }

        /// <summary>
        /// Gets or sets the result service.
        /// </summary>
        /// <value>
        /// The result service.
        /// </value>
        public IResultServiceProxy ResultService
        {
            get
            {
                return _resultService ?? (_resultService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IResultServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }));
            }
            set { _resultService = value; }
        }

        /// <summary>
        /// Gets or sets the alert service.
        /// </summary>
        /// <value>
        /// The alert service.
        /// </value>
        public IAlertServiceProxy AlertService
        {
            get
            {
                return _alertService ?? (_alertService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IAlertServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }));
            }
            set { _alertService = value; }
        }

        /// <summary>
        /// Gets or sets the document open service.
        /// </summary>
        /// <value>
        /// The document open service.
        /// </value>
        public IDocumentOpenServiceManager DocumentOpenService
        {
            get { return _documentOpenServiceManager ?? (_documentOpenServiceManager = ObjectFactory.Container.GetInstance<IDocumentOpenServiceManager>()); }
            set { _documentOpenServiceManager = value; }
        }

        /// <summary>
        /// Gets or sets the logging service.
        /// </summary>
        /// <value>
        /// The logging service.
        /// </value>
        public ILoggingServiceProxy LoggingService
        {
            get { return _loggingService ?? (_loggingService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<ILoggingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() })); }
            set { _loggingService = value; }
        }

        /// <summary>
        /// Gets or sets the document information service.
        /// </summary>
        /// <value>
        /// The document information service.
        /// </value>
        public IDocumentInformationServiceProxy DocumentInformationService
        {
            get { return _documentInformationService ?? (_documentInformationService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IDocumentInformationServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() })); }
            set { _documentInformationService = value; }
        }

        /// <summary>
        /// Gets or sets the automatic log on token verification service.
        /// </summary>
        /// <value>
        /// The automatic log on token verification service.
        /// </value>
        public IAutoLogOnTokenVerificationServiceProxy AutoLogOnTokenVerificationService
        {
            get { return _autoLogOnTokenVerificationService ?? (_autoLogOnTokenVerificationService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IAutoLogOnTokenVerificationServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() })); }
            set { _autoLogOnTokenVerificationService = value; }
        }

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public ILoggingManager LogManager
        {
            get { return _logManager ?? (_logManager = new LoggingManager()); }
            set { _logManager = value; }
        }

        /// <summary>
        /// Gets or sets the source type service.
        /// </summary>
        /// <value>
        /// The source type service.
        /// </value>
        public ISourceTypeServiceProxy SourceTypeService
        {
            get { return _sourceTypeService ?? (_sourceTypeService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<ISourceTypeServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() })); }
            set { _sourceTypeService = value; }
        }

        /// <summary>
        /// Gets or sets the book reading lock service.
        /// </summary>
        /// <value>
        /// The book reading lock service.
        /// </value>
        public IBookReadingLockServiceProxy BookReadingLockService
        {
            get
            {
                return _bookReadingLockService ?? (_bookReadingLockService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IBookReadingLockServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }));
            }
            set { _bookReadingLockService = value; }
        }

        /// <summary>
        /// Gets or sets the user setting service.
        /// </summary>
        /// <value>
        /// The user setting service.
        /// </value>
        public IUserSettingServiceProxy UserSettingService
        {
            get
            {
                return _userSettingService ?? (_userSettingService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IUserSettingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }));
            }
            set { _userSettingService = value; }
        }

        /// <summary>
        /// Gets or sets the scoped searcher service.
        /// </summary>
        /// <value>
        /// The scoped searcher service.
        /// </value>
        public IScopedSearcherServiceProxy ScopedSearcherService
        {
            get
            {
                return _scopedSearcherService ?? (_scopedSearcherService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IScopedSearcherServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }));
            }
            set { _scopedSearcherService = value; }
        }

        /// <summary>
        /// Gets or sets the document bookmark service.
        /// </summary>
        /// <value>
        /// The document bookmark service.
        /// </value>
        public IDocumentBookmarkServiceProxy DocumentBookmarkService
        {
            get
            {
                return _documentBookmarkService ?? (_documentBookmarkService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IDocumentBookmarkServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }));
            }
            set { _documentBookmarkService = value; }
        }

        /// <summary>
        /// Gets or sets the library catalog service.
        /// </summary>
        /// <value>
        /// The library catalog service.
        /// </value>
        public ILibraryCatalogServiceProxy LibraryCatalogService
        {
            get
            {
                return _libraryCatalogServiceProxy ?? (_libraryCatalogServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<ILibraryCatalogServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }));
            }
            set { _libraryCatalogServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the document view logger service.
        /// </summary>
        /// <value>
        /// The document view logger service.
        /// </value>
        public IDocumentViewLoggerServiceProxy DocumentViewLoggerService
        {
            get { return _documentViewLoggerService ?? (_documentViewLoggerService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IDocumentViewLoggerServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() })); }
            set { _documentViewLoggerService = value; }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is li admin.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is li admin; otherwise, <c>false</c>.
        /// </value>
        private static bool IsLIAdmin
        {
            get { return SessionManager.UserRoles != null && SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator); }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is developer.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is developer; otherwise, <c>false</c>.
        /// </value>
        private static bool IsDeveloper
        {
            get { return SessionManager.UserRoles != null && SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceDeveloper); }
        }

        /// <summary>
        /// Gets or sets the user level access right service.
        /// </summary>
        /// <value>
        /// The user level access right service.
        /// </value>
        public IUserLevelAccessRightServiceProxy UserLevelAccessRightService
        {
            get { return _userLevelAccessRightService ?? (_userLevelAccessRightService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IUserLevelAccessRightServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() })); }
            set { _userLevelAccessRightService = value; }
        }

        /// <summary>
        /// Gets or sets the document annotation service.
        /// </summary>
        /// <value>
        /// The document annotation service.
        /// </value>
        public IDocumentAnnotationServiceProxy DocumentAnnotationService
        {
            get => _documentAnnotationServiceProxy ?? (_documentAnnotationServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IDocumentAnnotationServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }));
            set => _documentAnnotationServiceProxy = value;
        }

        /// <summary>
        /// Gets or sets the publisher sso service.
        /// </summary>
        /// <value>
        /// The publisher sso service.
        /// </value>
        public IPublisherSsoServiceProxy PublisherSsoService
        {
            get => _publisherSsoService ?? (_publisherSsoService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IPublisherSsoServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }));
            set => _publisherSsoService = value;
        }

        /// <summary>
        /// Gets or sets the internal content service.
        /// </summary>
        /// <value>
        /// The internal content service.
        /// </value>
        public IInternalContentServiceProxy InternalContentService
        {
            get => _internalContentService ?? (_internalContentService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<InternalContentServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }));
            set => _internalContentService = value;
        }

        /// <summary>
        /// Gets or sets the book order service.
        /// </summary>
        /// <value>
        /// The book order service.
        /// </value>
        public IBookOrderServiceProxy BookOrderService
        {
            get => _bookOrderService ?? (_bookOrderService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<BookOrderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }));
            set => _bookOrderService = value;
        }

        /// <summary>
        /// Gets or sets the access code rights service.
        /// </summary>
        /// <value>
        /// The access code rights service.
        /// </value>
        public IAccessCodeRightsServiceProxy AccessCodeRightsService
        {
            get => _accessCodeRightsService ?? (_accessCodeRightsService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<AccessCodeRightsServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }));
            set => _accessCodeRightsService = value;
        }

        #endregion

        #region Actions

        /// <summary>
        /// Default action method for document page.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns document view.
        /// </returns>
        [SuppressMessage("ReSharper", "Html.PathError")]
        public ActionResult Index(DocumentRequest request)
        {

            if (request == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            var isValidOpenByUrlRequest = false;
            if (!string.IsNullOrWhiteSpace(request.UrlChecksum) && !string.IsNullOrWhiteSpace(request.Url))
            {
                isValidOpenByUrlRequest = IsValidCheckSum(request);
                if (!isValidOpenByUrlRequest)
                {
                    return Redirect("~/AppError?" + GeneralQueryStringKey.ErrorType + "=" + GeneralQueryStringValue.InvalidQueryString);
                }
            }
            var autoLogOnTokenResult = DoAutoLogOnProcess(request.AutoLogOnToken);
            if (autoLogOnTokenResult != null)
            {
                return autoLogOnTokenResult;
            }
            var documentOpenParameter = SetDocumentOpenParameter(request);
            var model = new DocumentViewModel { IsAnnotationEnable = AppSettingManager.AnnotationEnabled };
            //Login check, if user not logged-in then redirect to login page
            if (!IsUserLoggedIn() || !CommonFunction.IsValidMultipleSessionsToken())
            {
                if (documentOpenParameter.IsTreeCall)
                {
                    Response.StatusCode = 401; //If document open request come from tree and session time out
                    return View(model);
                }
                string redirectUrl = GetRedirectUrl(request);
                model.StartupScript = "RedirectToLoginParent('" + redirectUrl.Replace("'", "\'") + "');";
                return View(model);
            }
            if (string.IsNullOrWhiteSpace(request.DocumentId) && string.IsNullOrWhiteSpace(request.Url) && string.IsNullOrWhiteSpace(request.TreeSource) && request.IsTreeCall != "1")
            {
                ShowMessage(DocumentMessageType.DocumentNotFoundOrNoAccess, documentOpenParameter.IsTreeCall, ref model, string.Empty);
                return View(model);
            }
            LogForDocumentsVisitedAndReferenceLink(request);
            LogParallelPrecedentsEvent(request);
            CommonFunction.LogUserVisit(false, !documentOpenParameter.IsTreeCall, Request != null && Request.Url != null ? WebsiteUrlManager.GetHttpsUrl(Request.Url.AbsoluteUri) : string.Empty);
            var actionResult = CheckLocalDocument(request, model, isValidOpenByUrlRequest);
            return actionResult ?? ProcessDocument(request, documentOpenParameter);
        }
        
        /// <summary>
        /// Opens print light box.
        /// </summary>
        /// <returns>Returns print light box partial view</returns>
        public ActionResult Print()
        {
            return PartialView(PartialViewPath.PrintDocumentTree);
        }

        /// <summary>
        /// Gets the document catalog cover image.
        /// </summary>
        /// <param name="catalogId">The document identifier.</param>
        /// <returns>Return cover image content</returns>
        public ActionResult GetCatalogDocumentCoverImage(long catalogId)
        {
            ActionResult catalogActionResult = null;
            if (catalogId > 0)
            {
                var imageName = LibraryCatalogService.GetCatalogDocumentCoverImage(catalogId);
                var filePath = string.Format(CultureInfo.InvariantCulture, @"{0}\{1}", AppSettingManager.LibraryCatalogCoverImagePath.Trim().TrimEnd(Convert.ToChar("\\", CultureInfo.InvariantCulture)), imageName);
                if (FileWrapper.Exists(filePath))
                {
                    byte[] fileData = FileWrapper.ReadAllBytes(filePath);
                    if (fileData.Length > 0)
                    {
                        catalogActionResult = File(fileData, MimeMapping.GetMimeMapping(filePath));
                    }
                }
            }
            return catalogActionResult;
        }

        /// <summary>
        /// Gets the and update borrow details.
        /// </summary>
        /// <param name="libraryCatalogInformationRequest">The library catalog information request.</param>
        /// <returns>Return the add and update borrow status</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public JsonResult UpdateBorrowStatus(LibraryCatalogBorrowRequestViewModel libraryCatalogInformationRequest)
        {
            LibraryCatalogBorrowResponse response = null;
            if (libraryCatalogInformationRequest != null)
            {
                var request = new LibraryCatalogBorrowRequest
                {
                    CompanyId = SessionManager.CompanyId ?? 0,
                    Id = libraryCatalogInformationRequest.Id,
                    Action = libraryCatalogInformationRequest.Action,
                    DocumentId = libraryCatalogInformationRequest.DocumentId,
                    LogOnUserId = SessionManager.UserId ?? 0,
                    UserId = libraryCatalogInformationRequest.UserId > 0 ? libraryCatalogInformationRequest.UserId : SessionManager.UserId ?? 0
                };
                response = LibraryCatalogService.UpdateBorrowStatus(request);
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }
        /// <summary>
        /// Loads the catalog information.
        /// </summary>
        /// <param name="catalogInformationViewModel">The catalog information view model.</param>
        /// <returns>Return the light box of partial view with message</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadCatalogInformation(CatalogInformationViewModel catalogInformationViewModel)
        {
            var userId = SessionManager.UserId ?? 0;
            if (userId > 0 && catalogInformationViewModel.BorrowedByUserId > 0 && catalogInformationViewModel.BorrowedByUserId == userId)
            {
                catalogInformationViewModel.BookBorrowedByCurrentUser = true;
            }
            return PartialView(PartialViewPath.CatalogInformation, catalogInformationViewModel);
        }

        /// <summary>
        /// Exports to PDF.
        /// </summary>
        /// <param name="pdfDocumentViewModel">The PDF document view model.</param>
        /// <returns>Returns the pdf file</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.Model.WriteDocumentOpenLogRequest.set_Message(System.String)")]
        public ActionResult ExportToPdf(PdfDocumentViewModel pdfDocumentViewModel)
        {
            ActionResult exportActionResult = null;
            if (pdfDocumentViewModel != null && !string.IsNullOrWhiteSpace(pdfDocumentViewModel.Documents))
            {
                var documents = pdfDocumentViewModel.Documents.Split(',');
                if (documents.Length > ConfigurationParameter.MaxExportOrPrintDocSize)
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, string.Format(CultureInfo.InvariantCulture, TextResources.MaxDocumentExportWarningMessage, ConfigurationParameter.MaxExportOrPrintDocSize));
                }
                var pdfRequest = SetRequestParameterForHtmltoPdf();
                pdfRequest.Documents = documents;
                pdfRequest.DocumentHeader = pdfDocumentViewModel.DocumentHeader;
                pdfRequest.LawDate = pdfDocumentViewModel.LawDate;
                var response = DocumentOpenService.GetPdf(pdfRequest);
                if (response.Response != null)
                {
                    if (response.Response.Status == ResponseStatus.Success && response.Response.Data.HasItem())
                    {
                        exportActionResult = File(response.Response.Data, "application/pdf", string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", documents.Count() > 1 ? TextResources.DocumentsFrom : TextResources.DocumentFrom, InternalContentController.GetTextWithoutSpecialCharacter(string.IsNullOrWhiteSpace(pdfDocumentViewModel.DocumentHeader) ? documents[0] : pdfDocumentViewModel.DocumentHeader), FileExtension.Pdf));
                    }
                    if (response.Response.Status == ResponseStatus.DocumentNotFoundOrNoAccess)
                    {
                        var errorId = Guid.NewGuid().ToString();
                        var writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                        {
                            Message = "Response Status: " + ResponseStatus.DocumentNotFound,
                            DocId = string.Join(",", response.Response.FailedIds),
                            MachineName = string.Empty,
                            LogType = LogType.Error,
                            ErrorId = errorId
                        };
                        if (!string.IsNullOrWhiteSpace(writeDocumentOpenLogRequest.DocId))
                        {
                            GetDocumentInformationForLogging(writeDocumentOpenLogRequest);
                        }
                        LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
                        var model = new DocumentViewModel { IsAnnotationEnable = AppSettingManager.AnnotationEnabled };
                        ShowMessage(DocumentMessageType.DocumentNotFoundOrNoAccess, false, ref model, errorId);
                        exportActionResult = View("Index", model);
                    }
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(response.ErrorId))
                    {
                        var model = new DocumentViewModel { IsAnnotationEnable = AppSettingManager.AnnotationEnabled };
                        ShowMessage(DocumentMessageType.UnableToOpenDocument, false, ref model, response.ErrorId);
                        exportActionResult = View("Index", model);
                    }
                }
            }
            return exportActionResult ?? new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Gets the partial content of the file.
        /// </summary>
        /// <param name="documentRequest">The document request.</param>
        /// <returns>
        /// Returns partial file content.
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.Model.WriteDocumentOpenLogRequest.set_Message(System.String)")]
        public ActionResult GetPartialFileContent(DocumentRequest documentRequest)
        {
            ActionResult result = null;
            if (!IsUserLoggedIn() || !CommonFunction.IsValidMultipleSessionsToken())
            {
                return new HttpStatusCodeResult((int)HttpStatusCode.Unauthorized);
            }
            if (documentRequest != null)
            {
                var documentOpenParameter = SetDocumentOpenParameter(documentRequest);
                var documentOpenRequest = new DocumentOpenRequest();
                SetPdfTronParameter(documentOpenRequest);
                SetRequestParameter(ref documentOpenRequest, documentRequest, documentOpenParameter);
                FilterDocumentOpenRequest(documentOpenRequest);
                var response = DocumentOpenService.GetDocument(documentOpenRequest, documentRequest.OpenFrom, documentRequest.SearchText);
                if (response?.Response != null)
                {
                    var docOpenResponse = response.Response;
                    if (string.Equals(docOpenResponse.Status, ContentResponseStatus.Success, StringComparison.OrdinalIgnoreCase) && docOpenResponse.DocumentData != null)
                    {
                        result = new RangeFileContentResult(docOpenResponse.DocumentData, ContentType.Binary, documentRequest.DocumentId + ".xod", DateTime.Now, docOpenResponse.FileLength);
                    }
                    else
                    {
                        var writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                        {
                            Message = string.Equals(docOpenResponse.Status, ContentResponseStatus.CustomError, StringComparison.OrdinalIgnoreCase) ? docOpenResponse.CustomErrorMessage : "Response Status: " + docOpenResponse.Status,
                            MainUrl = !string.IsNullOrWhiteSpace(docOpenResponse.RedirectUrl) ? docOpenResponse.RedirectUrl : documentRequest.Url,
                            DocId = !string.IsNullOrWhiteSpace(docOpenResponse.DocumentId) ? docOpenResponse.DocumentId : documentRequest.DocumentId,
                            MachineName = string.Empty,
                            SearchText = documentRequest.SearchText,
                            SourceFrom = documentRequest.OpenFrom,
                            LogType = LogType.Warning
                        };
                        LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
                    }
                }
            }
            else
            {
                result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return result;
        }

        /// <summary>
        /// Gets the book reading lock message light-box.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="bookStatus">The book status.</param>
        /// <returns>
        /// Returns the book reading lock message light-box.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult BookReadingLockMessage(string source, string bookStatus)
        {
            var headerText = string.Empty;
            if (string.Equals(bookStatus, BookStatus.Locked, StringComparison.OrdinalIgnoreCase))
            {
                headerText = TextResources.BookReadingLockLockHeader;
            }
            else if (string.Equals(bookStatus, BookStatus.NoLicense, StringComparison.OrdinalIgnoreCase))
            {
                headerText = TextResources.ContentViewerBookNoLicenseHeader;
            }
            else if (string.Equals(bookStatus, BookStatus.Terminate, StringComparison.OrdinalIgnoreCase))
            {
                headerText = TextResources.ContentViewerBookTerminateHeader;
            }
            var bookReadingLockViewModel = new BookReadingLockViewModel
            {
                HeaderText = headerText,
                BookStatus = bookStatus,
                Users = string.Equals(bookStatus, BookStatus.NoLicense, StringComparison.OrdinalIgnoreCase) || string.Equals(bookStatus, BookStatus.Terminate, StringComparison.OrdinalIgnoreCase) ? null : BookReadingLockService.GetUsers(source, GetUserId())
            };
            return PartialView(PartialViewPath.BookReadingLockMessage, bookReadingLockViewModel);
        }

        /// <summary>
        /// Updates the book reading lock.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateBookReadingLock(string source)
        {
            var isValidMultipleSessionsToken = CommonFunction.IsValidMultipleSessionsToken();
            if (!IsUserLoggedIn() || !isValidMultipleSessionsToken)
            {
                var location = string.Format(CultureInfo.InvariantCulture, "{0}UserMenu/LogOff?{1}=F", WebsiteUrlManager.WebsiteBaseAddress, GeneralQueryStringKey.HomeLogOff);
#pragma warning disable S3358 // Ternary operators should not be nested
                HttpContext.Response.Headers["Location"] = !isValidMultipleSessionsToken ? location : Request.UrlReferrer != null ? location : string.Empty;
#pragma warning restore S3358 // Ternary operators should not be nested
                return new HttpStatusCodeResult((int)HttpStatusCode.Unauthorized);
            }
            var bookReadingLock = new BookReadingLock
            {
                Source = source,
                UserId = GetUserId()
            };
            var status = BookReadingLockService.Update(bookReadingLock);
            return string.IsNullOrWhiteSpace(status)
                ? new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData)
                : (ActionResult)Json(LightBoxResult.GetResult(true, false, false, status), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the release book lock light-box.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns the release book lock light-box.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadReleaseBookLock(string source)
        {
            return PartialView(PartialViewPath.ReleaseBookLock, source);
        }

        /// <summary>
        /// Releases the book lock.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReleaseBookLock(string source)
        {
            if (!IsUserLoggedIn())
            {
                return Json(null, ContentType.ApplicationJson, Encoding.UTF8);
            }
            var bookReadingLock = new BookReadingLock
            {
                Source = source,
                UserId = GetUserId()
            };
            var isDelete = BookReadingLockService.Delete(bookReadingLock);
            return Json(LightBoxResult.GetResult(isDelete, false, false), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Performs the scoped search.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the scoped the search documents.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult PerformScopedSearch(ScopedSearcherRequestViewModel request)
        {
            if (request != null && IsUserLoggedIn())
            {
                var scopedSearcherRequest = Mapper.Map<ScopedSearcherRequestViewModel, ScopedSearcherRequest>(request);
                scopedSearcherRequest.UserId = GetUserId();
                var searchResults = Mapper.Map<ICollection<ScopedSearcherResult>, ICollection<ScopedSearcherResultViewModel>>(ScopedSearcherService.Execute(scopedSearcherRequest));
                return Json(searchResults, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(null, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the highlight terms.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the highlight terms.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetHighlightTerms(ScopedSearcherRequestViewModel request)
        {
            if (request != null && IsUserLoggedIn())
            {
                var scopedSearcherRequest = Mapper.Map<ScopedSearcherRequestViewModel, ScopedSearcherRequest>(request);
                scopedSearcherRequest.UserId = GetUserId();
                var highlightTerms = ScopedSearcherService.GetHighlightTerms(scopedSearcherRequest);
                return Json(highlightTerms, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(null, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Add/Remove document bookmark.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult AddRemoveDocumentBookmark(DocumentBookmarkRequest request)
        {
            ICollection<DocumentBookmarkViewModel> bookmarks = null;
            if (request != null && IsUserLoggedIn())
            {
                var documentBookmark = Mapper.Map<DocumentBookmarkRequest, DocumentBookmark>(request);
                documentBookmark.UserId = SessionManager.UserId ?? 0;
                if (request.Id > 0)
                {
                    DocumentBookmarkService.UpdateBookmarkName(documentBookmark);
                }
                else
                {
                    if (request.IsAdd)
                    {
                        DocumentBookmarkService.Add(documentBookmark);
                    }
                    else
                    {
                        DocumentBookmarkService.Delete(documentBookmark);
                    }
                }
                var documentBookmarks = GetDocumentBookmarks(request.Source);
                if (documentBookmarks.HasItem())
                {
                    bookmarks = Mapper.Map<ICollection<DocumentBookmark>, ICollection<DocumentBookmarkViewModel>>(documentBookmarks);
                }
            }
            return Json(bookmarks, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the bookmark.
        /// </summary>
        /// <param name="bookmarkName">Name of the bookmark.</param>
        /// <param name="isAddBookmark">if set to true,if add.</param>
        /// <param name="id">The bookmark document id.</param>
        /// <returns>Return the bookmark view model for partial view</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadBookmark(string bookmarkName, bool isAddBookmark, long id)
        {
            ActionResult bookmarkActionResult;
            if (SessionManager.UserId.HasValue)
            {
                var editBookmarkViewModel = new BookmarkViewModel()
                {
                    Name = bookmarkName,
                    IsAdd = isAddBookmark,
                    Id = id
                };
                bookmarkActionResult = PartialView(PartialViewPath.AddEditBookmark, editBookmarkViewModel);
            }
            else
            {
                bookmarkActionResult = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return bookmarkActionResult;
        }

        /// <summary>
        /// Logs the usage.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        [HttpPost]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LogUsage(string documentId)
        {
            if (!string.IsNullOrWhiteSpace(documentId))
            {
                DocumentViewLoggerService.DocumentViewLogUsage(new DocumentViewLoggerRequest
                {
                    UserId = GetUserId(),
                    DocumentId = documentId
                });
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the catalog user selection.
        /// </summary>
        /// <param name="libraryCatalogUserSelectionViewModel">The library catalog user selection view model.</param>
        /// <returns>Return partial view for user selection</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadCatalogUserSelection(LibraryCatalogUserSelectionViewModel libraryCatalogUserSelectionViewModel)
        {
            return PartialView(PartialViewPath.CatalogUserSelection, libraryCatalogUserSelectionViewModel);
        }

        /// <summary>
        /// Automatics the complete user catalog list.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>Return auto complete user list</returns>
        [HttpGet]
        public ActionResult AutoCompleteUserCatalogList(string query)
        {
            var autoCompleteUserList = LibraryCatalogService.GetUserAutoCompleteListForCatalog(query, SessionManager.CompanyId ?? 0);
            var userList = new List<AutoCompleteUser>();
            if (autoCompleteUserList.HasItem())
            {
                userList.AddRange(autoCompleteUserList.Select(items => new AutoCompleteUser
                {
                    Data = items.UserId,
                    Value = items.UserName
                }));
            }
            var result = new AutoCompleteUserResults
            {
                Query = query,
                Suggestions = userList
            };
            return new JsonNetActionResult(result);
        }

        /// <summary>
        /// Determines whether the specified identifier is checkout.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Return checkout id</returns>
        [HttpGet]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetCheckoutId(long id)
        {
            var checkoutId = 0;
            if (id > 0)
            {
                checkoutId = LibraryCatalogService.GetCheckoutId(id);
            }
            return Json(checkoutId, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Updates the check in status.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <returns>Returns the check-in updated status</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult UpdateCheckInStatus(long id)
        {
            if (id > 0)
            {
                LibraryCatalogService.UpdateCheckInStatus(new LibraryCatalogBorrowRequest { LogOnUserId = SessionManager.UserId ?? 0, Id = id, CompanyId = SessionManager.CompanyId ?? 0 });
                return Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the catalog check in confirmation.
        /// </summary>
        /// <param name="checkInConfirmationViewModel">The check in confirmation view model.</param>
        /// <returns>Return partial view for check in confirmation</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadCatalogCheckInConfirmation(CheckInConfirmationViewModel checkInConfirmationViewModel)
        {
            return PartialView(PartialViewPath.CheckInConfirmation, checkInConfirmationViewModel);
        }

        /// <summary>
        /// Saves the document annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult SaveDocumentAnnotation(DocumentAnnotationViewModel request)
        {
            if (request != null && request.SourceId > 0 && IsUserLoggedIn())
            {
                var documentAnnotationRequest = Mapper.Map<DocumentAnnotationViewModel, DocumentAnnotationRequest>(request);
                documentAnnotationRequest.UserId = GetUserId();
                return Json(DocumentAnnotationService.SaveDocumentAnnotation(documentAnnotationRequest), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the document annotation.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <returns>
        /// Returns XML forms data format string.
        /// </returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetDocumentAnnotation(int sourceId)
        {
            return sourceId > 0
                ? Json(DocumentAnnotationService.GetDocumentAnnotation(sourceId, GetUserId()), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet)
                : Json(null, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the ecli references.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns ecli references
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetEcliReferences(EcliReferenceRequest request)
        {
            if (request != null && IsUserLoggedIn())
            {
                var referenceSearchRequest = new ReferenceSearchRequest
                {
                    DocumentId = request.DocumentId,
                    UserId = GetUserId()
                };
                var result = ScopedSearcherService.GetReferenceDocuments(referenceSearchRequest);
                return Json(result, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(new List<ReferenceSearchDocument>(), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Saves the document annotation dossier note mapping.
        /// </summary>
        /// <param name="documentAnnotationDossierNoteMappingViewModel">The document annotation dossier note mapping view model.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult SaveDocumentAnnotationDossierNoteMapping(DocumentAnnotationDossierNoteMappingViewModel documentAnnotationDossierNoteMappingViewModel)
        {
            if (documentAnnotationDossierNoteMappingViewModel != null && DataValidator.IsValid(documentAnnotationDossierNoteMappingViewModel.DossierNoteId.ToString(CultureInfo.InvariantCulture), documentAnnotationDossierNoteMappingViewModel.Hash))
            {
                var documentAnnotationDossierNoteMappingRequest = Mapper.Map<DocumentAnnotationDossierNoteMappingViewModel, DocumentAnnotationDossierNoteMappingRequest>(documentAnnotationDossierNoteMappingViewModel);
                documentAnnotationDossierNoteMappingRequest.UserId = SessionManager.UserId ?? 0;
                return Json(DocumentAnnotationService.SaveDocumentAnnotationDossierNoteMapping(documentAnnotationDossierNoteMappingRequest), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the document annotation dossier note details.
        /// </summary>
        /// <param name="annotationId">The annotation identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetDocumentAnnotationDossierNoteDetails(string annotationId, int sourceId)
        {
            var documentAnnotationDossierNoteMappingViewModel = new DocumentAnnotationDossierNoteMappingViewModel();
            if (!string.IsNullOrWhiteSpace(annotationId) && sourceId > 0)
            {
                var documentAnnotationDossierNoteDetails = DocumentAnnotationService.GetDocumentAnnotationDossierNoteDetails(annotationId, sourceId, SessionManager.UserId ?? 0);
                if (documentAnnotationDossierNoteDetails != null)
                {
                    documentAnnotationDossierNoteMappingViewModel.DossierNoteId = documentAnnotationDossierNoteDetails.DossierNoteId;
                    documentAnnotationDossierNoteMappingViewModel.DossierId = documentAnnotationDossierNoteDetails.DossierId;
                    documentAnnotationDossierNoteMappingViewModel.Hash = DataValidator.GetHash(documentAnnotationDossierNoteDetails.DossierId.ToString(CultureInfo.InvariantCulture));
                    return Json(documentAnnotationDossierNoteMappingViewModel, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return Json(null, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Deletes the document annotation dossier note mapping.
        /// </summary>
        /// <param name="annotationId">The annotation identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult DeleteDocumentAnnotationDossierNoteMapping(string annotationId, int sourceId)
        {
            if (!string.IsNullOrWhiteSpace(annotationId) && sourceId > 0)
            {
                var request = new DeleteDocumentAnnotationDossierNoteMappingRequest
                {
                    AnnotationId = annotationId,
                    SourceId = sourceId,
                    UserId = SessionManager.UserId ?? 0
                };
                return Json(DocumentAnnotationService.DeleteDocumentAnnotationDossierNoteMapping(request), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Finds the similar cases.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return similar case response.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.Required)]
        public JsonResult FindSimilarCase(SimilarCaseSearchRequest request)
        {
            string redirectUrl = null;
            string message = null;
            if (request != null && !string.IsNullOrWhiteSpace(request.SourceDocumentId) && CommonFunction.IsEnableEnhancedJurisprudenceViewerFeature())
            {
                if (request.ChunkIds != null && request.ChunkIds.Count > 0)
                {
                    var filteredChunkIds = request.ChunkIds.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
                    if (filteredChunkIds.Count > 0)
                    {
                        TempData[GeneralTempDataKeyName.SimilarDocumentChunkIds] = filteredChunkIds;
                    }
                }
                var searchSessionId = !string.IsNullOrWhiteSpace(request.SearchSessionId) ? request.SearchSessionId : Guid.NewGuid().ToString();
                redirectUrl = Invariant($"search?pp.id={request.SourceDocumentId.ToUrlEncode()}&pp.ssid={searchSessionId.ToUrlEncode()}");
            }
            else
            {
                message = TextResources.InvalidRequestMessage;
            }
            return Json(new { RedirectUrl = redirectUrl, Message = message }, ContentType.ApplicationJson, Encoding.UTF8);
        }


        /// <summary>
        /// Searches the similar document reference.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>Return search similar document references response.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult SearchSimilarDocumentReference(string documentId)
        {
            string redirectUrl = null;
            string message = null;
            if (!string.IsNullOrWhiteSpace(documentId) && CommonFunction.IsEnableEnhancedJurisprudenceViewerFeature())
            {
                var searchFcFilter = ScopedSearcherService.GetDocumentSearchFcFilter(documentId);
                if (!string.IsNullOrWhiteSpace(searchFcFilter))
                {
                    redirectUrl = Invariant($"search?q=&fq={searchFcFilter.ToUrlEncode()}");
                }
                else
                {
                    message = TextResources.AdvanceJurisprudenceOtherReferenceNotFoundMessage;
                }
            }
            else
            {
                message = TextResources.InvalidRequestMessage;
            }
            return Json(new { RedirectUrl = redirectUrl, Message = message }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// open copy document information light box.
        /// </summary>
        /// <param name="reference">The reference.</param>
        /// <param name="selectedText">The selected text.</param>
        /// <returns>
        /// copy library document information partial view
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult CopyDocumentInformation(string reference, string selectedText)
        {
            var model = new CopyLibraryDocumentInfoViewModel
            {
                Reference = reference,
                SelectedText = selectedText
            };
            return PartialView(PartialViewPath.CopyLibraryDocumentInformation, model);
        }

        /// <summary>
        /// Loads the advance jurisprudence selection overview.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadAdvanceJurisprudenceSelectionOverview(AdvanceJurisprudenceSelectionOverviewViewModel request)
        {
            return PartialView(PartialViewPath.AdvanceJurisprudenceSelectionOverview, request);
        }

        /// <summary>
        /// Loads the book order.
        /// </summary>
        /// <param name="title">The title.</param>
        /// <param name="bibisCode">The bibis code.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns book order partial view
        /// </returns>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "bibis")]
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LoadBookOrder(string title, string bibisCode, string documentId)
        {
            var model = new BookOrderViewModel { ShowForm = true };
            var contactEmailAddress = AccessCodeRightsService.GetContactEmailAddress(SessionManager.CompanyId ?? 0);
            if (string.IsNullOrWhiteSpace(contactEmailAddress))
            {
                model.ShowForm = false;
                model.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.BookOrderContactEmailNotFoundMessage, MessageType = MessageType.Error };
                return PartialView(PartialViewPath.BookOrder, model);
            }
            model.Title = title;
            model.BibisCode = bibisCode;
            model.UserName = SessionManager.UserFullName;
            model.UserEmail = SessionManager.UserEmailAddress;
            model.Department = SessionManager.UserDepartment;
            model.DocumentId = documentId;
            return PartialView(PartialViewPath.BookOrder, model);
        }

        /// <summary>
        /// Sends the book order.
        /// </summary>
        /// <param name="bookOrderViewModel">The book order view model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SendBookOrder(BookOrderViewModel bookOrderViewModel)
        {
            if (bookOrderViewModel != null && !string.IsNullOrWhiteSpace(bookOrderViewModel.DocumentId) && ModelState.IsValid)
            {
                var request = Mapper.Map<BookOrderViewModel, BookOrderRequest>(bookOrderViewModel);
                request.CompanyName = SessionManager.CompanyName;
                request.CompanyId = SessionManager.CompanyId ?? 0;
                BookOrderService.SendBookOrder(request);
                bookOrderViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.BookOrderSuccessMessage, MessageType = MessageType.Success };
                return PartialView(PartialViewPath.BookOrder, bookOrderViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the document.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documentOpenParameter">The document open parameter.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        private ActionResult ProcessDocument(DocumentRequest request, DocumentOpenParameter documentOpenParameter)
        {
            if (!string.IsNullOrWhiteSpace(request.TreeSource) && !string.IsNullOrWhiteSpace(request.IsDigibieb) && string.Equals(request.IsDigibieb, "1", StringComparison.Ordinal))
            {
                var pdfContentViewerModel = new PdfContentViewerModel();
                var documentResponse = DocumentInformationService.GetDocumentBySource(request.TreeSource);
                if (string.IsNullOrWhiteSpace(documentResponse.DocumentId) || !documentResponse.SourceId.HasValue || documentResponse.SourceId.Value <= 0)
                {
                    ShowErrorMessage(request, pdfContentViewerModel);
                }
                else
                {
                    pdfContentViewerModel.SourceId = documentResponse.SourceId;
                    pdfContentViewerModel.IsAllowUserLevelAccessRight = UserLevelAccessRightService.HasAccessBasedOnUserLevel(GetUserId(), request.TreeSource);
                    pdfContentViewerModel.BookStatus = pdfContentViewerModel.IsAllowUserLevelAccessRight ? BookStatus.Success : GetBookLockStatus(request.TreeSource);
                    pdfContentViewerModel.DocumentId = documentResponse.DocumentId;
                    pdfContentViewerModel.HidePrintOption = !string.IsNullOrWhiteSpace(SessionManager.CompanyType) && (string.Equals(SessionManager.CompanyType, CompanyType.University, StringComparison.OrdinalIgnoreCase) || string.Equals(SessionManager.CompanyType, CompanyType.Alumni, StringComparison.OrdinalIgnoreCase));
                    pdfContentViewerModel.PageNumber = 1;
                    pdfContentViewerModel.TitleText = request.TreeSource;
                    pdfContentViewerModel.Source = request.TreeSource;
                    pdfContentViewerModel.SearchText = request.SearchText;
                    var userProfileResponse = UserSettingService.GetUserProfile(SessionManager.UserId ?? 0);
                    pdfContentViewerModel.UserName = userProfileResponse.FullName;
                    pdfContentViewerModel.CompanyName = userProfileResponse.CompanyName;
                    pdfContentViewerModel.Password = GetPdftronEncryptedPassword();
                    pdfContentViewerModel.Publisher = documentResponse.Publisher;
                    pdfContentViewerModel.PublicationYear = documentResponse.PublicationYear;
                    pdfContentViewerModel.Authors = string.Join("; ", documentResponse.Authors);
                    if (request.PageNumber > 0)
                    {
                        if (!string.IsNullOrWhiteSpace(request.AnnotationId))
                        {
                            pdfContentViewerModel.OpenAnnotationPanel = true;
                            pdfContentViewerModel.AnnotationId = request.AnnotationId;
                        }
                        else
                        {
                            pdfContentViewerModel.ShowBookmarkPane = true;
                        }
                        pdfContentViewerModel.PageNumber = request.PageNumber;
                    }
                    if (pdfContentViewerModel.BookStatus != BookStatus.Locked && pdfContentViewerModel.BookStatus != BookStatus.NoLicense && pdfContentViewerModel.BookStatus != BookStatus.Terminate)
                    {
                        SetDocumentChapterDetail(pdfContentViewerModel);
                    }
                    SetDocumentBookmarks(pdfContentViewerModel);
                    LogLibraryBookOpen(documentResponse.DocumentId, false);
                    if (request.ClearCache && (IsLIAdmin || IsDeveloper))
                    {
                        DocumentOpenService.ClearDigibiebCache(documentResponse.DocumentId, SubSiteManager.GetSubSiteCode());
                    }
                    GetPublisherSsoUrlDetails(pdfContentViewerModel);
                }
                return View("PdfContentViewer", pdfContentViewerModel);
            }
            var model = new DocumentViewModel { IsAnnotationEnable = AppSettingManager.AnnotationEnabled };
            if (!string.IsNullOrWhiteSpace(request.TreeSource))
            {
                //Open naslag tree document when fallback is ON
                OpenLocalTreeDocument(request.TreeSource, documentOpenParameter.IsTreeCall, request.IsBrowseMode, ref model);
                return View(model);
            }
            var docOpenRequest = new DocumentOpenRequest();
            SetRequestParameter(ref docOpenRequest, request, documentOpenParameter);
            SetHighlighterParameter(ref docOpenRequest, request, documentOpenParameter);
            var result = GetFallbackStatus(request, docOpenRequest, documentOpenParameter);
            return result ?? GetDocument(request, docOpenRequest, documentOpenParameter);
        }

        /// <summary>
        /// Sets the document chapter detail.
        /// </summary>
        /// <param name="pdfContentViewerModel">The PDF content viewer model.</param>
        private void SetDocumentChapterDetail(PdfContentViewerModel pdfContentViewerModel)
        {
            if (!string.IsNullOrWhiteSpace(pdfContentViewerModel.Source))
            {
                var documentChapterDetail = DocumentInformationService.GetDocumentChapterDetailBySource(pdfContentViewerModel.Source, SessionManager.UserId ?? 0);
                pdfContentViewerModel.DocumentChapterDetail.AddRange(Mapper.Map<ICollection<DocumentChapterDetail>, ICollection<DocumentChapterDetailViewModel>>(documentChapterDetail));
            }
        }

        /// <summary>
        /// Gets the fallback status.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="docOpenRequest">The document open request.</param>
        /// <param name="documentOpenParameter">The document open parameter.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.Model.WriteDocumentOpenLogRequest.set_Message(System.String)")]
        private ActionResult GetFallbackStatus(DocumentRequest request, DocumentOpenRequest docOpenRequest, DocumentOpenParameter documentOpenParameter)
        {
            ActionResult result = null;
            var model = new DocumentViewModel { IsAnnotationEnable = AppSettingManager.AnnotationEnabled };
            if (!documentOpenParameter.ForceDocumentOpenWithoutFallback)
            {
                var checkFallbackResponse = DocumentOpenService.GetFallbackStatus(docOpenRequest, request.OpenFrom, request.SearchText);
                if (checkFallbackResponse != null)
                {
                    WriteDocumentOpenLogRequest writeDocumentOpenLogRequest;
                    var errorId = Guid.NewGuid().ToString();
                    switch (checkFallbackResponse.Status)
                    {
                        case ContentResponseStatus.Success:
                            result = ProcessFallbackResponse(checkFallbackResponse, request, docOpenRequest, documentOpenParameter);
                            break;
                        case ContentResponseStatus.NoAccess:
                            writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                            {
                                Message = "Response Status: " + ContentResponseStatus.NoAccess,
                                MainUrl = !string.IsNullOrWhiteSpace(docOpenRequest.Url) ? docOpenRequest.Url : string.Empty,
                                DocId = !string.IsNullOrWhiteSpace(checkFallbackResponse.DocumentId) ? checkFallbackResponse.DocumentId : docOpenRequest.DocumentId,
                                MachineName = string.Empty,
                                SearchText = request.SearchText,
                                SourceFrom = request.OpenFrom,
                                LogType = LogType.Warning,
                                ErrorId = errorId
                            };
                            LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
                            ShowMessage(DocumentMessageType.NoAccess, documentOpenParameter.IsTreeCall, ref model, errorId);
                            result = View(model);
                            break;
                        case ContentResponseStatus.DocumentNotFound:
                            writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                            {
                                Message = "Response Status: " + ContentResponseStatus.DocumentNotFound,
                                MainUrl = !string.IsNullOrWhiteSpace(docOpenRequest.Url) ? docOpenRequest.Url : string.Empty,
                                DocId = !string.IsNullOrWhiteSpace(checkFallbackResponse.DocumentId) ? checkFallbackResponse.DocumentId : docOpenRequest.DocumentId,
                                MachineName = string.Empty,
                                SearchText = request.SearchText,
                                SourceFrom = request.OpenFrom,
                                LogType = LogType.Warning,
                                ErrorId = errorId
                            };
                            if (!string.IsNullOrWhiteSpace(writeDocumentOpenLogRequest.DocId))
                            {
                                GetDocumentInformationForLogging(writeDocumentOpenLogRequest);
                            }
                            LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
                            ShowMessage(DocumentMessageType.DocumentNotFound, documentOpenParameter.IsTreeCall, ref model, errorId);
                            result = View(model);
                            break;
                        case ContentResponseStatus.BackEndError:
                            writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                            {

                                Message = "Response Status: " + ContentResponseStatus.BackEndError,
                                MainUrl = !string.IsNullOrWhiteSpace(docOpenRequest.Url) ? docOpenRequest.Url : string.Empty,
                                DocId = !string.IsNullOrWhiteSpace(checkFallbackResponse.DocumentId) ? checkFallbackResponse.DocumentId : docOpenRequest.DocumentId,
                                MachineName = string.Empty,
                                SearchText = request.SearchText,
                                SourceFrom = request.OpenFrom,
                                LogType = LogType.Error,
                                ErrorId = errorId
                            };
                            if (!string.IsNullOrWhiteSpace(writeDocumentOpenLogRequest.DocId))
                            {
                                GetDocumentInformationForLogging(writeDocumentOpenLogRequest);
                            }
                            LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
                            ShowMessage(DocumentMessageType.BackEndError, documentOpenParameter.IsTreeCall, ref model, errorId);
                            result = View(model);
                            break;
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Processes the fallback response.
        /// </summary>
        /// <param name="checkFallbackResponse">The check fallback response.</param>
        /// <param name="request">The request.</param>
        /// <param name="docOpenRequest">The document open request.</param>
        /// <param name="documentOpenParameter">The document open parameter.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private ActionResult ProcessFallbackResponse(FallbackStatusResponse checkFallbackResponse, DocumentRequest request, DocumentOpenRequest docOpenRequest, DocumentOpenParameter documentOpenParameter)
        {
            ActionResult result = null;
            var skip = false;
            if (checkFallbackResponse.DocumentData != null)
            {
                docOpenRequest.DocumentData = checkFallbackResponse.DocumentData;
            }
            docOpenRequest.PresentationType = GetPresentationType(request, checkFallbackResponse);
            if (!documentOpenParameter.IsFragment && checkFallbackResponse.ShowLawBrowser && checkFallbackResponse.DocumentData != null && !string.IsNullOrWhiteSpace(checkFallbackResponse.DocumentData.Id) && !string.IsNullOrWhiteSpace(checkFallbackResponse.DocumentData.LawId))
            {
                result = GetLawDetails(checkFallbackResponse, request);
                docOpenRequest.PresentationType = PresentationType.LawBrowser;
                skip = true;
            }
            else if (checkFallbackResponse.ShowJurisprudenceViewer && ExecuteFallback(request, checkFallbackResponse, checkFallbackResponse.IsBook) && checkFallbackResponse.DocumentData != null && !string.IsNullOrWhiteSpace(checkFallbackResponse.DocumentData.Id))
            {
                docOpenRequest.ForceFallback = true;
                documentOpenParameter.ShowJurisprudenceViewer = true;
                docOpenRequest.PresentationType = PresentationType.JurisprudenceViewer;
                docOpenRequest.ParallelPrecedentHighlighting = CommonFunction.IsEnableEnhancedJurisprudenceViewerFeature();
                docOpenRequest.EnableHighlighting = !CommonFunction.IsEnableEnhancedJurisprudenceViewerFeature() && docOpenRequest.EnableHighlighting;
                documentOpenParameter.DocumentTitle = checkFallbackResponse.DocumentData.PrimaryTitle;
                skip = true;
            }
            else if (ExecuteFallback(request, checkFallbackResponse, checkFallbackResponse.IsBook))
            {
                docOpenRequest.ForceFallback = true;
                if (!documentOpenParameter.IsFragment && (checkFallbackResponse.AllowLocalPresentation || string.Equals(request.ResultClicked, "1", StringComparison.Ordinal)))
                {
                    documentOpenParameter.IsLocalPresentation = true;
                    docOpenRequest.PresentationType = PresentationType.LocalContentPresentation;
                    docOpenRequest.Fragment = true;
                    documentOpenParameter.IsBook = checkFallbackResponse.IsBook;
                    documentOpenParameter.IsFallbackOn = checkFallbackResponse.IsFallbackOn;
                    documentOpenParameter.IsPBLocalPresentation = string.Equals(PublisherName.Praktizijnsbibliotheek, checkFallbackResponse.DocumentData.Publisher, StringComparison.OrdinalIgnoreCase);
                }
            }
            if (!skip && string.Equals(docOpenRequest.DocumentData.DocumentVisibility, DocumentVisibility.Catalog) && !request.PreventCatalog)
            {
                result = GetDocumentCatalogDetails(request, checkFallbackResponse, docOpenRequest.DocumentData.TitleText, docOpenRequest.CompanyId);
            }
            if (!skip && string.Equals(docOpenRequest.DocumentData.DocumentVisibility, DocumentVisibility.InternalContent, StringComparison.OrdinalIgnoreCase) && !request.PreventViewer)
            {
                result = GetInternalContentDetails(request, checkFallbackResponse, docOpenRequest.CompanyId);
            }
            return result;
        }

        /// <summary>
        /// Gets the document catalog details.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="checkFallbackResponse">The check fallback response.</param>
        /// <param name="titleText">The title text.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return the view of document catalog</returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.Model.WriteDocumentOpenLogRequest.set_Message(System.String)")]
        private ActionResult GetDocumentCatalogDetails(DocumentRequest request, FallbackStatusResponse checkFallbackResponse, string titleText, int companyId)
        {
            ActionResult result;
            var catalogDocumentDetails = LibraryCatalogService.GetCatalogDocumentDetailsById(request.DocumentId, companyId, SessionManager.UserId ?? 0);
            var documentModel = new CatalogDocumentViewModel();
            if (catalogDocumentDetails?.LibraryCatalog != null)
            {
                catalogDocumentDetails.LibraryCatalog.Title = !string.IsNullOrEmpty(titleText) ? titleText : catalogDocumentDetails.LibraryCatalog.Title;
                catalogDocumentDetails.LibraryCatalog.Author = catalogDocumentDetails.Authors != null && catalogDocumentDetails.Authors.Count > 0 ? string.Join(", ", catalogDocumentDetails.Authors) : string.Empty;
                catalogDocumentDetails.LibraryCatalog.Keyword = catalogDocumentDetails.Keywords != null && catalogDocumentDetails.Keywords.Count > 0 ? string.Join(", ", catalogDocumentDetails.Keywords) : string.Empty;
                if (catalogDocumentDetails.LawAreas != null && catalogDocumentDetails.LawAreas.Count > 0)
                {
                    catalogDocumentDetails.LibraryCatalog.LawAreas.AddRange(catalogDocumentDetails.LawAreas);
                }
                catalogDocumentDetails.LibraryCatalog.Urls.AddRange(catalogDocumentDetails.Urls);
                documentModel.LibraryCatalog = Mapper.Map<LibraryCatalogDocument, LibraryCatalogDocumentViewModel>(catalogDocumentDetails.LibraryCatalog);
                documentModel.LibraryCatalog.LibraryCatalogInformation.AddRange(catalogDocumentDetails.LibraryCatalogInformation);
                documentModel.IsAllowToBorrowLibraryCatalog = SessionManager.IsAllowToBorrowLibraryCatalog;
                documentModel.CurrentUserId = SessionManager.UserId ?? 0;
                documentModel.FromPublicPage = request.FromPublicPage && (SessionManager.UserRoles.Contains(UserRole.LibraryCatalogPublicPageAdministrator) || SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator));
                documentModel.FromCatalogAdminPage = request.FromCatalogAdminPage && (SessionManager.UserRoles.Contains(UserRole.LibraryCatalogAdministrator) || SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator));
                SetShowPlaceCodeLocation(documentModel);
                documentModel.LibraryCatalog.Topic = catalogDocumentDetails.Topics != null && catalogDocumentDetails.Topics.Count > 0 ? string.Join(", ", catalogDocumentDetails.Topics) : string.Empty;
                if (catalogDocumentDetails.LibraryCatalog.IsUploaded && catalogDocumentDetails.LibraryCatalog.IsDocumentFileUploaded)
                {
                    documentModel.DocumentUrl = string.Format(CultureInfo.InvariantCulture, @"{0}/{1}?{2}", WebsiteUrlManager.WebsiteBaseAddress + CommonConstants.Documents, request.DocumentId, CatalogDocument.PreventCatalog);
                }
                SetLanguageTranslation(documentModel);
                var model = new DocumentViewModel
                {
                    CatalogDocumentViewModel = documentModel,
                    ShowCatalogPresentation = true,
                    DocumentId = request.DocumentId,
                    IsAnnotationEnable = AppSettingManager.AnnotationEnabled,
                    IsReadView = GetReadViewStatus(checkFallbackResponse.IsBook, request.IsBrowseMode, checkFallbackResponse.IsFallbackOn, checkFallbackResponse.AllowLocalPresentation)
                };
                RegisterLocalContentSetting(ref model);
                result = View(model);
            }
            else
            {
                var model = new DocumentViewModel { IsAnnotationEnable = AppSettingManager.AnnotationEnabled };
                var errorId = Guid.NewGuid().ToString();
                var writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                {
                    Message = "Response Status: " + ContentResponseStatus.DocumentNotFound,
                    MainUrl = !string.IsNullOrWhiteSpace(request.Url) ? request.Url : string.Empty,
                    DocId = !string.IsNullOrWhiteSpace(checkFallbackResponse.DocumentId) ? checkFallbackResponse.DocumentId : request.DocumentId,
                    MachineName = string.Empty,
                    SearchText = request.SearchText,
                    SourceFrom = request.OpenFrom,
                    LogType = LogType.Warning,
                    ErrorId = errorId
                };
                if (!string.IsNullOrWhiteSpace(writeDocumentOpenLogRequest.DocId))
                {
                    GetDocumentInformationForLogging(writeDocumentOpenLogRequest);
                }
                LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
                ShowMessage(DocumentMessageType.DocumentNotFound, false, ref model, errorId);
                result = View(model);
            }
            return result;
        }

        /// <summary>
        /// Sets the show place code location.
        /// </summary>
        /// <param name="documentModel">The document model.</param>
        private static void SetShowPlaceCodeLocation(CatalogDocumentViewModel documentModel)
        {
            documentModel.IsShowPlaceCode = documentModel.LibraryCatalog.LibraryCatalogInformation.Any(x => !string.IsNullOrWhiteSpace(x?.PlaceCode));
            documentModel.IsShowLocation = documentModel.LibraryCatalog.LibraryCatalogInformation.Any(x => !string.IsNullOrWhiteSpace(x?.Location));
        }

        /// <summary>
        /// Sets the language translation.
        /// </summary>
        /// <param name="documentModel">The document model.</param>
        private static void SetLanguageTranslation(CatalogDocumentViewModel documentModel)
        {
            if (documentModel?.LibraryCatalog != null)
            {
                var uiCultureCode = CultureManager.GetCurrentUiCultureCode();
                if (!string.IsNullOrWhiteSpace(documentModel.LibraryCatalog.DocumentType))
                {
                    var resourceKey = string.Format(CultureInfo.InvariantCulture, "LibraryCatalog_DocumentType_{0}", GetResourceName(documentModel.LibraryCatalog.DocumentType));
                    var resourceValue = TextResourceManager.GetResource(resourceKey, uiCultureCode);
                    if (!string.Equals(resourceKey, resourceValue, StringComparison.OrdinalIgnoreCase))
                    {
                        documentModel.LibraryCatalog.DocumentType = resourceValue;
                    }
                }
                var lawAreas = new List<string>();
                if (documentModel.LibraryCatalog.LawAreas != null && documentModel.LibraryCatalog.LawAreas.Count > 0)
                {
                    foreach (var lawArea in documentModel.LibraryCatalog.LawAreas)
                    {
                        if (!string.IsNullOrWhiteSpace(lawArea))
                        {
                            var resourceKey = string.Format(CultureInfo.InvariantCulture, "LibraryCatalog_LawArea_{0}", GetResourceName(lawArea));
                            var resourceValue = TextResourceManager.GetResource(resourceKey, uiCultureCode);
                            if (!string.Equals(resourceKey, resourceValue, StringComparison.OrdinalIgnoreCase))
                            {
                                lawAreas.Add(resourceValue);
                            }
                        }
                    }
                }
                documentModel.LibraryCatalog.LawArea = lawAreas.Count > 0 ? string.Join(", ", lawAreas) : string.Empty;
                if (documentModel.LibraryCatalog.LibraryCatalogInformation != null)
                {
                    var materialValuesToHideCheckInCheckout = AppSettingManager.LibraryCatalogMaterialValuesToDisableCheckInCheckout.Split(new[] { '#' }, StringSplitOptions.RemoveEmptyEntries);
                    var placeValuesToHideCheckInCheckout = AppSettingManager.LibraryCatalogPlaceValuesToDisableCheckInCheckout.Split(new[] { '#' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var libraryCatalogInformation in documentModel.LibraryCatalog.LibraryCatalogInformation)
                    {
                        libraryCatalogInformation.HideCheckInAndCheckout = !(materialValuesToHideCheckInCheckout.ContainsWithoutCase(libraryCatalogInformation.Material) || placeValuesToHideCheckInCheckout.ContainsWithoutCase(libraryCatalogInformation.Place?.Trim()));
                        if (!string.IsNullOrWhiteSpace(libraryCatalogInformation.Material))
                        {
                            var resourceKey = string.Format(CultureInfo.InvariantCulture, "LibraryCatalog_Material_{0}", GetResourceName(libraryCatalogInformation.Material));
                            var resourceValue = TextResourceManager.GetResource(resourceKey, uiCultureCode);
                            if (!string.Equals(resourceKey, resourceValue, StringComparison.OrdinalIgnoreCase))
                            {
                                libraryCatalogInformation.Material = resourceValue;
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets the name of the resource.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>Name of name of the resource</returns>
        private static string GetResourceName(string key)
        {
            return Regex.Replace(key.ToUpperInvariant().ReplaceAll(new[] { ",", "/", "\\", ";", ":", "-", "(", ")" }, ""), "\\s+", "_", RegexOptions.None, TimeSpan.FromSeconds(60));
        }

        /// <summary>
        /// Sets the document open parameter.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Document open parameter
        /// </returns>
        private static DocumentOpenParameter SetDocumentOpenParameter(DocumentRequest request)
        {
            var documentOpenParameter = new DocumentOpenParameter
            {
                Highlight = !(!string.IsNullOrWhiteSpace(request.Highlight) && string.Equals(request.Highlight, "0", StringComparison.Ordinal)),
                IsTreeCall = !string.IsNullOrWhiteSpace(request.IsTreeCall) && string.Equals(request.IsTreeCall, "1", StringComparison.Ordinal),
                IsFragment = !string.IsNullOrWhiteSpace(request.Fragment) && string.Equals(request.Fragment, "true", StringComparison.OrdinalIgnoreCase),
                IsBooleanWildcardSearch = !string.IsNullOrWhiteSpace(request.IsBooleanWildcardSearch) && string.Equals(request.IsBooleanWildcardSearch, "1", StringComparison.Ordinal)
            };

            if (!string.IsNullOrWhiteSpace(request.IsFromPhp) && string.Equals(request.IsFromPhp, "1", StringComparison.Ordinal)) documentOpenParameter.IsRequestFromPhp = true;
            if (!string.IsNullOrWhiteSpace(request.EnableFallback) && string.Equals(request.EnableFallback, "1", StringComparison.Ordinal))
            {
                documentOpenParameter.ForceBackEndCall = true;
            }
            else if (!string.IsNullOrWhiteSpace(request.EnableFallback) && string.Equals(request.EnableFallback, "0", StringComparison.Ordinal))
            {
                documentOpenParameter.ForceDocumentOpenWithoutFallback = true;
            }
            if (documentOpenParameter.IsTreeCall) documentOpenParameter.ForceBackEndCall = true;
            return documentOpenParameter;
        }

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="docOpenRequest">The document open request.</param>
        /// <param name="documentOpenParameter">The document open parameter.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        private ActionResult GetDocument(DocumentRequest request, DocumentOpenRequest docOpenRequest, DocumentOpenParameter documentOpenParameter)
        {
            var model = new DocumentViewModel { IsAnnotationEnable = AppSettingManager.AnnotationEnabled };
            FilterDocumentOpenRequest(docOpenRequest);
            var response = DocumentOpenService.GetDocument(docOpenRequest, request.OpenFrom, request.SearchText);
            var docOpenResponse = response.Response;
            if (docOpenResponse != null)
            {
                if (string.Equals(docOpenResponse.SourceType, SourceType.Digibieb, StringComparison.OrdinalIgnoreCase))
                {
                    LogLibraryBookOpen(request.DocumentId, true);
                }
                return ShowDocument(docOpenResponse, docOpenRequest, request, documentOpenParameter);
            }
            if (!string.IsNullOrWhiteSpace(response.RedirectUrlOnError) && !documentOpenParameter.IsTreeCall)
            {
                return Redirect(response.RedirectUrlOnError);
            }
            ShowMessage(DocumentMessageType.UnableToOpenDocument, documentOpenParameter.IsTreeCall, ref model, response.ErrorId);
            return View(model);
        }

        /// <summary>
        /// Logs the library book open.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="isDocumentOpenFromChapter">if set to true ,is document open from chapter.</param>
        private void LogLibraryBookOpen(string documentId, bool isDocumentOpenFromChapter)
        {
            if (!string.IsNullOrWhiteSpace(documentId))
            {
                DocumentViewLoggerService.DocumentViewLogUsage(new DocumentViewLoggerRequest
                {
                    UserId = GetUserId(),
                    DocumentId = documentId,
                    IsLibraryBookOpenEvent = true,
                    IsLibraryDocumentOpenFromChapter = isDocumentOpenFromChapter
                });
            }
        }

        /// <summary>
        /// Shows the document.
        /// </summary>
        /// <param name="docOpenResponse">The document open response.</param>
        /// <param name="docOpenRequest">The document open request.</param>
        /// <param name="request">The request.</param>
        /// <param name="documentOpenParameter">The document open parameter.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        private ActionResult ShowDocument(DocumentOpenResponse docOpenResponse, DocumentOpenRequest docOpenRequest, DocumentRequest request, DocumentOpenParameter documentOpenParameter)
        {
            ActionResult result;
            var model = new DocumentViewModel { IsAnnotationEnable = AppSettingManager.AnnotationEnabled, IsReadView = GetReadViewStatus(documentOpenParameter.IsBook, request.IsBrowseMode, documentOpenParameter.IsFallbackOn, documentOpenParameter.IsLocalPresentation) };
            switch (docOpenResponse.Status)
            {
                case ContentResponseStatus.Success:
                    if (docOpenResponse.IsHighlighted || string.Equals(docOpenResponse.DocumentType, ContentType.Xod, StringComparison.OrdinalIgnoreCase))
                    {
                        //Document highlighted successfully
                        switch (docOpenResponse.DocumentType)
                        {
                            case ContentType.Html:
                                result = GetPdfOrHtmlDocument(docOpenResponse, request, documentOpenParameter);
                                break;
                            case ContentType.Xod:
                                var pdfContentViewerModel = new PdfContentViewerModel
                                {
                                    DocumentId = request.DocumentId,
                                    PageNumber = docOpenResponse.PageNumber,
                                    TitleText = docOpenResponse.TitleText,
                                    HidePrintOption = !string.IsNullOrWhiteSpace(SessionManager.CompanyType) && (string.Equals(SessionManager.CompanyType, CompanyType.University, StringComparison.OrdinalIgnoreCase) || string.Equals(SessionManager.CompanyType, CompanyType.Alumni, StringComparison.OrdinalIgnoreCase))
                                };
                                pdfContentViewerModel.HighlightTerms.AddRange(docOpenResponse.HighlightTerms);
                                if (!string.IsNullOrWhiteSpace(docOpenResponse.DocumentId))
                                {
                                    pdfContentViewerModel.IsAllowUserLevelAccessRight = UserLevelAccessRightService.HasAccessBasedOnUserLevel(GetUserId(), docOpenResponse.Source);
                                    pdfContentViewerModel.BookStatus = pdfContentViewerModel.IsAllowUserLevelAccessRight ? BookStatus.Success : GetBookLockStatus(docOpenResponse.Source);
                                    pdfContentViewerModel.Source = docOpenResponse.Source;
                                }
                                var userProfileResponse = UserSettingService.GetUserProfile(SessionManager.UserId ?? 0);
                                pdfContentViewerModel.UserName = userProfileResponse.FullName;
                                pdfContentViewerModel.CompanyName = userProfileResponse.CompanyName;
                                if (!string.IsNullOrWhiteSpace(request.SearchText))
                                {
                                    pdfContentViewerModel.SearchText = request.SearchText;
                                    var scopedSearcherRequest = new ScopedSearcherRequest
                                    {
                                        Source = pdfContentViewerModel.Source,
                                        UserId = GetUserId(),
                                        SearchText = request.SearchText,
                                        SearchFrom = ScopedSearch.LILibrary
                                    };
                                    pdfContentViewerModel.ScopedSearcherResult.AddRange(ScopedSearcherService.Execute(scopedSearcherRequest));
                                }
                                if (pdfContentViewerModel.BookStatus != BookStatus.Locked && pdfContentViewerModel.BookStatus != BookStatus.NoLicense && pdfContentViewerModel.BookStatus != BookStatus.Terminate)
                                {
                                    SetDocumentChapterDetail(pdfContentViewerModel);
                                }
                                SetDocumentBookmarks(pdfContentViewerModel);
                                pdfContentViewerModel.Password = GetPdftronEncryptedPassword();
                                if (request.PageNumber > 0)
                                {
                                    if (!string.IsNullOrWhiteSpace(request.AnnotationId))
                                    {
                                        pdfContentViewerModel.OpenAnnotationPanel = true;
                                        pdfContentViewerModel.AnnotationId = request.AnnotationId;
                                    }
                                    else
                                    {
                                        pdfContentViewerModel.ShowBookmarkPane = true;
                                    }
                                    pdfContentViewerModel.PageNumber = request.PageNumber;
                                }
                                GetPublisherSsoUrlDetails(pdfContentViewerModel);
                                if (!string.IsNullOrWhiteSpace(docOpenResponse.Source))
                                {
                                    SetDocumentMetadata(docOpenResponse.Source, pdfContentViewerModel);
                                }
                                return View("PdfContentViewer", pdfContentViewerModel);
                            default:
                                result = Redirect(docOpenResponse.RedirectUrl);
                                break;
                        }
                    }
                    else
                    {
                        result = GetDocumentWithoutHighlight(docOpenResponse, request, documentOpenParameter);
                    }
                    break;
                case ContentResponseStatus.NoAccess:
                case ContentResponseStatus.DocumentNotFound:
                case ContentResponseStatus.BackEndError:
                case ContentResponseStatus.PublisherSsoError:
                    result = ShowDocumentMessageByStatus(docOpenResponse, docOpenRequest, request, documentOpenParameter);
                    break;
                case ContentResponseStatus.CustomError:
                    var writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                    {
                        Message = docOpenResponse.CustomErrorMessage,
                        MainUrl = !string.IsNullOrWhiteSpace(docOpenResponse.RedirectUrl) ? docOpenResponse.RedirectUrl : docOpenRequest.Url,
                        DocId = !string.IsNullOrWhiteSpace(docOpenResponse.DocumentId) ? docOpenResponse.DocumentId : docOpenRequest.DocumentId,
                        MachineName = string.Empty,
                        SearchText = request.SearchText,
                        SourceFrom = request.OpenFrom,
                        LogType = LogType.Debug
                    };
                    LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
                    result = GetDocumentWithoutHighlight(docOpenResponse, request, documentOpenParameter);
                    break;
                default:
                    if (!string.IsNullOrWhiteSpace(docOpenResponse.RedirectUrl))
                    {
                        result = Redirect(docOpenResponse.RedirectUrl);
                    }
                    else
                    {
                        ShowMessage(DocumentMessageType.UnableToOpenDocument, documentOpenParameter.IsTreeCall, ref model, string.Empty);
                        result = View(model);
                    }
                    break;
            }
            return result;
        }

        /// <summary>
        /// Shows the document message by status.
        /// </summary>
        /// <param name="docOpenResponse">The document open response.</param>
        /// <param name="docOpenRequest">The document open request.</param>
        /// <param name="request">The request.</param>
        /// <param name="documentOpenParameter">The document open parameter.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.Model.WriteDocumentOpenLogRequest.set_Message(System.String)")]
        private ActionResult ShowDocumentMessageByStatus(DocumentOpenResponse docOpenResponse, DocumentOpenRequest docOpenRequest, DocumentRequest request, DocumentOpenParameter documentOpenParameter)
        {
            ActionResult result = null;
            var model = new DocumentViewModel { IsAnnotationEnable = AppSettingManager.AnnotationEnabled };
            WriteDocumentOpenLogRequest writeDocumentOpenLogRequest;
            var errorId = Guid.NewGuid().ToString();
            switch (docOpenResponse.Status)
            {
                case ContentResponseStatus.NoAccess:
                    writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                    {
                        Message = "Response Status: " + ContentResponseStatus.NoAccess,
                        MainUrl = !string.IsNullOrWhiteSpace(docOpenResponse.RedirectUrl) ? docOpenResponse.RedirectUrl : docOpenRequest.Url,
                        DocId = !string.IsNullOrWhiteSpace(docOpenResponse.DocumentId) ? docOpenResponse.DocumentId : docOpenRequest.DocumentId,
                        MachineName = string.Empty,
                        SearchText = request.SearchText,
                        SourceFrom = request.OpenFrom,
                        LogType = LogType.Error,
                        ErrorId = errorId
                    };
                    LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
                    ShowMessage(DocumentMessageType.NoAccess, documentOpenParameter.IsTreeCall, ref model, errorId);
                    result = View(model);
                    break;
                case ContentResponseStatus.DocumentNotFound:
                    writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                    {
                        Message = "Response Status: " + ContentResponseStatus.DocumentNotFound,
                        MainUrl = !string.IsNullOrWhiteSpace(docOpenResponse.RedirectUrl) ? docOpenResponse.RedirectUrl : docOpenRequest.Url,
                        DocId = !string.IsNullOrWhiteSpace(docOpenResponse.DocumentId) ? docOpenResponse.DocumentId : docOpenRequest.DocumentId,
                        MachineName = string.Empty,
                        SearchText = request.SearchText,
                        SourceFrom = request.OpenFrom,
                        LogType = LogType.Error,
                        ErrorId = errorId
                    };
                    LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
                    ShowMessage(DocumentMessageType.DocumentNotFound, documentOpenParameter.IsTreeCall, ref model, errorId);
                    result = View(model);
                    break;
                case ContentResponseStatus.BackEndError:
                    writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                    {
                        Message = "Response Status: " + ContentResponseStatus.BackEndError + (!string.IsNullOrWhiteSpace(docOpenResponse.CustomErrorMessage) ? Environment.NewLine + docOpenResponse.CustomErrorMessage : ""),
                        MainUrl = !string.IsNullOrWhiteSpace(docOpenResponse.RedirectUrl) ? docOpenResponse.RedirectUrl : docOpenRequest.Url,
                        DocId = !string.IsNullOrWhiteSpace(docOpenResponse.DocumentId) ? docOpenResponse.DocumentId : docOpenRequest.DocumentId,
                        MachineName = string.Empty,
                        SearchText = request.SearchText,
                        SourceFrom = request.OpenFrom,
                        LogType = LogType.Error,
                        ErrorId = errorId
                    };
                    if (!string.IsNullOrWhiteSpace(writeDocumentOpenLogRequest.DocId))
                    {
                        GetDocumentInformationForLogging(writeDocumentOpenLogRequest);
                    }
                    LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
                    ShowMessage(DocumentMessageType.BackEndError, documentOpenParameter.IsTreeCall, ref model, errorId);
                    result = View(model);
                    break;
                case ContentResponseStatus.PublisherSsoError:
                    writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                    {
                        Message = "Response Status: " + ContentResponseStatus.PublisherSsoError + (!string.IsNullOrWhiteSpace(docOpenResponse.CustomErrorMessage) ? Environment.NewLine + docOpenResponse.CustomErrorMessage : ""),
                        MainUrl = !string.IsNullOrWhiteSpace(docOpenResponse.RedirectUrl) ? docOpenResponse.RedirectUrl : docOpenRequest.Url,
                        DocId = !string.IsNullOrWhiteSpace(docOpenResponse.DocumentId) ? docOpenResponse.DocumentId : docOpenRequest.DocumentId,
                        MachineName = string.Empty,
                        SearchText = request.SearchText,
                        SourceFrom = request.OpenFrom,
                        LogType = LogType.Error,
                        ErrorId = errorId
                    };
                    LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
                    ShowMessage(DocumentMessageType.PublisherSsoError, documentOpenParameter.IsTreeCall, ref model, errorId);
                    result = View(model);
                    break;
            }
            return result;
        }

        /// <summary>
        /// Gets the document without highlight.
        /// </summary>
        /// <param name="docOpenResponse">The document open response.</param>
        /// <param name="request">The request.</param>
        /// <param name="documentOpenParameter">The document open parameter.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        private ActionResult GetDocumentWithoutHighlight(DocumentOpenResponse docOpenResponse, DocumentRequest request, DocumentOpenParameter documentOpenParameter)
        {
            var model = new DocumentViewModel
            {
                DocumentId = request.DocumentId,
                IsAnnotationEnable = AppSettingManager.AnnotationEnabled,
                IsReadView = !documentOpenParameter.ShowJurisprudenceViewer && GetReadViewStatus(documentOpenParameter.IsBook, request.IsBrowseMode, documentOpenParameter.IsFallbackOn, documentOpenParameter.IsLocalPresentation),
                DocumentTitle = documentOpenParameter.DocumentTitle,
                ShowJurisprudenceViewer = documentOpenParameter.ShowJurisprudenceViewer,
                IsAdvanceMode = request.IsAdvanceMode ?? false,
                ParallelPrecedentsSearchSessionId = request.IsAdvanceMode.HasValue && request.IsAdvanceMode.Value ? request.ParallelPrecedentsSearchSessionId : string.Empty,
                IsPBLocalPresentation = documentOpenParameter.IsPBLocalPresentation
            };
            if (docOpenResponse.IsFallbackDocument)
            {
                string fileName;
                switch (docOpenResponse.DocumentType)
                {
                    case ContentType.Html:
                        if (documentOpenParameter.IsLocalPresentation || documentOpenParameter.ShowJurisprudenceViewer)
                        {
                            ShowLocalContent(EncodingHelper.GetEncoding(docOpenResponse.DocumentEncoding, Encoding.UTF8).GetString(docOpenResponse.DocumentData), ref model);
                            return View(model);
                        }
                        return new ContentResult(docOpenResponse.DocumentType, docOpenResponse.DocumentData, docOpenResponse.DocumentEncoding);
                    case ContentType.Pdf:
                        return new ContentResult(docOpenResponse.DocumentType, docOpenResponse.DocumentData, docOpenResponse.DocumentEncoding);
                    default:
                        fileName = !string.IsNullOrWhiteSpace(docOpenResponse.DocumentId) ? docOpenResponse.DocumentId : "Document";
                        return new ContentResult(docOpenResponse.DocumentType, docOpenResponse.DocumentData, docOpenResponse.DocumentEncoding, fileName, true, null);
                }
            }
            if (!string.IsNullOrWhiteSpace(docOpenResponse.RedirectUrl))
            {
                return Redirect(docOpenResponse.RedirectUrl);
            }
            ShowMessage(DocumentMessageType.UnableToOpenDocument, documentOpenParameter.IsTreeCall, ref model, string.Empty);
            return View(model);
        }

        /// <summary>
        /// Determines whether user is already  logged in
        /// </summary>
        /// <returns>
        /// Return true if  user logged in; otherwise false
        /// </returns>
        private bool IsUserLoggedIn()
        {
            return SessionManager.UserId.HasValue && SessionFixationValidator.IsValidToken(HttpContext);
        }

        /// <summary>
        /// Shows action message.
        /// </summary>
        /// <param name="messageType">Type of the message.</param>
        /// <param name="isTreeCall">if set to <c>true</c> [is tree call].</param>
        /// <param name="model">The model.</param>
        /// <param name="errorId">The error identifier.</param>
        private void ShowMessage(string messageType, bool isTreeCall, ref DocumentViewModel model, string errorId)
        {
            if (!string.IsNullOrWhiteSpace(messageType))
            {
                model.ShowMessage = true;
                model.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error };
                switch (messageType.ToUpper(CultureInfo.InvariantCulture))
                {
                    case DocumentMessageType.DocumentNotFoundOrNoAccess:
                        model.FrontEndActionMessageViewModel.Message = TextResources.PermalinkDocNotFoundOrNoAccess;
                        model.FrontEndActionMessageViewModel.ErrorId = errorId;
                        model.BrowserInformationViewModel = AppErrorController.GetBrowserInformation(Request);
                        break;
                    case DocumentMessageType.NoAccess:
                        if (isTreeCall)
                        {
                            Response.StatusCode = 401;
                            //Issue:13575 - ViewReposDoc should return status 401 Unauthorized when access is denied
                        }
                        model.FrontEndActionMessageViewModel.Message = TextResources.DocumentOpenNoAccessOnDocumentMessage;
                        model.FrontEndActionMessageViewModel.ErrorId = errorId;
                        model.BrowserInformationViewModel = AppErrorController.GetBrowserInformation(Request);
                        break;
                    case DocumentMessageType.DocumentNotFound:
                        if (isTreeCall)
                        {
                            //LI-596
                            Response.StatusCode = 404;
                        }
                        model.FrontEndActionMessageViewModel.Message = TextResources.DocumentOpenDocumentNotFoundMessage;
                        model.FrontEndActionMessageViewModel.ErrorId = errorId;
                        model.BrowserInformationViewModel = AppErrorController.GetBrowserInformation(Request);
                        break;
                    case DocumentMessageType.PublisherSsoError:
                        model.FrontEndActionMessageViewModel.Message = TextResources.PublisherSsoError;
                        model.FrontEndActionMessageViewModel.ErrorId = errorId;
                        model.BrowserInformationViewModel = AppErrorController.GetBrowserInformation(Request);
                        break;
                    case DocumentMessageType.BackEndError:
                    case DocumentMessageType.UnableToOpenDocument:
                        model.FrontEndActionMessageViewModel.Message = TextResources.DocumentOpenUnableToOpenDocumentMessage;
                        model.FrontEndActionMessageViewModel.ErrorId = errorId;
                        model.BrowserInformationViewModel = AppErrorController.GetBrowserInformation(Request);
                        if (isTreeCall)
                        {
                            Response.StatusCode = 500;
                        }
                        break;
                    case DocumentMessageType.InvalidDocumentReferenceLink:
                        model.FrontEndActionMessageViewModel.Message = TextResources.InvalidDocumentReferenceLink;
                        model.FrontEndActionMessageViewModel.ErrorId = errorId;
                        model.BrowserInformationViewModel = AppErrorController.GetBrowserInformation(Request);
                        break;
                }
            }
        }

        /// <summary>
        /// Gets the user id.
        /// </summary>
        /// <returns>
        /// Returns user id
        /// </returns>
        private static int GetUserId()
        {
            return SessionManager.UserId ?? 0;
        }

        /// <summary>
        /// Sets the request parameter.
        /// </summary>
        /// <param name="docOpenRequest">The document open request.</param>
        /// <param name="request">The request.</param>
        /// <param name="documentOpenParameter">The document open parameter.</param>
        private void SetRequestParameter(ref DocumentOpenRequest docOpenRequest, DocumentRequest request, DocumentOpenParameter documentOpenParameter)
        {
            var ipV4Addresses = IpAddressUtility.GetIpAddresses(IpAddressUtility.GetClientIpAddress(Request.ServerVariables[ServerVariables.HttpXForwardedForServerVariable], Request.ServerVariables[ServerVariables.RemoteAddressServerVariable]), HttpContext.Request.UserHostAddress);
            docOpenRequest.UserId = GetUserId();
            docOpenRequest.CompanyId = GetCompanyId();
            docOpenRequest.SubSiteCode = SubSiteManager.GetSubSiteCode();
            docOpenRequest.OpenFrom = request.OpenFrom;
            docOpenRequest.AlertId = request.AlertId;
            docOpenRequest.DocumentId = request.DocumentId;
            docOpenRequest.Url = request.Url;
            docOpenRequest.Publisher = request.Publisher;
            docOpenRequest.Source = request.Sources.HasItem() ? request.Sources.First() : null;
            docOpenRequest.UseKluwerNavigator = IsUseKluwerEip();
            docOpenRequest.IpAddressOfUser = ipV4Addresses != null && ipV4Addresses.Count > 0 ? ipV4Addresses.First() : string.Empty;
            docOpenRequest.IsRequestedFromTree = documentOpenParameter.IsTreeCall;
            docOpenRequest.ForceFallback = documentOpenParameter.ForceBackEndCall;
            docOpenRequest.Fragment = documentOpenParameter.IsFragment;
            docOpenRequest.ForceWithoutFallback = documentOpenParameter.ForceDocumentOpenWithoutFallback;
            docOpenRequest.DocumentIndex = request.DocumentIndex;
            docOpenRequest.SearchText = request.SearchText;
            docOpenRequest.IsFromAwareness = request.IsFromAwareness ?? false;
            docOpenRequest.ApplicationName = string.Equals(request.ApplicationName, Application.Api, StringComparison.OrdinalIgnoreCase) ? Application.Api : string.Empty;
            docOpenRequest.RequestId = !string.IsNullOrWhiteSpace(request.RequestId) ? request.RequestId : request.ParallelPrecedentsSearchSessionId;
            docOpenRequest.UiCultureCode = CultureManager.GetCurrentUiCultureCode();
            docOpenRequest.WoltersKluwerTracker = request.WoltersKluwerTracker;
        }

        /// <summary>
        /// Sets the request parameter for html to PDF.
        /// </summary>
        private static PdfRequest SetRequestParameterForHtmltoPdf()
        {
            var pdfRequest = new PdfRequest
            {
                UserId = GetUserId(),
                CompanyId = GetCompanyId(),
                SiteCode = SubSiteManager.GetSubSiteCode(),
                UiCultureCode = CultureManager.GetCurrentUiCultureCode()
            };
            return pdfRequest;
        }

        /// <summary>
        /// Gets the company id.
        /// </summary>
        /// <returns>
        /// Returns company id
        /// </returns>
        private static int GetCompanyId()
        {
            return SessionManager.CompanyId ?? 0;
        }

        /// <summary>
        /// Opens the local tree document.
        /// </summary>
        /// <param name="treeSource">The tree source.</param>
        /// <param name="isTreeCall">The is tree call.</param>
        /// <param name="isBrowseMode">The is browse mode.</param>
        /// <param name="model">The model.</param>
        private void OpenLocalTreeDocument(string treeSource, bool isTreeCall, bool? isBrowseMode, ref DocumentViewModel model)
        {
            if (CommonFunction.CheckInputValidation(treeSource.Trim()))
            {
                model.ShowLocalPresentation = true;
                model.Content = string.Empty;
                model.TreeSource = treeSource.Trim();
                model.IsReadView = GetReadViewStatus(SourceTypeService.IsBook(treeSource.Trim()), isBrowseMode, true, true);
                RegisterLocalContentSetting(ref model);
            }
            else
            {
                ShowMessage(DocumentMessageType.DocumentNotFoundOrNoAccess, isTreeCall, ref model, string.Empty);
            }
        }

        /// <summary>
        /// Shows the content of the local.
        /// </summary>
        /// <param name="contentText">The content text.</param>
        /// <param name="model">The model.</param>
        private static void ShowLocalContent(string contentText, ref DocumentViewModel model)
        {
            model.ShowMessage = false;
            model.ShowLocalPresentation = true;
            model.Content = contentText;
            RegisterLocalContentSetting(ref model);
        }

        /// <summary>
        /// Registers the local content setting.
        /// </summary>
        /// <param name="model">The model.</param>
        private static void RegisterLocalContentSetting(ref DocumentViewModel model)
        {
            model.StartupScript = "lpNodeTextMaxLength=" + ConfigurationParameter.LocalPresentationTreeNodeMaxLength.ToString(CultureInfo.InvariantCulture) + ";";
        }

        /// <summary>
        /// Sets the highlighter parameter.
        /// </summary>
        /// <param name="docOpenRequest">The document open request.</param>
        /// <param name="request">The request.</param>
        /// <param name="documentOpenParameter">The document open parameter.</param>
        /// request.SearchText, request.AlertId, request.OpenFrom
        /// string searchText, int? alertId, string searchFrom
        private void SetHighlighterParameter(ref DocumentOpenRequest docOpenRequest, DocumentRequest request, DocumentOpenParameter documentOpenParameter)
        {
            if (documentOpenParameter.Highlight)
            {
                bool isHighlight = false;
                if (request.AlertId.HasValue && request.AlertId.Value > 0)
                {
                    if (AppSettingManager.HighlightFromEmailEnabled)
                    {
                        var alertData = AlertService.GetAlertDetailsForDocumentOpen(request.AlertId.Value);
                        if (alertData != null)
                        {
                            if (!string.IsNullOrWhiteSpace(alertData.SearchText) && !IsSearchForAll(alertData.SearchText))
                            {
                                request.SearchText = alertData.SearchText;
                                isHighlight = true;
                            }
                            documentOpenParameter.IsBooleanWildcardSearch = alertData.IsBooleanWildcardSearch;
                        }
                    }
                }
                else if (!string.IsNullOrWhiteSpace(request.SearchText) && !IsSearchForAll(request.SearchText))
                {
                    isHighlight = true;
                }
                if (isHighlight && !string.IsNullOrWhiteSpace(request.SearchText) && !IsSearchForAll(request.SearchText))
                {
                    docOpenRequest.EnableHighlighting = true;
                    docOpenRequest.SearchText = request.SearchText;
                    docOpenRequest.IsBooleanWildcardSearch = documentOpenParameter.IsBooleanWildcardSearch;
                    return;
                }
            }
            docOpenRequest.EnableHighlighting = false;
        }

        /// <summary>
        /// Determines whether to use kluwer eip.
        /// </summary>
        /// <returns>
        /// Returns true if use kluwer eip; otherwise false
        /// </returns>
        private static bool IsUseKluwerEip()
        {
            return SessionManager.UserId.HasValue && SessionManager.KluwerEipEnabled.HasValue && SessionManager.KluwerEipEnabled.Value;
        }

        /// <summary>
        /// Gets the law details.
        /// </summary>
        /// <param name="checkFallbackResponse">The check fallback response.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        private ActionResult GetLawDetails(FallbackStatusResponse checkFallbackResponse, DocumentRequest request)
        {
            var model = new DocumentViewModel { ShowLawBrowser = true, DocumentId = request.DocumentId, IsLaw = string.Equals(checkFallbackResponse.DocumentData.LawDocumentType, LawDocumentType.NLLaw, StringComparison.OrdinalIgnoreCase), LawDocumentId = checkFallbackResponse.DocumentData.Id, SearchText = request.SearchText, ShowCrossRefLinkStartMilliseconds = ConfigurationParameter.LawBrowserShowCrossRefLinkStartMilliseconds, IsAnnotationEnable = AppSettingManager.AnnotationEnabled, IsReadView = GetReadViewStatus(false, request.IsBrowseMode, checkFallbackResponse.ShowLawBrowser, false) };
            var lawDetailRequest = new LawDetailRequest { DocumentId = request.DocumentId, CompanyId = GetCompanyId(), DocumentIndex = request.DocumentIndex, UserId = GetUserId(), FunctionArea = SessionManager.UserFunctionArea, Department = SessionManager.UserDepartment, IsFromAwareness = request.AlertId.HasValue ? true : (bool?)null };
            var responseData = DocumentInformationService.GetLawDetail(lawDetailRequest);
            if (responseData != null)
            {
                model.LawId = responseData.LawId;
                var lawNameTrimmed = StringHelper.CheckMaxLengthAndApplyFormatText(responseData.LawName, 200, false, 5);
                model.LawName = lawNameTrimmed.Item1;
                model.LawNameToolTip = lawNameTrimmed.Item2 ? responseData.LawName : string.Empty;
                if (responseData.WithdrawalDate.HasValue && responseData.WithdrawalDate != DateTime.MinValue && (DateTime.Now.Date - responseData.WithdrawalDate.Value).Days >= 0)
                {
                    model.MainDate = string.Format(CultureInfo.InvariantCulture, TextResources.LawBrowserLawDateMain, CultureManager.GetShortDate(responseData.WithdrawalDate.Value.Date.AddDays(-1)));
                }
                else if (responseData.EnactmentDate.HasValue && responseData.EnactmentDate != DateTime.MinValue && (DateTime.Now.Date - responseData.EnactmentDate.Value).Days < 0)
                {
                    model.MainDate = string.Format(CultureInfo.InvariantCulture, TextResources.LawBrowserLawDateMain, CultureManager.GetShortDate(DateTime.Now.Date));
                    model.SubDate = string.Format(CultureInfo.InvariantCulture, TextResources.LawBrowserLawDateSub, CultureManager.GetShortDate(responseData.EnactmentDate.Value.Date));
                }
                else
                {
                    model.MainDate = string.Format(CultureInfo.InvariantCulture, TextResources.LawBrowserLawDateMain, CultureManager.GetShortDate(DateTime.Now.Date));
                }
                if (!model.IsLaw)
                {
                    model.LawDocumentId = responseData.LawDocumentId;
                }
            }
            return View(model);
        }

        /// <summary>
        /// Gets the PDF or HTML document.
        /// </summary>
        /// <param name="docOpenResponse">The document open response.</param>
        /// <param name="request">The request.</param>
        /// <param name="documentOpenParameter">The document open parameter.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        private ActionResult GetPdfOrHtmlDocument(DocumentOpenResponse docOpenResponse, DocumentRequest request, DocumentOpenParameter documentOpenParameter)
        {
            var model = new DocumentViewModel
            {
                IsAnnotationEnable = AppSettingManager.AnnotationEnabled,
                IsReadView = !documentOpenParameter.ShowJurisprudenceViewer && GetReadViewStatus(documentOpenParameter.IsBook, request.IsBrowseMode, documentOpenParameter.IsFallbackOn, documentOpenParameter.IsLocalPresentation),
                DocumentId = request.DocumentId,
                DocumentTitle = documentOpenParameter.DocumentTitle,
                ShowJurisprudenceViewer = documentOpenParameter.ShowJurisprudenceViewer,
                IsAdvanceMode = request.IsAdvanceMode ?? false,
                ParallelPrecedentsSearchSessionId = request.IsAdvanceMode.HasValue && request.IsAdvanceMode.Value ? request.ParallelPrecedentsSearchSessionId : string.Empty,
                IsPBLocalPresentation = documentOpenParameter.IsPBLocalPresentation
            };
            if (docOpenResponse.DocumentData != null)
            {
                if (documentOpenParameter.IsLocalPresentation || documentOpenParameter.ShowJurisprudenceViewer)
                {
                    model.SearchText = request.SearchText;
                    ShowLocalContent(EncodingHelper.GetEncoding(docOpenResponse.DocumentEncoding, Encoding.UTF8).GetString(docOpenResponse.DocumentData), ref model);
                    return View(model);
                }
                //Write highlighted document if document data available
                return new ContentResult(docOpenResponse.DocumentType, docOpenResponse.DocumentData, docOpenResponse.DocumentEncoding);
            }
            if (docOpenResponse.IsFallbackDocument && !string.IsNullOrWhiteSpace(docOpenResponse.DocumentId))
            {
                var documentUrlData = new DocumentUrl
                {
                    SearchText = string.Empty,
                    SiteCode = request.SubSiteCode,
                    Authentication = "1"
                };
                var tempUrl = "~/documents/" + docOpenResponse.DocumentId + documentUrlData.GetDocumentUrl();
                return Redirect(tempUrl);
            }
            if (docOpenResponse.IsFallbackDocument && string.IsNullOrWhiteSpace(docOpenResponse.DocumentId) && !string.IsNullOrWhiteSpace(request.Url))
            {
                var documentUrlData = new DocumentUrl
                {
                    Url = request.Url,
                    SearchText = string.Empty,
                    SiteCode = request.SubSiteCode,
                    Authentication = "1"
                };
                var tempUrl = "~/documents" + documentUrlData.GetDocumentUrl();
                return Redirect(tempUrl);
            }
            if (!string.IsNullOrWhiteSpace(docOpenResponse.RedirectUrl))
            {
                return Redirect(docOpenResponse.RedirectUrl);
            }
            ShowMessage(DocumentMessageType.UnableToOpenDocument, documentOpenParameter.IsTreeCall, ref model, string.Empty);
            return View(model);
        }

        /// <summary>
        /// Executes the mode.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="checkFallbackResponse">The check fallback response.</param>
        /// <param name="isBook">if set to true, it is book.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        private static bool ExecuteFallback(DocumentRequest request, FallbackStatusResponse checkFallbackResponse, bool isBook)
        {
            return !(request.WithoutFallback.HasValue && request.WithoutFallback.Value) && ((request.IsBrowseMode.HasValue && request.IsBrowseMode.Value) || checkFallbackResponse.IsFallbackOn || checkFallbackResponse.ShowJurisprudenceViewer || isBook || string.Equals(request.ResultClicked, "1", StringComparison.Ordinal));
        }

        /// <summary>
        /// Gets the read view status.
        /// </summary>
        /// <param name="isBook">if set to true, it is book.</param>
        /// <param name="isBrowseMode">The is browse mode.</param>
        /// <param name="isFallbackOn">if set to true, then fallback is on.</param>
        /// <param name="isLocalPresentationCall">if set to true, it is local presentation call.</param>
        /// <returns>
        /// Returns read view status
        /// </returns>
        private static bool GetReadViewStatus(bool isBook, bool? isBrowseMode, bool isFallbackOn, bool isLocalPresentationCall)
        {
#pragma warning disable IDE0046 // Convert to conditional expression
            if (isLocalPresentationCall)
            {
                return isBook ? !(isBrowseMode.HasValue && isBrowseMode.Value) : isBrowseMode.HasValue && !isBrowseMode.Value;
            }
#pragma warning restore IDE0046 // Convert to conditional expression
            return isBrowseMode.HasValue && !isBrowseMode.Value && isFallbackOn;
        }

        /// <summary>
        /// Checks the local document.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="model">The model.</param>
        /// <param name="isValidOpenByUrlRequest">if set to <c>true</c> [is valid open by URL request].</param>
        /// <returns>
        /// Returns redirect action if url found; otherwise message or null
        /// </returns>
        private ActionResult CheckLocalDocument(DocumentRequest request, DocumentViewModel model, bool isValidOpenByUrlRequest)
        {
            ActionResult result = null;
            if (!string.IsNullOrWhiteSpace(request.Url) && !(request.Sources != null && request.Sources.Count > 0) && string.IsNullOrWhiteSpace(request.Publisher) && !isValidOpenByUrlRequest)
            {
                var documentId = ResultService.GetDocumentIdByUrl(request.Url);
                if (!string.IsNullOrWhiteSpace(documentId))
                {
                    result = Redirect("~/documents/" + documentId);
                }
                else
                {
                    ShowMessage(DocumentMessageType.InvalidDocumentReferenceLink, false, ref model, string.Empty);
                    result = View(model);
                }
            }
            return result;
        }

        /// <summary>
        /// Gets the document information for logging.
        /// </summary>
        /// <param name="log">The log.</param>
        private void GetDocumentInformationForLogging(WriteDocumentOpenLogRequest log)
        {
            var document = DocumentInformationService.GetDocumentById(log.DocId);
            if (document != null)
            {
                log.DateAdded = document.DateAdded.HasValue ? document.DateAdded.Value.ToString(DateFormat.ApplicationDefaultShortDate, CultureInfo.InvariantCulture) : string.Empty;
                log.MainUrl = document.Url;
            }
        }

        /// <summary>
        /// Logs for documents visited and reference link.
        /// </summary>
        /// <param name="request">The request.</param>
        private void LogForDocumentsVisitedAndReferenceLink(DocumentRequest request)
        {
            if (CommonFunction.IsLogVisitedDocumentAndSource() && !string.IsNullOrWhiteSpace(request.DocumentId))
            {
                LogUsageForVisitedDocument(request);
            }
        }

        /// <summary>
        /// Logs the parallel precedents event.
        /// </summary>
        /// <param name="request">The request.</param>
        private void LogParallelPrecedentsEvent(DocumentRequest request)
        {
            if(!string.IsNullOrWhiteSpace(request.DocumentId) && !string.IsNullOrWhiteSpace(request.ParallelPrecedentsSearchSessionId) && request.IsAdvanceMode.HasValue && request.IsAdvanceMode.Value)
            {
                var logRequest = new AppUsageLogRequest
                {
                    EventId = EventType.RefineSearchParallelPrecedents,
                    DocumentId = request.DocumentId,
                    UserId = GetUserId(),
                    SearchSessionId = request.ParallelPrecedentsSearchSessionId
                };
                LoggingService.LogAppUsageEvent(logRequest);
            }
        }

        /// <summary>
        /// Logs the usage for visited document.
        /// </summary>
        /// <param name="request">The request.</param>
        private void LogUsageForVisitedDocument(DocumentRequest request)
        {
            if (!string.Equals(request.ApplicationName, Application.Api, StringComparison.OrdinalIgnoreCase))
            {
                var logRequest = new AppUsageLogRequest
                {
                    DocumentId = request.DocumentId,
                    UserId = GetUserId(),
                    EventId = EventType.VisitedDocument,
                    DocumentPosition = request.DocumentIndex
                };
                LoggingService.LogAppUsageEvent(logRequest);
            }
        }

        /// <summary>
        /// Determines whether the specified search text is search for all.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        ///   <c>true</c> if the specified search text is search for all; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsSearchForAll(string searchText)
        {
            return string.Equals(searchText, "*", StringComparison.Ordinal);
        }

        /// <summary>
        /// Does the automatic log on process.
        /// </summary>
        /// <param name="autoLogOnToken">The automatic log on token.</param>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        [SuppressMessage("ReSharper", "Html.PathError")]
        private ActionResult DoAutoLogOnProcess(string autoLogOnToken)
        {
            ActionResult result = null;
            if (!string.IsNullOrWhiteSpace(autoLogOnToken) && !IsUserLoggedIn())
            {
                AutoLogOnToken userAutoLogOnToken = null;
                DocumentViewModel documentViewModel;
                try
                {
                    userAutoLogOnToken = AutoLogOnTokenGenerator.GetToken(autoLogOnToken);
                }
                catch (Exception ex)
                {
                    LogManager.LogErrorMessage(ex.ToString(), HttpContext);
                    documentViewModel = new DocumentViewModel
                    {
                        ShowMessage = true,
                        FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AutoLogOnDocumentOpenUrlWithInvalidToken }
                    };
                    AutoLogOnSecurityLog(EventType.AutoLogOnDocumentOpenUrlWithInvalidToken);
                    result = View(documentViewModel);
                }

                if (userAutoLogOnToken != null)
                {
                    if (DateTime.Now <= userAutoLogOnToken.ExpiredOn)
                    {
                        var autoLogOnResponse = AutoLogOnTokenVerificationService.Verify(userAutoLogOnToken.UserId);
                        if (autoLogOnResponse != null && string.Equals(autoLogOnResponse.Status, ResponseStatus.Success))
                        {
                            CookieManager.AddLogOn(DateTime.Now);
                            CookieManager.AddVisitor(string.Format(CultureInfo.InvariantCulture, "{0}#{1}", userAutoLogOnToken.UserId, autoLogOnResponse.EmailAddress));
                            CookieManager.AddSso("0");
                            CookieManager.AddAltUserId(string.Empty);
                            CookieManager.AddUserLogOffWithValueN();
                            var targetUrl = UrlProvider.RemoveQueryStringByKey(WebsiteUrlManager.GetHttpsUrl(Request.Url?.AbsoluteUri.Trim()), GeneralQueryStringKey.AutoLogOnToken).ToUrlEncode() ?? string.Empty;
                            var redirectUrl = string.Format(CultureInfo.InvariantCulture, "{0}?{1}={2}", Url.Content("~/"), GeneralQueryStringKey.ReturnUrl, targetUrl);
                            documentViewModel = new DocumentViewModel
                            {
                                StartupScript = "RedirectToLoginParent('" + redirectUrl.Replace("'", "\'") + "');"
                            };
                            AutoLogOnSecurityLog(EventType.AutoLogOnDocumentOpenUrlAccessed);
                            result = View(documentViewModel);
                        }
                    }
                    else
                    {
                        documentViewModel = new DocumentViewModel
                        {
                            ShowMessage = true,
                            FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Warning, Message = TextResources.AutoLogOnDocumentOpenUrlExpired }
                        };
                        AutoLogOnSecurityLog(EventType.AutoLogOnDocumentOpenUrlExpired);
                        result = View(documentViewModel);
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Security log.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        private void AutoLogOnSecurityLog(int eventId)
        {
            LoggingService.LogSecurityEvent(new SecurityLogRequest { EventId = eventId });
        }

        /// <summary>
        /// Sets the PDF tron parameter.
        /// </summary>
        /// <param name="docOpenRequest">The document open request.</param>
        private void SetPdfTronParameter(DocumentOpenRequest docOpenRequest)
        {
            docOpenRequest.IsRequestedFromPdfTron = true;
            var queryString = Request.QueryString?["_"];
            if (queryString?.Length > 0)
            {
                var ranges = queryString.Split(',');
                docOpenRequest.StartByteRange = Convert.ToInt64(ranges[0], CultureInfo.InvariantCulture);
                docOpenRequest.EndByteRange = string.IsNullOrWhiteSpace(ranges[1]) ? 0 : Convert.ToInt64(ranges[1], CultureInfo.InvariantCulture);
            }
        }

        /// <summary>
        /// Gets the book lock status.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns the book lock status.
        /// </returns>
        private string GetBookLockStatus(string source)
        {
            return BookReadingLockService.GetBookLockStatus(source, GetUserId());
        }

        /// <summary>
        /// Shows the error message.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="pdfContentViewerModel">The PDF content viewer model.</param>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.Model.WriteDocumentOpenLogRequest.set_Message(System.String)")]
        private void ShowErrorMessage(DocumentRequest request, PdfContentViewerModel pdfContentViewerModel)
        {
            var errorId = Guid.NewGuid().ToString();
            var writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
            {
                Message = "Response Status: " + ContentResponseStatus.DocumentNotFound + " for source: " + request.TreeSource,
                MainUrl = !string.IsNullOrWhiteSpace(request.Url) ? request.Url : string.Empty,
                MachineName = string.Empty,
                SearchText = request.SearchText,
                SourceFrom = request.OpenFrom,
                LogType = LogType.Error,
                ErrorId = errorId
            };
            LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
            pdfContentViewerModel.ShowMessage = true;
            pdfContentViewerModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
            {
                MessageType = MessageType.Error,
                Message = TextResources.DocumentOpenDocumentNotFoundMessage,
                ErrorId = errorId
            };
            pdfContentViewerModel.BrowserInformationViewModel = AppErrorController.GetBrowserInformation(Request);
        }

        /// <summary>
        /// Gets the pdftron encrypted password.
        /// </summary>
        /// <returns>
        /// Returns pdftron encrypted password.
        /// </returns>
        private static string GetPdftronEncryptedPassword()
        {
            var password = AppSettingManager.PdftronPassword;
            var output = new StringBuilder();
            if (password.Length != 0)
            {
                var ascii = new int[password.Length];
                var atoz = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
                var encrypted = new ArrayList();
                for (var i = 0; i < password.Length; i++)
                {
                    ascii[i] = (byte)Convert.ToChar(password[i], CultureInfo.InvariantCulture);
                }
                var position = GetRandomIndexFromInterval(0, atoz.Length - 1);
                var asciiPosition = (byte)Convert.ToChar(atoz[position], CultureInfo.InvariantCulture);
                for (var k = 0; k < password.Length; k++)
                {
                    encrypted.Add(ascii[k] + (byte)Convert.ToChar(atoz[position]));
                }
                encrypted.Add(asciiPosition);
                for (var l = 0; l < encrypted.Count; l++)
                {
                    output.Append(Convert.ToChar(encrypted[l], CultureInfo.InvariantCulture));
                }
            }
            return output.ToString();
        }

        /// <summary>
        /// Gets the random index from interval.
        /// </summary>
        /// <param name="min">The minimum.</param>
        /// <param name="max">The maximum.</param>
        /// <returns>
        /// Returns the random index from interval.
        /// </returns>
        private static int GetRandomIndexFromInterval(int min, int max)
        {
            var random = new Random();
            return random.Next(min, max);
        }

        /// <summary>
        /// Determines whether specified key exist in url or not .
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="key">The key.</param>
        /// <returns>return True if key exist otherwise return false </returns>
        private static bool IsKeyExist(string url, string key)
        {
            var uri = new Uri(url);
            var queryItems = HttpUtility.ParseQueryString(uri.Query);
            return queryItems.HasKeys() && queryItems.AllKeys.Contains(key);
        }

        /// <summary>
        /// Determines whether the specified URL check sum is valid check sum.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns True if the specified URL check sum is valid check sum; otherwise, false.
        /// </returns>
        private static bool IsValidCheckSum(DocumentRequest request)
        {
            var queryStringDictionary = new Dictionary<string, string> { { "url", request.Url } };
            if (string.Equals(request.SpecialFeature, SpecialFeatureLinkType.LawNavigator, StringComparison.OrdinalIgnoreCase))
            {
                queryStringDictionary.Add("sf", request.SpecialFeature);
            }
            return QueryStringValidator.IsValid(request.UrlChecksum, queryStringDictionary);
        }

        /// <summary>
        /// Gets the document bookmarks.
        /// </summary>
        /// <param name="pdfContentViewerModel">The PDF content viewer model.</param>
        private void SetDocumentBookmarks(PdfContentViewerModel pdfContentViewerModel)
        {
            if (!string.IsNullOrWhiteSpace(pdfContentViewerModel.Source))
            {
                var documentBookmarks = GetDocumentBookmarks(pdfContentViewerModel.Source);
                ICollection<DocumentBookmarkViewModel> documentBookmarkViewModel = null;
                if (documentBookmarks.HasItem())
                {
                    documentBookmarkViewModel = Mapper.Map<ICollection<DocumentBookmark>, ICollection<DocumentBookmarkViewModel>>(documentBookmarks);
                }
                pdfContentViewerModel.Bookmarks.AddRange(documentBookmarkViewModel);
            }
        }

        /// <summary>
        /// Gets the document bookmarks.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns the document bookmarks.
        /// </returns>
        private ICollection<DocumentBookmark> GetDocumentBookmarks(string source)
        {
            var documentBookmarks = DocumentBookmarkService.GetDocumentBookmarks(SessionManager.UserId ?? 0, source);
            if (documentBookmarks.HasItem())
            {
#pragma warning disable S3267 // Loops should be simplified with "LINQ" expressions
                foreach (var documentBookmark in documentBookmarks)
                {
                    if (string.IsNullOrWhiteSpace(documentBookmark.Name))
                    {
                        documentBookmark.Name = TextResources.ContentViewerDefaultBookmarkName + " " + documentBookmark.PageNumber.ToString(CultureInfo.InvariantCulture);
                    }
                }
#pragma warning restore S3267 // Loops should be simplified with "LINQ" expressions
            }
            return documentBookmarks;
        }

        /// <summary>
        /// Gets the redirect URL.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns URL
        /// </returns>
        private string GetRedirectUrl(DocumentRequest request)
        {
            var returnUrl = Request.Url != null ? WebsiteUrlManager.GetHttpsUrl(Request.Url.AbsoluteUri) : string.Empty;
            if (!string.IsNullOrWhiteSpace(returnUrl) && IsKeyExist(returnUrl.Trim(), GeneralQueryStringKey.SsoEmail))
            {
                returnUrl = UrlProvider.RemoveQueryStringByKey(returnUrl.Trim(), GeneralQueryStringKey.SsoEmail);
            }
            if (!string.IsNullOrWhiteSpace(returnUrl) && IsKeyExist(returnUrl.Trim(), GeneralQueryStringKey.Sso))
            {
                returnUrl = UrlProvider.RemoveQueryStringByKey(returnUrl.Trim(), GeneralQueryStringKey.Sso);
            }
            string redirectUrl;
#pragma warning disable IDE0045 // Convert to conditional expression
            if (!string.IsNullOrWhiteSpace(request.SsoEmail))
            {
                redirectUrl = string.Format(CultureInfo.InvariantCulture, "{0}?{1}={2}&{3}={4}", Url.Content("~/"), GeneralQueryStringKey.SsoEmail, request.SsoEmail.ToUrlEncode(), GeneralQueryStringKey.ReturnUrl, returnUrl.ToUrlEncode());
            }
            else if (!string.IsNullOrWhiteSpace(request.SsoCode))
            {
                redirectUrl = string.Format(CultureInfo.InvariantCulture, "{0}?{1}={2}&{3}={4}", Url.Content("~/"), GeneralQueryStringKey.Sso, request.SsoCode.ToUrlEncode(), GeneralQueryStringKey.ReturnUrl, returnUrl.ToUrlEncode());
            }
            else
            {
                redirectUrl = string.Format(CultureInfo.InvariantCulture, "{0}?{1}={2}", Url.Content("~/"), GeneralQueryStringKey.ReturnUrl, returnUrl.ToUrlEncode());
            }
#pragma warning restore IDE0045 // Convert to conditional expression
            return redirectUrl;
        }

        /// <summary>
        /// Gets the publisher sso URL details.
        /// </summary>
        /// <param name="pdfContentViewerModel">The PDF content viewer model.</param>
        private void GetPublisherSsoUrlDetails(PdfContentViewerModel pdfContentViewerModel)
        {
            var publisherSsoUrlDetails = PublisherSsoService.GetPublisherSsoUrlDetails();
            if (publisherSsoUrlDetails != null && !string.IsNullOrWhiteSpace(publisherSsoUrlDetails.UrlParameters))
            {
                pdfContentViewerModel.UrlParameters = publisherSsoUrlDetails.UrlParameters;
                pdfContentViewerModel.UrlPrefixes.AddRange(publisherSsoUrlDetails.UrlPrefixes.Select(x => x.UrlPrefix).ToList());
            }
        }

        /// <summary>
        /// Filters the document open request.
        /// </summary>
        /// <param name="documentOpenRequest">The document open request.</param>
        private static void FilterDocumentOpenRequest(DocumentOpenRequest documentOpenRequest)
        {
            if (documentOpenRequest != null && !string.IsNullOrWhiteSpace(documentOpenRequest.DocumentId))
            {
                if (!string.IsNullOrWhiteSpace(documentOpenRequest.Publisher))
                {
                    documentOpenRequest.Publisher = string.Empty;
                }
                if (!string.IsNullOrWhiteSpace(documentOpenRequest.Source))
                {
                    documentOpenRequest.Source = string.Empty;
                }
            }
        }

        /// <summary>
        /// Gets the internal content details.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="checkFallbackResponse">The check fallback response.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.Model.WriteDocumentOpenLogRequest.set_Message(System.String)")]
        private ActionResult GetInternalContentDetails(DocumentRequest request, FallbackStatusResponse checkFallbackResponse, int companyId)
        {
            ActionResult result;
            var internalContentRequest = new InternalContentRequest
            {
                CompanyId = companyId,
                DocumentId = request.DocumentId
            };
            var internalContentDetails = InternalContentService.GetInternalContent(internalContentRequest);
            if (internalContentDetails != null)
            {
                if ((string.Equals(internalContentDetails.Version, InternalContentVersion.Version1, StringComparison.OrdinalIgnoreCase) && !internalContentDetails.IsOpenInViewer) || (!string.Equals(internalContentDetails.Version, InternalContentVersion.Version1, StringComparison.OrdinalIgnoreCase) && !internalContentDetails.IsOpenInViewer && internalContentDetails.IsFileUploaded))
                {
                    return null;
                }
                var internalContentViewModel = Mapper.Map<InternalContentDetail, InternalContentMetadataViewModel>(internalContentDetails);
                if (internalContentDetails.PublicationDate.HasValue)
                {
                    internalContentViewModel.PublicationDate = internalContentDetails.PublicationDate.Value.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                }
                if (internalContentDetails.EnactmentDate.HasValue)
                {
                    internalContentViewModel.EnactmentDate = internalContentDetails.EnactmentDate.Value.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                }
                internalContentViewModel.Author = internalContentViewModel.Authors != null && internalContentViewModel.Authors.Count > 0 ? string.Join(", ", internalContentViewModel.Authors) : string.Empty;
                internalContentViewModel.Keyword = internalContentViewModel.Keywords != null && internalContentViewModel.Keywords.Count > 0 ? string.Join(", ", internalContentViewModel.Keywords) : string.Empty;
                internalContentViewModel.LawArea = internalContentViewModel.LawAreas != null && internalContentViewModel.LawAreas.Count > 0 ? string.Join(", ", internalContentViewModel.LawAreas) : string.Empty;
                if (string.Equals(internalContentDetails.Version, InternalContentVersion.Version1, StringComparison.OrdinalIgnoreCase) || internalContentDetails.IsFileUploaded)
                {
                    internalContentViewModel.PdfDocumentUrl = GetDocumentUrl(internalContentDetails.DocumentId);
                    if (string.Equals(internalContentDetails.Version, InternalContentVersion.Version1, StringComparison.OrdinalIgnoreCase))
                    {
                        internalContentViewModel.UploadedFileName = $"{internalContentDetails.Title}{FileExtension.Pdf}";
                    }
                }

                var model = new DocumentViewModel
                {
                    InternalContentViewModel = internalContentViewModel,
                    ShowInternalContentViewer = true,
                    DocumentId = request.DocumentId,
                };
                RegisterLocalContentSetting(ref model);
                result = View(model);
            }
            else
            {
                var model = new DocumentViewModel { IsAnnotationEnable = AppSettingManager.AnnotationEnabled };
                var errorId = Guid.NewGuid().ToString();
                var writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                {
                    Message = "Response Status: " + ContentResponseStatus.DocumentNotFound,
                    MainUrl = !string.IsNullOrWhiteSpace(request.Url) ? request.Url : string.Empty,
                    DocId = !string.IsNullOrWhiteSpace(checkFallbackResponse.DocumentId) ? checkFallbackResponse.DocumentId : request.DocumentId,
                    MachineName = string.Empty,
                    SearchText = request.SearchText,
                    SourceFrom = request.OpenFrom,
                    LogType = LogType.Warning,
                    ErrorId = errorId
                };
                if (!string.IsNullOrWhiteSpace(writeDocumentOpenLogRequest.DocId))
                {
                    GetDocumentInformationForLogging(writeDocumentOpenLogRequest);
                }
                LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
                ShowMessage(DocumentMessageType.DocumentNotFound, false, ref model, errorId);
                result = View(model);
            }
            return result;
        }

        /// <summary>
        /// Gets the document URL.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns document URL.
        /// </returns>
        private static string GetDocumentUrl(string documentId)
        {
            return $"{WebsiteUrlManager.WebsiteBaseAddress}{CommonConstants.Documents}/{documentId}?{InternalContentQueryStringParameter.PreventViewer}";
        }

        /// <summary>
        /// Gets the type of the presentation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="checkFallbackResponse">The check fallback response.</param>
        /// <returns>
        /// Return presentation type
        /// </returns>
        private static string GetPresentationType(DocumentRequest request, FallbackStatusResponse checkFallbackResponse)
        {
            var presentationType = PresentationType.Original;
            if (string.Equals(checkFallbackResponse.WettenDocumentOpenPreference, DocumentOpenPreferenceType.InView, StringComparison.OrdinalIgnoreCase) || (!string.IsNullOrWhiteSpace(request.Url) && string.Equals(request.SpecialFeature, SpecialFeatureLinkType.LawNavigator, StringComparison.OrdinalIgnoreCase)))
            {
                presentationType = PresentationType.InView;
            }
            else if (checkFallbackResponse.ShowLawBrowser)
            {
                presentationType = PresentationType.LawBrowser;
            }
            return presentationType;
        }

        /// <summary>
        /// Sets the document metadata.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="pdfContentViewerModel">The PDF content viewer model.</param>
        private void SetDocumentMetadata(string source, PdfContentViewerModel pdfContentViewerModel)
        {
            var documentResponse = DocumentInformationService.GetDocumentBySource(source);
            if (documentResponse != null)
            {
                pdfContentViewerModel.Publisher = documentResponse.Publisher;
                pdfContentViewerModel.PublicationYear = documentResponse.PublicationYear;
                pdfContentViewerModel.Authors = string.Join("; ", documentResponse.Authors);
                pdfContentViewerModel.SourceId = documentResponse.SourceId ?? 0;
            }
        }

        #endregion
    }
}