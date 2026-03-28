using LI.Core.Common.Constants;
using LI.ServiceProxy.Search;
using LI.Web.Controllers.Document;
using LI.Web.Core.General;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Document
{
    /// <summary>
    /// Special feature redirect controller test
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SpecialFeatureRedirectControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private SpecialFeatureRedirectController _target;
        
        /// <summary>
        /// The special feature search service proxy
        /// </summary>
        private ISpecialFeatureSearchServiceProxy _specialFeatureSearchServiceProxy;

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _specialFeatureSearchServiceProxy = MockRepository.GenerateMock<ISpecialFeatureSearchServiceProxy>();
            _target = new SpecialFeatureRedirectController
            {
                SpecialFeatureSearchServiceProxy = _specialFeatureSearchServiceProxy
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

        #region Methods

        /// <summary>
        /// Scenario: Test Index action with null request. 
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void IndexWithNullRequest()
        {
            //Act
            var result = _target.Index(null) as ViewResult;

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(string.IsNullOrEmpty(result.ViewName) || result.ViewName == "Index");
        }

        /// <summary>
        /// Scenario: Test Index action with null request. 
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void IndexWithInvalidRequest()
        {
            //Arrange
            var request = new SpecialFeatureRedirectViewModel {DocumentId = "10001"};

            //Act
            var result = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(string.IsNullOrEmpty(result.ViewName) || result.ViewName == "Index");
        }

        /// <summary>
        /// Scenario: Test Index action with null request. 
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void IndexWithInvalidUserIdRequest()
        {
            //Arrange
            var request = new SpecialFeatureRedirectViewModel { DocumentId = "10001", SpecialFeatureName = SpecialFeatureLinkType.LawNavigator };
            _specialFeatureSearchServiceProxy.Expect(x => x.GetUrl(null)).Return(null).IgnoreArguments();

            //Act
            var result = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(string.IsNullOrEmpty(result.ViewName) || result.ViewName == "Index");
        }

        /// <summary>
        /// Scenario: Test Index action with null request. 
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void IndexRequest()
        {
            //Arrange
            SessionManager.UserId = 1001;
            var request = new SpecialFeatureRedirectViewModel { DocumentId = "10001", SpecialFeatureName = SpecialFeatureLinkType.LawNavigator };
            _specialFeatureSearchServiceProxy.Expect(x => x.GetUrl(null)).Return("https://localhost/LIWeb/documents?url=https%3a%2f%2fnavigator.nl%2fbwb%2fBWBR0041983%3fartikel%3dI&ucs=706B9A9477CD94A044B1F79821E61C8BF2902D3A").IgnoreArguments();
            const string expectedRedirectUrl = "https://localhost/LIWeb/documents?url=https%3a%2f%2fnavigator.nl%2fbwb%2fBWBR0041983%3fartikel%3dI&ucs=706B9A9477CD94A044B1F79821E61C8BF2902D3A";

            //Act
            var result = _target.Index(request);

            //Assert
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result, typeof(RedirectResult));
            var actualRedirectUrl = result as RedirectResult;
            Assert.IsNotNull(actualRedirectUrl);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualRedirectUrl.Url));
            Assert.AreEqual(expectedRedirectUrl, actualRedirectUrl.Url);
        }

        #endregion
    }
}
