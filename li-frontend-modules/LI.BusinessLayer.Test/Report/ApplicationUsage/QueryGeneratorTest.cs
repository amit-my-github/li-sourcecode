using LI.BusinessLayer.Report.ApplicationUsage;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient.Query;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.ApplicationUsage
{
    /// <summary>
    /// Query generator test class
    /// </summary>
    [TestClass]
    public class QueryGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IQueryGenerator _target;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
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
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _target = new QueryGenerator("LI", _mockSubSiteInformation.Object)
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
        /// Scenario: Test method for generate query
        /// Expectation: Result should not be null and should return query
        /// </summary>
        [TestMethod]
        public void GenerateQueryTest()
        {
            //Arrange
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(ReportTestData.ApplicationUsageReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.AreEqual(0, actual.Start, "Start not match");
            Assert.AreEqual(0, actual.Rows, "Rows not match");
            Assert.IsNotNull(actual.FilterQueries);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery, "Site identifiers are not match.");
        }

        /// <summary>
        /// Scenario: Test method for generate query without company identifier.
        /// Expectation: Result should not be null and should return query
        /// </summary>
        [TestMethod]
        public void GenerateQueryWithoutCompanyIdTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(ReportTestData.ApplicationUsageReportRequestWithoutCompanyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.AreEqual(0, actual.Start, "Start not match");
            Assert.AreEqual(0, actual.Rows, "Rows not match");
            Assert.IsNotNull(actual.FilterQueries);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GenerateQueryForNullRequestTest()
        {
            //Act
            var actual = _target.Generate(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to get filter query for search type ids
        /// Expectation: Result should not be null and return query for search type ids with event ids
        /// </summary>
        [TestMethod]
        public void GetFilterQueryForSearchTypeIdsTest()
        {
            //Arrange
            const string expectedSearchTypeIdQuery = "SearchTypeID:(\"1\" OR \"22\" OR \"23\" OR \"54\")";
            const string expectedEventIdQuery = "EventID:(\"23\" OR \"130\" OR \"131\" OR \"149\" OR \"215\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var po = new PrivateType(typeof(QueryGenerator));
            var actual = (List<ISolrQuery>)po.InvokeStatic("GetFilterQueryForSearchTypeIds", new object[] { new List<string> { "1", "22", "23", "54" }, null, null}, CultureInfo.InvariantCulture);
            var actualSearchTypeIdQuery = QuerySerializer.Serialize(actual[0]);
            var actualEventIdQuery = QuerySerializer.Serialize(actual[1]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedSearchTypeIdQuery, actualSearchTypeIdQuery, "Search type identifiers are not match.");
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery, "Event identifiers are not match.");
        }

        /// <summary>
        /// Scenario: Test Generate method when request has null application identifier.
        /// Expectation: Result should not be null and return query for search type ids with event ids 
        /// </summary>
        [TestMethod]
        public void GenerateWithApplicationIdIsNullTest()
        {
            //Arrange
            var request = ApplicationUsageReportForBasicSearchRequest;
            request.ApplicationId = null;
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedSearchTypeIdQuery = "SearchTypeID:(\"1\" OR \"22\" OR \"23\" OR \"54\")";
            const string expectedEventIdQuery = "EventID:(\"23\" OR \"130\" OR \"131\" OR \"149\" OR \"215\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.FilterQueries.Count);
            var actualFilterQueries = (List<ISolrQuery>) actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery, "Site identifiers are not match.");
            Assert.AreEqual(expectedSearchTypeIdQuery, actualSearchTypeIdQuery, "Search type identifiers are not match.");
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery, "Event identifiers are not match.");
        }

        /// <summary>
        /// Scenario: Test Generate method when request to get report including all applications.
        /// Expectation: Result should not be null and return query for search type ids with event ids
        /// </summary>
        [TestMethod]
        public void GenerateWithAllApplicationsSelectionTest()
        {
            //Arrange
            var request = ApplicationUsageReportForBasicSearchRequest;
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedSearchTypeIdQuery = "SearchTypeID:(\"1\" OR \"22\" OR \"23\" OR \"54\")";
            const string expectedEventIdQuery = "EventID:(\"23\" OR \"130\" OR \"131\" OR \"149\" OR \"215\")";
            const string expectedQuery = "CompID:(\"729\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.FilterQueries.Count);
            var actualQuery = QuerySerializer.Serialize(actual.Query);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            Assert.AreEqual(expectedQuery, actualQuery, "Company identifier is not match.");
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery, "Site identifiers are not match.");
            Assert.AreEqual(expectedSearchTypeIdQuery, actualSearchTypeIdQuery, "Search type identifiers are not match.");
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery, "Event identifiers are not match.");
        }

        /// <summary>
        /// Scenario: Test Generate method when request to get report including all applications without any company selection.
        /// Expectation: Result should not be null and return query for search type ids with event ids 
        /// </summary>
        [TestMethod]
        public void GenerateWithoutCompanySelectionTest()
        {
            //Arrange
            var request = ApplicationUsageReportForBasicSearchRequest;
            request.CompanyIds = null;
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedSearchTypeIdQuery = "SearchTypeID:(\"1\" OR \"22\" OR \"23\" OR \"54\")";
            const string expectedEventIdQuery = "EventID:(\"23\" OR \"130\" OR \"131\" OR \"149\" OR \"215\")";
            const string expectedQuery = "*:*";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.FilterQueries.Count);
            var actualQuery = QuerySerializer.Serialize(actual.Query);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            Assert.AreEqual(expectedQuery, actualQuery, "Company identifier is not match.");
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery, "Site identifiers are not match.");
            Assert.AreEqual(expectedSearchTypeIdQuery, actualSearchTypeIdQuery, "Search type identifiers are not match.");
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery, "Event identifiers are not match.");
        }

        /// <summary>
        /// Scenario: Test Generate method when user request to get report of application usage from Web application.
        /// Expectation: Result should not be null and return query for search type ids with event ids.
        /// </summary>
        [TestMethod]
        public void GenerateWithWebApplicationSelectionTest()
        {
            //Arrange
            var request = ApplicationUsageReportForBasicSearchRequest;
            request.ApplicationId = 1;
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedSearchTypeIdQuery = "SearchTypeID:(\"1\" OR \"22\" OR \"23\" OR \"54\")";
            const string expectedEventIdQuery = "EventID:(\"23\" OR \"130\" OR \"131\")";
            const string expectedApplicationId = "1";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.FilterQueries.Count);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualApplicationIdFieldQuery = (SolrFieldQuery) actualFilterQueries[1];
            var actualSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery, "Site identifiers are not match.");
            Assert.AreEqual(expectedApplicationId, actualApplicationIdFieldQuery.FieldValue, "Application identifier is not match.");
            Assert.AreEqual(expectedSearchTypeIdQuery, actualSearchTypeIdQuery, "Search type identifiers are not match.");
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery, "Event identifiers are not match.");
        }

        /// <summary>
        /// Scenario: Test Generate method when user request to get report of application usage from Ipad devices.
        /// Expectation: Result should not be null and return query for search type ids with event ids.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "IPad")]
        [TestMethod]
        public void GenerateWithIPadApplicationSelectionTest()
        {
            //Arrange
            var request = ApplicationUsageReportForBasicSearchRequest;
            request.ApplicationId = 2;
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedSearchTypeIdQuery = "SearchTypeID:(\"1\" OR \"22\" OR \"23\" OR \"54\")";
            const string expectedEventIdQuery = "EventID:(\"149\")";
            const string expectedApplicationId = "2";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.FilterQueries.Count);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualApplicationIdFieldQuery = (SolrFieldQuery)actualFilterQueries[1];
            var actualSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery, "Site identifiers are not match.");
            Assert.AreEqual(expectedApplicationId, actualApplicationIdFieldQuery.FieldValue, "Application identifier is not match.");
            Assert.AreEqual(expectedSearchTypeIdQuery, actualSearchTypeIdQuery, "Search type identifiers are not match.");
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery, "Event identifiers are not match.");
        }

        /// <summary>
        /// Scenario: Test Generate method when user request to get report of application usage from web api.
        /// Expectation: Result should not be null and return query for search type ids with event id.
        /// </summary>
        [TestMethod]
        public void GenerateWithWebApiApplicationSelectionTest()
        {
            //Arrange
            var request = ApplicationUsageReportForBasicSearchRequest;
            request.ApplicationId = 3;
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedSearchTypeIdQuery = "SearchTypeID:(\"1\" OR \"22\" OR \"23\" OR \"54\")";
            const string expectedEventIdQuery = "EventID:(\"215\")";
            const string expectedApplicationId = "3";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.FilterQueries.Count);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualApplicationIdFieldQuery = (SolrFieldQuery)actualFilterQueries[1];
            var actualSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery, "Site identifiers are not match.");
            Assert.AreEqual(expectedApplicationId, actualApplicationIdFieldQuery.FieldValue, "Application identifier is not match.");
            Assert.AreEqual(expectedSearchTypeIdQuery, actualSearchTypeIdQuery, "Search type identifiers are not match.");
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery, "Event identifier is not match.");
        }

        /// <summary>
        /// Scenario: Test Generate method when request to get report including all applications for reference search.
        /// Expectation: Result should not be null and return query for search type ids with event ids 
        /// </summary>
        [TestMethod]
        public void GenerateWithAllApplicationsSelectionForReferenceSearchTest()
        {
            //Arrange
            var request = ApplicationUsageReportForReferenceSearchRequest;
            const string expectedSearchTypeIdQuery = "SearchTypeID:(\"37\" OR \"38\" OR \"39\" OR \"40\" OR \"41\" OR \"49\")";
            const string expectedEventIdQuery = "EventID:(\"114\" OR \"150\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.FilterQueries.Count);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            Assert.AreEqual(expectedSearchTypeIdQuery, actualSearchTypeIdQuery, "Search type identifiers are not match.");
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery, "Event identifiers are not match.");
        }

        /// <summary>
        /// Scenario: Test Generate method when request to get report including web applications for reference search.
        /// Expectation: Result should not be null and return query for search type ids with event ids 
        /// </summary>
        [TestMethod]
        public void GenerateWithWebApplicationsSelectionForReferenceSearchTest()
        {
            //Arrange
            var request = ApplicationUsageReportForReferenceSearchRequest;
            request.ApplicationId = 1;
            request.SubSiteId = 2;
            const string expectedSearchTypeIdQuery = "SearchTypeID:(\"37\" OR \"38\" OR \"39\" OR \"40\" OR \"41\" OR \"49\")";
            const string expectedEventIdQuery = "EventID:(\"114\")";
            const string expectedApplicationId = "AppID:(\"1\")";
            const string expectedSiteIdQuery = "SiteID:(\"2\")";

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.FilterQueries.Count);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSubSiteId = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualApplicationId = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            Assert.AreEqual(expectedSiteIdQuery, actualSubSiteId, "Sub site identifier is not match.");
            Assert.AreEqual(expectedApplicationId, actualApplicationId, "Application identifier is not match.");
            Assert.AreEqual(expectedSearchTypeIdQuery, actualSearchTypeIdQuery, "Search type identifiers are not match.");
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery, "Event identifier is not match.");
        }

        /// <summary>
        /// Scenario: Test Generate method when request to get report including Ipad applications for reference search.
        /// Expectation: Result should not be null and return query for search type ids with event id 
        /// </summary>
        [TestMethod]
        public void GenerateWithIpadApplicationsSelectionForReferenceSearchTest()
        {
            //Arrange
            var request = ApplicationUsageReportForReferenceSearchRequest;
            request.ApplicationId = 2;
            const string expectedSearchTypeIdQuery = "SearchTypeID:(\"37\" OR \"38\" OR \"39\" OR \"40\" OR \"41\" OR \"49\")";
            const string expectedEventIdQuery = "EventID:(\"150\")";
            const string expectedApplicationId = "AppID:(\"2\")";
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.FilterQueries.Count);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSubSiteIds = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualApplicationId = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            Assert.AreEqual(expectedSiteIdQuery, actualSubSiteIds, "Sub site identifiers are not match.");
            Assert.AreEqual(expectedApplicationId, actualApplicationId, "Application identifier is not match.");
            Assert.AreEqual(expectedSearchTypeIdQuery, actualSearchTypeIdQuery, "Search type identifiers are not match.");
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery, "Event identifier is not match.");
        }

        /// <summary>
        /// Scenario: Test Generate method when request to get report including web api applications for reference search.
        /// Expectation: Result should not be null and return query for search type ids with event id 
        /// </summary>
        [TestMethod]
        public void GenerateWithWebApiApplicationsSelectionForReferenceSearchTest()
        {
            //Arrange
            var request = ApplicationUsageReportForReferenceSearchRequest;
            request.ApplicationId = 3;
            const string expectedSearchTypeIdQuery = "SearchTypeID:(\"37\" OR \"38\" OR \"39\" OR \"40\" OR \"41\" OR \"49\")";
            const string expectedEventIdQuery = "EventID:(\"0\")";
            const string expectedApplicationId = "AppID:(\"3\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.FilterQueries.Count);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualApplicationId = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            Assert.AreEqual(expectedApplicationId, actualApplicationId, "Application identifier is not match.");
            Assert.AreEqual(expectedSearchTypeIdQuery, actualSearchTypeIdQuery, "Search type identifiers are not match.");
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery, "Event identifier is not match.");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the application usage report for basic search request.
        /// </summary>
        /// <value>
        /// The application usage report for basic search request.
        /// </value>
        private static ApplicationUsageReportRequest ApplicationUsageReportForBasicSearchRequest => new ApplicationUsageReportRequest
        {
            ApplicationId = 0,
            CompanyIds = new List<int> { 729 },
            SubSiteId = null,
            StartDate = DateTime.Now.AddYears(-1),
            EndDate = DateTime.Now,
            DepartmentName = "all",
            FunctionName = "allF",
            SearchTypeName = ReportSearchType.TextSearchType,
            SearchTypeIds = new List<string> { "1", "22", "23", "54" }
        };

        /// <summary>
        /// Gets the application usage report for reference search request.
        /// </summary>
        /// <value>
        /// The application usage report for reference search request.
        /// </value>
        private static ApplicationUsageReportRequest ApplicationUsageReportForReferenceSearchRequest => new ApplicationUsageReportRequest
        {
            ApplicationId = 0,
            CompanyIds = new List<int> { 729 },
            StartDate = DateTime.Now.AddYears(-1),
            EndDate = DateTime.Now,
            DepartmentName = "all",
            FunctionName = "allF",
            SearchTypeName = ReportSearchType.CrossReferenceType,
            SearchTypeIds = new List<string> { "37", "38", "39", "40", "41", "49" }
        };


        #endregion
    }
}