using LI.BusinessLayer.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Publisher;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Source
{
    /// <summary>
    /// Source list provider test class
    /// </summary>
    [TestClass]
    public class SourceListProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private SourceListProvider _target;

        /// <summary>
        /// The mock publication titles repository
        /// </summary>
        private Mock<IPublicationTitlesRepository> _mockPublicationTitlesRepository;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _mockPublicationTitlesRepository.SetupAllProperties();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new SourceListProvider(SubSiteCode.LegalIntelligence, _mockPublicationTitlesRepository.Object, _mockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// the test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Get publication display codes.
        /// Expectation: Result should match with all expectations
        /// </summary>
        [TestMethod]
        public void GetPublicationDisplayCodesTest()
        {
            //Arrange
            var publicationTitleIds = new List<int> { 15, 16, 622 };
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationDisplayCodes(It.IsAny<List<int>>())).Returns(new List<string> { "JB", "JOM", "JOR" });

            //Act
            var actual = _target.GetPublicationDisplayCodes(publicationTitleIds);

            //Assert
            Assert.IsNotNull(actual);
            CollectionAssert.AreEqual(new[] { "JB", "JOM", "JOR" }, actual.ToArray());
        }

        /// <summary>
        /// Scenario: Test get sources data from solr.
        /// Expectation: Response will be not null.
        /// </summary>
        [TestMethod]
        public void GetSourcesFromSolrTest()
        {
            //Arrange
            const string publisher = "Kluwer";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SourceResult);

            //Act
            var actual = _target.GetSourcesFromSolr(publisher);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get sources data
        /// Expectation: Response will be null.
        /// </summary>
        [TestMethod]
        public void GetSourcesFromSolrEmptyTest()
        {
            //Arrange
            const string publisher = "Kluwer";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var actual = _target.GetSourcesFromSolr(publisher);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the source result.
        /// </summary>
        /// <value>
        /// The source result.
        /// </value>
        private static SolrResult SourceResult => new SolrResult
        {
            FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
            {
                {
                    "Source", new List<KeyValuePair<string, int>>
                    {
                        new KeyValuePair<string, int>("ABkort", 52),
                        new KeyValuePair<string, int>("ARO", 83),
                        new KeyValuePair<string, int>("AB", 20)
                    }
                }
            }
        };

        #endregion
    }
}
