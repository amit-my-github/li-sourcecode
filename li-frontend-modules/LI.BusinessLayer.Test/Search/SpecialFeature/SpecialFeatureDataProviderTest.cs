using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.SpecialFeature
{
    /// <summary>
    /// Special feture data provider test.
    /// </summary>
    [TestClass]
    public class SpecialFeatureDataProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISpecialFeatureDataProvider _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _target = new SpecialFeatureDataProvider(subSiteCode, _mockAppUserRepository.Object, _mockAccessCodeFilterProvider.Object, MockSolrSearcher.Object)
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

        #region Methods

        /// <summary>
        /// Scenario: Test "GetUrl" method with null request.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetUrlWithNullRequestTest()
        {
            //Act
            var actual = _target.GetUrl(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetUrl" method with for law navigation link without user identifier.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetUrlWithoutUserIdentifierTest()
        {
            //Arrange
            var request = new SpecialFeatureDataRequest { DocumentId = "22075627", Name = SpecialFeatureLinkType.LawNavigator };

            //Act
            var actual = _target.GetUrl(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetUrl" method with for law navigation link without document identifier.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetUrlWithoutDocumentIdentifierTest()
        {
            //Arrange
            var request = new SpecialFeatureDataRequest {UserId = 114907, Name = SpecialFeatureLinkType.LawNavigator };

            //Act
            var actual = _target.GetUrl(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetUrl" method with for law navigation link without document identifier.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetUrlWithoutDocumentLinkTypeTest()
        {
            //Arrange
            var request = new SpecialFeatureDataRequest { UserId = 114907, DocumentId = "52366253" };

            //Act
            var actual = _target.GetUrl(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetUrl" method with invalid special feature link request.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetUrlWithInvalidDocumentLinkTypeTest()
        {
            //Arrange
            var request = new SpecialFeatureDataRequest { UserId = 114907, DocumentId = "22075627", Name = SpecialFeatureLinkType.LawHistory };

            //Act
            var actual = _target.GetUrl(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetUrl" method with for law navigator link.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetUrlForLawNavigatorRequestTest()
        {
            //Arrange
            var request = new SpecialFeatureDataRequest {DocumentId = "22075627", Name = SpecialFeatureLinkType.LawNavigator, UserId = 114907};
            const string expectedLawNavigatorUrl = "https://localhost/LIWeb/documents?sf=LAW_NAVIGATOR&url=https%3a%2f%2fnavigator.nl%2fbwb%2fBWBR0041875%3fartikel%3dC36625231&ucs=354327440ad63c03046252a777a217236db6cd88e688f9797d9216f18591932b703b2bbe17b097dc50ab22e0de4835e08e33e9ada9568917855a3aa6d83e8dbc";
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData);

            //Act
            var actualLawNavigatorUrl = _target.GetUrl(request);

            //Assert
            Assert.IsNotNull(actualLawNavigatorUrl);
            Assert.AreEqual(expectedLawNavigatorUrl, actualLawNavigatorUrl);
        }

        /// <summary>
        /// Scenario: Test "GetUrl" method with for treaty link.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetUrlForTreatyRequestTest()
        {
            //Arrange
            var request = new SpecialFeatureDataRequest { DocumentId = "22075627", Name = SpecialFeatureLinkType.Treaty, UserId = 114907 };
            const string expectedTreatyUrl = "https://localhost/LIWeb/documents?url=http%3a%2f%2fverdragenbank.overheid.nl%2fverdragen%2f010974&ucs=2036f1e99ef4318b34be231939b894ed13d3452c6f9006d6ce23ea5a507b13d2976f15b508eac43061d238be0dffd76f1152a4748b357b8958f7faebf0948b88";
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData);

            //Act
            var actualTreatyUrl = _target.GetUrl(request);

            //Assert
            Assert.IsNotNull(actualTreatyUrl);
            Assert.AreEqual(expectedTreatyUrl, actualTreatyUrl);
        }

        /// <summary>
        /// Scenario: Test "GetUrl" method with for law navigator link without verifying access-code check.
        /// Expectation: Result should match with all expectations.
        ///</summary>
        [TestMethod]
        public void GetUrlWithInvalidParameterTest()
        {
            //Act
            var actualLawNavigatorUrl = _target.GetUrl("22075627", string.Empty);

            //Assert
            Assert.IsNull(actualLawNavigatorUrl);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetUrl" method to get url from specific special feature which document doesn't have.
        /// Expectation: Result should match with all expectations.
        ///</summary>
        [TestMethod]
        public void GetUrlWhereNoSuchSpecialFeatureExistTest()
        {
            //Arrange
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForLawReference);

            //Act
            var actualLawNavigatorUrl = _target.GetUrl("10001", SpecialFeatureLinkType.Treaty);

            //Assert
            Assert.IsNull(actualLawNavigatorUrl);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetUrl" method with for law navigator link without verifying access-code check.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetUrlWithDocumentIdAndSpecialFeatureNameTest()
        {
            //Arrange            
            const string expectedLawNavigatorUrl = "https://navigator.nl/bwb/BWBR0041875?artikel=C36625231";
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData);

            //Act
            var actualLawNavigatorUrl = _target.GetUrl("22075627", SpecialFeatureLinkType.LawNavigator);

            //Assert
            Assert.IsNotNull(actualLawNavigatorUrl);
            Assert.AreEqual(expectedLawNavigatorUrl, actualLawNavigatorUrl);
        }

        /// <summary>
        /// Scenario: Test method with request is null
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetSpecialFeatureDocumentsTestWithNullRequest()
        {
            //Act
            var actual = _target.GetSpecialFeatureDocuments(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method when request has invalid user identifier.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetSpecialFeatureDocumentsWithInvalidUserIdTest()
        {
            //Arrange
            var request = new SpecialFeatureOptionRequest();
            request.DocumentIds.AddRange(new [] {"100001", "100002", "100003"});

            //Act
            var actual = _target.GetSpecialFeatureDocuments(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method when request has wrong user identifier which does not belongs to any company or not active.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetSpecialFeatureDocumentsWithWrongUserIdTest()
        {
            //Arrange
            var request = new SpecialFeatureOptionRequest {UserId = 114908};
            request.DocumentIds.AddRange(new[] { "100001", "100002", "100003" });
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns((int?) null);

            //Act
            var actual = _target.GetSpecialFeatureDocuments(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method when request does not have document identifiers.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetSpecialFeatureDocumentsWithoutDocumentIdsTest()
        {
            //Arrange
            var request = new SpecialFeatureOptionRequest {UserId = 114907};

            //Act
            var actual = _target.GetSpecialFeatureDocuments(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with valid request.
        /// Expectation: Result should be null. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSpecialFeatureDocumentsTest()
        {
            //Arrange
            const string expectedDocumentId = "22075627";
            ICollection<ISolrQuery> actualFilterQueries = null;
            var request = new SpecialFeatureOptionRequest { UserId = 114907 };
            request.DocumentIds.AddRange(new[] { "22075627", "100002", "100003" });
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configKeys, QueryBuilder queryBuilder) =>
            {
                actualFilterQueries = queryBuilder.FilterQueries;
            }).Returns(ResultTestData);

            //Act
            var actual = _target.GetSpecialFeatureDocuments(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.HasItem());
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(expectedDocumentId, actual.FirstOrDefault().GetValue<string>(SearchIndex.Id));
            Assert.IsNotNull(actualFilterQueries);
            Assert.AreEqual(2, actualFilterQueries.Count);
        }

        #endregion

        #region TestData
        
        /// <summary>
        /// Gets the law navigator result test data.
        /// </summary>
        /// <value>
        /// The law navigator result test data.
        /// </value>
        public static SolrResult ResultTestData
        {
            get
            {
                var result = new SolrResult
                {
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                              new DocumentField(SearchIndex.Id, "22075627"),
                              new DocumentField(SearchIndex.SpecialFeatures, new [] {"LAW_HISTORY|fq={!simple qf=SearchNumbers v=\"STCRT/2019/005620\"}",
                                              "LAW_NAVIGATOR|link=https://navigator.nl/bwb/BWBR0041875?artikel=C36625231",
                                              "LAW_REFERENCE|SearchNumbers",
                                              "MENTIONS|fq={!raw%20f=Text_Text_2}BWBR0041875/C36625231",
                                              "TREATY|link=http://verdragenbank.overheid.nl/verdragen/010974"
                                }),
                              new DocumentField(SearchIndex.SearchNumbers, new [] {"BWBR0041875/C36625231", "BWBR0041875/C36625232"})
                            }
                        }    
                    }
                };
                return result;
            }
        }

        /// <summary>
        /// Gets the result test data for law reference.
        /// </summary>
        /// <value>
        /// The result test data for law reference.
        /// </value>
        public static SolrResult ResultTestDataForLawReference
        {
            get
            {
                var result = new SolrResult
                {
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                              new DocumentField(SearchIndex.Id, "10001"),
                              new DocumentField(SearchIndex.SpecialFeatures, new [] {"LAW_HISTORY|fq={!simple qf=SearchNumbers v=\"STCRT/2019/005620\"}",
                                              "LAW_NAVIGATOR|link=https://navigator.nl/bwb/BWBR0041875?artikel=C36625231",
                                              "LAW_REFERENCE|SearchNumbers",
                                              "MENTIONS|fq={!raw%20f=Text_Text_2}BWBR0041875/C36625231"}),
                              new DocumentField(SearchIndex.SearchNumbers, new [] {"BWBR0041875/C36625231", "BWBR0041875/C36625232"})
                            }
                        }
                    }
                };
                return result;
            }
        }

        #endregion
    }
}
