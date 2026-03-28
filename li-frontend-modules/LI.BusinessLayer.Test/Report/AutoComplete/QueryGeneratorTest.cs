using LI.BusinessLayer.Company;
using LI.BusinessLayer.Report.AutoComplete;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports.AutoComplete;
using LI.SolrClient.Query;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.AutoComplete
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
            const string expectedEventIdQuery = "EventID:(\"230\")";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20190323 TO 20200424]";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(AutoCompleteReportRequest);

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
            const string expectedSiteIdQuery = "SiteID:(\"1\")";
            const string expectedEventIdQuery = "EventID:(\"230\")";
            const string expectedShortTimeStamp = "(ShortTimeStamp:[20180323 TO 20190424] OR ShortTimeStamp:[20190323 TO 20200424])";

            //Act
            var actual = _target.Generate(AutoCompleteReportRequestWithPreviousYear);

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
            var request = AutoCompleteReportRequestForCompanyIdRequest;
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdQuery = "EventID:(\"230\")";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20190323 TO 20200424]";
            const string expectedQuery = "CompID:(\"729\")";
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
            var request = AutoCompleteReportRequestForCompanyIdRequest;
            request.CompanyIds.Clear();
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdQuery = "EventID:(\"230\")";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20190323 TO 20200424]";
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
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdQuery = "EventID:(\"230\")";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20190323 TO 20200424]";
            const string expectedQuery = "*:*";
            const string expectedCustomSegmentsQuery = "CustomerSegment:(\"Tax Small\" OR \"Law Large\" OR \"Reprorights\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(AutoCompleteReportRequestForCustomSegment);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualQuery = QuerySerializer.Serialize(actual.Query);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualCustomSegmentsQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            Assert.AreEqual(expectedQuery, actualQuery);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedCustomSegmentsQuery, actualCustomSegmentsQuery);
        }

        /// <summary>
        /// Scenario: Test method to generate query for automatic complete category.
        /// Expectation: Result should not be null and return generated query.
        /// </summary>
        [TestMethod]
        public void GenerateForAutoCompleteCategoryTest()
        {
            //Arrange
            const string expectedEventIdQuery = "EventID:(\"230\")";

            //Act
            var actual = _target.GetFacetsQuery(AppUsageIndex.AutoCompleteCategory);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Query);
            Assert.IsNotNull(actual.FilterQueries);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery);
        }

        /// <summary>
        /// Scenario: Test Generate method when request to get report including all applications with customer segment unit selection.
        /// Expectation: Result should not be null and return generated query. 
        /// </summary>
        [TestMethod]
        public void GenerateWithCustomSegmentUnitTest()
        {
            //Arrange
            const string expectedSiteIdQuery = "SiteID:(\"1\" OR \"3\" OR \"2\")";
            const string expectedEventIdQuery = "EventID:(\"230\")";
            const string expectedShortTimeStamp = "ShortTimeStamp:[20190323 TO 20200424]";
            const string expectedQuery = "*:*";
            const string expectedCustomSegmentsUnitQuery = "CustomerSegmentUnit:(\"Tax\" OR \"Legal\")";
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(ReportTestData.AllSubSiteInformation);

            //Act
            var actual = _target.Generate(AutoCompleteReportRequestForCustomSegmentUnit);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.FilterQueries.HasItem());
            var actualQuery = QuerySerializer.Serialize(actual.Query);
            var actualFilterQueries = (List<ISolrQuery>)actual.FilterQueries;
            var actualSiteIdQuery = QuerySerializer.Serialize(actualFilterQueries[0]);
            var actualEventIdQuery = QuerySerializer.Serialize(actualFilterQueries[1]);
            var actualShortTimeStamp = QuerySerializer.Serialize(actualFilterQueries[2]);
            var actualCustomSegmentsUnitQuery = QuerySerializer.Serialize(actualFilterQueries[3]);
            Assert.AreEqual(expectedQuery, actualQuery);
            Assert.AreEqual(expectedSiteIdQuery, actualSiteIdQuery);
            Assert.AreEqual(expectedEventIdQuery, actualEventIdQuery);
            Assert.AreEqual(expectedShortTimeStamp, actualShortTimeStamp);
            Assert.AreEqual(expectedCustomSegmentsUnitQuery, actualCustomSegmentsUnitQuery);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the automatic complete report request for company identifier request.
        /// </summary>
        /// <value>
        /// The automatic complete report request for company identifier request.
        /// </value>
        private static AutoCompleteReportRequest AutoCompleteReportRequestForCompanyIdRequest
        {
            get
            {
                var autoCompleteReportRequest = new AutoCompleteReportRequest
                {
                    SubSiteId = null,
                    StartDate = new DateTime(2019, 03, 23),
                    EndDate = new DateTime(2020, 04, 24),
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod
                };
                autoCompleteReportRequest.CompanyIds.AddRange(new List<int> { 729 });
                return autoCompleteReportRequest;
            }
        }

        /// <summary>
        /// Gets the automatic complete report request for custom segment.
        /// </summary>
        /// <value>
        /// The automatic complete report request for custom segment.
        /// </value>
        private static AutoCompleteReportRequest AutoCompleteReportRequestForCustomSegment
        {
            get
            {
                var autoCompleteReportRequest = new AutoCompleteReportRequest
                {
                    SubSiteId = null,
                    StartDate = new DateTime(2019, 03, 23),
                    EndDate = new DateTime(2020, 04, 24),
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod
                };
                autoCompleteReportRequest.CustomerSegmentNames.AddRange(new List<string> { "Tax Small", "Law Large", "Reprorights" });
                return autoCompleteReportRequest;
            }
        }

        /// <summary>
        /// Gets the automatic complete report request with previous year.
        /// </summary>
        /// <value>
        /// The automatic complete report request with previous year.
        /// </value>
        public static AutoCompleteReportRequest AutoCompleteReportRequestWithPreviousYear => new AutoCompleteReportRequest
        {
            SubSiteId = 1,
            StartDate = new DateTime(2019, 03, 23),
            EndDate = new DateTime(2020, 04, 24),
            ReportPeriod = ReportPeriod.Week,
            ReportOption = SearchReportGroup.PreviousYear
        };

        /// <summary>
        /// Gets the automatic complete report request.
        /// </summary>
        /// <value>
        /// The automatic complete report request.
        /// </value>
        public static AutoCompleteReportRequest AutoCompleteReportRequest => new AutoCompleteReportRequest
        {
            SubSiteId = null,
            StartDate = new DateTime(2019, 03, 23),
            EndDate = new DateTime(2020, 04, 24),
            ReportPeriod = ReportPeriod.Week,
            ReportOption = SearchReportGroup.CurrentPeriod
        };

        /// <summary>
        /// Gets the automatic complete report request for custom segment unit.
        /// </summary>
        /// <value>
        /// The automatic complete report request for custom segment unit.
        /// </value>
        private static AutoCompleteReportRequest AutoCompleteReportRequestForCustomSegmentUnit
        {
            get
            {
                var autoCompleteReportRequest = new AutoCompleteReportRequest
                {
                    SubSiteId = null,
                    StartDate = new DateTime(2019, 03, 23),
                    EndDate = new DateTime(2020, 04, 24),
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod
                };
                autoCompleteReportRequest.CustomerSegmentUnitNames.AddRange(new List<string> { "Tax", "Legal" });
                return autoCompleteReportRequest;
            }
        }

        #endregion
    }
}
