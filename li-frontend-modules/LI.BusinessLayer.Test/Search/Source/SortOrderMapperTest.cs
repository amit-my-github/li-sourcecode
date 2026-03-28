using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Source
{
    /// <summary>
    /// Sort order mapper test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SortOrderMapperTest : TestBase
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

        #region Methods

        /// <summary>
        /// Scenario: Test method for "GetMapping" for PublicationDate
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetMappingForPublicationDateTest()
        {
            //Arrange
            const string value = SourceSortOrder.PublicationDate;

            //Act
            var actual = SortOrderMapper.GetMapping(value, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchIndex.DatePublication, actual.ElementAt(0).FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual.ElementAt(0).Order);
        }

        /// <summary>
        /// Scenario: Test method for "GetMapping" for CurrentContent
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetMappingForCurrentContentTest()
        {
            //Arrange
            const string value = SourceSortOrder.CurrentContent;

            //Act
            var actual = SortOrderMapper.GetMapping(value, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchIndex.Score, actual.ElementAt(0).FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual.ElementAt(0).Order);
            Assert.AreEqual(SearchIndex.DatePublication, actual.ElementAt(1).FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual.ElementAt(1).Order);
        }

        /// <summary>
        /// Scenario: Test method for "GetMapping" for RelevanceDesc
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetMappingForRelevanceDescTest()
        {
            //Arrange
            const string value = SourceSortOrder.RelevanceDesc;

            //Act
            var actual = SortOrderMapper.GetMapping(value, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchIndex.Score, actual.ElementAt(0).FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual.ElementAt(0).Order);
        }

        /// <summary>
        /// Scenario: Test method for "GetMapping" for Name
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetMappingForNameTest()
        {
            //Arrange
            const string value = SourceSortOrder.Name;

            //Act
            var actual = SortOrderMapper.GetMapping(value, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchIndex.SortNumber, actual.ElementAt(0).FieldName);
            Assert.AreEqual(SortingDirection.Asc, actual.ElementAt(0).Order);
        }

        /// <summary>
        /// Scenario: Test method for "GetMapping" for Name and AlphabeticalFilter
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetMappingForNameAndAlphabeticalFilterTest()
        {
            //Arrange
            const string value = SourceSortOrder.Name;

            //Act
            var actual = SortOrderMapper.GetMapping(value, CultureCode.DutchNetherlands, true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchIndex.LowercaseTitle, actual.ElementAt(0).FieldName);
            Assert.AreEqual(SortingDirection.Asc, actual.ElementAt(0).Order);
        }

        /// <summary>
        /// Scenario: Test method for "GetMapping" with NULL value
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetMappingWithNullTest()
        {
            //Act
            var actual = SortOrderMapper.GetMapping(null, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchIndex.SortNumber, actual.ElementAt(0).FieldName);
            Assert.AreEqual(SortingDirection.Asc, actual.ElementAt(0).Order);
        }

        #endregion
    }
}