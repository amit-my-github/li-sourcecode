using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Digibieb
{
    /// <summary>
    /// Digibieb Navigation Utility Test Class
    /// </summary>
    [TestClass]
    public class DigibiebNavigationUtilityTest : TestBase
    {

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
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
        }

        /// <summary>
        /// The test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Scenario: Method is verifying test of retrieving of solr filter.
        /// Expectation: Expected result return solr filter query
        /// </summary>
        [TestMethod]
        public void GetByNameWithUnknownFilterTest()
        {
            //Act
            var actual = DigibiebNavigationUtility.GetByName("abc");
            
            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Method is verifying test of retrieving of solr filter.
        /// Expectation: Expected result return solr filter query
        /// </summary>
        [TestMethod]
        public void RecentlyPublishedWeeklyBookTest()
        {
            //Arrange
            var query = new SolrRangeQuery<SolrDate?>(SearchIndex.DatePublication, new SolrDate(DateTime.Now.AddDays(-7).Date, true), new SolrDate(DateTime.Now.Date, true));
            var expected = QuerySerializer.Serialize(query);

            //Act
            var actual = DigibiebNavigationUtility.GetByName(DigibiebShopFilterType.RecentlyPublishedWeeklyBooks);
            
            //Assert
            Assert.IsNotNull(actual);
            var solrQuery = QuerySerializer.Serialize(actual.Filter);
            Assert.AreEqual(expected, solrQuery, "Expected solr range query should be same");
        }

        /// <summary>
        /// Scenario: Method is verifying test of retrieving of solr filter.
        /// Expectation: Expected result return solr filter query
        /// </summary>
        [TestMethod]
        public void RecentlyPublishedMonthlyBookTest()
        {
            //Arrange
            var query = new SolrRangeQuery<SolrDate?>(SearchIndex.DatePublication, new SolrDate(DateTime.Now.AddDays(-30).Date, true), new SolrDate(DateTime.Now.Date, true));
            var expected = QuerySerializer.Serialize(query);

            //Act
            var actual = DigibiebNavigationUtility.GetByName(DigibiebShopFilterType.RecentlyPublishedMonthlyBooks);
            
            //Assert
            Assert.IsNotNull(actual);
            var solrQuery = QuerySerializer.Serialize(actual.Filter);
            Assert.AreEqual(expected, solrQuery, "Expected solr range query should be same");
        }

        /// <summary>
        /// Scenario: Method is verifying test of retrieving of solr filter.
        /// Expectation: Expected result return solr filter query
        /// </summary>
        [TestMethod]
        public void RecentlyAddedWeeklyBookTest()
        {
            //Arrange
            var query = new SolrRangeQuery<SolrDate?>(SearchIndex.DateAdd, new SolrDate(DateTime.Now.AddDays(-7).Date, true), new SolrDate(DateTime.Now.Date, true));
            var expected = QuerySerializer.Serialize(query);

            //Act
            var actual = DigibiebNavigationUtility.GetByName(DigibiebShopFilterType.RecentlyAddedWeeklyBooks);
            
            //Assert
            Assert.IsNotNull(actual);
            var solrQuery = QuerySerializer.Serialize(actual.Filter);
            Assert.AreEqual(expected, solrQuery, "Expected solr range query should be same");
        }

        /// <summary>
        /// Scenario: Method is verifying test of retrieving of solr filter.
        /// Expectation: Expected result return solr filter query
        /// </summary>
        [TestMethod]
        public void RecentlyAddedMonthlyBookTest()
        {
            //Arrange
            var query = new SolrRangeQuery<SolrDate?>(SearchIndex.DateAdd, new SolrDate(DateTime.Now.AddDays(-30).Date, true), new SolrDate(DateTime.Now.Date, true));
            var expected = QuerySerializer.Serialize(query);

            //Act
            var actual = DigibiebNavigationUtility.GetByName(DigibiebShopFilterType.RecentlyAddedMonthlyBooks);
            
            //Assert
            Assert.IsNotNull(actual);
            var solrQuery = QuerySerializer.Serialize(actual.Filter);
            Assert.AreEqual(expected, solrQuery, "Expected solr range query should be same");
        }

        /// <summary>
        /// Scenario: Method is verifying retrieving of all json filter navigation query.
        /// Expectation: Expected result return solr json facet.
        /// </summary>
        [TestMethod]
        public void GetAllJsonFacetsTest()
        {
            //Act
            var actual = DigibiebNavigationUtility.GetLatestPublicationBooksFacets();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Count);
        }

        /// <summary>
        /// Scenario: Method is verifying retrieving of all navigation query.
        /// Expectation: Expected result return json facet and facet queries.
        /// </summary>
        [TestMethod]
        public void GetAllNavigationFilterTest()
        {
            //Act
            var actual = DigibiebNavigationUtility.GetAllNavigationFilter();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(13, actual.Count);
        }

        /// <summary>
        /// Scenario: Method is verifying retrieving recently weekly added book filter query.
        /// Expectation: Result should be match with expected result 
        /// </summary>
        [TestMethod]
        public void GetFilterForRecentlyAddedWeeklyBooksTest()
        {
            //Arrange
            var value = new List<string>
            {
                "timestamp:RAWB",
            };
            var filters = NavigationUtility.ParseNavigation(value);

            //Act
            var actual = DigibiebNavigationUtility.GetFilter(filters[1], null);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test GetFilter method with null
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetFilterNullTest()
        {
            //Act
            var actual = DigibiebNavigationUtility.GetFilter(null, null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Method is verifying retrieving publisher filter query.
        /// Expectation: Result should be match with expected result
        /// </summary>
        [TestMethod]
        public void GetFilterForRecentlyPublishedWeeklyBooks()
        {
            //Arrange
            var value = new List<string>
            {
                "PublicationDate:RPWB",
            };
            var filters = NavigationUtility.ParseNavigation(value);

            //Act
            var actual = DigibiebNavigationUtility.GetFilter(filters[1], null);

            //Assert
            Assert.IsNotNull(actual);
        }


        /// <summary>
        /// Scenario: Method is verifying retrieving source filter query.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetSourcesFilterTest()
        {
            //Arrange
            var value = new List<string>
            {
                "Source:Verbintenissen uit andere bron dan onrechtmatige daad of overeenkomst - druk: 3 - 2017",
            };
            var filters = NavigationUtility.ParseNavigation(value);

            //Act
            var actual = DigibiebNavigationUtility.GetFilter(filters[1], new List<int?> { 12345 });

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Method is verifying retrieving publisher filter query. 
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void GetPublisherFilterTest()
        {
            //Arrange
            var value = new List<string>
            {
                "Kluwer:Ars",
            };
            var filters = NavigationUtility.ParseNavigation(value);

            //Act
            var actual = DigibiebNavigationUtility.GetFilter(filters[1], null);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Method is verifying retrieving publisher year group filter query. 
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void GetPublicationYearGroupFilterTest()
        {
            //Arrange
            var value = new List<string>
            {
                "PublicationYearGroup:2000-2009",
            };
            var filters = NavigationUtility.ParseNavigation(value);

            //Act
            var actual = DigibiebNavigationUtility.GetFilter(filters[1], null);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Method is verifying retrieving publication year filter query. 
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void GetPublicationDateYearTest()
        {
            //Arrange
            var value = new List<string>
            {
                "PublicationDateYear:2009",
            };
            var filters = NavigationUtility.ParseNavigation(value);

            //Act
            var actual = DigibiebNavigationUtility.GetFilter(filters[1], null);

            //Assert
            Assert.IsNotNull(actual);
        }

        #endregion


    }
}