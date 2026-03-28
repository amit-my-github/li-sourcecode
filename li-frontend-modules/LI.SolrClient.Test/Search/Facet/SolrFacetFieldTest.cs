using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.SolrClient.Test.Search.Facet
{
    /// <summary>
    /// Solr facet field test class
    /// </summary>
    [TestClass]
    public class SolrFacetFieldTest : TestBase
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
        /// Scenario: Test for SolrFacetField Constructor
        /// Expectation: Only facet.field generated
        ///</summary>
        [TestMethod]
        public void SolrFacetFieldConstructorTest()
        {
            //Arrange
            const string field = "Source";

            //Act
            var facet = new SolrFacetField(field);
            var queryParams = FacetSerializer.Serialize(facet);

            //Assert
            Assert.AreEqual(1, queryParams.Count);
            Assert.AreEqual(QueryStringParameter.FacetField, queryParams[0].Key);
            Assert.AreEqual(field, queryParams[0].Value);
        }

        /// <summary>
        /// Scenario: Test for SolrFacetField Constructor with all param
        /// Expectation: facet.field generated with other param
        ///</summary>
        [TestMethod]
        public void SolrFacetFieldConstructorWithAllParameterTest()
        {
            //Arrange
            const string field = "Source";

            //Act
            var facet = new SolrFacetField(field)
            {
                Prefix = new List<string> { "Asser" },
                Sort = FacetSortOrder.Count,
                Limit = -1,
                Offset = 0,
                MinCount = 1
            };

            var queryParams = FacetSerializer.Serialize(facet);

            //Assert
            Assert.AreEqual(6, queryParams.Count);
            Assert.AreEqual(QueryStringParameter.FacetField, queryParams[0].Key);
            Assert.AreEqual(field, queryParams[0].Value);
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, "f.{0}.{1}", field, QueryStringParameter.FacetPrefix), queryParams[1].Key);
            Assert.AreEqual("Asser", queryParams[1].Value);
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, "f.{0}.{1}", field, QueryStringParameter.FacetSort), queryParams[2].Key);
            Assert.AreEqual("count", queryParams[2].Value);
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, "f.{0}.{1}", field, QueryStringParameter.FacetLimit), queryParams[3].Key);
            Assert.AreEqual("-1", queryParams[3].Value);
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, "f.{0}.{1}", field, QueryStringParameter.FacetOffset), queryParams[4].Key);
            Assert.AreEqual("0", queryParams[4].Value);
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, "f.{0}.{1}", field, QueryStringParameter.FacetMinimumCount), queryParams[5].Key);
            Assert.AreEqual("1", queryParams[5].Value);
        }

        /// <summary>
        /// Scenario: Test for SolrFacetField Constructor with local params and all param
        /// Expectation: facet.field generated with other param
        ///</summary>
        [TestMethod]
        public void SolrFacetFieldConstructorWithLocalParamsAndAllParameterTest()
        {
            //Arrange
            const string field = "Source_HF";

            //Act
            var facet = new SolrFacetField(field)
            {
                Prefix = new List<string> { "2|500_Naslagwerken|250_NDFR Modellen|", "1|600_Boeken|" }

            };

            var queryParams = FacetSerializer.Serialize(facet);

            //Assert
            Assert.AreEqual(2, queryParams.Count);
            Assert.AreEqual(QueryStringParameter.FacetField, queryParams[0].Key);
            Assert.AreEqual("{!key=LPF|f0|Source_HF facet.prefix=\"2|500_Naslagwerken|250_NDFR Modellen|\"}" + field, queryParams[0].Value);
            Assert.AreEqual(QueryStringParameter.FacetField, queryParams[1].Key);
            Assert.AreEqual("{!key=LPF|f1|Source_HF facet.prefix=\"1|600_Boeken|\"}" + field, queryParams[1].Value);
        }

        /// <summary>
        /// Scenario: Test for SolrFacetField Constructor with excluded tags
        /// Expectation: facet.field include the excluded tags.
        ///</summary>
        [TestMethod]
        public void SolrFacetFieldWithTagTest()
        {
            //Arrange
            const string field = "Source_HF";

            //Act
            var facet = new SolrFacetField(field)
            {
                ExcludedTags = { "fc" }
            };
            var queryParams = FacetSerializer.Serialize(facet);

            //Assert
            Assert.AreEqual(1, queryParams.Count);
            Assert.AreEqual("{!ex=fc }" + field, queryParams[0].Value);
        }

        #endregion
    }
}
