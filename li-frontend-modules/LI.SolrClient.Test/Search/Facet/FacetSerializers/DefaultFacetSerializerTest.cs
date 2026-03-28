using LI.SolrClient.Query.FieldSerializers;
using LI.SolrClient.Query.QuerySerializers;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Facet.FacetSerializers;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Search.Facet.FacetSerializers
{
    /// <summary>
    /// Default facet serializer test class
    /// </summary>
    [TestClass]
    public class DefaultFacetSerializerTest : TestBase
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
        /// Scenario: Test for CanHandleType method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void CanHandleTypeTest()
        {
            //Arrange
            var facetTypes = new[] { typeof(SolrFacetQuery), typeof(SolrFacetField), typeof(SolrFacetPivot) };
            const bool expected = true;

            //Act
            var target = new DefaultFacetSerializer(new DefaultQuerySerializer(new DefaultFieldSerializer()), new DefaultFieldSerializer());
            var actual = true;
            foreach (var facetType in facetTypes)
            {
                var result = target.CanHandleType(facetType);
                if (!result)
                {
                    actual = false;
                }
            }
            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
