using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.AcademicBookshop;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Logging;
using LI.ServiceProxy.User;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Model;
using LI.Web.ViewModel;
using LI.Web.ViewModel.AcademicBookshop;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Controllers.AcademicBookshop
{
    /// <summary>
    /// Order Controller Class
    /// </summary>
    [AcademicBookshopAuthorization]
    public class OrderController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The books provider service proxy
        /// </summary>
        private IBooksProviderServiceProxy _booksProviderServiceProxy;

        /// <summary>
        /// The shopping cart service proxy
        /// </summary>
        private IShoppingCartServiceProxy _shoppingCartServiceProxy;

        /// <summary>
        ///The user setting service proxy
        /// </summary>
        private IUserSettingServiceProxy _userSettingService;

        /// <summary>
        /// The logging service proxy
        /// </summary>
        private ILoggingServiceProxy _loggingServiceProxy;

        /// <summary>
        /// The website tour service proxy
        /// </summary>
        private IWebsiteTourServiceProxy _websiteTourServiceProxy;

        /// <summary>
        /// The bookshop order service proxy
        /// </summary>
        private IBookshopOrderServiceProxy _bookshopOrderServiceProxy;

        /// <summary>
        /// The user management service
        /// </summary>
        private IUserManagementServiceProxy _userManagementService;

        /// <summary>
        /// The web content service proxy
        /// </summary>
        private IWebContentServiceProxy _webContentServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the books provider service proxy.
        /// </summary>
        /// <value>
        /// The books provider service proxy.
        /// </value>
        public IBooksProviderServiceProxy BooksProviderServiceProxy
        {
            get => _booksProviderServiceProxy ?? (_booksProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBooksProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _booksProviderServiceProxy = value;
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
                return _userSettingService ?? (_userSettingService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserSettingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _userSettingService = value; }
        }

        /// <summary>
        /// Gets or sets the intershop service client service proxy.
        /// </summary>
        /// <value>
        /// The intershop service client service proxy.
        /// </value>
        public IShoppingCartServiceProxy ShoppingCartServiceProxy
        {
            get => _shoppingCartServiceProxy ?? (_shoppingCartServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IShoppingCartServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _shoppingCartServiceProxy = value;
        }

        /// <summary>
        /// Gets or sets the logging service.
        /// </summary>
        /// <value>
        /// The logging service.
        /// </value>
        public ILoggingServiceProxy LoggingServiceProxy
        {
            get { return _loggingServiceProxy ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILoggingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }); }
            set { _loggingServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the website tour service.
        /// </summary>
        /// <value>
        /// The website tour service.
        /// </value>
        public IWebsiteTourServiceProxy WebsiteTourService
        {
            get { return _websiteTourServiceProxy ?? (_websiteTourServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IWebsiteTourServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _websiteTourServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the bookshop order service proxy.
        /// </summary>
        /// <value>
        /// The bookshop order service proxy.
        /// </value>
        public IBookshopOrderServiceProxy BookshopOrderServiceProxy
        {
            get => _bookshopOrderServiceProxy ?? (_bookshopOrderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBookshopOrderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _bookshopOrderServiceProxy = value;
        }

        /// <summary>
        /// Gets or sets the user management service.
        /// </summary>
        /// <value>
        /// The user management service.
        /// </value>
        public IUserManagementServiceProxy UserManagementService
        {
            get
            {
                return _userManagementService ?? (_userManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _userManagementService = value; }
        }

        /// <summary>
        /// Gets or sets the web content service proxy.
        /// </summary>
        /// <value>
        /// The web content service proxy.
        /// </value>
        public IWebContentServiceProxy WebContentServiceProxy
        {
            get
            {
                return _webContentServiceProxy ?? (_webContentServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IWebContentServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _webContentServiceProxy = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Orders this instance.
        /// </summary>
        /// <returns>
        /// Returns order view.
        /// </returns>
        [HttpGet]
        public ActionResult Index(BookshopOrderRequest request)
        {
            var bookshopOrderViewModel = new BookshopOrderViewModel();

            bookshopOrderViewModel.SortOptions.AddRange(SortOptions);
            if (request != null)
            {
                bookshopOrderViewModel.NavigationFilter.AddRange(request.NavigationFilters);
                bookshopOrderViewModel.Sort = !string.IsNullOrWhiteSpace(request.Sort) ? request.Sort : BookshopSortOrder.SourceTitle;
                bookshopOrderViewModel.SearchText = request.SearchText;
            }
            SetTourSetting(bookshopOrderViewModel);
            LogBookshopUserVisitsEvent();
            ViewData.Add(GeneralViewDataKeyName.BookshopDiscountMessage, WebContentServiceProxy.GetWebContentByKey(ContentKey.BookshopDiscountMessage));
            return View(bookshopOrderViewModel);
        }

        /// <summary>
        /// Gets the academic books for shopping.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns book shop order view model.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetAcademicBooks(BookshopOrderRequest request)
        {
            var bookshopOrderViewModel = new BookshopOrderViewModel();
            if (request == null) return Json(bookshopOrderViewModel, ContentType.ApplicationJson, Encoding.UTF8);
            var libraryBookRequest = new BooksRequest { StartOffset = request.StartOffset, SearchText = request.SearchText, Sort = request.Sort, UserId = SessionManager.UserId ?? 0, CompanyId = SessionManager.CompanyId ?? 0, Action = request.Action };
            if (request.NavigationFilters.HasItem())
            {
                libraryBookRequest.NavigationFilters.AddRange(request.NavigationFilters);
            }
            var response = BooksProviderServiceProxy.GetAcademicBooks(libraryBookRequest);
            if (response != null)
            {
                if (response.Books.HasItem())
                {
                    bookshopOrderViewModel.Books.AddRange(response.Books);
                }
                if (response.Filters.HasItem())
                {
                    bookshopOrderViewModel.Filters.AddRange(response.Filters);
                }
                if (!string.IsNullOrWhiteSpace(request.Sort))
                {
                    bookshopOrderViewModel.Sort = request.Sort;
                }
                bookshopOrderViewModel.TotalCount = response.TotalCount;
            }
            return Json(bookshopOrderViewModel, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads Add to cart.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns add to cart view
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadAddToCart(BookshopOrderRequest request)
        {
            if (request != null && !string.IsNullOrWhiteSpace(request.SearchText))
            {
                var action = IsNonVerifiedEmailAddress();
                if (action != null)
                {
                    return action;
                }
                else
                {
                    var addToCartViewModel = new AddToCartViewModel
                    {
                        Isbn = request.SearchText
                    };
                    return PartialView(PartialViewPath.AddToCart, addToCartViewModel);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Adds to cart.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns add to cart view model.  
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult AddToCart(string isbn)
        {
            var addToCartViewModel = new AddToCartViewModel();
            if (!string.IsNullOrWhiteSpace(isbn))
            {
                var action = IsNonVerifiedEmailAddress();
                if (action != null)
                {
                    return action;
                }
                else
                {
                    var bookRequest = new ProductRequest { ProductId = isbn, UserId = SessionManager.UserId ?? 0 };
                    var response = ShoppingCartServiceProxy.AddProduct(bookRequest);
                    if (string.Equals(response, OperationStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        addToCartViewModel = GetAcademicBook(isbn);
                    }
                    if (addToCartViewModel != null)
                    {
                        addToCartViewModel.Status = response;
                        addToCartViewModel.FrontEndActionMessageViewModel = GetStatusMessage(response, bookRequest.ProductId);
                    }
                    return Json(addToCartViewModel, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Emails the verification.
        /// </summary>
        /// <param name="userEmailVerificationViewModel">The user email verification view model.</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EmailVerification(UserEmailVerificationViewModel userEmailVerificationViewModel)
        {
            if (ModelState.IsValid && userEmailVerificationViewModel != null)
            {
                var emailVerificationRequest = new EmailVerificationRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    Url = CommonFunction.EmailVerificationUrl(SessionManager.UserId ?? 0, userEmailVerificationViewModel.Email),
                    Email = userEmailVerificationViewModel.Email,
                };
                var status = UserSettingService.UpdateUserEmail(emailVerificationRequest);
                if (!string.IsNullOrWhiteSpace(status))
                {
                    var updateUserEmailStatus = string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) ? ResponseStatus.EmailVerificationMailSent : status;
                    if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        SessionManager.UserEmailAddress = userEmailVerificationViewModel.Email;
                    }
                    var viewModel = GetStatusMessage(updateUserEmailStatus, null);
                    if (viewModel != null)
                    {
                        userEmailVerificationViewModel.FrontEndActionMessageViewModel = viewModel;
                    }
                }
                return Json(userEmailVerificationViewModel, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Logs the book shop order usage event.
        /// </summary>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public EmptyResult LogBookshopOrderActionEvent(string action)
        {
            var logRequest = new AppUsageLogRequest
            {
                EventId = string.Equals(action, CommonConstants.ContinueShopping, StringComparison.OrdinalIgnoreCase) ? EventType.ContinueShopping : EventType.GoToCart,
                LanguageCode = UiCultureCode,
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0
            };
            LoggingServiceProxy.LogAppUsageEvent(logRequest);
            return null;
        }

        /// <summary>
        /// Loads Add to cart.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <param name="title">The title.</param>
        /// <returns>
        /// Returns add to cart view
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadFreeAccess(string isbn, string title)
        {
            if (!string.IsNullOrWhiteSpace(isbn))
            {
                var action = IsNonVerifiedEmailAddress();
                if (action != null)
                {
                    return action;
                }
                else
                {
                    var isTeacher = IsTeacher();
                    var addToCartViewModel = new AddToCartViewModel
                    {
                        Isbn = isbn,
                        IsTeacher = isTeacher
                    };
                    if (isTeacher)
                    {
                        if (!string.IsNullOrWhiteSpace(title))
                        {
                            addToCartViewModel.BookDetails = new Book { Title = title };
                        }
                        addToCartViewModel.ReasonList.AddRange(SetReasons());
                        addToCartViewModel.StudyYearList.AddRange(SetStudyYears());
                        addToCartViewModel.SemesterList.AddRange(SetSemesters());
                        addToCartViewModel.StartDate = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                    }
                    var response = BookshopOrderServiceProxy.GetOpenAccessStatus(SessionManager.UserId ?? 0, isbn);
                    if (!string.IsNullOrEmpty(response))
                    {
                        addToCartViewModel.Status = response;
                        addToCartViewModel.FrontEndActionMessageViewModel = GetStatusMessage(response, isbn);
                    }
                    return PartialView(PartialViewPath.OpenAccess, addToCartViewModel);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Adds to cart.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns add to cart view model.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult AddFreeAccess(string isbn)
        {
            var addToCartViewModel = new AddToCartViewModel();
            var isTeacher = IsTeacher();
            if (!string.IsNullOrWhiteSpace(isbn) && !isTeacher)
            {
                addToCartViewModel.Isbn = isbn;
                var action = IsNonVerifiedEmailAddress();
                if (action != null)
                {
                    return action;
                }
                else
                {
                    SaveFreeAccess(addToCartViewModel);
                    return Json(addToCartViewModel, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the bookshop book purchase questionnaire.
        /// </summary>
        /// <param name="addToCartViewModel">The add to cart view model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SaveBookshopBookPurchaseQuestionnaire(AddToCartViewModel addToCartViewModel)
        {
            ActionResult result;
            var isTeacher = IsTeacher();
            if (addToCartViewModel != null && isTeacher)
            {
                if (ModelState.IsValid)
                {
                    var action = IsNonVerifiedEmailAddress();
                    if (action != null)
                    {
                        result = action;
                    }
                    else
                    {
                        var message = ValidateBookPurchaseQuestionnaireRequest(addToCartViewModel);
                        if (string.IsNullOrWhiteSpace(message))
                        {
                            var bookshopPurchaseQuestionnaireRequest = GetBookshopBookPurchaseQuestionnaireRequest(addToCartViewModel);
                            var status = BookshopOrderServiceProxy.SaveBookshopBookPurchaseQuestionnaire(bookshopPurchaseQuestionnaireRequest);
                            if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                            {
                                SaveFreeAccess(addToCartViewModel);
                            }
                            else
                            {
                                addToCartViewModel.FrontEndActionMessageViewModel = GetStatusMessage(status, null);
                            }
                        }
                        else
                        {
                            addToCartViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = message };
                        }
                        result = Json(addToCartViewModel, ContentType.ApplicationJson, Encoding.UTF8);
                    }
                }
                else
                {
                    addToCartViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.SaveBookshopPurchaseQuestionnaireInvalidData };
                    result = Json(addToCartViewModel, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            else
            {
                result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return result;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the bookshop sort options.
        /// </summary>
        /// <value>
        /// The bookshop sort options.
        /// </value>
        public static Dictionary<string, string> SortOptions =>
            new Dictionary<string, string>
            {
                {BookshopSortOrder.SourceTitle, TextResources.BookshopSortingSourceTitle},
                {BookshopSortOrder.PublicationDateDesc, TextResources.BookshopSortingPublicationDate},
                {BookshopSortOrder.PublicationDateAsc, TextResources.BookshopSortingPublicationDateAsc}
            };

        /// <summary>
        /// Gets the academic book.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns add to cart view model.
        /// </returns>
        private AddToCartViewModel GetAcademicBook(string isbn)
        {
            var response = BooksProviderServiceProxy.GetAcademicBook(isbn);
            AddToCartViewModel addToCartViewModel = null;
            if (response != null)
            {
                addToCartViewModel = new AddToCartViewModel
                {
                    BookDetails =
                    {
                        Author = response.Author,
                        Title = response.Title,
                        Isbn = response.Isbn,
                        Publisher = response.Publisher,
                        Source = response.Source,
                        Summary = response.Summary,
                        FormattedPrice = response.FormattedPrice
                    },

                };
            }
            return addToCartViewModel;
        }

        /// <summary>
        /// Gets the status message.
        /// </summary>
        /// <param name="status">The status.</param>
        /// <param name="productId">The product identifier.</param>
        /// <returns>
        /// Returns Message
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private FrontEndActionMessageViewModel GetStatusMessage(string status, string productId)
        {
            var viewModel = new FrontEndActionMessageViewModel();
            switch (status)
            {
                case OperationStatus.Success:
                    viewModel.MessageType = MessageType.Success;
                    viewModel.Message = TextResources.BookshopAddToCartSuccessfulMessage;
                    break;
                case ResponseStatus.EmailVerificationMailSent:
                    viewModel.MessageType = MessageType.Success;
                    viewModel.Message = TextResources.BookshopVerificationMailSentMessage;
                    break;
                case OperationStatus.InvalidResponse:
                case OperationStatus.ServiceNotAvailable:
                    viewModel.MessageType = MessageType.Error;
                    viewModel.Message = GetDetailedMessage(productId, status, TextResources.InvalidResponseMessage);
                    break;
                case OperationStatus.BookAlreadyPurchased:
                    viewModel.MessageType = MessageType.Error;
                    viewModel.Message = TextResources.BookAlreadyPurchased;
                    break;
                case ResponseStatus.EmailAlreadyExist:
                    viewModel.MessageType = MessageType.Error;
                    viewModel.Message = TextResources.EmailAlreadyExistMain;
                    break;
                case ResponseStatus.SsoEmailDomainInvalid:
                    viewModel.MessageType = MessageType.Error;
                    viewModel.Message = TextResources.SsoEmailDomainInvalidErrorMain;
                    break;
                case ResponseStatus.EmailNotVerified:
                    viewModel.MessageType = MessageType.Error;
                    viewModel.Message = TextResources.BookshopUserEmailVerificationMessage;
                    break;
                case OperationStatus.BookNotFound:
                case OperationStatus.BookPriceNotMatch:
                case ResponseStatus.NoAccessCodeFoundInDatabase:
                    viewModel.MessageType = MessageType.Error;
                    viewModel.Message = GetDetailedMessage(productId, status, TextResources.BookNotFound);
                    break;
                case BookshopResponseStatus.OpenAccessNotAllowed:
                    viewModel.MessageType = MessageType.Error;
                    viewModel.Message = TextResources.OpenAccessNotAllowed;
                    break;
                case BookshopResponseStatus.OpenAccessAlreadyGranted:
                    viewModel.MessageType = MessageType.Error;
                    viewModel.Message = TextResources.OpenAccessAlreadyGranted;
                    break;
                case BookshopResponseStatus.OpenAccessGranted:
                    viewModel.MessageType = MessageType.Success;
                    viewModel.Message = string.Format(CultureInfo.InvariantCulture, TextResources.OpenAccessGranted, Url.Action("Index", "OrderHistory"));
                    break;
                case ResponseStatus.NoDataFound:
                    viewModel.MessageType = MessageType.Error;
                    viewModel.Message = TextResources.BookshopPurchaseQuestionnaireNoData;
                    break;
                case ResponseStatus.Failure:
                    viewModel.MessageType = MessageType.Error;
                    viewModel.Message = TextResources.BookshopPurchaseQuestionnaireNoBookFound;
                    break;
                case ResponseStatus.Invalid:
                    viewModel.MessageType = MessageType.Error;
                    viewModel.Message = TextResources.InvalidData;
                    break;
            }
            return viewModel;
        }


        /// <summary>
        /// Gets the detailed message.
        /// </summary>
        /// <param name="productId">The product identifier.</param>
        /// <param name="status">The status.</param>
        /// <param name="message">The message.</param>
        /// <returns>Return detailed message</returns>
        private string GetDetailedMessage(string productId, string status, string message)
        {
            var code = string.Empty;
            switch (status)
            {
                case OperationStatus.InvalidResponse:
                    code = AcademicBookshopCode.InvalidResponse;
                    break;
                case OperationStatus.ServiceNotAvailable:
                    code = AcademicBookshopCode.ServiceNotAvailable;
                    break;
                case OperationStatus.BookNotFound:
                    code = AcademicBookshopCode.BookNotFound;
                    break;
                case OperationStatus.BookPriceNotMatch:
                    code = AcademicBookshopCode.BookPriceNotMatch;
                    break;
                case ResponseStatus.NoAccessCodeFoundInDatabase:
                    code = AcademicBookshopCode.AccessCodeNotFoundInDatabase;
                    break;
            }
            var productInfo = new List<string>();
            if (!string.IsNullOrWhiteSpace(code))
            {
                productInfo.Add(string.Format(CultureInfo.InvariantCulture, "{0}: {1}", TextResources.Code, code));
                LogAcademicBookshopErrorInformation(code, productId);
            }
            if (!string.IsNullOrWhiteSpace(productId))
            {
                productInfo.Add(string.Format(CultureInfo.InvariantCulture, "{0}: {1}", TextResources.Isbn, productId));
            }
            productInfo.Add(string.Format(CultureInfo.InvariantCulture, "{0}: {1}", TextResources.Timestamp, CultureManager.GetLongDateTime(DateTime.Now)));
            return string.Format(CultureInfo.InvariantCulture, "{0} ({1})", message, string.Join(", ", productInfo));
        }

        /// <summary>
        /// Sets the tour setting.
        /// </summary>
        /// <param name="model">The model.</param>
        private void SetTourSetting(BookshopOrderViewModel model)
        {
            if (!(SessionManager.IsAutoLaunchAcademicBookshopTour.HasValue && SessionManager.IsAutoLaunchAcademicBookshopTour.Value))
            {
                SessionManager.IsAutoLaunchAcademicBookshopTour = true;
                model.AutoLaunchAcademicBookshopTour = WebsiteTourService.IsAutoTriggerTour(SessionManager.UserId ?? 0, WebsiteTourCode.AcademicBookshop);
            }
        }

        /// <summary>
        /// Logs the bookshop user visits event.
        /// </summary>
        private void LogBookshopUserVisitsEvent()
        {
            var logRequest = new AppUsageLogRequest
            {
                EventId = EventType.UserVisitsAcademicBookshopOrderPage,
                LanguageCode = UiCultureCode,
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
            };
            LoggingServiceProxy.LogAppUsageEvent(logRequest);
        }

        /// <summary>
        /// Determines whether user email is verified or not.
        /// </summary>
        /// <returns>
        /// Returns user verification view if user email is not verified otherwise returns null
        /// </returns>
        private ActionResult IsNonVerifiedEmailAddress()
        {
            ActionResult action = null;
            if (CommonFunction.IsNonVerifiedEmailAddress)
            {
                var bookshopUserEmailVerificationViewModel = new BookshopUserEmailVerificationViewModel
                {
                    Status = BookshopResponseStatus.UserEmailNotVerified,
                    FrontEndActionMessageViewModel = GetStatusMessage(ResponseStatus.EmailNotVerified, null)
                };
                action = PartialView(PartialViewPath.BookshopUserEmailVerification, bookshopUserEmailVerificationViewModel);
            }
            return action;
        }

        /// <summary>
        /// Determines whether this instance is teacher.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if this instance is teacher; otherwise, <c>false</c>.
        /// </returns>
        private bool IsTeacher()
        {
            return UserManagementService.IsTeacher(SessionManager.UserId ?? 0);
        }

        /// <summary>
        /// Sets the reasons.
        /// </summary>
        /// <returns>
        /// Returns request reasons
        /// </returns>
        private static ICollection<SelectListItem> SetReasons()
        {
            var reasons = new List<SelectListItem>
            {
                new SelectListItem {Text = TextResources.BookshopPurchaseQuestionnaireRequestReasonUserCopy, Value = BookPurchaseQuestionnaire.RequestReasonUserCopy },
                new SelectListItem {Text = TextResources.BookshopPurchaseQuestionnaireRequestReasonReviewCopy, Value = BookPurchaseQuestionnaire.RequestReasonReviewCopy }
            };

            return reasons;
        }

        /// <summary>
        /// Sets the study years.
        /// </summary>
        /// <returns>
        /// Returns study years
        /// </returns>
        private static ICollection<SelectListItem> SetStudyYears()
        {
            var reasons = new List<SelectListItem>
            {
                new SelectListItem {Text = TextResources.BookshopPurchaseQuestionnaireStudyYearBachelor1, Value = BookPurchaseQuestionnaire.StudyYearBachelor1 },
                new SelectListItem {Text = TextResources.BookshopPurchaseQuestionnaireStudyYearBachelor2, Value = BookPurchaseQuestionnaire.StudyYearBachelor2 },
                new SelectListItem {Text = TextResources.BookshopPurchaseQuestionnaireStudyYearBachelor3, Value = BookPurchaseQuestionnaire.StudyYearBachelor3 },
                new SelectListItem {Text = TextResources.BookshopPurchaseQuestionnaireStudyYearBachelor4, Value = BookPurchaseQuestionnaire.StudyYearBachelor4 },
                new SelectListItem {Text = TextResources.BookshopPurchaseQuestionnaireStudyYearMaster1, Value = BookPurchaseQuestionnaire.StudyYearMaster1 },
                new SelectListItem {Text = TextResources.BookshopPurchaseQuestionnaireStudyYearMaster2, Value = BookPurchaseQuestionnaire.StudyYearMaster2 }
            };

            return reasons;
        }

        /// <summary>
        /// Sets the semesters.
        /// </summary>
        /// <returns>
        /// Returns semesters
        /// </returns>
        private static ICollection<SelectListItem> SetSemesters()
        {
            var reasons = new List<SelectListItem>
            {
                new SelectListItem {Text = TextResources.BookshopPurchaseQuestionnaireForSemesterSemester1, Value = BookPurchaseQuestionnaire.ForSemester1 },
                new SelectListItem {Text = TextResources.BookshopPurchaseQuestionnaireForSemesterSemester2, Value = BookPurchaseQuestionnaire.ForSemester2 }
            };

            return reasons;
        }

        /// <summary>
        /// Saves the free access.
        /// </summary>
        /// <param name="addToCartViewModel">The add to cart view model.</param>
        private void SaveFreeAccess(AddToCartViewModel addToCartViewModel)
        {
            var bookRequest = new ProductRequest { ProductId = addToCartViewModel.Isbn, UserId = SessionManager.UserId ?? 0 };
            var response = BookshopOrderServiceProxy.AddOpenAccess(bookRequest);
            addToCartViewModel.Status = response;
            addToCartViewModel.FrontEndActionMessageViewModel = GetStatusMessage(response, null);
        }

        /// <summary>
        /// Validates the book purchase questionnaire request.
        /// </summary>
        /// <param name="addToCartViewModel">The add to cart view model.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string ValidateBookPurchaseQuestionnaireRequest(AddToCartViewModel addToCartViewModel)
        {
            var message = new StringBuilder();
            var currentDate = DateTime.Now;
            if (!addToCartViewModel.Reasons.HasItem())
            {
                message.AppendLine(TextResources.BookshopPurchaseQuestionnaireRequestReasonRequiredMessage);
            }
            if (!addToCartViewModel.StudyYears.HasItem())
            {
                message.AppendLine(TextResources.BookshopPurchaseQuestionnaireStudyYearRequiredMessage);
            }
            if (!addToCartViewModel.Semesters.HasItem())
            {
                message.AppendLine(TextResources.BookshopPurchaseQuestionnaireForSemesterRequiredMessage);
            }
            if (addToCartViewModel.NumberOfStudents <= 0)
            {
                message.AppendLine(TextResources.BookshopPurchaseQuestionnaireStudentCountInvalidMessage);
            }
            if (DateTime.TryParseExact(addToCartViewModel.StartDate, DateFormat.ApplicationDefaultShortDateReverse, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDate) && (string.IsNullOrWhiteSpace(addToCartViewModel.StartDate) || startDate < new DateTime(currentDate.Year - 3, currentDate.Month, currentDate.Day, 0, 0, 0, DateTimeKind.Unspecified)))
            {
                message.AppendLine(TextResources.BookshopPurchaseQuestionnaireStudySubjectStartInvalidMessage);
            }
            return message.ToString();
        }

        /// <summary>
        /// Gets the bookshop book purchase questionnaire request.
        /// </summary>
        /// <param name="addToCartViewModel">The add to cart view model.</param>
        /// <returns>
        /// Returns Bookshop book purchase questionnaire request
        /// </returns>
        private static BookshopBookPurchaseQuestionnaireRequest GetBookshopBookPurchaseQuestionnaireRequest(AddToCartViewModel addToCartViewModel)
        {
            var request = Mapper.Map<AddToCartViewModel, BookshopBookPurchaseQuestionnaireRequest>(addToCartViewModel);
            if (addToCartViewModel.Reasons.HasItem())
            {
                foreach (var reason in addToCartViewModel.Reasons)
                {
                    request.Reasons.Add(reason.Value);
                }
            }
            if (addToCartViewModel.StudyYears.HasItem())
            {
                foreach (var studyYear in addToCartViewModel.StudyYears)
                {
                    request.StudyYears.Add(studyYear.Value);
                }
            }
            if (addToCartViewModel.Semesters.HasItem())
            {
                foreach (var semester in addToCartViewModel.Semesters)
                {
                    request.Semesters.Add(semester.Value);
                }
            }
            request.StartDate = DateTime.TryParseExact(addToCartViewModel.StartDate, DateFormat.ApplicationDefaultShortDateReverse, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDate)
                ? startDate
                : DateTime.Now;
            request.UserId = SessionManager.UserId ?? 0;
            return request;
        }

        /// <summary>
        /// Logs the academic bookshop error information.
        /// </summary>
        /// <param name="errorCode">The error code.</param>
        /// <param name="isbn">The isbn.</param>
        private void LogAcademicBookshopErrorInformation(string errorCode, string isbn)
        {
            var logRequest = new AppUsageLogRequest
            {
                EventId = EventType.AcademicBookshopErrorInformation,
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                LanguageCode = UiCultureCode,
                Remarks = errorCode
            };
            if (!string.IsNullOrWhiteSpace(isbn))
            {
                logRequest.IsbnIssn.Add(isbn);
            }
            LoggingServiceProxy.LogAppUsageEvent(logRequest);
        }

        #endregion
    }
}