using LI.BusinessLayer.Report;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Report
{
    /// <summary>
    /// Report utility test class
    /// </summary>
    [TestClass]
    public class ReportUtilityTest : TestBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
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
        /// Scenario: Test method to get json terms facet parameters"with empty string.
        /// Expectation: Result should not be null and return json terms facet parameter with empty. 
        /// </summary>
        [TestMethod]
        public void GetJsonTermsFacetParametersWithEmptyStringTest()
        {
            //Act
            var actual = ReportUtility.GetJsonTermsFacetParameters(string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("", actual.Field, "Facet field are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get json terms facet parameters
        /// Expectation: Result should not be null and return json terms facet parameter for specified field
        /// </summary>
        [TestMethod]
        public void GetJsonTermsFacetParametersTest()
        {
            //Arrange
            const string expectedField = AppUsageIndex.Year;
            const int expectedLimit = -1;
            const string expectedSortBy = "index";
            const SortingDirection expectedSortingDirection = SortingDirection.Asc;

            //Act
            var actual = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Year);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedField, actual.Field, "Facet field are not equal");
            Assert.AreEqual(expectedLimit, actual.Limit, "Limit field are not equal");
            Assert.AreEqual(expectedSortBy, actual.SortBy, "Sort by values are not equal");
            Assert.AreEqual(expectedSortingDirection, actual.SortingDirection, "Sorting direction are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get filter query according to department and function value when both are null
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetFilterQueryForDepartmentAndFunctionNullTest()
        {
            //Act
            var actual = ReportUtility.GetFilterQueryForDepartmentAndFunction(null, null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to get filter query for all department and specific function 
        /// Expectation: Result should not be null and function query should be added with specific value 
        /// </summary>
        [TestMethod]
        public void GetFilterQueryForDepartmentAllAndFunctionTest()
        {
            //Arrange
            const string expectedQuery = "FunctionArea_Search:(\"IT\")";

            //Act
            var actual = ReportUtility.GetFilterQueryForDepartmentAndFunction("all", "IT");
            var actualQuery = QuerySerializer.Serialize(actual.ElementAt(0));

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery, "Queries are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get filter query for all department and function value "geen"
        /// Expectation: Result should not be null and return function query 
        /// </summary>
        [TestMethod]
        public void GetFilterQueryForDepartmentAllAndFunctionGeenTest()
        {
            //Arrange
            const string expectedQuery = "NOT FunctionArea_Search:[\"\" TO *]";

            //Act
            var actual = ReportUtility.GetFilterQueryForDepartmentAndFunction("all", "-geen-");
            var actualQuery = QuerySerializer.Serialize(actual.ElementAt(0));

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery, "Queries are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get filter query for specific department and all function
        /// Expectation: Result should not be null and return department query 
        /// </summary>
        [TestMethod]
        public void GetFilterQueryForDepartmentAndAllFunctionTest()
        {
            //Arrange
            const string expectedQuery = "Department_Search:(\"IT\")";

            //Act
            var actual = ReportUtility.GetFilterQueryForDepartmentAndFunction("IT", "allf");
            var actualQuery = QuerySerializer.Serialize(actual.ElementAt(0));

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery, "Queries are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get filter query for department geen value and all function
        /// Expectation: Result should not be null and return department query with not
        /// </summary>
        [TestMethod]
        public void GetFilterQueryForDepartmentGeenAndFunctionAllTest()
        {
            //Arrange
            const string expectedQuery = "NOT Department_Search:[\"\" TO *]";

            //Act
            var actual = ReportUtility.GetFilterQueryForDepartmentAndFunction("-geen-", "allf");
            var actualQuery = QuerySerializer.Serialize(actual.ElementAt(0));

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery, "Queries are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get filter query for department geen value and function geen value
        /// Expectation: Result should not be null. Return department and function query with not
        /// </summary>
        [TestMethod]
        public void GetFilterQueryForDepartmentGeenAndFunctionGeenTest()
        {
            //Arrange
            const string expectedDepartmentQuery = "NOT Department_Search:[\"\" TO *]";
            const string expectedFunctionQuery = "NOT FunctionArea_Search:[\"\" TO *]";

            //Act
            var actual = ReportUtility.GetFilterQueryForDepartmentAndFunction("-geen-", "-geen-");
            var actualDepartmentQuery = QuerySerializer.Serialize(actual.ElementAt(0));
            var actualFunctionQuery = QuerySerializer.Serialize(actual.ElementAt(1));

            //Assert
            Assert.IsNotNull(actualDepartmentQuery);
            Assert.AreEqual(expectedDepartmentQuery, actualDepartmentQuery, "Queries are not equal");
            Assert.IsNotNull(actualFunctionQuery);
            Assert.AreEqual(expectedFunctionQuery, actualFunctionQuery, "Queries are not equal");

        }

        /// <summary>
        /// Scenario: Test method to get filter query for date range
        /// Expectation: Result should not be null and return date range query
        /// </summary>
        [TestMethod]
        public void GetFilterQueryForDateRangeTest()
        {
            //Arrange
            const string expectedQuery = "ShortTimeStamp:[20140911 TO 20150911]";

            //Act
            var actual = ReportUtility.GetFilterQueryForDateRange(20140911, 20150911);
            var actualQuery = QuerySerializer.Serialize(actual);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedQuery, actualQuery, "Queries are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get filter query for applicationId
        /// Expectation: Result should not be null and return query for applicationId
        /// </summary>
        [TestMethod]
        public void GetFilterQueryForApplicationIdTest()
        {
            //Arrange
            const string expectedQuery = "AppID:(\"1\")";

            //Act
            var actual = ReportUtility.GetFilterQueryForApplicationId(1);
            var actualQuery = QuerySerializer.Serialize(actual);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedQuery, actualQuery, "Queries are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get filter query for company ids
        /// Expectation: Result should not be null and return query for companyids separated with 'OR'
        /// </summary>
        [TestMethod]
        public void GetFilterQueryForCompanyIdsTest()
        {
            //Arrange
            const string expectedQuery = "CompID:(\"1\" OR \"2\" OR \"3\")";
            var companyIds = new List<string> { "1", "2", "3" };

            //Act
            var actual = ReportUtility.GetFilterQueryForCompanyIds(companyIds);
            var actualQuery = QuerySerializer.Serialize(actual);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedQuery, actualQuery, "Queries are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get filter query for site
        /// Expectation: Result should not be null and return query for site separated with 'OR'
        /// </summary>
        [TestMethod]
        public void GetFilterQueryForSitesTest()
        {
            //Arrange
            const string expectedQuery = "SiteID:(\"1\" OR \"2\" OR \"3\")";
            var sites = new List<string> { "1", "2", "3" };

            //Act
            var actual = ReportUtility.GetFilterQueryForSites(sites);
            var actualQuery = QuerySerializer.Serialize(actual);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedQuery, actualQuery, "Queries are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get chart facet for year and unique user
        /// Expectation: Result should not be null and contain facet for year with unique user
        /// </summary>
        [TestMethod]
        public void GetChartFacetsYearAndUniqueUserTest()
        {
            //Arrange
            const string expectedFacetKey = "json.facet";
            const string expectedFacetValue = "{\"Year\":{\"type\":\"terms\",\"field\":\"Year\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"UniqueUsers\":\"unique(UserID)\"}}}";
            //Act
            var actual = ReportUtility.GetChartFacets(AppUsageIndex.Year);
            var actualFacet = FacetSerializer.Serialize(actual[0]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacetKey, actualFacet[0].Key, "Facet keys are not equal");
            Assert.AreEqual(expectedFacetValue, actualFacet[0].Value, "Facet values are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get chart facet for other report period and unique user
        /// Expectation: Result should not be null and contain facet for other report period with unique user
        /// </summary>
        [TestMethod]
        public void GetChartFacetsOtherAndUniqueUserTest()
        {
            //Arrange
            const string expectedFacetKey = "json.facet";
            const string expectedFacetValue = "{\"Year\":{\"type\":\"terms\",\"field\":\"Year\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Month\":{\"type\":\"terms\",\"field\":\"Month\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"UniqueUsers\":\"unique(UserID)\"}}}}}";
            //Act
            var actual = ReportUtility.GetChartFacets(AppUsageIndex.Month);
            var actualFacet = FacetSerializer.Serialize(actual[0]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacetKey, actualFacet[0].Key, "Facet keys are not equal");
            Assert.AreEqual(expectedFacetValue, actualFacet[0].Value, "Facet values are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get chart period query
        /// Expectation: Result should not be null and return query for year
        /// </summary>
        [TestMethod]
        public void GetChartPeriodQueryTest()
        {
            //Arrange
            const string expectedYearQuery = "Year:[* TO *]";
            const string reportPeriod = AppUsageIndex.Year;

            //Act
            var actual = ReportUtility.GetChartPeriodQuery(reportPeriod);
            var actualQuery = QuerySerializer.Serialize(actual.ElementAt(0));

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedYearQuery, actualQuery, "Queries are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get chart period query for month
        /// Expectation: Result should not be null. Return query for year and month
        /// </summary>
        [TestMethod]
        public void GetChartPeriodQueryMonthTest()
        {
            //Arrange
            const string expectedYearQuery = "Year:[* TO *]";
            const string expectedMonthQuery = "Month:[* TO *]";
            const string reportPeriod = AppUsageIndex.Month;

            //Act
            var actual = ReportUtility.GetChartPeriodQuery(reportPeriod);
            var actualYearQuery = QuerySerializer.Serialize(actual.ElementAt(0));
            var actualMonthQuery = QuerySerializer.Serialize(actual.ElementAt(1));

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedYearQuery, actualYearQuery, "Year queries are not equal");
            Assert.AreEqual(expectedMonthQuery, actualMonthQuery, "Month queries are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get drill down facet for month and unique user
        /// Expectation: Result should not be null and contain facet for month with unique user
        /// </summary>
        [TestMethod]
        public void GetDrilldownFacetsForMonthAndUniqueUserTest()
        {
            //Arrange
            const string expectedFacetKey = "json.facet";
            const string expectedFacetValue = "{\"Year\":{\"type\":\"terms\",\"field\":\"Year\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Month\":{\"type\":\"terms\",\"field\":\"Month\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"UniqueUsers\":\"unique(UserID)\"}}}}}";
            //Act
            var actual = ReportUtility.GetDrilldownFacets(AppUsageIndex.Month);
            var actualFacet = FacetSerializer.Serialize(actual[0]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacetKey, actualFacet[0].Key, "Facet keys are not equal");
            Assert.AreEqual(expectedFacetValue, actualFacet[0].Value, "Facet values are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get chart period query for week
        /// Expectation: Result should not be null and return query for week
        /// </summary>
        [TestMethod]
        public void GetFilterQueryForReportPeriodWeekTest()
        {
            //Arrange
            const string expectedYearQuery = "Year:(\"2015\")";
            const string expectedMonthQuery = "Month:(\"2\")";
            const string expectedWeekQuery = "Week:[* TO *]";
            const string reportPeriod = AppUsageIndex.Week;
            var filterQueryData = new List<string> { "2015", "2" };

            //Act
            var actual = ReportUtility.GetFilterQueryForReportPeriod(reportPeriod, filterQueryData);
            var actualYearQuery = QuerySerializer.Serialize(actual.ElementAt(0));
            var actualWeekQuery = QuerySerializer.Serialize(actual.ElementAt(1));
            var actualMonthQuery = QuerySerializer.Serialize(actual.ElementAt(2));


            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedYearQuery, actualYearQuery, "Year queries are not equal");
            Assert.AreEqual(expectedMonthQuery, actualMonthQuery, "Month queries are not equal");
            Assert.AreEqual(expectedWeekQuery, actualWeekQuery, "Week queries are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get chart period query for month
        /// Expectation: Result should not be null and return query for month
        /// </summary>
        [TestMethod]
        public void GetFilterQueryForReportPeriodMonthTest()
        {
            //Arrange
            const string expectedYearQuery = "Year:(\"2015\")";
            const string expectedMonthQuery = "Month:[* TO *]";
            const string expectedQuarterQuery = "Quarter:(\"2\")";
            const string reportPeriod = AppUsageIndex.Month;
            var filterQueryData = new List<string> { "2015", "2" };

            //Act
            var actual = ReportUtility.GetFilterQueryForReportPeriod(reportPeriod, filterQueryData);
            var actualYearQuery = QuerySerializer.Serialize(actual.ElementAt(0));
            var actualMonthQuery = QuerySerializer.Serialize(actual.ElementAt(1));
            var actualQuarterQuery = QuerySerializer.Serialize(actual.ElementAt(2));

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedYearQuery, actualYearQuery, "Year queries are not equal");
            Assert.AreEqual(expectedMonthQuery, actualMonthQuery, "Month queries are not equal");
            Assert.AreEqual(expectedQuarterQuery, actualQuarterQuery, "Quarter queries are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get chart period query for quarter
        /// Expectation: Result should not be null and return query for quarter
        /// </summary>
        [TestMethod]
        public void GetFilterQueryForReportPeriodQuarterTest()
        {
            //Arrange
            const string expectedYearQuery = "Year:(\"2015\")";
            const string expectedQuarterQuery = "Quarter:[* TO *]";
            const string reportPeriod = AppUsageIndex.Quarter;
            var filterQueryData = new List<string> { "2015" };

            //Act
            var actual = ReportUtility.GetFilterQueryForReportPeriod(reportPeriod, filterQueryData);
            var actualYearQuery = QuerySerializer.Serialize(actual.ElementAt(0));
            var actualQuarterQuery = QuerySerializer.Serialize(actual.ElementAt(1));


            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedYearQuery, actualYearQuery, "Year queries are not equal");
            Assert.AreEqual(expectedQuarterQuery, actualQuarterQuery, "Quarter queries are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get chart period query for quarter filterdata null
        /// Expectation: Result should not be null and return query for quarter
        /// </summary>
        [TestMethod]
        public void GetFilterQueryForReportPeriodFilterDataNullTest()
        {
            //Arrange
            const string expectedYearQuery = "Year:[* TO *]";
            const string expectedQuarterQuery = "Quarter:[* TO *]";
            const string reportPeriod = AppUsageIndex.Quarter;

            //Act
            var actual = ReportUtility.GetFilterQueryForReportPeriod(reportPeriod, null);
            var actualYearQuery = QuerySerializer.Serialize(actual.ElementAt(0));
            var actualQuarterQuery = QuerySerializer.Serialize(actual.ElementAt(1));


            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedYearQuery, actualYearQuery, "Year queries are not equal");
            Assert.AreEqual(expectedQuarterQuery, actualQuarterQuery, "Quarter queries are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get unique user function facet
        /// Expectation: Result should not be null and contain unique user function facet 
        /// </summary>
        [TestMethod]
        public void GetUniqueUserFacetTest()
        {
            //Arrange
            const string expectedFacetKey = "json.facet";
            const string expectedFacetValue = "{\"UniqueUsers\":\"unique(UserID)\"}";
            //Act
            var actual = ReportUtility.GetUniqueUserFacet();
            var actualFacet = FacetSerializer.Serialize(actual);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacetKey, actualFacet[0].Key, "Facet keys are not equal");
            Assert.AreEqual(expectedFacetValue, actualFacet[0].Value, "Facet values are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get facet field
        /// Expectation: Result should not be null and return facet field
        /// </summary>
        [TestMethod]
        public void GetFacetFieldTest()
        {
            //Arrange
            const string expectedFacetKey = "json.facet";
            const string expectedFacetValue = "{\"SearchTypeID\":{\"type\":\"terms\",\"field\":\"SearchTypeID\",\"limit\":-1,\"sort\":{\"index\":\"asc\"}}}";
            //Act
            var actual = ReportUtility.GetFacetField(AppUsageIndex.SearchTypeId);
            var actualFacet = FacetSerializer.Serialize(actual);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacetKey, actualFacet[0].Key, "Facet keys are not equal");
            Assert.AreEqual(expectedFacetValue, actualFacet[0].Value, "Facet values are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get report period weekly
        /// Expectation: Result should not be null and return weekly chart period
        /// </summary>
        [TestMethod]
        public void GetReportPeriodWeekly()
        {
            //Arrange
            const string expected = AppUsageIndex.Week;

            //Act
            var actual = ReportUtility.TransformToFieldName(ReportPeriod.Week);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method to get report period
        /// Expectation: Result should not be null and return monthly chart period
        /// </summary>
        [TestMethod]
        public void GetReportPeriodTest()
        {
            //Arrange
            const string expected = AppUsageIndex.Month;

            //Act
            var actual = ReportUtility.TransformToFieldName(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method to get report period monthly
        /// Expectation: Result should not be null and return monthly chart period
        /// </summary>
        [TestMethod]
        public void GetReportPeriodMonthly()
        {
            //Arrange
            const string expected = AppUsageIndex.Month;

            //Act
            var actual = ReportUtility.TransformToFieldName(ReportPeriod.Month);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method to get report period quarterly
        /// Expectation: Result should not be null and return quarterly chart period
        /// </summary>
        [TestMethod]
        public void GetReportPeriodQuarterly()
        {
            //Arrange
            const string expected = AppUsageIndex.Quarter;

            //Act
            var actual = ReportUtility.TransformToFieldName(ReportPeriod.Quarter);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method to get report period yearly
        /// Expectation: Result should not be null and return yearly chart period
        /// </summary>
        [TestMethod]
        public void GetReportPeriodYearly()
        {
            //Arrange
            const string expected = AppUsageIndex.Year;

            //Act
            var actual = ReportUtility.TransformToFieldName(ReportPeriod.Year);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test Method to get start and end month for first quarter.
        /// Expectation: Result should not be null and return start and end month first quarter period.
        /// </summary>
        [TestMethod]
        public void GetStartAndEndMonthForFirstQuarter()
        {
            //Arrange
            const int expected = 1;

            //Act
            var actual = ReportUtility.GetStartAndEndMonth(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test Method to get start and end month for second quarter.
        /// Expectation: Result should not be null and return start and end month second quarter period.
        /// </summary>
        [TestMethod]
        public void GetStartAndEndMonthForSecondQuarter()
        {
            //Arrange
            const int expected = 4;

            //Act
            var actual = ReportUtility.GetStartAndEndMonth(2);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test Method to get start and end month for third quarter.
        /// Expectation: Result should not be null and return start and end month third quarter period.
        /// </summary>
        [TestMethod]
        public void GetStartAndEndMonthForThirdQuarter()
        {
            //Arrange
            const int expected = 7;

            //Act
            var actual = ReportUtility.GetStartAndEndMonth(3);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test Method to get start and end month for fourth quarter.
        /// Expectation: Result should not be null and return start and end month fourth quarter period.
        /// </summary>
        [TestMethod]
        public void GetStartAndEndMonthForFourthQuarter()
        {
            //Arrange
            const int expected = 10;

            //Act
            var actual = ReportUtility.GetStartAndEndMonth(4);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test method to get report chart level weekly
        /// Expectation: Result should not be null and return report chart level weekly
        /// </summary>
        [TestMethod]
        public void GetReportChartLevelWeekly()
        {
            //Arrange
            const int level = 1;

            //Act
            var actual = ReportUtility.GetLevel(AppUsageIndex.Week);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(level, actual);
        }

        /// <summary>
        /// Scenario: Test method to get report chart level monthly
        /// Expectation: Result should not be null and return report chart level monthly
        /// </summary>
        [TestMethod]
        public void GetReportChartLevelMonthly()
        {
            //Arrange
            const int level = 2;

            //Act
            var actual = ReportUtility.GetLevel(AppUsageIndex.Month);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(level, actual);
        }

        /// <summary>
        /// Scenario: Test method to get report chart level quarterly
        /// Expectation: Result should not be null and return report chart level quarterly
        /// </summary>
        [TestMethod]
        public void GetReportChartLevelQuarterly()
        {
            //Arrange
            const int level = 3;

            //Act
            var actual = ReportUtility.GetLevel(AppUsageIndex.Quarter);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(level, actual);
        }

        /// <summary>
        /// Scenario: Test method to get search type ids on basis of search type.
        /// Expectation: Result should return expected search type id.
        /// </summary>
        [TestMethod]
        public void GetSearchIdsBySearchType()
        {
            //Act
            var actual = ReportUtility.GetSearchIdsBySearchType(ReportSearchType.TextSearchType);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.Contains("-1"));
        }

        /// <summary>
        /// Scenario: Test method to get search type ids on basis of search type  when search type is invalid.
        /// Expectation: Result should return expected search type id.
        /// </summary>
        [TestMethod]
        public void GetSearchIdsBySearchTypeWithInvalidSearchType()
        {
            //Act
            var actual = ReportUtility.GetSearchIdsBySearchType("12");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.IsTrue(actual.Contains("-1"));
        }

        /// <summary>
        /// Scenario: Test method to get search type id on basis of search type when search type is null.
        /// Expectation: Result should return expected search type id.
        /// </summary>
        [TestMethod]
        public void GetSearchIdsBySearchTypeWithNullSearchType()
        {
            //Act
            var actual = ReportUtility.GetSearchIdsBySearchType(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.IsTrue(actual.Contains("-1"));
        }

        /// <summary>
        /// Scenario: Test method to get parsed value when sharing type is company.
        /// Expectation: Result should not be null and return parsed value when sharing type is company.
        /// </summary>
        [TestMethod]
        public void ParseSharingTypeCompany()
        {
            //Arrange
            const string expected = "Company";

            //Act
            var actual = ReportUtility.ParseSharingType(SharingTypes.Company.ToString(CultureInfo.InvariantCulture), CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method to get parsed value when sharing type is group.
        /// Expectation: Result should not be null and return parsed value when sharing type is group.
        /// </summary>
        [TestMethod]
        public void ParseSharingTypeGroup()
        {
            //Arrange
            const string expected = "Group";

            //Act
            var actual = ReportUtility.ParseSharingType(SharingTypes.Group.ToString(CultureInfo.InvariantCulture), CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method to get parsed value when sharing type is private.
        /// Expectation: Result should not be null and return parsed value when sharing type is private.
        /// </summary>
        [TestMethod]
        public void ParseSharingTypePrivate()
        {
            //Arrange
            const string expected = "Private";

            //Act
            var actual = ReportUtility.ParseSharingType(SharingTypes.Private.ToString(CultureInfo.InvariantCulture), CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method to get parsed value when sharing type is null.
        /// Expectation: Result is null.
        /// </summary>
        [TestMethod]
        public void ParseSharingTypeWithEmptyValue()
        {
            //Act
            var actual = ReportUtility.ParseSharingType(string.Empty, CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test method to get parsed value when sharing type is null.
        /// Expectation: Result is null.
        /// </summary>
        [TestMethod]
        public void ParseSharingTypeWithNullValue()
        {
            //Act
            var actual = ReportUtility.ParseSharingType(null, CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual("", actual);
        }

        /// <summary>
        /// Scenario: Test method to get chart facet for search of month report period without unique user
        /// Expectation: Result should not be null and contain facet for month report period without unique user
        /// </summary>
        [TestMethod]
        public void GetChartFacetsForSearchMonthWithoutUniqueUserTest()
        {
            //Arrange
            const string expectedFacetKey = "json.facet";
            const string expectedFacetValue = "{\"Year\":{\"type\":\"terms\",\"field\":\"Year\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Month\":{\"type\":\"terms\",\"field\":\"Month\",\"limit\":-1,\"sort\":{\"index\":\"asc\"}}}}}";

            //Act
            var actual = ReportUtility.GetChartFacetsForSearch(AppUsageIndex.Month, false);
            var actualFacet = FacetSerializer.Serialize(actual[0]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacetKey, actualFacet[0].Key);
            Assert.AreEqual(expectedFacetValue, actualFacet[0].Value);
        }

        /// <summary>
        /// Scenario: Test method to get chart facet for search of month report period and unique user
        /// Expectation: Result should not be null and contain facet for month report period with unique user
        /// </summary>
        [TestMethod]
        public void GetChartFacetsForSearchMonthWithUniqueUserTest()
        {
            //Arrange
            const string expectedFacetKey = "json.facet";
            const string expectedFacetValue = "{\"Year\":{\"type\":\"terms\",\"field\":\"Year\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Month\":{\"type\":\"terms\",\"field\":\"Month\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"UniqueUsers\":\"unique(UserID)\"}}}}}";
            //Act
            var actual = ReportUtility.GetChartFacetsForSearch(AppUsageIndex.Month, true);
            var actualFacet = FacetSerializer.Serialize(actual[0]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacetKey, actualFacet[0].Key);
            Assert.AreEqual(expectedFacetValue, actualFacet[0].Value);
        }


        /// <summary>
        /// Scenario: Test method "GetMonthStartPointEndPoint" to get the month start point end point from out of period data.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetMonthStartPointEndPointFromOutOfPeriodDataTest()
        {
            //Act
            var actual = ReportUtility.GetMonthStartPointEndPoint(2014, PeriodData, out var endPoint);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
            Assert.AreEqual(12, endPoint);
        }

        /// <summary>
        /// Scenario: Test method "GetMonthStartPointEndPoint" to get the month start point end point from start year.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetMonthStartPointEndPointFromStartYearTest()
        {
            //Act
            var actual = ReportUtility.GetMonthStartPointEndPoint(2015, PeriodData, out var endPoint);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(10, actual);
            Assert.AreEqual(12, endPoint);
        }

        /// <summary>
        /// Scenario: Test method "GetMonthStartPointEndPoint" to get the month start point end point from end year.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetMonthStartPointEndPointFromEndYearTest()
        {
            //Act
            var actual = ReportUtility.GetMonthStartPointEndPoint(2016, PeriodData, out var endPoint);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
            Assert.AreEqual(5, endPoint);
        }

        /// <summary>
        /// Scenario: Test method "GetQuarterStartPointEndPoint" to get the quarter start point end point from out of period data.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetQuarterStartPointEndPointFromOutOfPeriodDataTest()
        {
            //Act
            var actual = ReportUtility.GetQuarterStartPointEndPoint(2014, PeriodData, out var endPoint);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
            Assert.AreEqual(4, endPoint);
        }

        /// <summary>
        /// Scenario: Test method "GetQuarterStartPointEndPoint" to get the quarter start point end point from start year.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetQuarterStartPointEndPointFromStartYearTest()
        {
            //Act
            var actual = ReportUtility.GetQuarterStartPointEndPoint(2015, PeriodData, out var endPoint);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual);
            Assert.AreEqual(4, endPoint);
        }

        /// <summary>
        /// Scenario: Test method "GetQuarterStartPointEndPoint" to get the quarter start point end point from end year.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetQuarterStartPointEndPointFromEndYearTest()
        {
            //Act
            var actual = ReportUtility.GetQuarterStartPointEndPoint(2016, PeriodData, out var endPoint);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
            Assert.AreEqual(2, endPoint);
        }

        /// <summary>
        /// Scenario: Test method "GetWeekStartPointEndPoint" to get the week start point end point from out of period data.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetWeekStartPointEndPointFromOutOfPeriodDataTest()
        {
            //Act
            var actual = ReportUtility.GetWeekStartPointEndPoint(2014, PeriodData, out var endPoint);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
            Assert.AreEqual(53, endPoint);
        }

        /// <summary>
        /// Scenario: Test method "GetWeekStartPointEndPoint" to get the week start point end point from start year.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetWeekStartPointEndPointFromStartYearTest()
        {
            //Act
            var actual = ReportUtility.GetWeekStartPointEndPoint(2015, PeriodData, out var endPoint);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
            Assert.AreEqual(53, endPoint);
        }

        /// <summary>
        /// Scenario: Test method "GetWeekStartPointEndPoint" to get the week start point end point from end year.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetWeekStartPointEndPointFromEndYearTest()
        {
            //Act
            var actual = ReportUtility.GetWeekStartPointEndPoint(2016, PeriodData, out var endPoint);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
            Assert.AreEqual(3, endPoint);
        }

        /// <summary>
        /// Gets the monthly period wise chart data test.
        /// </summary>
        [TestMethod]
        public void GetMonthlyPeriodWiseChartDataTest()
        {
            //Arrange
            var request = ReportTestData.MonthResult.JsonFacet.Facets;

            //Act
            var actual = ReportUtility.GetPeriodWiseChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(3, actual.ElementAt(0).Count);
            Assert.AreEqual("2", actual.ElementAt(0).Values.ElementAt(0));
            Assert.AreEqual("2015-12", actual.ElementAt(0).Keys.ElementAt(0));
            Assert.AreEqual(3, actual.ElementAt(1).Count);
            Assert.AreEqual("0", actual.ElementAt(1).Values.ElementAt(0));
            Assert.AreEqual("2015-12", actual.ElementAt(1).Keys.ElementAt(0));
        }

        /// <summary>
        /// Gets the weekly period wise chart data test.
        /// </summary>
        [TestMethod]
        public void GetWeeklyPeriodWiseChartDataTest()
        {
            //Arrange
            var request = ReportTestData.WeeklyResult.JsonFacet.Facets;

            //Act
            var actual = ReportUtility.GetPeriodWiseChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(5, actual.ElementAt(0).Count);
            Assert.AreEqual("10", actual.ElementAt(0).Values.ElementAt(0));
            Assert.AreEqual("2015-03", actual.ElementAt(0).Keys.ElementAt(0));
            Assert.AreEqual(5, actual.ElementAt(1).Count);
            Assert.AreEqual("1", actual.ElementAt(1).Values.ElementAt(0));
            Assert.AreEqual("2015-03", actual.ElementAt(1).Keys.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test method of parses the search report quarter the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetQuarterlyPeriodWiseChartDataTest()
        {
            //Arrange
            var request = ReportTestData.QuarterlyResult.JsonFacet.Facets;

            //Act
            var actual = ReportUtility.GetPeriodWiseChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(5, actual.ElementAt(0).Count);
            Assert.AreEqual("10", actual.ElementAt(0).Values.ElementAt(0));
            Assert.AreEqual("2015-03", actual.ElementAt(0).Keys.ElementAt(0));
            Assert.AreEqual(5, actual.ElementAt(1).Count);
            Assert.AreEqual("1", actual.ElementAt(1).Values.ElementAt(0));
            Assert.AreEqual("2015-03", actual.ElementAt(1).Keys.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test method ot get the period wise chart data quarterly without sub facet.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetPeriodWiseChartDataQuarterlyWithoutSubFacetTestTest()
        {
            //Arrange
            var request = ReportTestData.FacetResultWithoutSubFacet.JsonFacet.Facets;

            //Act
            var actual = ReportUtility.GetPeriodWiseChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(0, actual.ElementAt(0).Count);
            Assert.AreEqual(0, actual.ElementAt(1).Count);
        }

        /// <summary>
        /// Scenario: Test method ot get the period wise chart data weekly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetPeriodWiseChartDataWeeklyTest()
        {
            //Arrange
            var request = ReportTestData.WeekResult.JsonFacet.Facets;

            //Act
            var actual = ReportUtility.GetPeriodWiseChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(1, actual.ElementAt(0).Count);
            Assert.AreEqual("2", actual.ElementAt(0).Values.ElementAt(0));
            Assert.AreEqual("2014-53", actual.ElementAt(0).Keys.ElementAt(0));
            Assert.AreEqual(1, actual.ElementAt(1).Count);
            Assert.AreEqual("0", actual.ElementAt(1).Values.ElementAt(0));
            Assert.AreEqual("2014-53", actual.ElementAt(1).Keys.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test method ot get the period wise chart data where bucket is null for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetPeriodWiseChartDataNullBucketDataTest()
        {
            //Arrange
            var request = ReportTestData.FacetWithoutBucketResult.JsonFacet.Facets;

            //Act
            var actual = ReportUtility.GetPeriodWiseChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ElementAt(0).Count);
            Assert.AreEqual(0, actual.ElementAt(1).Count);
        }

        /// <summary>
        /// Scenario: Test method ot get the period wise chart data when result null
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetPeriodWiseChartDataNullTest()
        {
            //Act
            var actual = ReportUtility.GetPeriodWiseChartData(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ElementAt(0).Count);
            Assert.AreEqual(0, actual.ElementAt(1).Count);
        }

        /// <summary>
        /// Scenario: Test method ot get the period wise chart data quarterly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>

        [TestMethod]
        public void GetPeriodWiseChartDataQuarterlyTest()
        {
            //Arrange
            var request = ReportTestData.QuarterResult.JsonFacet.Facets;

            //Act
            var actual = ReportUtility.GetPeriodWiseChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(3, actual.ElementAt(0).Count);
            Assert.AreEqual("2", actual.ElementAt(0).Values.ElementAt(0));
            Assert.AreEqual("2015-0", actual.ElementAt(0).Keys.ElementAt(0));
            Assert.AreEqual(3, actual.ElementAt(1).Count);
            Assert.AreEqual("16", actual.ElementAt(1).Values.ElementAt(0));
            Assert.AreEqual("2015-0", actual.ElementAt(1).Keys.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test method ot get the year wise chart data yearly the data for chart.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetYearWiseChartDataYearlyTest()
        {
            //Arrange
            var request = ReportTestData.YearlyResult.JsonFacet.Facets;

            //Act
            var actual = ReportUtility.GetYearWiseChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(1, actual.ElementAt(0).Count);
            Assert.AreEqual(1, actual.ElementAt(1).Count);
        }

        /// <summary>
        /// Scenario: Test method to get the week periods for export when apply pad left.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetWeeksForExportWhenApplyPadLeftTest()
        {
            //Arrange
            var startDate = Convert.ToDateTime("01-01-2023", CultureInfo.InvariantCulture).Date;
            var endDate = Convert.ToDateTime("06-06-2023", CultureInfo.InvariantCulture).Date;

            //Act
            var actual = ReportUtility.GetWeeksForExport(startDate, endDate, true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(24, actual.Count);
            Assert.AreEqual("2023-01", actual.ElementAt(0));
            Assert.AreEqual("2023-24", actual.ElementAt(23));
        }

        /// <summary>
        /// Scenario: Test method to get the week periods for export without apply pad left.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetWeeksForExportWithoutApplyPadLeftTest()
        {
            //Arrange
            var startDate = Convert.ToDateTime("01-01-2023", CultureInfo.InvariantCulture).Date;
            var endDate = Convert.ToDateTime("06-06-2023", CultureInfo.InvariantCulture).Date;

            //Act
            var actual = ReportUtility.GetWeeksForExport(startDate, endDate, false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(24, actual.Count);
            Assert.AreEqual("2023-1", actual.ElementAt(0));
            Assert.AreEqual("2023-24", actual.ElementAt(23));
        }

        /// <summary>
        /// Scenario: Test method to get the month periods for export when apply pad left.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetMonthsForExportWhenApplyPadLeftTest()
        {
            //Arrange
            var startDate = Convert.ToDateTime("01-01-2023", CultureInfo.InvariantCulture).Date;
            var endDate = Convert.ToDateTime("06-06-2023", CultureInfo.InvariantCulture).Date;

            //Act
            var actual = ReportUtility.GetMonthsForExport(startDate, endDate, true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(6, actual.Count);
            Assert.AreEqual("2023-01", actual.ElementAt(0));
            Assert.AreEqual("2023-06", actual.ElementAt(5));
        }

        /// <summary>
        /// Scenario: Test method to get the month periods for export without apply pad left.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetMonthsForExportWithoutApplyPadLeftTest()
        {
            //Arrange
            var startDate = Convert.ToDateTime("01-01-2023", CultureInfo.InvariantCulture).Date;
            var endDate = Convert.ToDateTime("06-06-2023", CultureInfo.InvariantCulture).Date;

            //Act
            var actual = ReportUtility.GetMonthsForExport(startDate, endDate, false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(6, actual.Count);
            Assert.AreEqual("2023-1", actual.ElementAt(0));
            Assert.AreEqual("2023-6", actual.ElementAt(5));
        }

        /// <summary>
        /// Scenario: Test method to get the quarter periods for export when apply pad left.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetQuartersForExportWhenApplyPadLeftTest()
        {
            //Arrange
            var startDate = Convert.ToDateTime("01-01-2023", CultureInfo.InvariantCulture).Date;
            var endDate = Convert.ToDateTime("06-06-2023", CultureInfo.InvariantCulture).Date;

            //Act
            var actual = ReportUtility.GetQuartersForExport(startDate, endDate, true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("2023-01", actual.ElementAt(0));
            Assert.AreEqual("2023-02", actual.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test method to get the quarter periods for export without apply pad left.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetQuartersForExportWithoutApplyPadLeftTest()
        {
            //Arrange
            var startDate = Convert.ToDateTime("01-01-2023", CultureInfo.InvariantCulture).Date;
            var endDate = Convert.ToDateTime("06-06-2023", CultureInfo.InvariantCulture).Date;

            //Act
            var actual = ReportUtility.GetQuartersForExport(startDate, endDate, false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("2023-1", actual.ElementAt(0));
            Assert.AreEqual("2023-2", actual.ElementAt(1));
        }

        /// <summary>
        /// Generates the HTML test.
        /// </summary>
        [TestMethod]
        public void GenerateHtmlTest()
        {
            //Arrange
            var expected = "<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tbody><tr><td style=\"vertical-align:top;height:20px;font-size:0;line-height:0\"></td></tr><tr style=\"vertical-align:top;height:50px;font-size:0;line-height:0;width:100%;background:#f0f0f0\"><td width=\"100%\"><table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tbody><tr><td style=\"vertical-align:top;height:20px;font-size:0;line-height:0\"></td></tr><tr style=\"vertical-align:top;height:40px;font-size:0;line-height:0;width:100%;background:#f0f0f0\"><td style=\"vertical-align:top;weight:5%;font-size:0;line-height:0\"></td><td width=\"20%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left\">ScheduleName_Text</td><td style=\"vertical-align:top;weight:5%;font-size:0;line-height:0\"></td><td width=\"70%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;font-weight:bold;text-align:left\">Test</td></tr></tbody></table></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td height=\"10\" style=\"vertical-align:top;height:10px;font-size:0;line-height:0\"></td></tr><tr><td style=\"width:100%;font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;vertical-align:top\">Scheduled_Report_AttachedFile_Text</td></tr></tbody></table>";

            //Act
            var actual = ReportUtility.GenerateHtml("Test", DateTime.Now, DateTime.Today.AddMonths(1), CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the period data.
        /// </summary>
        /// <value>
        /// The period data.
        /// </value>
        private static Dictionary<string, int> PeriodData => new Dictionary<string, int> {
                    {ReportUtility.StartYear,2015},
                    {ReportUtility.EndYear,2016},
                    {ReportUtility.StartQuarter,4},
                    {ReportUtility.EndQuarter,2},
                    {ReportUtility.StartMonth,10},
                    {ReportUtility.EndMonth,5},
                    {ReportUtility.StartWeek,1},
                    {ReportUtility.EndWeek,3}
                };

        #endregion
    }
}