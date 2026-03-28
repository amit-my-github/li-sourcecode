using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.SourceUsage;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using Export = LI.BusinessLayer.Report.SourceUsage.Export;
using IQueryGenerator = LI.BusinessLayer.Report.SourceUsage.IQueryGenerator;

namespace LI.BusinessLayer.Test.Report.SourceUsage
{
    /// <summary>
    /// Export test class
    /// </summary>
    [TestClass]
    public class ExportTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IExport _target;

        /// <summary>
        /// The mock query generator
        /// </summary>
        private Mock<IQueryGenerator> _mockQueryGenerator;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock export result parser
        /// </summary>
        private Mock<IExportResultParser> _mockexportResultParser;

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
            _mockexportResultParser = new Mock<IExportResultParser>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _target = new Export("LI", _mockSolrSearcher.Object, _mockQueryGenerator.Object, _mockexportResultParser.Object, _mockAppUserRoleRepository.Object)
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
        /// Scenario: Test method to get facets
        /// Expectation: Result should not be null and return facets
        /// </summary>
        [TestMethod]
        public void GetFacetsTest()
        {
            //Arrange
            const string expectedFacet = "{\"Year\":{\"type\":\"terms\",\"field\":\"Year\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Month\":{\"type\":\"terms\",\"field\":\"Month\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Publisher\":{\"type\":\"terms\",\"field\":\"Publisher\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"DocumentSource\":{\"type\":\"terms\",\"field\":\"DocumentSource\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"UniqueUsers\":\"unique(UserID)\"}}}}}}}}}";

            //Act
            var type = new PrivateObject(_target);
            var actual = (List<ISolrFacet>)type.Invoke("GetFacets", new object[] { AppUsageIndex.Month }, CultureInfo.InvariantCulture);
            var actualFacet = FacetSerializer.Serialize(actual[0]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacet, actualFacet[0].Value, "Facets are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get facets for year when publication title also available
        /// Expectation: Result should not be null and return facets
        /// </summary>
        [TestMethod]
        public void GetFacetsTestForSinglePublicationTitle()
        {
            //Arrange
            const string expectedFacet = "{\"CompID,UniqueUsers\":{\"type\":\"terms\",\"field\":\"CompID\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Year\":{\"type\":\"terms\",\"field\":\"Year\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Publisher\":{\"type\":\"terms\",\"field\":\"Publisher\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"DocumentSource\":{\"type\":\"terms\",\"field\":\"DocumentSource\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"UniqueUsers\":\"unique(UserID)\"}}}}}}}}}";

            //Act
            var type = new PrivateObject(_target);
            type.SetField("_isPublicationTitleAvailable", true);
            var actual = (List<ISolrFacet>)type.Invoke("GetFacets", new object[] { AppUsageIndex.Year }, CultureInfo.InvariantCulture);
            var actualFacet = FacetSerializer.Serialize(actual[0]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacet, actualFacet[0].Value, "Facets are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get facets for all departments
        /// Expectation: Result should not be null and return facets
        /// </summary>
        [TestMethod]
        public void GetFacetsTestForAllDepartments()
        {
            //Arrange
            const string expectedFacet = "{\"Department,UniqueUsers\":{\"type\":\"terms\",\"field\":\"Department\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Year\":{\"type\":\"terms\",\"field\":\"Year\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Publisher\":{\"type\":\"terms\",\"field\":\"Publisher\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"DocumentSource\":{\"type\":\"terms\",\"field\":\"DocumentSource\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"UniqueUsers\":\"unique(UserID)\"}}}}}}}}}";

            //Act
            var type = new PrivateObject(_target);
            type.SetField("_isDepartmentWiseFacetPeriod", true);
            var actual = (List<ISolrFacet>)type.Invoke("GetFacets", new object[] { AppUsageIndex.Year }, CultureInfo.InvariantCulture);
            var actualFacet = FacetSerializer.Serialize(actual[0]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacet, actualFacet[0].Value, "Facets are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get facets for week
        /// Expectation: Result should not be null and return facets for week
        /// </summary>
        [TestMethod]
        public void GetFacetsForWeekTest()
        {
            //Arrange
            const string expectedFacet = "{\"Year\":{\"type\":\"terms\",\"field\":\"Year\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Week\":{\"type\":\"terms\",\"field\":\"Week\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Publisher\":{\"type\":\"terms\",\"field\":\"Publisher\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"DocumentSource\":{\"type\":\"terms\",\"field\":\"DocumentSource\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"UniqueUsers\":\"unique(UserID)\"}}}}}}}}}";

            //Act
            var type = new PrivateObject(_target);
            var actual = (List<ISolrFacet>)type.Invoke("GetFacets", new object[] { AppUsageIndex.Week }, CultureInfo.InvariantCulture);
            var actualFacet = FacetSerializer.Serialize(actual[0]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacet, actualFacet[0].Value, "Facets are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get facets for quarter
        /// Expectation: Result should not be null and return facets for quarter
        /// </summary>
        [TestMethod]
        public void GetFacetsForQuarterTest()
        {
            //Arrange
            const string expectedFacet = "{\"Year\":{\"type\":\"terms\",\"field\":\"Year\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Quarter\":{\"type\":\"terms\",\"field\":\"Quarter\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Publisher\":{\"type\":\"terms\",\"field\":\"Publisher\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"DocumentSource\":{\"type\":\"terms\",\"field\":\"DocumentSource\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"UniqueUsers\":\"unique(UserID)\"}}}}}}}}}";

            //Act
            var type = new PrivateObject(_target);
            var actual = (List<ISolrFacet>)type.Invoke("GetFacets", new object[] { AppUsageIndex.Quarter }, CultureInfo.InvariantCulture);
            var actualFacet = FacetSerializer.Serialize(actual[0]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacet, actualFacet[0].Value);
        }

        /// <summary>
        /// Scenario: Test method for getting export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetSourceDataToExportTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockexportResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportCompanyData);

            //Act
            var actual = _target.GetExportDataForPublisher(ReportTestData.ExportRequest);

            //Assert
            Assert.IsNotNull(actual);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting export data return null
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetSourceDataToExportNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult()).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());

            //Act
            var actual = _target.GetExportDataForPublisher(ReportTestData.ExportRequest);

            //Assert
            Assert.IsNull(actual);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting export data where publication title is All
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetSourceDataToExportTestWithAllPublicationTitles()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockexportResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportData);

            //Act
            var actual = _target.GetExportDataForPublisher(ReportTestData.ExportRequestWithAllPublicationTitles);

            //Assert
            Assert.IsNotNull(actual);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting export data for all departments
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetSourceDataToExportTestForAllDepartments()
        {
            //Arrange
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.MonthlyResult).Returns(ReportTestData.Result);
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockexportResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportData);

            //Act
            var actual = _target.GetExportDataForPublisherWithAllDepartments(ReportTestData.ExportRequestForAllDepartments);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export week data for all departments
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetSourceDataToExportTestForWeekAllDepartments()
        {
            //Arrange
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.MonthlyResult).Returns(ReportTestData.Result);
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockexportResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportData);

            //Act
            var actual = _target.GetExportDataForPublisherWithAllDepartments(ReportTestData.ExportRequestForWeekAllDepartments);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data for all departments
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetSourceDataToExportDepartmentsTest()
        {
            //Arrange
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.MonthlyResult).Returns(ReportTestData.Result);
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockexportResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportDepartmentData);

            //Act
            var actual = _target.GetExportDataForPublisherWithAllDepartments(ReportTestData.ExportRequestForAllDepartments);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data for all departments
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetSourceDataToExportTestNullRecordForAllDepartments()
        {

            //Act
            var actual = _target.GetExportDataForPublisherWithAllDepartments(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data for all departments
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetSourceDataToExportTestForAllDepartmentsWithNullFacetRecord()
        {
            //Arrange
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.MonthlyResult).Returns(ReportTestData.Result);
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockexportResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportNullData);

            //Act
            var actual = _target.GetExportDataForPublisherWithAllDepartments(ReportTestData.ExportRequestForAllDepartments);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data where request is null
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetSourceDataToExportTestWithNullRequest()
        {

            //Act
            var actual = _target.GetExportDataForPublisher(ReportTestData.ExportNullRequest);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data with history log.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetSourceDataToExportWithHistoryLogTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            var request = ReportTestData.ExportRequest;
            request.SourceUsageReportRequest.UserId = 1;
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(ReportTestData.Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockexportResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportData);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetExportDataForPublisher(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(SourceUsageReportExportData.SourceUsageExportData);
            Assert.AreEqual(SourceUsageReportExportData.SourceUsageExportData.Count, actual.SourceUsageExportData.Count);
            Assert.IsNull(actual.ExportUserData);
            Assert.IsNull(actual.ExportViewData);
            Assert.IsNull(actual.ViewHeader);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(2, actualQueryBuilder.ShardParameters.Shards.Count);
            Assert.AreEqual(shardParameters, string.Join(",", actualQueryBuilder.ShardParameters));
            MockApplicationConfigurationManager.Verify();
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting export data for all departments with history log.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetSourceDataToExportTestForAllDepartmentsWithHistoryLogTest()
        {
            //Arrange
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            var request = ReportTestData.ExportRequestForAllDepartments;
            request.SourceUsageReportRequest.UserId = 1;
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.MonthlyResult).Returns(ReportTestData.Result);
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockexportResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportData);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetExportDataForPublisherWithAllDepartments(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(SourceUsageReportExportData.SourceUsageExportData);
            Assert.AreEqual(SourceUsageReportExportData.SourceUsageExportData.Count, actual.SourceUsageExportData.Count);
            Assert.IsNull(actual.ExportUserData);
            Assert.IsNull(actual.ExportViewData);
            Assert.IsNull(actual.ViewHeader);
        }

        /// <summary>
        /// Scenario: Test method for getting export monthly data where publication title is All
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetSourceDataToExportMonthlyTestWithAllPublicationTitles()
        {
            //Arrange
            var request = ReportTestData.ExportRequestWithAllPublicationTitles;
            request.SourceUsageReportRequest.ReportPeriod = AppUsageIndex.Month;
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockexportResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportData);

            //Act
            var actual = _target.GetExportDataForPublisher(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(SourceUsageReportExportData.SourceUsageExportData);
            Assert.AreEqual(SourceUsageReportExportData.SourceUsageExportData.Count, actual.SourceUsageExportData.Count);
            Assert.IsNull(actual.ExportUserData);
            Assert.IsNull(actual.ExportViewData);
            Assert.IsNull(actual.ViewHeader);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the source usage report export data.
        /// </summary>
        /// <value>
        /// The source usage report export data.
        /// </value>
        public static SourceUsageReportExportData SourceUsageReportExportData
        {
            get
            {
                return new SourceUsageReportExportData
                {
                    SourceUsageExportData = SolrPublisherData

                };
            }
        }

        /// <summary>
        /// Gets the source usage report export department data.
        /// </summary>
        /// <value>
        /// The source usage report export department data.
        /// </value>
        private static SourceUsageReportExportData SourceUsageReportExportDepartmentData => new SourceUsageReportExportData
        {
            SourceUsageExportData = SolrPublisherDepartmentData
        };

        /// <summary>
        /// Gets the source usage report export null data.
        /// </summary>
        /// <value>
        /// The source usage report export null data.
        /// </value>
        public static SourceUsageReportExportData SourceUsageReportExportNullData
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the solr publisher department data.
        /// </summary>
        /// <value>
        /// The solr publisher department data.
        /// </value>
        private static Dictionary<string, Dictionary<string, List<SourceReportExportData>>> SolrPublisherDepartmentData
        {
            get
            {
                var departmentData = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "2±BJU±ARUpdates", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "BJu±Europees vennootschapsrecht", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "1±Diverson±TestPublication", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    }
                };
                var departmentWishUniqueUsers = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "2±BJU±ARUpdates", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "1±Diverson±TestPublication", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "Wolters Kluwer±Gezondheidsrecht - druk: 3 - 2015", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    }
                };
                var yearlyData = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "BJu±Europees vennootschapsrecht", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "2±BJU±ARUpdates", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "Wolters Kluwer±Gezondheidsrecht - druk: 3 - 2015", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    }
                };
                var yearWishUniqueUsers = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "BJu±Europees vennootschapsrecht", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "2±BJU±ARUpdates", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "Wolters Kluwer±Gezondheidsrecht - druk: 3 - 2015", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "BJu±Commentaar Fiscaal Recht", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    }
                };
                const string separator = ",";
                var solrPublication = new Dictionary<string, Dictionary<string, List<SourceReportExportData>>>
                {
                    { AppUsageIndex.Year, yearlyData},
                    { string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.Year, separator, AppUsageIndex.UniqueUsers), yearWishUniqueUsers },
                    { AppUsageIndex.Department, departmentData},
                    { string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.Department, separator, AppUsageIndex.UniqueUsers), departmentWishUniqueUsers }
                };
                return solrPublication;
            }
        }

        /// <summary>
        /// Gets the solr publisher data.
        /// </summary>
        /// <value>
        /// The solr publisher data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        private static Dictionary<string, Dictionary<string, List<SourceReportExportData>>> SolrPublisherData
        {
            get
            {
                var yearlyData = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "BJu±Europees vennootschapsrecht", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "Wolters Kluwer±Gezondheidsrecht - druk: 3 - 2015", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    }
                };
                var yearWishUniqueUsers = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "BJu±Europees vennootschapsrecht", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "Wolters Kluwer±Gezondheidsrecht - druk: 3 - 2015", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    }
                };
                const string separator = ",";
                var solrPublication = new Dictionary<string, Dictionary<string, List<SourceReportExportData>>>{
                    { AppUsageIndex.Year, yearlyData},
                    { string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.Year, separator, AppUsageIndex.UniqueUsers), yearWishUniqueUsers }
                };
                return solrPublication;
            }
        }

        /// <summary>
        /// Gets the source usage report export company data.
        /// </summary>
        /// <value>
        /// The source usage report export company data.
        /// </value>
        private static SourceUsageReportExportData SourceUsageReportExportCompanyData => new SourceUsageReportExportData
        {
            SourceUsageExportData = SolrPublisherCompanyData
        };

        /// <summary>
        /// Gets the solr publisher company data.
        /// </summary>
        /// <value>
        /// The solr publisher company data.
        /// </value>
        private static Dictionary<string, Dictionary<string, List<SourceReportExportData>>> SolrPublisherCompanyData
        {
            get
            {
                var companyIdData = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "2±BJU±ARUpdates", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "1±Diverson±TestPublication", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    }
                };
                var companyIdWishUniqueUsers = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "2±BJU±ARUpdates", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "1±Diverson±TestPublication", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    }
                };
                var yearlyData = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "BJu±Europees vennootschapsrecht", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "Wolters Kluwer±Gezondheidsrecht - druk: 3 - 2015", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    }
                };
                var yearWishUniqueUsers = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "BJu±Europees vennootschapsrecht", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "Wolters Kluwer±Gezondheidsrecht - druk: 3 - 2015", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    }
                };
                const string separator = ",";
                var solrPublication = new Dictionary<string, Dictionary<string, List<SourceReportExportData>>>
                {
                    { AppUsageIndex.Year, yearlyData},
                    { string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.Year, separator, AppUsageIndex.UniqueUsers), yearWishUniqueUsers },
                    { AppUsageIndex.CompanyId, companyIdData},
                    { string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.CompanyId, separator, AppUsageIndex.UniqueUsers), companyIdWishUniqueUsers }
                };
                return solrPublication;
            }
        }
        #endregion
    }
}