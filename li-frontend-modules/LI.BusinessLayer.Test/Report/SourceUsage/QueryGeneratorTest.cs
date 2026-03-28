using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Report.SourceUsage;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient.Query;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ApplicationId = LI.Core.Common.Constants.ApplicationId;
using SolrFieldQuery = LI.SolrClient.Query.SolrFieldQuery;

namespace LI.BusinessLayer.Test.Report.SourceUsage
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
        /// The mock source provider
        /// </summary>
        private Mock<ISourceProvider> _mockSourceProvider;

        /// <summary>
        /// The report unit of work
        /// </summary>
        private IReportUnitOfWork _reportUnitOfWork;

        /// <summary>
        /// The mock customer segment repository
        /// </summary>
        private Mock<ICustomerSegmentRepository> _mockCustomerSegmentRepository;

        /// <summary>
        /// The mock customer segment unit repository
        /// </summary>
        private Mock<ICustomerSegmentUnitRepository> _mockCustomerSegmentUnitRepository;

        /// <summary>
        /// The mock access code repository
        /// </summary>
        private Mock<IAccessCodeRepository> _mockAccessCodeRepository;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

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
            _mockSourceProvider=new Mock<ISourceProvider>();
            _mockCustomerSegmentRepository = new Mock<ICustomerSegmentRepository>();
            _mockCustomerSegmentUnitRepository = new Mock<ICustomerSegmentUnitRepository>();
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _reportUnitOfWork = new ReportUnitOfWork(_mockCustomerSegmentRepository.Object, _mockCustomerSegmentUnitRepository.Object, _mockAccessCodeRepository.Object, _mockAppUserRoleRepository.Object);
            _target = new QueryGenerator("LI", _mockSubSiteInformation.Object, _mockSourceProvider.Object, _reportUnitOfWork)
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
            var actual = _target.Generate(ReportTestData.SourceUsageReportRequest);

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
            var actual = _target.Generate(ReportTestData.SourceUsageReportRequestWithoutCompany);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.AreEqual(0, actual.Start, "Start not match");
            Assert.AreEqual(0, actual.Rows, "Rows not match");
            Assert.IsNotNull(actual.FilterQueries);
        }

        /// <summary>
        /// Scenario: Test method to get filter query for all publisher and all publicationtitles
        /// Expectation: Result should not be null. Return query should be added with all publisher and all publicationtitles 
        /// </summary>
        [TestMethod]
        public void GetFilterQueryForAllPublisherAndAllPublicationTitlesTest()
        {
            //Arrange
            const string expectedPublisherQuery = "Publisher_Search:[* TO *]";
            const string expectedPublicationTitleQuery = "DocumentSource_Search:[* TO *]";

            //Act
            var po = new PrivateType(typeof(QueryGenerator));
            var actual = (List<ISolrQuery>)po.InvokeStatic("GetFilterQueryForPublisherAndPublicationTitles", new object[] { "0", "0" }, CultureInfo.InvariantCulture);
            var actualPublisherQuery = QuerySerializer.Serialize(actual[0]);
            var actualPublicationTitleQuery = QuerySerializer.Serialize(actual[1]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedPublisherQuery, actualPublisherQuery, "Publisher query are not equal");
            Assert.AreEqual(expectedPublicationTitleQuery, actualPublicationTitleQuery, "Publication title query are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get filter query for publisher and all publicationtitles
        /// Expectation: Result should not be null. Return query should be added with specific publisher and all publication titles 
        /// </summary>
        [TestMethod]
        public void GetFilterQueryForPublisherAndAllPublicationTitlesTest()
        {
            //Arrange
            const string expectedPublisherQuery = "Publisher_Search:(\"Kluwer\")";
            const string expectedPublicationTitleQuery = "DocumentSource_Search:[* TO *]";

            //Act
            var po = new PrivateType(typeof(QueryGenerator));
            var actual = (List<ISolrQuery>)po.InvokeStatic("GetFilterQueryForPublisherAndPublicationTitles", new object[] { "Kluwer", "0" }, CultureInfo.InvariantCulture);
            var actualPublisherQuery = QuerySerializer.Serialize(actual[0]);
            var actualPublicationTitleQuery = QuerySerializer.Serialize(actual[1]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedPublisherQuery, actualPublisherQuery, "Publisher query are not equal");
            Assert.AreEqual(expectedPublicationTitleQuery, actualPublicationTitleQuery, "Publication title query are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get filter query for all publisher and particular publicationtitles
        /// Expectation: Result should not be null. Return query should be added with all publisher and particular publicationtitles
        /// </summary>
        [TestMethod]
        public void GetFilterQueryForAllPublisherAndPublicationTitlesTest()
        {
            //Arrange
            const string expectedPublisherQuery = "Publisher_Search:[* TO *]";
            const string expectedPublicationTitleQuery = "DocumentSource_Search:(\"AB\")";

            //Act
            var po = new PrivateType(typeof(QueryGenerator));
            var actual = (List<ISolrQuery>)po.InvokeStatic("GetFilterQueryForPublisherAndPublicationTitles", new object[] { "0", "AB" }, CultureInfo.InvariantCulture);
            var actualPublisherQuery = QuerySerializer.Serialize(actual[0]);
            var actualPublicationTitleQuery = QuerySerializer.Serialize(actual[1]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedPublisherQuery, actualPublisherQuery, "Publisher query are not equal");
            Assert.AreEqual(expectedPublicationTitleQuery, actualPublicationTitleQuery, "Publication title query are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get filter query for particular publisher and particular publicationtitles
        /// Expectation: Result should not be null and function query should be added with particular publisher and particular publicationtitles
        /// </summary>
        [TestMethod]
        public void GetFilterQueryForPublisherAndPublicationTitlesTest()
        {
            //Arrange
            const string expectedPublisherQuery = "Publisher_Search:(\"Kluwer\")";
            const string expectedPublicationTitleQuery = "DocumentSource_Search:(\"AB\")";

            //Act
            var po = new PrivateType(typeof(QueryGenerator));
            var actual = (List<ISolrQuery>)po.InvokeStatic("GetFilterQueryForPublisherAndPublicationTitles", new object[] { "Kluwer", "AB" }, CultureInfo.InvariantCulture);
            var actualPublisherQuery = QuerySerializer.Serialize(actual[0]);
            var actualPublicationTitleQuery = QuerySerializer.Serialize(actual[1]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedPublisherQuery, actualPublisherQuery, "Publisher query are not equal");
            Assert.AreEqual(expectedPublicationTitleQuery, actualPublicationTitleQuery, "Publication title query are not equal");
        }

        /// <summary>
        /// Scenario: Test method for generate query with null request
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void QueryGenerateTestWithNullRequest()
        {
            //Act
            var actual = _target.Generate((SourceUsageReportRequest)null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to generate query when request origin from Web or Api with application identifier as null.
        /// Expectation: Result should not be null and event-id filter has all relative events.
        /// </summary>
        [TestMethod]
        public void QueryGenerateWithApplicationIdIsNullTest()
        {
            var request = new SourceUsageReportRequest {ApplicationId = null};
            const string expectedEventIdFilter = "EventID:(\"27\" OR \"23\" OR \"217\" OR \"152\")";
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedDocumentSourceFilter = "NOT DocumentSource:(\"Image\" OR \"Image VBGOW\" OR \"Praktizijns_Image\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            // Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            Assert.AreEqual(4, actual.FilterQueries.Count);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery, "Site identifier is not match.");
            var actualDocumentSourceFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(1));
            Assert.AreEqual(expectedDocumentSourceFilter, actualDocumentSourceFilter, "DocumentSourceFilter image is not equal");
            var actualEventIdFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(2));
            Assert.AreEqual(expectedEventIdFilter, actualEventIdFilter, "Event ids in query are not equal");
        }

        /// <summary>
        /// Scenario: Test method to generate query when request origin from Web or Api with application identifier is zero.
        /// Expectation: Result should not be null and event-id filter has all relative events
        /// </summary>
        [TestMethod]
        public void QueryGenerateWithApplicationIdIsZeroTest()
        {
            var request = new SourceUsageReportRequest { ApplicationId = 0 };
            const string expectedEventIdFilter = "EventID:(\"27\" OR \"23\" OR \"217\" OR \"152\")";
            const string expectedDocumentSourceFilter = "NOT DocumentSource:(\"Image\" OR \"Image VBGOW\" OR \"Praktizijns_Image\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            // Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.FilterQueries.Count);
            var actualDocumentSourceFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(1));
            Assert.AreEqual(expectedDocumentSourceFilter, actualDocumentSourceFilter, "DocumentSourceFilter image is not equal");
            var actualEventIdFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(2));
            Assert.AreEqual(expectedEventIdFilter, actualEventIdFilter, "Event ids in query are not equal");
        }

        /// <summary>
        /// Scenario: Test method to generate query when request origin from Web.
        /// Expectation: Result should not be null and Application and Event filter must match expectation.
        /// </summary>
        [TestMethod]
        public void QueryGenerateWithWebApplicationTest()
        {
            //Arrange
            var request = new SourceUsageReportRequest { ApplicationId = ApplicationId.Web };
            const string expectedAppIdFilter = "AppID:(\"1\")";
            const string expectedEventIdFilter = "EventID:(\"27\" OR \"23\" OR \"152\")";
            const string expectedSiteIdFilter = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedDocumentSourceFilter = "NOT DocumentSource:(\"Image\" OR \"Image VBGOW\" OR \"Praktizijns_Image\")";

            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            // Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.FilterQueries.Count);
            var actualSubSiteIdsFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(0));
            Assert.AreEqual(expectedSiteIdFilter, actualSubSiteIdsFilter, "Sub site ids in query are not equal");
            var actualAppIdFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(1));
            Assert.AreEqual(expectedAppIdFilter, actualAppIdFilter, "Application ids in query are not equal");
            var actualDocumentSourceFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(2));
            Assert.AreEqual(expectedDocumentSourceFilter, actualDocumentSourceFilter, "DocumentSourceFilter image is not equal");
            var actualEventIdFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(3));
            Assert.AreEqual(expectedEventIdFilter, actualEventIdFilter, "Event ids in query are not equal");
        }

        /// <summary>
        /// Scenario: Test method to generate query when request origin from Api
        /// Expectation: Result should not be null and Application and Event filter must match expectation.
        /// </summary>
        [TestMethod]
        public void QueryGenerateWithApiApplicationTest()
        {
            //Arrange
            var request = new SourceUsageReportRequest { ApplicationId = ApplicationId.Api };
            const string expectedAppIdFilter = "AppID:(\"3\")";
            const string expectedEventIdFilter = "EventID:(\"217\")";
            const string expectedSiteIdFilter = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedDocumentSourceFilter = "NOT DocumentSource:(\"Image\" OR \"Image VBGOW\" OR \"Praktizijns_Image\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            // Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.FilterQueries.Count);
            var actualSubSiteIdsFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(0));
            Assert.AreEqual(expectedSiteIdFilter, actualSubSiteIdsFilter, "Sub site ids in query are not equal");
            var actualAppIdFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(1));
            Assert.AreEqual(expectedAppIdFilter, actualAppIdFilter, "Application ids in query are not equal");
            var actualDocumentSourceFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(2));
            Assert.AreEqual(expectedDocumentSourceFilter, actualDocumentSourceFilter, "DocumentSourceFilter image is not equal");
            var actualEventIdFilter = QuerySerializer.Serialize(actual.FilterQueries.ElementAt(3));
            Assert.AreEqual(expectedEventIdFilter, actualEventIdFilter, "Event ids in query are not equal");
        }

        /// <summary>
        /// Scenario: Test method for generate query for publisher user
        /// Expectation: Result should not be null and should return query
        /// </summary>
        [TestMethod]
        public void GeneratePublisherUserQueryTest()
        {
            //Arrange
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockSourceProvider.Setup(x => x.GetSources(It.IsAny<string>(), It.IsAny<int>())).Returns(ReportTestData.Sources);

            //Act
            var actual = _target.Generate(ReportTestData.SourceUsageReportForPublisherUserRequest);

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
        /// Scenario: Test method for generate query for source usage report
        /// Expectation: Result should match with expectation
        /// </summary>
        [TestMethod]
        public void GenerateSourceUsageReportQueryTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(SourceUsageReportDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            var mainQuery = actual.Query as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(mainQuery);
            Assert.AreEqual(AppUsageIndex.CompanyId, mainQuery.FieldName);
            Assert.AreEqual(2, mainQuery.FieldValues.Count());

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

            var excludeSourceQuery = filterQueries.ElementAt(2) as SolrNotQuery;
            Assert.IsNotNull(excludeSourceQuery);
            Assert.IsNotNull(excludeSourceQuery.Query);
            var actualExcludeSourceQueryData = excludeSourceQuery.Query as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(actualExcludeSourceQueryData);
            Assert.AreEqual(AppUsageIndex.DocumentSource, actualExcludeSourceQueryData.FieldName);
            Assert.AreEqual(3, actualExcludeSourceQueryData.FieldValues.Count());

            var publisherQuery = filterQueries.ElementAt(3) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.FieldName);
            Assert.AreEqual(2, publisherQuery.FieldValues.Count());

            var publicationTitlesQuery = filterQueries.ElementAt(4) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publicationTitlesQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSourceSearch, publicationTitlesQuery.FieldName);
            Assert.AreEqual(2, publicationTitlesQuery.FieldValues.Count());

            var eventIdQuery = filterQueries.ElementAt(5) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(2, eventIdQuery.FieldValues.Count());

            var dateRangeQuery = filterQueries.ElementAt(6) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20190901, dateRangeQuery.From);
            Assert.AreEqual(20200831, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test method for generate query for source usage report with customer segments
        /// Expectation: Result should match with expectation
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GenerateSourceUsageReportQueryWithCustomerSegmentsTest()
        {
            //Arrange
            var request = SourceUsageReportDataRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.AddRange(new List<long> {4,5});
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegmentNames(It.IsAny<List<long>>())).Returns(new List<string> { "Law Large", "Law Mid" });
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            var mainQuery = actual.Query as SolrQuery;
            Assert.IsNotNull(mainQuery);

            var filterQueries = actual.FilterQueries;
            Assert.IsNotNull(filterQueries);
            Assert.AreEqual(8, filterQueries.Count);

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

            var excludeSourceQuery = filterQueries.ElementAt(3) as SolrNotQuery;
            Assert.IsNotNull(excludeSourceQuery);
            Assert.IsNotNull(excludeSourceQuery.Query);
            var actualExcludeSourceQueryData = excludeSourceQuery.Query as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(actualExcludeSourceQueryData);
            Assert.AreEqual(AppUsageIndex.DocumentSource, actualExcludeSourceQueryData.FieldName);
            Assert.AreEqual(3, actualExcludeSourceQueryData.FieldValues.Count());

            var publisherQuery = filterQueries.ElementAt(4) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.FieldName);
            Assert.AreEqual(2, publisherQuery.FieldValues.Count());

            var publicationTitlesQuery = filterQueries.ElementAt(5) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publicationTitlesQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSourceSearch, publicationTitlesQuery.FieldName);
            Assert.AreEqual(2, publicationTitlesQuery.FieldValues.Count());

            var eventIdQuery = filterQueries.ElementAt(6) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(2, eventIdQuery.FieldValues.Count());

            var dateRangeQuery = filterQueries.ElementAt(7) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20190901, dateRangeQuery.From);
            Assert.AreEqual(20200831, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test method for generate query for source usage report with Api application
        /// Expectation: Result should match with expectation
        /// </summary>
        [TestMethod]
        public void GenerateSourceUsageReportQueryWithWebApiApplicationTest()
        {
            //Arrange
            var request = SourceUsageReportDataRequest;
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
            Assert.AreEqual(7, filterQueries.Count);

            var siteIdQuery = filterQueries.ElementAt(0) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(siteIdQuery);
            Assert.AreEqual(AppUsageIndex.SiteId, siteIdQuery.FieldName);
            Assert.AreEqual(3, siteIdQuery.FieldValues.Count());

            var applicationIdQuery = filterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(applicationIdQuery);
            Assert.AreEqual(AppUsageIndex.AppId, applicationIdQuery.FieldName);
            Assert.AreEqual(ApplicationId.Api.ToString(CultureInfo.InvariantCulture), applicationIdQuery.FieldValue);

            var excludeSourceQuery = filterQueries.ElementAt(2) as SolrNotQuery;
            Assert.IsNotNull(excludeSourceQuery);
            Assert.IsNotNull(excludeSourceQuery.Query);
            var actualExcludeSourceQueryData = excludeSourceQuery.Query as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(actualExcludeSourceQueryData);
            Assert.AreEqual(AppUsageIndex.DocumentSource, actualExcludeSourceQueryData.FieldName);
            Assert.AreEqual(3, actualExcludeSourceQueryData.FieldValues.Count());

            var publisherQuery = filterQueries.ElementAt(3) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.FieldName);
            Assert.AreEqual(2, publisherQuery.FieldValues.Count());

            var publicationTitlesQuery = filterQueries.ElementAt(4) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publicationTitlesQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSourceSearch, publicationTitlesQuery.FieldName);
            Assert.AreEqual(2, publicationTitlesQuery.FieldValues.Count());

            var eventIdQuery = filterQueries.ElementAt(5) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(1, eventIdQuery.FieldValues.Count());

            var dateRangeQuery = filterQueries.ElementAt(6) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20190901, dateRangeQuery.From);
            Assert.AreEqual(20200831, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test method for generate query for source usage report without publication titles
        /// Expectation: Result should match with expectation
        /// </summary>
        [TestMethod]
        public void GenerateSourceUsageReportQueryWithoutPublicationTitlesTest()
        {
            //Arrange
            var request = SourceUsageReportDataRequest;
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
            Assert.AreEqual(7, filterQueries.Count);

            var siteIdQuery = filterQueries.ElementAt(0) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(siteIdQuery);
            Assert.AreEqual(AppUsageIndex.SiteId, siteIdQuery.FieldName);
            Assert.AreEqual(3, siteIdQuery.FieldValues.Count());

            var applicationIdQuery = filterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(applicationIdQuery);
            Assert.AreEqual(AppUsageIndex.AppId, applicationIdQuery.FieldName);
            Assert.AreEqual(ApplicationId.Web.ToString(CultureInfo.InvariantCulture), applicationIdQuery.FieldValue);

            var excludeSourceQuery = filterQueries.ElementAt(2) as SolrNotQuery;
            Assert.IsNotNull(excludeSourceQuery);
            Assert.IsNotNull(excludeSourceQuery.Query);
            var actualExcludeSourceQueryData = excludeSourceQuery.Query as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(actualExcludeSourceQueryData);
            Assert.AreEqual(AppUsageIndex.DocumentSource, actualExcludeSourceQueryData.FieldName);
            Assert.AreEqual(3, actualExcludeSourceQueryData.FieldValues.Count());

            var publisherQuery = filterQueries.ElementAt(3) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.FieldName);
            Assert.AreEqual(2, publisherQuery.FieldValues.Count());

            var publicationTitlesQuery = filterQueries.ElementAt(4) as SolrHasValueQuery;
            Assert.IsNotNull(publicationTitlesQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSourceSearch, publicationTitlesQuery.Field);

            var eventIdQuery = filterQueries.ElementAt(5) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(2, eventIdQuery.FieldValues.Count());

            var dateRangeQuery = filterQueries.ElementAt(6) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20190901, dateRangeQuery.From);
            Assert.AreEqual(20200831, dateRangeQuery.To);
        }
        
        /// <summary>
        /// Scenario: Test method for generate query for source usage report without publisher and publication titles
        /// Expectation: Result should match with expectation
        /// </summary>
        [TestMethod]
        public void GenerateSourceUsageReportQueryWithoutPublisherAndPublicationTitlesTest()
        {
            //Arrange
            var request = SourceUsageReportDataRequest;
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
            Assert.AreEqual(7, filterQueries.Count);

            var siteIdQuery = filterQueries.ElementAt(0) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(siteIdQuery);
            Assert.AreEqual(AppUsageIndex.SiteId, siteIdQuery.FieldName);
            Assert.AreEqual(3, siteIdQuery.FieldValues.Count());

            var applicationIdQuery = filterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(applicationIdQuery);
            Assert.AreEqual(AppUsageIndex.AppId, applicationIdQuery.FieldName);
            Assert.AreEqual(ApplicationId.Web.ToString(CultureInfo.InvariantCulture), applicationIdQuery.FieldValue);

            var excludeSourceQuery = filterQueries.ElementAt(2) as SolrNotQuery;
            Assert.IsNotNull(excludeSourceQuery);
            Assert.IsNotNull(excludeSourceQuery.Query);
            var actualExcludeSourceQueryData = excludeSourceQuery.Query as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(actualExcludeSourceQueryData);
            Assert.AreEqual(AppUsageIndex.DocumentSource, actualExcludeSourceQueryData.FieldName);
            Assert.AreEqual(3, actualExcludeSourceQueryData.FieldValues.Count());

            var publisherQuery = filterQueries.ElementAt(3) as SolrHasValueQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.Field);

            var publicationTitlesQuery = filterQueries.ElementAt(4) as SolrHasValueQuery;
            Assert.IsNotNull(publicationTitlesQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSourceSearch, publicationTitlesQuery.Field);

            var eventIdQuery = filterQueries.ElementAt(5) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(2, eventIdQuery.FieldValues.Count());

            var dateRangeQuery = filterQueries.ElementAt(6) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20190901, dateRangeQuery.From);
            Assert.AreEqual(20200831, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test method for generate query for source usage report with customer segment unit
        /// Expectation: Result should match with expectation
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GenerateSourceUsageReportQueryWithCustomerSegmentUnitTest()
        {
            //Arrange
            var request = SourceUsageReportDataRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentUnitIds.AddRange(new List<long> { 1, 2 });
            _mockCustomerSegmentUnitRepository.Setup(x => x.GetCustomerSegmentUnitNames(It.IsAny<List<long>>())).Returns(new List<string> { "Large", "Tax" });
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            var mainQuery = actual.Query as SolrQuery;
            Assert.IsNotNull(mainQuery);

            var filterQueries = actual.FilterQueries;
            Assert.IsNotNull(filterQueries);
            Assert.AreEqual(8, filterQueries.Count);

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

            var excludeSourceQuery = filterQueries.ElementAt(3) as SolrNotQuery;
            Assert.IsNotNull(excludeSourceQuery);
            Assert.IsNotNull(excludeSourceQuery.Query);
            var actualExcludeSourceQueryData = excludeSourceQuery.Query as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(actualExcludeSourceQueryData);
            Assert.AreEqual(AppUsageIndex.DocumentSource, actualExcludeSourceQueryData.FieldName);
            Assert.AreEqual(3, actualExcludeSourceQueryData.FieldValues.Count());

            var publisherQuery = filterQueries.ElementAt(4) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.FieldName);
            Assert.AreEqual(2, publisherQuery.FieldValues.Count());

            var publicationTitlesQuery = filterQueries.ElementAt(5) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publicationTitlesQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSourceSearch, publicationTitlesQuery.FieldName);
            Assert.AreEqual(2, publicationTitlesQuery.FieldValues.Count());

            var eventIdQuery = filterQueries.ElementAt(6) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(2, eventIdQuery.FieldValues.Count());

            var dateRangeQuery = filterQueries.ElementAt(7) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20190901, dateRangeQuery.From);
            Assert.AreEqual(20200831, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test method for generate query with Source type.
        /// Expectation: Result should not be null and should return query
        /// </summary>
        [TestMethod]
        public void GenerateSourceTypeQueryTest()
        {
            //Arrange
            var request = ReportTestData.SourceUsageReportWithSourceTypeRequest;
            request.IsPublisher = false;
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockSourceProvider.Setup(x => x.GetSources(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(ReportTestData.Sources);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.AreEqual(0, actual.Start);
            Assert.AreEqual(0, actual.Rows);
            Assert.IsNotNull(actual.FilterQueries);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            _mockAccessCodeRepository.Verify(x => x.GetFreeAccessCodes(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for generate query Source type using Publisher admin.
        /// Expectation: Result should not be null and should return query
        /// </summary>
        [TestMethod]
        public void GenerateSourceTypeWithPublisherAdminQueryTest()
        {
            //Arrange
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockSourceProvider.Setup(x => x.GetSources(It.IsAny<string>(), It.IsAny<int>())).Returns(ReportTestData.Sources);
            _mockSourceProvider.Setup(x => x.GetSources(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(ReportTestData.Sources);

            //Act
            var actual = _target.Generate(ReportTestData.SourceUsageReportWithSourceTypeRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.AreEqual(0, actual.Start);
            Assert.AreEqual(0, actual.Rows);
            Assert.IsNotNull(actual.FilterQueries);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            _mockAccessCodeRepository.Verify(x => x.GetFreeAccessCodes(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for generate query for source usage report with customer segments
        /// Expectation: Result should match with expectation
        /// </summary>
        [TestMethod]
        public void GenerateSourceUsageReportQueryWithEmailDomainsTest()
        {
            //Arrange
            var request = SourceUsageReportDataRequest;
            request.EmailDomains.AddRange(new List<string> { "@li.com", "@a.c", "@gmailx.com" });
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
            Assert.AreEqual(8, filterQueries.Count);

            var siteIdQuery = filterQueries.ElementAt(0) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(siteIdQuery);
            Assert.AreEqual(AppUsageIndex.SiteId, siteIdQuery.FieldName);
            Assert.AreEqual(3, siteIdQuery.FieldValues.Count());

            var applicationIdQuery = filterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(applicationIdQuery);
            Assert.AreEqual(AppUsageIndex.AppId, applicationIdQuery.FieldName);
            Assert.AreEqual(ApplicationId.Web.ToString(CultureInfo.InvariantCulture), applicationIdQuery.FieldValue);

            var emailDomainQuery = filterQueries.ElementAt(2) as SolrMultipleCriteriaQuery;
            Assert.IsNotNull(emailDomainQuery);
            Assert.AreEqual("OR", emailDomainQuery.Operator);
            Assert.AreEqual(3, emailDomainQuery.Queries.Count());

            var excludeSourceQuery = filterQueries.ElementAt(3) as SolrNotQuery;
            Assert.IsNotNull(excludeSourceQuery);
            Assert.IsNotNull(excludeSourceQuery.Query);
            var actualExcludeSourceQueryData = excludeSourceQuery.Query as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(actualExcludeSourceQueryData);
            Assert.AreEqual(AppUsageIndex.DocumentSource, actualExcludeSourceQueryData.FieldName);
            Assert.AreEqual(3, actualExcludeSourceQueryData.FieldValues.Count());

            var publisherQuery = filterQueries.ElementAt(4) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publisherQuery);
            Assert.AreEqual(AppUsageIndex.PublisherSearch, publisherQuery.FieldName);
            Assert.AreEqual(2, publisherQuery.FieldValues.Count());

            var publicationTitlesQuery = filterQueries.ElementAt(5) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publicationTitlesQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSourceSearch, publicationTitlesQuery.FieldName);
            Assert.AreEqual(2, publicationTitlesQuery.FieldValues.Count());

            var eventIdQuery = filterQueries.ElementAt(6) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(eventIdQuery);
            Assert.AreEqual(AppUsageIndex.EventId, eventIdQuery.FieldName);
            Assert.AreEqual(2, eventIdQuery.FieldValues.Count());

            var dateRangeQuery = filterQueries.ElementAt(7) as SolrRangeQuery<int>;
            Assert.IsNotNull(dateRangeQuery);
            Assert.AreEqual(AppUsageIndex.ShortTimestamp, dateRangeQuery.FieldName);
            Assert.AreEqual(20190901, dateRangeQuery.From);
            Assert.AreEqual(20200831, dateRangeQuery.To);
        }

        /// <summary>
        /// Scenario: Test method for generate query with public sources.
        /// Expectation: Result should not be null and should return query
        /// </summary>
        [TestMethod]
        public void GeneratePublicSourceQueryTest()
        {
            //Arrange
            var request = ReportTestData.SourceUsageReportWithSourceTypeRequest;
            request.IsPublisher = false;
            request.PublicationTitle = PublicationTitleFilter.Public;
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockAccessCodeRepository.Setup(x => x.GetFreeAccessCodes()).Returns(ReportTestData.PublicAccessCodes);
            _mockSourceProvider.Setup(x => x.GetSources(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(ReportTestData.PublicSources);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.AreEqual(0, actual.Start);
            Assert.AreEqual(0, actual.Rows);
            Assert.IsNotNull(actual.FilterQueries);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            Assert.IsTrue(actual.FilterQueries.Count == 10);

            var siteIdQuery = actual.FilterQueries.ElementAt(0) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(siteIdQuery);
            Assert.AreEqual(AppUsageIndex.SiteId, siteIdQuery.FieldName);
            Assert.AreEqual(3, siteIdQuery.FieldValues.Count());

            var applicationIdQuery = actual.FilterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(applicationIdQuery);
            Assert.AreEqual(AppUsageIndex.AppId, applicationIdQuery.FieldName);
            Assert.AreEqual(ApplicationId.Web.ToString(CultureInfo.InvariantCulture), applicationIdQuery.FieldValue);
            
            var departmentSearchQuery = actual.FilterQueries.ElementAt(2) as SolrFieldQuery;
            Assert.IsNotNull(departmentSearchQuery);
            Assert.AreEqual(AppUsageIndex.DepartmentSearch, departmentSearchQuery.FieldName);
            Assert.AreEqual("IT", departmentSearchQuery.FieldValue);

            var functionalAreaSearchQuery = actual.FilterQueries.ElementAt(3) as SolrFieldQuery;
            Assert.IsNotNull(functionalAreaSearchQuery);
            Assert.AreEqual(AppUsageIndex.FunctionAreaSearch, functionalAreaSearchQuery.FieldName);
            Assert.AreEqual("IT", functionalAreaSearchQuery.FieldValue);

            var publicSourcesAccessCodeQuery = actual.FilterQueries.ElementAt(4) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publicSourcesAccessCodeQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSource, publicSourcesAccessCodeQuery.FieldName);
            Assert.AreEqual(16, publicSourcesAccessCodeQuery.FieldValues.Count());

            _mockAccessCodeRepository.Verify(x => x.GetFreeAccessCodes(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for generate query with public sources for other.
        /// Expectation: Result should not be null and should return query
        /// </summary>
        [TestMethod]
        public void GenerateSourceTypeQueryForOtherTest()
        {
            //Arrange
            var request = SourceUsageReportDataRequest;
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockSourceProvider.Setup(x => x.GetSources(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(ReportTestData.Sources);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.AreEqual(0, actual.Start);
            Assert.AreEqual(0, actual.Rows);
            Assert.IsNotNull(actual.FilterQueries);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            _mockAccessCodeRepository.Verify(x => x.GetFreeAccessCodes(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for generate query with public source when user is Publisher admin.
        /// Expectation: Result should not be null and should return query
        /// </summary>
        [TestMethod]
        public void GeneratePublicSourceQueryWhenUserIsPublisherAdminTest()
        {
            //Arrange
            var request = ReportTestData.SourceUsageReportWithSourceTypeRequest;
            request.PublicationTitle = PublicationTitleFilter.Public;
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockSourceProvider.Setup(x => x.GetSources(It.IsAny<string>(), It.IsAny<int>())).Returns(ReportTestData.Sources);
            _mockAccessCodeRepository.Setup(x => x.GetFreeAccessCodes()).Returns(ReportTestData.PublicAccessCodes);
            _mockSourceProvider.Setup(x => x.GetSources(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(ReportTestData.PublicSources);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.AreEqual(0, actual.Start);
            Assert.AreEqual(0, actual.Rows);
            Assert.IsNotNull(actual.FilterQueries);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            Assert.IsTrue(actual.FilterQueries.Count == 11);

            var siteIdQuery = actual.FilterQueries.ElementAt(0) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(siteIdQuery);
            Assert.AreEqual(AppUsageIndex.SiteId, siteIdQuery.FieldName);
            Assert.AreEqual(3, siteIdQuery.FieldValues.Count());

            var applicationIdQuery = actual.FilterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(applicationIdQuery);
            Assert.AreEqual(AppUsageIndex.AppId, applicationIdQuery.FieldName);
            Assert.AreEqual(ApplicationId.Web.ToString(CultureInfo.InvariantCulture), applicationIdQuery.FieldValue);

            var departmentSearchQuery = actual.FilterQueries.ElementAt(2) as SolrFieldQuery;
            Assert.IsNotNull(departmentSearchQuery);
            Assert.AreEqual(AppUsageIndex.DepartmentSearch, departmentSearchQuery.FieldName);
            Assert.AreEqual("IT", departmentSearchQuery.FieldValue);

            var functionalAreaSearchQuery = actual.FilterQueries.ElementAt(3) as SolrFieldQuery;
            Assert.IsNotNull(functionalAreaSearchQuery);
            Assert.AreEqual(AppUsageIndex.FunctionAreaSearch, functionalAreaSearchQuery.FieldName);
            Assert.AreEqual("IT", functionalAreaSearchQuery.FieldValue);

            var excludeSourceQuery = actual.FilterQueries.ElementAt(4) as SolrNotQuery;
            Assert.IsNotNull(excludeSourceQuery);
            Assert.IsNotNull(excludeSourceQuery.Query);
            var actualExcludeSourceQueryData = excludeSourceQuery.Query as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(actualExcludeSourceQueryData);
            Assert.AreEqual(AppUsageIndex.DocumentSource, actualExcludeSourceQueryData.FieldName);
            Assert.AreEqual(2, actualExcludeSourceQueryData.FieldValues.Count());

            var publicSourcesAccessCodeQuery = actual.FilterQueries.ElementAt(5) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publicSourcesAccessCodeQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSource, publicSourcesAccessCodeQuery.FieldName);
            Assert.AreEqual(16, publicSourcesAccessCodeQuery.FieldValues.Count());

            _mockAccessCodeRepository.Verify(x => x.GetFreeAccessCodes(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for generate query with public source for other.
        /// Expectation: Result should not be null and should return query
        /// </summary>
        [TestMethod]
        public void GeneratePublicSourceQueryForOtherTest()
        {
            //Arrange
            var request = SourceUsageReportDataRequest;
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockSourceProvider.Setup(x => x.GetSources(It.IsAny<string>(), It.IsAny<int>())).Returns(ReportTestData.Sources);
            _mockAccessCodeRepository.Setup(x => x.GetFreeAccessCodes()).Returns(ReportTestData.PublicAccessCodes);
            _mockSourceProvider.Setup(x => x.GetSources(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(ReportTestData.PublicSources);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.AreEqual(0, actual.Start);
            Assert.AreEqual(0, actual.Rows);
            Assert.IsNotNull(actual.FilterQueries);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            Assert.IsTrue(actual.FilterQueries.Count == 8);

            var siteIdQuery = actual.FilterQueries.ElementAt(0) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(siteIdQuery);
            Assert.AreEqual(AppUsageIndex.SiteId, siteIdQuery.FieldName);
            Assert.AreEqual(3, siteIdQuery.FieldValues.Count());

            var applicationIdQuery = actual.FilterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(applicationIdQuery);
            Assert.AreEqual(AppUsageIndex.AppId, applicationIdQuery.FieldName);
            Assert.AreEqual(ApplicationId.Web.ToString(CultureInfo.InvariantCulture), applicationIdQuery.FieldValue);

            var publicSourcesAccessCodeQuery = actual.FilterQueries.ElementAt(2) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(publicSourcesAccessCodeQuery);
            Assert.AreEqual(AppUsageIndex.DocumentSource, publicSourcesAccessCodeQuery.FieldName);
            Assert.AreEqual(16, publicSourcesAccessCodeQuery.FieldValues.Count());

            _mockAccessCodeRepository.Verify(x => x.GetFreeAccessCodes(), Times.Once);
        }
        #endregion

        #region Test Data

        /// <summary>
        /// Gets the source usage report data request.
        /// </summary>
        /// <value>
        /// The source usage report data request.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportDataRequest
        {
            get
            {
                const string startDate = "09/01/2019";
                const string endDate = "08/31/2020";
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    ApplicationId = ApplicationId.Web,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = 0
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2 });
                request.Publishers.AddRange(new List<string>{"Kluwer", "Diversen"});
                request.PublicationTitles.AddRange(new List<string>{"DJ", "NJ"});
                request.OtherFilters.AddRange(new List<string> {"PUBLIC"});
                return request;
            }
        }

        #endregion

    }
}