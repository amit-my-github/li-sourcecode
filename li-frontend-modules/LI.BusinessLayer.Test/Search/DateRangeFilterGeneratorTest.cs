using LI.BusinessLayer.Search;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Solr.Field;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.BusinessLayer.Test.Search
{
    /// <summary>
    /// Date range filter generator test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DateRangeFilterGeneratorTest : TestBase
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
        /// Scenario: Test method for "GetFilter" with null field.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetFilterWithNullFieldTest()
        {
            //Arrange
            DateTime? start = new DateTime(2010, 3, 6);
            DateTime? end = new DateTime(2011, 3, 16);

            //Act
            var actual = DateRangeFilterGenerator.GetFilter(null, start, end);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetFilter" without date range.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetFilterWithoutDateRangeTest()
        {
            //Arrange
            const string field = SearchIndex.DateAdd;
            
            //Act
            var actual = DateRangeFilterGenerator.GetFilter(field, null, null);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetFilter" with invalid date range.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetFilterWithInvalidDateRangeTest()
        {
            //Arrange
            const string field = SearchIndex.DateAdd;
            DateTime? start = new DateTime(2011, 3, 16);
            DateTime? end = new DateTime(2010, 3, 6);

            //Act
            var actual = DateRangeFilterGenerator.GetFilter(field, start, end);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetFilter" with invalid date range.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetFilterWithISameDateTest()
        {
            //Arrange
            const string field = SearchIndex.DateAdd;
            DateTime? start = new DateTime(2011, 3, 16);
            DateTime? end = new DateTime(2011, 3, 16, 13, 23, 45);

            //Act
            var actual = DateRangeFilterGenerator.GetFilter(field, start, end);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("DateAdd:[2011-03-16T00:00:00.000Z TO 2011-03-16T00:00:00.000Z]", QuerySerializer.Serialize(actual));
        }

        /// <summary>
        /// Scenario: Test method for "GetFilter".
        /// Expectation: Result should match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetFilterTest()
        {
            //Arrange
            const string field = SearchIndex.DateAdd;
            DateTime? start = new DateTime(2011, 3, 16);
            DateTime? end = new DateTime(2015, 4, 4, 13, 23, 45);

            //Act
            var actual = DateRangeFilterGenerator.GetFilter(field, start, end);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("DateAdd:[2011-03-16T00:00:00.000Z TO 2015-04-04T00:00:00.000Z]", QuerySerializer.Serialize(actual));
        }

        /// <summary>
        /// Scenario: Test method for "GetFilter" for PublicationDate.
        /// Expectation: Result should match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetFilterForPublicationDateTest()
        {
            //Arrange
            const string field = SearchIndex.DatePublication;
            DateTime? start = new DateTime(2011, 3, 16);
            DateTime? end = new DateTime(2015, 4, 4, 13, 23, 45);

            //Act
            var actual = DateRangeFilterGenerator.GetFilter(field, start, end);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("DatePublication:[2011-03-16T00:00:00.000Z TO 2015-04-04T00:00:00.000Z]", QuerySerializer.Serialize(actual));
        }

        /// <summary>
        /// Scenario: Test method for "GetFilter" with first day of year.
        /// Expectation: Result should match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetFilterWithFirstDayOfYearTest()
        {
            //Arrange
            const string field = SearchIndex.DateAdd;
            DateTime? start = new DateTime(2013, 1, 1);
            DateTime? end = new DateTime(2015, 4, 4, 13, 23, 45);

            //Act
            var actual = DateRangeFilterGenerator.GetFilter(field, start, end);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("DateAdd:[2013-01-01T00:00:00.000Z TO 2015-04-04T00:00:00.000Z]", QuerySerializer.Serialize(actual));
        }

        /// <summary>
        /// Scenario: Test method for "GetFilter" with first day of year.
        /// Expectation: Result should match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetFilterWithFirstDayOfYearForPublicationDateTest()
        {
            //Arrange
            const string field = SearchIndex.DatePublication;
            DateTime? start = new DateTime(2013, 1, 1);
            DateTime? end = new DateTime(2015, 4, 4, 13, 23, 45);

            //Act
            var actual = DateRangeFilterGenerator.GetFilter(field, start, end);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("DatePublication:[2013-01-01T00:00:00.000Z TO 2015-04-04T00:00:00.000Z]", QuerySerializer.Serialize(actual));
        }

        /// <summary>
        /// Scenario: Test method for "GetFilter" with last day of year.
        /// Expectation: Result should match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetFilterWithLastDayOfYearTest()
        {
            //Arrange
            const string field = SearchIndex.DateAdd;
            DateTime? start = new DateTime(2013, 5, 10);
            DateTime? end = new DateTime(2015, 12, 31);

            //Act
            var actual = DateRangeFilterGenerator.GetFilter(field, start, end);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("DateAdd:[2013-05-10T00:00:00.000Z TO 2015-12-31T00:00:00.000Z]", QuerySerializer.Serialize(actual));
        }

        /// <summary>
        /// Scenario: Test method for "GetFilter" with last day of year.
        /// Expectation: Result should match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetFilterWithLastDayOfYearForPublicationDateTest()
        {
            //Arrange
            const string field = SearchIndex.DatePublication;
            DateTime? start = new DateTime(2013, 5, 10);
            DateTime? end = new DateTime(2015, 12, 31);

            //Act
            var actual = DateRangeFilterGenerator.GetFilter(field, start, end);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("DatePublication:[2013-05-10T00:00:00.000Z TO 2015-12-31T00:00:00.000Z]", QuerySerializer.Serialize(actual));
        }

        /// <summary>
        /// Scenario: Test method for "GetFilter" with first day of year and last day of year.
        /// Expectation: Result should match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetFilterWithFirstDayOfYearAndLastDayOfYearTest()
        {
            //Arrange
            const string field = SearchIndex.DateAdd;
            DateTime? start = new DateTime(2013, 1, 1);
            DateTime? end = new DateTime(2015, 12, 31);

            //Act
            var actual = DateRangeFilterGenerator.GetFilter(field, start, end);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("DateAdd:[2013-01-01T00:00:00.000Z TO 2015-12-31T00:00:00.000Z]", QuerySerializer.Serialize(actual));
        }

        /// <summary>
        /// Scenario: Test method for "GetFilter" with first day of year and last day of year.
        /// Expectation: Result should match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetFilterWithFirstDayOfYearAndLastDayOfYearForPublicationDateTest()
        {
            //Arrange
            const string field = SearchIndex.DatePublication;
            DateTime? start = new DateTime(2013, 1, 1);
            DateTime? end = new DateTime(2015, 12, 31);

            //Act
            var actual = DateRangeFilterGenerator.GetFilter(field, start, end);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("DatePublication:[2013-01-01T00:00:00.000Z TO 2015-12-31T00:00:00.000Z]", QuerySerializer.Serialize(actual));
        }

        #endregion
    }
}