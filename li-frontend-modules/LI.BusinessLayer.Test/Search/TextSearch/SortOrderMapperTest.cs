using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.ObjectModel;

namespace LI.BusinessLayer.Test.Search.TextSearch
{
    /// <summary>
    /// Sort order mapper test class
    /// </summary>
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
        /// Scenario: Test method for "GetMapping" for PublicationDateDesc
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetMappingForPublicationDateDescTest()
        {
            //Arrange
            const string value = TextSearchSortOrder.PublicationDateDesc;

            //Act
            var actual = SortOrderMapper.GetMapping(value, CultureCode.DutchNetherlands) as Collection<SortOrder>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchIndex.DatePublication, actual[0].FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual[0].Order);
        }

        /// <summary>
        /// Scenario: Test method for "GetMapping" for EnactmentDateDesc
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetMappingForEnactmentDateDescTest()
        {
            //Arrange
            const string value = TextSearchSortOrder.EnactmentDateDesc;

            //Act
            var actual = SortOrderMapper.GetMapping(value, CultureCode.DutchNetherlands) as Collection<SortOrder>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchIndex.DateEnactment, actual[0].FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual[0].Order);
        }

        /// <summary>
        /// Scenario: Test method for "GetMapping" for PublicationDateAsc
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetMappingForPublicationDateAscTest()
        {
            //Arrange
            const string value = TextSearchSortOrder.PublicationDateAsc;

            //Act
            var actual = SortOrderMapper.GetMapping(value, CultureCode.DutchNetherlands) as Collection<SortOrder>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchIndex.DatePublication, actual[0].FieldName);
            Assert.AreEqual(SortingDirection.Asc, actual[0].Order);
        }

        /// <summary>
        /// Scenario: Test method for "GetMapping" for getting source publication date
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void GetMappingForSourcePublicationDateTest()
        {
            //Arrange
            const string value = SourceSearchSortOrder.PublicationDateDesc;

            //Act
            var actual = SortOrderMapper.GetMapping(value, CultureCode.DutchNetherlands) as Collection<SortOrder>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual(SearchIndex.SortNumber, actual[0].FieldName);
            Assert.AreEqual(SortingDirection.Asc, actual[0].Order);
            Assert.AreEqual(SearchIndex.DatePublication, actual[1].FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual[1].Order);
        }

        /// <summary>
        /// Scenario: Test method for "GetMapping" for getting source enactment date
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetMappingForSourceEnactmentDateTest()
        {
            //Arrange
            const string value = SourceSearchSortOrder.EnactmentDateDesc;

            //Act
            var actual = SortOrderMapper.GetMapping(value, CultureCode.DutchNetherlands) as Collection<SortOrder>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual(SearchIndex.DateEnactment, actual[0].FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual[0].Order);
            Assert.AreEqual(SearchIndex.SortNumber, actual[1].FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual[1].Order);
        }

        /// <summary>
        /// Scenario: Test method for "GetMapping" for getting source publication date reverse.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetMappingForSourcePublicationDateReverseTest()
        {
            //Arrange
            const string value = SourceSearchSortOrder.PublicationDateAsc;

            //Act
            var actual = SortOrderMapper.GetMapping(value, CultureCode.DutchNetherlands) as Collection<SortOrder>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual(SearchIndex.SortNumber, actual[0].FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual[0].Order);
            Assert.AreEqual(SearchIndex.DatePublication, actual[1].FieldName);
            Assert.AreEqual(SortingDirection.Asc, actual[1].Order);
        }

        /// <summary>
        /// Scenario: Test method for "GetMapping" for Score
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetMappingTest()
        {
            //Arrange
            const string value = null;

            //Act
            var actual = SortOrderMapper.GetMapping(value, CultureCode.DutchNetherlands) as Collection<SortOrder>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchIndex.Score, actual[0].FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual[0].Order);
        }

        /// <summary>
        /// Scenario: Test method for "GetMapping" of special feature search default sort option.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void GetMappingForSpecialFeatureSearchDefaultSortOrderTest()
        {
            //Arrange
            const string value = SpecialFeatureSearchSortOrder.Default;

            //Act
            var actual = SortOrderMapper.GetMapping(value, CultureCode.DutchNetherlands) as Collection<SortOrder>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Count);
            Assert.AreEqual(SearchIndex.SortNumber, actual[0].FieldName);
            Assert.AreEqual(SortingDirection.Asc, actual[0].Order);
            Assert.AreEqual(SearchIndex.DateEnactment, actual[1].FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual[1].Order);
            Assert.AreEqual(SearchIndex.DatePublication, actual[2].FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual[2].Order);
            Assert.AreEqual(SearchIndex.SearchNumber, actual[3].FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual[3].Order);
        }

        /// <summary>
        /// Scenario: Test method for "GetMapping" of special feature search default  with score sort option.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void GetMappingForSpecialFeatureSearchDefaultWithScoreSortOrderTest()
        {
            //Arrange
            const string value = SpecialFeatureSearchSortOrder.DefaultWithScore;

            //Act
            var actual = SortOrderMapper.GetMapping(value, CultureCode.DutchNetherlands) as Collection<SortOrder>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.Count);
            Assert.AreEqual(SearchIndex.Score, actual[0].FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual[0].Order);
            Assert.AreEqual(SearchIndex.SortNumber, actual[1].FieldName);
            Assert.AreEqual(SortingDirection.Asc, actual[1].Order);
            Assert.AreEqual(SearchIndex.DateEnactment, actual[2].FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual[2].Order);
            Assert.AreEqual(SearchIndex.DatePublication, actual[3].FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual[3].Order);
            Assert.AreEqual(SearchIndex.SearchNumber, actual[4].FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual[4].Order);
        }

        /// <summary>
        /// Scenario: Test method is verifying the mapping when passing parameter
        /// is set on publication-date.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void GetSortMappingOnPublicationDateTest()
        {
            //Arrange
            const string value = SourceSortOrder.PublicationDate;

            //Act
            var actual = SortOrderMapper.GetMapping(value, CultureCode.DutchNetherlands) as Collection<SortOrder>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(SearchIndex.DatePublication, actual[0].FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual[0].Order);
            Assert.AreEqual(SearchIndex.Id, actual[1].FieldName);
            Assert.AreEqual(SortingDirection.Asc, actual[1].Order);
        }

        /// <summary>
        /// Scenario: Test method is verifying the mapping when passing parameter
        /// is set on current content.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void GetSortMappingOnCurrentContentTest()
        {
            //Arrange
            const string value = SourceSortOrder.CurrentContent;

            //Act
            var actual = SortOrderMapper.GetMapping(value, CultureCode.DutchNetherlands) as Collection<SortOrder>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(SearchIndex.Score, actual[0].FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual[0].Order);
            Assert.AreEqual(SearchIndex.DatePublication, actual[1].FieldName);
            Assert.AreEqual(SortingDirection.Desc, actual[1].Order);
        }

        /// <summary>
        /// Scenario: Test method is verifying the mapping when passing parameter
        /// is set on publication title.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void GetSortMappingOnNameTest()
        {
            //Arrange
            const string value = SourceSortOrder.Name;

            //Act
            var actual = SortOrderMapper.GetMapping(value, CultureCode.DutchNetherlands) as Collection<SortOrder>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(SearchIndex.SortNumber, actual[0].FieldName);
            Assert.AreEqual(SortingDirection.Asc, actual[0].Order);

        }

        /// <summary>
        /// Scenario: Test method for "GetMapping" for Alphabetical sort order.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetMappingForAlphabeticalSortOrderTest()
        {
            //Arrange
            const string value = TextSearchSortOrder.Alphabetical;

            //Act
            var actual = SortOrderMapper.GetMapping(value, CultureCode.DutchNetherlands) as Collection<SortOrder>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchIndex.LowercaseTitle, actual[0].FieldName);
            Assert.AreEqual(SortingDirection.Asc, actual[0].Order);
        }
        #endregion
    }
}
