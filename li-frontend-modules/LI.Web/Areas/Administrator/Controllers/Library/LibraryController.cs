using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Library;
using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.IO;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Digibieb;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Areas.Administrator.Controllers.Content;
using LI.Web.Areas.Administrator.Models.Library;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Areas.Administrator.ViewModel.Digibieb;
using LI.Web.Core.Attributes;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Library;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Infrastructure.Attributes;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.SessionState;
using BookLicense = LI.Model.BusinessModel.AccessRights.BookLicense;
using DigibiebPublisherBooksProviderRequest = LI.Model.BusinessModel.Digibieb.DigibiebPublisherBooksProviderRequest;
using IWebDavRequestHandler = LI.Web.Core.Library.IWebDavRequestHandler;

namespace LI.Web.Areas.Administrator.Controllers.Library
{
    /// <summary>
    /// Library Controller class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.DigibiebShopAdministrator, UserRole.PublisherShopAdministrator }, AllowAllUsersAccessToLibraryShop = true)]
    public class LibraryController : BaseController
    {

        #region Member variables

        /// <summary>
        /// The company management service proxy
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementServiceProxy;

        /// <summary>
        /// The digibieb management service proxy
        /// </summary>
        private IDigibiebManagementServiceProxy _digibiebManagementServiceProxy;

        /// <summary>
        /// The library book management service proxy
        /// </summary>
        private ILibraryBookManagementServiceProxy _libraryBookManagementServiceProxy;

        /// <summary>
        /// The library book content XML generator
        /// </summary>
        private ILibraryBookContentXmlGenerator _libraryBookContentXmlGenerator;

        /// <summary>
        /// The web dav request handler
        /// </summary>
        private IWebDavRequestHandler _webDavRequestHandler;

        /// <summary>
        /// The directory wrapper
        /// </summary>
        private IDirectoryWrapper _directoryWrapper;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private IFileWrapper _fileWrapper;

        /// <summary>
        /// The library alert service proxy
        /// </summary>
        private ILibraryAlertServiceProxy _libraryAlertServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the company management service.
        /// </summary>
        /// <value>
        /// The company management service.
        /// </value>
        public ICompanyManagementServiceProxy CompanyManagementService
        {
            get
            {
                return _companyManagementServiceProxy ?? (_companyManagementServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanyManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _companyManagementServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the digibieb management service proxy.
        /// </summary>
        /// <value>
        /// The digibieb management service proxy.
        /// </value>
        public IDigibiebManagementServiceProxy DigibiebManagementServiceProxy
        {
            get
            {
                return _digibiebManagementServiceProxy ?? (_digibiebManagementServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDigibiebManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _digibiebManagementServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the library book management service proxy.
        /// </summary>
        /// <value>
        /// The library book management service proxy.
        /// </value>
        public ILibraryBookManagementServiceProxy LibraryBookManagementServiceProxy
        {
            get
            {
                return _libraryBookManagementServiceProxy ?? (_libraryBookManagementServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryBookManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _libraryBookManagementServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the library book content XML generator.
        /// </summary>
        /// <value>
        /// The library book content XML generator.
        /// </value>
        public ILibraryBookContentXmlGenerator LibraryBookContentXmlGenerator
        {
            get { return _libraryBookContentXmlGenerator ?? (_libraryBookContentXmlGenerator = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryBookContentXmlGenerator>()); }
            set { _libraryBookContentXmlGenerator = value; }
        }

        /// <summary>
        /// Gets or sets the web dav request handler.
        /// </summary>
        /// <value>
        /// The web dav request handler.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
        public IWebDavRequestHandler WebDavRequestHandler
        {
            get { return _webDavRequestHandler ?? (_webDavRequestHandler = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IWebDavRequestHandler>()); }
            set { _webDavRequestHandler = value; }
        }

        /// <summary>
        /// Gets the is li admin.
        /// </summary>
        /// <value>
        /// The is li admin.
        /// </value>
        private static bool IsLiAdmin
        {
            get { return SessionManager.UserRoles != null && SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator); }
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
        /// Gets or sets the library alert execute manager service proxy.
        /// </summary>
        /// <value>
        /// The library alert execute manager service proxy.
        /// </value>
        public ILibraryAlertServiceProxy LibraryAlertExecuteManagerServiceProxy
        {
            get
            {
                return _libraryAlertServiceProxy ?? (_libraryAlertServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryAlertServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _libraryAlertServiceProxy = value; }
        }

        /// <summary>
        /// Gets the library sort options.
        /// </summary>
        /// <value>
        /// The library sort options.
        /// </value>
        public static Dictionary<string, string> SortOptions
        {
            get
            {
                return new Dictionary<string, string>
                {
                    {LibrarySortOrder.SourceTitle, TextResources.AdminLibrarySortingSourceTitle},
                    {LibrarySortOrder.PublicationDateDesc, TextResources.AdminLibrarySortingPublicationDate},
                    {LibrarySortOrder.PublicationDateAsc, TextResources.AdminLibrarySortingPublicationDateAsc}
                };
            }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Indexes this instance.
        /// </summary>
        /// <returns>
        /// return digibieb book list viewmodel
        /// </returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult Index()
        {
            var digibiebBooklistViewModel = new DigibiebBooklistViewModel
            {
                IsBookshopAdmin = SessionManager.UserRoles != null && SessionManager.UserRoles.Contains(UserRole.DigibiebShopAdministrator),
                IsLiAdmin = IsLiAdmin,
                IsPublisherAdmin = SessionManager.IsPublisherLogOn.HasValue && SessionManager.IsPublisherLogOn.Value && SessionManager.UserRoles != null && SessionManager.UserRoles.Contains(UserRole.PublisherShopAdministrator) && SessionManager.UserRoles != null && SessionManager.UserRoles.Contains(UserRole.PublisherShopAdministrator)
            };
            if (!IsLiAdmin)
            {
                digibiebBooklistViewModel.CompanyId = SessionManager.CompanyId ?? 0;
                digibiebBooklistViewModel.CompanyName = CompanyManagementService.GetCompanyNameById(digibiebBooklistViewModel.CompanyId);
            }
            return View(digibiebBooklistViewModel);
        }

        /// <summary>
        /// Gets the purchased books items for book shop admin.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetBooks(LibraryBooklistRequest request)
        {
            var companyDigibiebBookViewModel = new DigibiebBooklistViewModel();
            if (request == null) return Json(companyDigibiebBookViewModel, ContentType.ApplicationJson, Encoding.UTF8);
            var effectiveCompanyId = GetCompanyId(request.CompanyId);
            request.CompanyId = effectiveCompanyId;
            var requestData = Mapper.Map<LibraryBooklistRequest, DigibiebBookListRequest>(request);
            requestData.IsLiAdmin = IsLiAdmin;
            requestData.IsHideData = requestData.IsLiAdmin && (!requestData.NavigationRequest.HasItem() || (requestData.NavigationRequest.HasItem() && !requestData.NavigationRequest.Any(x => string.Equals(x.Type, DigibiebShopFilterType.Company, StringComparison.OrdinalIgnoreCase))));
            requestData.IsSearchTriggered = requestData.IsLiAdmin && requestData.NavigationRequest.HasItem() && requestData.NavigationRequest.Any(x => string.Equals(x.Type, DigibiebShopFilterType.Search, StringComparison.OrdinalIgnoreCase)) && !requestData.NavigationRequest.Any(x => string.Equals(x.Type, DigibiebShopFilterType.Company, StringComparison.OrdinalIgnoreCase));
            companyDigibiebBookViewModel.IsHideData = requestData.IsHideData;
            companyDigibiebBookViewModel.IsSearchTriggered = requestData.IsSearchTriggered;
            var response = DigibiebManagementServiceProxy.GetBooks(requestData);
            if (response != null && (response.Books.HasItem() || requestData.IsHideData))
            {
                companyDigibiebBookViewModel.Books.AddRange(response.Books);
                companyDigibiebBookViewModel.TotalBuyableBook = response.TotalBuyableBook;
                companyDigibiebBookViewModel.TotalNonBuyableBook = response.TotalNonBuyableBook;
                companyDigibiebBookViewModel.TotalLockedBook = response.TotalLockedBook;
                companyDigibiebBookViewModel.NavigationGroup.AddRange(response.NavigationGroup);
                companyDigibiebBookViewModel.TotalCount = response.TotalCount;
                companyDigibiebBookViewModel.TotalAnnualPackageBook = response.TotalAnnualPackageBook;
                companyDigibiebBookViewModel.TotalAllInBook = response.TotalAllInBook;
                companyDigibiebBookViewModel.TotalCollectionAccessBook = response.TotalCollectionAccessBook;
                companyDigibiebBookViewModel.TotalSourceCount = response.TotalSourceCount;
            }
            return Json(companyDigibiebBookViewModel, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Exports the purchased books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns books items in format of excel.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public FileResult Export(LibraryBooklistRequest request)
        {
            if (request == null) return null;
            var effectiveCompanyId = GetCompanyId(request.CompanyId);
            request.CompanyId = effectiveCompanyId;
            request.AdminUserId = SessionManager.UserId ?? 0;
            var requestData = Mapper.Map<LibraryBooklistRequest, DigibiebBookListRequest>(request);
            requestData.IsLiAdmin = IsLiAdmin;
            requestData.IsSearchTriggered = requestData.IsLiAdmin && requestData.NavigationRequest.HasItem() && requestData.NavigationRequest.Any(x => string.Equals(x.Type, DigibiebShopFilterType.Search, StringComparison.OrdinalIgnoreCase)) && !requestData.NavigationRequest.Any(x => string.Equals(x.Type, DigibiebShopFilterType.Company, StringComparison.OrdinalIgnoreCase));
            FileResult fileResult = File(DigibiebManagementServiceProxy.Export(requestData), Infrastructure.Results.ContentResult.GetContentType("EXCEL2007"), string.Format(CultureInfo.InvariantCulture, "{0}{1}", InternalContentController.GetTextWithoutSpecialCharacter(TextResources.AdminDigibiebExportReportName), ".xlsx"));
            return fileResult;
        }

        /// <summary>
        /// Removes the access codes.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult RemoveAccessCodes(LibraryAccessCodeRemoveRequest request)
        {
            var responseViewModel = new DigibiebBooklistViewModel();
            if (request == null) return Json(responseViewModel, ContentType.ApplicationJson, Encoding.UTF8);
            var removeDigibiebAccessCodeRequest = Mapper.Map<LibraryAccessCodeRemoveRequest, RemoveDigibiebAccessCodeRequest>(request);
            var effectiveCompanyId = GetCompanyId(request.CompanyId);
            removeDigibiebAccessCodeRequest.CompanyId = effectiveCompanyId;
            if (removeDigibiebAccessCodeRequest.AccessCodes.HasItem())
            {
                foreach (var item in removeDigibiebAccessCodeRequest.AccessCodes)
                {
                    item.CompanyId = removeDigibiebAccessCodeRequest.CompanyId;
                }
            }
            if (removeDigibiebAccessCodeRequest.BookPurchase.HasItem())
            {
                foreach (var item in removeDigibiebAccessCodeRequest.BookPurchase)
                {
                    item.CompanyId = removeDigibiebAccessCodeRequest.CompanyId;
                    item.AddedFrom = DigibiebAddedFromType.Overview;
                    item.AddedBy = removeDigibiebAccessCodeRequest.AdminUserId;
                    item.Remarks = DigibiebAccessCodeActionType.Remove;
                }
            }
            removeDigibiebAccessCodeRequest.AdminUserId = SessionManager.UserId ?? 0;
            var status = DigibiebManagementServiceProxy.RemoveAccessCodes(removeDigibiebAccessCodeRequest);
            if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                responseViewModel.Status = status;
                responseViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.AdminAccessRightRemovalMessage };
            }
            else if (string.Equals(status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return Json(responseViewModel, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the release book user lock.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadReleaseBookUserLock(int? sourceId, int? companyId)
        {
            if (!IsLiAdmin)
            {
                companyId = SessionManager.CompanyId ?? 0;
            }
            if (sourceId.HasValue && companyId.HasValue)
            {
                var users = DigibiebManagementServiceProxy.GetUsersOfLockedBook(sourceId, companyId.Value);
                var releaseBookUserLockViewModel = new ReleaseBookUserLockViewModel
                {
                    AppUsers = users,
                    SourceId = sourceId,
                    CompanyId = companyId.Value
                };
                return PartialView(PartialViewPath.ReleaseBookUserLock, releaseBookUserLockViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Releases the book lock.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReleaseBookLock(ICollection<int> userIds, int? sourceId, int? companyId)
        {
            if (!IsLiAdmin)
            {
                companyId = SessionManager.CompanyId ?? 0;
            }
            if (userIds.HasItem() && sourceId.HasValue && companyId > 0)
            {
                var releaseBookUserLock = new ReleaseBookUserLock
                {
                    SourceId = sourceId,
                    CompanyId = companyId.Value
                };
                releaseBookUserLock.UserIds.AddRange(userIds);
                DigibiebManagementServiceProxy.ReleaseLock(releaseBookUserLock);
                return Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Book shopping page.
        /// </summary>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.DigibiebShopAdministrator, UserRole.PublisherShopAdministrator }, AllowAllUsersAccessToLibraryShop = true)]
        public ActionResult Order(Models.DigibiebBookshopRequest request)
        {
            var digibiebBookshopViewModel = new DigibiebBookshopViewModel();
            digibiebBookshopViewModel.SortOptions.AddRange(SortOptions);
            if (request != null)
            {
                digibiebBookshopViewModel.NavigationFilter.AddRange(request.NavigationFilters);
                digibiebBookshopViewModel.SearchText = CommonFunction.RemoveUnsafeCharacters(request.SearchText);
                digibiebBookshopViewModel.IsbnIssn = request.IsbnIssn;
                digibiebBookshopViewModel.ViewId = request.ViewId;
                digibiebBookshopViewModel.AlertId = request.AlertId;
                digibiebBookshopViewModel.ExecutionMode = request.ExecutionMode;
                digibiebBookshopViewModel.Sort = request.Sort;
            }
            return View(digibiebBookshopViewModel);
        }

        /// <summary>
        /// Gets the buyable books for shopping.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.DigibiebShopAdministrator, UserRole.PublisherShopAdministrator }, AllowAllUsersAccessToLibraryShop = true)]
        public JsonResult GetBuyableBooks(Models.DigibiebBookshopRequest request)
        {
            var digibiebBookshopViewModel = new DigibiebBookshopViewModel();
            if (request == null) return Json(digibiebBookshopViewModel, ContentType.ApplicationJson, Encoding.UTF8);
            DigibiebBookshopRequest libraryBookRequest = new DigibiebBookshopRequest { CompanyId = SessionManager.CompanyId ?? 0, IsbnIssn = request.IsbnIssn, StartOffset = request.StartOffset, SearchText = request.SearchText, Sort = request.Sort, UserId = SessionManager.UserId ?? 0 };
            if (request.NavigationFilters.HasItem())
            {
                libraryBookRequest.NavigationFilters.AddRange(request.NavigationFilters);
            }
            libraryBookRequest.CompanyId = SessionManager.CompanyId ?? 0;
            DigibiebBookshopResponse response;
#pragma warning disable IDE0045 // Convert to conditional expression
            if (!string.IsNullOrWhiteSpace(request.ViewId))
            {
                response = ExecuteReplay(request);
            }
            else
            {
                response = request.AlertId > 0 && !string.IsNullOrWhiteSpace(request.ExecutionMode)
                    ? ExecuteAlert(request)
                    : DigibiebManagementServiceProxy.GetBuyableBooks(libraryBookRequest);
            }
#pragma warning restore IDE0045 // Convert to conditional expression
            if (response != null)
            {
                digibiebBookshopViewModel.CompanyName = response.CompanyName;
                if (response.Books.HasItem())
                {
                    digibiebBookshopViewModel.Books.AddRange(response.Books);
                }
                if (response.NavigationGroup.HasItem())
                {
                    digibiebBookshopViewModel.NavigationGroup.AddRange(response.NavigationGroup);
                }
                if (response.SubSites.HasItem())
                {
                    digibiebBookshopViewModel.SubSites.AddRange(response.SubSites);
                }
                if (response.LibraryCredits.HasItem())
                {
                    var libraryCreditViewModels = new List<ViewModel.Digibieb.LibraryCreditViewModel>();
                    foreach (var libraryCredit in response.LibraryCredits)
                    {
                        var libraryCreditViewModel = new ViewModel.Digibieb.LibraryCreditViewModel
                        {
                            Publisher = libraryCredit.Publisher,
                            Amount = CultureManager.FormatNumber(libraryCredit.Amount)
                        };
                        libraryCreditViewModels.Add(libraryCreditViewModel);
                    }
                    digibiebBookshopViewModel.LibraryCredits.AddRange(libraryCreditViewModels);
                }
                if (!string.IsNullOrWhiteSpace(request.Sort))
                {
                    digibiebBookshopViewModel.Sort = request.Sort;
                }
                digibiebBookshopViewModel.TotalCount = response.TotalCount;
                digibiebBookshopViewModel.AlertDetail = response.AlertDetail;
            }
            return Json(digibiebBookshopViewModel, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Saves digibieb access codes.
        /// </summary>
        /// <param name="saveRequestViewModel">The save request view model.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        [HttpPost]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.DigibiebShopAdministrator, UserRole.PublisherShopAdministrator }, AllowAllUsersAccessToLibraryShop = true)]
        public ActionResult Extend(LibraryAccessRightRequestViewModel saveRequestViewModel)
        {
            var responseViewModel = new DigibiebBookshopViewModel();
            if (saveRequestViewModel == null) return Json(responseViewModel, ContentType.ApplicationJson, Encoding.UTF8);
            var status = AddToCompany(saveRequestViewModel);
            if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                responseViewModel.Status = status;
                responseViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.AdminDigibiebSaveOrderMessage };
            }
            else if (string.Equals(status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else if (string.Equals(status, ResponseStatus.InvalidLicense, StringComparison.OrdinalIgnoreCase))
            {
                responseViewModel.Status = status;
            }
            return Json(responseViewModel, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the book transaction history.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadBookTransactionHistory(int? sourceId, int? companyId)
        {
            if (sourceId.HasValue && companyId.HasValue)
            {
                var bookTransactionsHistoryViewModel = new LibraryBookTransactionHistoryRequest
                {
                    SourceId = sourceId,
                    CompanyId = companyId.Value
                };
                return PartialView(PartialViewPath.BookTransactionHistory, bookTransactionsHistoryViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Get the book transaction history.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="startOffset">The start off set.</param>
        /// <returns>
        /// Returns list of book transaction history.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetBookTransactionHistory(int? sourceId, int? companyId, int startOffset)
        {
            var pageSize = ConfigurationParameter.AdministratorPageSize;
            if (!IsLiAdmin)
            {
                companyId = SessionManager.CompanyId ?? 0;
            }
            if (sourceId.HasValue && companyId.HasValue)
            {
                var transactionHistory = DigibiebManagementServiceProxy.GetBookTransactionHistory(sourceId, companyId.Value, startOffset, pageSize);
                var bookTransactionsHistoryViewModel = new DigibiebBookTransactionHistoryViewModel
                {
                    SourceId = sourceId,
                    CompanyId = companyId.Value,
                    TotalCount = transactionHistory.TotalCount,
                    Source = transactionHistory.Source
                };
                bookTransactionsHistoryViewModel.TransactionsHistories.AddRange(Mapper.Map<ICollection<DigibiebBookTransactionHistory>, ICollection<TransactionHistoryViewModel>>(transactionHistory.TransactionHistories));
                return Json(bookTransactionsHistoryViewModel, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Publishers the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns response status</returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.PublisherShopAdministrator })]
        public ActionResult LoadPublisher(Models.Library.DigibiebPublisherBooksProviderRequest request)
        {
            var digibiebBookshopViewModel = new DigibiebPublisherBooksProviderViewModel();
            if (request == null) return View(digibiebBookshopViewModel);
            if (!(SessionManager.IsPublisherLogOn.HasValue && SessionManager.IsPublisherLogOn.Value))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.AdminDetailUnauthorizedAccess);
            }
            digibiebBookshopViewModel.NavigationFilter.AddRange(request.NavigationFilters);
            digibiebBookshopViewModel.SearchText = CommonFunction.RemoveUnsafeCharacters(request.SearchText);
            return View(digibiebBookshopViewModel);
        }

        /// <summary>
        /// Uploads the book.
        /// </summary>
        /// <param name="status">The status.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.PublisherShopAdministrator })]
        public ActionResult UploadBook(string status)
        {
            if (!(SessionManager.IsPublisherLogOn.HasValue && SessionManager.IsPublisherLogOn.Value))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.AdminDetailUnauthorizedAccess);
            }
            var libraryBookUploadModel = new LibraryBookUploadViewModel();
            SetDefaultValuesOfLibraryBookUploadViewModel(libraryBookUploadModel);
            if (libraryBookUploadModel.FrontEndActionMessageViewModel == null && string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                libraryBookUploadModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.LibraryBookSuccessfullyUploadedMessage };
            }
            return View(libraryBookUploadModel);
        }

        /// <summary>
        /// Uploads the book.
        /// </summary>
        /// <param name="libraryBookUploadModel">The library book upload model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.PublisherShopAdministrator })]
        public ActionResult UploadBook(LibraryBookUploadViewModel libraryBookUploadModel)
        {
            if (!(SessionManager.IsPublisherLogOn.HasValue && SessionManager.IsPublisherLogOn.Value))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.AdminDetailUnauthorizedAccess);
            }
            if (libraryBookUploadModel != null && ModelState.IsValid)
            {
                var validationMessage = ValidateUploadBookRequest(libraryBookUploadModel);
                if (string.IsNullOrWhiteSpace(validationMessage))
                {
                    var libraryBookUploadRequest = GetLibraryBookUploadRequest(libraryBookUploadModel);
                    var libraryBookId = LibraryBookManagementServiceProxy.Save(libraryBookUploadRequest);
                    if (libraryBookId > 0)
                    {
                        var readyToUploadLibraryFiles = SaveFilesToTemporaryDirectory(libraryBookUploadModel, libraryBookUploadRequest);
                        if (readyToUploadLibraryFiles.HasItem())
                        {
                            try
                            {
                                var isUploaded = UploadLibraryBookFiles(readyToUploadLibraryFiles, libraryBookUploadModel.Isbn);
                                if (isUploaded)
                                {
                                    LibraryBookManagementServiceProxy.UpdateBookUploadStatus(libraryBookId);
                                    return ActionMessage(null, MessageType.Success, null);
                                }
                            }
                            finally
                            {
                                DeleteContentFiles();
                            }
                        }
                    }
                }
                else
                {
                    return ActionMessage(libraryBookUploadModel, MessageType.Error, validationMessage);
                }
            }
            SetDefaultValuesOfLibraryBookUploadViewModel(libraryBookUploadModel);
            ActionResult result = View(libraryBookUploadModel);
            return result;
        }

        /// <summary>
        /// Gets books and navigation details.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.PublisherShopAdministrator })]
        public ActionResult GetPublisherBooks(Models.Library.DigibiebPublisherBooksProviderRequest request)
        {
            var digibiebBookshopViewModel = new DigibiebPublisherBooksProviderViewModel();
            if (request == null) return Json(digibiebBookshopViewModel, ContentType.ApplicationJson, Encoding.UTF8);
            var serviceRequest = new DigibiebPublisherBooksProviderRequest
            {
                PageNumber = request.PageNumber,
                CompanyAdminId = SessionManager.UserId ?? 0,
                SearchText = request.SearchText,
                CompanyId = request.CompanyId,
                IsCompanySelected = request.NavigationFilters.HasItem() && request.NavigationFilters.Any(x => string.Equals(x.Type, DigibiebShopFilterType.Company, StringComparison.OrdinalIgnoreCase)),
                IsSearchTriggered = request.NavigationFilters.HasItem() && request.NavigationFilters.Any(x => string.Equals(x.Type, DigibiebShopFilterType.Search, StringComparison.OrdinalIgnoreCase)) && !request.NavigationFilters.Any(x => string.Equals(x.Type, DigibiebShopFilterType.Company, StringComparison.OrdinalIgnoreCase))
            };
            serviceRequest.NavigationFilters.Clear();
            serviceRequest.NavigationFilters.AddRange(request.NavigationFilters);
            var response = DigibiebManagementServiceProxy.GetPublisherBooks(serviceRequest);
            if (response == null) return Json(digibiebBookshopViewModel, ContentType.ApplicationJson, Encoding.UTF8);
            digibiebBookshopViewModel.CompanyName = response.CompanyName;
            if (response.Books.HasItem())
            {
                digibiebBookshopViewModel.Books.AddRange(response.Books);
                digibiebBookshopViewModel.TotalAllInBook = response.TotalAllInBook;
                digibiebBookshopViewModel.TotalCollectionAccessBook = response.TotalCollectionAccessBook;
                digibiebBookshopViewModel.TotalBuyableBook = response.TotalBuyableBook;
                digibiebBookshopViewModel.TotalNonBuyableBook = response.TotalNonBuyableBook;
                digibiebBookshopViewModel.TotalAnnualPackageBook = response.TotalAnnualPackageBook;
            }
            if (response.NavigationGroups.HasItem())
            {
                digibiebBookshopViewModel.NavigationGroups.AddRange(response.NavigationGroups);
            }
            digibiebBookshopViewModel.TotalCount = response.TotalCount;
            digibiebBookshopViewModel.IsCompanySelected = serviceRequest.IsCompanySelected;
            digibiebBookshopViewModel.IsSearchTriggered = serviceRequest.IsSearchTriggered;
            digibiebBookshopViewModel.TotalSourceCount = response.TotalSourceCount;
            return Json(digibiebBookshopViewModel, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the book transaction history.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadBookTransactionHistoryForPublisher(LibraryBookTransactionHistoryRequest request)
        {
            if (request != null)
            {
                var bookTransactionsHistoryViewModel = new LibraryBookTransactionHistoryRequest
                {
                    SourceId = request.SourceId
                };
                bookTransactionsHistoryViewModel.NavigationFilters.AddRange(request.NavigationFilters);
                return PartialView(PartialViewPath.BookTransactionHistory, bookTransactionsHistoryViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Get the book transaction history for publisher.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns list of book transaction history for publisher.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetBookTransactionHistoryForPublisher(LibraryBookTransactionHistoryRequest request)
        {
            if (request != null)
            {
                var serviceRequest = new BookTransactionHistoryRequest()
                {
                    PageNumber = request.PageNumber
                };
                serviceRequest.NavigationFilters.Clear();
                serviceRequest.NavigationFilters.AddRange(request.NavigationFilters);
                var transactionsHistory = DigibiebManagementServiceProxy.GetBookTransactionHistoryForPublisher(serviceRequest);
                var bookTransactionsHistoryViewModel = new DigibiebBookTransactionHistoryViewModel
                {
                    SourceId = request.SourceId,
                    TotalCount = transactionsHistory.TotalCount,
                    Source = transactionsHistory.Source
                };
                bookTransactionsHistoryViewModel.TransactionsHistories.AddRange(Mapper.Map<ICollection<DigibiebBookTransactionHistory>, ICollection<TransactionHistoryViewModel>>(transactionsHistory.TransactionHistories));
                return Json(bookTransactionsHistoryViewModel, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Exports the publisher books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns File result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.PublisherShopAdministrator })]
        public FileResult ExportPublisherBooks(Models.Library.DigibiebPublisherBooksProviderRequest request)
        {
            if (request == null) return null;
            var serviceRequest = new DigibiebPublisherBooksProviderRequest
            {
                CompanyAdminId = SessionManager.UserId ?? 0,
                SearchText = request.SearchText,
                CompanyId = request.CompanyId,
                IsCompanySelected = request.NavigationFilters.HasItem() && request.NavigationFilters.Any(x => string.Equals(x.Type, DigibiebShopFilterType.Company, StringComparison.OrdinalIgnoreCase)),
                IsSearchTriggered = request.NavigationFilters.HasItem() && request.NavigationFilters.Any(x => string.Equals(x.Type, DigibiebShopFilterType.Search, StringComparison.OrdinalIgnoreCase)) && !request.NavigationFilters.Any(x => string.Equals(x.Type, DigibiebShopFilterType.Company, StringComparison.OrdinalIgnoreCase))
            };
            serviceRequest.NavigationFilters.Clear();
            serviceRequest.NavigationFilters.AddRange(request.NavigationFilters);
            FileResult fileResult = File(DigibiebManagementServiceProxy.ExportPublisherBooks(serviceRequest), Infrastructure.Results.ContentResult.GetContentType("EXCEL2007"), string.Format(CultureInfo.InvariantCulture, "{0}{1}", InternalContentController.GetTextWithoutSpecialCharacter(TextResources.AdminDigibiebExportReportName), ".xlsx"));
            return fileResult;
        }

        /// <summary>
        /// Load the extend license popup window.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadExtendLicense(Models.DigibiebBookshopRequest request)
        {
            if (request != null && !string.IsNullOrWhiteSpace(request.IsbnIssn))
            {
                var extendLicenseViewModel = new ExtendLicenseViewModel
                {
                    Isbn = request.IsbnIssn
                };
                return PartialView(PartialViewPath.ExtendLicense, extendLicenseViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Get the book info, which will display on license extend window.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Book information.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetBook(string isbn, int? companyId)
        {
            if (!IsLiAdmin)
            {
                companyId = SessionManager.CompanyId ?? 0;
            }
            if (!string.IsNullOrWhiteSpace(isbn) && companyId.HasValue)
            {
                var bookResponse = DigibiebManagementServiceProxy.GetBook(isbn, companyId.Value, SessionManager.UserId ?? 0);
                var extendLicenseViewModel = new ExtendLicenseViewModel();
                if (string.Equals(bookResponse.Status, LibraryBookResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                {
                    extendLicenseViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.ExtendLicenseAccessDeniedMessage };
                }
                else if (bookResponse.Books.HasItem() && string.Equals(bookResponse.Status, LibraryBookResponseStatus.PublisherEmailNotAvailable, StringComparison.OrdinalIgnoreCase))
                {
                    extendLicenseViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.ExtendLicensePublisherMailMessage };
                }
                else if (bookResponse.Books.HasItem() && string.Equals(bookResponse.Status, LibraryBookResponseStatus.AccessCodeNotAvailable, StringComparison.OrdinalIgnoreCase))
                {
                    extendLicenseViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.ExtendLicenseAccessCodeNotAvailableMessage };
                }
                else
                {
                    extendLicenseViewModel.Book = new DigibiebBook
                    {
                        AccessCodeId = bookResponse.Books.ElementAt(0).AccessCodeId,
                        Author = bookResponse.Books.ElementAt(0).Author,
                        BookPrice = bookResponse.Books.ElementAt(0).BookPrice,
                        License = bookResponse.Books.ElementAt(0).License,
                        Source = bookResponse.Books.ElementAt(0).Source,
                        Summary = bookResponse.Books.ElementAt(0).Summary,
                        Title = bookResponse.Books.ElementAt(0).Title,
                        Publisher = bookResponse.Books.ElementAt(0).Publisher,
                        Isbn = isbn,
                        Price = bookResponse.Books.ElementAt(0).Price,
                        IsPublisherCompanyExist = bookResponse.Books.ElementAt(0).IsPublisherCompanyExist,
                        BookId = bookResponse.Books.ElementAt(0).BookId,
                        SourceId = bookResponse.Books.ElementAt(0).SourceId
                    };
                    extendLicenseViewModel.Book.SubSites.AddRange(bookResponse.Books.ElementAt(0).SubSites);
                }
                return Json(extendLicenseViewModel, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Load the edit price popup window.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.PublisherShopAdministrator })]
        public ActionResult LoadEditPrice(Models.LibraryBookEditPriceRequest request)
        {
            if (request != null && !string.IsNullOrWhiteSpace(request.DocumentId))
            {
                var libraryBookEditPriceViewModel = new LibraryBookEditPriceViewModel
                {
                    DocumentId = request.DocumentId,
                    Price = CultureHelper.FormatNumber(CultureCode.EnglishUnitedStates, request.Price),
                    BookTitle = request.BookTitle
                };
                libraryBookEditPriceViewModel.PublishingStatusOptions.Clear();
                libraryBookEditPriceViewModel.PublishingStatusOptions.AddRange(PublisherStatusOptions.Skip(1).ToList());
                return PartialView(PartialViewPath.EditLibraryBookPrice, libraryBookEditPriceViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Updates the library book price.
        /// </summary>
        /// <param name="libraryBookEditPriceViewModel">The library book edit price view model.</param>
        /// <returns>Returns Action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.PublisherShopAdministrator })]
        public ActionResult UpdateLibraryBookPrice(LibraryBookEditPriceViewModel libraryBookEditPriceViewModel)
        {
            ActionResult savePriceActionResult;
            if (libraryBookEditPriceViewModel != null && !string.IsNullOrWhiteSpace(libraryBookEditPriceViewModel.DocumentId))
            {
                if (ModelState.IsValid)
                {
                    var price = !string.IsNullOrWhiteSpace(libraryBookEditPriceViewModel.Price) && decimal.TryParse(libraryBookEditPriceViewModel.Price, out decimal parsedPrice) ? parsedPrice : 0;
                    if (!string.Equals(LibraryBookPublishingStatus.Saleable, libraryBookEditPriceViewModel.PublishingStatus, StringComparison.OrdinalIgnoreCase) && !string.Equals(LibraryBookPublishingStatus.NonSaleable, libraryBookEditPriceViewModel.PublishingStatus, StringComparison.OrdinalIgnoreCase))
                    {
                        libraryBookEditPriceViewModel.PublishingStatus = LibraryBookPublishingStatus.Saleable;
                    }
                    if (price > 0)
                    {
                        var libraryBookPriceRequestData = new LibraryBookPriceRequest
                        {
                            DocumentId = libraryBookEditPriceViewModel.DocumentId,
                            CompanyId = SessionManager.CompanyId ?? 0,
                            Price = price,
                            UserId = SessionManager.UserId ?? 0,
                            PublishingStatus = libraryBookEditPriceViewModel.PublishingStatus
                        };
                        var response = LibraryBookManagementServiceProxy.UpdateLibraryBookPrice(libraryBookPriceRequestData);
                        var libraryBookEditPriceFrontEndViewModel = new LibraryBookEditPriceViewModel();
                        if (string.Equals(response, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                        {
                            libraryBookEditPriceFrontEndViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.LibraryBookEditSuccessMessage };
                            savePriceActionResult = Json(LightBoxResult.GetResult(true, false, false, libraryBookEditPriceFrontEndViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                        }
                        else
                        {
                            libraryBookEditPriceFrontEndViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.LibraryBookEditFailureMessage };
                            savePriceActionResult = Json(LightBoxResult.GetResult(false, false, false, libraryBookEditPriceFrontEndViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                        }
                    }
                    else
                    {
                        libraryBookEditPriceViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.LibraryBookFillValidBookPrice };
                        savePriceActionResult = Json(LightBoxResult.GetResult(false, false, false, libraryBookEditPriceViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                    }
                }
                else
                {
                    libraryBookEditPriceViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.LibraryBookFillValidBookPrice };
                    savePriceActionResult = Json(LightBoxResult.GetResult(false, false, false, libraryBookEditPriceViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            else
            {
                savePriceActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return savePriceActionResult;
        }

        /// <summary>
        /// Gets the purchased books items for library shop admin.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetLibraryShopFilterCount(LibraryBooklistRequest request)
        {
            var companyDigibiebBookViewModel = new DigibiebBooklistViewModel();
            if (request != null)
            {
                request.CompanyId = GetCompanyId(request.CompanyId);
                var requestData = Mapper.Map<LibraryBooklistRequest, DigibiebBookListRequest>(request);
                var response = DigibiebManagementServiceProxy.GetLibraryShopFilterCount(requestData);
                if (response != null)
                {
                    companyDigibiebBookViewModel.TotalBuyableBook = response.TotalBuyableBook;
                    companyDigibiebBookViewModel.TotalNonBuyableBook = response.TotalNonBuyableBook;
                    companyDigibiebBookViewModel.TotalAnnualPackageBook = response.TotalAnnualPackageBook;
                    companyDigibiebBookViewModel.TotalAllInBook = response.TotalAllInBook;
                    companyDigibiebBookViewModel.TotalCollectionAccessBook = response.TotalCollectionAccessBook;
                }
            }
            return Json(companyDigibiebBookViewModel, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the billing information.
        /// </summary>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpGet]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.DigibiebShopAdministrator })]
        public ActionResult EditBillingInformation()
        {
            var billingInformationViewModel = new BillingInformationViewModel();
            var response = CompanyManagementService.GetBillingInformation(SessionManager.CompanyId ?? 0);
            if (response != null)
            {
                billingInformationViewModel = Mapper.Map<BillingInformation, BillingInformationViewModel>(response);
            }
            return View("EditBillingInformation", billingInformationViewModel);
        }

        /// <summary>
        /// Saves the billing information.
        /// </summary>
        /// <param name="billingInformationViewModel">The billing information view model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.DigibiebShopAdministrator })]
        public ActionResult EditBillingInformation(BillingInformationViewModel billingInformationViewModel)
        {
            if (billingInformationViewModel != null)
            {
                var billingInformation = Mapper.Map<BillingInformationViewModel, BillingInformation>(billingInformationViewModel);
                billingInformation.CompanyId = SessionManager.CompanyId ?? 0;
                billingInformation.UserId = SessionManager.UserId ?? 0;
                var status = CompanyManagementService.SaveBillingInformation(billingInformation);
                billingInformationViewModel.FrontEndActionMessageViewModel = string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
                    ? new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.BillingInformationSavedSuccessfullyMessage }
                    : new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.BillingInformationCompanyNotFoundMessage };
            }
            return View("EditBillingInformation", billingInformationViewModel);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Saves digibieb access code for company.
        /// </summary>
        /// <param name="saveRequestViewModel">The save request view model.</param>
        /// <returns>
        /// Returns save company access right response
        /// </returns>
        private string AddToCompany(LibraryAccessRightRequestViewModel saveRequestViewModel)
        {
            var requestData = new SaveCompanyAccessRightRequest { CompanyId = SessionManager.CompanyId ?? 0, CompanyAdminId = SessionManager.UserId ?? 0 };
            requestData.AccessCodeIds.AddRange(saveRequestViewModel.AccessCodeIds);
            requestData.BookAccess.AddRange(saveRequestViewModel.BookAccess);
            if (saveRequestViewModel.CompanyAccessCodes.HasItem())
            {
                foreach (var item in saveRequestViewModel.CompanyAccessCodes)
                {
                    var book = new CompanyAccessCode
                    {
                        CompanyId = SessionManager.CompanyId ?? 0,
                        Id = item.Id,
                        SubSiteId = item.SubSiteId,
                        HasAccessToAll = true,
                        PublisherName = item.PublisherName,
                        PublicationTitleName = item.PublicationTitleName
                    };
                    requestData.AccessCodes.Add(book);
                }
            }
            if (saveRequestViewModel.BookLicenses.HasItem())
            {
                foreach (var bookLicense in saveRequestViewModel.BookLicenses)
                {
                    var book = new BookLicense
                    {
                        CompanyId = SessionManager.CompanyId ?? 0,
                        License = bookLicense.License,
                        ExtendLicense = bookLicense.ExtendLicense,
                        SourceId = bookLicense.SourceId
                    };
                    requestData.BookLicenses.Add(book);
                }
            }
            requestData.EmailTemplateData = new LI.Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder };
            return DigibiebManagementServiceProxy.Extend(requestData);
        }

        /// <summary>
        /// Gets the company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns selected company id
        /// </returns>
        private static int GetCompanyId(int? companyId)
        {
            var selectedCompanyId = IsLiAdmin ? companyId ?? 0 : SessionManager.CompanyId ?? 0;
            return selectedCompanyId;
        }

        /// <summary>
        /// Sets the default values of library book upload view model.
        /// </summary>
        /// <param name="libraryBookUploadModel">The library book upload model.</param>
        private void SetDefaultValuesOfLibraryBookUploadViewModel(LibraryBookUploadViewModel libraryBookUploadModel)
        {
            libraryBookUploadModel.FrontEndActionMessageViewModel = null;
            libraryBookUploadModel.PublishingStatusOptions.Clear();
            libraryBookUploadModel.PublishingStatusOptions.AddRange(PublisherStatusOptions);
            SetLibraryBookUploadEssentialData(libraryBookUploadModel);
            ValidateKnowhowConfiguration(libraryBookUploadModel);
        }

        /// <summary>
        /// Gets the publisher status options.
        /// </summary>
        /// <value>
        /// The publisher status options.
        /// </value>
        private static List<SelectListItem> PublisherStatusOptions => new List<SelectListItem>
        {
            new SelectListItem
            {
                Text = TextResources.DropDownSelectText,
                Value = string.Empty,
                Selected = true
            },
            new SelectListItem
            {
                Text = TextResources.LibraryBookPublishingStatusSaleable,
                Value = LibraryBookPublishingStatus.Saleable
            },
            new SelectListItem
            {
                Text = TextResources.LibraryBookPublishingStatusNotSaleable,
                Value = LibraryBookPublishingStatus.NonSaleable
            }
        };

        /// <summary>
        /// Sets the library book upload essential data.
        /// </summary>
        /// <param name="libraryBookUploadModel">The library book upload model.</param>
        private void SetLibraryBookUploadEssentialData(LibraryBookUploadViewModel libraryBookUploadModel)
        {
            var libraryBookUploadEssentialData = LibraryBookManagementServiceProxy.GetLibraryBookUploadEssentialData(SessionManager.UserId ?? 0);
            if (libraryBookUploadEssentialData != null)
            {
                libraryBookUploadModel.PublisherName = libraryBookUploadEssentialData.PublisherName;
                libraryBookUploadModel.LawAreaOptions.Clear();
                libraryBookUploadModel.LawAreaOptions.Add(new SelectListItem { Text = TextResources.DropDownSelectText, Value = string.Empty, Selected = true });
                if (libraryBookUploadEssentialData.LawAreas.HasItem())
                {
                    libraryBookUploadModel.LawAreaOptions.AddRange(libraryBookUploadEssentialData.LawAreas.Select(x => new SelectListItem { Text = x, Value = x }).ToList());
                }

                libraryBookUploadModel.LibraryCollectionNames.Clear();
                if (libraryBookUploadEssentialData.LibraryCollectionNames.HasItem())
                {
                    libraryBookUploadModel.LibraryCollectionNames.Add(new SelectListItem { Text = TextResources.DropDownSelectText, Value = string.Empty, Selected = true });
                    libraryBookUploadModel.LibraryCollectionNames.AddRange(libraryBookUploadEssentialData.LibraryCollectionNames.Select(x => new SelectListItem { Text = x, Value = x }).ToList());
                }
            }
        }

        /// <summary>
        /// Gets the library book upload request.
        /// </summary>
        /// <param name="libraryBookUploadModel">The library book upload model.</param>
        /// <returns>
        /// Returns Library book upload request
        /// </returns>
        private LibraryBookUploadRequest GetLibraryBookUploadRequest(LibraryBookUploadViewModel libraryBookUploadModel)
        {
            var request = Mapper.Map<LibraryBookUploadViewModel, LibraryBookUploadRequest>(libraryBookUploadModel);
            request.PublisherName = LibraryBookManagementServiceProxy.GetPublisherName(SessionManager.CompanyId ?? 0);
            request.PublicationDate = DateTime.ParseExact(libraryBookUploadModel.PublicationDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            request.UploadedByUserId = SessionManager.UserId ?? 0;
            request.PublisherCompanyId = SessionManager.CompanyId ?? 0;
            request.Uuid = Guid.NewGuid().ToString();
            request.UploadedOnDateTime = DateTime.Now;
            var price = !string.IsNullOrWhiteSpace(libraryBookUploadModel.Price) && decimal.TryParse(libraryBookUploadModel.Price, out decimal parsedPrice) && parsedPrice > 0 ? parsedPrice : (decimal?)null;
            request.Price = price;
            return request;
        }

        /// <summary>
        /// Actions the message.
        /// </summary>
        /// <param name="request">The request.</param> 
        /// <param name="messageType">Type of the message.</param>
        /// <param name="message">The message.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        private ActionResult ActionMessage(LibraryBookUploadViewModel request, MessageType messageType, string message)
        {
            if (messageType == MessageType.Success)
            {
                return RedirectToRoute("Administrator_Default", new
                {
                    Controller = "Library",
                    action = "UploadBook",
                    status = ResponseStatus.Success
                });
            }
            SetDefaultValuesOfLibraryBookUploadViewModel(request);
            request.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = messageType, Message = message };
            return View("UploadBook", request);
        }

        /// <summary>
        /// Uploads the library book files.
        /// </summary>
        /// <param name="files">The files.</param>
        /// <param name="directoryName">Name of the directory.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        private bool UploadLibraryBookFiles(ICollection<LibraryBookFile> files, string directoryName)
        {
            var isSuccess = false;
            if (!string.IsNullOrWhiteSpace(directoryName))
            {
                var knowhowCustomerIntegration = LibraryBookManagementServiceProxy.GetKnowhowCustomerIntegration(SessionManager.CompanyId ?? 0);
                if (IsValidKnowhowConfiguration(knowhowCustomerIntegration))
                {
                    WebDavRequestHandler.UserName = knowhowCustomerIntegration.AccountName;
                    WebDavRequestHandler.Password = knowhowCustomerIntegration.AccountPassword;
                    WebDavRequestHandler.RemotePath = knowhowCustomerIntegration.RemotePath;
                    Task.Run(async () => { isSuccess = await WebDavRequestHandler.PutFiles(directoryName, files); }).Wait();
                }
            }
            return isSuccess;
        }

        /// <summary>
        /// Saves the files to temporary directory.
        /// </summary>
        /// <param name="libraryBookUploadViewModel">The library book upload view model.</param>
        /// <param name="libraryBookUploadRequest">The library book upload request.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        private ICollection<LibraryBookFile> SaveFilesToTemporaryDirectory(LibraryBookUploadViewModel libraryBookUploadViewModel, LibraryBookUploadRequest libraryBookUploadRequest)
        {
            var baseFolderPath = $"{GetTemporaryDirectoryPath()}{libraryBookUploadRequest.Isbn}";
            CreateDirectoryIfNotExists(baseFolderPath);
            var libraryFiles = new List<LibraryBookFile>
            {
                SaveFile(libraryBookUploadViewModel.CoverImage, baseFolderPath, libraryBookUploadRequest.Isbn),
                SaveFile(libraryBookUploadViewModel.Document, baseFolderPath, libraryBookUploadRequest.Isbn),
                LibraryBookContentXmlGenerator.Generate(libraryBookUploadRequest, baseFolderPath, libraryBookUploadRequest.Isbn)
            };
            return libraryFiles;
        }

        /// <summary>
        /// Saves the file.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <param name="baseFolderPath">The base folder path.</param>
        /// <param name="publisherFolderAndFileName">Name of the publisher folder and file.</param>

        private static LibraryBookFile SaveFile(HttpPostedFileBase file, string baseFolderPath, string publisherFolderAndFileName)
        {
            var attachedFileName = $"{publisherFolderAndFileName}{Path.GetExtension(file.FileName)}";
            var fileSavePath = string.Format(CultureInfo.InvariantCulture, @"{0}\{1}", baseFolderPath, Path.GetFileName(LI.Core.Text.IsoLatin1AccentFilter.RemoveAccents(attachedFileName)));
            file.SaveAs(fileSavePath);
            return new LibraryBookFile { FilePath = fileSavePath, ContentType = file.ContentType };
        }
        /// <summary>
        /// Validates the upload book request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string ValidateUploadBookRequest(LibraryBookUploadViewModel request)
        {
            var validationMessage = new StringBuilder();
            var supportedCoverImageFileExtension = new[] { FileExtension.Jpeg, FileExtension.Png, FileExtension.Jpg };
            if (request.CoverImage == null || request.CoverImage?.ContentLength <= 0 || !supportedCoverImageFileExtension.Contains(Path.GetExtension(request.CoverImage.FileName)))
            {
                validationMessage.AppendLine(TextResources.LibraryBookCoverImageFormatValidationMessage);
            }
            if (request.Document == null || request.Document.ContentLength <= 0 || !string.Equals(Path.GetExtension(request.Document.FileName), FileExtension.Pdf, StringComparison.OrdinalIgnoreCase))
            {
                validationMessage.AppendLine(TextResources.LibraryBookDocumentFormatValidationMessage);
            }
            if (string.IsNullOrWhiteSpace(request.PublicationDate) || (!string.IsNullOrWhiteSpace(request.PublicationDate) && !SearchValidations.ValidateDate(request.PublicationDate)))
            {
                validationMessage.AppendLine(TextResources.IncorrectDateErrorMessage);
            }
            if (!string.IsNullOrWhiteSpace(request.Price) && (!Regex.IsMatch(request.Price, NumericRegex.DecimalWithFiveDigitInIntegralPart, RegexOptions.None, TimeSpan.FromSeconds(60)) || !request.Price.IsValidForDecimal()))
            {
                validationMessage.AppendLine(TextResources.LibraryBookFillValidBookPrice);
            }
            if (request.Pages.HasValue && request.Pages.Value < 1)
            {
                validationMessage.AppendLine(TextResources.LibraryBookIncorrectBookPages);
            }
            RefineAndValidateLibraryBookAuthors(request, validationMessage);
            return validationMessage.ToString();
        }

        /// <summary>
        /// Refines and validate library book authors.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="validationMessage">The validation message.</param>
        private static void RefineAndValidateLibraryBookAuthors(LibraryBookUploadViewModel request, StringBuilder validationMessage)
        {
            if (request.Authors.HasItem())
            {
                var authorList = request.Authors.Select(author => author.Trim()).ToArray();
                if (authorList.HasItem())
                {
                    var duplicateAuthorCheckList = authorList.Select(author => author.ToLower(CultureInfo.CurrentCulture)).ToList();
                    if (duplicateAuthorCheckList.HasItem() && duplicateAuthorCheckList.Count != duplicateAuthorCheckList.Distinct().Count())
                    {
                        validationMessage.AppendLine(TextResources.LibraryBookRemoveDuplicateAuthorDetailsValidationMessage);
                    }
                    if (Array.Exists(authorList, x => x.Length > LibraryBook.AuthorName))
                    {
                        validationMessage.AppendLine(TextResources.MaximumLengthErrorMessage.Replace(ResourcePlaceholderKey.DisplayName, TextResources.LibraryBookAuthors)).Replace(ResourcePlaceholderKey.MaxChar, LibraryBook.AuthorName.ToString(CultureInfo.InvariantCulture));
                    }
                    request.Authors.Clear();
                    request.Authors.AddRange(authorList);
                }
            }
            else
            {
                validationMessage.AppendLine(TextResources.LibraryBookAuthorRequiredMessage);
            }
        }

        /// <summary>
        /// Gets the temporary directory path.
        /// </summary>
        /// <returns>
        /// Returns String
        /// </returns>
        private string GetTemporaryDirectoryPath()
        {
            var folderPath = string.Format(CultureInfo.InvariantCulture, @"{0}\{1}\", AppSettingManager.LibraryBookContentUploadPath.Trim().TrimEnd(Convert.ToChar("\\", CultureInfo.InvariantCulture)), SessionManager.UserId ?? 0);
            CreateDirectoryIfNotExists(folderPath);
            return folderPath;
        }

        /// <summary>
        /// Deletes the content files.
        /// </summary>
        private void DeleteContentFiles()
        {
            var folderPath = GetTemporaryDirectoryPath();
            if (DirectoryWrapper.Exists(folderPath))
            {
                foreach (var directories in DirectoryWrapper.GetDirectories(folderPath))
                {
                    foreach (var fileName in DirectoryWrapper.GetFiles(directories))
                    {
                        FileWrapper.Delete(fileName);
                    }
                    DirectoryWrapper.Delete(directories);
                }
                DirectoryWrapper.Delete(folderPath);
            }
        }

        /// <summary>
        /// Creates the directory if not exists.
        /// </summary>
        /// <param name="path">The path.</param>
        private void CreateDirectoryIfNotExists(string path)
        {
            if (!DirectoryWrapper.Exists(path))
            {
                DirectoryWrapper.CreateDirectory(path);
            }
        }

        /// <summary>
        /// Validates the knowhow configuration.
        /// </summary>
        /// <param name="libraryBookUploadModel">The library book upload model.</param>
        private void ValidateKnowhowConfiguration(LibraryBookUploadViewModel libraryBookUploadModel)
        {
            var knowhowCustomerIntegration = LibraryBookManagementServiceProxy.GetKnowhowCustomerIntegration(SessionManager.CompanyId ?? 0);
            libraryBookUploadModel.HasValidKnowhowConfiguration = false;
            if (!IsValidKnowhowConfiguration(knowhowCustomerIntegration))
            {
                libraryBookUploadModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.LibraryBookInvalidKnowhowWebDavConfiguration };
            }
            else
            {
                libraryBookUploadModel.HasValidKnowhowConfiguration = true;
            }
        }

        /// <summary>
        /// Determines whether it is valid knowhow configuration for the specified configuration data.
        /// </summary>
        /// <param name="configurationData">The configuration data.</param>
        /// <returns>
        ///  true means it is valid knowhow configuration otherwise not.
        /// </returns>
        private static bool IsValidKnowhowConfiguration(KnowhowCustomerIntegrationData configurationData)
        {
            return configurationData != null && !string.IsNullOrWhiteSpace(configurationData.RemotePath) && !string.IsNullOrWhiteSpace(configurationData.AccountName) && !string.IsNullOrWhiteSpace(configurationData.AccountPassword);
        }

        /// <summary>
        /// Executes the replay.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return digibieb bookshop response 
        /// </returns>
        private DigibiebBookshopResponse ExecuteReplay(Models.DigibiebBookshopRequest request)
        {
            var searchRequest = new SearchRequest
            {
                Sort = request.Sort,
                UserId = SessionManager.UserId ?? 0,
                AlertSearch = new AlertSearch
                {
                    ViewId = CommonFunction.RemoveUnsafeCharacters(request.ViewId),
                },
                StartOffset = request.StartOffset,
                SearchOption = new LI.Model.BusinessModel.SearchV2.SearchOption
                {
                    IncludeSearchTypeInUrl = true
                },
            };
            if (request.NavigationFilters.HasItem())
            {
                searchRequest.Filters.AddRange(request.NavigationFilters);
            }
            return LibraryAlertExecuteManagerServiceProxy.ReplayAlert(searchRequest);
        }

        /// <summary>
        /// Executes the alert.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns search response
        /// </returns>
        private DigibiebBookshopResponse ExecuteAlert(Models.DigibiebBookshopRequest request)
        {
            var searchRequest = new SearchRequest
            {
                Sort = request.Sort,
                UserId = SessionManager.UserId ?? 0,
                AlertSearch = new AlertSearch
                {
                    AlertId = request.AlertId,
                    Days = request.Days,
                    ExecutionMode = CommonFunction.RemoveUnsafeCharacters(request.ExecutionMode),
                },
                StartOffset = request.StartOffset,
                SearchOption = new LI.Model.BusinessModel.SearchV2.SearchOption
                {
                    IncludeSearchTypeInUrl = true
                },
            };
            if (request.NavigationFilters.HasItem())
            {
                searchRequest.Filters.AddRange(request.NavigationFilters);
            }
            return LibraryAlertExecuteManagerServiceProxy.ExecuteAlert(searchRequest);
        }

        #endregion
    }
}