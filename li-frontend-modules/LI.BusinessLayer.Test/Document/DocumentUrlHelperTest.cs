using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Document URL helper test class
    /// </summary>
    [TestClass]
    public class DocumentUrlHelperTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentUrlHelper _target;

        /// <summary>
        /// The mock document URL fallback cache
        /// </summary>
        private Mock<IDocumentUrlFallbackCache> _mockDocumentUrlFallbackCache;

        /// <summary>
        /// The mock document URL service invoker
        /// </summary>
        private Mock<IDocumentUrlServiceInvoker> _mockDocumentUrlServiceInvoker;

        /// <summary>
        /// The mock special feature data provider
        /// </summary>
        private Mock<ISpecialFeatureDataProvider> _mockSpecialFeatureDataProvider;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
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
            _mockDocumentUrlFallbackCache = new Mock<IDocumentUrlFallbackCache>();
            _mockDocumentUrlServiceInvoker = new Mock<IDocumentUrlServiceInvoker>();
            _mockSpecialFeatureDataProvider = new Mock<ISpecialFeatureDataProvider>();
            _target = new DocumentUrlHelper(SubSiteCode.LegalIntelligence, _mockDocumentUrlFallbackCache.Object, _mockDocumentUrlServiceInvoker.Object, _mockSpecialFeatureDataProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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

        #region Test methods

        /// <summary>
        /// Scenario: Test "GetContentViewerRedirectUrl" method with invalid argument.
        /// Expectation: It should return empty result.
        /// </summary>
        [TestMethod]
        public void GetContentViewerRedirectUrlWithInvalidArgumentTest()
        {
            //Act
            var actual = _target.GetContentViewerRedirectUrl("1", string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(string.IsNullOrWhiteSpace(actual));
            _mockDocumentUrlFallbackCache.Verify(x => x.IsUrlPrefixExist(It.IsAny<string>()), Times.Never);
            _mockDocumentUrlServiceInvoker.Verify(x => x.Invoke(It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetContentViewerRedirectUrl" method with url prefix not exist.
        /// Expectation: It should return input url.
        /// </summary>
        [TestMethod]
        public void GetContentViewerRedirectUrlWithUrlPrefixNotExistenceTest()
        {
            //Arrange
            var url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:RVS:2020:283";
            _mockDocumentUrlFallbackCache.Setup(x => x.IsUrlPrefixExist(It.IsAny<string>())).Returns(false);

            //Act
            var actual = _target.GetContentViewerRedirectUrl("1", url);

            //Assert
            Assert.IsNotNull(actual);
            _mockDocumentUrlServiceInvoker.Verify(x => x.Invoke(It.IsAny<string>()), Times.Never);
            Assert.AreEqual(url, actual);
        }

        /// <summary>
        /// Scenario: Test "GetContentViewerRedirectUrl" method to get document url.
        /// Expectation: It should return document url.
        /// </summary>
        [TestMethod]
        public void GetContentViewerRedirectUrlFromServiceTest()
        {
            //Arrange
            var expectedUrl = "https://uitspraken.rechtspraak.nl/inziendocument?id=ECLI:NL:HR:2020:166";
            _mockDocumentUrlFallbackCache.Setup(x => x.IsUrlPrefixExist(It.IsAny<string>())).Returns(true);
            _mockDocumentUrlServiceInvoker.Setup(x => x.Invoke(It.IsAny<string>())).Returns(expectedUrl);            

            //Act
            var actual = _target.GetContentViewerRedirectUrl("1", "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:RVS:2020:283");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual);
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeatureUrl" method to get url from special feature metadata of document.
        /// Expectation: It should return document url.
        /// </summary>
        [TestMethod]
        public void GetSpecialFeatureUrlWithoutSpecialFeatureTest()
        {
            //Act
            var actual = _target.GetSpecialFeatureUrl("1122536", null);

            //Arrange
            Assert.IsNull(actual);
            _mockSpecialFeatureDataProvider.Verify(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeatureUrl" method to get url from special feature metadata of document.
        /// Expectation: It should return document url.
        /// </summary>
        [TestMethod]
        public void GetSpecialFeatureUrlTest()
        {
            //Arrange
            _mockSpecialFeatureDataProvider.Setup(x => x.GetUrl("22075627", SpecialFeatureLinkType.LawNavigator)).Returns("https://navigator.nl/bwb/BWBR0041875?artikel=C36625231");

            //Act
            var actual = _target.GetSpecialFeatureUrl("22075627", SpecialFeatureLinkType.LawNavigator);

            //Arrange
            Assert.IsNotNull(actual);
            _mockSpecialFeatureDataProvider.Verify(x => x.GetUrl("22075627", SpecialFeatureLinkType.LawNavigator), Times.Once);
        }

        #endregion

    }
}
