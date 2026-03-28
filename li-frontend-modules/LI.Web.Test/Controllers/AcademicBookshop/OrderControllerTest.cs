using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.Model.BusinessModel.AcademicBookshop.Navigation;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.User;
using LI.Web.Controllers.AcademicBookshop;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Model;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using LI.Web.ViewModel.AcademicBookshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;
using BookshopBookPurchaseQuestionnaireRequest = LI.Model.BusinessModel.AcademicBookshop.BookshopBookPurchaseQuestionnaireRequest;

namespace LI.Web.Test.Controllers.AcademicBookshop
{
    /// <summary>
    /// Test Class for Order Controller Test
    /// </summary>
    [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class OrderControllerTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private OrderController _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "Controller is already disposed in MyTestCleanup method.")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new OrderController
            {
                BooksProviderServiceProxy = MockBooksProviderServiceProxy,
                ShoppingCartServiceProxy = MockShoppingCartServiceProxy,
                UserSettingService = MockUserSettingServiceProxy,
                WebsiteTourService = MockWebsiteTourServiceProxy,
                LoggingServiceProxy = MockLoggingServiceProxy,
                BookshopOrderServiceProxy = MockBookshopOrderServiceProxy,
                UserManagementService = MockUserManagementServiceProxy,
                WebContentServiceProxy = MockWebContentServiceProxy
            };
            InitializeController(_target);
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
            _target.Dispose();
        }
        /// <summary>
        /// Scenario: Test order action for book listing for the university users.
        /// Expectation: Expected model should not be null.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void OrderTest()
        {
            //Arrange
            var logRequest = new AppUsageLogRequest();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments().Callback(
                (AppUsageLogRequest x) =>
                {
                    logRequest = x; return true;
                });
            var request = new BookshopOrderRequest
            {
                SearchText = "recht",
                Sort = BookshopSortOrder.PublicationDateDesc
            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "publisher:kluwer", "law_area:Bank- en effectenrecht"
            });
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(BookshopDiscountMessage).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as BookshopOrderViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.NavigationFilter);
            Assert.AreEqual(2, model.NavigationFilter.Count);
            Assert.IsNotNull(model.SearchText);
            Assert.AreEqual(BookshopSortOrder.PublicationDateDesc, model.Sort);
            Assert.AreEqual(EventType.UserVisitsAcademicBookshopOrderPage, logRequest.EventId, "Event id should be same");
            Assert.IsNotNull(actual.ViewBag.BookshopDiscountMessage);
            Assert.AreEqual(BookshopDiscountMessage, actual.ViewData[GeneralViewDataKeyName.BookshopDiscountMessage]);
        }

        /// <summary>
        /// Scenario: Test Index action when Sources tour is auto-triggered.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithAutoTriggerAcademicBookshopTourTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments().Callback(
                (AppUsageLogRequest x) =>
                {
                    return true;
                });
            var request = new BookshopOrderRequest
            {
                SearchText = "recht",
                Sort = BookshopSortOrder.PublicationDateDesc
            };
            MockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.Sources)).Return(true).IgnoreArguments();
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(BookshopDiscountMessage).IgnoreArguments();
            const bool expectedAutoLaunchAcademicBookshopTour = true;

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as BookshopOrderViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(expectedAutoLaunchAcademicBookshopTour, model.AutoLaunchAcademicBookshopTour);
            Assert.IsNotNull(actual.ViewBag.BookshopDiscountMessage);
            Assert.AreEqual(BookshopDiscountMessage, actual.ViewData[GeneralViewDataKeyName.BookshopDiscountMessage]);
        }

        /// <summary>
        /// Scenario: This method is verifying the retrieval of books list.
        /// Expectation: Retrieving academic books list for the university users.
        /// </summary>
        [TestMethod]
        public void GetAcademicBooksTest()
        {
            //Arrange
            var request = new BookshopOrderRequest
            {
                StartOffset = 0,
                Sort = BookshopSortOrder.PublicationDateAsc
            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "publisher:kluwer"
            });
            var bookRequest = new BooksRequest { StartOffset = request.StartOffset, SearchText = request.SearchText };
            var response = new BooksResponse
            {
                Status = BookshopResponseStatus.Success
            };
            response.Books.AddRange(new List<Book>
            {
                new Book {Author = "Marres, O.C.R.", Source = "Dividendbelasting - druk: 26", Isbn = "9789013123784", Price = new decimal(75.25), Publisher = "Kluwer"}
            });
            response.TotalCount = 1;
            response.Filters.Add(new FilterGroup { DisplayText = TextResources.AdministratorDigibiebBook });
            response.Filters.ElementAt(0).NavigationItems.Add(new FilterItem { DisplayText = TextResources.AdminDigibiebTotalBook, Count = 1, NavigationType = string.Empty });
            response.Filters.Add(new FilterGroup { DisplayText = TextResources.Publisher });
            response.Filters.Last().NavigationItems.Add(new FilterItem { Count = 1, DisplayText = "Kluwer", Value = "Kluwer" });
            response.Filters.Add(new FilterGroup { DisplayText = TextResources.LawArea });
            response.Filters.Last().NavigationItems.Add(new FilterItem { Count = 3, DisplayText = "Algemeen", Value = "Algemeen" });
            SessionManager.CompanyId = 1;
            SessionManager.UserId = 1;
            MockBooksProviderServiceProxy.Expect(x => x.GetAcademicBooks(bookRequest)).IgnoreArguments().Return(response);

            //Act
            var actual = _target.GetAcademicBooks(request);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as BookshopOrderViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.Books);
            Assert.IsNotNull(model.Filters);
            Assert.AreEqual(3, model.Filters.Count, "Navigation group count is not same");
            Assert.AreEqual(1, model.Books.Count, "Book count is not same");
            Assert.AreEqual(new decimal(75.25), model.Books.ElementAt(0).Price, "Price is not same");
            Assert.AreEqual("Kluwer", model.Books.ElementAt(0).Publisher, "Publisher is not same");
            Assert.AreEqual("Marres, O.C.R.", model.Books.ElementAt(0).Author, "Author is not same");
            Assert.AreEqual("Dividendbelasting - druk: 26", model.Books.ElementAt(0).Source, "Source is not same");
            Assert.AreEqual(BookshopSortOrder.PublicationDateAsc, model.Sort);
        }

        /// <summary>
        /// Scenario: This method is verifying the retrieval of books list.
        /// Expectation: Retrieving academic books list for the university users.
        /// </summary>
        [TestMethod]
        public void GetAcademicBooksNullTest()
        {
            //Act
            var actual = _target.GetAcademicBooks(null);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as BookshopOrderViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(0, model.Books.Count);
        }

        /// <summary>
        /// Scenario: Test method is verifying add to cart popup functionality 
        /// Expectation: Expected response should contain add to cart view model.
        ///</summary>
        [TestMethod]
        public void LoadAddToCartTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.UserEmailAddress = "User-3@abs.gtu.comx";
            var request = new BookshopOrderRequest
            {
                SearchText = "9789013127706"
            };
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            MockUserSettingServiceProxy.Expect(x => x.GetEmailVerificationStatus(1)).IgnoreArguments().Return(false);


            //Act
            var actual = _target.LoadAddToCart(request) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as BookshopUserEmailVerificationViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(BookshopResponseStatus.UserEmailNotVerified, model.Status, "Status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying add to cart popup functionality 
        /// Expectation: Expected response should contain add to cart view model.
        ///</summary>
        [TestMethod]
        public void LoadAddToCartUserEmailVerifiedTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.UserEmailAddress = "User-3@abs.gtu.comx";
            var request = new BookshopOrderRequest
            {
                SearchText = "9789013127706"
            };
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            MockUserSettingServiceProxy.Expect(x => x.GetEmailVerificationStatus(1)).IgnoreArguments().Return(true);

            //Act
            var actual = _target.LoadAddToCart(request) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual("9789013127706", model.Isbn, "Isbn should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying handling of bad request case
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void LoadAddToCartBadRequestTest()
        {
            //Arrange 
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LoadAddToCart(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);

        }

        /// <summary>
        /// Scenario: Test method is verifying add to cart functionality . 
        /// Expectation: Expected response should contain add to cart view model with product added successfully.
        ///</summary>
        [TestMethod]
        public void AddToCartTest()
        {
            //Arrange
            var response = new Book { Author = "Marres, O.C.R.", Source = "Dividendbelasting - druk: 26", Isbn = "9789013127706", Price = new decimal(75.25), Publisher = "Kluwer" };
            var isbnIssn = "9789013127706";
            var addRequest = new ProductRequest { ProductId = isbnIssn, UserId = SessionManager.UserId ?? 0 };
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.UserEmailAddress = "User-3@abs.gtu.comx";
            MockUserSettingServiceProxy.Expect(x => x.GetEmailVerificationStatus(1)).IgnoreArguments().Return(true);
            MockShoppingCartServiceProxy.Expect(x => x.AddProduct(addRequest)).IgnoreArguments().Return(OperationStatus.Success);
            MockBooksProviderServiceProxy.Expect(x => x.GetAcademicBook("9789013127706")).IgnoreArguments().Return(response);

            //Act
            var actual = _target.AddToCart(isbnIssn) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(isbnIssn, model.BookDetails.Isbn, "Isbn should be equal");
        }

        /// <summary>
        /// Scenario: Test method is verifying add to cart functionality when product is not present. 
        /// Expectation: Expected response should contain add to cart view model with product is not available.
        ///</summary>
        [TestMethod]
        public void AddToCartProductUnavailabilityTest()
        {
            //Arrange
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.UserEmailAddress = "User-3@abs.gtu.comx";
            var isbnIssn = "9789013127706";
            var addRequest = new ProductRequest { ProductId = isbnIssn, UserId = SessionManager.UserId ?? 0 };
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            MockUserSettingServiceProxy.Expect(x => x.GetEmailVerificationStatus(1)).IgnoreArguments().Return(true);
            MockShoppingCartServiceProxy.Expect(x => x.AddProduct(addRequest)).IgnoreArguments().Return(OperationStatus.BookNotFound);
            MockBooksProviderServiceProxy.Expect(x => x.GetAcademicBook(isbnIssn)).IgnoreArguments().Return(null);

            //Act
            var actual = _target.AddToCart(isbnIssn) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.Status);
            Assert.AreEqual(OperationStatus.BookNotFound, model.Status);
        }

        /// <summary>
        /// Scenario: Test method is verifying handling of bad request case
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void AddToCartBadRequestTest()
        {
            //Arrange
            SessionManager.UserId = 1;

            //Act
            var actual = _target.AddToCart(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: This method is verifying email already exist status.
        /// Expectation: Expected response status should be same.
        /// </summary>
        [TestMethod]
        public void EmailVerificationTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserEmail(EmailVerificationRequest)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.EmailVerification(UserEmailVerificationViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data, "json result is null");
            var model = actual.Data as UserEmailVerificationViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(MessageType.Success, model.FrontEndActionMessageViewModel.MessageType, "Message type should be same");
            Assert.AreEqual(TestUserData.Email, SessionManager.UserEmailAddress, "User Email address should be same");
        }

        /// <summary>
        /// Scenario: This method is verifying email already exist status.
        /// Expectation: Expected response message content should be same.
        /// </summary>
        [TestMethod]
        public void EmailVerificationEmailAlreadyExistTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserEmail(EmailVerificationRequest)).Return(ResponseStatus.EmailAlreadyExist).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;

            //Act
            var actual = _target.EmailVerification(UserEmailVerificationViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data, "json result is null");
            var model = actual.Data as UserEmailVerificationViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType, "Message type should be same");
            Assert.AreEqual(TextResources.EmailAlreadyExistMain, model.FrontEndActionMessageViewModel.Message, "Message content should be same");
        }

        /// <summary>
        /// Scenario: This method is verifying the sso email domain invalid status.
        /// Expectation: Expected response message content should be same.
        /// </summary>
        [TestMethod]
        public void EmailVerificationSsoEmailDomainInvalidTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserEmail(EmailVerificationRequest)).Return(ResponseStatus.SsoEmailDomainInvalid).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;

            //Act
            var actual = _target.EmailVerification(UserEmailVerificationViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data, "json result is null");
            var model = actual.Data as UserEmailVerificationViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType, "Message type should be same");
            Assert.AreEqual(TextResources.SsoEmailDomainInvalidErrorMain, model.FrontEndActionMessageViewModel.Message, "Message contain should be same");
        }

        /// <summary>
        /// Scenario: This method is verifying the model invalid status.
        /// Expectation: Expected response status should be same as bad request. 
        /// </summary>
        [TestMethod]
        public void EmailVerificationModelInvalidStateTest()
        {
            //Arrange 
            ValidateModel(_target, UserEmailVerificationInvalidViewModel);

            //Act
            var actual = _target.EmailVerification(UserEmailVerificationInvalidViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }


        /// <summary>
        /// Scenario: Test method is verifying add to cart functionality
        /// when user try to buy already purchased book. 
        /// Expectation: Expected response should contain book already purchased message.
        ///</summary>
        [TestMethod]
        public void AddToCartBookAlreadyPurchasedTest()
        {
            //Arrange
            var isbnIssn = "9789013127706";
            var addRequest = new ProductRequest { ProductId = isbnIssn, UserId = SessionManager.UserId ?? 0 };
            MockShoppingCartServiceProxy.Expect(x => x.AddProduct(addRequest)).IgnoreArguments().Return(OperationStatus.BookAlreadyPurchased);

            //Act
            var actual = _target.AddToCart(isbnIssn) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.BookAlreadyPurchased, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method is verifying add to cart functionality
        /// Expectation: Expected response should contain service not available message.
        ///</summary>
        [TestMethod]
        public void AddToCartServiceNotAvailableTest()
        {
            //Arrange
            const string isbnIssn = "9789013127706";
            var addRequest = new ProductRequest { ProductId = isbnIssn, UserId = SessionManager.UserId ?? 0 };
            AppUsageLogRequest actualLogRequest = null;            
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments().Callback((AppUsageLogRequest x) => { actualLogRequest = x; return true; });
            MockShoppingCartServiceProxy.Expect(x => x.AddProduct(addRequest)).IgnoreArguments().Return(OperationStatus.ServiceNotAvailable);

            //Act
            var actual = _target.AddToCart(isbnIssn) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(model.FrontEndActionMessageViewModel.Message.StartsWith(TextResources.InvalidResponseMessage, StringComparison.OrdinalIgnoreCase));
            Assert.IsTrue(model.FrontEndActionMessageViewModel.Message.Contains(AcademicBookshopCode.ServiceNotAvailable));
            Assert.IsNotNull(actualLogRequest);
            Assert.IsNotNull(actualLogRequest.EventId);
            Assert.AreEqual(EventType.AcademicBookshopErrorInformation, actualLogRequest.EventId);
            Assert.AreEqual(AcademicBookshopCode.ServiceNotAvailable, actualLogRequest.Remarks);
            Assert.AreEqual(isbnIssn, actualLogRequest.IsbnIssn.First());
        }

        /// <summary>
        /// Scenario: Test method is verifying add to cart functionality
        /// Expectation: Expected response should contain invalid response message.
        ///</summary>
        [TestMethod]
        public void AddToCartInvalidResponseTest()
        {
            //Arrange
            const string isbnIssn = "9789013127706";
            var addRequest = new ProductRequest { ProductId = isbnIssn, UserId = SessionManager.UserId ?? 0 };
            AppUsageLogRequest actualLogRequest = null;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments().Callback((AppUsageLogRequest x) => { actualLogRequest = x; return true; });
            MockShoppingCartServiceProxy.Expect(x => x.AddProduct(addRequest)).IgnoreArguments().Return(OperationStatus.InvalidResponse);

            //Act
            var actual = _target.AddToCart(isbnIssn) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(model.FrontEndActionMessageViewModel.Message.StartsWith(TextResources.InvalidResponseMessage, StringComparison.OrdinalIgnoreCase));
            Assert.IsTrue(model.FrontEndActionMessageViewModel.Message.Contains(AcademicBookshopCode.InvalidResponse));
            Assert.IsNotNull(actualLogRequest);
            Assert.IsNotNull(actualLogRequest.EventId);
            Assert.AreEqual(EventType.AcademicBookshopErrorInformation, actualLogRequest.EventId);
            Assert.AreEqual(AcademicBookshopCode.InvalidResponse, actualLogRequest.Remarks);
            Assert.AreEqual(isbnIssn, actualLogRequest.IsbnIssn.First());
        }

        /// <summary>
        /// Scenario: This test method is verifying the logging of continue shopping. 
        /// Expectation: Logged EventId should be 278.  
        /// </summary>
        [TestMethod]
        public void LogContinueShoppingEventTest()
        {
            //Arrange
            var logRequest = new AppUsageLogRequest();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments().Callback(
                (AppUsageLogRequest x) =>
                {
                    logRequest = x; return true;
                });

            //Act
            var actual = _target.LogBookshopOrderActionEvent(CommonConstants.ContinueShopping);

            //Assert
            Assert.IsNull(actual, "Result should be null");
            Assert.AreEqual(EventType.ContinueShopping, logRequest.EventId, "Event id should be same");
        }

        /// <summary>
        /// Scenario: This test method is verifying the logging of go to cart event. 
        /// Expectation: Logged EventId should be 279. 
        /// </summary>
        [TestMethod]
        public void LogGoToCartEventTest()
        {
            //Arrange
            var logRequest = new AppUsageLogRequest();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments().Callback(
                (AppUsageLogRequest x) =>
                {
                    logRequest = x; return true;
                });

            //Act
            var actual = _target.LogBookshopOrderActionEvent(CommonConstants.GoToCart);

            //Assert
            Assert.IsNull(actual, "Result should be null");
            Assert.AreEqual(EventType.GoToCart, logRequest.EventId, "Event id should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying add to cart functionality
        /// Expectation: Expected response should contain book not found response message.
        ///</summary>
        [TestMethod]
        public void AddToCartBookNotFoundTest()
        {
            //Arrange
            const string isbnIssn = "9789013127706";
            var addRequest = new ProductRequest { ProductId = isbnIssn, UserId = SessionManager.UserId ?? 0 };
            AppUsageLogRequest actualLogRequest = null;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments().Callback((AppUsageLogRequest x) => { actualLogRequest = x; return true; });
            MockShoppingCartServiceProxy.Expect(x => x.AddProduct(addRequest)).IgnoreArguments().Return(OperationStatus.BookNotFound);

            //Act
            var actual = _target.AddToCart(isbnIssn) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(model.FrontEndActionMessageViewModel.Message.StartsWith(TextResources.BookNotFound, StringComparison.OrdinalIgnoreCase));
            Assert.IsTrue(model.FrontEndActionMessageViewModel.Message.Contains(AcademicBookshopCode.BookNotFound));
            Assert.IsNotNull(actualLogRequest);
            Assert.IsNotNull(actualLogRequest.EventId);
            Assert.AreEqual(EventType.AcademicBookshopErrorInformation, actualLogRequest.EventId);
            Assert.AreEqual(AcademicBookshopCode.BookNotFound, actualLogRequest.Remarks);
            Assert.AreEqual(isbnIssn, actualLogRequest.IsbnIssn.First());
        }

        /// <summary>
        /// Scenario: Test method is verifying add to cart functionality
        /// Expectation: Expected response should contain book price not match response message.
        ///</summary>
        [TestMethod]
        public void AddToCartBookWhenBookPriceNotMatchTest()
        {
            //Arrange
            const string isbnIssn = "9789013127706";
            var addRequest = new ProductRequest { ProductId = isbnIssn, UserId = SessionManager.UserId ?? 0 };
            AppUsageLogRequest actualLogRequest = null;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments().Callback((AppUsageLogRequest x) => { actualLogRequest = x; return true; });
            MockShoppingCartServiceProxy.Expect(x => x.AddProduct(addRequest)).IgnoreArguments().Return(OperationStatus.BookPriceNotMatch);

            //Act
            var actual = _target.AddToCart(isbnIssn) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(model.FrontEndActionMessageViewModel.Message.StartsWith(TextResources.BookNotFound, StringComparison.OrdinalIgnoreCase));
            Assert.IsTrue(model.FrontEndActionMessageViewModel.Message.Contains(AcademicBookshopCode.BookPriceNotMatch));
            Assert.IsNotNull(actualLogRequest);
            Assert.IsNotNull(actualLogRequest.EventId);
            Assert.AreEqual(EventType.AcademicBookshopErrorInformation, actualLogRequest.EventId);
            Assert.AreEqual(AcademicBookshopCode.BookPriceNotMatch, actualLogRequest.Remarks);
            Assert.AreEqual(isbnIssn, actualLogRequest.IsbnIssn.First());
        }

        /// <summary>
        /// Scenario: Test method is verifying add to cart functionality
        /// Expectation: Expected response should contain book access code not found in database response message.
        ///</summary>
        [TestMethod]
        public void AddToCartBookWhenBookAccessCodeNotPresentInDatabaseTest()
        {
            //Arrange
            const string isbnIssn = "9789013127706";
            var addRequest = new ProductRequest { ProductId = isbnIssn, UserId = SessionManager.UserId ?? 0 };
            AppUsageLogRequest actualLogRequest = null;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments().Callback((AppUsageLogRequest x) => { actualLogRequest = x; return true; });
            MockShoppingCartServiceProxy.Expect(x => x.AddProduct(addRequest)).IgnoreArguments().Return(ResponseStatus.NoAccessCodeFoundInDatabase);

            //Act
            var actual = _target.AddToCart(isbnIssn) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(model.FrontEndActionMessageViewModel.Message.StartsWith(TextResources.BookNotFound, StringComparison.OrdinalIgnoreCase));
            Assert.IsTrue(model.FrontEndActionMessageViewModel.Message.Contains(AcademicBookshopCode.AccessCodeNotFoundInDatabase));
            Assert.IsNotNull(actualLogRequest);
            Assert.IsNotNull(actualLogRequest.EventId);
            Assert.AreEqual(EventType.AcademicBookshopErrorInformation, actualLogRequest.EventId);
            Assert.AreEqual(AcademicBookshopCode.AccessCodeNotFoundInDatabase, actualLogRequest.Remarks);
            Assert.AreEqual(isbnIssn, actualLogRequest.IsbnIssn.First());
        }

        /// <summary>
        /// Scenario: Test method is verifying add to cart functionality . 
        /// Expectation: Expected response should returns email verification view.
        ///</summary>
        [TestMethod]
        public void AddToCartEmailVerificationTest()
        {
            //Arrange
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.UserEmailAddress = "User-3@abs.gtu.comx";
            var response = new Book { Author = "Marres, O.C.R.", Source = "Dividendbelasting - druk: 26", Isbn = "9789013127706", Price = new decimal(75.25), Publisher = "Kluwer" };
            var isbnIssn = "9789013127706";
            var addRequest = new ProductRequest { ProductId = isbnIssn, UserId = SessionManager.UserId ?? 0 };
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            MockUserSettingServiceProxy.Expect(x => x.GetEmailVerificationStatus(1)).IgnoreArguments().Return(false);
            MockShoppingCartServiceProxy.Expect(x => x.AddProduct(addRequest)).IgnoreArguments().Return(OperationStatus.Success);
            MockBooksProviderServiceProxy.Expect(x => x.GetAcademicBook("9789013127706")).IgnoreArguments().Return(response);

            //Act
            var actual = _target.AddToCart(isbnIssn) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as BookshopUserEmailVerificationViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(BookshopResponseStatus.UserEmailNotVerified, model.Status, "Status should be same");
        }


        /// <summary>
        /// Scenario: Test method is verifying free access popup functionality 
        /// Expectation: Expected response should contain free access view model.
        ///</summary>
        [TestMethod]
        public void LoadFreeAccessTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.UserEmailAddress = "User-3@abs.gtu.comx";
            var isbn = "9789013127706";
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            MockUserSettingServiceProxy.Expect(x => x.GetEmailVerificationStatus(1)).IgnoreArguments().Return(false);


            //Act
            var actual = _target.LoadFreeAccess(isbn, null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as BookshopUserEmailVerificationViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(BookshopResponseStatus.UserEmailNotVerified, model.Status, "Status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying free access popup functionality 
        /// Expectation: Expected response should contain free access view model.
        ///</summary>
        [TestMethod]
        public void LoadFreeAccessUserEmailVerifiedTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.UserEmailAddress = "User-3@abs.gtu.comx";
            var isbn = "9789013127706";
            var title = "25 jaar";
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            MockUserSettingServiceProxy.Expect(x => x.GetEmailVerificationStatus(1)).IgnoreArguments().Return(true);
            MockUserManagementServiceProxy.Expect(x => x.IsTeacher(1)).IgnoreArguments().Return(true);
            MockBookshopOrderServiceProxy.Expect(x => x.GetOpenAccessStatus(1, isbn)).IgnoreArguments().Return(BookshopResponseStatus.Success);

            //Act
            var actual = _target.LoadFreeAccess(isbn, title) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual("9789013127706", model.Isbn, "Isbn should be same");
            Assert.IsTrue(model.IsTeacher, "IsTeacher should be true");
            var bookDetail = model.BookDetails;
            Assert.IsNotNull(bookDetail);
            Assert.AreEqual(title, bookDetail.Title, "Book title should be same");
            var requestReasonList = model.ReasonList.ToList();
            Assert.IsNotNull(requestReasonList);
            Assert.AreEqual(2, requestReasonList.Count, "Request reasons count should be same");
            Assert.AreEqual(TextResources.BookshopPurchaseQuestionnaireRequestReasonUserCopy, requestReasonList[0].Text, "Request reason text should be same");
            Assert.AreEqual(BookPurchaseQuestionnaire.RequestReasonUserCopy, requestReasonList[0].Value, "Request reason value should be same");
            Assert.AreEqual(TextResources.BookshopPurchaseQuestionnaireRequestReasonReviewCopy, requestReasonList[1].Text, "Request reason text should be same");
            Assert.AreEqual(BookPurchaseQuestionnaire.RequestReasonReviewCopy, requestReasonList[1].Value, "Request reason value should be same");
            var studyYearList = model.StudyYearList.ToList();
            Assert.IsNotNull(studyYearList);
            Assert.AreEqual(6, studyYearList.Count, "Study years count should be same");
            Assert.AreEqual(TextResources.BookshopPurchaseQuestionnaireStudyYearBachelor1, studyYearList[0].Text, "Study year text should be same");
            Assert.AreEqual(BookPurchaseQuestionnaire.StudyYearBachelor1, studyYearList[0].Value, "Study year value should be same");
            Assert.AreEqual(TextResources.BookshopPurchaseQuestionnaireStudyYearBachelor2, studyYearList[1].Text, "Study year text should be same");
            Assert.AreEqual(BookPurchaseQuestionnaire.StudyYearBachelor2, studyYearList[1].Value, "Study year value should be same");
            Assert.AreEqual(TextResources.BookshopPurchaseQuestionnaireStudyYearBachelor3, studyYearList[2].Text, "Study year text should be same");
            Assert.AreEqual(BookPurchaseQuestionnaire.StudyYearBachelor3, studyYearList[2].Value, "Study year value should be same");
            Assert.AreEqual(TextResources.BookshopPurchaseQuestionnaireStudyYearBachelor4, studyYearList[3].Text, "Study year text should be same");
            Assert.AreEqual(BookPurchaseQuestionnaire.StudyYearBachelor4, studyYearList[3].Value, "Study year value should be same");
            Assert.AreEqual(TextResources.BookshopPurchaseQuestionnaireStudyYearMaster1, studyYearList[4].Text, "Study year text should be same");
            Assert.AreEqual(BookPurchaseQuestionnaire.StudyYearMaster1, studyYearList[4].Value, "Study year value should be same");
            Assert.AreEqual(TextResources.BookshopPurchaseQuestionnaireStudyYearMaster2, studyYearList[5].Text, "Study year text should be same");
            Assert.AreEqual(BookPurchaseQuestionnaire.StudyYearMaster2, studyYearList[5].Value, "Study year value should be same");
            var semesterList = model.SemesterList.ToList();
            Assert.IsNotNull(semesterList);
            Assert.AreEqual(2, semesterList.Count, "Semesters count should be same");
            Assert.AreEqual(TextResources.BookshopPurchaseQuestionnaireForSemesterSemester1, semesterList[0].Text, "Semester text should be same");
            Assert.AreEqual(BookPurchaseQuestionnaire.ForSemester1, semesterList[0].Value, "Semester value should be same");
            Assert.AreEqual(TextResources.BookshopPurchaseQuestionnaireForSemesterSemester2, semesterList[1].Text, "Semester text should be same");
            Assert.AreEqual(BookPurchaseQuestionnaire.ForSemester2, semesterList[1].Value, "Semester value should be same");
            Assert.AreEqual(DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), model.StartDate, "Start date should be same");
            Assert.AreEqual(BookshopResponseStatus.Success, model.Status, "Status should be same");
            Assert.AreEqual(MessageType.Success, model.FrontEndActionMessageViewModel.MessageType, "Status should be same");
            Assert.AreEqual(TextResources.BookshopAddToCartSuccessfulMessage, model.FrontEndActionMessageViewModel.Message, "Status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying handling of bad request case
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void LoadFreeAccessBadRequestTest()
        {
            //Arrange 
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LoadFreeAccess(null, null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);

        }

        /// <summary>
        /// Scenario: Test method is verifying handling of open access already granted status. 
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void LoadFreeAccessOpenAccessAlreadyGrantedTest()
        {
            //Arrange 
            SessionManager.UserId = 1;
            var isbnIssn = "9789013127706";
            MockBookshopOrderServiceProxy.Expect(x => x.GetOpenAccessStatus(1, isbnIssn)).IgnoreArguments().Return(BookshopResponseStatus.OpenAccessAlreadyGranted);
            MockUserManagementServiceProxy.Expect(x => x.IsTeacher(1)).IgnoreArguments().Return(true);

            //Act
            var actual = _target.LoadFreeAccess(isbnIssn, null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.OpenAccessAlreadyGranted, model.FrontEndActionMessageViewModel.Message);

        }

        /// <summary>
        /// Scenario: Test method is verifying handling of book not found status.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void LoadFreeAccessOpenAccessBookNotFoundTest()
        {
            //Arrange 
            SessionManager.UserId = 1;
            const string isbnIssn = "9789013127706";
            MockBookshopOrderServiceProxy.Expect(x => x.GetOpenAccessStatus(1, isbnIssn)).IgnoreArguments().Return(OperationStatus.BookNotFound);
            MockUserManagementServiceProxy.Expect(x => x.IsTeacher(1)).IgnoreArguments().Return(false);

            //Act
            var actual = _target.LoadFreeAccess(isbnIssn, null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(model.FrontEndActionMessageViewModel.Message.StartsWith(TextResources.BookNotFound, StringComparison.OrdinalIgnoreCase));
            Assert.IsTrue(model.FrontEndActionMessageViewModel.Message.Contains(AcademicBookshopCode.BookNotFound));
        }

        /// <summary>
        /// Scenario: Test method is verifying add free product functionality
        /// Expectation: Expected response should contain access denied message.
        ///</summary>
        [TestMethod]
        public void AddFreeAccessNotAllowedTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.UserEmailAddress = "User-3@abs.gtu.comx";
            MockUserSettingServiceProxy.Expect(x => x.GetEmailVerificationStatus(1)).IgnoreArguments().Return(true);
            var isbnIssn = "9789013127706";
            var addRequest = new ProductRequest { ProductId = isbnIssn, UserId = SessionManager.UserId ?? 0 };
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            MockBookshopOrderServiceProxy.Expect(x => x.AddOpenAccess(addRequest)).IgnoreArguments().Return(BookshopResponseStatus.OpenAccessNotAllowed);

            //Act
            var actual = _target.AddFreeAccess(isbnIssn) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.OpenAccessNotAllowed, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method is verifying add free product functionality
        /// Expectation: Expected response should contain access already granted message.
        ///</summary>
        [TestMethod]
        public void FreeAccessAlreadyGrantedTest()
        {
            //Arrange
            var isbnIssn = "9789013127706";
            SessionManager.UserId = 1;
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.UserEmailAddress = "User-3@abs.gtu.comx";
            MockUserSettingServiceProxy.Expect(x => x.GetEmailVerificationStatus(1)).IgnoreArguments().Return(true);
            var addRequest = new ProductRequest { ProductId = isbnIssn, UserId = SessionManager.UserId ?? 0 };
            MockBookshopOrderServiceProxy.Expect(x => x.AddOpenAccess(addRequest)).IgnoreArguments().Return(BookshopResponseStatus.OpenAccessAlreadyGranted);

            //Act
            var actual = _target.AddFreeAccess(isbnIssn) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.OpenAccessAlreadyGranted, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method is verifying add free product functionality
        /// Expectation: Expected response should contain access granted message.
        ///</summary>
        [TestMethod]
        public void FreeAccessGrantedTest()
        {
            //Arrange
            var isbnIssn = "9789013127706";
            SessionManager.UserId = 1;
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.UserEmailAddress = "User-3@abs.gtu.comx";
            MockUserSettingServiceProxy.Expect(x => x.GetEmailVerificationStatus(1)).IgnoreArguments().Return(true);
            var addRequest = new ProductRequest { ProductId = isbnIssn, UserId = SessionManager.UserId ?? 0 };
            MockBookshopOrderServiceProxy.Expect(x => x.AddOpenAccess(addRequest)).IgnoreArguments().Return(BookshopResponseStatus.OpenAccessGranted);

            //Act
            var actual = _target.AddFreeAccess(isbnIssn) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Success, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.OpenAccessGranted, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method is verifying add free access functionality . 
        /// Expectation: Expected response should returns email verification view.
        ///</summary>
        [TestMethod]
        public void AddFreeAccessEmailVerificationTest()
        {
            //Arrange
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.UserEmailAddress = "User-3@abs.gtu.comx";
            var isbnIssn = "9789013127706";
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            MockUserSettingServiceProxy.Expect(x => x.GetEmailVerificationStatus(1)).IgnoreArguments().Return(false);

            //Act
            var actual = _target.AddFreeAccess(isbnIssn) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as BookshopUserEmailVerificationViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(BookshopResponseStatus.UserEmailNotVerified, model.Status, "Status should be same");
        }


        /// <summary>
        /// Scenario: Test method is verifying handling of bad request case
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void AddFreeAccessBadRequestTest()
        {
            //Arrange
            SessionManager.UserId = 1;

            //Act
            var actual = _target.AddFreeAccess(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method to verify save bookshop book purchase questionnaire. 
        /// Expectation: Expected response should contain access granted message.
        /// </summary>
        [TestMethod]
        public void SaveBookshopBookPurchaseQuestionnaireTest()
        {
            //Arrange
            var isbn = "9789013127706";
            SessionManager.UserId = 1;
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.UserEmailAddress = "User-3@abs.gtu.comx";
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            var bookshopBookPurchaseQuestionnaireRequest = new BookshopBookPurchaseQuestionnaireRequest { UserId = 1, Isbn = "9789013127706", Subject = "test", NumberOfStudents = 100, StartDate = new DateTime(2025, 09, 09) };
            bookshopBookPurchaseQuestionnaireRequest.Reasons.AddRange(new List<string> { BookPurchaseQuestionnaire.RequestReasonUserCopy });
            bookshopBookPurchaseQuestionnaireRequest.StudyYears.AddRange(new List<string> { BookPurchaseQuestionnaire.StudyYearBachelor1, BookPurchaseQuestionnaire.StudyYearMaster1 });
            var addRequest = new ProductRequest { ProductId = isbn, UserId = SessionManager.UserId ?? 0 };
            MockUserManagementServiceProxy.Expect(x => x.IsTeacher(1)).IgnoreArguments().Return(true);
            MockUserSettingServiceProxy.Expect(x => x.GetEmailVerificationStatus(1)).IgnoreArguments().Return(true);
            MockBookshopOrderServiceProxy.Expect(x => x.SaveBookshopBookPurchaseQuestionnaire(bookshopBookPurchaseQuestionnaireRequest)).IgnoreArguments().Return(ResponseStatus.Success);
            MockBookshopOrderServiceProxy.Expect(x => x.AddOpenAccess(addRequest)).IgnoreArguments().Return(BookshopResponseStatus.OpenAccessGranted);

            //Act
            var actual = _target.SaveBookshopBookPurchaseQuestionnaire(SaveBookshopBookPurchaseQuestionnaireRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Success, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.OpenAccessGranted, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method to verify save bookshop book purchase questionnaire for no data found to save. 
        /// Expectation: Expected response should contain error message.
        /// </summary>
        [TestMethod]
        public void SaveBookshopBookPurchaseQuestionnaireNoDataFoundToSaveTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.UserEmailAddress = "User-3@abs.gtu.comx";
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            var bookshopBookPurchaseQuestionnaireRequest = new BookshopBookPurchaseQuestionnaireRequest { UserId = 1, Isbn = "9789013127706", Subject = "test", NumberOfStudents = 100, StartDate = new DateTime(2025, 09, 09) };
            bookshopBookPurchaseQuestionnaireRequest.Reasons.AddRange(new List<string> { BookPurchaseQuestionnaire.RequestReasonUserCopy });
            bookshopBookPurchaseQuestionnaireRequest.StudyYears.AddRange(new List<string> { BookPurchaseQuestionnaire.StudyYearBachelor1, BookPurchaseQuestionnaire.StudyYearMaster1 });
            MockUserManagementServiceProxy.Expect(x => x.IsTeacher(1)).IgnoreArguments().Return(true);
            MockUserSettingServiceProxy.Expect(x => x.GetEmailVerificationStatus(1)).IgnoreArguments().Return(true);
            MockBookshopOrderServiceProxy.Expect(x => x.SaveBookshopBookPurchaseQuestionnaire(bookshopBookPurchaseQuestionnaireRequest)).IgnoreArguments().Return(ResponseStatus.NoDataFound);

            //Act
            var actual = _target.SaveBookshopBookPurchaseQuestionnaire(SaveBookshopBookPurchaseQuestionnaireRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.BookshopPurchaseQuestionnaireNoData, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method to verify save bookshop book purchase questionnaire for failure. 
        /// Expectation: Expected response should contain error message.
        /// </summary>
        [TestMethod]
        public void SaveBookshopBookPurchaseQuestionnaireFailureTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.UserEmailAddress = "User-3@abs.gtu.comx";
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            var bookshopBookPurchaseQuestionnaireRequest = new BookshopBookPurchaseQuestionnaireRequest { UserId = 1, Isbn = "9789013127706", Subject = "test", NumberOfStudents = 100, StartDate = new DateTime(2025, 09, 09) };
            bookshopBookPurchaseQuestionnaireRequest.Reasons.AddRange(new List<string> { BookPurchaseQuestionnaire.RequestReasonUserCopy });
            bookshopBookPurchaseQuestionnaireRequest.StudyYears.AddRange(new List<string> { BookPurchaseQuestionnaire.StudyYearBachelor1, BookPurchaseQuestionnaire.StudyYearMaster1 });
            MockUserManagementServiceProxy.Expect(x => x.IsTeacher(1)).IgnoreArguments().Return(true);
            MockUserSettingServiceProxy.Expect(x => x.GetEmailVerificationStatus(1)).IgnoreArguments().Return(true);
            MockBookshopOrderServiceProxy.Expect(x => x.SaveBookshopBookPurchaseQuestionnaire(bookshopBookPurchaseQuestionnaireRequest)).IgnoreArguments().Return(ResponseStatus.Failure);

            //Act
            var actual = _target.SaveBookshopBookPurchaseQuestionnaire(SaveBookshopBookPurchaseQuestionnaireRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.BookshopPurchaseQuestionnaireNoBookFound, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method to verify save bookshop book purchase questionnaire for invalid response. 
        /// Expectation: Expected response should contain error message.
        /// </summary>
        [TestMethod]
        public void SaveBookshopBookPurchaseQuestionnaireInvalidResponseTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.UserEmailAddress = "User-3@abs.gtu.comx";
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            var bookshopBookPurchaseQuestionnaireRequest = new BookshopBookPurchaseQuestionnaireRequest { UserId = 1, Isbn = "9789013127706", Subject = "test", NumberOfStudents = 100, StartDate = new DateTime(2025, 09, 09) };
            bookshopBookPurchaseQuestionnaireRequest.Reasons.AddRange(new List<string> { BookPurchaseQuestionnaire.RequestReasonUserCopy });
            bookshopBookPurchaseQuestionnaireRequest.StudyYears.AddRange(new List<string> { BookPurchaseQuestionnaire.StudyYearBachelor1, BookPurchaseQuestionnaire.StudyYearMaster1 });
            MockUserManagementServiceProxy.Expect(x => x.IsTeacher(1)).IgnoreArguments().Return(true);
            MockUserSettingServiceProxy.Expect(x => x.GetEmailVerificationStatus(1)).IgnoreArguments().Return(true);
            MockBookshopOrderServiceProxy.Expect(x => x.SaveBookshopBookPurchaseQuestionnaire(bookshopBookPurchaseQuestionnaireRequest)).IgnoreArguments().Return(ResponseStatus.Invalid);

            //Act
            var actual = _target.SaveBookshopBookPurchaseQuestionnaire(SaveBookshopBookPurchaseQuestionnaireRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.InvalidData, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method to verify save bookshop book purchase questionnaire for invalid request. 
        /// Expectation: Expected response should contain error message.
        /// </summary>
        [TestMethod]
        public void SaveBookshopBookPurchaseQuestionnaireInvalidRequestTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.UserEmailAddress = "User-3@abs.gtu.comx";
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            var expectedErrorMessage = new StringBuilder();
            expectedErrorMessage.AppendLine(TextResources.BookshopPurchaseQuestionnaireRequestReasonRequiredMessage);
            expectedErrorMessage.AppendLine(TextResources.BookshopPurchaseQuestionnaireStudyYearRequiredMessage);            
            expectedErrorMessage.AppendLine(TextResources.BookshopPurchaseQuestionnaireForSemesterRequiredMessage);
            expectedErrorMessage.AppendLine(TextResources.BookshopPurchaseQuestionnaireStudentCountInvalidMessage);
            expectedErrorMessage.AppendLine(TextResources.BookshopPurchaseQuestionnaireStudySubjectStartInvalidMessage);
            MockUserManagementServiceProxy.Expect(x => x.IsTeacher(1)).IgnoreArguments().Return(true);
            MockUserSettingServiceProxy.Expect(x => x.GetEmailVerificationStatus(1)).IgnoreArguments().Return(true);

            //Act
            var actual = _target.SaveBookshopBookPurchaseQuestionnaire(SaveBookshopBookPurchaseQuestionnaireInvalidRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(expectedErrorMessage.ToString(), model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method to verify save bookshop book purchase questionnaire. 
        /// Expectation: Expected response should returns email verification view.
        /// </summary>
        [TestMethod]
        public void SaveBookshopBookPurchaseQuestionnaireEmailVerificationTest()
        {
            //Arrange
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.UserEmailAddress = "User-3@abs.gtu.comx";
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            MockUserManagementServiceProxy.Expect(x => x.IsTeacher(1)).IgnoreArguments().Return(true);
            MockUserSettingServiceProxy.Expect(x => x.GetEmailVerificationStatus(1)).IgnoreArguments().Return(false);

            //Act
            var actual = _target.SaveBookshopBookPurchaseQuestionnaire(SaveBookshopBookPurchaseQuestionnaireRequest) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as BookshopUserEmailVerificationViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(BookshopResponseStatus.UserEmailNotVerified, model.Status, "Status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying handling of invalid model state case
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void SaveBookshopBookPurchaseQuestionnaireInvalidModelStateTest()
        {
            //Arrange
            MockUserManagementServiceProxy.Expect(x => x.IsTeacher(1)).IgnoreArguments().Return(true);
            _target.ModelState.AddModelError("addToCartViewModel.Subject", @"Subject is required");

            //Act
            var actual = _target.SaveBookshopBookPurchaseQuestionnaire(SaveBookshopBookPurchaseQuestionnaireRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AddToCartViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.SaveBookshopPurchaseQuestionnaireInvalidData, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method is verifying handling of bad request case
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void SaveBookshopBookPurchaseQuestionnaireBadRequestTest()
        {
            //Arrange
            SessionManager.UserId = 1;

            //Act
            var actual = _target.SaveBookshopBookPurchaseQuestionnaire(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }        

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the user email verification view model.
        /// </summary>
        /// <value>
        /// The user email verification view model.
        /// </value>
        public static UserEmailVerificationViewModel UserEmailVerificationViewModel
        {
            get
            {
                var updateUserEmailVerificationRequest = new UserEmailVerificationViewModel
                {
                    Email = TestUserData.Email
                };
                return updateUserEmailVerificationRequest;
            }
        }

        /// <summary>
        /// Gets the user email verification invalid view model.
        /// </summary>
        /// <value>
        /// The user email verification invalid view model.
        /// </value>
        public static UserEmailVerificationViewModel UserEmailVerificationInvalidViewModel
        {
            get
            {
                var userEmailVerificationViewModel = new UserEmailVerificationViewModel
                {
                    Email = ""
                };
                return userEmailVerificationViewModel;
            }
        }

        /// <summary>
        /// Gets the email verification request.
        /// </summary>
        /// <value>
        /// The email verification request.
        /// </value>
        public static EmailVerificationRequest EmailVerificationRequest
        {
            get
            {
                var emailVerificationRequest = new EmailVerificationRequest
                {
                    Email = TestUserData.Email,
                    EmailTemplateData = TestData.EmailTemplate,
                    Url = "https://localhost/LIWeb/",
                    UserId = TestUserData.UserId
                };
                return emailVerificationRequest;
            }
        }

        /// <summary>
        /// Gets the save bookshop book purchase questionnaire request.
        /// </summary>
        /// <value>
        /// The save bookshop book purchase questionnaire request.
        /// </value>
        public static AddToCartViewModel SaveBookshopBookPurchaseQuestionnaireRequest
        {
            get
            {
                var addToCartViewModel = new AddToCartViewModel
                {
                    Isbn = "9789013127706",
                    Subject = "test",
                    NumberOfStudents = 100,
                    StartDate = "2025-09-09"
                };
                addToCartViewModel.Reasons.AddRange(new List<BookPurchaseQuestionnaireAnswerViewModel> { new BookPurchaseQuestionnaireAnswerViewModel { Value = BookPurchaseQuestionnaire.RequestReasonUserCopy } });
                addToCartViewModel.StudyYears.AddRange(new List<BookPurchaseQuestionnaireAnswerViewModel> { new BookPurchaseQuestionnaireAnswerViewModel { Value = BookPurchaseQuestionnaire.StudyYearBachelor1 }, new BookPurchaseQuestionnaireAnswerViewModel { Value = BookPurchaseQuestionnaire.StudyYearMaster1 } });
                addToCartViewModel.Semesters.AddRange(new List<BookPurchaseQuestionnaireAnswerViewModel> { new BookPurchaseQuestionnaireAnswerViewModel { Value = BookPurchaseQuestionnaire.ForSemester1 } });
                return addToCartViewModel;
            }
        }

        /// <summary>
        /// Gets the save bookshop book purchase questionnaire invalid request.
        /// </summary>
        /// <value>
        /// The save bookshop book purchase questionnaire invalid request.
        /// </value>
        public static AddToCartViewModel SaveBookshopBookPurchaseQuestionnaireInvalidRequest
        {
            get
            {
                var addToCartViewModel = new AddToCartViewModel
                {
                    Isbn = "9789013127706",
                    StartDate = "2019-01-01"
                };
                return addToCartViewModel;
            }
        }

        /// <summary>
        /// Gets the bookshop discount message.
        /// </summary>
        /// <value>
        /// The bookshop discount message.
        /// </value>
        private static string BookshopDiscountMessage
        {
            get { return "NEW! From July 1st, 2023 you will receive 10% discount on Wolters Kluwer books, next to the 5% discount when you order 2 books or more. The calculated discount is visible on the shopping basket."; }
        }

        #endregion

    }

}