using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using BookshopNavigationUtility = LI.BusinessLayer.AcademicBookshop.Navigation.NavigationUtility;

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// Academic Bookshop Navigation utility test class
    /// </summary>
    [TestClass]
    public class NavigationUtilityTest : TestBase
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
        /// Scenario: Test method for "GetFilter" with null.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void GetFilterWithNullTest()
        {
            //Act
            var actual = BookshopNavigationUtility.GetFilter(null);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetFilter".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetFilterTest()
        {
            //Arrange
            var rawFilters = new List<RawFilter>
            {
                CreateFilter(SearchIndex.LawArea, new List<string>
                {
                    "Ruimtelijk Bestuursrecht/Milieurecht/Energierecht",
                    "Vervoer:Verkeersrecht (o.m. BW 8)"
                }, false),
                CreateFilter(SearchIndex.Publisher, new List<string>
                {
                    "Diversen"
                }, false),
                CreateFilter(CustomNavigations.PublicationYearGroup, new List<string>
                {
                    "2010-heden",
                    "2000-2009"
                }, false),
                CreateFilter(CustomNavigations.PublicationDateYear, new List<string>
                {
                    "2010"
                }, false)
                
            };
            const string expected = "(LawArea:(\"Ruimtelijk Bestuursrecht\\/Milieurecht\\/Energierecht\" OR \"Vervoer\\:Verkeersrecht \\(o.m. BW 8\\)\") AND Publisher:(\"Diversen\") AND (DatePublication:[2010-01-01T00:00:00.000Z TO *] OR DatePublication:[2000-01-01T00:00:00.000Z TO 2009-12-31T00:00:00.000Z]) AND DatePublication:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z])";

            //Act
            var query = BookshopNavigationUtility.GetFilter(rawFilters);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetFilter" for single filter.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetFilterWithSingleFilterTest()
        {
            //Arrange
            var rawFilters = new List<RawFilter>
            {
                 CreateFilter(SearchIndex.Publisher, new List<string>
                {
                    "Diversen"
                }, false)
            };
            const string expected = "Publisher:(\"Diversen\")";

            //Act
            var query = BookshopNavigationUtility.GetFilter(rawFilters);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Creates the filter.
        /// </summary>
        /// <param name="field">The field.</param>
        /// <param name="values">The values.</param>
        /// <param name="isNegative">if set to <c>true</c> if negative.</param>
        /// <returns>Returns filter</returns>
        private static RawFilter CreateFilter(string field, ICollection<string> values, bool isNegative)
        {
            var filter = new RawFilter(field) {IsNegative = isNegative};
            filter.Values.AddRange(values);
            return filter;
        }

        #endregion

    }
}
