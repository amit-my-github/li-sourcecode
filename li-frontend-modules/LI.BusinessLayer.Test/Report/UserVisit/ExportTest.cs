using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.UserVisit;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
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
using Export = LI.BusinessLayer.Report.UserVisit.Export;
using IQueryGenerator = LI.BusinessLayer.Report.UserVisit.IQueryGenerator;

namespace LI.BusinessLayer.Test.Report.UserVisit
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
        private Mock<IExportUserVisitResultParser> _mockexportResultParser;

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
            _mockexportResultParser = new Mock<IExportUserVisitResultParser>();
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
            const string expectedFacet = "{\"Year\":{\"type\":\"terms\",\"field\":\"Year\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Month\":{\"type\":\"terms\",\"field\":\"Month\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"CustomerSegment\":{\"type\":\"terms\",\"field\":\"CustomerSegment\",\"limit\":-1,\"mincount\":1,\"missing\":true,\"sort\":{\"index\":\"asc\"},\"facet\":{\"UniqueUsers\":\"unique(UserID)\"}}}}}}}";
            const string expectedYearFacet = "{\"Year,UniqueUsers\":{\"type\":\"terms\",\"field\":\"Year\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"CustomerSegment\":{\"type\":\"terms\",\"field\":\"CustomerSegment\",\"limit\":-1,\"mincount\":1,\"missing\":true,\"sort\":{\"index\":\"asc\"},\"facet\":{\"UniqueUsers\":\"unique(UserID)\"}}}}}";

            //Act
            var type = new PrivateObject(_target);
            var actual = (List<ISolrFacet>)type.Invoke("GetFacets", new object[] { true }, CultureInfo.InvariantCulture);
            var actualFacet = FacetSerializer.Serialize(actual[0]);
            var actualYearFacet = FacetSerializer.Serialize(actual[1]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacet, actualFacet[0].Value, "Facets are not equal");
            Assert.AreEqual(expectedYearFacet, actualYearFacet[0].Value, "Year Facets are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get facets for all departments
        /// Expectation: Result should not be null and return facets
        /// </summary>
        [TestMethod]
        public void GetFacetsTestForAllDepartments()
        {
            //Arrange
            const string expectedFacet = " {\"Year\":{\"type\":\"terms\",\"field\":\"Year\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Month\":{\"type\":\"terms\",\"field\":\"Month\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"CustomerSegment\":{\"type\":\"terms\",\"field\":\"CustomerSegment\",\"limit\":-1,\"mincount\":1,\"missing\":true,\"sort\":{\"index\":\"asc\"},\"facet\":{\"UniqueUsers\":\"unique(UserID)\"}}}}}}}]}";
            const string expectedYearFacet = "{\"Department,UniqueUsers\":{\"type\":\"terms\",\"field\":\"Department\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Year\":{\"type\":\"terms\",\"field\":\"Year\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"CustomerSegment\":{\"type\":\"terms\",\"field\":\"CustomerSegment\",\"limit\":-1,\"mincount\":1,\"missing\":true,\"sort\":{\"index\":\"asc\"},\"facet\":{\"UniqueUsers\":\"unique(UserID)\"}}}}}}}";

            //Act
            var type = new PrivateObject(_target);
            var actual = (List<ISolrFacet>)type.Invoke("GetFacets", new object[] { true }, CultureInfo.InvariantCulture);
            var actualFacet = FacetSerializer.Serialize(actual[0]);
            var actualYearFacet = FacetSerializer.Serialize(actual[1]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(expectedFacet, actualFacet[0].Value, "Facets are not equal");
            Assert.IsNotNull(expectedYearFacet, actualYearFacet[0].Value, "Year Facets are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get facets for week
        /// Expectation: Result should not be null and return facets for week
        /// </summary>
        [TestMethod]
        public void GetFacetsForWeekTest()
        {
            //Arrange
            const string expectedFacet = "{\"Year\":{\"type\":\"terms\",\"field\":\"Year\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Week\":{\"type\":\"terms\",\"field\":\"Week\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"CustomerSegment\":{\"type\":\"terms\",\"field\":\"CustomerSegment\",\"limit\":-1,\"mincount\":1,\"missing\":true,\"sort\":{\"index\":\"asc\"},\"facet\":{\"UniqueUsers\":\"unique(UserID)\"}}}}}}}";

            //Act
            var type = new PrivateObject(_target);
            var actual = (List<ISolrFacet>)type.Invoke("GetFacets", new object[] { false }, CultureInfo.InvariantCulture);
            var actualFacet = FacetSerializer.Serialize(actual[0]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacet, actualFacet[0].Value, "Facets are not equal");
        }

        /// <summary>
        /// Scenario: Test method for getting export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetUserDataToExportTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<UserVisitReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockexportResultParser.Setup(x => x.ParseVisitUsage(It.IsAny<SolrResult>(), It.IsAny<ExportRequest>())).Returns(UserVisitReportExportData);

            //Act
            var actual = _target.GetExportDataForSegment(ReportTestData.ExportUserRequest);

            //Assert
            Assert.IsNotNull(actual);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting export data return null
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetUserDataToExportNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult()).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<UserVisitReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());

            //Act
            var actual = _target.GetExportDataForSegment(ReportTestData.ExportUserRequest);

            //Assert
            Assert.IsNull(actual);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting export data for all departments
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetUserDataToExportTestForAllDepartments()
        {
            //Arrange
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.MonthlyResult).Returns(ReportTestData.Result);
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<UserVisitReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockexportResultParser.Setup(x => x.ParseVisitUsage(It.IsAny<SolrResult>(), It.IsAny<ExportRequest>())).Returns(UserVisitReportExportData);

            //Act
            var actual = _target.GetExportDataForSegmentWithAllDepartments(ReportTestData.ExportUserRequestForAllDepartments);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data for all departments
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetUserDataToExportWeeklyTestForAllDepartments()
        {
            //Arrange
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.MonthlyResult).Returns(ReportTestData.Result);
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<UserVisitReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockexportResultParser.Setup(x => x.ParseVisitUsage(It.IsAny<SolrResult>(), It.IsAny<ExportRequest>())).Returns(UserVisitReportExportData);

            //Act
            var actual = _target.GetExportDataForSegmentWithAllDepartments(ReportTestData.ExportWeekExportRequestForAllDepartments);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data for all departments
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetUserDataTestForAllDepartments()
        {
            //Arrange
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.MonthlyResult).Returns(ReportTestData.Result);
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<UserVisitReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockexportResultParser.Setup(x => x.ParseVisitUsage(It.IsAny<SolrResult>(), It.IsAny<ExportRequest>())).Returns(UserVisitsReportExportData);

            //Act
            var actual = _target.GetExportDataForSegmentWithAllDepartments(ReportTestData.ExportUserRequestForAllDepartments);

            //Assert
            Assert.IsNotNull(actual);
        }


        /// <summary>
        /// Scenario: Test method for getting export data for all departments
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetUserDataToExportTestNullRecordForAllDepartments()
        {

            //Act
            var actual = _target.GetExportDataForSegmentWithAllDepartments(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data for all departments
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetUserDataToExportTestForAllDepartmentsWithNullFacetRecord()
        {
            //Arrange
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.MonthlyResult).Returns(ReportTestData.Result);
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<UserVisitReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockexportResultParser.Setup(x => x.ParseVisitUsage(It.IsAny<SolrResult>(), It.IsAny<ExportRequest>())).Returns(UserVisitReportExportNullData);

            //Act
            var actual = _target.GetExportDataForSegmentWithAllDepartments(ReportTestData.ExportUserRequestForAllDepartments);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data for all departments null search result
        /// Expectation: Result should be null and should not return data for export
        /// </summary>
        [TestMethod]
        public void GetUserDataToExportNullSearchAllDepartmentsTest()
        {
            //Arrange
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<UserVisitReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockexportResultParser.Setup(x => x.ParseVisitUsage(It.IsAny<SolrResult>(), It.IsAny<ExportRequest>())).Returns(UserVisitReportExportNullData);

            //Act
            var actual = _target.GetExportDataForSegmentWithAllDepartments(ReportTestData.ExportUserRequestForAllDepartments);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data where request is null
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetUserDataToExportTestWithNullRequest()
        {

            //Act
            var actual = _target.GetExportDataForSegment(ReportTestData.ExportNullUserRequest);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data with history log data.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetUserDataToExportWithHistoryLogTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            var request = ReportTestData.ExportUserRequest;
            request.UserVisitReportRequest.UserId = 1;
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(ReportTestData.Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<UserVisitReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockexportResultParser.Setup(x => x.ParseVisitUsage(It.IsAny<SolrResult>(), It.IsAny<ExportRequest>())).Returns(UserVisitReportExportData);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetExportDataForSegment(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.UserVisitExportData.HasItem());
            Assert.IsFalse(actual.YearViewHeader.HasItem());
            Assert.IsFalse(actual.ExportMonthlyUserData.HasItem());
            Assert.IsFalse(actual.ExportMonthlyViewData.HasItem());
            Assert.IsFalse(actual.ExportWeeklyUserData.HasItem());
            Assert.IsFalse(actual.ExportWeeklyViewData.HasItem());
            Assert.IsFalse(actual.ExportYearlyUserData.HasItem());
            Assert.IsFalse(actual.ExportYearlyViewData.HasItem());
            Assert.IsFalse(actual.MonthOrWeekViewHeader.HasItem());
            Assert.AreEqual(3, actual.UserVisitExportData.Count);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(2, actualQueryBuilder.ShardParameters.Shards.Count);
            Assert.AreEqual(shardParameters, string.Join(",", actualQueryBuilder.ShardParameters));
            MockApplicationConfigurationManager.Verify();
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting export data for all departments with history log data.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetUserDataToExportTestForAllDepartmentsWithHistoryLogTest()
        {
            //Arrange
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            var request = ReportTestData.ExportUserRequestForAllDepartments;
            request.UserVisitReportRequest.UserId = 1;
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.MonthlyResult).Returns(ReportTestData.Result);
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<UserVisitReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockexportResultParser.Setup(x => x.ParseVisitUsage(It.IsAny<SolrResult>(), It.IsAny<ExportRequest>())).Returns(UserVisitReportExportData);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetExportDataForSegmentWithAllDepartments(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.UserVisitExportData.HasItem());
            Assert.IsFalse(actual.YearViewHeader.HasItem());
            Assert.IsFalse(actual.ExportMonthlyUserData.HasItem());
            Assert.IsFalse(actual.ExportMonthlyViewData.HasItem());
            Assert.IsFalse(actual.ExportWeeklyUserData.HasItem());
            Assert.IsFalse(actual.ExportWeeklyViewData.HasItem());
            Assert.IsFalse(actual.ExportYearlyUserData.HasItem());
            Assert.IsFalse(actual.ExportYearlyViewData.HasItem());
            Assert.IsFalse(actual.MonthOrWeekViewHeader.HasItem());
            Assert.AreEqual(3, actual.UserVisitExportData.Count);
        }

        /// <summary>
        /// Gets the user visit report export data.
        /// </summary>
        /// <value>
        /// The user visit report export data.
        /// </value>
        public static UserVisitReportExportData UserVisitReportExportData
        {
            get
            {
                return new UserVisitReportExportData
                {
                    UserVisitExportData = SolrSegmentData

                };
            }
        }

        /// <summary>
        /// Gets the user visit report export data.
        /// </summary>
        /// <value>
        /// The user visit report export data.
        /// </value>
        public static UserVisitReportExportData UserVisitsReportExportData
        {
            get
            {
                return new UserVisitReportExportData
                {
                    UserVisitExportData = SolrSegmentsData

                };
            }
        }

        /// <summary>
        /// Gets the user visit report export null data.
        /// </summary>
        /// <value>
        /// The user visit report export null data.
        /// </value>
        public static UserVisitReportExportData UserVisitReportExportNullData
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the solr segment data.
        /// </summary>
        /// <value>
        /// The solr segment data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static List<Dictionary<string, List<VisitReportExportData>>> SolrSegmentData
        {
            get
            {
                return new List<Dictionary<string, List<VisitReportExportData>>>
                    {
                        new Dictionary<string, List<VisitReportExportData>>
                            {
                                {
                                    "Segment12", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                        }
                                },
                                {
                                    "Segment2", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                        }
                                }
                            },
                            new Dictionary<string, List<VisitReportExportData>>
                            {
                                {
                                    "Segment12", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                        }
                                },
                                {
                                    "Segment2", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                        }
                                }
                            },
                             new Dictionary<string, List<VisitReportExportData>>
                            {
                                {
                                    "-geen-", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                        }
                                },
                                {
                                    "Segment2", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                        }
                                }
                            }
                    };
            }
        }

        /// <summary>
        /// Gets the solr segment data.
        /// </summary>
        /// <value>
        /// The solr segment data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static List<Dictionary<string, List<VisitReportExportData>>> SolrSegmentsData
        {
            get
            {
                return new List<Dictionary<string, List<VisitReportExportData>>>
                    {
                        new Dictionary<string, List<VisitReportExportData>>
                            {
                                {
                                    "Segment12", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                        }
                                },
                                {
                                    "Segment2", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                        }
                                }
                            },
                            new Dictionary<string, List<VisitReportExportData>>
                            {
                                {
                                    "Segment12", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                        }
                                },
                                {
                                    "Segment2", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                        }
                                }
                            },
                             new Dictionary<string, List<VisitReportExportData>>
                            {
                                {
                                    "-geen-", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                        }
                                },
                                {
                                    "Segment2", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                        }
                                }
                            }
                             ,  new Dictionary<string, List<VisitReportExportData>>
                             {
                                 {
                                     "Segment12", new List<VisitReportExportData>
                                     {
                                         new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                         new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                     }
                                 },
                                 {
                                     "Segment13", new List<VisitReportExportData>
                                     {
                                         new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                         new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                     }
                                 }
                             }

                    };
            }
        }

        #endregion

    }
}
