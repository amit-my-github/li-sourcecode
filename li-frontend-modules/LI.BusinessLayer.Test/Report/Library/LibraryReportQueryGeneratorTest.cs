using LI.BusinessLayer.Report.Library;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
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
using SolrFieldQuery = LI.SolrClient.Query.SolrFieldQuery;

namespace LI.BusinessLayer.Test.Report.Library
{
    /// <summary>
    /// Library report query generator test class
    /// </summary>
    [TestClass]
    public class LibraryReportQueryGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryReportQueryGenerator _target;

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
            _target = new LibraryReportQueryGenerator("LI", _mockSubSiteInformation.Object, _mockReportUnitOfWork.Object)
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
            var actual = _target.Generate(LibraryReportDataRequest);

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
        /// Scenario: Test method for generate query without company
        /// Expectation: Result should not be null and should return query
        /// </summary>
        [TestMethod]
        public void GenerateWithoutCompanyTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(LibraryReportRequestWithoutCompany);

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
            var actual = _target.Generate(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for generate query for library report
        /// Expectation: Result should match with expectation
        /// </summary>
        [TestMethod]
        public void GenerateLibraryReportQueryTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(LibraryReportDataRequest);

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
            Assert.AreEqual(EventType.OpenLibraryBook.ToString(CultureInfo.InvariantCulture), eventIdQuery.FieldValue);

            var publisherQuery = filterQueries.ElementAt(3) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.FieldName);
            Assert.AreEqual(2, publisherQuery.FieldValues.Count());

            var publicationTitlesQuery = filterQueries.ElementAt(4) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publicationTitlesQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSourceSearch, publicationTitlesQuery.FieldName);
            Assert.AreEqual(2, publicationTitlesQuery.FieldValues.Count());

            var dateRangeQuery = filterQueries.ElementAt(5) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20190901, dateRangeQuery.From);
            Assert.AreEqual(20200831, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test method for generate query for library report with customer segments
        /// Expectation: Result should match with expectation
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GenerateLibraryReportQueryWithCustomerSegmentsTest()
        {
            //Arrange
            var request = LibraryReportDataRequest;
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
            Assert.AreEqual(EventType.OpenLibraryBook.ToString(CultureInfo.InvariantCulture), eventIdQuery.FieldValue);

            var publisherQuery = filterQueries.ElementAt(4) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.FieldName);
            Assert.AreEqual(2, publisherQuery.FieldValues.Count());

            var publicationTitlesQuery = filterQueries.ElementAt(5) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publicationTitlesQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSourceSearch, publicationTitlesQuery.FieldName);
            Assert.AreEqual(2, publicationTitlesQuery.FieldValues.Count());

            var dateRangeQuery = filterQueries.ElementAt(6) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20190901, dateRangeQuery.From);
            Assert.AreEqual(20200831, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test method for generate query for library report with Api application
        /// Expectation: Result should match with expectation
        /// </summary>
        [TestMethod]
        public void GenerateLibraryReportQueryWithWebApiApplicationTest()
        {
            //Arrange
            var request = LibraryReportDataRequest;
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
            Assert.AreEqual(EventType.OpenLibraryBook.ToString(CultureInfo.InvariantCulture), eventIdQuery.FieldValue);

            var publisherQuery = filterQueries.ElementAt(3) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.FieldName);
            Assert.AreEqual(2, publisherQuery.FieldValues.Count());

            var publicationTitlesQuery = filterQueries.ElementAt(4) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publicationTitlesQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSourceSearch, publicationTitlesQuery.FieldName);
            Assert.AreEqual(2, publicationTitlesQuery.FieldValues.Count());

            var dateRangeQuery = filterQueries.ElementAt(5) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20190901, dateRangeQuery.From);
            Assert.AreEqual(20200831, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test method for generate query for library report without publication titles
        /// Expectation: Result should match with expectation
        /// </summary>
        [TestMethod]
        public void GenerateLibraryReportQueryWithoutPublicationTitlesTest()
        {
            //Arrange
            var request = LibraryReportDataRequest;
            request.PublicationTitles.Clear();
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
            Assert.AreEqual(EventType.OpenLibraryBook.ToString(CultureInfo.InvariantCulture), eventIdQuery.FieldValue);

            var publisherQuery = filterQueries.ElementAt(3) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.FieldName);
            Assert.AreEqual(2, publisherQuery.FieldValues.Count());

            var publicationTitlesQuery = filterQueries.ElementAt(4) as SolrHasValueQuery;
            Assert.IsNotNull(publicationTitlesQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSourceSearch, publicationTitlesQuery.Field);

            var dateRangeQuery = filterQueries.ElementAt(5) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20190901, dateRangeQuery.From);
            Assert.AreEqual(20200831, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test method for generate query for library report without publisher and publication titles
        /// Expectation: Result should match with expectation
        /// </summary>
        [TestMethod]
        public void GenerateLibraryReportQueryWithoutPublisherAndPublicationTitlesTest()
        {
            //Arrange
            var request = LibraryReportDataRequest;
            request.Publishers.Clear();
            request.PublicationTitles.Clear();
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
            Assert.AreEqual(EventType.OpenLibraryBook.ToString(CultureInfo.InvariantCulture), eventIdQuery.FieldValue);

            var publisherQuery = filterQueries.ElementAt(3) as SolrHasValueQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.Field);

            var publicationTitlesQuery = filterQueries.ElementAt(4) as SolrHasValueQuery;
            Assert.IsNotNull(publicationTitlesQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSourceSearch, publicationTitlesQuery.Field);

            var dateRangeQuery = filterQueries.ElementAt(5) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20190901, dateRangeQuery.From);
            Assert.AreEqual(20200831, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test method for generate query for library report with customer segment unit
        /// Expectation: Result should match with expectation
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GenerateLibraryReportQueryWithCustomerSegmentUnitTest()
        {
            //Arrange
            var request = LibraryReportDataRequest;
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
            Assert.AreEqual(EventType.OpenLibraryBook.ToString(CultureInfo.InvariantCulture), eventIdQuery.FieldValue);

            var publisherQuery = filterQueries.ElementAt(4) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.FieldName);
            Assert.AreEqual(2, publisherQuery.FieldValues.Count());

            var publicationTitlesQuery = filterQueries.ElementAt(5) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publicationTitlesQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSourceSearch, publicationTitlesQuery.FieldName);
            Assert.AreEqual(2, publicationTitlesQuery.FieldValues.Count());

            var dateRangeQuery = filterQueries.ElementAt(6) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20190901, dateRangeQuery.From);
            Assert.AreEqual(20200831, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test method for generate for shop purchases query
        /// Expectation: Result should not be null and should return query
        /// </summary>
        [TestMethod]
        public void GenerateForShopPurchasesTest()
        {
            //Arrange
            const string expectedEventIdQuery = "EventID:(\"264\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.GenerateForShopPurchases(LibraryShopPurchasesReportDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.AreEqual(0, actual.Start);
            Assert.AreEqual(0, actual.Rows);
            Assert.IsNotNull(actual.FilterQueries);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var eventIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            Assert.AreEqual(expectedEventIdQuery, eventIdQuery);
        }

        /// <summary>
        /// Scenario: Test method for generate query for shop purchases without company
        /// Expectation: Result should not be null and should return query
        /// </summary>
        [TestMethod]
        public void GenerateForShopPurchasesWithoutCompanyTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.GenerateForShopPurchases(LibraryShopPurchasesReportDataRequestWithoutCompanySelection);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.AreEqual(0, actual.Start, "Start not match");
            Assert.AreEqual(0, actual.Rows, "Rows not match");
            Assert.IsNotNull(actual.FilterQueries);
        }

        /// <summary>
        /// Scenario: Test method for generate query for shop purchases with null request
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void QueryGenerateForShopPurchasesTestWithNullRequest()
        {
            //Act
            var actual = _target.GenerateForShopPurchases(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for generate query for shop purchases library report
        /// Expectation: Result should match with expectation
        /// </summary>
        [TestMethod]
        public void GenerateShopPurchasesLibraryReportQueryTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.GenerateForShopPurchases(LibraryShopPurchasesReportDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            var mainQuery = actual.Query as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(mainQuery);

            var filterQueries = actual.FilterQueries;
            Assert.IsNotNull(filterQueries);
            Assert.AreEqual(5, filterQueries.Count);

            var eventIdQuery = filterQueries.ElementAt(0) as SolrFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(EventType.LibraryBookPurchase.ToString(CultureInfo.InvariantCulture), eventIdQuery.FieldValue);

            var bookPurchasedFromQuery = filterQueries.ElementAt(1) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(bookPurchasedFromQuery);
            Assert.AreEqual(AppUsageIndex.BookPurchasedFrom, bookPurchasedFromQuery.FieldName);
            Assert.AreEqual(2, bookPurchasedFromQuery.FieldValues.Count());

            var publisherQuery = filterQueries.ElementAt(2) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.FieldName);
            Assert.AreEqual(2, publisherQuery.FieldValues.Count());

            var publicationTitlesQuery = filterQueries.ElementAt(3) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publicationTitlesQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSourceSearch, publicationTitlesQuery.FieldName);
            Assert.AreEqual(2, publicationTitlesQuery.FieldValues.Count());

            var dateRangeQuery = filterQueries.ElementAt(4) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20190901, dateRangeQuery.From);
            Assert.AreEqual(20200831, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test method for generate query for shop purchases library report with customer segments
        /// Expectation: Result should match with expectation
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GenerateShopPurchasesLibraryReportQueryWithCustomerSegmentsTest()
        {
            //Arrange
            var request = LibraryShopPurchasesReportDataRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.AddRange(new List<long> { 4, 5 });
            _mockReportUnitOfWork.Setup(x => x.CustomerSegmentRepository.GetCustomerSegmentNames(It.IsAny<List<long>>())).Returns(new List<string> { "Law Large", "Law Mid" });
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.GenerateForShopPurchases(request);

            //Assert
            Assert.IsNotNull(actual);
            var mainQuery = actual.Query as SolrQuery;
            Assert.IsNotNull(mainQuery);

            var filterQueries = actual.FilterQueries;
            Assert.IsNotNull(filterQueries);
            Assert.AreEqual(6, filterQueries.Count);

            var eventIdQuery = filterQueries.ElementAt(0) as SolrFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(EventType.LibraryBookPurchase.ToString(CultureInfo.InvariantCulture), eventIdQuery.FieldValue);

            var bookPurchasedFromQuery = filterQueries.ElementAt(1) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(bookPurchasedFromQuery);
            Assert.AreEqual(AppUsageIndex.BookPurchasedFrom, bookPurchasedFromQuery.FieldName);
            Assert.AreEqual(2, bookPurchasedFromQuery.FieldValues.Count());

            var customerSegmentsQuery = filterQueries.ElementAt(2) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(customerSegmentsQuery);
            Assert.AreEqual(AppUsageIndex.CustomerSegment, customerSegmentsQuery.FieldName);
            Assert.AreEqual(2, customerSegmentsQuery.FieldValues.Count());

            var publisherQuery = filterQueries.ElementAt(3) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.FieldName);
            Assert.AreEqual(2, publisherQuery.FieldValues.Count());

            var publicationTitlesQuery = filterQueries.ElementAt(4) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publicationTitlesQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSourceSearch, publicationTitlesQuery.FieldName);
            Assert.AreEqual(2, publicationTitlesQuery.FieldValues.Count());

            var dateRangeQuery = filterQueries.ElementAt(5) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20190901, dateRangeQuery.From);
            Assert.AreEqual(20200831, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test method for generate query for shop purchases library report without publication titles
        /// Expectation: Result should match with expectation
        /// </summary>
        [TestMethod]
        public void GenerateShopPurchasesLibraryReportQueryWithoutPublicationTitlesTest()
        {
            //Arrange
            var request = LibraryShopPurchasesReportDataRequest;
            request.PublicationTitles.Clear();
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.GenerateForShopPurchases(request);

            //Assert
            Assert.IsNotNull(actual);
            var mainQuery = actual.Query as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(mainQuery);

            var filterQueries = actual.FilterQueries;
            Assert.IsNotNull(filterQueries);
            Assert.AreEqual(5, filterQueries.Count);

            var eventIdQuery = filterQueries.ElementAt(0) as SolrFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(EventType.LibraryBookPurchase.ToString(CultureInfo.InvariantCulture), eventIdQuery.FieldValue);

            var bookPurchasedFromQuery = filterQueries.ElementAt(1) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(bookPurchasedFromQuery);
            Assert.AreEqual(AppUsageIndex.BookPurchasedFrom, bookPurchasedFromQuery.FieldName);
            Assert.AreEqual(2, bookPurchasedFromQuery.FieldValues.Count());

            var publisherQuery = filterQueries.ElementAt(2) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.FieldName);
            Assert.AreEqual(2, publisherQuery.FieldValues.Count());

            var publicationTitlesQuery = filterQueries.ElementAt(3) as SolrHasValueQuery;
            Assert.IsNotNull(publicationTitlesQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSourceSearch, publicationTitlesQuery.Field);

            var dateRangeQuery = filterQueries.ElementAt(4) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20190901, dateRangeQuery.From);
            Assert.AreEqual(20200831, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test method for generate query for shop purchases library report without publisher and publication titles
        /// Expectation: Result should match with expectation
        /// </summary>
        [TestMethod]
        public void GenerateShopPurchasesLibraryReportQueryWithoutPublisherAndPublicationTitlesTest()
        {
            //Arrange
            var request = LibraryShopPurchasesReportDataRequest;
            request.Publishers.Clear();
            request.PublicationTitles.Clear();
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.GenerateForShopPurchases(request);

            //Assert
            Assert.IsNotNull(actual);
            var mainQuery = actual.Query as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(mainQuery);

            var filterQueries = actual.FilterQueries;
            Assert.IsNotNull(filterQueries);
            Assert.AreEqual(5, filterQueries.Count);

            var eventIdQuery = filterQueries.ElementAt(0) as SolrFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(EventType.LibraryBookPurchase.ToString(CultureInfo.InvariantCulture), eventIdQuery.FieldValue);

            var bookPurchasedFromQuery = filterQueries.ElementAt(1) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(bookPurchasedFromQuery);
            Assert.AreEqual(AppUsageIndex.BookPurchasedFrom, bookPurchasedFromQuery.FieldName);
            Assert.AreEqual(2, bookPurchasedFromQuery.FieldValues.Count());

            var publisherQuery = filterQueries.ElementAt(2) as SolrHasValueQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.Field);

            var publicationTitlesQuery = filterQueries.ElementAt(3) as SolrHasValueQuery;
            Assert.IsNotNull(publicationTitlesQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSourceSearch, publicationTitlesQuery.Field);

            var dateRangeQuery = filterQueries.ElementAt(4) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20190901, dateRangeQuery.From);
            Assert.AreEqual(20200831, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test method for generate query for shop purchases library report with customer segment unit
        /// Expectation: Result should match with expectation
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GenerateForShopPurchasesLibraryReportQueryWithCustomerSegmentUnitTest()
        {
            //Arrange
            var request = LibraryShopPurchasesReportDataRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentUnitIds.AddRange(new List<long> { 1, 2 });
            _mockReportUnitOfWork.Setup(x => x.CustomerSegmentUnitRepository.GetCustomerSegmentUnitNames(It.IsAny<List<long>>())).Returns(new List<string> { "Large", "Tax" });
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.GenerateForShopPurchases(request);

            //Assert
            Assert.IsNotNull(actual);
            var mainQuery = actual.Query as SolrQuery;
            Assert.IsNotNull(mainQuery);

            var filterQueries = actual.FilterQueries;
            Assert.IsNotNull(filterQueries);
            Assert.AreEqual(6, filterQueries.Count);

            var eventIdQuery = filterQueries.ElementAt(0) as SolrFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(EventType.LibraryBookPurchase.ToString(CultureInfo.InvariantCulture), eventIdQuery.FieldValue);

            var bookPurchasedFromQuery = filterQueries.ElementAt(1) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(bookPurchasedFromQuery);
            Assert.AreEqual(AppUsageIndex.BookPurchasedFrom, bookPurchasedFromQuery.FieldName);
            Assert.AreEqual(2, bookPurchasedFromQuery.FieldValues.Count());

            var customerSegmentUnitsQuery = filterQueries.ElementAt(2) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(customerSegmentUnitsQuery);
            Assert.AreEqual(AppUsageIndex.CustomerSegmentUnit, customerSegmentUnitsQuery.FieldName);
            Assert.AreEqual(2, customerSegmentUnitsQuery.FieldValues.Count());

            var publisherQuery = filterQueries.ElementAt(3) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.FieldName);
            Assert.AreEqual(2, publisherQuery.FieldValues.Count());

            var publicationTitlesQuery = filterQueries.ElementAt(4) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publicationTitlesQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSourceSearch, publicationTitlesQuery.FieldName);
            Assert.AreEqual(2, publicationTitlesQuery.FieldValues.Count());

            var dateRangeQuery = filterQueries.ElementAt(5) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20190901, dateRangeQuery.From);
            Assert.AreEqual(20200831, dateRangeQuery.To);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the library report data request.
        /// </summary>
        /// <value>
        /// The library report data request.
        /// </value>
        private static Model.BusinessModel.Reports.Library.LibraryReportRequest LibraryReportDataRequest
        {
            get
            {
                const string startDate = "09/01/2019";
                const string endDate = "08/31/2020";
                var request = new Model.BusinessModel.Reports.Library.LibraryReportRequest
                {
                    ApplicationId = ApplicationId.Web,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = 0
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2 });
                request.Publishers.AddRange(new List<string> { "Kluwer", "Diversen" });
                request.PublicationTitles.AddRange(new List<string> { "DJ", "NJ" });
                return request;
            }
        }

        /// <summary>
        /// Gets the library report request without company.
        /// </summary>
        /// <value>
        /// The library report request without company.
        /// </value>
        public static Model.BusinessModel.Reports.Library.LibraryReportRequest LibraryReportRequestWithoutCompany
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new Model.BusinessModel.Reports.Library.LibraryReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    SubSiteId = null
                };
            }
        }

        /// <summary>
        /// Gets the order types.
        /// </summary>
        /// <value>
        /// The order types.
        /// </value>
        private static ICollection<string> OrderTypes => new List<string> { "SHOPPING_PAGE", "DIGIBIEB_ACCESS_RIGHT_PAGE_ANNUAL_PACKAGE", "DIGIBIEB_ACCESS_RIGHT_PAGE", "DIGIBIEB_OVERVIEW_PAGE", "SHOPPING_PAGE_CREDIT", "DIGIBIEB_ACCESS_RIGHT_PAGE_All_IN" };

        /// <summary>
        /// Gets the library shop purchases report data request without company selection.
        /// </summary>
        /// <value>
        /// The library shop purchases report data request without company selection.
        /// </value>
        private static Model.BusinessModel.Reports.Library.LibraryReportRequest LibraryShopPurchasesReportDataRequestWithoutCompanySelection
        {
            get
            {
                const string startDate = "09/01/2019";
                const string endDate = "08/31/2020";
                var request = new Model.BusinessModel.Reports.Library.LibraryReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                };
                request.OrderTypes.AddRange(new List<string> { OrderTypes.First(), OrderTypes.Last() });
                request.Publishers.AddRange(new List<string> { "Kluwer", "Diversen" });
                request.PublicationTitles.AddRange(new List<string> { "DJ", "NJ" });
                return request;
            }
        }

        /// <summary>
        /// Gets the library shop purchases report data request.
        /// </summary>
        /// <value>
        /// The library shop purchases report data request.
        /// </value>
        private static Model.BusinessModel.Reports.Library.LibraryReportRequest LibraryShopPurchasesReportDataRequest
        {
            get
            {
                const string startDate = "09/01/2019";
                const string endDate = "08/31/2020";
                var request = new Model.BusinessModel.Reports.Library.LibraryReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2 });
                request.OrderTypes.AddRange(new List<string> { OrderTypes.First(), OrderTypes.Last() });
                request.Publishers.AddRange(new List<string> { "Kluwer", "Diversen" });
                request.PublicationTitles.AddRange(new List<string> { "DJ", "NJ" });
                return request;
            }
        }

        #endregion
    }
}
