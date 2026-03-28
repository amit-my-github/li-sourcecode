using LI.BusinessLayer.Report.Users;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports.Users;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.Users
{
    /// <summary>
    /// Users report chart test class
    /// </summary>
    [TestClass]
    public class UsersReportChartTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private UsersReportChart _target;

        /// <summary>
        /// The users report query generator
        /// </summary>
        private Mock<IUsersReportQueryGenerator> _mockUsersReportQueryGenerator;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The users report parser.
        /// </summary>
        private Mock<IUsersReportParser> _mockUsersReportParser;

        /// <summary>
        /// The sub-site information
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
            _mockUsersReportQueryGenerator = new Mock<IUsersReportQueryGenerator>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockAppUserRoleRepository= new Mock<IAppUserRoleRepository>();
            _mockUsersReportParser= new Mock<IUsersReportParser>();
            _mockSubSiteInformation= new Mock<ISubSiteInformation>();
            _target = new UsersReportChart("LI", _mockUsersReportQueryGenerator.Object, _mockSolrSearcher.Object, _mockAppUserRoleRepository.Object,_mockUsersReportParser.Object, _mockSubSiteInformation.Object)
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
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetChartDataForNullRequestTest()
        {
            //Act
            var actual = _target.GetChartData(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data return empty data for chart.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetChartDataNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult()).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockUsersReportQueryGenerator.Setup(x => x.Generate(It.IsAny<UsersReportRequest>())).Returns(Query);

            //Act
            var actual = _target.GetChartData(UsersReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.SubSites.Count);
            Assert.AreEqual(0, actual.Years.Count);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting weekly chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetWeeklyChartDataTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(ReportTestData.SubSitesUniqueUsersWeekResult).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockUsersReportQueryGenerator.Setup(x => x.Generate(It.IsAny<UsersReportRequest>())).Returns(Query);
            _mockUsersReportParser.Setup(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<UsersReportRequest>())).Returns(UsersReportResponse).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SiteInformationDetails);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetChartData(UsersReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.SubSites.HasItem());
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsTrue(actual.ChartData.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            Assert.AreEqual(UsersReportResponse.Years.Count, actual.Years.Count);
            Assert.AreEqual(UsersReportResponse.ChartData.Count, actual.ChartData.Count);
            Assert.AreEqual(3, actual.SubSites.Count);
            Assert.AreEqual(UsersReportResponse.PreviousYearChartData.Count, actual.PreviousYearChartData.Count);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(2, actualQueryBuilder.ShardParameters.Shards.Count);
            Assert.AreEqual(shardParameters, string.Join(",", actualQueryBuilder.ShardParameters));
            _mockAppUserRoleRepository.Verify(x => x.GetUserRolesByUserId(It.IsAny<int>()), Times.Once);
            _mockUsersReportParser.Verify(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<UsersReportRequest>()), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockUsersReportQueryGenerator.Verify(x => x.Generate(It.IsAny<UsersReportRequest>()), Times.Once);
            _mockSubSiteInformation.Verify(x => x.GetAllSubSites(), Times.Once);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting monthly chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetMonthlyChartDataTest()
        {
            //Arrange
            var request = UsersReportRequest;
            request.ReportPeriod = AppUsageIndex.Month;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(ReportTestData.SubSiteUniqueUsersMonthResult).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockUsersReportQueryGenerator.Setup(x => x.Generate(It.IsAny<UsersReportRequest>())).Returns(Query);
            _mockUsersReportParser.Setup(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<UsersReportRequest>())).Returns(UsersReportResponse).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SiteInformationDetails);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.SubSites.HasItem());
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsTrue(actual.ChartData.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            Assert.AreEqual(UsersReportResponse.Years.Count, actual.Years.Count);
            Assert.AreEqual(UsersReportResponse.ChartData.Count, actual.ChartData.Count);
            Assert.AreEqual(3, actual.SubSites.Count);
            Assert.AreEqual(UsersReportResponse.PreviousYearChartData.Count, actual.PreviousYearChartData.Count);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(2, actualQueryBuilder.ShardParameters.Shards.Count);
            Assert.AreEqual(shardParameters, string.Join(",", actualQueryBuilder.ShardParameters));
            _mockAppUserRoleRepository.Verify(x => x.GetUserRolesByUserId(It.IsAny<int>()), Times.Once);
            _mockUsersReportParser.Verify(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<UsersReportRequest>()), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockUsersReportQueryGenerator.Verify(x => x.Generate(It.IsAny<UsersReportRequest>()), Times.Once);
            _mockSubSiteInformation.Verify(x => x.GetAllSubSites(), Times.Once);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting yearly chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetYearlyChartDataTest()
        {
            //Arrange
            var request = UsersReportRequest;
            request.ReportPeriod = AppUsageIndex.Year;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(ReportTestData.SubSiteUniqueUsersMonthResultEndYear).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockUsersReportQueryGenerator.Setup(x => x.Generate(It.IsAny<UsersReportRequest>())).Returns(Query);
            _mockUsersReportParser.Setup(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<UsersReportRequest>())).Returns(UsersReportResponse).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SiteInformationDetails);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.SubSites.HasItem());
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsTrue(actual.ChartData.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            Assert.AreEqual(UsersReportResponse.Years.Count, actual.Years.Count);
            Assert.AreEqual(UsersReportResponse.ChartData.Count, actual.ChartData.Count);
            Assert.AreEqual(3, actual.SubSites.Count);
            Assert.AreEqual(UsersReportResponse.PreviousYearChartData.Count, actual.PreviousYearChartData.Count);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(2, actualQueryBuilder.ShardParameters.Shards.Count);
            Assert.AreEqual(shardParameters, string.Join(",", actualQueryBuilder.ShardParameters));
            _mockAppUserRoleRepository.Verify(x => x.GetUserRolesByUserId(It.IsAny<int>()), Times.Once);
            _mockUsersReportParser.Verify(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<UsersReportRequest>()), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockUsersReportQueryGenerator.Verify(x => x.Generate(It.IsAny<UsersReportRequest>()), Times.Once);
            _mockSubSiteInformation.Verify(x => x.GetAllSubSites(), Times.Once);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting quarterly chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetQuarterlyChartDataTest()
        {
            //Arrange
            var request = UsersReportRequest;
            request.ReportPeriod = AppUsageIndex.Quarter;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(ReportTestData.SubSiteUniqueUsersQuarterResult).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockUsersReportQueryGenerator.Setup(x => x.Generate(It.IsAny<UsersReportRequest>())).Returns(Query);
            _mockUsersReportParser.Setup(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<UsersReportRequest>())).Returns(UsersReportResponse).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SiteInformationDetails);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.SubSites.HasItem());
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsTrue(actual.ChartData.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            Assert.AreEqual(UsersReportResponse.Years.Count, actual.Years.Count);
            Assert.AreEqual(UsersReportResponse.ChartData.Count, actual.ChartData.Count);
            Assert.AreEqual(3, actual.SubSites.Count);
            Assert.AreEqual(UsersReportResponse.PreviousYearChartData.Count, actual.PreviousYearChartData.Count);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(2, actualQueryBuilder.ShardParameters.Shards.Count);
            Assert.AreEqual(shardParameters, string.Join(",", actualQueryBuilder.ShardParameters));
            _mockAppUserRoleRepository.Verify(x => x.GetUserRolesByUserId(It.IsAny<int>()), Times.Once);
            _mockUsersReportParser.Verify(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<UsersReportRequest>()), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockUsersReportQueryGenerator.Verify(x => x.Generate(It.IsAny<UsersReportRequest>()), Times.Once);
            _mockSubSiteInformation.Verify(x => x.GetAllSubSites(), Times.Once);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting chart data with previous year data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetGetChartDataWithPreviousYearTest()
        {
            //Arrange
            var request = UsersReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;
            request.SubSiteId = 1;
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(ReportTestData.SubSiteUniqueUsersWithPreviousWeekResult).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockUsersReportQueryGenerator.Setup(x => x.Generate(It.IsAny<UsersReportRequest>())).Returns(Query);
            _mockUsersReportParser.Setup(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<UsersReportRequest>())).Returns(UsersReportResponsePreviousYearChartData).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(LISiteInformationDetails);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.SubSites.HasItem());
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsTrue(actual.ChartData.HasItem());
            Assert.IsTrue(actual.PreviousYearChartData.HasItem());
            Assert.AreEqual(UsersReportResponsePreviousYearChartData.Years.Count, actual.Years.Count);
            Assert.AreEqual(UsersReportResponsePreviousYearChartData.ChartData.Count, actual.ChartData.Count);
            Assert.AreEqual(1, actual.SubSites.Count);
            Assert.AreEqual(UsersReportResponsePreviousYearChartData.PreviousYearChartData.Count, actual.PreviousYearChartData.Count);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(2, actualQueryBuilder.ShardParameters.Shards.Count);
            Assert.AreEqual(shardParameters, string.Join(",", actualQueryBuilder.ShardParameters));
            _mockAppUserRoleRepository.Verify(x => x.GetUserRolesByUserId(It.IsAny<int>()), Times.Once);
            _mockUsersReportParser.Verify(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<UsersReportRequest>()), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockUsersReportQueryGenerator.Verify(x => x.Generate(It.IsAny<UsersReportRequest>()), Times.Once);
            _mockSubSiteInformation.Verify(x => x.GetAllSubSites(), Times.Once);
            MockApplicationConfigurationManager.Verify();
        }

        #endregion

        #region TestData   

        /// <summary>
        /// Gets the li site information details.
        /// </summary>
        /// <value>
        /// The li site information details.
        /// </value>
        public static ICollection<Model.BusinessModel.SubSite.SubSiteInformation> LISiteInformationDetails => new List<Model.BusinessModel.SubSite.SubSiteInformation>
        {
            new Model.BusinessModel.SubSite.SubSiteInformation
            {
                Id = 1,
                Name = "Legal Intelligence",
                Code = "LI",
                DefaultTheme = "Red",
                IsDefault = true
            }
        };

        /// <summary>
        /// Gets the site information details.
        /// </summary>
        /// <value>
        /// The site information details.
        /// </value>
        public static ICollection<Model.BusinessModel.SubSite.SubSiteInformation> SiteInformationDetails => new List<Model.BusinessModel.SubSite.SubSiteInformation>
        {
            new Model.BusinessModel.SubSite.SubSiteInformation
            {
                Id = 1,
                Name = "Legal Intelligence",
                Code = "LI",
                DefaultTheme = "Red",
                IsDefault = true
            },
            new Model.BusinessModel.SubSite.SubSiteInformation
            {
                Id = 2,
                Name = "Tax Intelligence",
                Code = "TI",
                DefaultTheme = "TaxIntelligence",
                IsDefault = false
            },
            new Model.BusinessModel.SubSite.SubSiteInformation
            {
                Id = 3,
                Name = "Public Intelligence",
                Code = "PI",
                DefaultTheme = "PublicIntelligence",
                IsDefault = false
            }
        };

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        public static QueryBuilder Query => new QueryBuilder(SolrQuery.All)
        {
            Rows = 0,
            FilterQueries = new List<ISolrQuery>
            {
                new SolrHasValueQuery("Year"),
                new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, new List<string> {"1", "2"}),
                new SolrMultipleValueFieldQuery(AppUsageIndex.SiteId, new List<string> {"1", "2", "3"}),
                new SolrMultipleCriteriaQuery(new List<ISolrQuery>
                {
                    new SolrMultipleCriteriaQuery(new List<ISolrQuery> {new SolrFieldQuery(AppUsageIndex.EventId, EventType.DocumentAccessed.ToString(CultureInfo.InvariantCulture)) }, QueryOperator.And),
                    new SolrMultipleCriteriaQuery(new List<ISolrQuery> {new SolrFieldQuery(AppUsageIndex.EventId, EventType.DocumentAccessedFromApi.ToString(CultureInfo.InvariantCulture)) }, QueryOperator.And),
                    new SolrMultipleCriteriaQuery(new List<ISolrQuery> {new SolrFieldQuery(AppUsageIndex.EventId, EventType.SearchData.ToString(CultureInfo.InvariantCulture)) }, QueryOperator.And)
                }, QueryOperator.Or),
                new SolrMultipleCriteriaQuery(new[] {  new SolrRangeQuery<int>(AppUsageIndex.ShortTimestamp, 20220101, 20221231), new SolrRangeQuery<int>(AppUsageIndex.ShortTimestamp, 20210101, 20211231) } , QueryOperator.Or),
            },
            Facet = new FacetParameters
            {
                Facets = new ISolrFacet[]
                {
                    new SolrJsonFacet("Year", JsonFacetType.Terms)
                    {
                        TermsFacetParameters = new JsonTermsFacetParameters("Year")
                        {
                            Limit = -1,
                            SortBy = "index",
                            SortingDirection = SortingDirection.Asc
                        },
                        SubFacet = new SolrJsonFacet("Week", JsonFacetType.Terms)
                        {
                            TermsFacetParameters = new JsonTermsFacetParameters("Week")
                            {
                                Limit = -1,
                                SortBy = "index",
                                SortingDirection = SortingDirection.Asc
                            },
                            SubFacet = new SolrJsonFacet(AppUsageIndex.SiteId, JsonFacetType.Terms)
                            {
                                TermsFacetParameters = new JsonTermsFacetParameters(AppUsageIndex.SiteId)
                                {
                                    Limit = -1,
                                    SortBy = "index",
                                    SortingDirection = SortingDirection.Asc
                                },
                                SubFacet = new SolrJsonFacet(AppUsageIndex.SiteId, JsonFacetType.Function)
                                {
                                    SolrFunction = "unique(UserID)"
                                }
                            }
                        }
                    }
                }
            }
        };
 
        /// <summary>
        /// Gets the users report response.
        /// </summary>
        /// <value>
        /// The users report response.
        /// </value>
        private static UsersReportResponse UsersReportResponse
        {
            get
            {
                var usersReportResponse = new UsersReportResponse();
                usersReportResponse.ChartData.AddRange(ChartData);
                usersReportResponse.Years.AddRange(Years);
                return usersReportResponse;
            }
        }

        /// <summary>
        /// Gets the users report response previous year chart data.
        /// </summary>
        /// <value>
        /// The users report response previous year chart data.
        /// </value>
        private static UsersReportResponse UsersReportResponsePreviousYearChartData
        {
            get
            {
                var usersReportResponse = new UsersReportResponse();
                usersReportResponse.ChartData.AddRange(ChartData);
                usersReportResponse.PreviousYearChartData.AddRange(PreviousYearChartData);
                usersReportResponse.Years.AddRange(Years);
                return usersReportResponse;
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        public static ICollection<UsersReportChartData> ChartData => new List<UsersReportChartData>
        {
            new UsersReportChartData { Name = SubSiteCode.LegalIntelligence, Year ="2022" , Period = "3",  Count = 3 },
            new UsersReportChartData { Name = SubSiteCode.LegalIntelligence, Year ="2022" , Period = "2",  Count = 5 },
            new UsersReportChartData { Name = SubSiteCode.TaxIntelligence, Year ="2022" , Period = "4",  Count = 0 },
            new UsersReportChartData { Name = SubSiteCode.PublicIntelligence, Year ="2022" , Period = "5",  Count = 4 }
        };

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        public static ICollection<UsersReportChartData> PreviousYearChartData => new List<UsersReportChartData>
        {
            new UsersReportChartData { Name = SubSiteCode.LegalIntelligence, Year ="2021" , Period = "4",  Count = 10 },
            new UsersReportChartData { Name = SubSiteCode.LegalIntelligence, Year ="2021" , Period = "2",  Count = 0 },
            new UsersReportChartData { Name = SubSiteCode.LegalIntelligence, Year ="2021" , Period = "3",  Count = 3 },
            new UsersReportChartData { Name = SubSiteCode.LegalIntelligence, Year ="2021" , Period = "5",  Count = 0 }
        };

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static ICollection<string> Years => new List<string> { "2022-02", "2022-03", "2022-04", "2022-05" };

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
