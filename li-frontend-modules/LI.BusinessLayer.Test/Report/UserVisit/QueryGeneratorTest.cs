using LI.BusinessLayer.Report.UserVisit;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient.Query;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using ApplicationId = LI.Core.Common.Constants.ApplicationId;

namespace LI.BusinessLayer.Test.Report.UserVisit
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
            _target = new QueryGenerator("LI", _mockSubSiteInformation.Object, _mockReportUnitOfWork.Object)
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
        public void GenerateTest()
        {
            //Arrange
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(ReportTestData.UserVisitReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.AreEqual(0, actual.Start, "Start not match");
            Assert.AreEqual(0, actual.Rows, "Rows not match");
            Assert.IsNotNull(actual.FilterQueries);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery, "Site identifier is not match.");
        }

        /// <summary>
        /// Scenario: Test method for generate query without company
        /// Expectation: Result should not be null and should return query
        /// </summary>
        [TestMethod]
        public void GenerateWithoutCompanyTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(ReportTestData.UserVisitReportRequestWithoutCompany);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.AreEqual(0, actual.Start, "Start not match");
            Assert.AreEqual(0, actual.Rows, "Rows not match");
            Assert.IsNotNull(actual.FilterQueries);
        }

        /// <summary>
        /// Scenario: Test method for generate query with null request
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void QueryGenerateTestWithNullRequest()
        {
            //Act
            var actual = _target.Generate((UserVisitReportRequest)null);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method to generate query when request origin from Web or Api with application identifier as null.
        /// Expectation: Result should not be null and event-id filter has all relative events.
        /// </summary>
        [TestMethod]
        public void QueryGenerateWithApplicationIdIsNullTest()
        {
            var request = new UserVisitReportRequest { ApplicationId = null };
            var expectedEventIdFilter = "EventID:(\"231\")";
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            // Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.FilterQueries.Count);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery, "Site identifier is not match.");
            var actualEventIdFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(1));
            Assert.AreEqual(expectedEventIdFilter, actualEventIdFilter, "Event ids in query are not equal");
        }

        /// <summary>
        /// Scenario: Test method to generate query when request origin from Web or Api with application identifier is zero.
        /// Expectation: Result should not be null and event-id filter has all relative events
        /// </summary>
        [TestMethod]
        public void QueryGenerateWithApplicationIdIsZeroTest()
        {
            var request = new UserVisitReportRequest { ApplicationId = 0 };
            var expectedEventIdFilter = "EventID:(\"231\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            // Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.FilterQueries.Count);
            var actualEventIdFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(1));
            Assert.AreEqual(expectedEventIdFilter, actualEventIdFilter, "Event ids in query are not equal");
        }

        /// <summary>
        /// Scenario: Test method to generate query when request origin from Web.
        /// Expectation: Result should not be null and Application and Event filter must match expectation.
        /// </summary>
        [TestMethod]
        public void QueryGenerateWithWebApplicationTest()
        {
            var request = new UserVisitReportRequest { ApplicationId = ApplicationId.Web };
            var expectedAppIdFilter = "AppID:(\"1\")";
            var expectedEventIdFilter = "EventID:(\"231\")";
            const string expectedSiteIdFilter = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            // Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.FilterQueries.Count);
            var actualSubSiteIdsFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(0));
            Assert.AreEqual(expectedSiteIdFilter, actualSubSiteIdsFilter, "Sub site ids in query are not equal");
            var actualAppIdFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(1));
            Assert.AreEqual(expectedAppIdFilter, actualAppIdFilter, "Application ids in query are not equal");
            var actualEventIdFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(2));
            Assert.AreEqual(expectedEventIdFilter, actualEventIdFilter, "Event ids in query are not equal");
        }

        /// <summary>
        /// Scenario: Test method to generate query when request origin from Api
        /// Expectation: Result should not be null and Application and Event filter must match expectation.
        /// </summary>
        [TestMethod]
        public void QueryGenerateWithApiApplicationTest()
        {
            var request = new UserVisitReportRequest { ApplicationId = ApplicationId.Api };
            var expectedAppIdFilter = "AppID:(\"3\")";
            var expectedEventIdFilter = "EventID:(\"231\")";
            const string expectedSiteIdFilter = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            // Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.FilterQueries.Count);
            var actualSubSiteIdsFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(0));
            Assert.AreEqual(expectedSiteIdFilter, actualSubSiteIdsFilter, "Sub site ids in query are not equal");
            var actualAppIdFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(1));
            Assert.AreEqual(expectedAppIdFilter, actualAppIdFilter, "Application ids in query are not equal");
            var actualEventIdFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(2));
            Assert.AreEqual(expectedEventIdFilter, actualEventIdFilter, "Event ids in query are not equal");
        }

        /// <summary>
        /// Scenario: Test method for generate query with null the user visit report request
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void QueryGenerateTestWithNullUserVisitReportRequest()
        {
            //Act
            var actual = _target.Generate((Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest)null);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method for generate query for the user visit report request
        /// Expectation: Result should not be null and should return query
        /// </summary>
        [TestMethod]
        public void GenerateForUserVisitReportRequestTest()
        {
            //Arrange
            var expectedEventIdFilter = "EventID:(\"231\")";

            //Act
            var actual = _target.Generate(ReportTestData.UserVisitReportMonthlyTypeRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.AreEqual(0, actual.Start);
            Assert.AreEqual(0, actual.Rows);
            Assert.IsNotNull(actual.FilterQueries);
            var actualEventIdFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(0));
            Assert.AreEqual(expectedEventIdFilter, actualEventIdFilter);
        }

        /// <summary>
        /// Scenario: Test method for generate query for the user visit report with customer segments
        /// Expectation: Result should match with expectation
        /// </summary>
        [TestMethod]
        public void GenerateUserVisitReportQueryWithCustomerSegmentsTest()
        {
            //Arrange
            var request = ReportTestData.UserVisitReportMonthlyTypeRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.AddRange(new List<long> { 4, 5 });
            _mockReportUnitOfWork.Setup(x => x.CustomerSegmentRepository.GetCustomerSegmentNames(It.IsAny<List<long>>())).Returns(new List<string> { "Law Large", "Law Mid" });

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.AreEqual(0, actual.Start);
            Assert.AreEqual(0, actual.Rows);
            Assert.IsNotNull(actual.FilterQueries);
            var filterQueries = actual.FilterQueries;
            Assert.AreEqual(3, filterQueries.Count);
            var customerSegmentsQuery = filterQueries.ElementAt(0) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(customerSegmentsQuery);
            Assert.AreEqual(AppUsageIndex.CustomerSegment, customerSegmentsQuery.FieldName);
            Assert.AreEqual(2, customerSegmentsQuery.FieldValues.Count());
            var eventIdQuery = filterQueries.ElementAt(1) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(1, eventIdQuery.FieldValues.Count());
        }

        /// <summary>
        /// Scenario: Test method for generate query for the user visit report with customer segment unit
        /// Expectation: Result should match with expectation
        /// </summary>
        [TestMethod]
        public void GenerateUserVisitReportQueryWithCustomerSegmentUnitTest()
        {
            //Arrange
            var request = ReportTestData.UserVisitReportMonthlyTypeRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentUnitIds.AddRange(new List<long> { 1, 2 });
            _mockReportUnitOfWork.Setup(x => x.CustomerSegmentUnitRepository.GetCustomerSegmentUnitNames(It.IsAny<List<long>>())).Returns(new List<string> { "Large", "Tax" });

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.AreEqual(0, actual.Start);
            Assert.AreEqual(0, actual.Rows);
            Assert.IsNotNull(actual.FilterQueries);
            var filterQueries = actual.FilterQueries;
            Assert.AreEqual(3, filterQueries.Count);
            var customerSegmentUnitsQuery = filterQueries.ElementAt(0) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(customerSegmentUnitsQuery);
            Assert.AreEqual(AppUsageIndex.CustomerSegmentUnit, customerSegmentUnitsQuery.FieldName);
            Assert.AreEqual(2, customerSegmentUnitsQuery.FieldValues.Count());
            var eventIdQuery = filterQueries.ElementAt(1) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(1, eventIdQuery.FieldValues.Count());
        }

        #endregion
    }
}
