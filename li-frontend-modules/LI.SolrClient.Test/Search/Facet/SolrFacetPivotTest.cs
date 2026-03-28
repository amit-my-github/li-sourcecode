using LI.SolrClient.Core.DataType;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Search.Facet
{
    /// <summary>
    /// Solr facet pivot test class
    /// </summary>
    [TestClass]
    public class SolrFacetPivotTest : TestBase
    {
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
        /// Scenario: Test for SolrFacetPivot Constructor
        /// Expectation: facet.pivot generated
        ///</summary>
        [TestMethod]
        public void SolrFacetPivotConstructorTest()
        {
            //Act
            var facet = new SolrFacetPivot
            {
                Fields = new[] { new PivotFieldCollection("Publisher", "Source") }
            };
            var queryParams = FacetSerializer.Serialize(facet);

            //Assert
            Assert.AreEqual(1, queryParams.Count);
            Assert.AreEqual(QueryStringParameter.FacetPivot, queryParams[0].Key);
            Assert.AreEqual("Publisher,Source", queryParams[0].Value);
        }

        /// <summary>
        /// Scenario: Test for SolrFacetPivot Constructor with min count
        /// Expectation: facet.pivot and facet.pivot.mincount generated
        ///</summary>
        [TestMethod]
        public void SolrFacetPivotConstructorWithMinCountTest()
        {
            //Act
            var facet = new SolrFacetPivot
            {
                Fields = new[] { new PivotFieldCollection("Publisher", "Source") },
                MinCount = 1
            };
            var queryParams = FacetSerializer.Serialize(facet);

            //Assert
            Assert.AreEqual(2, queryParams.Count);
            Assert.AreEqual(QueryStringParameter.FacetPivot, queryParams[0].Key);
            Assert.AreEqual("Publisher,Source", queryParams[0].Value);
            Assert.AreEqual(QueryStringParameter.FacetPivotMinimumCount, queryParams[1].Key);
            Assert.AreEqual("1", queryParams[1].Value);
        }

        #endregion
    }
}
