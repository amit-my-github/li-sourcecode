using LI.SolrClient.Core.DataType;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Search.Facet
{
    /// <summary>
    /// Solr facet range test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SolrFacetRangeTest : TestBase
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
        /// Scenario: Test for SolrFacetRange Constructor with SolrDate
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void SolrFacetRangeConstructorWithSolrDateTest()
        {
            //Arrange
            const string field = "DatePublication";

            //Act
            var facet = new SolrFacetRange(field, new SolrDate(new DateTime(2000,01,01), true), "NOW")
            {
                Gap = "+1YEAR",
                HardEnd = true,
                Include = "lower",
                Other = "before",
                Method = "filter",
                MinCount = 2
            };
            var queryParams = FacetSerializer.Serialize(facet);

            //Assert
            Assert.AreEqual(9, queryParams.Count);
            Assert.AreEqual("facet.range", queryParams[0].Key);
            Assert.AreEqual("DatePublication", queryParams[0].Value);
            Assert.AreEqual("f.DatePublication.facet.range.start", queryParams[1].Key);
            Assert.AreEqual("2000-01-01T00:00:00.000Z", queryParams[1].Value);
            Assert.AreEqual("f.DatePublication.facet.range.end", queryParams[2].Key);
            Assert.AreEqual("NOW", queryParams[2].Value);
            Assert.AreEqual("f.DatePublication.facet.range.gap", queryParams[3].Key);
            Assert.AreEqual("+1YEAR", queryParams[3].Value);
            Assert.AreEqual("f.DatePublication.facet.range.hardend", queryParams[4].Key);
            Assert.AreEqual("true", queryParams[4].Value);
            Assert.AreEqual("f.DatePublication.facet.range.include", queryParams[5].Key);
            Assert.AreEqual("lower", queryParams[5].Value);
            Assert.AreEqual("f.DatePublication.facet.range.other", queryParams[6].Key);
            Assert.AreEqual("before", queryParams[6].Value);
            Assert.AreEqual("f.DatePublication.facet.range.method", queryParams[7].Key);
            Assert.AreEqual("filter", queryParams[7].Value);
            Assert.AreEqual("f.DatePublication.facet.mincount", queryParams[8].Key);
            Assert.AreEqual("2", queryParams[8].Value);
        }

        /// <summary>
        /// Scenario: Test for SolrFacetRange Constructor with decimal
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void SolrFacetRangeConstructorWithSolrDecimalTest()
        {
            //Arrange
            const string field = "Price";
            const decimal start = 11.5M;
            const decimal end = 50.5M;

            //Act
            var facet = new SolrFacetRange(field, start, end)
            {
                Gap = "4",
                MinCount = 1
            };
            var queryParams = FacetSerializer.Serialize(facet);

            //Assert
            Assert.AreEqual(5, queryParams.Count);
            Assert.AreEqual("facet.range", queryParams[0].Key);
            Assert.AreEqual("Price", queryParams[0].Value);
            Assert.AreEqual("f.Price.facet.range.start", queryParams[1].Key);
            Assert.AreEqual("11.5", queryParams[1].Value);
            Assert.AreEqual("f.Price.facet.range.end", queryParams[2].Key);
            Assert.AreEqual("50.5", queryParams[2].Value);
            Assert.AreEqual("f.Price.facet.range.gap", queryParams[3].Key);
            Assert.AreEqual("4", queryParams[3].Value);
            Assert.AreEqual("f.Price.facet.mincount", queryParams[4].Key);
            Assert.AreEqual("1", queryParams[4].Value);
        }

        /// <summary>
        /// Scenario: Test for SolrFacetRange Constructor with Exclude options
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void SolrFacetRangeConstructorWithExcludeTest()
        {
            //Arrange
            const string field = "DatePublication";

            //Act
            var facet = new SolrFacetRange(field, new SolrDate(new DateTime(2000, 01, 01), true), "NOW")
            {
                Gap = "+1YEAR",
                HardEnd = true,
                Include = "lower",
                Other = "before",
                Method = "filter",
                MinCount = 2,
               
            };
            facet.ExcludedTags.Add("fc");
            var queryParams = FacetSerializer.Serialize(facet);

            //Assert
            Assert.AreEqual(9, queryParams.Count);
            Assert.AreEqual("facet.range", queryParams[0].Key);
            Assert.AreEqual("{!ex=fc }DatePublication", queryParams[0].Value);
            Assert.AreEqual("f.DatePublication.facet.range.start", queryParams[1].Key);
            Assert.AreEqual("2000-01-01T00:00:00.000Z", queryParams[1].Value);
            Assert.AreEqual("f.DatePublication.facet.range.end", queryParams[2].Key);
            Assert.AreEqual("NOW", queryParams[2].Value);
            Assert.AreEqual("f.DatePublication.facet.range.gap", queryParams[3].Key);
            Assert.AreEqual("+1YEAR", queryParams[3].Value);
            Assert.AreEqual("f.DatePublication.facet.range.hardend", queryParams[4].Key);
            Assert.AreEqual("true", queryParams[4].Value);
            Assert.AreEqual("f.DatePublication.facet.range.include", queryParams[5].Key);
            Assert.AreEqual("lower", queryParams[5].Value);
            Assert.AreEqual("f.DatePublication.facet.range.other", queryParams[6].Key);
            Assert.AreEqual("before", queryParams[6].Value);
            Assert.AreEqual("f.DatePublication.facet.range.method", queryParams[7].Key);
            Assert.AreEqual("filter", queryParams[7].Value);
            Assert.AreEqual("f.DatePublication.facet.mincount", queryParams[8].Key);
            Assert.AreEqual("2", queryParams[8].Value);
        }

        #endregion
    }
}
