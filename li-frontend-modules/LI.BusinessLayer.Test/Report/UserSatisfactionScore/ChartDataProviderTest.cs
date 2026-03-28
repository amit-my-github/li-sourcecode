using LI.BusinessLayer.Company;
using LI.BusinessLayer.Report.UserSatisfactionScore;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Data.Repository.Nps;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.UserSatisfactionScore;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Report.UserSatisfactionScore
{
    /// <summary>
    /// Chart data provider test class
    /// </summary>
    [TestClass]
    public class ChartDataProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IChartDataProvider _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock report unit of work
        /// </summary>
        private Mock<IReportUnitOfWork> _mockReportUnitOfWork;

        /// <summary>
        /// The mock result parser
        /// </summary>
        private Mock<IResultParser> _mockResultParser;

        /// <summary>
        /// The mock nps feedback campaign statistic repository
        /// </summary>
        private Mock<INpsFeedbackCampaignStatisticRepository> _mockNpsFeedbackCampaignStatisticRepository;

        /// <summary>
        /// The mock company list provider
        /// </summary>
        private Mock<ICompanyListProvider> _mockCompanyListProvider;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockReportUnitOfWork = new Mock<IReportUnitOfWork>();
            _mockResultParser = new Mock<IResultParser>();
            _mockNpsFeedbackCampaignStatisticRepository = new Mock<INpsFeedbackCampaignStatisticRepository>();
            _mockCompanyListProvider = new Mock<ICompanyListProvider>();
            _target = new ChartDataProvider(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object, _mockReportUnitOfWork.Object, _mockResultParser.Object, _mockNpsFeedbackCampaignStatisticRepository.Object, _mockCompanyListProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test GetChartData method with null request.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void GetChartDataNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Verifiable();

            //Act
            var actual = _target.GetChartData(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Charts.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test GetChartData method.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void GetChartDataTest()
        {
            //Arrange
            _mockReportUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns("localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(GetSolrResult);
            _mockResultParser.Setup(x => x.ParseReportResult(It.IsAny<SolrResult>(), It.IsAny<UserSatisfactionScoreReportRequest>())).Returns(UserSatisfactionScoreData());

            //Act
            var actual = _target.GetChartData(UserSatisfactionScoreReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Charts.Count);
            Assert.AreEqual(1, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test GetChartData method compare with nps score.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void GetChartDataWithNpsScoreTest()
        {
            //Arrange
            _mockReportUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns("localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(GetSolrResult);
            _mockResultParser.Setup(x => x.ParseReportResult(It.IsAny<SolrResult>(), It.IsAny<UserSatisfactionScoreReportRequest>())).Returns(UserSatisfactionScoreCompareWithNpsData());
            _mockNpsFeedbackCampaignStatisticRepository.Setup(x => x.GetNpsScoreChartData(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(GetNpsScoreChartData);

            //Act
            var actual = _target.GetChartData(UserSatisfactionScoreReportNpsOptionRequest());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Charts.Count);
            Assert.AreEqual(1, actual.Years.Count);
            Assert.AreEqual(16, actual.NpsScoreData.Count);
            Assert.AreEqual("2023-1", actual.NpsScoreData.ElementAt(0).Name);
            Assert.AreEqual(100, actual.NpsScoreData.ElementAt(0).Count);
        }

        /// <summary>
        /// Scenario: Test GetChartData method with previous year data.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void GetChartDataCompareWithPreviousYearTest()
        {
            //Arrange
            _mockReportUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns("localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(GetSolrResult);
            _mockResultParser.Setup(x => x.ParseReportResult(It.IsAny<SolrResult>(), It.IsAny<UserSatisfactionScoreReportRequest>())).Returns(UserSatisfactionScoreCompareWithPreviousYear());
            _mockReportUnitOfWork.Setup(x => x.CustomerSegmentUnitRepository.GetCustomerSegmentUnitNames(It.IsAny<ICollection<long>>())).Returns(new List<string> { "Legal" });

            //Act
            var actual = _target.GetChartData(CompareWithPreviousYearRequest());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Charts.Count);
            Assert.AreEqual(3, actual.PreviousYearChartData.Count);
            Assert.AreEqual(2, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test GetChartData method yearly data.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void GetChartDataWithNpsScoreYearlyTest()
        {
            //Arrange
            _mockReportUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns("localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(GetSolrResult);
            _mockResultParser.Setup(x => x.ParseReportResult(It.IsAny<SolrResult>(), It.IsAny<UserSatisfactionScoreReportRequest>())).Returns(UserSatisfactionScoreCompareWithNpsData());
            _mockNpsFeedbackCampaignStatisticRepository.Setup(x => x.GetNpsScoreChartData(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(GetNpsScoreChartData);
            _mockCompanyListProvider.Setup(x => x.GetCompanyIdsByCustomerSegmentIds(It.IsAny<ICollection<long>>())).Returns(new List<int> { 1 });
            _mockReportUnitOfWork.Setup(x => x.CustomerSegmentRepository.GetCustomerSegmentNames(It.IsAny<ICollection<long>>())).Returns(new List<string> { "Law Large" });

            //Act
            var actual = _target.GetChartData(UserSatisfactionScoreReportNpsOptionYearRequest());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Charts.Count);
            Assert.AreEqual(1, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test GetChartData method with week report period.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void GetChartDataWithNpsScoreWeekTest()
        {
            //Arrange
            _mockReportUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns("localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(GetSolrResult);
            _mockResultParser.Setup(x => x.ParseReportResult(It.IsAny<SolrResult>(), It.IsAny<UserSatisfactionScoreReportRequest>())).Returns(UserSatisfactionScoreCompareWithNpsData());
            _mockNpsFeedbackCampaignStatisticRepository.Setup(x => x.GetNpsScoreChartData(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(GetNpsScoreChartData);

            //Act
            var actual = _target.GetChartData(UserSatisfactionScoreReportNpsOptionWeekRequest());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Charts.Count);
            Assert.AreEqual(1, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test GetChartData method.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void GetChartDataWithNpsScoreOptionTest()
        {
            //Arrange
            _mockReportUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns("localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(GetSolrResult);
            _mockResultParser.Setup(x => x.ParseReportResult(It.IsAny<SolrResult>(), It.IsAny<UserSatisfactionScoreReportRequest>())).Returns(UserSatisfactionScoreCompareWithNpsData());
            _mockNpsFeedbackCampaignStatisticRepository.Setup(x => x.GetNpsScoreChartData(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });
            _mockCompanyListProvider.Setup(x => x.GetCompanyIdsByCustomerSegmentUnitIds(It.IsAny<ICollection<long>>())).Returns(new List<int> { 2 });
            _mockReportUnitOfWork.Setup(x => x.CustomerSegmentUnitRepository.GetCustomerSegmentUnitNames(It.IsAny<ICollection<long>>())).Returns(new List<string> { "Legal" });

            //Act
            var actual = _target.GetChartData(UserSatisfactionScoreReportNpsScoreRequest());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Charts.Count);
            Assert.AreEqual(1, actual.Years.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the user satisfaction score report request.
        /// </summary>
        /// <value>
        /// The user satisfaction score report request.
        /// </value>
        private static UserSatisfactionScoreReportRequest UserSatisfactionScoreReportRequest =>
            new UserSatisfactionScoreReportRequest
            {
                ReportOption = SearchReportGroup.CurrentPeriod,
                ReportPeriod = ReportPeriod.Week,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };

        /// <summary>
        /// Users the satisfaction score report NPS option request.
        /// </summary>
        /// <returns>
        /// Returns User satisfaction score report request
        /// </returns>
        private static UserSatisfactionScoreReportRequest UserSatisfactionScoreReportNpsOptionRequest()
        {
            var userSatisfactionScoreReportRequest = new UserSatisfactionScoreReportRequest
            {
                ReportOption = SearchReportGroup.NpsScore,
                ReportPeriod = ReportPeriod.Month,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };
            userSatisfactionScoreReportRequest.CompanyIds.Add(1);
            return userSatisfactionScoreReportRequest;
        }

        /// <summary>
        /// Users the satisfaction score report NPS score request.
        /// </summary>
        /// <returns>
        /// Returns User satisfaction score report request
        /// </returns>
        private static UserSatisfactionScoreReportRequest UserSatisfactionScoreReportNpsScoreRequest()
        {
            var userSatisfactionScoreReportRequest = new UserSatisfactionScoreReportRequest
            {
                ReportOption = SearchReportGroup.NpsScore,
                ReportPeriod = ReportPeriod.Quarter,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };
            userSatisfactionScoreReportRequest.CustomerSegmentUnitIds.Add(1);
            return userSatisfactionScoreReportRequest;
        }

        /// <summary>
        /// Users the satisfaction score report NPS option year request.
        /// </summary>
        /// <returns>
        /// Returns User satisfaction score report request
        /// </returns>
        private static UserSatisfactionScoreReportRequest UserSatisfactionScoreReportNpsOptionYearRequest()
        {
            var userSatisfactionScoreReportRequest = new UserSatisfactionScoreReportRequest
            {
                ReportOption = SearchReportGroup.NpsScore,
                ReportPeriod = ReportPeriod.Year,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };
            userSatisfactionScoreReportRequest.CustomerSegmentIds.Add(1);
            return userSatisfactionScoreReportRequest;
        }

        /// <summary>
        /// Users the satisfaction score report NPS option week request.
        /// </summary>
        /// <returns>
        /// Returns User satisfaction score report request
        /// </returns>
        private static UserSatisfactionScoreReportRequest UserSatisfactionScoreReportNpsOptionWeekRequest()
        {
            var userSatisfactionScoreReportRequest = new UserSatisfactionScoreReportRequest
            {
                ReportOption = SearchReportGroup.NpsScore,
                ReportPeriod = ReportPeriod.Week,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };
            return userSatisfactionScoreReportRequest;
        }

        /// <summary>
        /// Compares the with previous year request.
        /// </summary>
        /// <returns>
        /// Returns User satisfaction score report request
        /// </returns>
        private static UserSatisfactionScoreReportRequest CompareWithPreviousYearRequest()
        {
            var userSatisfactionScoreReportRequest = new UserSatisfactionScoreReportRequest
            {
                ReportOption = SearchReportGroup.PreviousYear,
                ReportPeriod = ReportPeriod.Quarter,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };
            userSatisfactionScoreReportRequest.CustomerSegmentUnitIds.Add(1);
            return userSatisfactionScoreReportRequest;
        }

        /// <summary>
        /// Gets the get solr result.
        /// </summary>
        /// <value>
        /// The get solr result.
        /// </value>
        public static SolrResult GetSolrResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 37,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year", new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 10406, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.AverageSatisfactionScore,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {HasSubFacets = false, SubFacets = null, Value = "1135.3724094620054"},
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 986
                                            }
                                        }
                                    },
                                    Value = "2021"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 2
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Users the satisfaction score data.
        /// </summary>
        /// <returns>
        /// Returns User satisfaction score data
        /// </returns>
        private static UserSatisfactionScoreData UserSatisfactionScoreData()
        {
            var userSatisfactionScoreReportData = new UserSatisfactionScoreData();
            userSatisfactionScoreReportData.Charts.AddRange(ChartData);
            userSatisfactionScoreReportData.Years.AddRange(Year);
            return userSatisfactionScoreReportData;
        }

        /// <summary>
        /// Users the satisfaction score compare with NPS data.
        /// </summary>
        /// <returns>
        /// Returns User satisfaction score data
        /// </returns>
        private static UserSatisfactionScoreData UserSatisfactionScoreCompareWithNpsData()
        {
            var userSatisfactionScoreReportData = new UserSatisfactionScoreData();
            userSatisfactionScoreReportData.Charts.AddRange(ChartData);
            userSatisfactionScoreReportData.NpsScoreData.AddRange(NpsScoreData);
            userSatisfactionScoreReportData.Years.AddRange(Year);
            return userSatisfactionScoreReportData;
        }

        /// <summary>
        /// Users the satisfaction score compare with previous year.
        /// </summary>
        /// <returns>
        /// Returns User satisfaction score data
        /// </returns>
        private static UserSatisfactionScoreData UserSatisfactionScoreCompareWithPreviousYear()
        {
            var userSatisfactionScoreReportData = new UserSatisfactionScoreData();
            userSatisfactionScoreReportData.Charts.AddRange(ChartData);
            userSatisfactionScoreReportData.PreviousYearChartData.AddRange(PreviousYearChartData);
            userSatisfactionScoreReportData.Years.AddRange(Years);
            return userSatisfactionScoreReportData;
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        private static ICollection<ChartData> ChartData => new List<ChartData>
        {
            new ChartData{Name = "2023-01", Count = 12},
            new ChartData{Name = "2023-02", Count = 22},
            new ChartData{Name = "2023-03", Count = 32},
        };

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        private static ICollection<ChartData> PreviousYearChartData => new List<ChartData>
        {
            new ChartData{Name = "2022-01", Count = 15},
            new ChartData{Name = "2022-02", Count = 20},
            new ChartData{Name = "2022-03", Count = 40},
        };

        /// <summary>
        /// Gets the NPS score data.
        /// </summary>
        /// <value>
        /// The NPS score data.
        /// </value>
        private static ICollection<ChartData> NpsScoreData => new List<ChartData>
        {
            new ChartData{Name = "2023-1", Count = 100},
            new ChartData{Name = "2023-2", Count = 50},
            new ChartData{Name = "2023-3", Count = -100},
        };

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static ICollection<string> Year
        {
            get
            {
                return new List<string>
                {
                    "2023"
                };
            }
        }

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static ICollection<string> Years
        {
            get
            {
                return new List<string>
                {
                    "2023","2022"
                };
            }
        }

        /// <summary>
        /// Gets the get NPS score chart data.
        /// </summary>
        /// <value>
        /// The get NPS score chart data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetNpsScoreChartData
        {
            get
            {
                var npsScoreChartData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();
                dataTable.Columns.Add("ReportPeriod", typeof(string));
                dataTable.Columns.Add("Promoters", typeof(int));
                dataTable.Columns.Add("Detractors", typeof(int));
                dataTable.Columns.Add("Passives", typeof(int));
                dataTable.Columns.Add("Impressions", typeof(int));
                dataTable.Columns.Add("Responses", typeof(int));
                var dataRow = dataTable.NewRow();
                dataRow["ReportPeriod"] = "2023-1";
                dataRow["Promoters"] = 8;
                dataRow["Detractors"] = 6;
                dataRow["Passives"] = 15;
                dataRow["Impressions"] = 294;
                dataRow["Responses"] = 29;
                dataTable.Rows.Add(dataRow);
                var dataRow1 = dataTable.NewRow();
                dataRow1["ReportPeriod"] = "2023-2";
                dataRow1["Promoters"] = 8;
                dataRow1["Detractors"] = 6;
                dataRow1["Passives"] = 15;
                dataRow1["Impressions"] = 294;
                dataRow1["Responses"] = 29;
                dataTable.Rows.Add(dataRow1);
                var dataRow2 = dataTable.NewRow();
                dataRow2["ReportPeriod"] = "2023-3";
                dataRow2["Promoters"] = 8;
                dataRow2["Detractors"] = 6;
                dataRow2["Passives"] = 15;
                dataRow2["Impressions"] = 294;
                dataRow2["Responses"] = 29;
                dataTable.Rows.Add(dataRow2);
                npsScoreChartData.Tables.Add(dataTable);
                return npsScoreChartData;
            }
        }

        #endregion
    }
}
