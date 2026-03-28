using LI.BusinessLayer.Report.Users;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Reports.Users;
using LI.SolrClient.Query;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.Users
{
    /// <summary>
    /// Users report query generator test class
    /// </summary>
    [TestClass]
    public class UsersReportQueryGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private UsersReportQueryGenerator _target;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock report unit of work
        /// </summary>
        private Mock<IReportUnitOfWork> _mockReportUnitOfWork;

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
            _mockReportUnitOfWork = new Mock<IReportUnitOfWork>();
            _target = new UsersReportQueryGenerator("LI", _mockSubSiteInformation.Object, _mockReportUnitOfWork.Object)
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
        /// Expectation: Result should not be null and return generated query.
        /// </summary>
        [TestMethod]
        public void GenerateQueryTest()
        {
            //Arrange
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdQuery = "EventID:(\"27\" OR \"217\" OR \"23\")";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20220101 TO 20230101]";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(UsersReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.IsNotNull(actual.FilterQueries);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[2]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
        }

        /// <summary>
        /// Scenario: Test method for generate query with previous year.
        /// Expectation: Result should not be null and return generated query.
        /// </summary>
        [TestMethod]
        public void GenerateQueryWithPreviousYearTest()
        {
            //Arrange
            var request = UsersReportRequest;
            request.SubSiteId = 1;
            request.ReportOption = SearchReportGroup.PreviousYear;
            const string expectedSiteIdQuery = "SiteID:(\"1\")";
            const string expectedEventIdQuery = "EventID:(\"27\" OR \"217\" OR \"23\")";
            const string expectedShortTimeStamp = "(ShortTimeStamp:[20210101 TO 20220101] OR ShortTimeStamp:[20220101 TO 20230101])";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[2]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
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
        /// Scenario: Test Generate method when request to get report with any company selection.
        /// Expectation: Result should not be null and return generated query.
        /// </summary>
        [TestMethod]
        public void GenerateWithCompanySelectionTest()
        {
            //Arrange
            var request = UsersReportRequest;
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdQuery = "EventID:(\"27\" OR \"217\" OR \"23\")";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20220101 TO 20230101]";
            const string expectedQuery = "CompID:(\"1\" OR \"2\" OR \"3\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.FilterQueries.Count);
            var actualQuery = QuerySerializer.Serialize(actual.Query);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[2]);
            Assert.AreEqual(expectedQuery, actualQuery);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
        }

        /// <summary>
        /// Scenario: Test Generate method when request to get report without any company selection.
        /// Expectation: Result should not be null and return generated query. 
        /// </summary>
        [TestMethod]
        public void GenerateWithoutCompanySelectionTest()
        {
            //Arrange
            var request = UsersReportRequest;
            request.CompanyIds.Clear();
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdQuery = "EventID:(\"27\" OR \"217\" OR \"23\")";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20220101 TO 20230101]";
            const string expectedQuery = "*:*";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualQuery = QuerySerializer.Serialize(actual.Query);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[2]);
            Assert.AreEqual(expectedQuery, actualQuery);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
        }

        /// <summary>
        /// Scenario: Test Generate method when request to get report including all applications with custom segment selection.
        /// Expectation: Result should not be null and return generated query. 
        /// </summary>
        [TestMethod]
        public void GenerateWithCustomSegmentTest()
        {
            //Arrange
            var request = UsersReportRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.AddRange(new List<long> { 4, 5 });
            _mockReportUnitOfWork.Setup(x => x.CustomerSegmentRepository.GetCustomerSegmentNames(It.IsAny<List<long>>())).Returns(new List<string> { "Law Large", "Law Mid" });
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdQuery = "EventID:(\"27\" OR \"217\" OR \"23\")";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20220101 TO 20230101]";
            const string expectedQuery = "*:*";
            const string expectedCustomSegmentsQuery = "CustomerSegment:(\"Law Large\" OR \"Law Mid\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualQuery = QuerySerializer.Serialize(actual.Query);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualCustomSegmentsQuery = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[3]);
            Assert.AreEqual(expectedQuery, actualQuery);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedCustomSegmentsQuery, actualCustomSegmentsQuery);
        }

        /// <summary>
        /// Scenario: Test Generate method when request to get report including all applications with customer segment unit selection.
        /// Expectation: Result should not be null and return generated query. 
        /// </summary>
        [TestMethod]
        public void GenerateWithCustomSegmentUnitTest()
        {
            //Arrange
            var request = UsersReportRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.Clear();
            request.CustomerSegmentUnitIds.AddRange(new List<long> { 1, 2 });
            _mockReportUnitOfWork.Setup(x => x.CustomerSegmentUnitRepository.GetCustomerSegmentUnitNames(It.IsAny<List<long>>())).Returns(new List<string> { "Legal", "Tax" });
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdQuery = "EventID:(\"27\" OR \"217\" OR \"23\")";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20220101 TO 20230101]";
            const string expectedQuery = "*:*";
            const string expectedCustomSegmentsUnitQuery = "CustomerSegmentUnit:(\"Legal\" OR \"Tax\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualQuery = QuerySerializer.Serialize(actual.Query);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualCustomSegmentsUnitQuery = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[3]);
            Assert.AreEqual(expectedQuery, actualQuery);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedCustomSegmentsUnitQuery, actualCustomSegmentsUnitQuery);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the get users report request.
        /// </summary>
        /// <value>
        /// The get users report request.
        /// </value>
        public static UsersReportRequest UsersReportRequest
        {
            get
            {
                const string startDate = "01-01-2022";
                const string endDate = "01-01-2023";
                var request = new UsersReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = null,
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        #endregion
    }
}
