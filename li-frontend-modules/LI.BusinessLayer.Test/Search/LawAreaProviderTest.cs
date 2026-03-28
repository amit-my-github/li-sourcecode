using LI.BusinessLayer.Search;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Search
{
    /// <summary>
    /// Law area provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LawAreaProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILawAreaProvider _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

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
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new LawAreaProvider(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object)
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
        /// Scenario: Test "GetLawAreas" method.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetLawAreasTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LawAreaResultTestData());

            //Act
            var actual = _target.GetLawAreas();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Law area result test data.
        /// </summary>
        /// <returns>
        /// Returns Law areas
        /// </returns>
        private static SolrResult LawAreaResultTestData()
        {
            return new SolrResult
            {
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        SearchIndex.LawArea,
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("Arbeids/Sociaal Recht (o.m. BW 7.10)", 200),
                            new KeyValuePair<string, int>("Algemeen", 100),
                            new KeyValuePair<string, int>("Bouwrecht", 100),
                            new KeyValuePair<string, int>("Mededinging", 50)
                        }
                    }
                }
            };
        }

        #endregion
    }
}