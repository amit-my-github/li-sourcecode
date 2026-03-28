using LI.BusinessLayer.Search;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Search;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using IAppUserRepository = LI.Data.Repository.User.IAppUserRepository;

namespace LI.BusinessLayer.Test.Search
{
    /// <summary>
    /// Document count provider provider test class
    /// </summary>
    [TestClass]
    public class DocumentCountProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentCountProvider _target;

        /// <summary>
        /// The searcher
        /// </summary>
        private ISolrIndexSearcher _solrIndexSearcher;
        
        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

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
            _solrIndexSearcher = new SolrIndexSearcher(subSiteCode, MockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _target = new DocumentCountProvider(subSiteCode, _solrIndexSearcher, _mockAppUserRepository.Object)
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
        /// Scenario: Test method for "GetCountBySourcesForHomepage".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetCountBySourcesForHomepageTest()
        {
            //Arrange
            var response = ResultTestData();
            var request = new SourceListCountRequest
            {
                UserId = 11109,
                LastSearchDate = DateTime.Now.AddDays(-2),
                Source = "AB"
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(response);
            _mockAppUserRepository.Setup(x => x.GetLastLogOnDate(It.IsAny<int>())).Returns(new DateTime());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2 });

            //Act
            var actual = _target.GetCountBySourcesForHomepage(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(20, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetCountBySourcesForHomepage" with null.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetCountBySourcesForHomepageWithNullTest()
        {
            //Act
            var actual = _target.GetCountBySourcesForHomepage(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// result test data.
        /// </summary>
        /// <returns>
        /// Returns count data
        /// </returns>
        public static SolrResult ResultTestData()
        {
            return new SolrResult
            {
                NumberFound = 20
            };
        }

        #endregion

    }
}
