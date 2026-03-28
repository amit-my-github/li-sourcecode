using AutoMapper;
using Ganss.Xss;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FileUpload;
using LI.Core.Common.Constants.Library;
using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Core.Extensions;
using LI.Core.FileUpload;
using LI.Core.FileUpload.Data;
using LI.Core.IO;
using LI.Core.Solr.Field;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Library;
using LI.ServiceProxy.Document;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Library;
using LI.ServiceProxy.Search;
using LI.Web.Areas.Administrator.Models.Library;
using LI.Web.Areas.Administrator.ViewModel.Library;
using LI.Web.Controllers.Search;
using LI.Web.Core.Attributes;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.ViewModel;
using LI.Web.ViewModel.Search;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.SessionState;
using LibraryCatalogRequest = LI.Web.Areas.Administrator.Models.Library.LibraryCatalogRequest;

namespace LI.Web.Areas.Administrator.Controllers.Library
{
    /// <summary>
    /// Library catalogs controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LibraryCatalogAdministrator })]
    public class LibraryCatalogsController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The law area service proxy
        /// </summary>
        private ILawAreaServiceProxy _lawAreaServiceProxy;

        /// <summary>
        /// The publisher service proxy
        /// </summary>
        private IPublisherServiceProxy _publisherServiceProxy;

        /// <summary>
        /// The library catalog service proxy
        /// </summary>
        private ILibraryCatalogServiceProxy _libraryCatalogServiceProxy;

        /// <summary>
        /// The directory wrapper
        /// </summary>
        private IDirectoryWrapper _directoryWrapper;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private IFileWrapper _fileWrapper;

        /// <summary>
        /// The local content provider service proxy
        /// </summary>
        private ILocalContentProviderServiceProxy _localContentProviderServiceProxy;

        /// <summary>
        /// The file uploader
        /// </summary>
        private IFileUploader _fileUploader;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the law area service.
        /// </summary>
        /// <value>
        /// The law area service.
        /// </value>
        public ILawAreaServiceProxy LawAreaService
        {
            get { return _lawAreaServiceProxy ?? (_lawAreaServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILawAreaServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _lawAreaServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the publisher service.
        /// </summary>
        /// <value>
        /// The publisher service.
        /// </value>
        public IPublisherServiceProxy PublisherService
        {
            get { return _publisherServiceProxy ?? (_publisherServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _publisherServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the library catalog service.
        /// </summary>
        /// <value>
        /// The library catalog service.
        /// </value>
        public ILibraryCatalogServiceProxy LibraryCatalogService
        {
            get { return _libraryCatalogServiceProxy ?? (_libraryCatalogServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _libraryCatalogServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the directory wrapper.
        /// </summary>
        /// <value>
        /// The directory wrapper.
        /// </value>
        public IDirectoryWrapper DirectoryWrapper
        {
            get { return _directoryWrapper ?? (_directoryWrapper = ObjectFactory.Container.GetInstance<IDirectoryWrapper>()); }
            set { _directoryWrapper = value; }
        }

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
        /// Gets or sets the local content provider service proxy.
        /// </summary>
        /// <value>
        /// The local content provider service proxy.
        /// </value>
        public ILocalContentProviderServiceProxy LocalContentProviderServiceProxy
        {
            get { return _localContentProviderServiceProxy ?? (_localContentProviderServiceProxy = ObjectFactory.Container.GetInstance<ILocalContentProviderServiceProxy>()); }
            set { _localContentProviderServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the file uploader.
        /// </summary>
        /// <value>
        /// The file uploader.
        /// </value>
        public IFileUploader FileUploader
        {
            get { return _fileUploader ?? (_fileUploader = ObjectFactory.Container.GetInstance<IFileUploader>()); }
            set { _fileUploader = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Default action method for controller.
        /// </summary>
        /// <returns>
        /// Returns view
        /// </returns>
        public ActionResult Index(SearchRequest request)
        {
            var searchViewModel = new SearchViewModel
            {
                NavigationLabels = new Collection<KeyValuePair<string, string>>(),
                IsAllowToBorrowLibraryCatalog = SessionManager.IsAllowToBorrowLibraryCatalog,
                IsDocumentVisitedLogEnabled = CommonFunction.IsLogVisitedDocumentAndSource()
            };
            searchViewModel.NavigationLabels.AddRange(SearchController.GetNavigationLabels());
            var searchRequestViewModel = new SearchRequestViewModel
            {
                SearchType = Core.General.WebConstants.SearchType.LibraryCatalog,
                IsCatalogAdminCatalogOverviewRequest = true
            };
            if (request != null)
            {
                searchRequestViewModel.SearchText = request.SearchText;
                searchRequestViewModel.Filters.AddRange(request.Filters);
                searchRequestViewModel.ExcludedFilters.AddRange(request.ExcludedFilters);
                searchRequestViewModel.SearchBy = SearchByOption.IsValid(request.SearchBy) ? request.SearchBy.ToUpper(CultureInfo.InvariantCulture) : null;
                searchRequestViewModel.Sort = !string.IsNullOrWhiteSpace(request.Sort) ? request.Sort : TextSearchSortOrder.RelevanceDesc;
            }
            searchViewModel.SearchRequest = searchRequestViewModel;
            return View("~/Views/Search/Index.cshtml", searchViewModel);
        }

        /// <summary>
        /// Loads catalog.
        /// </summary>
        /// <returns>Return view</returns>
        [HttpGet]
        public ActionResult Load()
        {
            var model = new LibraryCatalogViewModel();
            SetFormData(model);
            return View("LoadEditCatalog", model);
        }

        /// <summary>
        /// Edits the specified catalog.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="message">The message.</param>
        /// <returns>
        /// Returns view
        /// </returns>
        [HttpGet]
        public ActionResult Edit(long id, string message)
        {
            if (id > 0)
            {
                var catalog = LibraryCatalogService.GetLibraryCatalog(id, SessionManager.CompanyId ?? 0);
                if (catalog != null)
                {
                    var model = Mapper.Map<LibraryCatalogDetail, LibraryCatalogViewModel>(catalog);
                    model.IsDocumentFileUploaded = catalog.IsDocumentFileUploaded && !string.IsNullOrWhiteSpace(catalog.FileName) && !string.IsNullOrWhiteSpace(catalog.FileLocation);
                    model.IsCoverImageUploaded = !string.IsNullOrWhiteSpace(catalog.CoverImageFile);
                    if (catalog.IsUploaded && catalog.IsDocumentFileUploaded && !catalog.Timestamp.HasValue)
                    {
                        model.PdfDocumentUrl = string.Format(CultureInfo.InvariantCulture, @"{0}/{1}?{2}", WebsiteUrlManager.WebsiteBaseAddress + CommonConstants.Documents, catalog.DocumentId, CatalogDocument.PreventCatalog);
                    }
                    SetFormData(model);
                    if (catalog.PublicationDate.HasValue)
                    {
                        model.PublicationDate = catalog.PublicationDate.Value.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                    }
                    if (!string.IsNullOrWhiteSpace(message) && string.Equals(message, MessageType.Success.ToString(), StringComparison.OrdinalIgnoreCase))
                    {
                        model.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.AdministratorCatalogSaveSuccess };
                    }
                    return View("LoadEditCatalog", model);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves this instance.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="model">The model.</param>
        /// <returns>
        /// Returns view
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(long? id, LibraryCatalogViewModel model)
        {
            if (model != null && ModelState.IsValid)
            {
                model.FrontEndActionMessageViewModel = null;
                var isUpdate = id.HasValue && id.Value > 0;
                LibraryCatalogDetail libraryCatalog = null;
                if (!IsValidModel(model))
                {
                    return View("LoadEditCatalog", model);
                }
                var publishers = PublisherService.GetPublishers(SessionManager.UserId ?? 0);
                var lawAreas = LawAreaService.GetLawAreas();
                if (CheckValidSelectedValue(publishers, lawAreas, model))
                {
                    if (isUpdate)
                    {
                        libraryCatalog = LibraryCatalogService.GetLibraryCatalog(id.Value, SessionManager.CompanyId ?? 0);
                        if (libraryCatalog == null)
                        {
                            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                        }
                    }
                    var request = Mapper.Map<LibraryCatalogViewModel, LibraryCatalogSaveRequest>(model);
                    var response = Save(id, libraryCatalog, model, request);
                    if (response != null && response.CatalogId.HasValue)
                    {
                        if (string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                        {
                            return RedirectToAction("Bookshelf", "LibraryCatalogs", new { id = response.CatalogId, message = MessageType.Warning.ToString() });
                        }
                        else
                        {
                            model.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.AdministratorCatalogUploadErrorMessage, MessageType = MessageType.Error };
                        }
                    }
                    else
                    {
                        return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                    }
                }
                SetFormData(model);
                return View("LoadEditCatalog", model);
            }
            if (model == null)
            {
                model = new LibraryCatalogViewModel();
            }
            model.FrontEndActionMessageViewModel = null;
            SetFormData(model);
            return View("LoadEditCatalog", model);
        }

        /// <summary>
        /// Saves the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="libraryCatalog">The library catalog.</param>
        /// <param name="model">The model.</param>
        /// <param name="request">The request.</param>
        /// <returns>Return catalog save response</returns>
        private LibraryCatalogSaveResponse Save(long? id, LibraryCatalogDetail libraryCatalog, LibraryCatalogViewModel model, LibraryCatalogSaveRequest request)
        {
            var sanitizer = new HtmlSanitizer();
            var companyId = SessionManager.CompanyId ?? 0;
            var userId = SessionManager.UserId ?? 0;
            var uniqueId = libraryCatalog != null && !string.IsNullOrWhiteSpace(libraryCatalog.UniqueId) ? libraryCatalog.UniqueId : Guid.NewGuid().ToString();
            if (int.TryParse(model.IssueYear, out var issueYear))
            {
                request.IssueYear = issueYear;
            }
            request.Id = id;
            request.CompanyId = companyId;
            request.UniqueId = uniqueId;
            request.Summary = !string.IsNullOrWhiteSpace(request.Summary) ? sanitizer.Sanitize(request.Summary) : string.Empty;
            var checkUpdate = id.HasValue && id.Value > 0;
            request.Action = checkUpdate ? LibraryCatalogOperation.Update : LibraryCatalogOperation.Add;
            request.ActionByUserId = userId;
            request.CompanyName = SessionManager.CompanyName;
            request.UserEmail = SessionManager.UserEmailAddress;
            request.BookCode = libraryCatalog != null && !string.IsNullOrWhiteSpace(libraryCatalog.BookCode) ? libraryCatalog.BookCode : string.Empty;
            if (!string.IsNullOrWhiteSpace(model.PublicationDate) && DateTime.TryParseExact(model.PublicationDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime publicationDate))
            {
                request.PublicationDate = publicationDate;
            }
            if (string.IsNullOrWhiteSpace(model.FileOperation) && model.Document != null && model.Document.ContentLength > 0)
            {
                request.FileName = model.Document.FileName;
                request.FileLocation = UploadFile(model.Document, companyId, uniqueId);
                request.IsDocumentFileUploaded = !string.IsNullOrWhiteSpace(request.FileLocation);
            }
            else if (id.HasValue && id.Value > 0)
            {
                request.FileLocation = libraryCatalog != null && !string.IsNullOrWhiteSpace(libraryCatalog.FileLocation) ? libraryCatalog.FileLocation : string.Empty;
                request.FileName = libraryCatalog != null && !string.IsNullOrWhiteSpace(libraryCatalog.FileName) ? libraryCatalog.FileName : string.Empty;
                request.IsDocumentFileUploaded = libraryCatalog != null && libraryCatalog.IsDocumentFileUploaded;
                if (!string.IsNullOrWhiteSpace(model.FileOperation))
                {
                    PerformFileOperation(id.Value, model, request, companyId);
                }
            }
            PerformCoverImageOperation(libraryCatalog, model, request);
            return LibraryCatalogService.Save(request);
        }

        /// <summary>
        /// Checks the valid selected value.
        /// </summary>
        /// <param name="publishers">The publishers.</param>
        /// <param name="lawAreas">The law areas.</param>
        /// <param name="model">The model.</param>
        /// <returns>Return selected value is valid or not</returns>
        private static bool CheckValidSelectedValue(ICollection<string> publishers, ICollection<string> lawAreas, LibraryCatalogViewModel model)
        {
            var isValid = !(!string.IsNullOrWhiteSpace(model.Publisher) && publishers != null && publishers.Count > 0 && !publishers.Any(x => string.Equals(x, model.Publisher, StringComparison.OrdinalIgnoreCase)));
            if (lawAreas != null && lawAreas.Count > 0 && model.LawAreas.Any(lawArea => !lawAreas.Contains(lawArea, StringComparer.OrdinalIgnoreCase)))
            {
                isValid = false;
            }
            var documentTypes = GetDocumentTypes();
            if (documentTypes.Count > 0 && !documentTypes.Any(x => string.Equals(x.Value, model.DocumentType, StringComparison.OrdinalIgnoreCase)))
            {
                isValid = false;
            }
            return isValid;
        }

        /// <summary>
        /// Open Bookshelf of the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="message">The message.</param>
        /// <returns>
        /// Returns view
        /// </returns>
        [HttpGet]
        public ActionResult Bookshelf(long id, string message)
        {
            var companyId = SessionManager.CompanyId ?? 0;
            if (id > 0 && LibraryCatalogService.IsAccessible(id, companyId))
            {
                var isAllowToAutoGenerateBookCode = LibraryCatalogService.GetIsAllowToAutoGenerateBookCode(SessionManager.UserId ?? 0);
                var model = new BookshelfViewModel
                {
                    Id = id,
                    CompanyId = companyId,
                    LibraryCatalogInformation = new List<LibraryCatalogInformationViewModel>(),
                    IsAllowToBorrowLibraryCatalog = SessionManager.IsAllowToBorrowLibraryCatalog,
                    IsAllowToAutoGenerateBookCode = isAllowToAutoGenerateBookCode
                };
                var data = LibraryCatalogService.GetCatalogInformation(id);
                if (data != null && data.Count > 0)
                {
                    model.LibraryCatalogInformation.AddRange(Mapper.Map<ICollection<LI.Model.BusinessModel.Library.LibraryCatalogInformation>, ICollection<LibraryCatalogInformationViewModel>>(data));
                }
                SetBookshelfModel(model);
                if (!string.IsNullOrWhiteSpace(message) && string.Equals(message, MessageType.Success.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    model.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.AdministratorCatalogInformationSaveSuccess };
                }
                if (!string.IsNullOrWhiteSpace(message) && string.Equals(message, MessageType.Warning.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    model.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.AdministratorCatalogSaveMessage };
                }
                return View("Bookshelf", model);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Save Bookshelf of the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="model">The bookshelf view model.</param>
        /// <returns>
        /// Returns view
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Bookshelf(long id, BookshelfViewModel model)
        {
            var companyId = SessionManager.CompanyId ?? 0;
            if (id > 0 && LibraryCatalogService.IsAccessible(id, companyId))
            {
                var request = new LibraryCatalogInformationSaveRequest
                {
                    CatalogId = id,
                    ModifiedByUserId = SessionManager.UserId ?? 0
                };
                if (model != null && model.LibraryCatalogInformation != null && model.LibraryCatalogInformation.Count > 0)
                {
                    var data = Mapper.Map<ICollection<LibraryCatalogInformationViewModel>, ICollection<LI.Model.BusinessModel.Library.LibraryCatalogInformation>>(CleanupLibraryCatalogInformation(model.LibraryCatalogInformation));
                    request.LibraryCatalogInformation.AddRange(data);
                }
                var response = _libraryCatalogServiceProxy.SaveLibraryCatalogInformation(request);
                if (response != null && string.Equals(response.Status, ResponseStatus.Success, StringComparison.Ordinal))
                {
                    _libraryCatalogServiceProxy.SendCrabRequest(new LibraryCatalogCrabRequest { CatalogId = id, CompanyId = SessionManager.CompanyId ?? 0, UserId = SessionManager.UserId ?? 0, CompanyName = SessionManager.CompanyName, UserEmail = SessionManager.UserEmailAddress });
                    return RedirectToRoute("CompanyAdministrator_LibraryCatalogs_Action", new
                    {
                        Controller = "LibraryCatalogs",
                        action = "Bookshelf",
                        id,
                        Message = MessageType.Success.ToString()
                    });
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Updates the borrow status.
        /// </summary>
        /// <param name="requestData">The request.</param>
        /// <returns>Returns status and duplicate book code</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CheckDuplicateBookCode(LibraryCatalogBookCodeValidationViewModel requestData)
        {
            if (requestData != null)
            {
                var request = new LibraryCatalogBookCodeValidationRequest
                {
                    CompanyId = SessionManager.CompanyId ?? 0,
                    LibraryCatalogId = requestData.LibraryCatalogId,
                    LibraryBookCodeInformation = requestData.LibraryBookCodeInformation
                };
                var response = LibraryCatalogService.CheckDuplicateBookCode(request);
                return Json(response.Status == ResponseStatus.InError ? response : null, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(null, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Removes the multiple catalogs.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LoadRemoveCatalog(ICollection<string> documentIds)
        {
            return documentIds.HasItem()
                ? PartialView(PartialViewPath.AdministratorDeleteLibraryCatalog, documentIds)
                : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }



        /// <summary>
        /// Removes the specified catalog ids.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns status of removed catalogs.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult RemoveCatalogDocuments(ICollection<string> documentIds)
        {
            if (documentIds != null && documentIds.Count > 0)
            {
                var deleteCatalogsRequest = new DeleteCatalogsRequest { UserId = SessionManager.UserId ?? 0, CompanyName = SessionManager.CompanyName };
                deleteCatalogsRequest.DocumentIds.AddRange(documentIds);
                var docIds = LibraryCatalogService.Delete(deleteCatalogsRequest);
                if (docIds.HasItem())
                {
                    deleteCatalogsRequest.DocumentIds.Clear();
                    deleteCatalogsRequest.DocumentIds.AddRange(docIds);
                    var catalogsCoverImageFilesName = LibraryCatalogService.GetCoverImageFilesNameByDocumentIds(deleteCatalogsRequest);
                    if (catalogsCoverImageFilesName?.Count == docIds.Count)
                    {
                        foreach (var coverImageFileName in catalogsCoverImageFilesName.Where(x => !string.IsNullOrWhiteSpace(x)))
                        {
                            DeleteImageFile(coverImageFileName);
                        }
                        LibraryCatalogService.RemoveCatalogDocuments(deleteCatalogsRequest);
                        return documentIds.Count == docIds.Count
                            ? GetJsonResult(MessageType.Success, TextResources.AdministratorDeleteCatalogsSuccessMessage)
                            : (ActionResult)GetJsonResult(MessageType.Success, TextResources.AdministratorDeleteCatalogsPartialSuccessMessage);
                    }
                    return GetJsonResult(MessageType.Error, TextResources.AdministratorDeleteCatalogsUnauthorizedOrDocumentNotFoundErrorMessage);
                }
                return GetJsonResult(MessageType.Error, TextResources.AdministratorDeleteCatalogsFailureMessage);
            }
            return GetJsonResult(MessageType.Error, TextResources.InvalidData);
        }

        /// <summary>
        /// Cancels this instance.
        /// </summary>
        /// <returns>Return redirect action</returns>
        public ActionResult Cancel()
        {
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Auto complete author search suggestions.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns list of auto complete author search suggestions.
        /// </returns>
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetAuthors(string query)
        {
            var authorSearchText = CommonFunction.RemoveUnsafeCharacters(query);
            var result = new List<string>();
            if (!string.IsNullOrWhiteSpace(authorSearchText))
            {
                var autocompleteAuthors = LibraryCatalogService.GetAutoCompleteAuthors(authorSearchText);
                if (autocompleteAuthors?.Count > 0)
                {
                    result.AddRange(autocompleteAuthors);
                }
            }
            return new JsonNetActionResult(result);
        }

        /// <summary>
        /// Gets the book metadata.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetBookMetadata(string isbn)
        {
            var response = new JsonResponse();
            if (!string.IsNullOrWhiteSpace(isbn) && isbn.Length <= LibraryCatalog.Isbn)
            {
                var bookMetadata = LibraryCatalogService.GetBookMetadata(isbn);
                if (bookMetadata != null)
                {
                    response.Success = true;
                    response.Data = Mapper.Map<BookMetadata, BookMetadataResponse>(bookMetadata);
                }
            }
            else
            {
                response.Message = TextResources.LibraryCatalogSearchWithInvalidIsbnMessage;
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Exports the library catalog data for the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action Result.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult Export(LibraryCatalogRequest request)
        {
            if (request != null)
            {
                var status = SetCatalogBookCodeFilter(request);
                if (string.IsNullOrWhiteSpace(status))
                {
                    SetLibraryCatalogFilters(request);
                    var requestData = Mapper.Map<LibraryCatalogRequest, LibraryCatalogExportRequest>(request);
                    requestData.CompanyId = SessionManager.CompanyId ?? 0;
                    requestData.UserId = SessionManager.UserId ?? 0;
                    status = LibraryCatalogService.Export(requestData);
                }
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(new { success = true, valMessage = TextResources.LibraryCatalogExportSuccessMessage, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                var message = string.Equals(status, ResponseStatus.UserImportNoData, StringComparison.OrdinalIgnoreCase) ? TextResources.LibraryCatalogExportDataNotFoundMessage : TextResources.InvalidData;
                return Json(new { success = false, valMessage = string.Empty, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(new { success = false, valMessage = string.Empty, errorMessage = TextResources.InvalidData }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the topics 
        /// </summary>
        /// <returns>
        /// Returns the view.
        /// </returns>
        [HttpGet]
        public ActionResult Topics()
        {
            return View("LibraryCatalogTopic", new LibraryCatalogTopicViewModel());
        }

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <returns>
        /// Returns the collection of the topics.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetTopics(int startOffset)
        {
            var companyId = SessionManager.CompanyId ?? 0;
            var response = LibraryCatalogService.GetTopics(startOffset, companyId);
            return Json(response != null ? LightBoxResult.GetResult(true, false, false, response) : null, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the add and edit library catalog topic.
        /// </summary>
        /// <returns>
        /// Returns the view.
        /// </returns>
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadEditLibraryCatalogTopic(LibraryCatalogTopicViewModel libraryCatalogTopicViewModel)
        {
            ModelState.Clear();
            return libraryCatalogTopicViewModel != null ? PartialView(PartialViewPath.AddEditLibraryCatalogTopic, libraryCatalogTopicViewModel) : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the delete library catalog topic.
        /// </summary>
        /// <returns>
        /// Returns the view.
        /// </returns>
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadDeleteLibraryCatalogTopic(LibraryCatalogTopicViewModel libraryCatalogTopicViewModel)
        {
            return libraryCatalogTopicViewModel != null ? PartialView(PartialViewPath.DeleteLibraryCatalogTopic, libraryCatalogTopicViewModel) : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the library catalog topic
        /// </summary>
        /// <param name="libraryCatalogTopicViewModel"></param>
        /// <returns>
        /// Returns Action Result.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult SaveLibraryCatalogTopic(LibraryCatalogTopicViewModel libraryCatalogTopicViewModel)
        {
            if (libraryCatalogTopicViewModel != null)
            {
                var request = Mapper.Map<LibraryCatalogTopicViewModel, LibraryCatalogTopicRequest>(libraryCatalogTopicViewModel);
                request.CompanyId = SessionManager.CompanyId ?? 0;
                var status = LibraryCatalogService.SaveLibraryCatalogTopic(request);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
                }
                if (string.Equals(status, ResponseStatus.AlreadyExist, StringComparison.OrdinalIgnoreCase))
                {
                    libraryCatalogTopicViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.LibraryCatalogTopicAlreadyExistText, MessageType = MessageType.Warning };
                    return Json(LightBoxResult.GetResult(false, false, false, libraryCatalogTopicViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                }
                libraryCatalogTopicViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.AdminTopicsNotFound, MessageType = MessageType.Error };
                return Json(LightBoxResult.GetResult(false, false, false, libraryCatalogTopicViewModel), ContentType.ApplicationJson, Encoding.UTF8);

            }
            return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidData), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Deletes the library catalog topic
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Action Result.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteLibraryCatalogTopic(int id)
        {
            if (id > 0)
            {
                var companyId = SessionManager.CompanyId ?? 0;
                var status = LibraryCatalogService.DeleteLibraryCatalogTopic(id, companyId);
                return Json(string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) ? LightBoxResult.GetResult(true, false, false) : LightBoxResult.GetResult(false, false, false, new FrontEndActionMessageViewModel { Message = TextResources.AdminTopicsNotFound, MessageType = MessageType.Error }), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidData), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Sets the library catalog filters.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetLibraryCatalogFilters(LibraryCatalogRequest request)
        {
            if (string.Equals(request.CatalogFilter, CatalogFilter.CheckIn, StringComparison.OrdinalIgnoreCase))
            {
                var checkInDocumentIds = LibraryCatalogService.GetCheckInDocumentIds(SessionManager.CompanyId ?? 0, false);
                if (checkInDocumentIds.HasItem())
                {
                    request.Filters.Add(SearchIndex.Id + NavigationSeparator.FieldValueSeparator + string.Join(NavigationSeparator.MultipleFilterValueSeparator, checkInDocumentIds));
                }
            }
            else if (string.Equals(request.CatalogFilter, CatalogFilter.Checkout, StringComparison.OrdinalIgnoreCase))
            {
                var checkOuDocumentIds = LibraryCatalogService.GetCheckoutDocumentIds(SessionManager.CompanyId ?? 0, false);
                if (checkOuDocumentIds.HasItem())
                {
                    request.Filters.Add(SearchIndex.Id + NavigationSeparator.FieldValueSeparator + string.Join(NavigationSeparator.MultipleFilterValueSeparator, checkOuDocumentIds));
                }
            }
        }

        /// <summary>
        /// Sets the catalog book code filter.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return status of setup catalog book code filter</returns>
        private string SetCatalogBookCodeFilter(LibraryCatalogRequest request)
        {
            var status = string.Empty;
            if (!string.IsNullOrWhiteSpace(request.SearchText) && string.Equals(request.CatalogSearchBy, SearchByOption.BookCode, StringComparison.OrdinalIgnoreCase))
            {
                var catalogDocumentIds = LibraryCatalogService.GetLibraryCatalogDocumentIds(request.SearchText, SessionManager.CompanyId ?? 0);
                if (catalogDocumentIds != null && catalogDocumentIds.Count > 0)
                {
                    request.SearchText = string.Empty;
                    request.Filters.Add(SearchIndex.Id + NavigationSeparator.FieldValueSeparator + string.Join(NavigationSeparator.MultipleFilterValueSeparator, catalogDocumentIds));
                }
                else
                {
                    status = ResponseStatus.UserImportNoData;
                }
            }
            return status;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the document types.
        /// </summary>
        /// <returns>
        /// Returns document types
        /// </returns>
        private static ICollection<SelectListItem> GetDocumentTypes()
        {
            var documentTypes = new List<SelectListItem>();
            var documentTypeConfigurations = AppSettingManager.CatalogDocumentTypes;
            if (!string.IsNullOrWhiteSpace(documentTypeConfigurations))
            {
                documentTypes.AddRange(documentTypeConfigurations.Split(new[] { '#' }, StringSplitOptions.RemoveEmptyEntries).OrderBy(x => x).Select(x => new SelectListItem { Text = x, Value = x }).ToList());
            }
            return documentTypes;
        }

        /// <summary>
        /// Gets the material types.
        /// </summary>
        /// <returns>
        /// Returns material types
        /// </returns>
        private static ICollection<SelectListItem> GetMaterialTypes()
        {
            var materialTypes = new List<SelectListItem> { new SelectListItem { Text = TextResources.DropDownSelectText, Value = string.Empty } };
            var materialTypeConfigurations = AppSettingManager.CatalogMaterialTypes;
            if (!string.IsNullOrWhiteSpace(materialTypeConfigurations))
            {
                var configuredMaterialList = materialTypeConfigurations.Split(new[] { '#' }, StringSplitOptions.RemoveEmptyEntries).OrderBy(x => x).Select(x => new SelectListItem { Text = x, Value = x }).ToList();
                if (configuredMaterialList.Count > 0)
                {
                    materialTypes.AddRange(configuredMaterialList);
                }
            }
            return materialTypes;
        }

        /// <summary>
        /// Sets the form data.
        /// </summary>
        /// <param name="model">The library catalog view model.</param>
        private void SetFormData(LibraryCatalogViewModel model)
        {
            model.DocumentTypes = new List<SelectListItem> { new SelectListItem { Text = TextResources.LibraryCatalogTypeAlternativeText, Value = string.Empty } };
            model.Publishers = new List<SelectListItem> { new SelectListItem { Text = TextResources.LibraryCatalogPublisherAlternativeText, Value = string.Empty } };
            model.DocumentTypes.AddRange(GetDocumentTypes());
            var lawAreas = LawAreaService.GetLawAreas();
            if (lawAreas != null && lawAreas.Count > 0)
            {
                model.LawAreaList.AddRange(lawAreas);
            }
            var publishers = PublisherService.GetPublishers(SessionManager.UserId ?? 0);
            if (publishers != null && publishers.Count > 0)
            {
                model.Publishers.AddRange(publishers.Select(x => new SelectListItem { Text = x, Value = x }).ToList());
            }
            if (model.Authors == null)
            {
                model.Authors = new List<string>();
            }
            if (model.Keywords == null)
            {
                model.Keywords = new List<string>();
            }
            var topics = LibraryCatalogService.GetTopicsByCompanyId(SessionManager.CompanyId ?? 0);
            if (topics.HasItem())
            {
                model.TopicList.AddRange(topics);
            }
            if (model.Topics != null && model.Topics.Count > 0)
            {
                var otherTopics = model.Topics.Except(model.TopicList).ToList();
                model.TopicList.AddRange(otherTopics);
            }
        }

        /// <summary>
        /// Determines whether model is valid model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>
        ///   <c>true</c> if model is valid model; otherwise, <c>false</c>.
        /// </returns>
        private bool IsValidModel(LibraryCatalogViewModel model)
        {
            var isValid = true;
            var messages = new List<string>();
            model.FrontEndActionMessageViewModel = null;
            if (!string.IsNullOrWhiteSpace(model.Publisher) && !string.Equals(PublisherName.Diversen, model.Publisher.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                model.OtherPublisher = null;
            }
            ValidateLibraryCatalogUrlInformation(model, messages);
            ValidateMultipleValueProperties(model, messages);
            if (messages.Count > 0)
            {
                isValid = false;
                model.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Messages = messages };
                SetFormData(model);
            }
            return isValid;
        }

        /// <summary>
        /// Validates the library catalog URL information.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="messages">The messages.</param>
        private static void ValidateLibraryCatalogUrlInformation(LibraryCatalogViewModel model, ICollection<string> messages)
        {
            if (model.LibraryCatalogUrls.Count > 0)
            {
                if (model.LibraryCatalogUrls.Any(x => !string.IsNullOrWhiteSpace(x.Title) && string.IsNullOrWhiteSpace(x.Url)))
                {
                    messages.Add(TextResources.LibraryCatalogEmptyUrlMessage);
                }
                if (model.LibraryCatalogUrls.Any(x => !string.IsNullOrWhiteSpace(x.Url) && x.Url.Length > LI.Core.Database.Tables.LibraryCatalogUrl.Url))
                {
                    messages.Add(string.Format(CultureInfo.InvariantCulture, TextResources.LibraryCatalogUrlMaxLengthMessage, LI.Core.Database.Tables.LibraryCatalogUrl.Url));
                }
                if (model.LibraryCatalogUrls.Any(x => !string.IsNullOrWhiteSpace(x.Title) && x.Title.Length > LI.Core.Database.Tables.LibraryCatalogUrl.Title))
                {
                    messages.Add(string.Format(CultureInfo.InvariantCulture, TextResources.LibraryCatalogUrlNameMaxLengthMessage, LI.Core.Database.Tables.LibraryCatalogUrl.Title));
                }
                if (model.LibraryCatalogUrls.Any(x => !string.IsNullOrWhiteSpace(x.Url) && !Regex.IsMatch(x.Url, UrlRegex.Url, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60))))
                {
                    messages.Add(TextResources.CustomLinkUrlInvalidMessage);
                }
            }
        }

        /// <summary>
        /// Validates the multiple value properties.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="messages">The messages.</param>
        private static void ValidateMultipleValueProperties(LibraryCatalogViewModel model, ICollection<string> messages)
        {
            if (model.Authors != null && model.Authors.Count > 0)
            {
                if (model.Authors.Any(x => x.Length > LibraryCatalog.Author))
                {
                    messages.Add(string.Format(CultureInfo.InvariantCulture, TextResources.AdministratorCatalogAuthorMaxLength, LibraryCatalog.Author));
                }
                var uniqueAuthors = model.Authors.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                if (uniqueAuthors.Count != model.Authors.Count)
                {
                    messages.Add(TextResources.LibraryCatalogDuplicateAuthorValidationMessage);
                }
            }
            if (model.Keywords != null && model.Keywords.Count > 0)
            {
                if (model.Keywords.Any(x => x.Length > LibraryCatalog.Keyword))
                {
                    messages.Add(string.Format(CultureInfo.InvariantCulture, TextResources.LibraryCatalogKeywordMaxLengthMessage, LibraryCatalog.Keyword));
                }
                var uniqueKeywords = model.Keywords.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                if (uniqueKeywords.Count != model.Keywords.Count)
                {
                    messages.Add(TextResources.LibraryCatalogDuplicateKeywordValidationMessage);
                }
            }
            if (model.LawAreas != null && model.LawAreas.Count > 0)
            {
                if (model.LawAreas.Any(x => x.Length > LibraryCatalog.LawArea))
                {
                    messages.Add(string.Format(CultureInfo.InvariantCulture, TextResources.LibraryCatalogLawAreaMaxLengthMessage, LibraryCatalog.LawArea));
                }
                var uniqueLawAreas = model.LawAreas.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                if (uniqueLawAreas.Count != model.LawAreas.Count)
                {
                    messages.Add(TextResources.LibraryCatalogDuplicateLawAreaValidationMessage);
                }
            }
            if (model.Topics != null && model.Topics.Count > 0)
            {
                if (model.Topics.Any(x => x.Length > LibraryCatalog.Topic))
                {
                    messages.Add(string.Format(CultureInfo.InvariantCulture, TextResources.LibraryCatalogTopicMaxLengthMessage, LibraryCatalog.Topic));
                }
                var uniqueTopics = model.Topics.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                if (uniqueTopics.Count != model.Topics.Count)
                {
                    messages.Add(TextResources.LibraryCatalogDuplicateTopicValidationMessage);
                }
            }
        }

        /// <summary>
        /// Saves the cover image.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="uniqueId">The unique identifier.</param>
        /// <param name="existingCoverImageFile">The existing cover image file.</param>
        /// <returns>
        /// Returns cover image name
        /// </returns>
        private string SaveCoverImage(LibraryCatalogViewModel model, string uniqueId, string existingCoverImageFile)
        {
            var fileName = uniqueId + Path.GetExtension(model.CoverImage.FileName);
            var libraryCatalogCoverImagePath = GetLibraryCatalogCoverImagePath();
            if (!DirectoryWrapper.Exists(libraryCatalogCoverImagePath))
            {
                DirectoryWrapper.CreateDirectory(libraryCatalogCoverImagePath);
            }
            if (!string.IsNullOrWhiteSpace(existingCoverImageFile))
            {
                DeleteImageFile(existingCoverImageFile);
            }
            var fileSavePath = string.Format(CultureInfo.InvariantCulture, @"{0}{1}", libraryCatalogCoverImagePath, fileName);
            model.CoverImage.SaveAs(fileSavePath);
            return fileName;
        }

        /// <summary>
        /// Saves the cover image when isbn search is performed.
        /// </summary>
        /// <param name="coverImageContent">Content of the cover image.</param>
        /// <param name="uniqueId">The unique identifier.</param>
        /// <returns>
        /// Returns cover image file name.
        /// </returns>
        private string SaveCoverImage(DocumentContent coverImageContent, string uniqueId)
        {
            string fileName = null;
            if (coverImageContent != null && coverImageContent.Content.Length > 0)
            {
                fileName = uniqueId + "." + coverImageContent.ContentType.Substring(coverImageContent.ContentType.IndexOf('/') + 1);
                var libraryCatalogCoverImagePath = GetLibraryCatalogCoverImagePath();
                if (!DirectoryWrapper.Exists(libraryCatalogCoverImagePath))
                {
                    DirectoryWrapper.CreateDirectory(libraryCatalogCoverImagePath);
                }
                FileWrapper.WriteAllBytes(libraryCatalogCoverImagePath + fileName, coverImageContent.Content);
            }
            return fileName;
        }

        /// <summary>
        /// Saves the library book cover image.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="request">The request.</param>
        private void SaveLibraryBookCoverImage(LibraryCatalogViewModel model, LibraryCatalogSaveRequest request)
        {
            if (!string.IsNullOrWhiteSpace(model.IsbnSearch) && model.IsLibraryBookCoverImage)
            {
                DocumentContent coverImageContent = null;
                if (!string.IsNullOrWhiteSpace(model.IsbnSearch))
                {
                    coverImageContent = LocalContentProviderServiceProxy.GetThumbnailImage(string.Empty, model.IsbnSearch);
                }
                request.CoverImageFile = SaveCoverImage(coverImageContent, request.UniqueId);
            }
        }

        /// <summary>
        /// Deletes the image file.
        /// </summary>
        /// <param name="coverImageFile">The cover image file.</param>
        private void DeleteImageFile(string coverImageFile)
        {
            var filePath = string.Format(CultureInfo.InvariantCulture, @"{0}{1}", GetLibraryCatalogCoverImagePath(), coverImageFile);
            if (FileWrapper.Exists(filePath))
            {
                FileWrapper.Delete(filePath);
            }
        }

        /// <summary>
        /// Gets the library catalog cover image path.
        /// </summary>
        /// <returns>
        /// Returns catalog cover image path
        /// </returns>
        private static string GetLibraryCatalogCoverImagePath()
        {
            return AppSettingManager.LibraryCatalogCoverImagePath.TrimEnd('\\') + @"\";
        }

        /// <summary>
        /// Cleanups the library catalog information.
        /// </summary>
        /// <param name="libraryCatalogInformation">The library catalog information.</param>
        /// <returns>
        /// Returns library catalog information
        /// </returns>
        private static ICollection<LibraryCatalogInformationViewModel> CleanupLibraryCatalogInformation(ICollection<LibraryCatalogInformationViewModel> libraryCatalogInformation)
        {
            return libraryCatalogInformation.Where(x => !string.IsNullOrWhiteSpace(x.PlaceCode) || !string.IsNullOrWhiteSpace(x.Material) || !string.IsNullOrWhiteSpace(x.BookCode) || !string.IsNullOrWhiteSpace(x.Location)).Select(x => x).ToList();
        }

        /// <summary>
        /// Sets the bookshelf model.
        /// </summary>
        /// <param name="model">The model.</param>
        private static void SetBookshelfModel(BookshelfViewModel model)
        {
            model.Materials.Clear();
            model.Materials.AddRange(GetMaterialTypes());
            if (!(model.LibraryCatalogInformation != null && model.LibraryCatalogInformation.Count > 0))
            {
                model.LibraryCatalogInformation = new List<LibraryCatalogInformationViewModel> { new LibraryCatalogInformationViewModel() };
                model.DocumentId = model.LibraryCatalogInformation.Select(x => x.DocumentId).FirstOrDefault();
            }
            var materialValuesToHideCheckInCheckout = AppSettingManager.LibraryCatalogMaterialValuesToDisableCheckInCheckout.Split(new[] { '#' }, StringSplitOptions.RemoveEmptyEntries);
            var placeValuesToHideCheckInCheckout = AppSettingManager.LibraryCatalogPlaceValuesToDisableCheckInCheckout.Split(new[] { '#' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var libraryCatalogInformation in model.LibraryCatalogInformation)
            {
                libraryCatalogInformation.HideCheckInAndCheckout = !(materialValuesToHideCheckInCheckout.ContainsWithoutCase(libraryCatalogInformation.Material) || placeValuesToHideCheckInCheckout.ContainsWithoutCase(libraryCatalogInformation.Place?.Trim()));
            }
        }

        /// <summary>
        /// Gets the json result.
        /// </summary>
        /// <param name="messageType">Type of the message.</param>
        /// <param name="message">The message.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        private JsonResult GetJsonResult(MessageType messageType, string message)
        {
            return Json(LightBoxResult.GetResult(messageType == MessageType.Success, false, false
                , new FrontEndActionMessageViewModel
                {
                    MessageType = messageType,
                    Message = message
                }), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the catalog user selection.
        /// </summary>
        /// <param name="libraryCatalogUserSelectionViewModel">The library catalog user selection view model.</param>
        /// <returns>Returns partial view for user selection</returns>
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
        /// <returns>Returns auto complete user list</returns>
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
        /// Updates the check in status.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns status for check in</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateCheckInStatus(LibraryCatalogBorrowRequest request)
        {
            if (request != null && request.Id > 0)
            {
                request.UserId = request.UserId > 0 ? request.UserId : SessionManager.UserId ?? 0;
                request.LogOnUserId = SessionManager.UserId ?? 0;
                request.CompanyId = SessionManager.CompanyId ?? 0;
                LibraryCatalogService.UpdateCheckInStatus(request);
                return Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Gets the and update borrow details.
        /// </summary>
        /// <param name="libraryCatalogInformationRequest">The library catalog information request.</param>
        /// <returns>Returns the add and update borrow status</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public JsonResult UpdateBorrowStatus(LibraryCatalogBorrowRequestViewModel libraryCatalogInformationRequest)
        {
            var request = new LibraryCatalogBorrowRequest();
            if (libraryCatalogInformationRequest != null)
            {
                request.CompanyId = SessionManager.CompanyId ?? 0;
                request.Id = libraryCatalogInformationRequest.Id;
                request.Action = libraryCatalogInformationRequest.Action;
                request.DocumentId = libraryCatalogInformationRequest.DocumentId;
                request.LogOnUserId = SessionManager.UserId ?? 0;
                request.UserId = libraryCatalogInformationRequest.UserId > 0 ? libraryCatalogInformationRequest.UserId : SessionManager.UserId ?? 0;
            }
            return Json(LibraryCatalogService.UpdateBorrowStatus(request), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Determines whether the specified identifier is checkout.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns checkout id</returns>
        [HttpGet]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetCheckoutId(long id)
        {
            var isCheckout = 0;
            if (id > 0)
            {
                isCheckout = LibraryCatalogService.GetCheckoutId(id);
            }
            return Json(isCheckout, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Loads the catalog check in confirmation.
        /// </summary>
        /// <param name="checkInConfirmationViewModel">The check in confirmation view model.</param>
        /// <returns>Returns partial view for check in confirmation</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadCatalogCheckInConfirmation(CheckInConfirmationViewModel checkInConfirmationViewModel)
        {
            return PartialView(PartialViewPath.CheckInConfirmation, checkInConfirmationViewModel);
        }

        /// <summary>
        /// Uploads the file.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="uniqueId">The unique identifier.</param>
        /// <returns>Returns the uploaded file path.</returns>
        private string UploadFile(HttpPostedFileBase document, int companyId, string uniqueId)
        {
            var fileUploadPath = string.Empty;
            var data = GetBytes(document);
            if (data.Length > 0)
            {
                var fileName = string.Concat(uniqueId, Path.GetExtension(document.FileName));
                var directories = new List<string> { companyId.ToString(CultureInfo.InvariantCulture), FileUploadBaseDirectory.Catalog };
                try
                {
                    var fileUploadRequest = new FileUploadRequest
                    {
                        FileName = fileName,
                        Data = data,
                        BasePath = AppSettingManager.OwnCloudPathForFileUpload,
                        UserName = AppSettingManager.OwnCloudUserNameForFileUpload,
                        Password = AppSettingManager.OwnCloudPasswordForFileUpload
                    };
                    fileUploadRequest.Directories.AddRange(directories);
                    fileUploadPath = FileUploader.Upload(fileUploadRequest);
                }
                catch (Exception ex)
                {
                    ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "Catalog associated file couldn't be uploaded. [File name]: {0} [Unique id]: {1}{2}{3}", document.FileName, uniqueId, Environment.NewLine, ex));
                    throw;
                }
            }
            return fileUploadPath;
        }

        /// <summary>
        /// Gets the bytes.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <returns>Returns the document bytes.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static byte[] GetBytes(HttpPostedFileBase document)
        {
            byte[] data;
            using (var inputStream = document.InputStream)
            {
                if (!(inputStream is MemoryStream memoryStream))
                {
                    memoryStream = new MemoryStream();
                    inputStream.CopyTo(memoryStream);
                }
                data = memoryStream.ToArray();
            }
            return data;
        }

        /// <summary>
        /// Removes the file.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <param name="fileLocation">The file location.</param>
        /// <returns>
        /// Returns true if file has been removed; Otherwise false.
        /// </returns>
        private bool RemoveFile(long catalogId, string fileLocation)
        {
            return LibraryCatalogService.RemoveFile(new RemoveFileRequest { CatalogId = catalogId, CompanyId = SessionManager.CompanyId ?? 0, FileLocation = fileLocation });
        }

        /// <summary>
        /// Performs the file operation.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="model">The model.</param>
        /// <param name="request">The request.</param>
        /// <param name="companyId">The company identifier.</param>
        private void PerformFileOperation(long id, LibraryCatalogViewModel model, LibraryCatalogSaveRequest request, int companyId)
        {
            if (string.Equals(FileOperation.Upload, model.FileOperation, StringComparison.OrdinalIgnoreCase))
            {
                if (model.Document != null && model.Document.ContentLength > 0)
                {
                    if (!string.IsNullOrWhiteSpace(request.FileLocation))
                    {
                        RemoveFile(id, request.FileLocation);
                    }
                    request.FileName = model.Document.FileName;
                    request.FileLocation = UploadFile(model.Document, companyId, request.UniqueId);
                    request.IsDocumentFileUploaded = !string.IsNullOrWhiteSpace(request.FileLocation);
                }
            }
            else if (string.Equals(FileOperation.Remove, model.FileOperation, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(request.FileLocation))
            {
                var isFileRemoved = RemoveFile(id, request.FileLocation);
                if (isFileRemoved)
                {
                    request.FileName = string.Empty;
                    request.FileLocation = string.Empty;
                    request.IsDocumentFileUploaded = false;
                }
            }
        }

        /// <summary>
        /// Performs the cover image operation.
        /// </summary>
        /// <param name="libraryCatalog">The library catalog.</param>
        /// <param name="model">The model.</param>
        /// <param name="request">The request.</param>
        private void PerformCoverImageOperation(LibraryCatalogDetail libraryCatalog, LibraryCatalogViewModel model, LibraryCatalogSaveRequest request)
        {
            if (string.IsNullOrWhiteSpace(model.CoverImageOperation) || (libraryCatalog != null && libraryCatalog.Id > 0 && !string.IsNullOrWhiteSpace(model.CoverImageOperation) && string.Equals(FileOperation.Upload, model.CoverImageOperation, StringComparison.OrdinalIgnoreCase)))
            {
                SaveLibraryBookCoverImage(model, request);
                if (model.CoverImage != null && model.CoverImage.ContentLength > 0)
                {
                    request.CoverImageFile = SaveCoverImage(model, request.UniqueId, libraryCatalog?.CoverImageFile);
                }
            }
            else if (libraryCatalog != null && libraryCatalog.Id > 0 && !string.IsNullOrWhiteSpace(libraryCatalog.CoverImageFile) && !string.IsNullOrWhiteSpace(model.CoverImageOperation) && string.Equals(FileOperation.Remove, model.CoverImageOperation, StringComparison.OrdinalIgnoreCase))
            {
                DeleteImageFile(libraryCatalog.CoverImageFile);
                LibraryCatalogService.RemoveCoverImage(new RemoveCoverImageRequest { CatalogId = libraryCatalog.Id, CompanyId = SessionManager.CompanyId ?? 0 });
            }
        }

        #endregion
    }
}