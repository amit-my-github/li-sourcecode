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
    /// Usage log query provider test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class UsageLogQueryProviderTest : TestBase
    {

        #region Member variables

        /// <summary>The target</summary>
        private IUsageLogQueryProvider _target;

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
            _target = new UsageLogQueryProvider(SubSiteCode.DefaultSubSiteCode)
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
        /// Scenario: Get queries for usage logs cleaner.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetQueriesTestForYearlyCleanupEvents()
        {
            //Arrange
            var expectedYearLogsCleanupDate = DateTime.Now.AddYears(-1).Date;
            var expectedEventsLogsToBeCleanBeforeYear = new[] { "14", "91", "92", "127", "138", "205", "218", "219", "256", "261", "265" };
            const string expectedSruXmlOperationPerformedEvent = "130";
            var expectedSearchTypeIdsOfSruXmlOperationPerformed = new[] {"80", "81"};
            
            //Act
            var actual = _target.GetQueries();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Count);

            var actualCleanupLogsBeforeYearQuery = (SolrMultipleCriteriaQuery)actual.ElementAt(0);
            Assert.AreEqual(QueryOperator.And, actualCleanupLogsBeforeYearQuery.Operator);
            Assert.AreEqual(2, actualCleanupLogsBeforeYearQuery.Queries.Count());
            var actualCleanupLogsDateBeforeYear = (SolrRangeQuery<SolrDate?>)actualCleanupLogsBeforeYearQuery.Queries.FirstOrDefault();
            Assert.IsNotNull(actualCleanupLogsDateBeforeYear);
            Assert.AreEqual(AppUsageIndex.Timestamp, actualCleanupLogsDateBeforeYear.FieldName);
            Assert.IsNotNull(actualCleanupLogsDateBeforeYear.To);
            Assert.AreEqual(expectedYearLogsCleanupDate, actualCleanupLogsDateBeforeYear.To?.Value.Date);
            var actualCleanupLogEventsForYear = (SolrMultipleCriteriaQuery)actualCleanupLogsBeforeYearQuery.Queries.LastOrDefault();
            Assert.IsNotNull(actualCleanupLogEventsForYear);
            Assert.AreEqual(QueryOperator.Or, actualCleanupLogEventsForYear.Operator);
            Assert.AreEqual(2, actualCleanupLogEventsForYear.Queries.Count());
            var actualEventsToBeCleanBeforeYear = (SolrMultipleValueFieldQuery)actualCleanupLogEventsForYear.Queries.FirstOrDefault();
            Assert.IsNotNull(actualEventsToBeCleanBeforeYear);
            Assert.AreEqual(AppUsageIndex.EventId, actualEventsToBeCleanBeforeYear.FieldName);
            CollectionAssert.AreEqual(expectedEventsLogsToBeCleanBeforeYear, actualEventsToBeCleanBeforeYear.FieldValues.ToArray());
            var actualEventsToBeCleanBeforeYearWithSearchTypeIds = (SolrMultipleCriteriaQuery)actualCleanupLogEventsForYear.Queries.LastOrDefault();
            Assert.IsNotNull(actualEventsToBeCleanBeforeYearWithSearchTypeIds);
            Assert.AreEqual(QueryOperator.And, actualEventsToBeCleanBeforeYearWithSearchTypeIds.Operator);
            Assert.AreEqual(2, actualEventsToBeCleanBeforeYearWithSearchTypeIds.Queries.Count());
            var actualSruXmlOperationPerformedEventQuery = (SolrFieldQuery) actualEventsToBeCleanBeforeYearWithSearchTypeIds.Queries.FirstOrDefault();
            Assert.IsNotNull(actualSruXmlOperationPerformedEventQuery);
            Assert.AreEqual(AppUsageIndex.EventId, actualSruXmlOperationPerformedEventQuery.FieldName);
            Assert.AreEqual(expectedSruXmlOperationPerformedEvent, actualSruXmlOperationPerformedEventQuery.FieldValue);
            var actualSearchTypeIdsOfSruXmlOperationPerformedForLogCleanupQuery = (SolrMultipleValueFieldQuery)actualEventsToBeCleanBeforeYearWithSearchTypeIds.Queries.LastOrDefault();
            Assert.IsNotNull(actualSearchTypeIdsOfSruXmlOperationPerformedForLogCleanupQuery);
            Assert.AreEqual(AppUsageIndex.SearchTypeId, actualSearchTypeIdsOfSruXmlOperationPerformedForLogCleanupQuery.FieldName);
            CollectionAssert.AreEqual(expectedSearchTypeIdsOfSruXmlOperationPerformed, actualSearchTypeIdsOfSruXmlOperationPerformedForLogCleanupQuery.FieldValues.ToArray());
        }

        /// <summary>
        /// Scenario: Get queries for usage logs cleaner.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetQueriesTestForMonthlyCleanupEvents()
        {
            //Arrange
            var expectedMonthlyLogCleanupDate = DateTime.Now.AddMonths(-1).Date;
            var expectedEventsLogsToBeCleanBeforeMonth = new[] { "242", "250", "258", "259", "260" };

            var expectedThreeMonthsLogCleanupDate = DateTime.Now.AddMonths(-3).Date;
            var expectedEventLogsToBeCleanBeforeThreeMonths = new[] { "207", "209" };
            const string expectedSearchSessionSearchQueryEventId = "220";
            var expectedSearchSessionSearchQuerySearchTypeIds = new[] { "1" };
            const string expectedSearchSessionFilterEventId = "223";
            var expectedSearchSessionFilterSearchTypeIds = new[] { "1" };
            const string expectedSearchSessionClickEventId = "224";
            var expectedSearchSessionClickSearchTypeIds = new[] { "1" };
            const string expectedSearchSessionClickDwellStartEventId = "225";
            var expectedSearchSessionClickDwellStartSearchTypeIds = new[] { "1" };
            const string expectedSearchSessionClickDwellEndEventId = "226";
            var expectedSearchSessionClickDwellEndSearchTypeIds = new[] { "1" };
            const string expectedSearchSessionQueryReformulationEventId = "227";
            var expectedSearchSessionQueryReformulationSearchTypeIds = new[] { "1" };
            const string expectedSearchSessionPaginationEventId = "228";
            var expectedSearchSessionPaginationSearchTypeIds = new[] { "1" };

            var expectedSixMonthsLogCleanupDate = DateTime.Now.AddMonths(-6).Date;
            var expectedEventLogsToBeCleanBeforeSixMonths = new[] { "196" };

            //Act
            var actual = _target.GetQueries();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Count);

            var actualCleanupLogsBeforeMonthQuery = (SolrMultipleCriteriaQuery)actual.ElementAt(1);
            Assert.IsNotNull(actualCleanupLogsBeforeMonthQuery);
            Assert.AreEqual(QueryOperator.And, actualCleanupLogsBeforeMonthQuery.Operator);
            Assert.AreEqual(2, actualCleanupLogsBeforeMonthQuery.Queries.Count());
            var actualCleanupLogsDateBeforeMonth = (SolrRangeQuery<SolrDate?>)actualCleanupLogsBeforeMonthQuery.Queries.FirstOrDefault();
            Assert.IsNotNull(actualCleanupLogsDateBeforeMonth);
            Assert.AreEqual(AppUsageIndex.Timestamp, actualCleanupLogsDateBeforeMonth.FieldName);
            Assert.IsNotNull(actualCleanupLogsDateBeforeMonth.To);
            Assert.AreEqual(expectedMonthlyLogCleanupDate, actualCleanupLogsDateBeforeMonth.To?.Value.Date);
            var actualCleanupLogsOfEventsBeforeMonth = (SolrMultipleCriteriaQuery)actualCleanupLogsBeforeMonthQuery.Queries.LastOrDefault();
            Assert.IsNotNull(actualCleanupLogsOfEventsBeforeMonth);
            Assert.AreEqual(QueryOperator.Or, actualCleanupLogsOfEventsBeforeMonth.Operator);
            Assert.AreEqual(1, actualCleanupLogsOfEventsBeforeMonth.Queries.Count());
            var actualEventsToBeCleanBeforeMonth = (SolrMultipleValueFieldQuery)actualCleanupLogsOfEventsBeforeMonth.Queries.FirstOrDefault();
            Assert.IsNotNull(actualEventsToBeCleanBeforeMonth);
            Assert.AreEqual(AppUsageIndex.EventId, actualEventsToBeCleanBeforeMonth.FieldName);
            CollectionAssert.AreEqual(expectedEventsLogsToBeCleanBeforeMonth, actualEventsToBeCleanBeforeMonth.FieldValues.ToArray());

            var actualCleanupLogsBeforeThreeMonthsQuery = (SolrMultipleCriteriaQuery)actual.ElementAt(2);
            Assert.IsNotNull(actualCleanupLogsBeforeThreeMonthsQuery);
            Assert.AreEqual(QueryOperator.And, actualCleanupLogsBeforeThreeMonthsQuery.Operator);
            Assert.AreEqual(2, actualCleanupLogsBeforeThreeMonthsQuery.Queries.Count());
            var actualCleanupLogsDateBeforeThreeMonths = (SolrRangeQuery<SolrDate?>)actualCleanupLogsBeforeThreeMonthsQuery.Queries.FirstOrDefault();
            Assert.IsNotNull(actualCleanupLogsDateBeforeThreeMonths);
            Assert.AreEqual(AppUsageIndex.Timestamp, actualCleanupLogsDateBeforeThreeMonths.FieldName);
            Assert.IsNotNull(actualCleanupLogsDateBeforeThreeMonths.To);
            Assert.AreEqual(expectedThreeMonthsLogCleanupDate, actualCleanupLogsDateBeforeThreeMonths.To?.Value.Date);
            var actualCleanupLogsOfEventsBeforeThreeMonths = (SolrMultipleCriteriaQuery)actualCleanupLogsBeforeThreeMonthsQuery.Queries.LastOrDefault();
            Assert.IsNotNull(actualCleanupLogsOfEventsBeforeThreeMonths);
            Assert.AreEqual(QueryOperator.Or, actualCleanupLogsOfEventsBeforeThreeMonths.Operator);
            Assert.AreEqual(8, actualCleanupLogsOfEventsBeforeThreeMonths.Queries.Count());
            var actualEventLogsToBeCleanBeforeThreeMonths = (SolrMultipleValueFieldQuery)actualCleanupLogsOfEventsBeforeThreeMonths.Queries.ElementAt(0);
            Assert.IsNotNull(actualEventLogsToBeCleanBeforeThreeMonths);
            Assert.AreEqual(AppUsageIndex.EventId, actualEventLogsToBeCleanBeforeThreeMonths.FieldName);
            CollectionAssert.AreEqual(expectedEventLogsToBeCleanBeforeThreeMonths, actualEventLogsToBeCleanBeforeThreeMonths.FieldValues.ToArray());
            var actualSearchSessionSearchQueryCleanupLog = (SolrMultipleCriteriaQuery)actualCleanupLogsOfEventsBeforeThreeMonths.Queries.ElementAt(1);
            Assert.AreEqual(QueryOperator.And, actualSearchSessionSearchQueryCleanupLog.Operator);
            Assert.AreEqual(2, actualSearchSessionSearchQueryCleanupLog.Queries.Count());
            var actualSearchSessionSearchQueryEvent = (SolrFieldQuery)actualSearchSessionSearchQueryCleanupLog.Queries.FirstOrDefault();
            Assert.IsNotNull(actualSearchSessionSearchQueryEvent);
            Assert.AreEqual(AppUsageIndex.EventId, actualSearchSessionSearchQueryEvent.FieldName);
            Assert.AreEqual(expectedSearchSessionSearchQueryEventId, actualSearchSessionSearchQueryEvent.FieldValue);
            var actualSearchSessionSearchQuerySearchTypes = (SolrMultipleValueFieldQuery)actualSearchSessionSearchQueryCleanupLog.Queries.LastOrDefault();
            Assert.IsNotNull(actualSearchSessionSearchQuerySearchTypes);
            Assert.AreEqual(AppUsageIndex.SearchTypeId, actualSearchSessionSearchQuerySearchTypes.FieldName);
            CollectionAssert.AreEqual(expectedSearchSessionSearchQuerySearchTypeIds, actualSearchSessionSearchQuerySearchTypes.FieldValues.ToArray());
            var actualSearchSessionFilterCleanupLog = (SolrMultipleCriteriaQuery)actualCleanupLogsOfEventsBeforeThreeMonths.Queries.ElementAt(2);
            Assert.AreEqual(QueryOperator.And, actualSearchSessionFilterCleanupLog.Operator);
            Assert.AreEqual(2, actualSearchSessionFilterCleanupLog.Queries.Count());
            var actualSearchSessionFilterEvent = (SolrFieldQuery)actualSearchSessionFilterCleanupLog.Queries.FirstOrDefault();
            Assert.IsNotNull(actualSearchSessionFilterEvent);
            Assert.AreEqual(AppUsageIndex.EventId, actualSearchSessionFilterEvent.FieldName);
            Assert.AreEqual(expectedSearchSessionFilterEventId, actualSearchSessionFilterEvent.FieldValue);
            var actualSearchSessionFilterSearchTypes = (SolrMultipleValueFieldQuery)actualSearchSessionFilterCleanupLog.Queries.LastOrDefault();
            Assert.IsNotNull(actualSearchSessionFilterSearchTypes);
            Assert.AreEqual(AppUsageIndex.SearchTypeId, actualSearchSessionFilterSearchTypes.FieldName);
            CollectionAssert.AreEqual(expectedSearchSessionFilterSearchTypeIds, actualSearchSessionFilterSearchTypes.FieldValues.ToArray());
            var actualSearchSessionClickCleanupLog = (SolrMultipleCriteriaQuery)actualCleanupLogsOfEventsBeforeThreeMonths.Queries.ElementAt(3);
            Assert.AreEqual(QueryOperator.And, actualSearchSessionClickCleanupLog.Operator);
            Assert.AreEqual(2, actualSearchSessionClickCleanupLog.Queries.Count());
            var actualSearchSessionClickEvent = (SolrFieldQuery)actualSearchSessionClickCleanupLog.Queries.FirstOrDefault();
            Assert.IsNotNull(actualSearchSessionClickEvent);
            Assert.AreEqual(AppUsageIndex.EventId, actualSearchSessionClickEvent.FieldName);
            Assert.AreEqual(expectedSearchSessionClickEventId, actualSearchSessionClickEvent.FieldValue);
            var actualSearchSessionClickSearchTypes = (SolrMultipleValueFieldQuery)actualSearchSessionClickCleanupLog.Queries.LastOrDefault();
            Assert.IsNotNull(actualSearchSessionClickSearchTypes);
            Assert.AreEqual(AppUsageIndex.SearchTypeId, actualSearchSessionClickSearchTypes.FieldName);
            CollectionAssert.AreEqual(expectedSearchSessionClickSearchTypeIds, actualSearchSessionClickSearchTypes.FieldValues.ToArray());
            var actualSearchSessionClickDwellStartCleanupLog = (SolrMultipleCriteriaQuery)actualCleanupLogsOfEventsBeforeThreeMonths.Queries.ElementAt(4);
            Assert.AreEqual(QueryOperator.And, actualSearchSessionClickDwellStartCleanupLog.Operator);
            Assert.AreEqual(2, actualSearchSessionClickDwellStartCleanupLog.Queries.Count());
            var actualSearchSessionClickDwellStartEvent = (SolrFieldQuery)actualSearchSessionClickDwellStartCleanupLog.Queries.FirstOrDefault();
            Assert.IsNotNull(actualSearchSessionClickDwellStartEvent);
            Assert.AreEqual(AppUsageIndex.EventId, actualSearchSessionClickDwellStartEvent.FieldName);
            Assert.AreEqual(expectedSearchSessionClickDwellStartEventId, actualSearchSessionClickDwellStartEvent.FieldValue);
            var actualSearchSessionClickDwellStartSearchTypes = (SolrMultipleValueFieldQuery)actualSearchSessionClickDwellStartCleanupLog.Queries.LastOrDefault();
            Assert.IsNotNull(actualSearchSessionClickDwellStartSearchTypes);
            Assert.AreEqual(AppUsageIndex.SearchTypeId, actualSearchSessionClickDwellStartSearchTypes.FieldName);
            CollectionAssert.AreEqual(expectedSearchSessionClickDwellStartSearchTypeIds, actualSearchSessionClickDwellStartSearchTypes.FieldValues.ToArray());
            var actualSearchSessionClickDwellEndCleanupLog = (SolrMultipleCriteriaQuery)actualCleanupLogsOfEventsBeforeThreeMonths.Queries.ElementAt(5);
            Assert.AreEqual(QueryOperator.And, actualSearchSessionClickDwellEndCleanupLog.Operator);
            Assert.AreEqual(2, actualSearchSessionClickDwellEndCleanupLog.Queries.Count());
            var actualSearchSessionClickDwellEndEvent = (SolrFieldQuery)actualSearchSessionClickDwellEndCleanupLog.Queries.FirstOrDefault();
            Assert.IsNotNull(actualSearchSessionClickDwellEndEvent);
            Assert.AreEqual(AppUsageIndex.EventId, actualSearchSessionClickDwellEndEvent.FieldName);
            Assert.AreEqual(expectedSearchSessionClickDwellEndEventId, actualSearchSessionClickDwellEndEvent.FieldValue);
            var actualSearchSessionClickDwellEndSearchTypes = (SolrMultipleValueFieldQuery)actualSearchSessionClickDwellEndCleanupLog.Queries.LastOrDefault();
            Assert.IsNotNull(actualSearchSessionClickDwellEndSearchTypes);
            Assert.AreEqual(AppUsageIndex.SearchTypeId, actualSearchSessionClickDwellEndSearchTypes.FieldName);
            CollectionAssert.AreEqual(expectedSearchSessionClickDwellEndSearchTypeIds, actualSearchSessionClickDwellEndSearchTypes.FieldValues.ToArray());
            var actualSearchSessionQueryReformulationCleanupLog = (SolrMultipleCriteriaQuery)actualCleanupLogsOfEventsBeforeThreeMonths.Queries.ElementAt(6);
            Assert.AreEqual(QueryOperator.And, actualSearchSessionQueryReformulationCleanupLog.Operator);
            Assert.AreEqual(2, actualSearchSessionQueryReformulationCleanupLog.Queries.Count());
            var actualSearchSessionQueryReformulationEvent = (SolrFieldQuery)actualSearchSessionQueryReformulationCleanupLog.Queries.FirstOrDefault();
            Assert.IsNotNull(actualSearchSessionQueryReformulationEvent);
            Assert.AreEqual(AppUsageIndex.EventId, actualSearchSessionQueryReformulationEvent.FieldName);
            Assert.AreEqual(expectedSearchSessionQueryReformulationEventId, actualSearchSessionQueryReformulationEvent.FieldValue);
            var actualSearchSessionQueryReformulationSearchTypes = (SolrMultipleValueFieldQuery)actualSearchSessionQueryReformulationCleanupLog.Queries.LastOrDefault();
            Assert.IsNotNull(actualSearchSessionQueryReformulationSearchTypes);
            Assert.AreEqual(AppUsageIndex.SearchTypeId, actualSearchSessionQueryReformulationSearchTypes.FieldName);
            CollectionAssert.AreEqual(expectedSearchSessionQueryReformulationSearchTypeIds, actualSearchSessionQueryReformulationSearchTypes.FieldValues.ToArray());
            var actualSearchSessionPaginationCleanupLog = (SolrMultipleCriteriaQuery)actualCleanupLogsOfEventsBeforeThreeMonths.Queries.ElementAt(7);
            Assert.AreEqual(QueryOperator.And, actualSearchSessionPaginationCleanupLog.Operator);
            Assert.AreEqual(2, actualSearchSessionPaginationCleanupLog.Queries.Count());
            var actualSearchSessionPaginationEvent = (SolrFieldQuery)actualSearchSessionPaginationCleanupLog.Queries.FirstOrDefault();
            Assert.IsNotNull(actualSearchSessionPaginationEvent);
            Assert.AreEqual(AppUsageIndex.EventId, actualSearchSessionPaginationEvent.FieldName);
            Assert.AreEqual(expectedSearchSessionPaginationEventId, actualSearchSessionPaginationEvent.FieldValue);
            var actualSearchSessionPaginationSearchTypes = (SolrMultipleValueFieldQuery)actualSearchSessionPaginationCleanupLog.Queries.LastOrDefault();
            Assert.IsNotNull(actualSearchSessionPaginationSearchTypes);
            Assert.AreEqual(AppUsageIndex.SearchTypeId, actualSearchSessionPaginationSearchTypes.FieldName);
            CollectionAssert.AreEqual(expectedSearchSessionPaginationSearchTypeIds, actualSearchSessionPaginationSearchTypes.FieldValues.ToArray());

            var actualCleanupLogsBeforeSixMonthsQuery = (SolrMultipleCriteriaQuery)actual.ElementAt(3);
            Assert.IsNotNull(actualCleanupLogsBeforeSixMonthsQuery);
            Assert.AreEqual(QueryOperator.And, actualCleanupLogsBeforeSixMonthsQuery.Operator);
            Assert.AreEqual(2, actualCleanupLogsBeforeSixMonthsQuery.Queries.Count());
            var actualCleanupLogsDateBeforeSixMonths = (SolrRangeQuery<SolrDate?>)actualCleanupLogsBeforeSixMonthsQuery.Queries.FirstOrDefault();
            Assert.IsNotNull(actualCleanupLogsDateBeforeSixMonths);
            Assert.AreEqual(AppUsageIndex.Timestamp, actualCleanupLogsDateBeforeSixMonths.FieldName);
            Assert.IsNotNull(actualCleanupLogsDateBeforeSixMonths.To);
            Assert.AreEqual(expectedSixMonthsLogCleanupDate, actualCleanupLogsDateBeforeSixMonths.To?.Value.Date);
            var actualCleanupLogsOfEventsBeforeSixMonths = (SolrMultipleCriteriaQuery)actualCleanupLogsBeforeSixMonthsQuery.Queries.LastOrDefault();
            Assert.IsNotNull(actualCleanupLogsOfEventsBeforeSixMonths);
            Assert.AreEqual(QueryOperator.Or, actualCleanupLogsOfEventsBeforeSixMonths.Operator);
            Assert.AreEqual(1, actualCleanupLogsOfEventsBeforeSixMonths.Queries.Count());
            var actualEventLogsToBeCleanBeforeSixMonths = (SolrMultipleValueFieldQuery)actualCleanupLogsOfEventsBeforeSixMonths.Queries.FirstOrDefault();
            Assert.IsNotNull(actualEventLogsToBeCleanBeforeSixMonths);
            Assert.AreEqual(AppUsageIndex.EventId, actualEventLogsToBeCleanBeforeSixMonths.FieldName);
            CollectionAssert.AreEqual(expectedEventLogsToBeCleanBeforeSixMonths, actualEventLogsToBeCleanBeforeSixMonths.FieldValues.ToArray());
        }

        #endregion
    }
}
