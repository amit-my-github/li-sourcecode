using LI.BusinessLayer.Logging.Cleanup;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace LI.BusinessLayer.Test.Logging.Cleanup
{
    /// <summary>
    /// Security log query provider test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SecurityLogQueryProviderTest : TestBase
    {

        #region Member variables

        /// <summary>The target</summary>
        private ISecurityLogQueryProvider _target;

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
            _target = new SecurityLogQueryProvider(SubSiteCode.DefaultSubSiteCode)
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
        /// Scenario: Get queries for security logs cleaner.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetQueriesTest()
        {
            //Arrange
            var expectedYearLogsCleanupDate = DateTime.Now.AddYears(-1).Date;
            var expectedEventsLogsToBeCleanBeforeYear = new[] { "1", "3", "4", "42", "99", "115", "117", "120", "121", "123", "129", "134", "135", "160", "161", "165", "172", "173", "198", "199", "200", "203", "212", "213", "255", "269", "214", "293", "294", "295" };

            var expectedTwoYearLogsCleanupDate = DateTime.Now.AddYears(-2).Date;
            var expectedEventsLogsToBeCleanBeforeTwoYears = new[] { "2", "116" };

            //Act
            var actual = _target.GetQueries();
            
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
            var actualCleanupLogsBeforeYearQuery = (SolrMultipleCriteriaQuery)actual.FirstOrDefault();
            Assert.IsNotNull(actualCleanupLogsBeforeYearQuery);
            Assert.AreEqual(QueryOperator.And, actualCleanupLogsBeforeYearQuery.Operator);
            Assert.AreEqual(2, actualCleanupLogsBeforeYearQuery.Queries.Count());
            var actualCleanupLogsDateBeforeYear = (SolrRangeQuery<SolrDate?>)actualCleanupLogsBeforeYearQuery.Queries.FirstOrDefault();
            Assert.IsNotNull(actualCleanupLogsDateBeforeYear);
            Assert.AreEqual(SecurityLogIndex.Timestamp, actualCleanupLogsDateBeforeYear.FieldName);
            Assert.IsNotNull(actualCleanupLogsDateBeforeYear.To);
            Assert.AreEqual(expectedYearLogsCleanupDate, actualCleanupLogsDateBeforeYear.To?.Value.Date);
            var actualCleanupLogEventsForYear = (SolrMultipleCriteriaQuery)actualCleanupLogsBeforeYearQuery.Queries.LastOrDefault();
            Assert.IsNotNull(actualCleanupLogEventsForYear);
            Assert.AreEqual(QueryOperator.Or, actualCleanupLogEventsForYear.Operator);
            Assert.AreEqual(1, actualCleanupLogEventsForYear.Queries.Count());
            var actualEventsToBeCleanBeforeYear = (SolrMultipleValueFieldQuery)actualCleanupLogEventsForYear.Queries.FirstOrDefault();
            Assert.IsNotNull(actualEventsToBeCleanBeforeYear);
            Assert.AreEqual(SecurityLogIndex.EventId, actualEventsToBeCleanBeforeYear.FieldName);
            CollectionAssert.AreEqual(expectedEventsLogsToBeCleanBeforeYear, actualEventsToBeCleanBeforeYear.FieldValues.ToArray());

            var actualCleanupLogsBeforeTwoYearsQuery = (SolrMultipleCriteriaQuery)actual.ElementAt(1);
            Assert.IsNotNull(actualCleanupLogsBeforeTwoYearsQuery);
            Assert.AreEqual(QueryOperator.And, actualCleanupLogsBeforeTwoYearsQuery.Operator);
            Assert.AreEqual(2, actualCleanupLogsBeforeTwoYearsQuery.Queries.Count());
            var actualCleanupLogsDateBeforeTwoYears = (SolrRangeQuery<SolrDate?>)actualCleanupLogsBeforeTwoYearsQuery.Queries.FirstOrDefault();
            Assert.IsNotNull(actualCleanupLogsDateBeforeTwoYears);
            Assert.AreEqual(SecurityLogIndex.Timestamp, actualCleanupLogsDateBeforeTwoYears.FieldName);
            Assert.IsNotNull(actualCleanupLogsDateBeforeTwoYears.To);
            Assert.AreEqual(expectedTwoYearLogsCleanupDate, actualCleanupLogsDateBeforeTwoYears.To?.Value.Date);
            var actualCleanupLogEventsForTwoYears = (SolrMultipleCriteriaQuery)actualCleanupLogsBeforeTwoYearsQuery.Queries.LastOrDefault();
            Assert.IsNotNull(actualCleanupLogEventsForTwoYears);
            Assert.AreEqual(QueryOperator.Or, actualCleanupLogEventsForTwoYears.Operator);
            Assert.AreEqual(1, actualCleanupLogEventsForTwoYears.Queries.Count());
            var actualEventsToBeCleanBeforeTwoYears = (SolrMultipleValueFieldQuery)actualCleanupLogEventsForTwoYears.Queries.FirstOrDefault();
            Assert.IsNotNull(actualEventsToBeCleanBeforeTwoYears);
            Assert.AreEqual(SecurityLogIndex.EventId, actualEventsToBeCleanBeforeTwoYears.FieldName);
            CollectionAssert.AreEqual(expectedEventsLogsToBeCleanBeforeTwoYears, actualEventsToBeCleanBeforeTwoYears.FieldValues.ToArray());
        }

        #endregion

    }
}
