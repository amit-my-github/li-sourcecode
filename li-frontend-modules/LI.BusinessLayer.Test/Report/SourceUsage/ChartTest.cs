using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.SourceUsage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using IQueryGenerator = LI.BusinessLayer.Report.SourceUsage.IQueryGenerator;

namespace LI.BusinessLayer.Test.Report.SourceUsage
{
    /// <summary>
    /// Chart test class
    /// </summary>
    [TestClass]
    public class ChartTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IChart _target;

        /// <summary>
        /// The mock query generator
        /// </summary>
        private Mock<IQueryGenerator> _mockQueryGenerator;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock chart result parser
        /// </summary>
        private Mock<IChartResultParser> _mockChartResultParser;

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
            _mockQueryGenerator = new Mock<IQueryGenerator>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockChartResultParser = new Mock<IChartResultParser>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _target = new Chart("LI", _mockSolrSearcher.Object, _mockQueryGenerator.Object, _mockChartResultParser.Object, _mockAppUserRoleRepository.Object)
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
        /// Scenario: Test method for getting chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetChartDataTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockChartResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<UsageReportRequest>(), false)).Returns(ReportTestData.SourceUsageReportData);

            //Act
            var actual = _target.GetChartData(ReportTestData.SourceUsageReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting chart data return null
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetChartDataNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult()).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());

            //Act
            var actual = _target.GetChartData(ReportTestData.SourceUsageReportRequest);

            //Assert
            Assert.IsNull(actual);
            _mockSolrSearcher.Verify();

        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetChartDataForNullRequestTest()
        {
            //Act
            var actual = _target.GetChartData((SourceUsageReportRequest)null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetUsageChartDataForNullRequestTest()
        {
            //Act
            var actual = _target.GetChartData((Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest)null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data return null
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetUsageChartDataNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());

            //Act
            var actual = _target.GetChartData(SourceUsageReportDataRequest);

            //Assert
            Assert.IsNull(actual);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockQueryGenerator.Verify(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetUsageChartDataTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.Result);
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockChartResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(SourceUsageReportQuarterlyData);

            //Act
            var actual = _target.GetChartData(SourceUsageReportDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ReportPeriod.Quarter, actual.TotalSearchType);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockQueryGenerator.Verify(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>()), Times.Once);
        }


        /// <summary>
        /// Scenario: Test method for getting the total usages per segment chart data.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetTotalUsagesPerSegmentChartDataTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(UsagePerSegmentFacetResult).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockChartResultParser.Setup(x => x.ParseSegmentReport(It.IsAny<SolrResult>())).Returns(UsagesPerSegmentData);

            //Act
            var actual = _target.GetTotalUsagesPerSegmentChartData(SourceUsageReportRequestForTotalUsagesPerSegmentReport);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(UsagesPerSegmentData.Count, actual.Count);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting the total usages per segment return empty data for chart.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void GetTotalUsagesPerSegmentChartDataNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult()).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockChartResultParser.Setup(x => x.ParseSegmentReport(It.IsAny<SolrResult>())).Returns(new List<SegmentChartData>());

            //Act
            var actual = _target.GetTotalUsagesPerSegmentChartData(SourceUsageReportRequestForTotalUsagesPerSegmentReport);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void GetTotalUsagesPerSegmentChartDataForNullRequestTest()
        {
            //Act
            var actual = _target.GetTotalUsagesPerSegmentChartData(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data with history log
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetChartDataWithHistoryLogTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            var request = ReportTestData.SourceUsageReportRequest;
            request.UserId = 1;
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(ReportTestData.Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockChartResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<UsageReportRequest>(), false)).Returns(ReportTestData.SourceUsageReportData);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.UniqueUsers.HasItem());
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            Assert.AreEqual(ReportTestData.SourceUsageReportData.Years.Count, actual.Years.Count);
            Assert.AreEqual(ReportTestData.SourceUsageReportData.Charts.Count, actual.Charts.Count);
            Assert.AreEqual(ReportTestData.SourceUsageReportData.UniqueUsers.Count, actual.UniqueUsers.Count);
            Assert.AreEqual(ReportTestData.SourceUsageReportData.PreviousYearChartData.Count, actual.PreviousYearChartData.Count);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(2, actualQueryBuilder.ShardParameters.Shards.Count);
            Assert.AreEqual(shardParameters, string.Join(",", actualQueryBuilder.ShardParameters));
            MockApplicationConfigurationManager.Verify();
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting the total usages per segment chart data with history log.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetTotalUsagesPerSegmentChartDataWithHistoryLogTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            var request = SourceUsageReportRequestForTotalUsagesPerSegmentReport;
            request.UserId = 1;
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(UsagePerSegmentFacetResult).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockChartResultParser.Setup(x => x.ParseSegmentReport(It.IsAny<SolrResult>())).Returns(UsagesPerSegmentData);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetTotalUsagesPerSegmentChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(UsagesPerSegmentData.Count, actual.Count);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(2, actualQueryBuilder.ShardParameters.Shards.Count);
            Assert.AreEqual(shardParameters, string.Join(",", actualQueryBuilder.ShardParameters));
            MockApplicationConfigurationManager.Verify();
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data with history log.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetUsageChartDataWithHistoryLogTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            var request = SourceUsageReportDataRequest;
            request.UserId = 1;
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(ReportTestData.Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockChartResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(SourceUsageReportQuarterlyData);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ReportPeriod.Quarter, actual.TotalSearchType);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(2, actualQueryBuilder.ShardParameters.Shards.Count);
            Assert.AreEqual(shardParameters, string.Join(",", actualQueryBuilder.ShardParameters));
            MockApplicationConfigurationManager.Verify();
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockQueryGenerator.Verify(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>()), Times.Once);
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
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = null
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2 });
                return request;
            }
        }

        /// <summary>
        /// Gets the source usage report quarterly data.
        /// </summary>
        /// <value>
        /// The source usage report quarterly data.
        /// </value>
        private static SourceUsageReportData SourceUsageReportQuarterlyData => new SourceUsageReportData
        {
            Charts = AllChartData,
            Years = new List<string> { "2019-03", "2019-04", "2020-01", "2020-02", "2020-03" },
            TotalSearchType = ReportPeriod.Quarter
        };

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        private static List<ChartData> AllChartData => new List<ChartData>
        {
            new ChartData {Name = "2019-03", Count = 10, Drilldown = true, Level = 3},
            new ChartData {Name = "2019-04", Count = 12, Drilldown = true, Level = 3},
            new ChartData {Name = "2020-01", Count = 11, Drilldown = true, Level = 3},
            new ChartData {Name = "2020-02", Count = 16, Drilldown = true, Level = 3},
            new ChartData {Name = "2020-03", Count = 12, Drilldown = true, Level = 3}
        };

        /// <summary>
        /// Gets the usages per segment data.
        /// </summary>
        /// <value>
        /// The usages per segment data.
        /// </value>
        private static ICollection<SegmentChartData> UsagesPerSegmentData => new List<SegmentChartData>
        {
            new SegmentChartData {Count = 0, Key = "0.0", Name = "CustomerSegmentUnit", ParentKey = ""},
            new SegmentChartData {Count = 6, Key = "leg", Name = "Legal", ParentKey = "0.0"},
            new SegmentChartData {Count = 6, Key = "reprorights", Name = "Reprorights", ParentKey = "leg"}
        };

        /// <summary>
        /// Gets the usage per segment facet result.
        /// </summary>
        /// <value>
        /// The usage per segment facet result.
        /// </value>
        private static SolrResult UsagePerSegmentFacetResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 6,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "CustomerSegmentUnit", new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 6, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.CustomerSegment,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 0, HasSubFacets = false, SubFacets = null, Value = "Reprorights"}
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "Legal"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 1
                        }
                    }
                }
            }
        };

        /// <summary>
        /// the source usage report request for total usages per segment report.
        /// </summary>
        /// <returns> 
        /// The source usage report request for total usages per segment report
        /// </returns>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestForTotalUsagesPerSegmentReport
        {
            get
            {
                const string startDate = "09/01/2019";
                const string endDate = "08/31/2020";
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    SubSiteId = null
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2 });
                request.Publishers.AddRange(new List<string> { "Kluwer" });
                return request;
            }
        }

        #endregion
    }
}