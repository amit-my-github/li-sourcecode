using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Content;
using LI.Core.Common.Constants.Document;
using LI.Core.Common.Constants.Search;
using LI.Core.Document;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Core.Solr.Data;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Library;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.Publisher;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.AccessRights;
using LI.ServiceProxy.Document;
using LI.ServiceProxy.Library;
using LI.ServiceProxy.Publisher;
using LI.ServiceProxy.User;
using LI.Web.Areas.Administrator.ViewModel.Library;
using LI.Web.Controllers.Document;
using LI.Web.Core.Configuration;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Security;
using LI.Web.Core.Services;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.Model.Document;
using LI.Web.Services.DocumentOpen;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using LI.Web.ViewModel.Document;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using static System.FormattableString;
using ContentResult = LI.Web.Infrastructure.Results.ContentResult;
using DocumentOpenRequest = LI.Web.Services.DocumentOpen.DocumentOpenRequest;
using MockRepository = Rhino.Mocks.MockRepository;
using PdfRequest = LI.Web.Services.DocumentOpen.PdfRequest;
using PdfResponse = LI.Web.Services.DocumentOpen.PdfResponse;

namespace LI.Web.Test.Controllers.Document
{
    /// <summary>
    /// Documents controller test class
    /// </summary>
    [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class DocumentsControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private DocumentsController _target;

        /// <summary>
        /// The mock document open service manager
        /// </summary>
        private IDocumentOpenServiceManager _mockDocumentOpenServiceManager;

        /// <summary>
        /// The mock logging service proxy
        /// </summary>
        private ILoggingManager _mockLoggingManager;

        /// <summary>
        /// The mock document information service proxy
        /// </summary>
        private IDocumentInformationServiceProxy _mockDocumentInformationServiceProxy;

        /// <summary>
        /// The mock automatic log on token verification service
        /// </summary>
        private IAutoLogOnTokenVerificationServiceProxy _mockAutoLogOnTokenVerificationService;

        /// <summary>
        /// The mock book reading lock service
        /// </summary>
        private IBookReadingLockServiceProxy _mockBookReadingLockService;

        /// <summary>
        /// The mock user setting service
        /// </summary>
        private IUserSettingServiceProxy _mockUserSettingService;

        /// <summary>
        /// The mock scoped searcher service
        /// </summary>
        private IScopedSearcherServiceProxy _mockScopedSearcherService;

        /// <summary>
        /// The mock document bookmark service
        /// </summary>
        private IDocumentBookmarkServiceProxy _mockDocumentBookmarkService;

        /// <summary>
        /// The mock library catalog service proxy
        /// </summary>
        private ILibraryCatalogServiceProxy _mockLibraryCatalogService;

        /// <summary>
        /// The mock document view logger service
        /// </summary>
        private IDocumentViewLoggerServiceProxy _mockDocumentViewLoggerService;

        /// <summary>
        /// The mock user level access right service
        /// </summary>
        private IUserLevelAccessRightServiceProxy _mockUserLevelAccessRightService;

        /// <summary>
        /// The mock document annotation service
        /// </summary>
        private IDocumentAnnotationServiceProxy _mockDocumentAnnotationService;

        /// <summary>
        /// The mock publisher sso service
        /// </summary>
        private IPublisherSsoServiceProxy _mockPublisherSsoService;

        /// <summary>
        /// The mock book order service
        /// </summary>
        private IBookOrderServiceProxy _mockBookOrderService;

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
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDocumentOpenServiceManager = MockRepository.GenerateMock<IDocumentOpenServiceManager>();
            _mockLoggingManager = MockRepository.GenerateMock<ILoggingManager>();
            _mockDocumentInformationServiceProxy = MockRepository.GenerateMock<IDocumentInformationServiceProxy>();
            _mockAutoLogOnTokenVerificationService = MockRepository.GenerateMock<IAutoLogOnTokenVerificationServiceProxy>();
            _mockBookReadingLockService = MockRepository.GenerateMock<IBookReadingLockServiceProxy>();
            _mockUserSettingService = MockRepository.GenerateMock<IUserSettingServiceProxy>();
            _mockScopedSearcherService = MockRepository.GenerateMock<IScopedSearcherServiceProxy>();
            _mockDocumentBookmarkService = MockRepository.GenerateMock<IDocumentBookmarkServiceProxy>();
            _mockLibraryCatalogService = MockRepository.GenerateMock<ILibraryCatalogServiceProxy>();
            _mockDocumentViewLoggerService = MockRepository.GenerateMock<IDocumentViewLoggerServiceProxy>();
            _mockUserLevelAccessRightService = MockRepository.GenerateMock<IUserLevelAccessRightServiceProxy>();
            _mockDocumentAnnotationService = MockRepository.GenerateMock<IDocumentAnnotationServiceProxy>();
            _mockPublisherSsoService = MockRepository.GenerateMock<IPublisherSsoServiceProxy>();
            _mockBookOrderService = MockRepository.GenerateMock<IBookOrderServiceProxy>();
            CommonFunction.EnhancedJurisprudenceViewer = MockFeature;
            _target = new DocumentsController
            {
                ResultService = MockResultServiceProxy,
                AlertService = MockAlertServiceProxy,
                DocumentOpenService = _mockDocumentOpenServiceManager,
                LoggingService = MockLoggingServiceProxy,
                LogManager = _mockLoggingManager,
                DocumentInformationService = _mockDocumentInformationServiceProxy,
                AutoLogOnTokenVerificationService = _mockAutoLogOnTokenVerificationService,
                BookReadingLockService = _mockBookReadingLockService,
                UserSettingService = _mockUserSettingService,
                ScopedSearcherService = _mockScopedSearcherService,
                DocumentBookmarkService = _mockDocumentBookmarkService,
                LibraryCatalogService = _mockLibraryCatalogService,
                DocumentViewLoggerService = _mockDocumentViewLoggerService,
                UserLevelAccessRightService = _mockUserLevelAccessRightService,
                DocumentAnnotationService = _mockDocumentAnnotationService,
                PublisherSsoService = _mockPublisherSsoService,
                FileWrapper = MockFileWrapper,
                SourceTypeService = MockSourceTypeServiceProxy,
                InternalContentService = MockInternalContentServiceProxy,
                BookOrderService = _mockBookOrderService,
                AccessCodeRightsService = MockAccessRightsServiceProxy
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
        }

        #endregion

        #region Method

        /// <summary>
        /// Scenario: Test Index action for user without logon
        /// Expectation: Result should not be null and user redirect to login page using javascript
        /// </summary>
        [TestMethod]
        public void IndexWithUserWithoutLogOnTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1
            };

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(!string.IsNullOrWhiteSpace(viewModel.StartupScript), "StartupScript should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action for user without logon and SSO email parameter
        /// Expectation: Result should not be null and user redirect to login page using javascript
        /// </summary>
        [TestMethod]
        public void IndexWithUserWithoutLogOnAndSsoEmailTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                SsoEmail = "test@li.comx"
            };
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/LIWeb/documents/11482283?ssoemail=test@li.comx", UriKind.Absolute));
            context.Stub(x => x.Request).Return(mockRequest);
            _target.ControllerContext = new ControllerContext(context, new RouteData(), _target);

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(!string.IsNullOrWhiteSpace(viewModel.StartupScript), "StartupScript should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action for user without logon and tree call
        /// Expectation: Result should not be null and user redirect to login page using javascript
        /// </summary>
        [TestMethod]
        public void IndexWithUserWithoutLogOnAndIsTreeCallTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                SsoEmail = "test@li.comx",
                IsTreeCall = "1"
            };
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var mockResponse = MockRepository.GenerateStub<HttpResponseBase>();
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/LIWeb/documents/11482283", UriKind.Absolute));
            context.Stub(x => x.Request).Return(mockRequest);
            context.Stub(x => x.Response).Return(mockResponse);
            _target.ControllerContext = new ControllerContext(context, new RouteData(), _target);

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(401, context.Response.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Index action for Tree Source
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void IndexWithTreeSourceTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                TreeSource = "25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var mockResponse = MockRepository.GenerateStub<HttpResponseBase>();
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/LIWeb/documents?treesource=25+jaar+Awb+In+eenheid+en+verscheidenheid+-+druk%3a+1+-+2019", UriKind.Absolute));
            context.Stub(x => x.Request).Return(mockRequest);
            context.Stub(x => x.Response).Return(mockResponse);
            _target.ControllerContext = new ControllerContext(context, new RouteData(), _target);
            MockLoggingServiceProxy.Stub(x => x.LogAppUsageEvent(new AppUsageLogRequest())).IgnoreArguments();
            MockSourceTypeServiceProxy.Stub(x => x.IsBook("test")).Return(true).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(true, viewModel.ShowLocalPresentation);
            Assert.AreEqual(request.TreeSource, viewModel.TreeSource);
        }

        /// <summary>
        /// Scenario: Test Index action for invalid Tree Source
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void IndexWithInvalidTreeSourceTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                TreeSource = "25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019<script>alert('s');</script>"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var mockResponse = MockRepository.GenerateStub<HttpResponseBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "10.0.2.33" } };
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/LIWeb/documents?treesource=25+jaar+Awb+In+eenheid+en+verscheidenheid+-+druk%3a+1+-+2019", UriKind.Absolute));
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            context.Stub(x => x.Request).Return(mockRequest);
            context.Stub(x => x.Response).Return(mockResponse);
            _target.ControllerContext = new ControllerContext(context, new RouteData(), _target);
            MockLoggingServiceProxy.Stub(x => x.LogAppUsageEvent(new AppUsageLogRequest())).IgnoreArguments();
            MockSourceTypeServiceProxy.Stub(x => x.IsBook("test")).Return(true).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(true, viewModel.ShowMessage);
        }

        /// <summary>
        /// Scenario: Test Index action for user without logon and SSO code parameter
        /// Expectation: Result should not be null and user redirect to login page using javascript
        /// </summary>
        [TestMethod]
        public void IndexWithUserWithoutLogOnAndSsoCodeTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                SsoCode = "test"
            };
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/LIWeb/documents/11482283?sso=test", UriKind.Absolute));
            context.Stub(x => x.Request).Return(mockRequest);
            _target.ControllerContext = new ControllerContext(context, new RouteData(), _target);

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(!string.IsNullOrWhiteSpace(viewModel.StartupScript), "StartupScript should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action with logon user for local content presentation (HTML)
        /// Expectation: Result should not be null and content should shown
        /// </summary>
        [TestMethod]
        public void IndexWithUserWithLogOnUserForLocalContentPresentationHtmlTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1
            };

            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(!string.IsNullOrWhiteSpace(viewModel.Content), "Content should not be null");
            Assert.IsTrue(viewModel.ShowLocalPresentation, "ShowLocalPresentation should true");
        }

        /// <summary>
        /// Scenario: Test Index action with fallback and unable to open document
        /// Expectation: Result should be same as expected
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void IndexWithEnableFallbackAndUnableToOpenDocumentTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                EnableFallback = "1",
                IsTreeCall = "1"
            };

            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var mockResponse = MockRepository.GenerateStub<HttpResponseBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "10.0.2.33" } };
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/LIWeb/documents/11482283", UriKind.Absolute));
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            context.Stub(x => x.Request).Return(mockRequest);
            context.Stub(x => x.Response).Return(mockResponse);
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse
            {
                Response = new DocumentOpenResponse
                {
                    Status = ContentResponseStatus.CustomError,
                    CustomErrorMessage = "Test",
                    DocumentId = "11482283"
                }
            }).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(viewModel.ShowMessage);
        }

        /// <summary>
        /// Scenario: Test Index action with NoAccess
        /// Expectation: Result should be same as expected
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void IndexWithNoAccessTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                IsTreeCall = "1"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var mockResponse = MockRepository.GenerateStub<HttpResponseBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "10.0.2.33" } };
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/LIWeb/documents/11482283", UriKind.Absolute));
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            context.Stub(x => x.Request).Return(mockRequest);
            context.Stub(x => x.Response).Return(mockResponse);
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse
            {
                Response = new DocumentOpenResponse
                {
                    Status = ContentResponseStatus.NoAccess,
                    CustomErrorMessage = "Test",
                    DocumentId = "11482283"
                }
            }).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(viewModel.ShowMessage);
        }

        /// <summary>
        /// Scenario: Test Index action with DocumentNotFound
        /// Expectation: Result should be same as expected
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void IndexWithDocumentNotFoundTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                IsTreeCall = "1"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var mockResponse = MockRepository.GenerateStub<HttpResponseBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "10.0.2.33" } };
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/LIWeb/documents/11482283", UriKind.Absolute));
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            context.Stub(x => x.Request).Return(mockRequest);
            context.Stub(x => x.Response).Return(mockResponse);
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse
            {
                Response = new DocumentOpenResponse
                {
                    Status = ContentResponseStatus.DocumentNotFound,
                    CustomErrorMessage = "Test",
                    DocumentId = "11482283"
                }
            }).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(viewModel.ShowMessage);
        }

        /// <summary>
        /// Scenario: Test Index action with BackEndError
        /// Expectation: Result should be same as expected
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void IndexWithBackEndErrorTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                IsTreeCall = "1"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var mockResponse = MockRepository.GenerateStub<HttpResponseBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "10.0.2.33" } };
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/LIWeb/documents/11482283", UriKind.Absolute));
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            context.Stub(x => x.Request).Return(mockRequest);
            context.Stub(x => x.Response).Return(mockResponse);
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse
            {
                Response = new DocumentOpenResponse
                {
                    Status = ContentResponseStatus.BackEndError,
                    CustomErrorMessage = "Test",
                    DocumentId = "11482283"
                }
            }).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(viewModel.ShowMessage);
        }

        /// <summary>
        /// Scenario: Test Index action with PublisherSsoError
        /// Expectation: Result should be same as expected
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void IndexWithPublisherSsoErrorTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var mockResponse = MockRepository.GenerateStub<HttpResponseBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "10.0.2.33" } };
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/LIWeb/documents/11482283", UriKind.Absolute));
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            context.Stub(x => x.Request).Return(mockRequest);
            context.Stub(x => x.Response).Return(mockResponse);
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse
            {
                Response = new DocumentOpenResponse
                {
                    Status = ContentResponseStatus.PublisherSsoError,
                    CustomErrorMessage = "Test",
                    DocumentId = "11482283"
                }
            }).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(viewModel.ShowMessage);
        }

        /// <summary>
        /// Scenario: Test Index action with other error
        /// Expectation: Result should be same as expected
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void IndexWithOtherErrorTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var mockResponse = MockRepository.GenerateStub<HttpResponseBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "10.0.2.33" } };
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/LIWeb/documents/11482283", UriKind.Absolute));
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            context.Stub(x => x.Request).Return(mockRequest);
            context.Stub(x => x.Response).Return(mockResponse);
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse
            {
                Response = new DocumentOpenResponse
                {
                    Status = "Other",
                    CustomErrorMessage = "Test",
                    DocumentId = "11482283"
                }
            }).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(viewModel.ShowMessage);
        }

        /// <summary>
        /// Scenario: Test Index action with other error and redirect
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void IndexWithOtherErrorAndRedirectTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var mockResponse = MockRepository.GenerateStub<HttpResponseBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "10.0.2.33" } };
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/LIWeb/documents/11482283", UriKind.Absolute));
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            context.Stub(x => x.Request).Return(mockRequest);
            context.Stub(x => x.Response).Return(mockResponse);
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse
            {
                Response = new DocumentOpenResponse
                {
                    Status = "Other",
                    CustomErrorMessage = "Test",
                    DocumentId = "11482283",
                    RedirectUrl = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2014:10078"
                }
            }).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action with logon user for external content + H
        /// Expectation: Result should not be null and user redirect to external website
        /// </summary>
        [TestMethod]
        public void IndexWithUserWithLogOnUserForExternalContentTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                EnableFallback = "0"
            };
            const string expectedUrl = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2014:10078";
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOff).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataExternalWebsiteRedirect).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedUrl, actual.Url);
        }

        /// <summary>
        /// Scenario: Test Index action with logon user for local content presentation and highlighting ON (HTML)
        /// Expectation: Result should not be null and content should shown
        /// </summary>
        [TestMethod]
        public void IndexWithUserWithLogOnUserForLocalContentPresentationAndHighlightingHtmlTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                OpenFrom = "basic search",
                SearchText = "recht",
                DocumentIndex = 1
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            var actualDocumentOpenRequestSearchText = string.Empty;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationWithHighlightingHtml).IgnoreArguments().WhenCalled(call =>
            {
                if (call.Arguments.Length > 0 && call.Arguments[0] != null)
                {
                    var documentOpenRequest = (DocumentOpenRequest)call.Arguments[0];
                    actualDocumentOpenRequestSearchText = documentOpenRequest.SearchText;
                }
            });
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(!string.IsNullOrWhiteSpace(viewModel.Content), "Content should not be null");
            Assert.IsTrue(viewModel.ShowLocalPresentation, "ShowLocalPresentation should true");
            Assert.AreEqual(request.SearchText, actualDocumentOpenRequestSearchText);

        }

        /// <summary>
        /// Scenario: Test Index action with highlighting and redirect
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void IndexWithHighlightingAndRedirectTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                OpenFrom = "basic search",
                SearchText = "recht",
                DocumentIndex = 1
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse
            {
                Response = new DocumentOpenResponse
                {
                    Status = ContentResponseStatus.Success,
                    DocumentId = "11482283",
                    IsHighlighted = true,
                    RedirectUrl = "https://wetten.overheid.nl/BWBR0020369"
                }
            }).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action without highlighting and html document
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void IndexWithoutHighlightingAndHtmlDocumentTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                OpenFrom = "basic search",
                DocumentIndex = 1
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(new FallbackStatusResponse
            {
                Status = ContentResponseStatus.Success,
                DocumentId = "11482283",
                IsFallbackOn = true,
                AllowLocalPresentation = false,
                DocumentData = new Services.DocumentOpen.DocumentData
                {
                    Id = "11482283",
                    Url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2014:10078",
                    Sources = new[] { "Rechtspraak.nl" },
                    Publisher = "Diversen",
                    PublicationNumber = "ECLI:NL:GHARL:2014:10078",
                    AccessCodes = new[] { "_FREE_" }
                }
            }).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse
            {
                Response = new DocumentOpenResponse
                {
                    Status = ContentResponseStatus.Success,
                    DocumentId = "11482283",
                    IsFallbackDocument = true,
                    DocumentType = ContentType.Html,
                    DocumentEncoding = "utf-8",
                    DocumentData = TestData.ReadDocument("LI.Web.Test.TestResources.11482283.html")
                }
            }).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action without highlighting and PDF document
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void IndexWithoutHighlightingAndPdfDocumentTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                OpenFrom = "basic search",
                DocumentIndex = 1
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(new FallbackStatusResponse
            {
                Status = ContentResponseStatus.Success,
                DocumentId = "11482283",
                IsFallbackOn = true,
                AllowLocalPresentation = false,
                DocumentData = new Services.DocumentOpen.DocumentData
                {
                    Id = "11482283",
                    Url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2014:10078",
                    Sources = new[] { "Rechtspraak.nl" },
                    Publisher = "Diversen",
                    PublicationNumber = "ECLI:NL:GHARL:2014:10078",
                    AccessCodes = new[] { "_FREE_" }
                }
            }).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse
            {
                Response = new DocumentOpenResponse
                {
                    Status = ContentResponseStatus.Success,
                    DocumentId = "11482283",
                    IsFallbackDocument = true,
                    DocumentType = ContentType.Pdf,
                    DocumentEncoding = "utf-8",
                    DocumentData = TestData.ReadDocument("LI.Web.Test.TestResources.Test_pdf.pdf")
                }
            }).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action without highlighting and txt document
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void IndexWithoutHighlightingAndTxtDocumentTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                OpenFrom = "basic search",
                DocumentIndex = 1
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(new FallbackStatusResponse
            {
                Status = ContentResponseStatus.Success,
                DocumentId = "11482283",
                IsFallbackOn = true,
                AllowLocalPresentation = false,
                DocumentData = new Services.DocumentOpen.DocumentData
                {
                    Id = "11482283",
                    Url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2014:10078",
                    Sources = new[] { "Rechtspraak.nl" },
                    Publisher = "Diversen",
                    PublicationNumber = "ECLI:NL:GHARL:2014:10078",
                    AccessCodes = new[] { "_FREE_" }
                }
            }).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse
            {
                Response = new DocumentOpenResponse
                {
                    Status = ContentResponseStatus.Success,
                    DocumentId = "11482283",
                    IsFallbackDocument = true,
                    DocumentType = ContentType.Text,
                    DocumentEncoding = "utf-8",
                    DocumentData = TestData.ReadDocument("LI.Web.Test.TestResources.ImportUsers.txt")
                }
            }).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action with alert ID and highlighting ON (HTML)
        /// Expectation: Result should not be null and content should shown
        /// </summary>
        [TestMethod]
        public void IndexWithAlertIdAndHighlightingHtmlTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                AlertId = 1
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            var actualDocumentOpenRequestSearchText = string.Empty;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationWithHighlightingHtml).IgnoreArguments().WhenCalled(call =>
            {
                if (call.Arguments.Length > 0 && call.Arguments[0] != null)
                {
                    var documentOpenRequest = (DocumentOpenRequest)call.Arguments[0];
                    actualDocumentOpenRequestSearchText = documentOpenRequest.SearchText;
                }
            });
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            MockAlertServiceProxy.Stub(x => x.GetAlertDetailsForDocumentOpen(1)).Return(new LI.Model.BusinessModel.Awareness.DocumentOpenAlertInformationResponse { SearchText = "recht" }).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(!string.IsNullOrWhiteSpace(viewModel.Content), "Content should not be null");
            Assert.IsTrue(viewModel.ShowLocalPresentation, "ShowLocalPresentation should true");
            Assert.AreEqual(request.SearchText, actualDocumentOpenRequestSearchText);

        }

        /// <summary>
        /// Scenario: Test Index action with highlighting and html document
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void IndexWithHighlightingAndHtmlDocumentTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                OpenFrom = "basic search",
                DocumentIndex = 1,
                SearchText = "test"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(new FallbackStatusResponse
            {
                Status = ContentResponseStatus.Success,
                DocumentId = "11482283",
                IsFallbackOn = true,
                AllowLocalPresentation = false,
                DocumentData = new Services.DocumentOpen.DocumentData
                {
                    Id = "11482283",
                    Url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2014:10078",
                    Sources = new[] { "Rechtspraak.nl" },
                    Publisher = "Diversen",
                    PublicationNumber = "ECLI:NL:GHARL:2014:10078",
                    AccessCodes = new[] { "_FREE_" }
                }
            }).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse
            {
                Response = new DocumentOpenResponse
                {
                    Status = ContentResponseStatus.Success,
                    DocumentId = "11482283",
                    IsFallbackDocument = true,
                    IsHighlighted = true,
                    DocumentType = ContentType.Html,
                    DocumentEncoding = "utf-8",
                    DocumentData = TestData.ReadDocument("LI.Web.Test.TestResources.11482283.html")
                }
            }).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action with highlighting and no data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void IndexWithHighlightingAndNoDataTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                OpenFrom = "basic search",
                DocumentIndex = 1,
                SearchText = "test"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(new FallbackStatusResponse
            {
                Status = ContentResponseStatus.Success,
                DocumentId = "11482283",
                IsFallbackOn = true,
                AllowLocalPresentation = false,
                DocumentData = new Services.DocumentOpen.DocumentData
                {
                    Id = "11482283",
                    Url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2014:10078",
                    Sources = new[] { "Rechtspraak.nl" },
                    Publisher = "Diversen",
                    PublicationNumber = "ECLI:NL:GHARL:2014:10078",
                    AccessCodes = new[] { "_FREE_" }
                }
            }).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse
            {
                Response = new DocumentOpenResponse
                {
                    Status = ContentResponseStatus.Success,
                    DocumentId = "11482283",
                    IsFallbackDocument = true,
                    IsHighlighted = true,
                    DocumentType = ContentType.Html
                }
            }).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action with highlighting and no data and RedirectUrl
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void IndexWithHighlightingAndNoDataAndRedirectUrlTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                OpenFrom = "basic search",
                DocumentIndex = 1,
                SearchText = "test"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(new FallbackStatusResponse
            {
                Status = ContentResponseStatus.Success,
                DocumentId = "11482283",
                IsFallbackOn = true,
                AllowLocalPresentation = false,
                DocumentData = new Services.DocumentOpen.DocumentData
                {
                    Id = "11482283",
                    Url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2014:10078",
                    Sources = new[] { "Rechtspraak.nl" },
                    Publisher = "Diversen",
                    PublicationNumber = "ECLI:NL:GHARL:2014:10078",
                    AccessCodes = new[] { "_FREE_" }
                }
            }).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse
            {
                Response = new DocumentOpenResponse
                {
                    Status = ContentResponseStatus.Success,
                    IsFallbackDocument = true,
                    IsHighlighted = true,
                    DocumentType = ContentType.Html,
                    RedirectUrl = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2014:10078"
                }
            }).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action with highlighting and no data , no ID, no RedirectUrl
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void IndexWithHighlightingAndNoDataNoIdNoRedirectUrlTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                OpenFrom = "basic search",
                DocumentIndex = 1,
                SearchText = "test"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(new FallbackStatusResponse
            {
                Status = ContentResponseStatus.Success,
                DocumentId = "11482283",
                IsFallbackOn = true,
                AllowLocalPresentation = false,
                DocumentData = new Services.DocumentOpen.DocumentData
                {
                    Id = "11482283",
                    Url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2014:10078",
                    Sources = new[] { "Rechtspraak.nl" },
                    Publisher = "Diversen",
                    PublicationNumber = "ECLI:NL:GHARL:2014:10078",
                    AccessCodes = new[] { "_FREE_" }
                }
            }).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse
            {
                Response = new DocumentOpenResponse
                {
                    Status = ContentResponseStatus.Success,
                    IsFallbackDocument = true,
                    IsHighlighted = true,
                    DocumentType = ContentType.Html
                }
            }).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(viewModel.ShowMessage);
        }


        /// <summary>
        /// Scenario: Test Index action with highlighting and no data , no ID, no RedirectUrl
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void IndexWithHighlightingAndNoDataNoIdNoRedirectUrlOnlyRequestUrlTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentIndex = 1,
                SearchText = "test",
                Url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2014:10078",
                Sources = new[] { "Rechtspraak.nl" },
                Publisher = "Diversen"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(new FallbackStatusResponse
            {
                Status = ContentResponseStatus.Success,
                DocumentId = "11482283",
                IsFallbackOn = true,
                AllowLocalPresentation = false,
                DocumentData = new Services.DocumentOpen.DocumentData
                {
                    Id = "11482283",
                    Url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2014:10078",
                    Sources = new[] { "Rechtspraak.nl" },
                    Publisher = "Diversen",
                    PublicationNumber = "ECLI:NL:GHARL:2014:10078",
                    AccessCodes = new[] { "_FREE_" }
                }
            }).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse
            {
                Response = new DocumentOpenResponse
                {
                    Status = ContentResponseStatus.Success,
                    IsFallbackDocument = true,
                    IsHighlighted = true,
                    DocumentType = ContentType.Html
                }
            }).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action for law browser
        /// Expectation: Result should not be null and law browser should be shown.
        /// </summary>
        [TestMethod]
        public void IndexWithUserWithLogOnUserForLawBrowserTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1
            };

            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(new FallbackStatusResponse
            {
                Status = ContentResponseStatus.Success,
                DocumentId = "11482283",
                ShowLawBrowser = true,
                DocumentData = new Services.DocumentOpen.DocumentData
                {
                    Id = "11482283",
                    Url = "https://wetten.overheid.nl/BWBR0020369",
                    Sources = new[] { "wetten.nl" },
                    Publisher = "Diversen",
                    LawId = "BWBR0020369",
                    LawDocumentType = LawDocumentType.NLLawArticle,
                    AccessCodes = new[] { "_FREE_" }
                }
            }).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetLawDetail(new LawDetailRequest())).Return(new LawDetailResponse { LawId = "BWBR0020369", LawName = "Wet toezicht financiële verslaggeving", IsLaw = false, LawDocumentId = "11482284" }).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual("BWBR0020369", viewModel.LawId);
            Assert.IsTrue(viewModel.ShowLawBrowser);
        }

        /// <summary>
        /// Scenario: Test Index action for InView.
        /// Expectation: Result should not be null and law browser should be shown.
        /// </summary>
        [TestMethod]
        public void IndexWithUserWithLogOnUserForInViewTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1
            };
            string actualPresentationType = null;
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            const string expectedUrl = "https://navigator.nl/bwb/BWBR0020369?artikel=C36625231&idp=LegalIntelligence";
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(new FallbackStatusResponse
            {
                Status = ContentResponseStatus.Success,
                DocumentId = "11482283",
                ShowLawBrowser = false,
                WettenDocumentOpenPreference = DocumentOpenPreferenceType.InView,
                DocumentData = new Services.DocumentOpen.DocumentData
                {
                    Id = "11482283",
                    Url = "https://navigator.nl/bwb/BWBR0020369?artikel=C36625231",
                    Sources = new[] { "wetten.nl" },
                    Publisher = "Diversen",
                    LawId = "BWBR0020369",
                    LawDocumentType = LawDocumentType.NLLawArticle,
                    AccessCodes = new[] { "_FREE_" }
                }
            }).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).IgnoreArguments().Callback((DocumentOpenRequest documentOpenRequest, string searchFrom, string searchText) =>
            {
                actualPresentationType = documentOpenRequest.PresentationType;
                return true;
            }).Return(DocumentOpenServiceResponseForInViewRedirection);
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();


            //Act
            var actual = _target.Index(request) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedUrl, actual.Url);
            Assert.AreEqual(PresentationType.InView, actualPresentationType);
        }

        /// <summary>
        /// Scenario: Test Index action for law browser and EnactmentDate
        /// Expectation: Result should not be null and law browser should be shown.
        /// </summary>
        [TestMethod]
        public void IndexWithUserWithLogOnUserForLawBrowserAndEnactmentDateTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1
            };

            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(new FallbackStatusResponse
            {
                Status = ContentResponseStatus.Success,
                DocumentId = "11482283",
                ShowLawBrowser = true,
                DocumentData = new Services.DocumentOpen.DocumentData
                {
                    Id = "11482283",
                    Url = "https://wetten.overheid.nl/BWBR0020369",
                    Sources = new[] { "wetten.nl" },
                    Publisher = "Diversen",
                    LawId = "BWBR0020369",
                    LawDocumentType = LawDocumentType.NLLawArticle,
                    AccessCodes = new[] { "_FREE_" }
                }
            }).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetLawDetail(new LawDetailRequest())).Return(new LawDetailResponse { LawId = "BWBR0020369", LawName = "Wet toezicht financiële verslaggeving", IsLaw = false, LawDocumentId = "11482284", EnactmentDate = DateTime.Now.AddDays(5) }).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual("BWBR0020369", viewModel.LawId);
            Assert.IsTrue(viewModel.ShowLawBrowser);
        }

        /// <summary>
        /// Scenario: Test Index action for law browser and past WithdrawalDate
        /// Expectation: Result should not be null and law browser should be shown.
        /// </summary>
        [TestMethod]
        public void IndexWithUserWithLogOnUserForLawBrowserAndWithdrawalDateTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1
            };

            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(new FallbackStatusResponse
            {
                Status = ContentResponseStatus.Success,
                DocumentId = "11482283",
                ShowLawBrowser = true,
                DocumentData = new Services.DocumentOpen.DocumentData
                {
                    Id = "11482283",
                    Url = "https://wetten.overheid.nl/BWBR0020369",
                    Sources = new[] { "wetten.nl" },
                    Publisher = "Diversen",
                    LawId = "BWBR0020369",
                    LawDocumentType = LawDocumentType.NLLawArticle,
                    AccessCodes = new[] { "_FREE_" }
                }
            }).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetLawDetail(new LawDetailRequest())).Return(new LawDetailResponse { LawId = "BWBR0020369", LawName = "Wet toezicht financiële verslaggeving", IsLaw = false, LawDocumentId = "11482284", WithdrawalDate = DateTime.Now.AddDays(-5) }).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual("BWBR0020369", viewModel.LawId);
            Assert.IsTrue(viewModel.ShowLawBrowser);
        }

        /// <summary>
        /// Scenario: Test Index action with valid document reference link
        /// Expectation: Result should not be null and user redirect to Documents page
        /// </summary>
        [TestMethod]
        public void IndexWithValidDocumentReferenceLinkTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                Url = "https://www.legalintelligence.com/documents/local?publisher=SDU&extID=SDU_NBZEE042016_75542"
            };
            const string expectedUrl = "~/documents/15953698";
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            MockResultServiceProxy.Expect(x => x.GetDocumentIdByUrl(string.Empty)).Return("15953698").IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedUrl, actual.Url);
        }

        /// <summary>
        /// Scenario: Test Index action with invalid document reference link
        /// Expectation: Result should not be null and ShowMessage=true
        /// </summary>
        [TestMethod]
        public void IndexWithInvalidDocumentReferenceLinkTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                Url = "https://www.legalintelligence.com/documents/local?publisher=SDU&extID=SDU_NBZEE042016_89654"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            MockResultServiceProxy.Expect(x => x.GetDocumentIdByUrl(string.Empty)).Return(null).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(viewModel.ShowMessage);
        }

        /// <summary>
        /// Scenario: Test method for checking the fallback status, when no access status return 
        /// Expectation: Result should not be null and ShowMessage for no access
        /// </summary>
        [TestMethod]
        public void GetFallbackStatusForNoAccessTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1
            };

            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(DocumentOpenFallbackStatusResponseWithNoAccess).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType, "Message type should be error");
            Assert.AreEqual(TextResources.DocumentOpenNoAccessOnDocumentMessage, viewModel.FrontEndActionMessageViewModel.Message, "Error message should be no access");
        }

        /// <summary>
        /// Scenario: Test method for checking the fallback status, when no document found status return.
        /// Expectation: Result should not be null and ShowMessage for document not found
        /// </summary>
        [TestMethod]
        public void GetFallbackStatusForNoDocumentFoundTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1
            };

            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentById(string.Empty)).Return(GetDocument).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(DocumentOpenFallbackStatusResponseWithNoDocumentFound).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType, "Message type should be error");
            Assert.AreEqual(TextResources.DocumentOpenDocumentNotFoundMessage, viewModel.FrontEndActionMessageViewModel.Message, "Error message should be document not found");
        }
        /// <summary>
        /// Scenario: Test method for checking the fallback status, when backend status return.
        /// Expectation: Result should not be null and ShowMessage for backend error
        /// </summary>
        [TestMethod]
        public void GetFallbackStatusForBackEndErrorTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1
            };

            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(DocumentOpenFallbackStatusResponseWithBackendError).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType, "Message type should be error");
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test Index action with logon user with searchtext.
        /// Expectation: Result should not be null and content should shown
        /// </summary>
        [TestMethod]
        public void IndexWithSearchTextTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                OpenFrom = SearchType.Basic,
                SearchText = "recht"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            SessionManager.LogVisitedDocumentAndSource = true;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(!string.IsNullOrWhiteSpace(viewModel.Content), "Content should not be null");
            Assert.IsTrue(viewModel.ShowLocalPresentation, "ShowLocalPresentation should true");
        }

        /// <summary>
        /// Scenario: Test Index action with logon user with source search.
        /// Expectation: Result should not be null and content should shown
        /// </summary>
        [TestMethod]
        public void IndexWithSourceSearchTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                OpenFrom = SearchType.DocumentBrowserWithBron,
                Sources = new List<string> { "NJ" }
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            SessionManager.LogVisitedDocumentAndSource = true;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(!string.IsNullOrWhiteSpace(viewModel.Content), "Content should not be null");
            Assert.IsTrue(viewModel.ShowLocalPresentation, "ShowLocalPresentation should true");
        }

        /// <summary>
        /// Scenario: Test Index action with open digibieb document test.
        /// Expectation: Result should not be null and open digibieb document.
        /// </summary>
        [TestMethod]
        public void IndexWithOpenDigibiebDocumentTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                OpenFrom = SearchType.DocumentBrowserWithBron,
                Sources = new List<string> { "NJ" }
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            SessionManager.LogVisitedDocumentAndSource = true;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.OpenDigibiebDocumentData).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(!string.IsNullOrWhiteSpace(viewModel.Content), "Content should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action for invalid auto logon token for document open url 
        /// Expectation: It should throw an exception
        /// </summary>
        [TestMethod]
        public void IndexWithInvalidAutoLogOnTokenTest()
        {
            //Arrange
            var request = new DocumentRequest { DocumentId = "20203389", OpenFrom = SearchType.Basic, AutoLogOnToken = "d7z4wCjdi7PDH2JPtwcbkpDomcAw0llUWJPRiMlMrtJQ4X87lsx+3RQQGJmQCRQGoyHAXlby4xk/hsgJhL0srodwE6phfXEJ2I0Nn5tfhD5=" };

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.AutoLogOnDocumentOpenUrlWithInvalidToken, viewModel.FrontEndActionMessageViewModel.Message);
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test Index action for invalid auto logon token for document open url 
        /// Expectation: It should throw an exception
        /// </summary>
        [TestMethod]
        public void IndexWithExpiredAutoLogOnTokenTest()
        {
            //Arrange
            var request = new DocumentRequest { DocumentId = "20203389", OpenFrom = SearchType.Basic, AutoLogOnToken = AutoLogOnTokenGenerator.GetToken(new AutoLogOnToken { UserId = 114907, ExpiredOn = DateTime.Now.AddMinutes(-6) }) };

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.AutoLogOnDocumentOpenUrlExpired, viewModel.FrontEndActionMessageViewModel.Message);
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test Index action for invalid auto logon token for document open url 
        /// Expectation: It should throw an exception
        /// </summary>
        [TestMethod]
        public void IndexWithAutoLogOnTokenTest()
        {
            //Arrange
            var request = new DocumentRequest { DocumentId = "20203389", OpenFrom = SearchType.Basic, AutoLogOnToken = AutoLogOnTokenGenerator.GetToken(new AutoLogOnToken { UserId = 114907, ExpiredOn = DateTime.Now.AddMinutes(5) }) };
            _mockAutoLogOnTokenVerificationService.Expect(x => x.Verify(114907)).Return(new AutoLogOnResponse { Status = ResponseStatus.Success, EmailAddress = "admin@ms.comx" });

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(!string.IsNullOrWhiteSpace(viewModel.StartupScript), "StartupScript should not be null");
        }

        /// <summary>
        /// Scenario: When invalid or null argment id passed for document open.
        /// Expectation: Result should not be null and returns badrequest.
        /// </summary>
        [TestMethod]
        public void IndexBadRequestTest()
        {
            //Act
            var actual = _target.Index(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When no document id passed and not document url is found to open
        /// Expectation: Result should not be null and return document not found or no access message.
        /// </summary>
        [TestMethod]
        public void IndexDocumentNotFoundOrNoAccessTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            var request = new DocumentRequest
            {
                IsTreeCall = "0"
            };
            SessionManager.SessionFixationToken = "FC85D7EEC78C463F6DCFCB6BDC7AC7729E5ACF66";
            CookieManager.AddSessionFixationToken("FC85D7EEC78C463F6DCFCB6BDC7AC7729E5ACF66");

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsTrue(viewModel.ShowMessage);
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(TextResources.PermalinkDocNotFoundOrNoAccess, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: When user want to download the PDF file of the document but documentid is null or empty
        /// Expectation: Result should be bad request
        /// </summary>
        [TestMethod]
        public void ExportToPdfBadRequestTest()
        {
            //Arrange
            var pdfDocumentViewModel = new PdfDocumentViewModel { Documents = string.Empty, DocumentHeader = string.Empty, LawDate = null };

            //Act
            var actual = _target.ExportToPdf(pdfDocumentViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user want to download the PDF file of the document but documentid is null or empty
        /// Expectation: Result should be bad request
        /// </summary>
        [TestMethod]
        public void ExportToPdfTest()
        {
            //Arrange
            var pdfDocumentViewModel = new PdfDocumentViewModel
            {
                Documents = "17521124,17521125,17521126",
                DocumentHeader = "Grondwet",
                LawDate = "(Geldend op 27-12-2017)"
            };
            var pdfRequest = new PdfRequest
            {
                Documents = pdfDocumentViewModel.Documents.Split(','),
                DocumentHeader = pdfDocumentViewModel.DocumentHeader,
                LawDate = pdfDocumentViewModel.LawDate
            };
            var pdfResponse = new PdfResponse
            {
                Status = ResponseStatus.Success,
                Data = new byte[] { 1, 2, 3 },
                FailedIds = new[] { "17521125", "17521126" }
            };
            var exportPdfServiceResponse = new ExportPdfServiceResponse
            {
                ErrorId = string.Empty,
                Response = pdfResponse
            };
            _mockDocumentOpenServiceManager.Expect(x => x.GetPdf(pdfRequest)).Return(exportPdfServiceResponse).IgnoreArguments();

            //Act
            var actual = _target.ExportToPdf(pdfDocumentViewModel) as FileContentResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResult.GetContentType("PDF"), actual.ContentType);
            Assert.AreEqual(pdfResponse.Data, actual.FileContents);
        }

        /// <summary>
        /// Scenario: When user want to download the PDF file of the document but document not found or having no access to the given document ids.
        /// Expectation: Write the document open error log and redirect to the document "Index" view
        /// </summary>
        [TestMethod]
        public void ExportToPdfDocumentNotFoundOrNoAccessTest()
        {
            //Arrange
            var pdfDocumentViewModel = new PdfDocumentViewModel
            {
                Documents = "17521127,17521128,17521129",
                DocumentHeader = "Grond",
                LawDate = ""
            };
            var pdfRequest = new PdfRequest
            {
                Documents = pdfDocumentViewModel.Documents.Split(','),
                DocumentHeader = pdfDocumentViewModel.DocumentHeader,
                LawDate = pdfDocumentViewModel.LawDate
            };
            var pdfResponse = new PdfResponse
            {
                Status = ResponseStatus.DocumentNotFoundOrNoAccess,
                Data = null,
                FailedIds = pdfDocumentViewModel.Documents.Split(',')
            };
            var exportPdfServiceResponse = new ExportPdfServiceResponse
            {
                ErrorId = string.Empty,
                Response = pdfResponse
            };
            _mockDocumentOpenServiceManager.Expect(x => x.GetPdf(pdfRequest)).Return(exportPdfServiceResponse).IgnoreArguments();

            //Act
            var actual = _target.ExportToPdf(pdfDocumentViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.PermalinkDocNotFoundOrNoAccess, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: When user want to download the PDF file of the document but document not open due to some reasons.
        /// Expectation: Write the document open error log and redirect to the document "Index" view
        /// </summary>
        [TestMethod]
        public void ExportToPdfDocumentDocumentNotOpenTest()
        {
            //Arrange
            var pdfDocumentViewModel = new PdfDocumentViewModel
            {
                Documents = "17521130,17521131,17521131",
                DocumentHeader = "Rechtspraak",
                LawDate = ""
            };
            var pdfRequest = new PdfRequest
            {
                Documents = pdfDocumentViewModel.Documents.Split(','),
                DocumentHeader = pdfDocumentViewModel.DocumentHeader,
                LawDate = pdfDocumentViewModel.LawDate
            };
            var exportPdfServiceResponse = new ExportPdfServiceResponse
            {
                ErrorId = Guid.NewGuid().ToString(),
                Response = null
            };
            _mockDocumentOpenServiceManager.Expect(x => x.GetPdf(pdfRequest)).Return(exportPdfServiceResponse).IgnoreArguments();

            //Act
            var actual = _target.ExportToPdf(pdfDocumentViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.DocumentOpenUnableToOpenDocumentMessage, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: When user want to download the PDF file of the document but document Limit is more then expected.
        /// Expectation: When the Max limit reach return warrning message for max limit 
        /// </summary>
        [TestMethod]
        public void ExportToPdfDocumentMaxLimitTest()
        {
            //Arrange
            var pdfDocumentViewModel = new PdfDocumentViewModel
            {
                Documents = "17521130, 17521131, 17521131, 17521132, 17521133, 17521134, 17521137, 17521138, 17521139, 17521135,  17521136, 17521142, 17521143, 17521144, 17521145, 17521146, 17521147, 17521148, 17521149, 17521150, 17521151, 17521131, 17521131, 17521132, 17521133, 17521134, 17521137, 17521138, 17521139, 17521135,  17521136, 17521142, 17521143, 17521144, 17521145, 17521146",
                DocumentHeader = "Rechtspraak",
                LawDate = ""
            };

            //Act
            var actual = _target.ExportToPdf(pdfDocumentViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, TextResources.MaxDocumentExportWarningMessage, ConfigurationParameter.MaxExportOrPrintDocSize), actual.StatusDescription);
        }

        /// <summary>
        /// Scenario: Test Index action with logon user for pdftron document file
        /// Expectation: Result should not be null and return the pdftron web-viewer view.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Tron")]
        [TestMethod]
        public void IndexWithLogOnUserForPdfTronDocumentTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                SearchText = "fiscaliteit"
            };

            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(DocumentOpenFallbackStatusResponseWithFallbackOnForDigibieb).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(DocumentOpenServiceResponsePdfTronDocumentData).IgnoreArguments();
            _mockUserLevelAccessRightService.Expect(x => x.HasAccessBasedOnUserLevel(TestUserData.UserId, "Een intrigerende fiscalist")).Return(false);
            _mockBookReadingLockService.Expect(x => x.GetBookLockStatus("Een intrigerende fiscalist", 1)).Return(BookStatus.Success).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetUserProfile(1)).Return(UserProfileResponse).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentChapterDetailBySource("Een intrigerende fiscalist", 1)).Return(DocumentChapterDetails).IgnoreArguments();
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.DocumentId)).Return(DocumentBookmarks).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentBySource("Een intrigerende fiscalist")).Return(GetDocumentDetail()).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as PdfContentViewerModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual("11482283", viewModel.DocumentId);
            Assert.AreEqual("Een intrigerende fiscalist", viewModel.Source);
            Assert.AreEqual(2, viewModel.PageNumber);
            Assert.AreEqual("Een intrigerende fiscalist", viewModel.TitleText);
            Assert.AreEqual(BookStatus.Success, viewModel.BookStatus);
            Assert.IsNotNull(viewModel.HighlightTerms);
            Assert.AreEqual(2, viewModel.HighlightTerms.Count);
            Assert.AreEqual("fiscaliteit", viewModel.HighlightTerms.ElementAt(0));
            Assert.AreEqual("fiscaal", viewModel.HighlightTerms.ElementAt(1));
            Assert.AreEqual("GTL", viewModel.CompanyName);
            Assert.AreEqual("Harshad Rathod", viewModel.UserName);
            Assert.AreEqual(false, viewModel.ShowBookmarkPane);
            Assert.IsNotNull(viewModel.Password);
            Assert.IsNotNull(viewModel.Bookmarks);
            var bookmarks = viewModel.Bookmarks;
            Assert.AreEqual("INHOUDSOPGAVE", bookmarks.ElementAt(0).Name);
            Assert.AreEqual(112283, bookmarks.ElementAt(0).SourceId);
            Assert.AreEqual(10, bookmarks.ElementAt(0).PageNumber);
            Assert.AreEqual("Pagina 12", bookmarks.ElementAt(1).Name);
            Assert.AreEqual(112283, bookmarks.ElementAt(1).SourceId);
            Assert.AreEqual(12, bookmarks.ElementAt(1).PageNumber);
            Assert.AreEqual("Wolters Kluwer", viewModel.Publisher);
            Assert.AreEqual("2019", viewModel.PublicationYear);
            Assert.AreEqual("Thomas, R.L.; Warendorf, H.C.S.", viewModel.Authors);
        }

        /// <summary>
        /// Scenario: Test GetPartialFileContent action method with document request to get partial file content with success status.
        /// Expectation: Result should not be null and return the range file content result.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPartialFileContentTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283"
            };

            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(DocumentOpenServiceResponsePdfTronDocumentData).IgnoreArguments();
            var mockControllerContext = MockRepository.GenerateStub<ControllerContext>();
            var queryString = new NameValueCollection { { "_", "2053721,2078594" } };
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "10.0.2.33" } };
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            mockRequest.Stub(r => r.QueryString).Return(queryString);
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            var mockHttpContext = MockRepository.GenerateStub<HttpContextBase>();
            mockHttpContext.Stub(c => c.Request).Return(mockRequest);
            mockControllerContext.HttpContext = mockHttpContext;
            _target.ControllerContext = mockControllerContext;

            //Act
            var actual = _target.GetPartialFileContent(request) as RangeFileContentResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentType.Binary, actual.ContentType);
            Assert.AreEqual("11482283.xod", actual.FileName);
            Assert.AreEqual(13776, actual.FileLength);
        }

        /// <summary>
        /// Scenario: Test GetPartialFileContent action method with document request to get status except success .
        /// Expectation: Result should not be null and return the range file content result.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPartialFileContentWithNoSuccessStatusTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283"
            };

            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(DocumentOpenServiceResponsePdfTronDocumentDataNoSuccessStatus).IgnoreArguments();
            var mockControllerContext = MockRepository.GenerateStub<ControllerContext>();
            var queryString = new NameValueCollection { { "_", "2053721,2078594" } };
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "10.0.2.33" } };
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            mockRequest.Stub(r => r.QueryString).Return(queryString);
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            var mockHttpContext = MockRepository.GenerateStub<HttpContextBase>();
            mockHttpContext.Stub(c => c.Request).Return(mockRequest);
            mockControllerContext.HttpContext = mockHttpContext;
            _target.ControllerContext = mockControllerContext;

            //Act
            var actual = _target.GetPartialFileContent(request) as RangeFileContentResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test GetPartialFileContent action mehod with document request to get partial file content.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetPartialFileContentWithNullResponseTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283"
            };

            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.GetPartialFileContent(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetPartialFileContent" action method with null document request and without login
        /// Expectation: Result should be Unauthorized request
        /// </summary>
        [TestMethod]
        public void GetPartialFileContentWithNullDocumentRequestWithoutLogOnTest()
        {
            //Act
            var actual = _target.GetPartialFileContent(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.Unauthorized, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test "GetPartialFileContent" action method with null document request
        /// Expectation: Result should be bad request
        /// </summary>
        [TestMethod]
        public void GetPartialFileContentWithNullDocumentRequestTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.GetPartialFileContent(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Index action with logon user with digibieb source search.
        /// Expectation: Result should not be null and content should shown in pdftron viewer.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        [TestMethod]
        public void IndexWithSourceSearchForDigibiebTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                OpenFrom = SearchType.DocumentBrowserWithBron,
                Sources = new List<string> { "NJ" },
                TreeSource = "Sociaal Memo juli 2018",
                IsDigibieb = "1",
                PageNumber = 10
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            SessionManager.LogVisitedDocumentAndSource = true;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentBySource("Sociaal Memo juli 2018")).Return(GetDocumentDetail()).IgnoreArguments();
            _mockUserLevelAccessRightService.Expect(x => x.HasAccessBasedOnUserLevel(TestUserData.UserId, "Het Nederlands strafprocesrecht DIGIBIEB")).Return(false);
            _mockBookReadingLockService.Expect(x => x.GetBookLockStatus("Het Nederlands strafprocesrecht DIGIBIEB", 1)).Return(BookStatus.Success).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetUserProfile(1)).Return(UserProfileResponse).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentChapterDetailBySource(request.TreeSource, 1)).Return(DocumentChapterDetails).IgnoreArguments();
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.DocumentId)).Return(DocumentBookmarks).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as PdfContentViewerModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual("20354280", viewModel.DocumentId);
            Assert.AreEqual("Sociaal Memo juli 2018", viewModel.TitleText);
            Assert.AreEqual(BookStatus.Success, viewModel.BookStatus);
            Assert.AreEqual(0, viewModel.HighlightTerms.Count);
            Assert.AreEqual("GTL", viewModel.CompanyName);
            Assert.AreEqual("Harshad Rathod", viewModel.UserName);
            Assert.AreEqual(10, viewModel.PageNumber);
            Assert.IsTrue(viewModel.ShowBookmarkPane);
            Assert.IsNotNull(viewModel.Password);
            Assert.IsNotNull(viewModel.Bookmarks);
            var bookmarks = viewModel.Bookmarks;
            Assert.AreEqual("INHOUDSOPGAVE", bookmarks.ElementAt(0).Name);
            Assert.AreEqual(112283, bookmarks.ElementAt(0).SourceId);
            Assert.AreEqual(10, bookmarks.ElementAt(0).PageNumber);
            Assert.AreEqual("Pagina 12", bookmarks.ElementAt(1).Name);
            Assert.AreEqual(112283, bookmarks.ElementAt(1).SourceId);
            Assert.AreEqual(12, bookmarks.ElementAt(1).PageNumber);
            Assert.AreEqual("Wolters Kluwer", viewModel.Publisher);
            Assert.AreEqual("2019", viewModel.PublicationYear);
            Assert.AreEqual("Thomas, R.L.; Warendorf, H.C.S.", viewModel.Authors);
        }

        /// <summary>
        /// Scenario: Test Index action with logon user to view document without source data.
        /// Expectation: Result should not be null and should shown error message.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        [TestMethod]
        public void IndexWithSourceSearchForDigibiebWithNoSourceDataTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                OpenFrom = SearchType.DocumentBrowserWithBron,
                Sources = new List<string> { "NJ" },
                TreeSource = "Sociaal Memo juli 2018",
                IsDigibieb = "1",
                PageNumber = 10
            };

            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            SessionManager.LogVisitedDocumentAndSource = true;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentBySource("Sociaal Memo juli 2018")).Return(new DocumentResponse()).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetUserProfile(1)).Return(UserProfileResponse).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentChapterDetailBySource(request.TreeSource, 1)).Return(DocumentChapterDetails).IgnoreArguments();
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.DocumentId)).Return(null).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as PdfContentViewerModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsNull(viewModel.DocumentId);
            Assert.IsNull(viewModel.TitleText);
            Assert.AreEqual(0, viewModel.HighlightTerms.Count);
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.DocumentOpenDocumentNotFoundMessage, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test "BookReadingLockMessage" method to load book reading lock light box with user data.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void BookReadingLockMessageTest()
        {
            //Arrange
            var bookStatus = BookStatus.Locked;
            _mockBookReadingLockService.Expect(x => x.GetUsers("Het Nederlands strafprocesrecht DIGIBIEB", 1)).Return(new List<AppUser> { new AppUser { FullName = "harshad", Email = "harshad@gtl.com" }, new AppUser { FullName = "harshad rathod", Email = "rathod@gtl.com" } }).IgnoreArguments();

            // Act
            var actual = _target.BookReadingLockMessage("Het Nederlands strafprocesrecht DIGIBIEB", bookStatus) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as BookReadingLockViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(BookStatus.Locked, viewModel.BookStatus);
            Assert.IsNotNull(viewModel.Users);
            Assert.AreEqual("harshad@gtl.com", viewModel.Users.ElementAt(0).Email);
            Assert.AreEqual("harshad", viewModel.Users.ElementAt(0).FullName);
            Assert.AreEqual("rathod@gtl.com", viewModel.Users.ElementAt(1).Email);
            Assert.AreEqual("harshad rathod", viewModel.Users.ElementAt(1).FullName);
        }

        /// <summary>
        /// Scenario: Test "BookReadingLockMessage" method to load book no license lightbox.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void BookNoLicenseMessageTest()
        {
            //Arrange
            var bookStatus = BookStatus.NoLicense;
            _mockBookReadingLockService.Expect(x => x.GetUsers("Het Nederlands strafprocesrecht DIGIBIEB", 1)).Return(new List<AppUser> { new AppUser { FullName = "harshad", Email = "harshad@gtl.com" }, new AppUser { FullName = "harshad rathod", Email = "rathod@gtl.com" } }).IgnoreArguments();

            // Act
            var actual = _target.BookReadingLockMessage("Het Nederlands strafprocesrecht DIGIBIEB", bookStatus) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as BookReadingLockViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(BookStatus.NoLicense, viewModel.BookStatus);
            Assert.IsNull(viewModel.Users);
        }

        /// <summary>
        /// Scenario: Test "BookReadingLockMessage" method to load lightbox with terminate message.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void BookTerminateMessageTest()
        {
            //Arrange
            var bookStatus = BookStatus.Terminate;
            _mockBookReadingLockService.Expect(x => x.GetUsers("Het Nederlands strafprocesrecht DIGIBIEB", 1)).Return(new List<AppUser> { new AppUser { FullName = "harshad", Email = "harshad@gtl.com" } }).IgnoreArguments();

            // Act
            var actual = _target.BookReadingLockMessage("Het Nederlands strafprocesrecht DIGIBIEB", bookStatus) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as BookReadingLockViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(BookStatus.Terminate, viewModel.BookStatus);
            Assert.IsNull(viewModel.Users);
        }

        /// <summary>
        /// Scenario: Test "UpdateBookReadingLock" method to update book reading lock data.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void UpdateBookReadingLockTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            var bookReadingLock = new BookReadingLock
            {
                Source = "Het Nederlands strafprocesrecht DIGIBIEB",
                UserId = 1
            };
            _mockBookReadingLockService.Expect(x => x.Update(bookReadingLock)).Return(BookStatus.NoLicense).IgnoreArguments();

            // Act
            var actual = _target.UpdateBookReadingLock("Het Nederlands strafprocesrecht DIGIBIEB") as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test "UpdateBookReadingLock" method to updte method with null object request.
        /// Expectation: Result should be bad request
        /// </summary>
        [TestMethod]
        public void UpdateBookReadingLockWithNullRequestTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            _mockBookReadingLockService.Expect(x => x.Update(null)).Return(string.Empty).IgnoreArguments();

            // Act
            var actual = _target.UpdateBookReadingLock("Het Nederlands strafprocesrecht DIGIBIEB") as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test "UpdateBookReadingLock" method to update method for unauthorized user.
        /// Expectation: Result should be unauthorized status.
        /// </summary>
        [TestMethod]
        public void UpdateBookReadingLockForUnauthorizedUserTest()
        {
            //Arrange
            SessionManager.UserId = null;

            // Act
            var actual = _target.UpdateBookReadingLock("Het Nederlands strafprocesrecht DIGIBIEB") as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.Unauthorized, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test "UpdateBookReadingLock" method to update method for unauthorized user and return url check.
        /// Expectation: Result should be unauthorized status.
        /// </summary>
        [TestMethod]
        public void UpdateBookReadingLockForUnauthorizedTest()
        {
            //Arrange
            SessionManager.UserId = null;
            var context = MockRepository.GenerateMock<HttpContextBase>();
            var request = MockRepository.GenerateMock<HttpRequestBase>();
            request.Expect(r => r.UrlReferrer).Return(new Uri("https://localhost/LIWeb/documents?treesource=Bouwrecht+in+kort+bestek+-+druk%3a+9+-+2016&isdigibieb=1")).Repeat.AtLeastOnce();

            // Act
            var actual = _target.UpdateBookReadingLock("Het Nederlands strafprocesrecht DIGIBIEB") as HttpStatusCodeResult;

            //Assert
            context.Expect(c => c.Request).Return(request).Repeat.Any();
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.Unauthorized, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test "LoadReleaseBookLock" method to load release book reading lock lightbox.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadReleaseBookLockTest()
        {
            // Act
            var actual = _target.LoadReleaseBookLock("Het Nederlands strafprocesrecht DIGIBIEB") as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("Het Nederlands strafprocesrecht DIGIBIEB", viewModel);
        }

        /// <summary>
        /// Scenario: Test "ReleaseBookLock" method to release book reading lock.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void ReleaseBookLockTest()
        {
            //Arrange
            var bookReadingLock = new BookReadingLock
            {
                Source = "Het Nederlands strafprocesrecht DIGIBIEB",
                UserId = 1
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            _mockBookReadingLockService.Expect(x => x.Delete(bookReadingLock)).Return(true).IgnoreArguments();

            // Act
            var actual = _target.ReleaseBookLock("Het Nederlands strafprocesrecht DIGIBIEB") as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test "ReleaseBookLock" method without login.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void ReleaseBookLockWithoutLogOnTest()
        {
            // Act
            var actual = _target.ReleaseBookLock("Het Nederlands strafprocesrecht DIGIBIEB") as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNull(actual.Data, "Data should not be null");
        }

        /// <summary>
        /// Scenario: Test "PerformScopedSearch" method to get scoped search results.
        /// Expectation: Result should not be null, returns search results.
        /// </summary>
        [TestMethod]
        public void PerformScopedSearchTest()
        {
            //Arrange
            var scopedSearcherRequestViewModel = new ScopedSearcherRequestViewModel
            {
                SearchText = "druk",
                Source = "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017",
                UserId = 1
            };
            var request = new ScopedSearcherRequest
            {
                SearchText = "druk",
                Source = "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017",
                UserId = 1
            };
            _mockScopedSearcherService.Expect(x => x.Execute(request)).Return(ScopedSearcherResult).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionFixationValidator.SetToken(MockHttpContextBase);

            // Act
            var actual = _target.PerformScopedSearch(scopedSearcherRequestViewModel);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ICollection<ScopedSearcherResultViewModel>;
            Assert.IsNotNull(model);
            Assert.AreEqual(5, model.Count);
            Assert.AreEqual("14340721", model.ElementAt(0).DocumentId);
            Assert.AreEqual(1, model.ElementAt(0).PageNo);
            Assert.AreEqual("De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Cover", model.ElementAt(0).TitleText);
            Assert.AreEqual("14340722", model.ElementAt(1).DocumentId);
            Assert.AreEqual(8, model.ElementAt(1).PageNo);
            Assert.AreEqual("De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Inhoudsopgave", model.ElementAt(1).TitleText);
        }

        /// <summary>
        /// Scenario: Test "PerformScopedSearch" method to get scoped search results.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void PerformScopedSearchWithNullRequestTest()
        {
            // Act
            var actual = _target.PerformScopedSearch(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Data);
        }

        /// <summary>
        /// Scenario: Test "GetHighlightTerms" method to get highlight terms.
        /// Expectation: Result should not be null, returns highlight terms.
        /// </summary>
        [TestMethod]
        public void GetHighlightTermsTest()
        {
            //Arrange
            var scopedSearcherRequestViewModel = new ScopedSearcherRequestViewModel
            {
                SearchText = "druk",
                Source = "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017",
                UserId = 1
            };
            var request = new ScopedSearcherRequest
            {
                SearchText = "druk",
                Source = "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017",
                UserId = 1
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            _mockScopedSearcherService.Expect(x => x.GetHighlightTerms(request)).Return(HighlightTerms).IgnoreArguments();

            // Act
            var actual = _target.GetHighlightTerms(scopedSearcherRequestViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ICollection<string>;
            Assert.IsNotNull(model);
            Assert.AreEqual(2, model.Count);
            Assert.AreEqual("druk", model.ElementAt(0));
            Assert.AreEqual("drukken", model.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test "GetHighlightTerms" method to get highlight terms.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetHighlightTermsWithNullRequestTest()
        {
            // Act
            var actual = _target.GetHighlightTerms(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Data);
        }

        /// <summary>
        /// Scenario: Test Index action with valid navigator link
        /// Expectation: Result should not be null and user redirect to navigator page
        /// </summary>
        [TestMethod]
        public void IndexWithValidNavigatorLinkTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                Url = "https://navigator.nl/bwb/BWBR0041875?artikel=C36625231",
                SpecialFeature = SpecialFeatureLinkType.LawNavigator,
                UrlChecksum = "354327440ad63c03046252a777a217236db6cd88e688f9797d9216f18591932b703b2bbe17b097dc50ab22e0de4835e08e33e9ada9568917855a3aa6d83e8dbc"
            };
            const string expectedUrl = "https://navigator.nl/bwb/BWBR0041875?artikel=C36625231&idp=LegalIntelligence";
            string actualPresentationType = null;
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseForNavigator).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).IgnoreArguments().Callback((DocumentOpenRequest documentOpenRequest, string searchFrom, string searchText) =>
            {
                actualPresentationType = documentOpenRequest.PresentationType;
                return true;
            }).Return(TestData.DocumentOpenServiceResponseDataRedirectNavigatorWebsite);
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedUrl, actual.Url);
            Assert.AreEqual(PresentationType.InView, actualPresentationType);
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test Index action with invalid navigator link
        /// Expectation:  It should throw an exception
        /// </summary>
        [TestMethod]
        public void IndexWithinValidNavigatorLinkTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                Url = "https://www.navigator.nl/#/document/id021e1e521d4e4f93af20df6f36d47157?idp=LegalIntelligence",
                UrlChecksum = "9BF5405EAC116C60C53278CEBFB3D2B0E62ACBC0"
            };
            const string expectedUrl = "~/AppError?type=InvalidQueryStringValue";
            //Act
            var actual = _target.Index(request) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse(actual.Permanent);
            Assert.AreEqual(expectedUrl, actual.Url);
        }

        /// <summary>
        /// Scenario: Test Index action with invalid Url checksum
        /// Expectation:  It should throw an exception
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "CheckSum")]
        [TestMethod]
        public void IndexWithinValidUrlCheckSumTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                Url = "https://navigator.nl/bwb/BWBR0002226?artikel=19",
                UrlChecksum = "9BF5405EAC116C65320C78CEBFB3D2B0E62ACBC0"
            };
            const string expectedUrl = "~/AppError?type=InvalidQueryStringValue";
            //Act
            var actual = _target.Index(request) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse(actual.Permanent);
            Assert.AreEqual(expectedUrl, actual.Url);
        }

        /// <summary>
        /// Scenario: Test "AddRemoveDocumentBookmark" method to add/remove document bookmark record with null request object.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void AddRemoveDocumentBookmarkWithNullRequestTest()
        {
            // Act
            var actual = _target.AddRemoveDocumentBookmark(null);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ICollection<DocumentBookmarkViewModel>;
            Assert.IsNull(model);
        }

        /// <summary>
        /// Scenario: Test "AddRemoveDocumentBookmark" method to add document bookmark record.
        /// Expectation: Result should not be null, returns document bookmarks.
        /// </summary>
        [TestMethod]
        public void AddRemoveDocumentBookmarkTest()
        {
            //Arrange
            var request = new DocumentBookmarkRequest
            {
                SourceId = 21721917,
                PageNumber = 10,
                Name = "INHOUDSOPGAVE",
                IsAdd = true
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            _mockDocumentBookmarkService.Expect(x => x.Add(new DocumentBookmark())).IgnoreArguments();
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.Source)).Return(DocumentBookmarks).IgnoreArguments();

            // Act
            var actual = _target.AddRemoveDocumentBookmark(request);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ICollection<DocumentBookmarkViewModel>;
            Assert.IsNotNull(model);
            Assert.AreEqual(2, model.Count);
            Assert.AreEqual("INHOUDSOPGAVE", model.ElementAt(0).Name);
            Assert.AreEqual(112283, model.ElementAt(0).SourceId);
            Assert.AreEqual(10, model.ElementAt(0).PageNumber);
            Assert.AreEqual("Pagina 12", model.ElementAt(1).Name);
            Assert.AreEqual(112283, model.ElementAt(1).SourceId);
            Assert.AreEqual(12, model.ElementAt(1).PageNumber);
        }

        /// <summary>
        /// Scenario: Test "AddRemoveDocumentBookmark" method to remove document bookmark record.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void RemoveDocumentBookmarkTest()
        {
            //Arrange
            var request = new DocumentBookmarkRequest
            {
                SourceId = 21721917,
                PageNumber = 10,
                Name = "Cover",
                IsAdd = false
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            _mockDocumentBookmarkService.Expect(x => x.Delete(new RemoveDocumentBookmark())).IgnoreArguments();
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.Source)).Return(DocumentBookmarks).IgnoreArguments();

            // Act
            var actual = _target.AddRemoveDocumentBookmark(request);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ICollection<DocumentBookmarkViewModel>;
            Assert.IsNotNull(model);
            Assert.AreEqual(2, model.Count);
            Assert.AreEqual("INHOUDSOPGAVE", model.ElementAt(0).Name);
            Assert.AreEqual(112283, model.ElementAt(0).SourceId);
            Assert.AreEqual(10, model.ElementAt(0).PageNumber);
            Assert.AreEqual("Pagina 12", model.ElementAt(1).Name);
            Assert.AreEqual(112283, model.ElementAt(1).SourceId);
            Assert.AreEqual(12, model.ElementAt(1).PageNumber);
        }

        /// <summary>
        /// Scenario: Test "UpdateBookmarkNameTest" method to update bookmark name.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void UpdateBookmarkNameTest()
        {
            //Arrange
            var request = new DocumentBookmarkRequest
            {
                SourceId = 21721917,
                PageNumber = 10,
                Name = "INHOUDSOPGAVE",
                IsAdd = false,
                Id = 256
            };
            var bookmarkRequest = new DocumentBookmark
            {
                SourceId = 3233232,
                Name = "Bookmark Name",
                Id = 56,
                UserId = 5,
                PageNumber = 10
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            _mockDocumentBookmarkService.Expect(x => x.UpdateBookmarkName(bookmarkRequest));
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.Source)).Return(RenamedDocumentBookmarks).IgnoreArguments();

            // Act
            var actual = _target.AddRemoveDocumentBookmark(request);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ICollection<DocumentBookmarkViewModel>;
            Assert.IsNotNull(model);
            Assert.AreEqual(2, model.Count);
            Assert.AreEqual("Bookmark Name", model.ElementAt(0).Name);
            Assert.AreEqual(3233232, model.ElementAt(0).SourceId);
            Assert.AreEqual(10, model.ElementAt(0).PageNumber);
            Assert.AreEqual("Pagina 12", model.ElementAt(1).Name);
            Assert.AreEqual(112283, model.ElementAt(1).SourceId);
            Assert.AreEqual(12, model.ElementAt(1).PageNumber);
        }

        /// <summary>
        /// Scenario: Test "Index" Method with pass requestid for log on solr with basic search.
        /// Expectation: Result should not be null and return document
        /// </summary>
        [TestMethod]
        public void DocumentOpenWithLoggingRequestIdTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                SearchText = "recht",
                OpenFrom = SearchType.Basic,
                DocumentIndex = 1,
                DocumentId = "11482283",
                RequestId = "a279a637-cbbc-4abd-a054-35939ffff2f8"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsTrue(viewModel.ShowLocalPresentation);
        }

        /// <summary>
        /// Scenario: When user request to open document and fall back is set to false.
        /// Expectation: Result should not be null and return true.
        /// </summary>
        [TestMethod]
        public void ExecuteFallbackFalseTest()
        {
            //Arrange
            var documentRequest = new DocumentRequest
            {
                WithoutFallback = true
            };
            const bool isBook = false;
            var checkFallbackResponse = new FallbackStatusResponse();

            //Act
            var pt = new PrivateType(typeof(DocumentsController));
            var actual = pt.InvokeStatic("ExecuteFallback", new object[] { documentRequest, checkFallbackResponse, isBook }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: When user request for book to be open in local presentation and browse mode is on and fallback set to false.
        /// Expectation: Result should not be null and return false.
        /// </summary>
        [TestMethod]
        public void GetReadViewStatusFalseTest()
        {
            //Arrange
            const bool isBrowseMode = true;
            const bool isBook = true;
            const bool isLocalPresentationCall = true;
            const bool isFallbackOn = false;

            //Act
            var pt = new PrivateType(typeof(DocumentsController));
            var actual = pt.InvokeStatic("GetReadViewStatus", new object[] { isBook, isBrowseMode, isFallbackOn, isLocalPresentationCall }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: When user request for book to be open in local presentation and browse mode is off and fallback set to false.
        /// Expectation: Result should not be null and return true.
        /// </summary>
        [TestMethod]
        public void GetReadViewStatusTrueTest()
        {
            //Arrange
            const bool isBook = true;
            const bool isLocalPresentationCall = true;
            const bool isFallbackOn = false;

            //Act
            var pt = new PrivateType(typeof(DocumentsController));
            var actual = pt.InvokeStatic("GetReadViewStatus", new object[] { isBook, null, isFallbackOn, isLocalPresentationCall }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue((bool)actual);
        }

        /// <summary>
        /// Scenario: When user request for opening of document and document is unable to open and some error occur.
        /// Expectation: Result should not be null and redirect to the url on error.
        /// </summary>
        [TestMethod]
        public void GetDocumentRedirectToUrlTest()
        {
            //Arrange
            var redirectToUrl = "http://www.legalintelligence.com";
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse { RedirectUrlOnError = redirectToUrl }).IgnoreArguments();

            //Act
            var privateObject = new PrivateObject(_target);
            var actual = privateObject.Invoke("GetDocument", new object[] { new DocumentRequest(), new DocumentOpenRequest(), new DocumentOpenParameter() }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            var redirectResult = actual as RedirectResult;
            Assert.IsNotNull(redirectResult);
            Assert.IsFalse(redirectResult.Permanent);
            Assert.AreEqual(redirectToUrl, redirectResult.Url);
        }

        /// <summary>
        /// Scenario: When user request for opening of document and document is unable to open.
        /// Expectation: Result should not be null and UnableToOpenDocument error message.
        /// </summary>
        [TestMethod]
        public void GetDocumentUnableToOpenDocumentTest()
        {
            //Arrange
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse()).IgnoreArguments();

            //Act
            var privateObject = new PrivateObject(_target);
            var actual = privateObject.Invoke("GetDocument", new object[] { new DocumentRequest(), new DocumentOpenRequest(), new DocumentOpenParameter() }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            var viewResult = actual as ViewResult;
            Assert.IsNotNull(viewResult);
            var viewModel = viewResult.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(TextResources.DocumentOpenUnableToOpenDocumentMessage, viewModel.FrontEndActionMessageViewModel.Message);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test Index action with logon user for catalog content presentation from admin page
        /// Expectation: Result should not be null and content should shown
        /// </summary>
        [TestMethod]
        public void CatalogContentPresentationFromAdminTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                FromPublicPage = true
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            SessionManager.UserRoles = new List<string> { UserRole.LegalIntelligenceAdministrator, UserRole.LibraryCatalogAdministrator, UserRole.LibraryCatalogPublicPageAdministrator };
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.CatalogDocumentOpenFallbackStatus).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            _mockLibraryCatalogService.Expect(x => x.GetCatalogDocumentDetailsById("23", 5, 5)).Return(LibraryCatalogDocumentResponse).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(viewModel.CatalogDocumentViewModel.FromPublicPage, "ShowLocalPresentation should true");
            Assert.AreEqual(2, viewModel.CatalogDocumentViewModel.LibraryCatalog.LawAreas.Count);
            Assert.AreEqual("Construction law", viewModel.CatalogDocumentViewModel.LibraryCatalog.LawArea);
            Assert.AreEqual("Topic1, Topic2", viewModel.CatalogDocumentViewModel.LibraryCatalog.Topic);
        }

        /// <summary>
        /// Scenario: Test Index action when catalog is not exist
        /// Expectation: Result should be same as expected
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CatalogContentPresentationWhenCatalogNotExistTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                FromPublicPage = true
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            SessionManager.UserRoles = new List<string> { UserRole.LegalIntelligenceAdministrator, UserRole.LibraryCatalogAdministrator, UserRole.LibraryCatalogPublicPageAdministrator };
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var mockResponse = MockRepository.GenerateStub<HttpResponseBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "10.0.2.33" } };
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/LIWeb/documents/11482283", UriKind.Absolute));
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            context.Stub(x => x.Request).Return(mockRequest);
            context.Stub(x => x.Response).Return(mockResponse);
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.CatalogDocumentOpenFallbackStatus).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            _mockLibraryCatalogService.Expect(x => x.GetCatalogDocumentDetailsById("23", 5, 5)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test LogUsageForDocumentAccess method for Logs of the document access.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void LogUsageForDocumentAccessTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            const string documentId = "109909";
            var request = new DocumentViewLoggerRequest
            {
                UserId = TestUserData.UserId,
                DocumentId = documentId
            };
            _mockDocumentViewLoggerService.Expect(x => x.DocumentViewLogUsage(request)).IgnoreArguments();

            //Act
            var actual = _target.LogUsage(documentId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue((bool)actual.Data);
            _mockDocumentInformationServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test LogUsageForDocumentAccess method for Logs of the document access with empty document identifier test.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void LogUsageForDocumentAccessWithEmptyDocumentIdTest()
        {
            //Act
            var actual = _target.LogUsage("") as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test Index action with clear digibieb cache.
        /// Expectation: Digibieb cache should be cleared.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        [TestMethod]
        public void IndexWithClearDigibiebCacheWithLIAdminRoleTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                OpenFrom = SearchType.DocumentBrowserWithBron,
                Sources = new List<string> { "NJ" },
                TreeSource = "Sociaal Memo juli 2018",
                IsDigibieb = "1",
                PageNumber = 10,
                ClearCache = true
            };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            SessionManager.LogVisitedDocumentAndSource = true;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentBySource("Sociaal Memo juli 2018")).Return(GetDocumentDetail()).IgnoreArguments();
            _mockUserLevelAccessRightService.Expect(x => x.HasAccessBasedOnUserLevel(TestUserData.UserId, "Het Nederlands strafprocesrecht DIGIBIEB")).Return(false);
            _mockBookReadingLockService.Expect(x => x.GetBookLockStatus("Het Nederlands strafprocesrecht DIGIBIEB", 1)).Return(BookStatus.Success).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetUserProfile(1)).Return(UserProfileResponse).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentChapterDetailBySource(request.TreeSource, 1)).Return(DocumentChapterDetails).IgnoreArguments();
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.DocumentId)).Return(DocumentBookmarks).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.ClearDigibiebCache(request.DocumentId, request.SubSiteCode));

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as PdfContentViewerModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual("20354280", viewModel.DocumentId);
            Assert.AreEqual("Sociaal Memo juli 2018", viewModel.TitleText);
            Assert.AreEqual(BookStatus.Success, viewModel.BookStatus);
            Assert.AreEqual(0, viewModel.HighlightTerms.Count);
            Assert.AreEqual("GTL", viewModel.CompanyName);
            Assert.AreEqual("Harshad Rathod", viewModel.UserName);
            Assert.AreEqual(10, viewModel.PageNumber);
            Assert.IsTrue(viewModel.ShowBookmarkPane);
            Assert.IsNotNull(viewModel.Password);
            Assert.IsNotNull(viewModel.Bookmarks);
            var bookmarks = viewModel.Bookmarks;
            Assert.AreEqual("INHOUDSOPGAVE", bookmarks.ElementAt(0).Name);
            Assert.AreEqual(112283, bookmarks.ElementAt(0).SourceId);
            Assert.AreEqual(10, bookmarks.ElementAt(0).PageNumber);
            Assert.AreEqual("Pagina 12", bookmarks.ElementAt(1).Name);
            Assert.AreEqual(112283, bookmarks.ElementAt(1).SourceId);
            Assert.AreEqual(12, bookmarks.ElementAt(1).PageNumber);
            Assert.AreEqual("Wolters Kluwer", viewModel.Publisher);
            Assert.AreEqual("2019", viewModel.PublicationYear);
            Assert.AreEqual("Thomas, R.L.; Warendorf, H.C.S.", viewModel.Authors);
        }

        /// <summary>
        /// Scenario: Test Index action with clear digibieb cache.
        /// Expectation: Digibieb cache should be cleared.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        [TestMethod]
        public void IndexWithClearDigibiebCacheWithLIDeveloperRoleTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                OpenFrom = SearchType.DocumentBrowserWithBron,
                Sources = new List<string> { "NJ" },
                TreeSource = "Sociaal Memo juli 2018",
                IsDigibieb = "1",
                PageNumber = 10,
                ClearCache = true
            };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceDeveloper });
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            SessionManager.LogVisitedDocumentAndSource = true;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentBySource("Sociaal Memo juli 2018")).Return(GetDocumentDetail()).IgnoreArguments();
            _mockUserLevelAccessRightService.Expect(x => x.HasAccessBasedOnUserLevel(TestUserData.UserId, "Het Nederlands strafprocesrecht DIGIBIEB")).Return(false);
            _mockBookReadingLockService.Expect(x => x.GetBookLockStatus("Het Nederlands strafprocesrecht DIGIBIEB", 1)).Return(BookStatus.Success).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetUserProfile(1)).Return(UserProfileResponse).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentChapterDetailBySource(request.TreeSource, 1)).Return(DocumentChapterDetails).IgnoreArguments();
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.DocumentId)).Return(DocumentBookmarks).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.ClearDigibiebCache(request.DocumentId, request.SubSiteCode));

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as PdfContentViewerModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual("20354280", viewModel.DocumentId);
            Assert.AreEqual("Sociaal Memo juli 2018", viewModel.TitleText);
            Assert.AreEqual(BookStatus.Success, viewModel.BookStatus);
            Assert.AreEqual(0, viewModel.HighlightTerms.Count);
            Assert.AreEqual("GTL", viewModel.CompanyName);
            Assert.AreEqual("Harshad Rathod", viewModel.UserName);
            Assert.AreEqual(10, viewModel.PageNumber);
            Assert.IsTrue(viewModel.ShowBookmarkPane);
            Assert.IsNotNull(viewModel.Password);
            Assert.IsNotNull(viewModel.Bookmarks);
            var bookmarks = viewModel.Bookmarks;
            Assert.AreEqual("INHOUDSOPGAVE", bookmarks.ElementAt(0).Name);
            Assert.AreEqual(112283, bookmarks.ElementAt(0).SourceId);
            Assert.AreEqual(10, bookmarks.ElementAt(0).PageNumber);
            Assert.AreEqual("Pagina 12", bookmarks.ElementAt(1).Name);
            Assert.AreEqual(112283, bookmarks.ElementAt(1).SourceId);
            Assert.AreEqual(12, bookmarks.ElementAt(1).PageNumber);
            Assert.AreEqual("Wolters Kluwer", viewModel.Publisher);
            Assert.AreEqual("2019", viewModel.PublicationYear);
            Assert.AreEqual("Thomas, R.L.; Warendorf, H.C.S.", viewModel.Authors);
        }

        /// <summary>
        /// Scenario: Test Index action with logon user for pdftron document chapter detail by source
        /// Expectation: Result should not be null and return the pdftron web-viewer view.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Tron")]
        [TestMethod]
        public void IndexForPdfTronDocumentChapterDetailBySourceTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                SearchText = "fiscaliteit"
            };

            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(DocumentOpenFallbackStatusResponseWithFallbackOnForDigibieb).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(DocumentOpenServiceResponsePdfTronDocumentData).IgnoreArguments();
            _mockUserLevelAccessRightService.Expect(x => x.HasAccessBasedOnUserLevel(TestUserData.UserId, "Het Nederlands strafprocesrecht DIGIBIEB")).Return(false);
            _mockBookReadingLockService.Expect(x => x.GetBookLockStatus("Een intrigerende fiscalist", 1)).Return(BookStatus.Success).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetUserProfile(1)).Return(UserProfileResponse).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentChapterDetailBySource("Een intrigerende fiscalist", 1)).Return(DocumentChapterDetails).IgnoreArguments();
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.DocumentId)).Return(DocumentBookmarks).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            _mockPublisherSsoService.Expect(x => x.GetPublisherSsoUrlDetails()).Return(PublisherSsoUrlDetails).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentBySource("Een intrigerende fiscalist")).Return(GetDocumentDetail()).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as PdfContentViewerModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual("11482283", viewModel.DocumentId);
            Assert.AreEqual("Een intrigerende fiscalist", viewModel.Source);
            Assert.AreEqual(2, viewModel.PageNumber);
            Assert.AreEqual("Een intrigerende fiscalist", viewModel.TitleText);
            Assert.AreEqual(BookStatus.Success, viewModel.BookStatus);
            Assert.IsNotNull(viewModel.HighlightTerms);
            Assert.AreEqual(2, viewModel.HighlightTerms.Count);
            Assert.AreEqual("fiscaliteit", viewModel.HighlightTerms.ElementAt(0));
            Assert.AreEqual("fiscaal", viewModel.HighlightTerms.ElementAt(1));
            Assert.AreEqual("GTL", viewModel.CompanyName);
            Assert.AreEqual("Harshad Rathod", viewModel.UserName);
            Assert.AreEqual(false, viewModel.ShowBookmarkPane);
            Assert.IsNotNull(viewModel.Password);
            Assert.IsNotNull(viewModel.Bookmarks);
            var documentChapterDetail = viewModel.DocumentChapterDetail;
            Assert.AreEqual("11482283", documentChapterDetail.ElementAt(0).DocumentId);
            Assert.AreEqual(0, documentChapterDetail.ElementAt(0).PageNo);
            Assert.AreEqual("11482284", documentChapterDetail.ElementAt(1).DocumentId);
            Assert.AreEqual(7, documentChapterDetail.ElementAt(1).PageNo);
            var bookmarks = viewModel.Bookmarks;
            Assert.AreEqual("INHOUDSOPGAVE", bookmarks.ElementAt(0).Name);
            Assert.AreEqual(112283, bookmarks.ElementAt(0).SourceId);
            Assert.AreEqual(10, bookmarks.ElementAt(0).PageNumber);
            Assert.AreEqual("Pagina 12", bookmarks.ElementAt(1).Name);
            Assert.AreEqual(112283, bookmarks.ElementAt(1).SourceId);
            Assert.AreEqual(12, bookmarks.ElementAt(1).PageNumber);
            Assert.AreEqual("idp=LegalIntelligence", viewModel.UrlParameters);
            Assert.AreEqual(2, viewModel.UrlPrefixes.Count);
            Assert.AreEqual("Wolters Kluwer", viewModel.Publisher);
            Assert.AreEqual("2019", viewModel.PublicationYear);
            Assert.AreEqual("Thomas, R.L.; Warendorf, H.C.S.", viewModel.Authors);
        }

        /// <summary>
        /// Scenario: Test Index action with allow library access code to user for pdftron document file
        /// Expectation: Result should not be null and return the pdftron web-viewer view.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Tron")]
        [TestMethod]
        public void IndexWithAllowLibraryBookAccessCodeToUserForPdfTronDocumentTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                SearchText = "fiscaliteit"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(DocumentOpenFallbackStatusResponseWithFallbackOnForDigibieb).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(DocumentOpenServiceResponsePdfTronDocumentData).IgnoreArguments();
            _mockUserLevelAccessRightService.Expect(x => x.HasAccessBasedOnUserLevel(TestUserData.UserId, "Een intrigerende fiscalist")).Return(true);
            _mockUserSettingService.Expect(x => x.GetUserProfile(1)).Return(UserProfileResponse).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentChapterDetailBySource("Een intrigerende fiscalist", 1)).Return(DocumentChapterDetails).IgnoreArguments();
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.DocumentId)).Return(DocumentBookmarks).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentBySource("Een intrigerende fiscalist")).Return(GetDocumentDetail()).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as PdfContentViewerModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual("11482283", viewModel.DocumentId);
            Assert.AreEqual("Een intrigerende fiscalist", viewModel.Source);
            Assert.AreEqual(2, viewModel.PageNumber);
            Assert.AreEqual(BookStatus.Success, viewModel.BookStatus);
            _mockBookReadingLockService.AssertWasNotCalled(x => x.GetBookLockStatus(Arg<string>.Is.Anything, Arg<int>.Is.Anything));
            Assert.AreEqual("Wolters Kluwer", viewModel.Publisher);
            Assert.AreEqual("2019", viewModel.PublicationYear);
            Assert.AreEqual("Thomas, R.L.; Warendorf, H.C.S.", viewModel.Authors);
        }

        /// <summary>
        /// Scenario: Test Index action with allow library book access code to user with digibieb source search.
        /// Expectation: Result should not be null and content should shown in pdftron viewer.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        [TestMethod]
        public void IndexWithAllowLibraryBookAccessCodeToUserWithSourceSearchForDigibiebTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                OpenFrom = SearchType.DocumentBrowserWithBron,
                Sources = new List<string> { "NJ" },
                TreeSource = "Sociaal Memo juli 2018",
                IsDigibieb = "1",
                PageNumber = 10
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            SessionManager.LogVisitedDocumentAndSource = true;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentBySource("Sociaal Memo juli 2018")).Return(GetDocumentDetail()).IgnoreArguments();
            _mockUserLevelAccessRightService.Expect(x => x.HasAccessBasedOnUserLevel(TestUserData.UserId, request.TreeSource)).Return(true);
            _mockUserSettingService.Expect(x => x.GetUserProfile(1)).Return(UserProfileResponse).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentChapterDetailBySource(request.TreeSource, 1)).Return(DocumentChapterDetails).IgnoreArguments();
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.DocumentId)).Return(DocumentBookmarks).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as PdfContentViewerModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual("20354280", viewModel.DocumentId);
            Assert.AreEqual("Sociaal Memo juli 2018", viewModel.TitleText);
            Assert.AreEqual(BookStatus.Success, viewModel.BookStatus);
            Assert.AreEqual(10, viewModel.PageNumber);
            Assert.IsTrue(viewModel.ShowBookmarkPane);
            Assert.AreEqual("Wolters Kluwer", viewModel.Publisher);
            Assert.AreEqual("2019", viewModel.PublicationYear);
            Assert.AreEqual("Thomas, R.L.; Warendorf, H.C.S.", viewModel.Authors);
            _mockBookReadingLockService.AssertWasNotCalled(x => x.GetBookLockStatus(Arg<string>.Is.Anything, Arg<int>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test Index action with allow print when non university user use pdftron document file
        /// Expectation: Result should not be null and return the pdftron web-viewer view.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Tron")]
        [TestMethod]
        public void IndexWithAllowPrintWhenNonUniversityUserForPdfTronDocumentTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                SearchText = "fiscaliteit"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(DocumentOpenFallbackStatusResponseWithFallbackOnForDigibieb).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(DocumentOpenServiceResponsePdfTronDocumentData).IgnoreArguments();
            _mockUserLevelAccessRightService.Expect(x => x.HasAccessBasedOnUserLevel(TestUserData.UserId, "Een intrigerende fiscalist")).Return(true);
            _mockUserSettingService.Expect(x => x.GetUserProfile(1)).Return(UserProfileResponse).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentChapterDetailBySource("Een intrigerende fiscalist", 1)).Return(DocumentChapterDetails).IgnoreArguments();
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.DocumentId)).Return(DocumentBookmarks).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentBySource("Een intrigerende fiscalist")).Return(GetDocumentDetail()).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as PdfContentViewerModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual("11482283", viewModel.DocumentId);
            Assert.AreEqual("Een intrigerende fiscalist", viewModel.Source);
            Assert.AreEqual(2, viewModel.PageNumber);
            Assert.AreEqual(BookStatus.Success, viewModel.BookStatus);
            Assert.IsFalse(viewModel.HidePrintOption);
            Assert.AreEqual("Wolters Kluwer", viewModel.Publisher);
            Assert.AreEqual("2019", viewModel.PublicationYear);
            Assert.AreEqual("Thomas, R.L.; Warendorf, H.C.S.", viewModel.Authors);
            _mockBookReadingLockService.AssertWasNotCalled(x => x.GetBookLockStatus(Arg<string>.Is.Anything, Arg<int>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test Index action with not allow print when university user use pdftron document file
        /// Expectation: Result should not be null and return the pdftron web-viewer view.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Tron")]
        [TestMethod]
        public void IndexWithNotAllowPrintWhenUniversityUserForPdfTronDocumentTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                SearchText = "fiscaliteit"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyType = CompanyType.University;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(DocumentOpenFallbackStatusResponseWithFallbackOnForDigibieb).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(DocumentOpenServiceResponsePdfTronDocumentData).IgnoreArguments();
            _mockUserLevelAccessRightService.Expect(x => x.HasAccessBasedOnUserLevel(TestUserData.UserId, "Een intrigerende fiscalist")).Return(true);
            _mockUserSettingService.Expect(x => x.GetUserProfile(1)).Return(UserProfileResponse).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentChapterDetailBySource("Een intrigerende fiscalist", 1)).Return(DocumentChapterDetails).IgnoreArguments();
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.DocumentId)).Return(DocumentBookmarks).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentBySource("Een intrigerende fiscalist")).Return(GetDocumentDetail()).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as PdfContentViewerModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual("11482283", viewModel.DocumentId);
            Assert.AreEqual("Een intrigerende fiscalist", viewModel.Source);
            Assert.AreEqual(2, viewModel.PageNumber);
            Assert.AreEqual(BookStatus.Success, viewModel.BookStatus);
            Assert.AreEqual("Wolters Kluwer", viewModel.Publisher);
            Assert.AreEqual("2019", viewModel.PublicationYear);
            Assert.AreEqual("Thomas, R.L.; Warendorf, H.C.S.", viewModel.Authors);
            _mockBookReadingLockService.AssertWasNotCalled(x => x.GetBookLockStatus(Arg<string>.Is.Anything, Arg<int>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test Index action with allow print when non university user use with digibieb source search.
        /// Expectation: Result should not be null and content should shown in pdftron viewer.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        [TestMethod]
        public void IndexWithAllowPrintWhenNonUniversityUserWithSourceSearchForDigibiebTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                OpenFrom = SearchType.DocumentBrowserWithBron,
                Sources = new List<string> { "NJ" },
                TreeSource = "Sociaal Memo juli 2018",
                IsDigibieb = "1",
                PageNumber = 10
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.CompanyType = CompanyType.Regular;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            SessionManager.LogVisitedDocumentAndSource = true;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentBySource("Sociaal Memo juli 2018")).Return(GetDocumentDetail()).IgnoreArguments();
            _mockUserLevelAccessRightService.Expect(x => x.HasAccessBasedOnUserLevel(TestUserData.UserId, request.TreeSource)).Return(true);
            _mockUserSettingService.Expect(x => x.GetUserProfile(1)).Return(UserProfileResponse).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentChapterDetailBySource(request.TreeSource, 1)).Return(DocumentChapterDetails).IgnoreArguments();
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.DocumentId)).Return(DocumentBookmarks).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as PdfContentViewerModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual("20354280", viewModel.DocumentId);
            Assert.AreEqual("Sociaal Memo juli 2018", viewModel.TitleText);
            Assert.AreEqual(BookStatus.Success, viewModel.BookStatus);
            Assert.AreEqual(10, viewModel.PageNumber);
            Assert.IsTrue(viewModel.ShowBookmarkPane);
            Assert.IsFalse(viewModel.HidePrintOption);
            Assert.AreEqual("Wolters Kluwer", viewModel.Publisher);
            Assert.AreEqual("2019", viewModel.PublicationYear);
            Assert.AreEqual("Thomas, R.L.; Warendorf, H.C.S.", viewModel.Authors);
            _mockBookReadingLockService.AssertWasNotCalled(x => x.GetBookLockStatus(Arg<string>.Is.Anything, Arg<int>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test Index action with not allow print when university user use with digibieb source search.
        /// Expectation: Result should not be null and content should shown in pdftron viewer.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        [TestMethod]
        public void IndexWithNotAllowPrintWhenUniversityUserWithSourceSearchForDigibiebTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                OpenFrom = SearchType.DocumentBrowserWithBron,
                Sources = new List<string> { "NJ" },
                TreeSource = "Sociaal Memo juli 2018",
                IsDigibieb = "1",
                PageNumber = 10
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.CompanyType = CompanyType.University;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            SessionManager.LogVisitedDocumentAndSource = true;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentBySource("Sociaal Memo juli 2018")).Return(GetDocumentDetail()).IgnoreArguments();
            _mockUserLevelAccessRightService.Expect(x => x.HasAccessBasedOnUserLevel(TestUserData.UserId, request.TreeSource)).Return(true);
            _mockUserSettingService.Expect(x => x.GetUserProfile(1)).Return(UserProfileResponse).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentChapterDetailBySource(request.TreeSource, 1)).Return(DocumentChapterDetails).IgnoreArguments();
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.DocumentId)).Return(DocumentBookmarks).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as PdfContentViewerModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual("20354280", viewModel.DocumentId);
            Assert.AreEqual("Sociaal Memo juli 2018", viewModel.TitleText);
            Assert.AreEqual(BookStatus.Success, viewModel.BookStatus);
            Assert.AreEqual(10, viewModel.PageNumber);
            Assert.IsTrue(viewModel.ShowBookmarkPane);
            Assert.IsTrue(viewModel.HidePrintOption);
            Assert.AreEqual("Wolters Kluwer", viewModel.Publisher);
            Assert.AreEqual("2019", viewModel.PublicationYear);
            Assert.AreEqual("Thomas, R.L.; Warendorf, H.C.S.", viewModel.Authors);
            _mockBookReadingLockService.AssertWasNotCalled(x => x.GetBookLockStatus(Arg<string>.Is.Anything, Arg<int>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test Index action with logon user to view document with no source id.
        /// Expectation: Result should not be null and should shown error message.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        [TestMethod]
        public void IndexWithSourceSearchForDigibiebWithNoSourceIdTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                OpenFrom = SearchType.DocumentBrowserWithBron,
                Sources = new List<string> { "NJ" },
                TreeSource = "Sociaal Memo juli 2018 DIGIBIEB",
                IsDigibieb = "1",
                PageNumber = 10
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            SessionManager.LogVisitedDocumentAndSource = true;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentBySource("Sociaal Memo juli 2018 DIGIBIEB")).Return(new DocumentResponse()).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetUserProfile(1)).Return(UserProfileResponse).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentChapterDetailBySource(request.TreeSource, 1)).Return(DocumentChapterDetails).IgnoreArguments();
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.DocumentId)).Return(null).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as PdfContentViewerModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNull(viewModel.SourceId);
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.DocumentOpenDocumentNotFoundMessage, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test "SaveDocumentAnnotation" action method to save document annotation of li library content highlighted with source with signed-in user test.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationTest()
        {
            //Arrange
            var request = new DocumentAnnotationRequest
            {
                SourceId = 107045,
                Version = "8.8.0",
                Xfdf = "<?xml version=\"1.0\" encoding=\"UTF-8\" ?><xfdf xmlns=\"http://ns.adobe.com/xfdf/\" xml:space=\"preserve\"><fields><field name=\"ACombo\"><value>Red</value></field></fields><annots><square subject=\"Rectangle\" page=\"0\" rect=\"306.01,744.85,408.98,775.94\" flags=\"print\" name=\"447c49b7-5e50-4b13-adc8-c291102466e6\" title=\"Guest\" date=\"D:20171226120150-08'00'\" color=\"#000000\" width=\"5\" creationdate=\"D:20171226120147-08'00'\"><popup flags=\"print,nozoom,norotate\" page=\"0\" rect=\"0,767,112.5,842\" open=\"no\"/></square></annots></xfdf>"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            _mockDocumentAnnotationService.Expect(x => x.SaveDocumentAnnotation(request)).Return(true).IgnoreArguments();

            //Act
            var actual = _target.SaveDocumentAnnotation(DocumentAnnotationViewModel);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test "SaveDocumentAnnotation" action method with null request
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationWithNullRequestTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.SaveDocumentAnnotation(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test "SaveDocumentAnnotation" action method without source id request
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationWithoutSourceIdTest()
        {
            //Arrange
            DocumentAnnotationViewModel.SourceId = 0;
            SessionManager.UserId = TestUserData.UserId;
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.SaveDocumentAnnotation(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentAnnotation" action method to get xfdf string to highlighted content in li library when feature enable test.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentAnnotationTest()
        {
            //Arrange
            const int sourceId = 107045;
            const string xfdf = "<?xml version=\"1.0\" encoding=\"UTF-8\" ?><xfdf xmlns=\"http://ns.adobe.com/xfdf/\" xml:space=\"preserve\"><fields><field name=\"ACombo\"><value>Red</value></field></fields><annots><square subject=\"Rectangle\" page=\"0\" rect=\"306.01,744.85,408.98,775.94\" flags=\"print\" name=\"447c49b7-5e50-4b13-adc8-c291102466e6\" title=\"Guest\" date=\"D:20171226120150-08'00'\" color=\"#000000\" width=\"5\" creationdate=\"D:20171226120147-08'00'\"><popup flags=\"print,nozoom,norotate\" page=\"0\" rect=\"0,767,112.5,842\" open=\"no\"/></square></annots></xfdf>";
            SessionManager.UserId = TestUserData.UserId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            _mockDocumentAnnotationService.Expect(x => x.GetDocumentAnnotation(sourceId, TestUserData.UserId)).Return(xfdf).IgnoreArguments();

            //Act
            var actual = _target.GetDocumentAnnotation(sourceId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(xfdf, actual.Data);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentAnnotation" action method without source identifier test
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentAnnotationWithoutSourceIdTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.GetDocumentAnnotation(0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Data);
        }

        /// <summary>
        /// Scenario: Test Index action with pdftron document to show bookmark panel
        /// Expectation: Result should match with expectation
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Tron")]
        [TestMethod]
        public void IndexWithPdfTronDocumentToShowBookmarkPanelTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                SearchText = "fiscaliteit",
                PageNumber = 2
            };

            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(DocumentOpenFallbackStatusResponseWithFallbackOnForDigibieb).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(DocumentOpenServiceResponsePdfTronDocumentData).IgnoreArguments();
            _mockUserLevelAccessRightService.Expect(x => x.HasAccessBasedOnUserLevel(TestUserData.UserId, "Een intrigerende fiscalist")).Return(false);
            _mockBookReadingLockService.Expect(x => x.GetBookLockStatus("Een intrigerende fiscalist", 1)).Return(BookStatus.Success).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetUserProfile(1)).Return(UserProfileResponse).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentChapterDetailBySource("Een intrigerende fiscalist", 1)).Return(DocumentChapterDetails).IgnoreArguments();
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.DocumentId)).Return(DocumentBookmarks).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentBySource("Een intrigerende fiscalist")).Return(GetDocumentDetail()).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as PdfContentViewerModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("11482283", viewModel.DocumentId);
            Assert.AreEqual("Een intrigerende fiscalist", viewModel.Source);
            Assert.AreEqual(2, viewModel.PageNumber);
            Assert.IsTrue(viewModel.ShowBookmarkPane);
            Assert.AreEqual(BookStatus.Success, viewModel.BookStatus);
            Assert.IsNotNull(viewModel.Bookmarks);
            var bookmarks = viewModel.Bookmarks;
            Assert.AreEqual("INHOUDSOPGAVE", bookmarks.ElementAt(0).Name);
            Assert.AreEqual(112283, bookmarks.ElementAt(0).SourceId);
            Assert.AreEqual(10, bookmarks.ElementAt(0).PageNumber);
            Assert.AreEqual("Pagina 12", bookmarks.ElementAt(1).Name);
            Assert.AreEqual(112283, bookmarks.ElementAt(1).SourceId);
            Assert.AreEqual(12, bookmarks.ElementAt(1).PageNumber);
            Assert.AreEqual("Wolters Kluwer", viewModel.Publisher);
            Assert.AreEqual("2019", viewModel.PublicationYear);
            Assert.AreEqual("Thomas, R.L.; Warendorf, H.C.S.", viewModel.Authors);
        }

        /// <summary>
        /// Scenario: Test Index action with not allow print for PDF document when alumni company user.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void IndexWithNotAllowPrintForPdfDocumentWhenAlumniCompanyUserTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                SearchText = "fiscaliteit"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyType = CompanyType.Alumni;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(DocumentOpenFallbackStatusResponseWithFallbackOnForDigibieb).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(DocumentOpenServiceResponsePdfTronDocumentData).IgnoreArguments();
            _mockUserLevelAccessRightService.Expect(x => x.HasAccessBasedOnUserLevel(TestUserData.UserId, "Een intrigerende fiscalist")).Return(true);
            _mockUserSettingService.Expect(x => x.GetUserProfile(1)).Return(UserProfileResponse).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentChapterDetailBySource("Een intrigerende fiscalist", 1)).Return(DocumentChapterDetails).IgnoreArguments();
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.DocumentId)).Return(DocumentBookmarks).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentBySource("Een intrigerende fiscalist")).Return(GetDocumentDetail()).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as PdfContentViewerModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual("11482283", viewModel.DocumentId);
            Assert.AreEqual("Een intrigerende fiscalist", viewModel.Source);
            Assert.AreEqual(2, viewModel.PageNumber);
            Assert.AreEqual(BookStatus.Success, viewModel.BookStatus);
            Assert.IsTrue(viewModel.HidePrintOption);
            Assert.AreEqual("Wolters Kluwer", viewModel.Publisher);
            Assert.AreEqual("2019", viewModel.PublicationYear);
            Assert.AreEqual("Thomas, R.L.; Warendorf, H.C.S.", viewModel.Authors);
            _mockBookReadingLockService.AssertWasNotCalled(x => x.GetBookLockStatus(Arg<string>.Is.Anything, Arg<int>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test Print method
        /// Expectation: Result should be partial view
        /// </summary>
        [TestMethod]
        public void PrintTest()
        {
            //Act
            var actual = _target.Print() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test GetCatalogDocumentCoverImage method
        /// Expectation: Result should be file content
        /// </summary>
        [TestMethod]
        public void GetCatalogDocumentCoverImageTest()
        {
            //Arrange
            const long catalogId = 1;
            _mockLibraryCatalogService.Expect(x => x.GetCatalogDocumentCoverImage(1)).Return("a.png").IgnoreArguments();
            MockFileWrapper.Expect(x => x.Exists(string.Empty)).Return(true).IgnoreArguments();
            MockFileWrapper.Expect(x => x.ReadAllBytes(string.Empty)).Return(new byte[] { 1, 2, 3 }).IgnoreArguments();

            //Act
            var actual = _target.GetCatalogDocumentCoverImage(catalogId) as FileContentResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test GetCatalogDocumentCoverImage method with invalid ID
        /// Expectation: Result should be file content
        /// </summary>
        [TestMethod]
        public void GetCatalogDocumentCoverImageWithInvalidIdTest()
        {
            //Arrange
            const long catalogId = 0;

            //Act
            var actual = _target.GetCatalogDocumentCoverImage(catalogId) as FileContentResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test UpdateBorrowStatus method
        /// Expectation: Result should be JSON result with data
        /// </summary>
        [TestMethod]
        public void UpdateBorrowStatusTest()
        {
            //Arrange
            var request = new LibraryCatalogBorrowRequestViewModel
            {
                Id = 1,
                DocumentId = "1"
            };
            _mockLibraryCatalogService.Expect(x => x.UpdateBorrowStatus(new LibraryCatalogBorrowRequest())).Return(new LibraryCatalogBorrowResponse { Status = ResponseStatus.Success }).IgnoreArguments();

            //Act
            var actual = _target.UpdateBorrowStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
        }

        /// <summary>
        /// Scenario: Test UpdateBorrowStatus method with null request
        /// Expectation: Result should be JSON result with null data
        /// </summary>
        [TestMethod]
        public void UpdateBorrowStatusWithNullRequestTest()
        {
            //Act
            var actual = _target.UpdateBorrowStatus(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Data);
        }

        /// <summary>
        /// Scenario: Test LoadCatalogInformation method
        /// Expectation: Result should be partial view
        /// </summary>
        [TestMethod]
        public void LoadCatalogInformationTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var model = new CatalogInformationViewModel { Id = 1, BorrowedByUserId = TestUserData.UserId };

            //Act
            var actual = _target.LoadCatalogInformation(model) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as CatalogInformationViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsTrue(viewModel.BookBorrowedByCurrentUser);
        }

        /// <summary>
        /// Scenario: Test LoadCatalogCheckInConfirmation method
        /// Expectation: Result should be partial view
        /// </summary>
        [TestMethod]
        public void LoadCatalogCheckInConfirmationTest()
        {
            //Arrange
            var model = new CheckInConfirmationViewModel { DocumentId = "1" };

            //Act
            var actual = _target.LoadCatalogCheckInConfirmation(model) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test LoadCatalogUserSelection method
        /// Expectation: Result should be partial view
        /// </summary>
        [TestMethod]
        public void LoadCatalogUserSelectionTest()
        {
            //Arrange
            var model = new LibraryCatalogUserSelectionViewModel { DocumentId = "1" };

            //Act
            var actual = _target.LoadCatalogUserSelection(model) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "LoadBookmark" method.
        /// Expectation: Result should be partial view
        /// </summary>
        [TestMethod]
        public void LoadBookmarkTest()
        {
            //Arrange
            const string bookmarkName = "Test";
            const bool isAddBookmark = true;
            const long id = 1;
            SessionManager.UserId = TestUserData.UserId;

            // Act
            var actual = _target.LoadBookmark(bookmarkName, isAddBookmark, id) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "LoadBookmark" method without login.
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void LoadBookmarkWithoutLogOnTest()
        {
            //Arrange
            const string bookmarkName = "Test";
            const bool isAddBookmark = true;
            const long id = 1;

            // Act
            var actual = _target.LoadBookmark(bookmarkName, isAddBookmark, id) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.IsFalse(actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test "AutoCompleteUserCatalogList" method.
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void AutoCompleteUserCatalogListTest()
        {
            //Arrange
            const string query = "Test";
            SessionManager.CompanyId = TestUserData.CompanyId;
            _mockLibraryCatalogService.Expect(x => x.GetUserAutoCompleteListForCatalog(string.Empty, 1)).Return(new List<LibraryCatalogAutoCompleteData> { new LibraryCatalogAutoCompleteData { UserId = "1", UserName = "Test" } }).IgnoreArguments();

            // Act
            var actual = _target.AutoCompleteUserCatalogList(query) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
        }

        /// <summary>
        /// Scenario: Test "GetCheckoutId" method.
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void GetCheckoutIdTest()
        {
            //Arrange
            const long id = 1;
            _mockLibraryCatalogService.Expect(x => x.GetCheckoutId(1)).Return(1).IgnoreArguments();

            // Act
            var actual = _target.GetCheckoutId(id) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(1, actual.Data);
        }

        /// <summary>
        /// Scenario: Test "UpdateCheckInStatus" method.
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void UpdateCheckInStatusTest()
        {
            //Arrange
            const long id = 1;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserId = TestUserData.UserId;
            _mockLibraryCatalogService.Expect(x => x.UpdateCheckInStatus(new LibraryCatalogBorrowRequest())).IgnoreArguments();

            // Act
            var actual = _target.UpdateCheckInStatus(id) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue(actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test "UpdateCheckInStatus" method when invalid ID.
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void UpdateCheckInStatusWhenInvalidIdTest()
        {
            //Arrange
            const long id = 0;

            // Act
            var actual = _target.UpdateCheckInStatus(id) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test "FilterDocumentOpenRequestTest" method is validating the 
        /// document request filer for preventing garbaging the logging data during document open work flow
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void FilterDocumentOpenRequestTest()
        {
            //Arrange

            DocumentOpenRequest documentOpenRequest = null;
            string openFrom = string.Empty;
            string searchText = string.Empty;

            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                OpenFrom = SearchType.DocumentBrowserWithBron,
                Sources = new List<string> { "XXX" },
                Publisher = "YYY",

            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            SessionManager.LogVisitedDocumentAndSource = true;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.OpenDigibiebDocumentData).IgnoreArguments().Callback(new Func<DocumentOpenRequest, string, string, bool>((x, y, z) => { documentOpenRequest = x; openFrom = y; searchText = z; return true; }));
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(!string.IsNullOrWhiteSpace(viewModel.Content), "Content should not be null");
            Assert.AreEqual(string.Empty, documentOpenRequest.Source);
            Assert.AreEqual(string.Empty, documentOpenRequest.Publisher);
            Assert.AreEqual(SearchType.DocumentBrowserWithBron, documentOpenRequest.OpenFrom);
        }

        /// <summary>
        /// Scenario: Test Index action with logon user for internal content document.
        /// Expectation: Result should not be null and content should shown
        /// </summary>
        [TestMethod]
        public void GetInternalContentDocumentDetailsTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                FromPublicPage = true,
                OpenFrom = SearchType.InternalContents,
                PreventViewer = false
            };
            var internalContentRequest = new InternalContentRequest
            {
                CompanyId = 729,
                DocumentId = "11482283"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            SessionManager.UserRoles = new List<string> { UserRole.LegalIntelligenceAdministrator, UserRole.InternalContentAdministrator };
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(InternalContentDocumentOpenFallbackStatus).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            MockInternalContentServiceProxy.Expect(x => x.GetInternalContent(internalContentRequest)).Return(GetInternalDocumentDetail()).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(viewModel.InternalContentViewModel.IsFileUploaded);
            Assert.AreEqual("Test, Test", viewModel.InternalContentViewModel.Keyword);
            Assert.AreEqual("Aanbestedingsrecht, Bouwrecht", viewModel.InternalContentViewModel.LawArea);
            Assert.AreEqual("Tester, Tester", viewModel.InternalContentViewModel.Author);
        }

        /// <summary>
        /// Scenario: Test migrated internal content document, which should open the attached document not viewer.
        /// Expectation: Result should not be null and content should shown
        /// </summary>
        [TestMethod]
        public void GetMigratedInternalContentDocumentDetailTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                FromPublicPage = true,
                OpenFrom = SearchType.InternalContents
            };
            var internalContentRequest = new InternalContentRequest
            {
                CompanyId = 729,
                DocumentId = "11482283"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(InternalContentDocumentOpenFallbackStatus).IgnoreArguments();
            MockInternalContentServiceProxy.Expect(x => x.GetInternalContent(internalContentRequest)).Return(GetMigratedInternalDocumentDetail()).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse
            {
                Response = new DocumentOpenResponse
                {
                    Status = ContentResponseStatus.Success,
                    DocumentId = "11482283",
                    IsFallbackDocument = true,
                    DocumentType = ContentType.Pdf,
                    DocumentEncoding = "utf-8",
                    DocumentData = TestData.ReadDocument("LI.Web.Test.TestResources.Test_pdf.pdf")
                }
            }).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ContentType.Pdf, actual.ContentType, "ContentType are not equal");
        }

        /// <summary>
        /// Scenario: Test migrated internal content document which open in viewer with attached document link.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void GetMigratedInternalContentDocumentDetailsOfWithShowMetadataOptionTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                FromPublicPage = true,
                OpenFrom = SearchType.InternalContents,
                PreventViewer = false
            };
            var internalContentRequest = new InternalContentRequest
            {
                CompanyId = 729,
                DocumentId = "11482283"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            SessionManager.UserRoles = new List<string> { UserRole.LegalIntelligenceAdministrator, UserRole.InternalContentAdministrator };
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(InternalContentDocumentOpenFallbackStatus).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            var internalContentDetail = GetMigratedInternalDocumentDetail();
            internalContentDetail.IsOpenInViewer = true;
            MockInternalContentServiceProxy.Expect(x => x.GetInternalContent(internalContentRequest)).Return(internalContentDetail).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsFalse(viewModel.InternalContentViewModel.IsFileUploaded);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(viewModel.InternalContentViewModel.PdfDocumentUrl));
            Assert.AreEqual("https://localhost/LIWeb/documents/11482283?PreventViewer=true", viewModel.InternalContentViewModel.PdfDocumentUrl);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(viewModel.InternalContentViewModel.UploadedFileName));
            Assert.AreEqual($"{internalContentDetail.Title}{FileExtension.Pdf}", viewModel.InternalContentViewModel.UploadedFileName);
        }

        /// <summary>
        /// Scenario: Test Index action with logon user for internal content document when pdf has to be opened.
        /// Expectation: Result should not be null and content should shown
        /// </summary>
        [TestMethod]
        public void GetInternalContentDocumentDetailWhenPdfIsOpenedTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                FromPublicPage = true,
                OpenFrom = SearchType.InternalContents
            };
            var internalContentRequest = new InternalContentRequest
            {
                CompanyId = 729,
                DocumentId = "11482283"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            MockInternalContentServiceProxy.Expect(x => x.GetInternalContent(internalContentRequest)).Return(GetInternalDocumentDetails()).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse
            {
                Response = new DocumentOpenResponse
                {
                    Status = ContentResponseStatus.Success,
                    DocumentId = "11482283",
                    IsHighlighted = true,
                    RedirectUrl = "https://wetten.overheid.nl/BWBR0020369"
                }
            }).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action when internal content document doesn't exist
        /// Expectation: Result should be same as expected
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetInternalContentDocumentDetailsTestWhenDocumentDoesNotExistTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                OpenFrom = SearchType.InternalContents
            };
            var internalContentRequest = new InternalContentRequest
            {
                CompanyId = 729,
                DocumentId = "11482283"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            SessionManager.UserRoles = new List<string> { UserRole.LegalIntelligenceAdministrator, UserRole.InternalContentAdministrator };
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var mockResponse = MockRepository.GenerateStub<HttpResponseBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "10.0.2.33" } };
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/LIWeb/documents/11482283", UriKind.Absolute));
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            context.Stub(x => x.Request).Return(mockRequest);
            context.Stub(x => x.Response).Return(mockResponse);
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(InternalContentDocumentOpenFallbackStatus).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            MockInternalContentServiceProxy.Expect(x => x.GetInternalContent(internalContentRequest)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test Index action with logon user for internal content document when file is not attached.
        /// Expectation: Result should not be null and content should shown
        /// </summary>
        [TestMethod]
        public void GetInternalContentDocumentDetailsWhenFileNotAttachedTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                FromPublicPage = true,
                OpenFrom = SearchType.InternalContents
            };
            var internalContentRequest = new InternalContentRequest
            {
                CompanyId = 729,
                DocumentId = "11482283"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            SessionManager.UserRoles = new List<string> { UserRole.LegalIntelligenceAdministrator, UserRole.InternalContentAdministrator };
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(InternalContentDocumentOpenFallbackStatus).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            MockInternalContentServiceProxy.Expect(x => x.GetInternalContent(internalContentRequest)).Return(GetInternalDocumentData()).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsFalse(viewModel.InternalContentViewModel.IsFileUploaded);
            Assert.AreEqual("Test, Test", viewModel.InternalContentViewModel.Keyword);
            Assert.AreEqual("Aanbestedingsrecht, Bouwrecht", viewModel.InternalContentViewModel.LawArea);
            Assert.AreEqual("Tester, Tester", viewModel.InternalContentViewModel.Author);
        }

        /// <summary>
        /// Scenario: Test Index action with logon user when internal content document opened from basiuc search.
        /// Expectation: Result should not be null and content should shown
        /// </summary>
        [TestMethod]
        public void GetInternalContentDocumentDetailsWhenOpenedFromSearchResultPageTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                FromPublicPage = true,
                OpenFrom = SearchType.InternalContents,
                PreventViewer = true
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            SessionManager.UserRoles = new List<string> { UserRole.LegalIntelligenceAdministrator, UserRole.InternalContentAdministrator };
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(new FallbackStatusResponse
            {
                Status = ContentResponseStatus.Success,
                DocumentId = "11482283",
                IsFallbackOn = true,
                AllowLocalPresentation = false,
                DocumentData = new Services.DocumentOpen.DocumentData
                {
                    Id = "11482283",
                    Url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2014:10078",
                    Sources = new[] { "Rechtspraak.nl" },
                    Publisher = "Diversen",
                    PublicationNumber = "ECLI:NL:GHARL:2014:10078",
                    AccessCodes = new[] { "_FREE_" }
                }
            }).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(new DocumentOpenServiceResponse
            {
                Response = new DocumentOpenResponse
                {
                    Status = ContentResponseStatus.Success,
                    DocumentId = "11482283",
                    IsFallbackDocument = true,
                    DocumentType = ContentType.Html,
                    DocumentEncoding = "utf-8",
                    DocumentData = TestData.ReadDocument("LI.Web.Test.TestResources.11482283.html")
                }
            }).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action with logon user for local content presentation (HTML)
        /// Expectation: Result should not be null and content should shown
        /// </summary>
        [TestMethod]
        public void IndexWithUserWithLogOnUserForJurisprudenceViewerHtmlTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1
            };

            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(DocumentOpenFallbackStatusResponseWithJurisprudenceViewer).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(false);

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(viewModel.Content));
            Assert.IsTrue(viewModel.ShowJurisprudenceViewer);
            Assert.AreEqual("ECLI:NL:GHARL:2014:10078 - Title", viewModel.DocumentTitle);
        }

        /// <summary>
        /// Scenario: Test GetEcliReferences method
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetEcliReferencesTest()
        {
            //Arrange
            var request = new EcliReferenceRequest
            {
                DocumentId = "11482283"
            };

            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            _mockScopedSearcherService.Expect(x => x.GetReferenceDocuments(null)).Return(new List<ReferenceSearchDocument>
            {
                new ReferenceSearchDocument {DocumentId = "1", Title = "Document 1"}
            }).IgnoreArguments();

            //Act
            var actual = _target.GetEcliReferences(request);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ICollection<ReferenceSearchDocument>;
            Assert.IsNotNull(model);
            Assert.AreEqual(1, model.Count);
        }

        /// <summary>
        /// Scenario: Test GetEcliReferences method
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetEcliReferencesWithNullTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            //Act
            var actual = _target.GetEcliReferences(null);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ICollection<ReferenceSearchDocument>;
            Assert.IsNotNull(model);
            Assert.AreEqual(0, model.Count);
        }

        /// <summary>
        /// Scenario: Test Index action with library document to open annotation panel
        /// Expectation: Result should be same as expected.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void IndexWithLibraryDocumentToOpenAnnotationPanelTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                SearchText = "fiscaliteit",
                PageNumber = 8,
                AnnotationId = "06cfc278-ec3b-576e-618d-715149161269"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(DocumentOpenFallbackStatusResponseWithFallbackOnForDigibieb).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(DocumentOpenServiceResponsePdfTronDocumentData).IgnoreArguments();
            _mockUserLevelAccessRightService.Expect(x => x.HasAccessBasedOnUserLevel(TestUserData.UserId, "Een intrigerende fiscalist")).Return(false);
            _mockBookReadingLockService.Expect(x => x.GetBookLockStatus("Een intrigerende fiscalist", 1)).Return(BookStatus.Success).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetUserProfile(1)).Return(UserProfileResponse).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentChapterDetailBySource("Een intrigerende fiscalist", 1)).Return(DocumentChapterDetails).IgnoreArguments();
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.DocumentId)).Return(DocumentBookmarks).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentBySource("Een intrigerende fiscalist")).Return(GetDocumentDetail()).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as PdfContentViewerModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("11482283", viewModel.DocumentId);
            Assert.AreEqual("Een intrigerende fiscalist", viewModel.Source);
            Assert.AreEqual(8, viewModel.PageNumber);
            Assert.IsFalse(viewModel.ShowBookmarkPane);
            Assert.AreEqual(BookStatus.Success, viewModel.BookStatus);
            Assert.IsNotNull(viewModel.Bookmarks);
            var bookmarks = viewModel.Bookmarks;
            Assert.AreEqual("INHOUDSOPGAVE", bookmarks.ElementAt(0).Name);
            Assert.AreEqual(112283, bookmarks.ElementAt(0).SourceId);
            Assert.AreEqual(10, bookmarks.ElementAt(0).PageNumber);
            Assert.AreEqual("Pagina 12", bookmarks.ElementAt(1).Name);
            Assert.AreEqual(112283, bookmarks.ElementAt(1).SourceId);
            Assert.AreEqual(12, bookmarks.ElementAt(1).PageNumber);
            Assert.IsTrue(viewModel.OpenAnnotationPanel);
            Assert.AreEqual("06cfc278-ec3b-576e-618d-715149161269", viewModel.AnnotationId);
            Assert.AreEqual("Wolters Kluwer", viewModel.Publisher);
            Assert.AreEqual("2019", viewModel.PublicationYear);
            Assert.AreEqual("Thomas, R.L.; Warendorf, H.C.S.", viewModel.Authors);
        }

        /// <summary>
        /// Scenario: Test Index action with source search for library document to open annotation panel.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void IndexWithSourceSearchForLibraryDocumentToOpenAnnotationPanelTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                OpenFrom = SearchType.DocumentBrowserWithBron,
                Sources = new List<string> { "NJ" },
                TreeSource = "Sociaal Memo juli 2018",
                IsDigibieb = "1",
                PageNumber = 10,
                AnnotationId = "06cfc278-ec3b-576e-618d-715149161269"
            };
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            SessionManager.LogVisitedDocumentAndSource = true;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenFallbackStatusResponseWithFallbackOn).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentBySource("Sociaal Memo juli 2018")).Return(GetDocumentDetail()).IgnoreArguments();
            _mockUserLevelAccessRightService.Expect(x => x.HasAccessBasedOnUserLevel(TestUserData.UserId, "Sociaal Memo juli 2018")).Return(false);
            _mockBookReadingLockService.Expect(x => x.GetBookLockStatus("Sociaal Memo juli 2018", 1)).Return(BookStatus.Success).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetUserProfile(1)).Return(UserProfileResponse).IgnoreArguments();
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentChapterDetailBySource(request.TreeSource, 1)).Return(DocumentChapterDetails).IgnoreArguments();
            _mockDocumentBookmarkService.Expect(x => x.GetDocumentBookmarks(1, request.DocumentId)).Return(DocumentBookmarks).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as PdfContentViewerModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual("20354280", viewModel.DocumentId);
            Assert.AreEqual("Sociaal Memo juli 2018", viewModel.TitleText);
            Assert.AreEqual(BookStatus.Success, viewModel.BookStatus);
            Assert.AreEqual(0, viewModel.HighlightTerms.Count);
            Assert.AreEqual("GTL", viewModel.CompanyName);
            Assert.AreEqual("Harshad Rathod", viewModel.UserName);
            Assert.AreEqual(10, viewModel.PageNumber);
            Assert.IsFalse(viewModel.ShowBookmarkPane);
            Assert.IsNotNull(viewModel.Password);
            Assert.IsNotNull(viewModel.Bookmarks);
            var bookmarks = viewModel.Bookmarks;
            Assert.AreEqual("INHOUDSOPGAVE", bookmarks.ElementAt(0).Name);
            Assert.AreEqual(112283, bookmarks.ElementAt(0).SourceId);
            Assert.AreEqual(10, bookmarks.ElementAt(0).PageNumber);
            Assert.AreEqual("Pagina 12", bookmarks.ElementAt(1).Name);
            Assert.AreEqual(112283, bookmarks.ElementAt(1).SourceId);
            Assert.AreEqual(12, bookmarks.ElementAt(1).PageNumber);
            Assert.IsTrue(viewModel.OpenAnnotationPanel);
            Assert.AreEqual("06cfc278-ec3b-576e-618d-715149161269", viewModel.AnnotationId);
            Assert.AreEqual("Wolters Kluwer", viewModel.Publisher);
            Assert.AreEqual("2019", viewModel.PublicationYear);
            Assert.AreEqual("Thomas, R.L.; Warendorf, H.C.S.", viewModel.Authors);
        }

        /// <summary>
        /// Scenario: Test Index action with logon user for enhanced jurisprudence viewer
        /// Expectation: Result should not be null and content should shown
        /// </summary>
        [TestMethod]
        public void IndexWithUserWithLogOnUserForEnhancedJurisprudenceViewerHtmlTest()
        {
            //Arrange
            var request = new DocumentRequest
            {
                DocumentId = "11482283",
                DocumentIndex = 1,
                IsAdvanceMode = true,
                ParallelPrecedentsSearchSessionId = "a-b-c"
            };

            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            _mockDocumentOpenServiceManager.Expect(x => x.GetFallbackStatus(null, string.Empty, string.Empty)).Return(DocumentOpenFallbackStatusResponseWithJurisprudenceViewer).IgnoreArguments();
            _mockDocumentOpenServiceManager.Expect(x => x.GetDocument(null, string.Empty, string.Empty)).Return(TestData.DocumentOpenServiceResponseDataLocalContentPresentationHtml).IgnoreArguments();
            _mockUserSettingService.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-3)).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            MockLoggingServiceProxy.Stub(x => x.LogAppUsageEvent(new AppUsageLogRequest())).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DocumentViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(viewModel.Content));
            Assert.IsTrue(viewModel.ShowJurisprudenceViewer);
            Assert.IsTrue(viewModel.IsAdvanceMode);
            Assert.AreEqual("ECLI:NL:GHARL:2014:10078 - Title", viewModel.DocumentTitle);
        }

        /// <summary>
        /// Scenario: Test "SaveDocumentAnnotationDossierNoteMapping" action method to save document annotation dossier note mapping.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationDossierNoteMappingTest()
        {
            //Arrange
            var viewModel = DocumentAnnotationDossierNoteMappingViewModel;
            var request = new DocumentAnnotationDossierNoteMappingRequest
            {
                AnnotationId = "06cfc278-ec3b-576e-618d-715149161269",
                SourceId = 11018,
                PageNumber = 11,
                DossierNoteId = 11010
            };
            SessionManager.UserId = TestUserData.UserId;
            viewModel.Hash = DataValidator.GetHash(DocumentAnnotationDossierNoteMappingViewModel.DossierNoteId.ToString(CultureInfo.InvariantCulture));
            _mockDocumentAnnotationService.Expect(x => x.SaveDocumentAnnotationDossierNoteMapping(request)).Return(true).IgnoreArguments();

            //Act
            var actual = _target.SaveDocumentAnnotationDossierNoteMapping(viewModel);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test "SaveDocumentAnnotationDossierNoteMapping" action method to save document annotation dossier note mapping when note id is invalid.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationDossierNoteMappingWithInvalidNoteIdTest()
        {
            //Arrange
            var viewModel = DocumentAnnotationDossierNoteMappingViewModel;
            const long dossierNoteId = 1;
            SessionManager.UserId = TestUserData.UserId;
            viewModel.Hash = DataValidator.GetHash(dossierNoteId.ToString(CultureInfo.InvariantCulture));

            //Act
            var actual = _target.SaveDocumentAnnotationDossierNoteMapping(viewModel);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test "SaveDocumentAnnotationDossierNoteMapping" action method to save document annotation dossier note mapping with null request.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void SaveDocumentAnnotationDossierNoteMappingWithNullRequestTest()
        {
            //Act
            var actual = _target.SaveDocumentAnnotationDossierNoteMapping(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentAnnotationDossierNoteDetails" action method to get document annotation dossier note details.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetDocumentAnnotationDossierNoteDetailsTest()
        {
            //Arrange
            const string annotationId = "06cfc278-ec3b-576e-618d-715149161269";
            const int sourceId = 11018;
            SessionManager.UserId = TestUserData.UserId;
            _mockDocumentAnnotationService.Expect(x => x.GetDocumentAnnotationDossierNoteDetails(annotationId, sourceId, TestUserData.UserId)).Return(DocumentAnnotationDossierNoteMappingResponse).IgnoreArguments();

            //Act
            var actual = _target.GetDocumentAnnotationDossierNoteDetails(annotationId, sourceId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var viewModel = actual.Data as DocumentAnnotationDossierNoteMappingViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(11010, viewModel.DossierNoteId);
            Assert.AreEqual(1, viewModel.DossierId);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentAnnotationDossierNoteDetails" action method to get document annotation dossier note details when source id is invalid.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetDocumentAnnotationDossierNoteDetailsWithInvalidSourceIdTest()
        {
            //Act
            var actual = _target.GetDocumentAnnotationDossierNoteDetails("", 0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Data);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentAnnotationDossierNoteDetails" action method to get document annotation dossier note details.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetDocumentAnnotationDossierNoteDetailsWithNullDataTest()
        {
            //Arrange
            const string annotationId = "06cfc278-ec3b-576e-618d-715149161269";
            const int sourceId = 11018;
            SessionManager.UserId = TestUserData.UserId;
            _mockDocumentAnnotationService.Expect(x => x.GetDocumentAnnotationDossierNoteDetails(annotationId, sourceId, TestUserData.UserId)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.GetDocumentAnnotationDossierNoteDetails(annotationId, sourceId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Data);
        }

        /// <summary>
        /// Scenario: Test "DeleteDocumentAnnotationDossierNoteMapping" action method to delete document annotation dossier note mapping.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void DeleteDocumentAnnotationDossierNoteMappingTest()
        {
            //Arrange
            const string annotationId = "06cfc278-ec3b-576e-618d-715149161269";
            const int sourceId = 11018;
            var request = new DeleteDocumentAnnotationDossierNoteMappingRequest
            {
                AnnotationId = annotationId,
                SourceId = sourceId
            };
            SessionManager.UserId = TestUserData.UserId;
            _mockDocumentAnnotationService.Expect(x => x.DeleteDocumentAnnotationDossierNoteMapping(request)).Return(true).IgnoreArguments();

            //Act
            var actual = _target.DeleteDocumentAnnotationDossierNoteMapping(annotationId, sourceId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test "DeleteDocumentAnnotationDossierNoteMapping" action method to delete document annotation dossier note mapping when source id is invalid.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void DeleteDocumentAnnotationDossierNoteMappingWithInvalidSourceIdTest()
        {
            //Act
            var actual = _target.DeleteDocumentAnnotationDossierNoteMapping("", 0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test "FindSimilarCase" action method to get similar case url when associated feature flag is not active for user.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void FindSimilarCaseWhenEnhancedJurisprudenceViewerFeatureNotActiveTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            MockFeature.Expect(x => x.IsEnable()).Return(false);
            var request = new SimilarCaseSearchRequest { SourceDocumentId = "" };
            var chunkIds = new[] { "12345", "45253", "44252" };
            request.ChunkIds.AddRange(chunkIds);

            //Act
            var actual = _target.FindSimilarCase(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(actual.GetObject<string>("RedirectUrl")));
            Assert.AreEqual("Invalid_Request_Message", actual.GetObject<string>("Message"));
        }

        /// <summary>
        /// Scenario: Test "FindSimilarCase" action method to get similar case url with invalid request data.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void FindSimilarCaseWhenInvalidRequestTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            var request = new SimilarCaseSearchRequest { SourceDocumentId = "" };
            var chunkIds = new[] { "12345", "45253", "44252" };
            request.ChunkIds.AddRange(chunkIds);

            //Act
            var actual = _target.FindSimilarCase(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(actual.GetObject<string>("RedirectUrl")));
            Assert.AreEqual("Invalid_Request_Message", actual.GetObject<string>("Message"));
        }

        /// <summary>
        /// Scenario: Test "FindSimilarCase" action method to get similar case url.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void FindSimilarCaseTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            var request = new SimilarCaseSearchRequest { SourceDocumentId = "8855662", SearchSessionId="123-abc" };
            var chunkIds = new[] { "12345", "45253", "44252" };
            request.ChunkIds.AddRange(chunkIds);

            //Act
            var actual = _target.FindSimilarCase(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual("search?pp.id=8855662&pp.ssid=123-abc", actual.GetObject<string>("RedirectUrl"));
            Assert.IsTrue(string.IsNullOrWhiteSpace(actual.GetObject<string>("Message")));
            var actualChunkIds = _target.TempData[Web.Core.General.WebConstants.GeneralTempDataKeyName.SimilarDocumentChunkIds] as ICollection<string>;
            Assert.IsNotNull(actualChunkIds);
            CollectionAssert.AreEqual(chunkIds, actualChunkIds.ToArray());
        }

        /// <summary>
        /// Scenario: Test "SearchSimilarDocumentReference" action method to get similar case url when associated feature is not active.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void SearchSimilarDocumentReferenceWhenEnhancedJurisprudenceViewerFeatureNotActiveTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            MockFeature.Expect(x => x.IsEnable()).Return(false);

            //Act
            var actual = _target.SearchSimilarDocumentReference("552565");

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(actual.GetObject<string>("RedirectUrl")));
            Assert.AreEqual("Invalid_Request_Message", actual.GetObject<string>("Message"));
            _mockScopedSearcherService.AssertWasNotCalled(x => x.GetDocumentSearchFcFilter(Arg<string>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test "SearchSimilarDocumentReference" action method to get similar case url when request without document identifier.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void SearchSimilarDocumentReferenceWithInvalidRequestTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            MockFeature.Expect(x => x.IsEnable()).Return(true);

            //Act
            var actual = _target.SearchSimilarDocumentReference("");

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(actual.GetObject<string>("RedirectUrl")));
            Assert.AreEqual("Invalid_Request_Message", actual.GetObject<string>("Message"));
            _mockScopedSearcherService.AssertWasNotCalled(x => x.GetDocumentSearchFcFilter(Arg<string>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test "SearchSimilarDocumentReference" action method to get similar case url when document does not have associated filter.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void SearchSimilarDocumentReferenceWhenNoFilterFoundTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            _mockScopedSearcherService.Expect(x => x.GetDocumentSearchFcFilter("8855662")).Return(null);

            //Act
            var actual = _target.SearchSimilarDocumentReference("8855662");

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(actual.GetObject<string>("RedirectUrl")));
            Assert.AreEqual("Advance_Jurisprudence_Other_Reference_Not_Found_Message", actual.GetObject<string>("Message"));
        }

        /// <summary>
        /// Scenario: Test "SearchSimilarDocumentReference" action method to get similar case url.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void SearchSimilarDocumentReferenceTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            const string searchFcFilter = "Search2_FC:ECLI#ECLI\\:NL\\:HR\\:2015\\:39";
            _mockScopedSearcherService.Expect(x => x.GetDocumentSearchFcFilter("8855662")).Return(searchFcFilter);

            //Act
            var actual = _target.SearchSimilarDocumentReference("8855662");

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(Invariant($"search?q=&fq={searchFcFilter.ToUrlEncode()}"), actual.GetObject<string>("RedirectUrl"));
            Assert.IsTrue(string.IsNullOrWhiteSpace(actual.GetObject<string>("Message")));
        }

        /// <summary>
        /// Scenario: Test "CopyDocumentInformation" action method to copy document information.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void CopyDocumentInformationTest()
        {
            // Arrange
            const string reference = "Barkhuysen, T.; Marseille, A.T.; Peters, J.A.F.; Schlössels, R.J.N.; Ouden den, W., 25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019, Wolters Kluwer, 2019.";
            const string selectedText = "25 jaar Awb In eenheid en verscheidenheid - druk";

            //Act
            var actual = _target.CopyDocumentInformation(reference, selectedText) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as CopyLibraryDocumentInfoViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(reference, viewModel.Reference);
            Assert.AreEqual(selectedText, viewModel.SelectedText);
        }

        /// <summary>
        /// Scenario: Test LoadAdvanceJurisprudenceSelectionOverview method to Loads the advance jurisprudence selection overview.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void LoadAdvanceJurisprudenceSelectionOverview()
        {
            //Arrange
            var request = new AdvanceJurisprudenceSelectionOverviewViewModel();
            request.LegalGrounds.AddRange(LegalGrounds);
            request.Facts.AddRange(Facts);
            request.Other.AddRange(Other);

            //Act
            var actual = _target.LoadAdvanceJurisprudenceSelectionOverview(request) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as AdvanceJurisprudenceSelectionOverviewViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsTrue(viewModel.LegalGrounds.Count > 0);
            Assert.AreEqual(LegalGrounds.Count, viewModel.LegalGrounds.Count);
            Assert.IsTrue(viewModel.Facts.Count > 0);
            Assert.AreEqual(Facts.Count, viewModel.Facts.Count);
            Assert.IsTrue(viewModel.Other.Count > 0);
            Assert.AreEqual(Other.Count, viewModel.Other.Count);
        }

        /// <summary>
        /// Scenario: Test LoadBookOrder method to load book order partial view.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void LoadBookOrder()
        {
            //Arrange
            const string title = "Tijdschrift Recht en Arbeid TRA 2022, afl. 11";
            const string bibisCode = "TS/24/2587";
            const string documentId = "10574106";
            SessionManager.UserFullName = "Test user";
            SessionManager.UserEmailAddress = "test@li.comx";
            SessionManager.UserDepartment = "Technical";
            MockAccessRightsServiceProxy.Expect(x => x.GetContactEmailAddress(1)).Return("admin@li.comx").IgnoreArguments();

            //Act
            var actual = _target.LoadBookOrder(title, bibisCode, documentId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as BookOrderViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(title, viewModel.Title);
            Assert.AreEqual(bibisCode, viewModel.BibisCode);
            Assert.AreEqual(documentId, viewModel.DocumentId);
            Assert.AreEqual("Test user", viewModel.UserName);
            Assert.AreEqual("test@li.comx", viewModel.UserEmail);
            Assert.AreEqual("Technical", viewModel.Department);
            Assert.IsNull(viewModel.FrontEndActionMessageViewModel);
            Assert.IsTrue(viewModel.ShowForm);
        }

        /// <summary>
        /// Scenario: Test LoadBookOrder method to load book order partial view when contact email is not available.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void LoadBookOrderWhenContactEmailNotAvailable()
        {
            //Arrange
            const string title = "Tijdschrift Recht en Arbeid TRA 2022, afl. 11";
            const string bibisCode = "TS/24/2587";
            const string documentId = "10574106";
            SessionManager.UserFullName = "Test user";
            SessionManager.UserEmailAddress = "test@li.comx";
            SessionManager.UserDepartment = "Technical";
            MockAccessRightsServiceProxy.Expect(x => x.GetContactEmailAddress(1)).Return(string.Empty).IgnoreArguments();

            //Act
            var actual = _target.LoadBookOrder(title, bibisCode, documentId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as BookOrderViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsFalse(viewModel.ShowForm);
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(TextResources.BookOrderContactEmailNotFoundMessage, viewModel.FrontEndActionMessageViewModel.Message);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test SendBookOrder method to send book order.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Library.BookOrderRequest.set_Message(System.String)")]
        [TestMethod]
        public void SendBookOrder()
        {
            //Arrange
            var request = new BookOrderRequest
            {
                Title = "Tijdschrift Recht en Arbeid TRA 2022, afl. 11",
                BibisCode = "TS/24/2587",
                DocumentId = "10574106",
                UserName = "Test user",
                UserEmail = "test@li.comx",
                Department = "Technical",
                Message = "Test message"
            };
            _mockBookOrderService.Expect(x => x.SendBookOrder(request)).IgnoreArguments();

            //Act
            var actual = _target.SendBookOrder(BookOrderViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as BookOrderViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(TextResources.BookOrderSuccessMessage, viewModel.FrontEndActionMessageViewModel.Message);
            Assert.AreEqual(MessageType.Success, viewModel.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test SendBookOrder method to send book order without document id.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SendBookOrderWithoutDocumentId()
        {
            //Arrange
            var viewModel = BookOrderViewModel;
            viewModel.DocumentId = string.Empty;

            //Act
            var actual = _target.SendBookOrder(viewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
            _mockBookOrderService.AssertWasNotCalled(x => x.SendBookOrder(Arg<BookOrderRequest>.Is.Anything));
        }

        #endregion

        #region TestData

        /// <summary>
        /// Sets the document annotation view model.
        /// </summary>
        /// <value>
        /// The document annotation view model.
        /// </value>
        private static DocumentAnnotationViewModel DocumentAnnotationViewModel => new DocumentAnnotationViewModel
        {
            SourceId = 107045,
            Version = "8.8.0",
            Xfdf = "<?xml version=\"1.0\" encoding=\"UTF-8\" ?><xfdf xmlns=\"http://ns.adobe.com/xfdf/\" xml:space=\"preserve\"><fields><field name=\"ACombo\"><value>Red</value></field></fields><annots><square subject=\"Rectangle\" page=\"0\" rect=\"306.01,744.85,408.98,775.94\" flags=\"print\" name=\"447c49b7-5e50-4b13-adc8-c291102466e6\" title=\"Guest\" date=\"D:20171226120150-08'00'\" color=\"#000000\" width=\"5\" creationdate=\"D:20171226120147-08'00'\"><popup flags=\"print,nozoom,norotate\" page=\"0\" rect=\"0,767,112.5,842\" open=\"no\"/></square></annots></xfdf>"
        };

        /// <summary>
        /// Gets the document open fallback status response with no access.
        /// </summary>
        /// <value>
        /// The document open fallback status response with no access.
        /// </value>
        private static FallbackStatusResponse DocumentOpenFallbackStatusResponseWithNoAccess
        {
            get
            {
                var response = new FallbackStatusResponse
                {
                    Status = ContentResponseStatus.NoAccess,
                    DocumentId = "11482283"
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the library catalog document response.
        /// </summary>
        /// <value>
        /// The library catalog document response.
        /// </value>
        private static LibraryCatalogDocumentResponse LibraryCatalogDocumentResponse
        {
            get
            {
                var response = new LibraryCatalogDocumentResponse
                {
                    LibraryCatalog = new LibraryCatalogDocument { Author = "test1", DocumentId = "6565665", Edition = "E1", IsUploaded = true, IsDocumentFileUploaded = true, DocumentType = "BLOGS" }
                };
                response.LibraryCatalog.Author = "A1,A2";
                response.LibraryCatalogInformation.AddRange(LibraryCatalogDocumentInformation);
                response.LawAreas.AddRange(new List<string> { "Aanbestedingsrecht", "Bouwrecht" });
                response.Topics.AddRange(new List<string> { "Topic1", "Topic2" });
                return response;
            }
        }

        /// <summary>
        /// Gets the library catalog document information.
        /// </summary>
        /// <value>
        /// The library catalog document information.
        /// </value>
        private static ICollection<LibraryCatalogDocumentInformation> LibraryCatalogDocumentInformation => new List<LibraryCatalogDocumentInformation>
        {
            new LibraryCatalogDocumentInformation {BorrowedByUserId = 212,BookCode = "BO123" ,Email = "test@test.com" ,Id = 1,Location = "ALS", Material = "EBOEK" ,BorrowedOn = DateTime.Now,LibraryCatalogId = 234,PlaceCode = "PL1",UserName = "Zoksw"},
            new LibraryCatalogDocumentInformation {BorrowedByUserId = 212,BookCode = "BO123" ,Email = "test@test.com" ,Id = 1,Location = "ALS", Material = "EBOEK" ,BorrowedOn = DateTime.Now,LibraryCatalogId = 234,PlaceCode = "PL1",UserName = "Zoksw"}
        };

        /// <summary>
        /// Gets the document open fallback status response with no document found.
        /// </summary>
        /// <value>
        /// The document open fallback status response with no document found.
        /// </value>
        private static FallbackStatusResponse DocumentOpenFallbackStatusResponseWithNoDocumentFound
        {
            get
            {
                var response = new FallbackStatusResponse
                {
                    Status = ContentResponseStatus.DocumentNotFound,
                    DocumentId = "11482283"
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the document open fallback status response with backend error.
        /// </summary>
        /// <value>
        /// The document open fallback status response with backend error.
        /// </value>
        private static FallbackStatusResponse DocumentOpenFallbackStatusResponseWithBackendError
        {
            get
            {
                var response = new FallbackStatusResponse
                {
                    Status = ContentResponseStatus.BackEndError,
                    DocumentId = "11482283"
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the get document.
        /// </summary>
        /// <value>
        /// The get document.
        /// </value>
        private static DocumentResponse GetDocument
        {
            get
            {
                var response = new DocumentResponse
                {
                    Url = "http://www.rechtbank.nu/frontoffice/document/viewDocument.do?source=ext&docid=%s",
                    DateAdded = new DateTime(2016, 01, 01, 0, 0, 0, DateTimeKind.Unspecified)
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the document open service response PDF tron document data.
        /// </summary>
        /// <value>
        /// The document open service response PDF tron document data.
        /// </value>
        private static DocumentOpenServiceResponse DocumentOpenServiceResponsePdfTronDocumentData
        {
            get
            {
                var response = new DocumentOpenServiceResponse
                {
                    Response = new DocumentOpenResponse
                    {
                        Status = ContentResponseStatus.Success,
                        DocumentId = "11482280",
                        DocumentType = ContentType.Xod,
                        DocumentEncoding = "utf-8",
                        IsFallbackDocument = true,
                        PageNumber = 2,
                        DocumentData = TestData.ReadDocument("LI.Web.Test.TestResources.11482283.xod"),
                        TitleText = "Een intrigerende fiscalist",
                        HighlightTerms = new[] { "fiscaliteit", "fiscaal" },
                        Source = "Een intrigerende fiscalist",
                        FileLength = 4572596
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the document open service response PDF tron document data no success status.
        /// </summary>
        /// <value>
        /// The document open service response PDF tron document data no success status.
        /// </value>
        private static DocumentOpenServiceResponse DocumentOpenServiceResponsePdfTronDocumentDataNoSuccessStatus
        {
            get
            {
                var response = new DocumentOpenServiceResponse
                {
                    Response = new DocumentOpenResponse
                    {
                        Status = ContentResponseStatus.NoAccess,
                        DocumentId = "11482283",
                        IsHighlighted = false,
                        IsFallbackDocument = true
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the document open fallback status response with fallback on for digibieb.
        /// </summary>
        /// <value>
        /// The document open fallback status response with fallback on for digibieb.
        /// </value>
        private static FallbackStatusResponse DocumentOpenFallbackStatusResponseWithFallbackOnForDigibieb
        {
            get
            {
                var response = new FallbackStatusResponse
                {
                    Status = ContentResponseStatus.Success,
                    DocumentId = "11482283",
                    IsFallbackOn = true,
                    AllowLocalPresentation = true,
                    DocumentData = new Services.DocumentOpen.DocumentData
                    {
                        Id = "11482283",
                        Url = "http://test.legalintelligence.com/documents/digibieb/Kluwer/OverH.J.Doedens",
                        Sources = new[] { "Rechtspraak.nl" },
                        Publisher = "Diversen",
                        PublicationNumber = "ECLI:NL:GHARL:2014:10078",
                        AccessCodes = new[] { "_FREE_" },
                        TitleText = "Een intrigerende fiscalist"
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the user profile response.
        /// </summary>
        /// <value>
        /// The user profile response.
        /// </value>
        private static UserProfileResponse UserProfileResponse => new UserProfileResponse
        {
            CompanyName = "GTL",
            FullName = "Harshad Rathod"
        };

        /// <summary>
        /// Gets the scoped searcher result.
        /// </summary>
        /// <value>
        /// The scoped searcher result.
        /// </value>
        private static ICollection<ScopedSearcherResult> ScopedSearcherResult => new List<ScopedSearcherResult>
        {
            new ScopedSearcherResult {DocumentId = "14340721",TitleText = "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Cover",PageNo = 1},
            new ScopedSearcherResult {DocumentId = "14340722",TitleText = "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Inhoudsopgave",PageNo = 8},
            new ScopedSearcherResult {DocumentId = "14340723",TitleText = "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - 11 Slothoofdstuk",PageNo = 342},
            new ScopedSearcherResult {DocumentId = "14340724",TitleText = "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Samenvatting",PageNo = 350},
            new ScopedSearcherResult {DocumentId = "14340725",TitleText = "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Summary",PageNo = 354}
        };

        /// <summary>
        /// Gets the highlight terms.
        /// </summary>
        /// <value>
        /// The highlight terms.
        /// </value>
        private static ICollection<string> HighlightTerms => new List<string>
        {
            "druk","drukken"
        };

        /// <summary>
        /// Gets the document bookmarks.
        /// </summary>
        /// <value>
        /// The document bookmarks.
        /// </value>
        private static ICollection<DocumentBookmark> DocumentBookmarks => new List<DocumentBookmark>
        {
            new DocumentBookmark { Name = "INHOUDSOPGAVE",SourceId = 112283,PageNumber = 10 },
            new DocumentBookmark { Name = null,SourceId = 112283,PageNumber = 12 }
        };

        /// <summary>
        /// Gets the document chapter details.
        /// </summary>
        /// <value>
        /// The document chapter details.
        /// </value>
        private static ICollection<DocumentChapterDetail> DocumentChapterDetails => new List<DocumentChapterDetail> {
            new DocumentChapterDetail { DocumentId = "11482283", PageNo = 0 },
            new DocumentChapterDetail { DocumentId = "11482284", PageNo = 7 },
            new DocumentChapterDetail { DocumentId = "11482285", PageNo = 9 },
            new DocumentChapterDetail { DocumentId = "11482286", PageNo = 15 },
            new DocumentChapterDetail { DocumentId = "11482287", PageNo = 21 }
        };

        /// <summary>
        /// Gets the document detail.
        /// </summary>
        /// <returns>
        /// Returns Document response
        /// </returns>
        private static DocumentResponse GetDocumentDetail()
        {
            var documentResponse = new DocumentResponse
            {
                DocumentId = "20354280",
                SourceId = 107045,
                PublicationYear = "2019",
                Publisher = "Wolters Kluwer"
            };
            documentResponse.Authors.AddRange(new List<string> { "Thomas, R.L.", "Warendorf, H.C.S." });
            return documentResponse;
        }

        /// <summary>
        /// Gets the renamed document bookmarks.
        /// </summary>
        /// <value>
        /// The renamed document bookmarks.
        /// </value>
        private static ICollection<DocumentBookmark> RenamedDocumentBookmarks => new List<DocumentBookmark>
        {
            new DocumentBookmark{ SourceId = 3233232,Name = "Bookmark Name",PageNumber = 10},
            new DocumentBookmark{Name = null,SourceId = 112283,PageNumber = 12}
        };

        /// <summary>
        /// Gets the publisher sso URL details.
        /// </summary>
        /// <value>
        /// The publisher sso URL details.
        /// </value>
        private static PublisherSso PublisherSsoUrlDetails
        {
            get
            {
                var response = new PublisherSso
                {
                    UrlParameters = "idp=LegalIntelligence",
                    UrlPrefixes = new List<PublisherSsoUrlPrefix>()
                };
                response.UrlPrefixes.AddRange(PublisherSsoUrlPrefixes);
                return response;
            }
        }

        /// <summary>
        /// Gets the publisher sso URL prefixes.
        /// </summary>
        /// <value>
        /// The publisher sso URL prefixes.
        /// </value>
        private static ICollection<PublisherSsoUrlPrefix> PublisherSsoUrlPrefixes => new List<PublisherSsoUrlPrefix>
        {
            new PublisherSsoUrlPrefix{ Id = 1, UrlPrefix = "http://www.test.comx" },
            new PublisherSsoUrlPrefix{ Id = 2, UrlPrefix = "http://www.test1.comx" }
        };

        /// <summary>
        /// Gets the get internal document detail.
        /// </summary>
        /// <value>
        /// The get internal document detail.
        /// </value>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Content.InternalContentDetail.set_Text(System.String)")]
        private static InternalContentDetail GetInternalDocumentDetail()
        {
            var internalContentDetail = new InternalContentDetail
            {
                Id = 1,
                Title = "Title",
                IsFileUploaded = true,
                IsOpenInViewer = true,
                DocumentType = "BLOGS",
                Text = "This is internal content text",
                PublicationDate = DateTime.Now,
                EnactmentDate = DateTime.Now,
                Version = InternalContentVersion.Version2
            };
            internalContentDetail.Authors.AddRange(new List<string> { "Tester", "Tester" });
            internalContentDetail.Keywords.AddRange(new List<string> { "Test", "Test" });
            internalContentDetail.LawAreas.AddRange(new List<string> { "Aanbestedingsrecht", "Bouwrecht" });
            return internalContentDetail;
        }

        /// <summary>
        /// Gets the get migrated internal document detail.
        /// </summary>
        /// <value>
        /// The get migrated internal document detail.
        /// </value>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Content.InternalContentDetail.set_Text(System.String)")]
        private static InternalContentDetail GetMigratedInternalDocumentDetail()
        {
            var internalContentDetail = new InternalContentDetail
            {
                Id = 1,
                Title = "Old internal content",
                IsFileUploaded = false,
                IsOpenInViewer = false,
                DocumentType = "Microsoft",
                Topic = "AI Services",
                Text = "Old internal content",
                PublicationDate = DateTime.Now,
                EnactmentDate = DateTime.Now,
                DocumentId = "11482283",
                Version = InternalContentVersion.Version1
            };
            return internalContentDetail;
        }

        /// <summary>
        /// Gets the get internal document details.
        /// </summary>
        /// <value>
        /// The get internal document details.
        /// </value>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Content.InternalContentDetail.set_Text(System.String)")]
        private static InternalContentDetail GetInternalDocumentDetails()
        {
            var internalContentDetail = new InternalContentDetail
            {
                Id = 1,
                Title = "Title",
                IsFileUploaded = true,
                IsOpenInViewer = false,
                DocumentType = "BLOGS",
                Text = "This is internal content text",
                PublicationDate = DateTime.Now,
                EnactmentDate = DateTime.Now,
                Version = InternalContentVersion.Version2
            };
            internalContentDetail.Authors.AddRange(new List<string> { "Tester", "Tester" });
            internalContentDetail.Keywords.AddRange(new List<string> { "Test", "Test" });
            internalContentDetail.LawAreas.AddRange(new List<string> { "Aanbestedingsrecht", "Bouwrecht" });
            return internalContentDetail;
        }

        /// <summary>
        /// Gets the internal document data.
        /// </summary>
        /// <returns>
        /// Returns Internal content data
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Content.InternalContentDetail.set_Text(System.String)")]
        private static InternalContentDetail GetInternalDocumentData()
        {
            var internalContentDetail = new InternalContentDetail
            {
                Id = 1,
                Title = "Title",
                IsFileUploaded = false,
                IsOpenInViewer = false,
                DocumentType = "BLOGS",
                Text = "This is internal content text",
                PublicationDate = DateTime.Now,
                EnactmentDate = DateTime.Now,
                Version = InternalContentVersion.Version2
            };
            internalContentDetail.Authors.AddRange(new List<string> { "Tester", "Tester" });
            internalContentDetail.Keywords.AddRange(new List<string> { "Test", "Test" });
            internalContentDetail.LawAreas.AddRange(new List<string> { "Aanbestedingsrecht", "Bouwrecht" });
            return internalContentDetail;
        }

        /// <summary>
        /// Gets the internal content document open fallback status.
        /// </summary>
        /// <value>
        /// The internal content document open fallback status.
        /// </value>
        private static FallbackStatusResponse InternalContentDocumentOpenFallbackStatus
        {
            get
            {
                var response = new FallbackStatusResponse
                {
                    Status = ContentResponseStatus.Success,
                    DocumentId = "11482283",
                    IsFallbackOn = true,
                    AllowLocalPresentation = false,
                    DocumentData = new Services.DocumentOpen.DocumentData
                    {
                        Id = "11482283",
                        Url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2014:10078",
                        Publisher = "Diversen",
                        PublicationNumber = "ECLI:NL:GHARL:2014:10078",
                        AccessCodes = new[] { "_FREE_" },
                        DocumentVisibility = DocumentVisibility.InternalContent
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the document open fallback status response with jurisprudence viewer.
        /// </summary>
        /// <value>
        /// The document open fallback status response with jurisprudence viewer.
        /// </value>
        private static FallbackStatusResponse DocumentOpenFallbackStatusResponseWithJurisprudenceViewer
        {
            get
            {
                var response = new FallbackStatusResponse
                {
                    Status = ContentResponseStatus.Success,
                    DocumentId = "11482283",
                    IsFallbackOn = true,
                    ShowJurisprudenceViewer = true,
                    DocumentData = new Services.DocumentOpen.DocumentData
                    {
                        Id = "11482283",
                        Url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2014:10078",
                        Sources = new[] { "Rechtspraak.nl" },
                        Publisher = "Diversen",
                        PublicationNumber = "ECLI:NL:GHARL:2014:10078",
                        AccessCodes = new[] { "_FREE_" },
                        PrimaryTitle = "ECLI:NL:GHARL:2014:10078 - Title"
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the document open service response data redirect InView redirection.
        /// </summary>
        /// <value>
        /// The document open service response data redirect InView redirection.
        /// </value>
        private static DocumentOpenServiceResponse DocumentOpenServiceResponseForInViewRedirection
        {
            get
            {
                var response = new DocumentOpenServiceResponse
                {
                    Response = new DocumentOpenResponse
                    {
                        Status = ContentResponseStatus.Success,
                        IsHighlighted = false,
                        RedirectUrl = "https://navigator.nl/bwb/BWBR0020369?artikel=C36625231&idp=LegalIntelligence"
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the document annotation dossier note mapping view model.
        /// </summary>
        /// <value>
        /// The document annotation dossier note mapping view model.
        /// </value>
        private static DocumentAnnotationDossierNoteMappingViewModel DocumentAnnotationDossierNoteMappingViewModel => new DocumentAnnotationDossierNoteMappingViewModel
        {
            AnnotationId = "06cfc278-ec3b-576e-618d-715149161269",
            SourceId = 11018,
            PageNumber = 11,
            DossierNoteId = 11010
        };

        /// <summary>
        /// Gets the document annotation dossier note mapping response.
        /// </summary>
        /// <value>
        /// The document annotation dossier note mapping response.
        /// </value>
        private static DocumentAnnotationDossierNoteMappingResponse DocumentAnnotationDossierNoteMappingResponse => new DocumentAnnotationDossierNoteMappingResponse
        {
            DossierId = 1,
            DossierNoteId = 11010
        };


        /// <summary>
        /// Sets the legal grounds.
        /// </summary>
        /// <value>
        /// The legal grounds.
        /// </value>
        private static ICollection<AdvanceJurisprudenceSelection> LegalGrounds => new List<AdvanceJurisprudenceSelection>
        {
            new AdvanceJurisprudenceSelection
            {
                Type = "legal-ground",
                DisplayText ="Ook benoemt zij persoonlijke omstandigheden die het gevolg zijn van het gegeven ontslag op staande voet.",
                ChunkId ="109836828001"
            },new AdvanceJurisprudenceSelection
            {
                Type = "legal-ground",
                DisplayText ="Zie Asser Procesrecht/Asser 3 2023/56 en 266.",
                ChunkId ="109836828019"
            },new AdvanceJurisprudenceSelection
            {
                Type = "legal-ground",
                DisplayText ="Zie Asser Procesrecht/Asser 3 2023/266.",
                ChunkId ="109836828020"
            }
        };

        /// <summary>
        /// Sets the facts.
        /// </summary>
        /// <value>
        /// The facts.
        /// </value>
        private static ICollection<AdvanceJurisprudenceSelection> Facts => new List<AdvanceJurisprudenceSelection>
        {
            new AdvanceJurisprudenceSelection
            {
                Type = "facts",
                DisplayText ="Arbeidsrecht.",
                ChunkId ="20983682865344"
            },new AdvanceJurisprudenceSelection
            {
                Type = "facts",
                DisplayText ="heeft Evean met een oranje stipje gemerkte munten in de portemonnee van de bewoonster gestopt.",
                ChunkId ="20983682864923"
            }
        };

        /// <summary>
        /// Sets the other.
        /// </summary>
        /// <value>
        /// The other.
        /// </value>
        private static ICollection<AdvanceJurisprudenceSelection> Other => new List<AdvanceJurisprudenceSelection>
        {
            new AdvanceJurisprudenceSelection
            {
                Type = "other",
                DisplayText ="Dit bewijsoordeel wordt in cassatie bestreden, mijns inziens op goede gronden.",
                ChunkId ="309836828001"
            },new AdvanceJurisprudenceSelection
            {
                Type = "other",
                DisplayText ="Naar het oordeel van de kantonrechter is afdoende komen vast te staan dat de gestelde diefstal zich heeft voorgedaan (rov. 13).",
                ChunkId ="309836828002"
            },new AdvanceJurisprudenceSelection
            {
                Type = "other",
                DisplayText ="Stelplicht en bewijslast, en daarmee het bewijsrisico, liggen in zoverre dus bij de werkgever.",
                ChunkId ="309836828006"
            }
        };

        /// <summary>
        /// Gets the book order view model.
        /// </summary>
        /// <value>
        /// The book order view model.
        /// </value>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.ViewModel.Document.BookOrderViewModel.set_Message(System.String)")]
        private static BookOrderViewModel BookOrderViewModel => new BookOrderViewModel
        {
            Title = "Tijdschrift Recht en Arbeid TRA 2022, afl. 11",
            BibisCode = "TS/24/2587",
            DocumentId = "10574106",
            UserName = "Test user",
            UserEmail = "test@li.comx",
            Department = "Technical",
            Message = "Test message"
        };

        #endregion
    }
}
