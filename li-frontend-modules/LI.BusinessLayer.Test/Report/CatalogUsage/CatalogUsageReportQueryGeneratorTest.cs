using LI.BusinessLayer.Report.CatalogUsage;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Library;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.SolrClient.Query;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ApplicationId = LI.Core.Common.Constants.ApplicationId;

namespace LI.BusinessLayer.Test.Report.CatalogUsage
{
    /// <summary>
    /// Catalog usage report query generator test class
    /// </summary>
    [TestClass]
    public class CatalogUsageReportQueryGeneratorTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICatalogUsageReportQueryGenerator _target;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;
        
        /// <summary>
        /// The mock report unit of work
        /// </summary>
        private Mock<IReportUnitOfWork> _mockReportUnitOfWork;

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
            _target = new CatalogUsageReportQueryGenerator("LI", _mockSubSiteInformation.Object, _mockReportUnitOfWork.Object)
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

        #region Test Cases

        /// <summary>
        /// Scenario: Test generate method for null request
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GenerateQueryWithNullRequestTest()
        {
            //Act
            var actual = _target.Generate(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test generate method for catalog document usage graph.
        /// Expectation: Result should be not null and have filter queries.
        /// </summary>
        [TestMethod]
        public void GenerateQueryForCatalogDocumentUsageReportTest()
        {
            //Arrange
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(CatalogDocumentUsageReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.AreEqual(0, actual.Start, "Start not match");
            Assert.AreEqual(0, actual.Rows, "Rows not match");
            Assert.IsNotNull(actual.FilterQueries);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery, "Site identifier is not match.");
        }

        /// <summary>
        /// Scenario: Test generate method for catalog document usage graph.
        /// Expectation: The result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GenerateQueryForCatalogDocumentUsageReportWithQueryTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(CatalogDocumentUsageReportRequest);

            //Assert
            Assert.IsNotNull(actual);

            var mainQuery = actual.Query as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(mainQuery);
            Assert.AreEqual(AppUsageIndex.CompanyId, mainQuery.FieldName);
            Assert.AreEqual(2, mainQuery.FieldValues.Count());

            var filterQueries = actual.FilterQueries;
            Assert.IsNotNull(filterQueries);
            Assert.AreEqual(6, filterQueries.Count);

            var siteIdQuery = filterQueries.ElementAt(0) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(siteIdQuery);
            Assert.AreEqual(AppUsageIndex.SiteId, siteIdQuery.FieldName);
            Assert.AreEqual(3, siteIdQuery.FieldValues.Count());

            var applicationIdQuery = filterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(applicationIdQuery);
            Assert.AreEqual(AppUsageIndex.AppId, applicationIdQuery.FieldName);
            Assert.AreEqual(ApplicationId.Web.ToString(CultureInfo.InvariantCulture), applicationIdQuery.FieldValue);


            var eventIdQuery = filterQueries.ElementAt(2) as SolrFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(EventType.LibraryCatalog.ToString(CultureInfo.InvariantCulture), eventIdQuery.FieldValue);

            var publisherQuery = filterQueries.ElementAt(3) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.FieldName);
            Assert.AreEqual(2, publisherQuery.FieldValues.Count());

            var dateRangeQuery = filterQueries.ElementAt(4) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20151002, dateRangeQuery.From);
            Assert.AreEqual(20161002, dateRangeQuery.To);

        }

        /// <summary>
        /// Scenario: Test method for generate query for catalog report with Api application.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GenerateQueryForCatalogUsageReportsWithWebApiApplicationTest()
        {
            //Arrange
            var request = CatalogDocumentUsageReportRequest;
            request.ApplicationId = ApplicationId.Api;
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);

            var mainQuery = actual.Query as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(mainQuery);
            Assert.AreEqual(AppUsageIndex.CompanyId, mainQuery.FieldName);
            Assert.AreEqual(2, mainQuery.FieldValues.Count());

            var filterQueries = actual.FilterQueries;
            Assert.IsNotNull(filterQueries);
            Assert.AreEqual(6, filterQueries.Count);

            var siteIdQuery = filterQueries.ElementAt(0) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(siteIdQuery);
            Assert.AreEqual(AppUsageIndex.SiteId, siteIdQuery.FieldName);
            Assert.AreEqual(3, siteIdQuery.FieldValues.Count());

            var applicationIdQuery = filterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(applicationIdQuery);
            Assert.AreEqual(AppUsageIndex.AppId, applicationIdQuery.FieldName);
            Assert.AreEqual(ApplicationId.Api.ToString(CultureInfo.InvariantCulture), applicationIdQuery.FieldValue);

            var eventIdQuery = filterQueries.ElementAt(2) as SolrFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(EventType.LibraryCatalog.ToString(CultureInfo.InvariantCulture), eventIdQuery.FieldValue);

            var dateRangeQuery = filterQueries.ElementAt(4) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20151002, dateRangeQuery.From);
            Assert.AreEqual(20161002, dateRangeQuery.To);
        }


        /// <summary>
        /// Scenario: Test method for generate query for catalog request without company.
        /// Expectation: Result should not be null and should return query.
        /// </summary>
        [TestMethod]
        public void GenerateQueryForCatalogUsageReportsWithoutCompanyTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(CatalogDocumentUsageReportRequestWithoutCompany);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.AreEqual(0, actual.Start, "Start not match");
            Assert.AreEqual(0, actual.Rows, "Rows not match");
            Assert.IsNotNull(actual.FilterQueries);
        }

        /// <summary>
        /// Scenario: Test method for generate query for catalog report with customer segment unit.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GenerateQueryForCatalogReportQueryWithCustomerSegmentsTest()
        {
            //Arrange
            var request = CatalogDocumentUsageReportRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.AddRange(new List<long> { 4, 5 });
            _mockReportUnitOfWork.Setup(x => x.CustomerSegmentRepository.GetCustomerSegmentNames(It.IsAny<List<long>>())).Returns(new List<string> { "Law Large", "Law Mid" });
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            var mainQuery = actual.Query as SolrQuery;
            Assert.IsNotNull(mainQuery);

            var filterQueries = actual.FilterQueries;
            Assert.IsNotNull(filterQueries);
            Assert.AreEqual(7, filterQueries.Count);

            var siteIdQuery = filterQueries.ElementAt(0) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(siteIdQuery);
            Assert.AreEqual(AppUsageIndex.SiteId, siteIdQuery.FieldName);
            Assert.AreEqual(3, siteIdQuery.FieldValues.Count());

            var applicationIdQuery = filterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(applicationIdQuery);
            Assert.AreEqual(AppUsageIndex.AppId, applicationIdQuery.FieldName);
            Assert.AreEqual(ApplicationId.Web.ToString(CultureInfo.InvariantCulture), applicationIdQuery.FieldValue);

            var customerSegmentsQuery = filterQueries.ElementAt(2) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(customerSegmentsQuery);
            Assert.AreEqual(AppUsageIndex.CustomerSegment, customerSegmentsQuery.FieldName);
            Assert.AreEqual(2, customerSegmentsQuery.FieldValues.Count());

            var eventIdQuery = filterQueries.ElementAt(3) as SolrFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(EventType.LibraryCatalog.ToString(CultureInfo.InvariantCulture), eventIdQuery.FieldValue);

            var publisherQuery = filterQueries.ElementAt(4) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.FieldName);
            Assert.AreEqual(2, publisherQuery.FieldValues.Count());

            var dateRangeQuery = filterQueries.ElementAt(5) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20151002, dateRangeQuery.From);
            Assert.AreEqual(20161002, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test method for generate query for catalog report with customer segment unit.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GenerateQueryForCatalogUsageReportQueryWithCustomerSegmentUnitTest()
        {
            //Arrange
            var request = CatalogDocumentUsageReportRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentUnitIds.AddRange(new List<long> { 1, 2 });
            _mockReportUnitOfWork.Setup(x => x.CustomerSegmentUnitRepository.GetCustomerSegmentUnitNames(It.IsAny<List<long>>())).Returns(new List<string> { "Large", "Tax" });
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            var mainQuery = actual.Query as SolrQuery;
            Assert.IsNotNull(mainQuery);

            var filterQueries = actual.FilterQueries;
            Assert.IsNotNull(filterQueries);
            Assert.AreEqual(7, filterQueries.Count);

            var siteIdQuery = filterQueries.ElementAt(0) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(siteIdQuery);
            Assert.AreEqual(AppUsageIndex.SiteId, siteIdQuery.FieldName);
            Assert.AreEqual(3, siteIdQuery.FieldValues.Count());

            var applicationIdQuery = filterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(applicationIdQuery);
            Assert.AreEqual(AppUsageIndex.AppId, applicationIdQuery.FieldName);
            Assert.AreEqual(ApplicationId.Web.ToString(CultureInfo.InvariantCulture), applicationIdQuery.FieldValue);

            var customerSegmentUnitsQuery = filterQueries.ElementAt(2) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(customerSegmentUnitsQuery);
            Assert.AreEqual(AppUsageIndex.CustomerSegmentUnit, customerSegmentUnitsQuery.FieldName);
            Assert.AreEqual(2, customerSegmentUnitsQuery.FieldValues.Count());

            var eventIdQuery = filterQueries.ElementAt(3) as SolrFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(EventType.LibraryCatalog.ToString(CultureInfo.InvariantCulture), eventIdQuery.FieldValue);

            var publisherQuery = filterQueries.ElementAt(4) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.FieldName);
            Assert.AreEqual(2, publisherQuery.FieldValues.Count());

            var dateRangeQuery = filterQueries.ElementAt(5) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20151002, dateRangeQuery.From);
            Assert.AreEqual(20161002, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test method for generate query for catalog document usage report without publisher titles.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GenerateQueryForCatalogDocumentUsageReportQueryWithoutPublisherTitlesTest()
        {
            //Arrange
            var request = CatalogDocumentUsageReportRequest;
            request.Publishers.Clear();
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);

            var mainQuery = actual.Query as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(mainQuery);
            Assert.AreEqual(AppUsageIndex.CompanyId, mainQuery.FieldName);
            Assert.AreEqual(2, mainQuery.FieldValues.Count());

            var filterQueries = actual.FilterQueries;
            Assert.IsNotNull(filterQueries);
            Assert.AreEqual(6, filterQueries.Count);

            var siteIdQuery = filterQueries.ElementAt(0) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(siteIdQuery);
            Assert.AreEqual(AppUsageIndex.SiteId, siteIdQuery.FieldName);
            Assert.AreEqual(3, siteIdQuery.FieldValues.Count());

            var applicationIdQuery = filterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(applicationIdQuery);
            Assert.AreEqual(AppUsageIndex.AppId, applicationIdQuery.FieldName);
            Assert.AreEqual(ApplicationId.Web.ToString(CultureInfo.InvariantCulture), applicationIdQuery.FieldValue);

            var eventIdQuery = filterQueries.ElementAt(2) as SolrFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(EventType.LibraryCatalog.ToString(CultureInfo.InvariantCulture), eventIdQuery.FieldValue);

            var publisherQuery = filterQueries.ElementAt(3) as SolrHasValueQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.Field);

            var dateRangeQuery = filterQueries.ElementAt(4) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20151002, dateRangeQuery.From);
            Assert.AreEqual(20161002, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test generate method for catalog check-in check-out graph query with invalid option.
        /// Expectation: Result should not be null and should return query without any eventId query.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "CheckOut")]
        [TestMethod]
        public void GenerateQueryForCatalogCheckInCheckOutUsageReportTest()
        {
            //Arrange
            var request = CatalogDocumentCheckInCheckOutReportRequest;
            request.CatalogTransactionType = string.Empty;
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.AreEqual(0, actual.Start, "Start not match");
            Assert.AreEqual(0, actual.Rows, "Rows not match");
            Assert.IsNotNull(actual.FilterQueries);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery, "Site identifier is not match.");
        }

        /// <summary>
        /// Scenario: Test generate method for catalog check-in graph query.
        /// Expectation: Result should not be null and should contain check-in event id in query.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "CheckOut")]
        [TestMethod]
        public void GenerateQueryForCatalogCheckInCheckOutReportWithCheckInTypeTest()
        {
            //Arrange
            var request = CatalogDocumentCheckInCheckOutReportRequest;
            request.CatalogTransactionType = LibraryCatalogBorrowAction.CheckIn;
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);

            var mainQuery = actual.Query as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(mainQuery);
            Assert.AreEqual(AppUsageIndex.CompanyId, mainQuery.FieldName);
            Assert.AreEqual(2, mainQuery.FieldValues.Count());

            var filterQueries = actual.FilterQueries;
            Assert.IsNotNull(filterQueries);
            Assert.AreEqual(5, filterQueries.Count);

            var siteIdQuery = filterQueries.ElementAt(0) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(siteIdQuery);
            Assert.AreEqual(AppUsageIndex.SiteId, siteIdQuery.FieldName);
            Assert.AreEqual(3, siteIdQuery.FieldValues.Count());

            var applicationIdQuery = filterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(applicationIdQuery);
            Assert.AreEqual(AppUsageIndex.AppId, applicationIdQuery.FieldName);
            Assert.AreEqual(ApplicationId.Web.ToString(CultureInfo.InvariantCulture), applicationIdQuery.FieldValue);


            var eventIdQuery = filterQueries.ElementAt(2) as SolrFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(EventType.LibraryCatalogCheckIn.ToString(CultureInfo.InvariantCulture), eventIdQuery.FieldValue);

            var dateRangeQuery = filterQueries.ElementAt(3) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20151002, dateRangeQuery.From);
            Assert.AreEqual(20161002, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test generate method for catalog check-out graph query.
        /// Expectation: Result should not be null and should contain check-out event id in query.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "CheckOut")]
        [TestMethod]
        public void GenerateQueryForCatalogCheckInCheckOutReportWithCheckOutTypeTest()
        {
            //Arrange
            var request = CatalogDocumentCheckInCheckOutReportRequest;
            request.CatalogTransactionType = LibraryCatalogBorrowAction.Checkout;
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);

            var mainQuery = actual.Query as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(mainQuery);
            Assert.AreEqual(AppUsageIndex.CompanyId, mainQuery.FieldName);
            Assert.AreEqual(2, mainQuery.FieldValues.Count());

            var filterQueries = actual.FilterQueries;
            Assert.IsNotNull(filterQueries);
            Assert.AreEqual(5, filterQueries.Count);

            var siteIdQuery = filterQueries.ElementAt(0) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(siteIdQuery);
            Assert.AreEqual(AppUsageIndex.SiteId, siteIdQuery.FieldName);
            Assert.AreEqual(3, siteIdQuery.FieldValues.Count());

            var applicationIdQuery = filterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(applicationIdQuery);
            Assert.AreEqual(AppUsageIndex.AppId, applicationIdQuery.FieldName);
            Assert.AreEqual(ApplicationId.Web.ToString(CultureInfo.InvariantCulture), applicationIdQuery.FieldValue);

            var eventIdQuery = filterQueries.ElementAt(2) as SolrFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(EventType.LibraryCatalogCheckout.ToString(CultureInfo.InvariantCulture), eventIdQuery.FieldValue);

            var dateRangeQuery = filterQueries.ElementAt(3) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20151002, dateRangeQuery.From);
            Assert.AreEqual(20161002, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test generate method for catalog check-in/out graph query.
        /// Expectation: Result should not be null and should contain both check-in and check-out event ids in query.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "CheckOut")]
        [TestMethod]
        public void GenerateQueryForCatalogCheckInCheckOutReportWithBothCheckInCheckOutTypeTest()
        {
            //Arrange
            var request = CatalogDocumentCheckInCheckOutReportRequest;
            request.CatalogTransactionType = string.Empty;
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);

            var mainQuery = actual.Query as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(mainQuery);
            Assert.AreEqual(AppUsageIndex.CompanyId, mainQuery.FieldName);
            Assert.AreEqual(2, mainQuery.FieldValues.Count());

            var filterQueries = actual.FilterQueries;
            Assert.IsNotNull(filterQueries);
            Assert.AreEqual(5, filterQueries.Count);

            var siteIdQuery = filterQueries.ElementAt(0) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(siteIdQuery);
            Assert.AreEqual(AppUsageIndex.SiteId, siteIdQuery.FieldName);
            Assert.AreEqual(3, siteIdQuery.FieldValues.Count());

            var applicationIdQuery = filterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(applicationIdQuery);
            Assert.AreEqual(AppUsageIndex.AppId, applicationIdQuery.FieldName);
            Assert.AreEqual(ApplicationId.Web.ToString(CultureInfo.InvariantCulture), applicationIdQuery.FieldValue);


            var multiEventCriteriaQuery = filterQueries.ElementAt(2) as SolrMultipleCriteriaQuery;
            Assert.IsNotNull(multiEventCriteriaQuery);
            var eventIdQueries = multiEventCriteriaQuery.Queries as List<ISolrQuery>;
            Assert.IsNotNull(eventIdQueries);
            var checkInQuery = eventIdQueries.ElementAt(0) as SolrFieldQuery;
            Assert.IsNotNull(checkInQuery);
            var checkOutQuery = eventIdQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(checkOutQuery);
            Assert.AreEqual(QueryOperator.Or, multiEventCriteriaQuery.Operator);
            Assert.AreEqual(2, multiEventCriteriaQuery.Queries.Count());
            Assert.AreEqual(AppUsageIndex.EventId, checkInQuery.FieldName);
            Assert.AreEqual(EventType.LibraryCatalogCheckIn.ToString(CultureInfo.InvariantCulture), checkInQuery.FieldValue);
            Assert.AreEqual(EventType.LibraryCatalogCheckout.ToString(CultureInfo.InvariantCulture), checkOutQuery.FieldValue);


            var dateRangeQuery = filterQueries.ElementAt(3) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20151002, dateRangeQuery.From);
            Assert.AreEqual(20161002, dateRangeQuery.To);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the catalog document check-in check-out report request.
        /// </summary>
        /// <value>
        /// The catalog document check-in check-out report request.
        /// </value>
        private static Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportRequest CatalogDocumentCheckInCheckOutReportRequest
        {
            get
            {
                var request = CatalogDocumentUsageReportRequestWithoutCompany;
                request.CompanyIds.AddRange(new List<int> { 1, 2 });
                request.ReportType = CatalogUsageReportType.CheckInCheckOutReport;
                return request;
            }
        }

        /// <summary>
        /// Gets the library report data request.
        /// </summary>
        /// <value>
        /// The library report data request.
        /// </value>
        private static Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportRequest CatalogDocumentUsageReportRequest
        {
            get
            {
                var request = CatalogDocumentUsageReportRequestWithoutCompany;
                request.CompanyIds.AddRange(new List<int> { 1, 2 });
                request.Publishers.AddRange(new List<string> { "Kluwer", "Diversen" });
                return request;
            }
        }

        /// <summary>
        /// Gets the library report request without company.
        /// </summary>
        /// <value>
        /// The library report request without company.
        /// </value>
        public static Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportRequest CatalogDocumentUsageReportRequestWithoutCompany
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = 0,
                    ReportType = CatalogUsageReportType.DocumentUsageReport
                };
            }
        }

        #endregion
    }
}
