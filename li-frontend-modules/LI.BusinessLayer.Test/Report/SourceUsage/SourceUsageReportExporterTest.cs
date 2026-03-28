using LI.BusinessLayer.Report.SourceUsage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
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
    /// Source usage report exporter test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SourceUsageReportExporterTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISourceUsageReportExporter _target;

        /// <summary>
        /// The mock query generator
        /// </summary>
        private Mock<IQueryGenerator> _mockQueryGenerator;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock source usage report export result parser
        /// </summary>
        private Mock<ISourceUsageReportExportResultParser> _mockSourceUsageReportExportResultParser;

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
            _mockSourceUsageReportExportResultParser = new Mock<ISourceUsageReportExportResultParser>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _target = new SourceUsageReportExporter("LI", _mockSolrSearcher.Object, _mockQueryGenerator.Object, _mockSourceUsageReportExportResultParser.Object, _mockAppUserRoleRepository.Object)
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
        /// Scenario: Test method for getting export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetSourceDataToExportTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSourceUsageReportExportResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData);

            //Act
            var actual = _target.GetExportDataForPublisher(ExportRequest);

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
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());

            //Act
            var actual = _target.GetExportDataForPublisher(ExportRequest);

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
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSourceUsageReportExportResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData);

            //Act
            var actual = _target.GetExportDataForPublisher(ExportRequestWithAllPublicationTitles);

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
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSourceUsageReportExportResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData);

            //Act
            var actual = _target.GetExportDataWithAllDepartments(ExportRequestForAllDepartments);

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
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSourceUsageReportExportResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData);

            //Act
            var actual = _target.GetExportDataWithAllDepartments(ExportRequestForWeekAllDepartments);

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
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSourceUsageReportExportResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDepartmentData);

            //Act
            var actual = _target.GetExportDataWithAllDepartments(ExportRequestForAllDepartments);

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
            var actual = _target.GetExportDataWithAllDepartments(null);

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
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSourceUsageReportExportResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportNullData);

            //Act
            var actual = _target.GetExportDataWithAllDepartments(ExportRequestForAllDepartments);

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
            var actual = _target.GetExportDataForPublisher(null);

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
            const string shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            var request = ExportRequest;
            request.SourceUsageReportRequest.UserId = 1;
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(ReportTestData.Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockSourceUsageReportExportResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData);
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
            const string shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            var request = ExportRequestForAllDepartments;
            request.SourceUsageReportRequest.UserId = 1;
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.MonthlyResult).Returns(ReportTestData.Result);
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockSourceUsageReportExportResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExport);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetExportDataWithAllDepartments(request);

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
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSourceUsageReportExportResultParser.Setup(x => x.ParseSourceUsage(It.IsAny<SolrResult>(), It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData);

            //Act
            var actual = _target.GetExportDataForPublisher(ExportMonthlyRequestWithAllPublicationTitles);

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
        /// Gets the export request.
        /// </summary>
        /// <value>
        /// The export request.
        /// </value>
        public static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportRequest => new Model.BusinessModel.Reports.SourceUsage.ExportRequest { SourceUsageReportRequest = SourceUsageReportRequest };

        /// <summary>
        /// Gets the export request with all publication titles.
        /// </summary>
        /// <value>
        /// The export request with all publication titles.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportRequestWithAllPublicationTitles => new Model.BusinessModel.Reports.SourceUsage.ExportRequest
        {
            SourceUsageReportRequest = SourceUsageReportRequestWithAllPublicationTitles,
            IsPublicationTitleAvailable = true,
            IsCompanySelected = false
        };

        /// <summary>
        /// Gets the export request for all departments.
        /// </summary>
        /// <value>
        /// The export request for all departments.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportRequestForAllDepartments => new Model.BusinessModel.Reports.SourceUsage.ExportRequest
        {
            SourceUsageReportRequest = SourceUsageReportRequestForAllDepartments,
            IsPublicationTitleAvailable = false,
            IsCompanySelected = true
        };

        /// <summary>
        /// Gets the export request for week all departments.
        /// </summary>
        /// <value>
        /// The export request for all week departments.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportRequestForWeekAllDepartments => new Model.BusinessModel.Reports.SourceUsage.ExportRequest
        {
            SourceUsageReportRequest = SourceUsageReportRequestForAllDepartment,
            IsPublicationTitleAvailable = false,
            IsCompanySelected = true
        };

        /// <summary>
        /// Gets the get source usage report request.
        /// </summary>
        /// <value>
        /// The get source usage report request.
        /// </value>
        public static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequest
        {
            get
            {
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime("05-04-2021", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("06-06-2022", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    SubSiteId = null
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        /// <summary>
        /// Gets the source usage report request for all departments.
        /// </summary>
        /// <value>
        /// The source usage report request for all departments.
        /// </value>
        public static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestForAllDepartments
        {
            get
            {
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime("05-04-2021", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("06-06-2022", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    SubSiteId = null
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                request.Publishers.Add("Wolters Kluwer");
                return request;
            }
        }

        /// <summary>
        /// Gets the source usage report request for all departments.
        /// </summary>
        /// <value>
        /// The source usage report request for all departments.
        /// </value>
        public static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestForAllDepartment
        {
            get
            {
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime("05-04-2021", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("06-06-2022", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Week,
                    SubSiteId = null
                };
                request.CompanyIds.AddRange(new List<int> { 1 });
                return request;
            }
        }

        /// <summary>
        /// Gets the source usage report request with all publication titles.
        /// </summary>
        /// <value>
        /// The source usage report request with all publication titles.
        /// </value>
        public static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestWithAllPublicationTitles
        {
            get
            {
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime("05-04-2021", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("06-06-2022", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    SubSiteId = null
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                request.Publishers.Add("Wolters Kluwer");
                request.PublicationTitles.Add("Gezondheidsrecht - druk: 3 - 2015");
                return request;
            }
        }

        /// <summary>
        /// Gets the source usage report export data.
        /// </summary>
        /// <value>
        /// The source usage report export data.
        /// </value>
        private static SourceUsageReportExportData SourceUsageReportExportData => new SourceUsageReportExportData
        {
            SourceUsageExportData = SolrPublisherData
        };

        /// <summary>
        /// Gets the source usage report export data.
        /// </summary>
        /// <value>
        /// The source usage report export data.
        /// </value>
        private static SourceUsageReportExportData SourceUsageReportExport => new SourceUsageReportExportData
        {
            SourceUsageExportData = SolrPublishersData
        };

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
        private static SourceUsageReportExportData SourceUsageReportExportNullData => null;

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
                var solrPublication = new Dictionary<string, Dictionary<string, List<SourceReportExportData>>>{
                    { AppUsageIndex.Year, yearlyData},
                    { string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.Year, separator, AppUsageIndex.UniqueUsers), yearWishUniqueUsers }
                };
                return solrPublication;
            }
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
        private static Dictionary<string, Dictionary<string, List<SourceReportExportData>>> SolrPublishersData
        {
            get
            {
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
                var departmentWishUniqueUsers = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "BJu±Gezondheidsrecht - druk: 3 - 20152", new List<SourceReportExportData>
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
                var solrPublication = new Dictionary<string, Dictionary<string, List<SourceReportExportData>>>{
                    { AppUsageIndex.Department, yearlyData},
                    { string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.Year, separator, AppUsageIndex.UniqueUsers), departmentWishUniqueUsers }
                };
                return solrPublication;
            }
        }

        /// <summary>
        /// Gets the export monthly request with all publication titles.
        /// </summary>
        /// <value>
        /// The export monthly request with all publication titles.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportMonthlyRequestWithAllPublicationTitles => new Model.BusinessModel.Reports.SourceUsage.ExportRequest
        {
            SourceUsageReportRequest = SourceUsageReportMonthlyRequestWithAllPublicationTitles,
            IsPublicationTitleAvailable = true,
            IsCompanySelected = false
        };

        /// <summary>
        /// Gets the source usage report monthly request with all publication titles.
        /// </summary>
        /// <value>
        /// The source usage report monthly request with all publication titles.
        /// </value>
        public static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportMonthlyRequestWithAllPublicationTitles
        {
            get
            {
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime("05-04-2021", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("06-06-2022", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Month,
                    SubSiteId = null
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                request.Publishers.Add("Wolters Kluwer");
                request.PublicationTitles.Add("Gezondheidsrecht - druk: 3 - 2015");
                return request;
            }
        }
        #endregion
    }
}
