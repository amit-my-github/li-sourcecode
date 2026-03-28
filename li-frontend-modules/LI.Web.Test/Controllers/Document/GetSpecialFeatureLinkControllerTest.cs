using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.ServiceProxy.Search;
using LI.Web.Controllers.Document;
using LI.Web.Core.General;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Document
{

    /// <summary>
    /// Get special feature link controller test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class GetSpecialFeatureLinkControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private GetSpecialFeatureLinkController _target;

        /// <summary>
        /// Gets or sets the mock special feature search service proxy.
        /// </summary>
        /// <value>
        /// The mock special feature search service proxy.
        /// </value>
        private ISpecialFeatureSearchServiceProxy _mockSpecialFeatureSearchServiceProxy;
        
        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }
        
        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSpecialFeatureSearchServiceProxy = MockRepository.GenerateMock<ISpecialFeatureSearchServiceProxy>();
            _target = new GetSpecialFeatureLinkController
            {
                SpecialFeatureSearchService = _mockSpecialFeatureSearchServiceProxy,
                LogManager = MockLoggingManager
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
        /// Scenario: Invoke index method to get link when user not login.
        /// Expectation: Result should not be null and content should be status for user not logged in.
        /// </summary>
        [TestMethod]
        public void GetSpecialFeatureLinkWithNotLogOnUserTest()
        {
            //Arrange
            const string documentId = "7851764";
            const string expectedContentType = "application/json";
            const string expectedContent = "{\"status\":\"USER_NOT_LOGGEDIN\"}";

            //Act
            var actual = _target.Index(documentId) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedContent, actual.Content, "Content for user not logged in are not equal");
            Assert.AreEqual(expectedContentType, actual.ContentType, "ContentType are not equal");
        }

        /// <summary>
        /// Scenario: Invoke index method to get information for missing parameter.
        /// Expectation: Result should not be null and content should be for missing parameter.
        /// </summary>
        [TestMethod]
        public void GetSpecialFeatureLinkWithMissingParameterTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            string documentId = string.Empty;
            const string expectedContentType = "application/json";
            const string expectedContent = "{\"status\":\"MISSING_PARAMETER\"}";

            //Act
            var actual = _target.Index(documentId) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedContent, actual.Content, "Content for missing parameter are not equal");
            Assert.AreEqual(expectedContentType, actual.ContentType, "ContentType are not equal");
        }

        /// <summary>
        /// Scenario: Invoke index method to get information for invalid data.
        /// Expectation: Result should not be null and content should be for invalid data.
        /// </summary>
        [TestMethod]
        public void GetSpecialFeatureLinkWithInvalidDataTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            const string documentId = "<a>";
            const string expectedContentType = "application/json";
            const string expectedContent = "{\"status\":\"INVALID_DATA\"}";
            MockAppSettingManager.Expect(x => x.GetKeyInternal("InputValidationRegex", string.Empty)).Return("<(a|script|iframe)[^<]*>").Repeat.Any();

            //Act
            var actual = _target.Index(documentId) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedContent, actual.Content, "Content for invalid data are not equal");
            Assert.AreEqual(expectedContentType, actual.ContentType, "ContentType are not equal");
        }

        /// <summary>
        /// Scenario: Invoke index method to get link with special feature information.
        /// Expectation: Result should not be null. Content and content-type should be match.
        /// </summary>
        [TestMethod]
        public void GetSpecialFeatureTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            const string documentId = "10001";
            const string expectedContentType = "application/json";
            const string expectedContent = "{\"status\":\"SUCCESS\",\"searchNumber\":\"BWBR0001840\",\"articleNumberFromTitleText\":\"1\",\"docLink\":[{\"Name\":\"LAW_HISTORY\",\"DisplayLabel\":\"Geschiedenis\",\"Url\":null,\"Action\":\"SEARCH\",\"Tooltip\":\"Parlementaire stukken\"}]}";
            MockAppSettingManager.Expect(x => x.GetKeyInternal("InputValidationRegex", string.Empty)).Return("<(a|script|iframe)[^<]*>").Repeat.Any();
            _mockSpecialFeatureSearchServiceProxy.Expect(x => x.GetLawBrowserSpecialFeatures(null)).Return(GetLawBrowserSpecialFeatureResponse()).IgnoreArguments();

            //Act
            var actual = _target.Index(documentId) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedContent, actual.Content, "Content are not equal");
            Assert.AreEqual(expectedContentType, actual.ContentType, "ContentType are not equal");
        }

        /// <summary>
        /// Scenario: Invoke index method to get information for exception.
        /// Expectation: Result should not be null and content should be for exception.
        /// </summary>
        [TestMethod]
        public void GetSpecialFeatureWithExceptionTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            const string documentId = "7851764";
            const string expectedContentType = "application/json";
            const string expectedContent = "{\"status\":\"TECH_ERROR\"}";
            MockAppSettingManager.Expect(x => x.GetKeyInternal("InputValidationRegex", string.Empty)).Return("<(a|script|iframe)[^<]*>").Repeat.Any();
            MockLoggingManager.Expect(x => x.LogErrorMessage(null, null)).IgnoreArguments();
            _mockSpecialFeatureSearchServiceProxy.Expect(x => x.GetLawBrowserSpecialFeatures(null)).IgnoreArguments().Throw(GetException(null));

            //Act
            var actual = _target.Index(documentId) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedContent, actual.Content, "Content for exception are not equal");
            Assert.AreEqual(expectedContentType, actual.ContentType, "ContentType are not equal");
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the law browser special feature response.
        /// </summary>
        /// <returns>Returns law browser special feature response.</returns>
        private static LawBrowserSpecialFeatureResponse GetLawBrowserSpecialFeatureResponse()
        {
            var response = new LawBrowserSpecialFeatureResponse
            {
                SearchNumber = "BWBR0001840",
                ArticleNumber = "1"
            };            
            response.SpecialFeatureLinks.Add(new SpecialFeatureLink {Name = SpecialFeatureLinkType.LawHistory, DisplayLabel = "Geschiedenis", Action = SpecialFeatureLinkAction.Search, Tooltip = "Parlementaire stukken" });
            return response;
        }

        /// <summary>
        /// Gets the exception.
        /// </summary>
        /// <param name="arg">The argument.</param>
        /// <returns>
        /// Returns Argument null exception
        /// </returns>
        [SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "arg")]
        [SuppressMessage("ReSharper", "UnusedParameter.Local")]
        private static ArgumentNullException GetException(object arg)
        {
            return new ArgumentNullException(nameof(arg));
        }


        #endregion
    }
}