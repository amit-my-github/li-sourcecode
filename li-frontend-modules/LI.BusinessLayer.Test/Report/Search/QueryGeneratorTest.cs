using LI.BusinessLayer.Company;
using LI.BusinessLayer.Report.Search;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports.Search;
using LI.SolrClient.Query;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.Search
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
        /// The mock company list provider
        /// </summary>
        private Mock<ICompanyListProvider> _mockCompanyListProvider;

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
            _mockCompanyListProvider = new Mock<ICompanyListProvider>();
            _target = new QueryGenerator("LI", _mockSubSiteInformation.Object, _mockCompanyListProvider.Object)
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
            const string expectedEventIdAndSearchTypeIdQuery = "((EventID:(\"164\") AND SearchTypeID:(\"1\" OR \"22\" OR \"52\")) OR (EventID:(\"215\") AND SearchTypeID:(\"1\")))";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20190323 TO 20200424]";
            const string expectedCompIdQuery = "CompID:(\"1\" OR \"2\" OR \"3\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();

            //Act
            var actual = _target.Generate(SearchReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.IsNotNull(actual.FilterQueries);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualCompIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualEventIdAndSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdAndSearchTypeIdQuery, actualEventIdAndSearchTypeIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedCompIdQuery, actualCompIdQuery);
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method for generate query with search query.
        /// Expectation: Result should not be null and return generated query.
        /// </summary>
        [TestMethod]
        public void GenerateQueryWithSearchQueryTest()
        {
            //Arrange
            const string expectedSiteIdQuery = "SiteID:(\"1\")";
            const string expectedEventIdAndSearchTypeIdQuery = "((EventID:(\"164\") AND SearchTypeID:(\"1\" OR \"22\" OR \"52\")) OR (EventID:(\"215\") AND SearchTypeID:(\"1\")))";
            const string expectedShortTimeStamp = "(ShortTimeStamp:[20180323 TO 20190424] OR ShortTimeStamp:[20190323 TO 20200424])";
            const string expectedQuery = "SearchText_Search:*onrecht*";
            const string expectedCompIdQuery = "CompID:(\"1\" OR \"2\" OR \"3\")";
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();

            //Act
            var actual = _target.Generate(SearchReportRequestWithSearchQuery);

            //Assert
            Assert.IsNotNull(actual);
            var actualQuery = QuerySerializer.Serialize(actual.Query);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualCompIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualEventIdAndSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            Assert.AreEqual(expectedQuery, actualQuery);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdAndSearchTypeIdQuery, actualEventIdAndSearchTypeIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedCompIdQuery, actualCompIdQuery);
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.AtLeastOnce);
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
        /// Scenario: Test Generate method when request has null application identifier.
        /// Expectation: Result should not be null and return generated query. 
        /// </summary>
        [TestMethod]
        public void GenerateWithApplicationIdIsNullTest()
        {
            //Arrange
            var request = GetSearchReportRequestForBasicSearchRequest();
            request.ApplicationId = null;
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdAndSearchTypeIdQuery = "((EventID:(\"164\") AND SearchTypeID:(\"1\" OR \"22\" OR \"52\")) OR (EventID:(\"215\") AND SearchTypeID:(\"1\")))";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20190323 TO 20200424]";
            const string expectedCompIdQuery = "CompID:(\"729\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualCompIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualEventIdAndSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdAndSearchTypeIdQuery, actualEventIdAndSearchTypeIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedCompIdQuery, actualCompIdQuery);
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test Generate method when request to get report including all applications.
        /// Expectation: Result should not be null and return generated query.
        /// </summary>
        [TestMethod]
        public void GenerateWithAllApplicationsSelectionTest()
        {
            //Arrange
            var request = GetSearchReportRequestForBasicSearchRequest();
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdAndSearchTypeIdQuery = "((EventID:(\"164\") AND SearchTypeID:(\"1\" OR \"22\" OR \"52\")) OR (EventID:(\"215\") AND SearchTypeID:(\"1\")))";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20190323 TO 20200424]";
            const string expectedQuery = "*:*";
            const string expectedCompIdQuery = "CompID:(\"729\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.FilterQueries.Count);
            var actualQuery = QuerySerializer.Serialize(actual.Query);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualCompIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualEventIdAndSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            Assert.AreEqual(expectedQuery, actualQuery);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdAndSearchTypeIdQuery, actualEventIdAndSearchTypeIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedCompIdQuery, actualCompIdQuery);
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test Generate method when request to get report including all applications without any company selection.
        /// Expectation: Result should not be null and return generated query. 
        /// </summary>
        [TestMethod]
        public void GenerateWithoutCompanySelectionTest()
        {
            //Arrange
            var request = GetSearchReportRequestForBasicSearchRequest();
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdAndSearchTypeIdQuery = "((EventID:(\"164\") AND SearchTypeID:(\"1\" OR \"22\" OR \"52\")) OR (EventID:(\"215\") AND SearchTypeID:(\"1\")))";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20190323 TO 20200424]";
            const string expectedQuery = "*:*";
            const string expectedCompIdQuery = "CompID:(\"729\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualQuery = QuerySerializer.Serialize(actual.Query);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualCompIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualEventIdAndSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            Assert.AreEqual(expectedQuery, actualQuery);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdAndSearchTypeIdQuery, actualEventIdAndSearchTypeIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedCompIdQuery, actualCompIdQuery);
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test Generate method when user request to get report of search from Web application.
        /// Expectation: Result should not be null and return generated query..
        /// </summary>
        [TestMethod]
        public void GenerateWithWebApplicationSelectionTest()
        {
            //Arrange
            var request = GetSearchReportRequestForBasicSearchRequest();
            request.ApplicationId = 1;
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdAndSearchTypeIdQuery = "(EventID:(\"164\") AND SearchTypeID:(\"1\" OR \"22\" OR \"52\"))";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20190323 TO 20200424]";
            const string expectedCompIdQuery = "CompID:(\"729\")";
            const string expectedApplicationId = "1";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualApplicationIdFieldQuery = (SolrFieldQuery)actualFilterQueries[1];
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualCompIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            var actualEventIdAndSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[4]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedApplicationId, actualApplicationIdFieldQuery.FieldValue);
            Assert.AreEqual(expectedEventIdAndSearchTypeIdQuery, actualEventIdAndSearchTypeIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedCompIdQuery, actualCompIdQuery);
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test Generate method when user request to get report of search from web api.
        /// Expectation: Result should not be null and return query for search type ids with event id.
        /// </summary>
        [TestMethod]
        public void GenerateWithWebApiApplicationSelectionTest()
        {
            //Arrange
            var request = GetSearchReportRequestForBasicSearchRequest();
            request.ApplicationId = 3;
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdAndSearchTypeIdQuery = "(EventID:(\"215\") AND SearchTypeID:(\"1\"))";
            const string expectedApplicationId = "3";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20190323 TO 20200424]";
            const string expectedCompIdQuery = "CompID:(\"729\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualApplicationIdFieldQuery = (SolrFieldQuery)actualFilterQueries[1];
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualCompIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            var actualEventIdAndSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[4]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedApplicationId, actualApplicationIdFieldQuery.FieldValue);
            Assert.AreEqual(expectedEventIdAndSearchTypeIdQuery, actualEventIdAndSearchTypeIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedCompIdQuery, actualCompIdQuery);
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test Generate method when request to get report including all applications with custom segment selection.
        /// Expectation: Result should not be null and return generated query. 
        /// </summary>
        [TestMethod]
        public void GenerateWithCustomSegmentTest()
        {
            //Arrange
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdAndSearchTypeIdQuery = "((EventID:(\"164\") AND SearchTypeID:(\"1\" OR \"22\" OR \"52\")) OR (EventID:(\"215\") AND SearchTypeID:(\"1\")))";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20190323 TO 20200424]";
            const string expectedQuery = "*:*";
            const string expectedCustomSegmentsQuery = "CustomerSegment:(\"Tax Small\" OR \"Law Large\" OR \"Reprorights\")";
            const string expectedCompIdQuery = "CompID:(\"1\" OR \"2\" OR \"3\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();

            //Act
            var actual = _target.Generate(GetSearchReportRequestForCustomSegment());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualQuery = QuerySerializer.Serialize(actual.Query);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualCompIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualEventIdAndSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            var actualCustomSegmentsQuery = QuerySerializer.Serialize(actualFilterQueries[4]);
            Assert.AreEqual(expectedQuery, actualQuery);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdAndSearchTypeIdQuery, actualEventIdAndSearchTypeIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedCustomSegmentsQuery, actualCustomSegmentsQuery);
            Assert.AreEqual(expectedCompIdQuery, actualCompIdQuery);
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test Generate method when request to get report including all applications with custom segment unit selection.
        /// Expectation: Result should not be null and return generated query. 
        /// </summary>
        [TestMethod]
        public void GenerateWithCustomSegmentUnitTest()
        {
            //Arrange
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdAndSearchTypeIdQuery = "((EventID:(\"164\") AND SearchTypeID:(\"1\" OR \"22\" OR \"52\")) OR (EventID:(\"215\") AND SearchTypeID:(\"1\")))";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20190323 TO 20200424]";
            const string expectedQuery = "*:*";
            const string expectedCustomSegmentUnitsQuery = "CustomerSegmentUnit:(\"Tax\" OR \"Legal\")";
            const string expectedCompIdQuery = "CompID:(\"1\" OR \"2\" OR \"3\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();

            //Act
            var actual = _target.Generate(GetSearchReportRequestForCustomSegmentUnit());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualQuery = QuerySerializer.Serialize(actual.Query);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualCompIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualEventIdAndSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            var actualCustomSegmentUnitsQuery = QuerySerializer.Serialize(actualFilterQueries[4]);
            Assert.AreEqual(expectedQuery, actualQuery);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdAndSearchTypeIdQuery, actualEventIdAndSearchTypeIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedCustomSegmentUnitsQuery, actualCustomSegmentUnitsQuery);
            Assert.AreEqual(expectedCompIdQuery, actualCompIdQuery);
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test Generate method when request to get report with account managers.
        /// Expectation: Result should not be null and return generated query. 
        /// </summary>
        [TestMethod]
        public void GenerateWithAccountManagersTest()
        {
            //Arrange
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdAndSearchTypeIdQuery = "((EventID:(\"164\") AND SearchTypeID:(\"1\" OR \"22\" OR \"52\")) OR (EventID:(\"215\") AND SearchTypeID:(\"1\")))";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20210502 TO 20210602]";
            const string expectedQuery = "*:*";
            const string expectedCompIdQuery = "CompID:(\"729\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockCompanyListProvider.Setup(x => x.GetCompanyIdsByAccountManagers(It.IsAny<ICollection<string>>())).Returns(new List<int> { 729 });

            //Act
            var actual = _target.Generate(GetSearchReportRequestForAccountManagers());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualQuery = QuerySerializer.Serialize(actual.Query);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualEventIdAndSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualCompIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            Assert.AreEqual(expectedQuery, actualQuery);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdAndSearchTypeIdQuery, actualEventIdAndSearchTypeIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedCompIdQuery, actualCompIdQuery);
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test Generate method when request to get report including all applications with email domain.
        /// Expectation: Result should not be null and return generated query. 
        /// </summary>
        [TestMethod]
        public void GenerateWithEmailDomainsTest()
        {
            //Arrange
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdAndSearchTypeIdQuery = "((EventID:(\"164\") AND SearchTypeID:(\"1\" OR \"22\" OR \"52\")) OR (EventID:(\"215\") AND SearchTypeID:(\"1\")))";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20190323 TO 20200424]";
            const string expectedQuery = "*:*";
            const string expectedEmailDomainsQuery = "(UserEmailAddress_Search:*@li.com* OR UserEmailAddress_Search:*@a.c* OR UserEmailAddress_Search:*@gmailx.com*)";
            const string expectedCompIdQuery = "CompID:(\"1\" OR \"2\" OR \"3\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);

            //Act
            var actual = _target.Generate(GetSearchReportRequestForEmailDomains());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualQuery = QuerySerializer.Serialize(actual.Query);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualCompIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualEventIdAndSearchTypeIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            var actualEmailDomainsQuery = QuerySerializer.Serialize(actualFilterQueries[4]);
            Assert.AreEqual(expectedQuery, actualQuery);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdAndSearchTypeIdQuery, actualEventIdAndSearchTypeIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedEmailDomainsQuery, actualEmailDomainsQuery);
            Assert.AreEqual(expectedCompIdQuery, actualCompIdQuery);
        }

        /// <summary>
        /// Scenario: Test Generate method when request has null application identifier.
        /// Expectation: Result should not be null and return generated query. 
        /// </summary>
        [TestMethod]
        public void GenerateForSearchPerformanceWithApplicationIdIsNullTest()
        {
            //Arrange
            var request = SearchReportRequestForSearchPerformance;
            request.ApplicationId = null;
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdQuery = "EventID:(\"164\")";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20190323 TO 20200424]";
            const string expectedCompIdQuery = "CompID:(\"1\" OR \"2\" OR \"3\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualCompIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedCompIdQuery, actualCompIdQuery);
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test Generate method when request to get report including all applications.
        /// Expectation: Result should not be null and return generated query.
        /// </summary>
        [TestMethod]
        public void GenerateForSearchPerformanceWithAllApplicationsSelectionTest()
        {
            //Arrange
            var request = SearchReportRequestForSearchPerformance;
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdQuery = "EventID:(\"164\")";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20190323 TO 20200424]";
            const string expectedQuery = "*:*";
            const string expectedCompIdQuery = "CompID:(\"1\" OR \"2\" OR \"3\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.FilterQueries.Count);
            var actualQuery = QuerySerializer.Serialize(actual.Query);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualCompIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            Assert.AreEqual(expectedQuery, actualQuery);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedCompIdQuery, actualCompIdQuery);
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test Generate method when request to get report including all applications without any company selection.
        /// Expectation: Result should not be null and return generated query. 
        /// </summary>
        [TestMethod]
        public void GenerateForSearchPerformanceWithoutCompanySelectionTest()
        {
            //Arrange
            var request = SearchReportRequestForSearchPerformance;
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdQuery = "EventID:(\"164\")";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20190323 TO 20200424]";
            const string expectedQuery = "*:*";
            const string expectedCompIdQuery = "CompID:(\"1\" OR \"2\" OR \"3\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualQuery = QuerySerializer.Serialize(actual.Query);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualCompIdQuery = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            Assert.AreEqual(expectedQuery, actualQuery);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedCompIdQuery, actualCompIdQuery);
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test Generate method when user request to get report of search from Web application.
        /// Expectation: Result should not be null and return generated query..
        /// </summary>
        [TestMethod]
        public void GenerateForSearchPerformanceWithWebApplicationSelectionTest()
        {
            //Arrange
            var request = SearchReportRequestForSearchPerformance;
            request.ApplicationId = 1;
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdQuery = "EventID:(\"164\")";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20190323 TO 20200424]";
            const string expectedApplicationId = "1";
            const string expectedCompIdQuery = "CompID:(\"1\" OR \"2\" OR \"3\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualApplicationIdFieldQuery = (SolrFieldQuery)actualFilterQueries[1];
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualCompIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[4]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedApplicationId, actualApplicationIdFieldQuery.FieldValue);
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedCompIdQuery, actualCompIdQuery);
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test Generate method when user request to get report of search from web api.
        /// Expectation: Result should not be null and return query for search type ids with event id.
        /// </summary>
        [TestMethod]
        public void GenerateForSearchPerformanceWithWebApiApplicationSelectionTest()
        {
            //Arrange
            var request = SearchReportRequestForSearchPerformance;
            request.ApplicationId = 3;
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdQuery = "EventID:(\"164\")";
            const string expectedApplicationId = "3";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20190323 TO 20200424]";
            const string expectedCompIdQuery = "CompID:(\"1\" OR \"2\" OR \"3\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualApplicationIdFieldQuery = (SolrFieldQuery)actualFilterQueries[1];
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualCompIdQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[4]);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedApplicationId, actualApplicationIdFieldQuery.FieldValue);
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedCompIdQuery, actualCompIdQuery);
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.AtLeastOnce);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the search report for basic search request.
        /// </summary>
        /// <returns>
        /// The search report for basic search request.
        /// </returns>
        private static SearchReportRequest GetSearchReportRequestForBasicSearchRequest()
        {
            var searchReportRequest = new SearchReportRequest
            {
                ApplicationId = 0,
                SubSiteId = null,
                StartDate = new DateTime(2019, 03, 23),
                EndDate = new DateTime(2020, 04, 24),
                ReportPeriod = ReportPeriod.Week,
                ReportOption = SearchReportGroup.CurrentPeriod

            };
            searchReportRequest.CompanyIds.Add(729);
            return searchReportRequest;
        }

        /// <summary>
        /// Gets the search report for custom segment.
        /// </summary>
        /// <returns>
        /// The search report for custom segment.
        /// </returns>
        private static SearchReportRequest GetSearchReportRequestForCustomSegment()
        {
            var searchReportRequest = new SearchReportRequest
            {
                ApplicationId = 0,
                SubSiteId = null,
                StartDate = new DateTime(2019, 03, 23),
                EndDate = new DateTime(2020, 04, 24),
                ReportPeriod = ReportPeriod.Week,
                ReportOption = SearchReportGroup.CurrentPeriod
            };
            searchReportRequest.CustomerSegmentNames.AddRange(new List<string> { "Tax Small", "Law Large", "Reprorights" });
            return searchReportRequest;
        }

        /// <summary>
        /// Gets the search report request without company identifier.
        /// </summary>
        /// <value>
        /// The search report request without company identifier.
        /// </value>
        public static SearchReportRequest SearchReportRequestWithSearchQuery => new SearchReportRequest
        {
            ApplicationId = 0,
            SubSiteId = 1,
            StartDate = new DateTime(2019, 03, 23),
            EndDate = new DateTime(2020, 04, 24),
            ReportPeriod = ReportPeriod.Week,
            SearchQuery = "SearchText_Search:*onrecht*",
            ReportOption = SearchReportGroup.PreviousYear
        };

        /// <summary>
        /// Gets the get search report request.
        /// </summary>
        /// <value>
        /// The get search report request.
        /// </value>
        public static SearchReportRequest SearchReportRequest => new SearchReportRequest
        {
            ApplicationId = 0,
            SubSiteId = null,
            StartDate = new DateTime(2019, 03, 23),
            EndDate = new DateTime(2020, 04, 24),
            ReportPeriod = ReportPeriod.Week,
            ReportOption = SearchReportGroup.CurrentPeriod
        };

        /// <summary>
        /// Gets the search report request for custom segment unit.
        /// </summary>
        /// <returns>
        /// The search report request for custom segment unit.
        /// </returns>
        private static SearchReportRequest GetSearchReportRequestForCustomSegmentUnit()
        {
            var searchReportRequest = new SearchReportRequest
            {
                ApplicationId = 0,
                SubSiteId = null,
                StartDate = new DateTime(2019, 03, 23),
                EndDate = new DateTime(2020, 04, 24),
                ReportPeriod = ReportPeriod.Week,
                ReportOption = SearchReportGroup.CurrentPeriod
            };
            searchReportRequest.CustomerSegmentUnitNames.AddRange(new List<string> { "Tax", "Legal" });
            return searchReportRequest;
        }

        /// <summary>
        /// Gets the search report request for account managers.
        /// </summary>
        /// <returns>
        /// The search report request for account managers.
        /// </returns>
        private static SearchReportRequest GetSearchReportRequestForAccountManagers()
        {
            var searchReportRequest = new SearchReportRequest
            {
                ApplicationId = 0,
                SubSiteId = null,
                StartDate = new DateTime(2021, 05, 02),
                EndDate = new DateTime(2021, 06, 02),
                ReportPeriod = ReportPeriod.Week,
                ReportOption = SearchReportGroup.CurrentPeriod
            };
            searchReportRequest.AccountManagers.AddRange(new List<string> { "Mr. smit" });
            return searchReportRequest;
        }

        /// <summary>
        /// Gets the search report request for email domains.
        /// </summary>
        /// <returns>
        /// The search report request for email domains.
        /// </returns>
        private static SearchReportRequest GetSearchReportRequestForEmailDomains()
        {
            var searchReportRequest = new SearchReportRequest
            {
                ApplicationId = 0,
                SubSiteId = null,
                StartDate = new DateTime(2019, 03, 23),
                EndDate = new DateTime(2020, 04, 24),
                ReportPeriod = ReportPeriod.Week,
                ReportOption = SearchReportGroup.CurrentPeriod
            };
            searchReportRequest.EmailDomains.AddRange(new List<string> { "@li.com", "@a.c", "@gmailx.com" });
            return searchReportRequest;
        }

        /// <summary>
        /// Gets the search report request for search performance.
        /// </summary>
        /// <returns>The search report request for search performance.</returns>
        public static SearchReportRequest SearchReportRequestForSearchPerformance => new SearchReportRequest
        {
            ApplicationId = 0,
            SubSiteId = null,
            StartDate = new DateTime(2019, 03, 23),
            EndDate = new DateTime(2020, 04, 24),
            ReportPeriod = ReportPeriod.Week,
            ReportOption = SearchReportGroup.CurrentPeriod,
            IsApplySearchPerformance = true
        };

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static List<CompanyData> CompanyData => new List<CompanyData>
        {
            new CompanyData { CompanyId = 1, CompanyName = "Test1" },
            new CompanyData { CompanyId = 2, CompanyName = "Test2" },
            new CompanyData { CompanyId = 3, CompanyName = "Test3" }
        };

        #endregion
    }
}
