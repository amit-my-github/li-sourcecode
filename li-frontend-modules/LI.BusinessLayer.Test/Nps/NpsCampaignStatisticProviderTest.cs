using LI.BusinessLayer.Company;
using LI.BusinessLayer.Nps;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Nps;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Nps;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Nps
{
    /// <summary>
    /// Nps campaign statistic provider test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    [TestClass]
    public class NpsCampaignStatisticProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INpsCampaignStatisticProvider _target;

        /// <summary>
        /// The mock Nps campaign statistic repository
        /// </summary>
        private Mock<INpsFeedbackCampaignStatisticRepository> _mockNpsCampaignStatisticRepository;

        /// <summary>
        /// The mock company list provider
        /// </summary>
        private Mock<ICompanyListProvider> _mockCompanyListProvider;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the content of the text.
        /// </summary>
        /// <value>
        /// The content of the text.
        /// </value>
        public TextContent TextContent { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockNpsCampaignStatisticRepository = new Mock<INpsFeedbackCampaignStatisticRepository>();
            _mockCompanyListProvider = new Mock<ICompanyListProvider>();
            _target = new NpsCampaignStatisticProvider(SubSiteCode.LegalIntelligence, _mockNpsCampaignStatisticRepository.Object, _mockCompanyListProvider.Object) { UiCultureCode = CultureCode.DutchNetherlands };
        }

        /// <summary>
        ///  Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test "GetNetPromoterScoreChartData" method for get month wise the NPS data to represent chart.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNetPromoterScoreChartsDataTest()
        {
            //Arrange
            var companyIds = new List<int> { 12 };
            var startDate = new DateTime(2019, 10, 08, 00, 00, 00);
            var endDate = new DateTime(2019, 11, 09, 00, 00, 00);
            _mockNpsCampaignStatisticRepository.Setup(x => x.GetNetPromoterScoreChartData(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(NetPromoterScoreChartsResponseData);

            //Act
            var actual = _target.GetNetPromoterScoreChartData(startDate, endDate, companyIds, "2019-10");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(NetPromoterScoreChartsResponseData.Tables[0].Rows.Count, actual.Tables[0].Rows.Count);
            Assert.AreEqual(NetPromoterScoreChartsResponseData.Tables[0].Rows[0]["ReportPeriod"], actual.Tables[0].Rows[0]["ReportPeriod"]);
            Assert.AreEqual(NetPromoterScoreChartsResponseData.Tables[0].Rows[0]["Promoters"], actual.Tables[0].Rows[0]["Promoters"]);
            Assert.AreEqual(NetPromoterScoreChartsResponseData.Tables[0].Rows[0]["Detractors"], actual.Tables[0].Rows[0]["Detractors"]);
            Assert.AreEqual(NetPromoterScoreChartsResponseData.Tables[0].Rows[0]["Passives"], actual.Tables[0].Rows[0]["Passives"]);
            Assert.AreEqual(NetPromoterScoreChartsResponseData.Tables[0].Rows[0]["Impressions"], actual.Tables[0].Rows[0]["Impressions"]);
            Assert.AreEqual(NetPromoterScoreChartsResponseData.Tables[0].Rows[0]["Responses"], actual.Tables[0].Rows[0]["Responses"]);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void GetCompanyNetPromoterScoreNullTest()
        {
            //Act
            var actual = _target.GetCompanyNetPromoterScore(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetCompanyNetPromoterScore" method for the company net promoter score details.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetCompanyNetPromoterScoresTest()
        {
            //Arrange
            var request = new NpsDashboardRequest
            {
                CompanyId = 12,
                StartDate = new DateTime(2019, 10, 08, 00, 00, 00),
                EndDate = new DateTime(2019, 11, 09, 00, 00, 00)
            };
            _mockNpsCampaignStatisticRepository.Setup(x => x.GetCompanyNetPromoterScore(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>())).Returns(CompanyNetPromoterScoreData);

            //Act
            var actual = _target.GetCompanyNetPromoterScore(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(CompanyNetPromoterScoreData.Tables[0].Rows.Count, actual.Tables[0].Rows.Count);
            Assert.AreEqual(CompanyNetPromoterScoreData.Tables[0].Rows[0]["Promoters"], actual.Tables[0].Rows[0]["Promoters"]);
            Assert.AreEqual(CompanyNetPromoterScoreData.Tables[0].Rows[0]["Detractors"], actual.Tables[0].Rows[0]["Detractors"]);
            Assert.AreEqual(CompanyNetPromoterScoreData.Tables[0].Rows[0]["Passives"], actual.Tables[0].Rows[0]["Passives"]);
            Assert.AreEqual(CompanyNetPromoterScoreData.Tables[0].Rows[0]["Impressions"], actual.Tables[0].Rows[0]["Impressions"]);
            Assert.AreEqual(CompanyNetPromoterScoreData.Tables[0].Rows[0]["Responses"], actual.Tables[0].Rows[0]["Responses"]);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void GetGeneralStatisticsNullTest()
        {
            //Act
            var actual = _target.GetGeneralStatistics(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetGeneralStatistics" method for get the general NPS statistics from the database.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetGeneralStatisticsTest()
        {
            //Arrange
            _mockNpsCampaignStatisticRepository.Setup(x => x.GetGeneralStatisticsByLiAdmin(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<bool>(), It.IsAny<string>())).Returns(GeneralStatisticsData);

            //Act
            var actual = _target.GetGeneralStatistics(new NpsDashboardRequest());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(GeneralStatisticsData.Tables.Count, actual.Tables.Count);
            Assert.AreEqual(GeneralStatisticsData.Tables[0].Rows.Count, actual.Tables[0].Rows.Count);
            Assert.AreEqual(GeneralStatisticsData.Tables[1].Rows.Count, actual.Tables[1].Rows.Count);
            Assert.AreEqual(GeneralStatisticsData.Tables[2].Rows.Count, actual.Tables[2].Rows.Count);
        }

        /// <summary>
        /// Scenario: Test "GetGeneralStatistics" method for get the general NPS statistics of the company from the database.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetGeneralStatisticsWithCompanyIdTest()
        {
            //Arrange
            var request = new NpsDashboardRequest { CompanyId = 742 };
            _mockNpsCampaignStatisticRepository.Setup(x => x.GetGeneralStatisticsByLiAdmin(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<bool>(), It.IsAny<string>())).Returns(GeneralStatisticWithCompanyData);

            //Act
            var actual = _target.GetGeneralStatistics(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(GeneralStatisticWithCompanyData.Tables.Count, actual.Tables.Count);
            Assert.AreEqual(GeneralStatisticWithCompanyData.Tables[0].Rows.Count, actual.Tables[0].Rows.Count);
            Assert.AreEqual(GeneralStatisticWithCompanyData.Tables[1].Rows.Count, actual.Tables[1].Rows.Count);
            Assert.AreEqual(GeneralStatisticWithCompanyData.Tables[2].Rows.Count, actual.Tables[2].Rows.Count);
        }

        /// <summary>
        /// Scenario: Test "GetGeneralStatistics" method for get the general NPS statistics of the company With company admin role and allow nps dashboard.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetGeneralStatisticsWithCompanyAdminTest()
        {
            //Arrange
            var request = new NpsDashboardRequest { CompanyId = 742, IsCompanyAdmin = true };
            _mockNpsCampaignStatisticRepository.Setup(x => x.GetGeneralStatisticsByCompanyAdmin(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>())).Returns(GeneralStatisticsWithCompanyAdminData);

            //Act
            var actual = _target.GetGeneralStatistics(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(GeneralStatisticsWithCompanyAdminData.Tables.Count, actual.Tables.Count);
            Assert.AreEqual(GeneralStatisticsWithCompanyAdminData.Tables[0].Rows.Count, actual.Tables[0].Rows.Count);
            Assert.AreEqual(GeneralStatisticsWithCompanyAdminData.Tables[1].Rows.Count, actual.Tables[1].Rows.Count);
            Assert.AreEqual(GeneralStatisticsWithCompanyAdminData.Tables[2].Rows.Count, actual.Tables[2].Rows.Count);
            Assert.AreEqual(GeneralStatisticsWithCompanyAdminData.Tables[3].Rows.Count, actual.Tables[3].Rows.Count);
            Assert.AreEqual(GeneralStatisticsWithCompanyAdminData.Tables[4].Rows.Count, actual.Tables[4].Rows.Count);
            Assert.AreEqual(GeneralStatisticsWithCompanyAdminData.Tables[5].Rows.Count, actual.Tables[5].Rows.Count);
        }

        /// <summary>
        /// Scenario: Test "GetGeneralStatistics" method for get the general NPS statistics when user has selected segment for data but there is no company have unique key, So it get only general data from the database.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetGeneralStatisticsWhenCompanyHasNotUniqueIdTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompanyIdsByCustomerSegmentId(It.IsAny<long>())).Returns(new List<int>());
            _mockNpsCampaignStatisticRepository.Setup(x => x.GetGeneralStatisticsByLiAdmin(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<bool>(), It.IsAny<string>())).Returns(GeneralStatisticWhenCompanyHasNotUniqueIdData);

            //Act
            var actual = _target.GetGeneralStatistics(new NpsDashboardRequest { CustomerSegmentId = 2 });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(GeneralStatisticWhenCompanyHasNotUniqueIdData.Tables.Count, actual.Tables.Count);
            Assert.AreEqual(GeneralStatisticWhenCompanyHasNotUniqueIdData.Tables[0].Rows.Count, actual.Tables[0].Rows.Count);
        }

        /// <summary>
        /// Scenario: Test "GetGeneralStatistics" method for get the general NPS statistics of the customer segment from the database.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetGeneralStatisticsWithCustomerSegmentTest()
        {
            //Arrange
            var request = new NpsDashboardRequest { CustomerSegmentId = 2 };
            _mockCompanyListProvider.Setup(x => x.GetCompanyIdsByCustomerSegmentId(It.IsAny<long>())).Returns(new List<int> {742 });
            _mockNpsCampaignStatisticRepository.Setup(x => x.GetGeneralStatisticsByLiAdmin(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<bool>(), It.IsAny<string>())).Returns(GeneralStatisticWithCompanyData);

            //Act
            var actual = _target.GetGeneralStatistics(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(GeneralStatisticWithCompanyData.Tables.Count, actual.Tables.Count);
            Assert.AreEqual(GeneralStatisticWithCompanyData.Tables[0].Rows.Count, actual.Tables[0].Rows.Count);
            Assert.AreEqual(GeneralStatisticWithCompanyData.Tables[1].Rows.Count, actual.Tables[1].Rows.Count);
            Assert.AreEqual(GeneralStatisticWithCompanyData.Tables[2].Rows.Count, actual.Tables[2].Rows.Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the company net promoter score data.
        /// </summary>
        /// <value>
        /// The company net promoter score data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet CompanyNetPromoterScoreData
        {
            get
            {
                var companyNetPromoterScore = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable1 = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
                    dataTable1.Clear();
                    dataTable1.Columns.Add("Promoters", typeof(int));
                    dataTable1.Columns.Add("Detractors", typeof(int));
                    dataTable1.Columns.Add("Passives", typeof(int));
                    dataTable1.Columns.Add("Impressions", typeof(int));
                    dataTable1.Columns.Add("Responses", typeof(int));
                    var dataRow = dataTable1.NewRow();
                    dataRow["Promoters"] = 111;
                    dataRow["Detractors"] = 22;
                    dataRow["Passives"] = 110;
                    dataRow["Impressions"] = 3094;
                    dataRow["Responses"] = 306;
                    dataTable1.Rows.Add(dataRow);
                    companyNetPromoterScore.Tables.Add(dataTable1);
                }
                return companyNetPromoterScore;
            }
        }

        /// <summary>
        /// Gets the net promoter score charts response data.
        /// </summary>
        /// <value>
        /// The net promoter score charts response data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet NetPromoterScoreChartsResponseData
        {
            get
            {
                var netPromoterScoreChartsResponse = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable1 = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
                    dataTable1.Clear();
                    dataTable1.Columns.Add("ReportPeriod", typeof(string));
                    dataTable1.Columns.Add("Promoters", typeof(int));
                    dataTable1.Columns.Add("Detractors", typeof(int));
                    dataTable1.Columns.Add("Passives", typeof(int));
                    dataTable1.Columns.Add("Impressions", typeof(int));
                    dataTable1.Columns.Add("Responses", typeof(int));
                    var dataRow = dataTable1.NewRow();
                    dataRow["ReportPeriod"] = "2019-10";
                    dataRow["Promoters"] = 8;
                    dataRow["Detractors"] = 6;
                    dataRow["Passives"] = 15;
                    dataRow["Impressions"] = 294;
                    dataRow["Responses"] = 29;
                    dataTable1.Rows.Add(dataRow);
                    netPromoterScoreChartsResponse.Tables.Add(dataTable1);
                }
                return netPromoterScoreChartsResponse;
            }
        }

        /// <summary>
        /// Gets the general statistics data.
        /// </summary>
        /// <value>
        /// The general statistics data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GeneralStatisticsData
        {
            get
            {
                var generalStatistics = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable1 = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
                    dataTable1.Clear();
                    dataTable1.Columns.Add("Promoters", typeof(int));
                    dataTable1.Columns.Add("Detractors", typeof(int));
                    dataTable1.Columns.Add("Passives", typeof(int));
                    dataTable1.Columns.Add("Impressions", typeof(int));
                    dataTable1.Columns.Add("Responses", typeof(int));
                    var dataRow = dataTable1.NewRow();
                    dataRow["Promoters"] = 114;
                    dataRow["Detractors"] = 22;
                    dataRow["Passives"] = 118;
                    dataRow["Impressions"] = 3246;
                    dataRow["Responses"] = 317;
                    dataTable1.Rows.Add(dataRow);
                    generalStatistics.Tables.Add(dataTable1);
                    var dataTable2 = new DataTable("Table2") { Locale = CultureInfo.InvariantCulture };
                    dataTable2.Clear();
                    dataTable2.Columns.Add("Promoters", typeof(int));
                    dataTable2.Columns.Add("Detractors", typeof(int));
                    dataTable2.Columns.Add("Passives", typeof(int));
                    dataTable2.Columns.Add("Impressions", typeof(int));
                    dataTable2.Columns.Add("Responses", typeof(int));
                    var dataRow2 = dataTable2.NewRow();
                    dataRow2["Promoters"] = 3;
                    dataRow2["Detractors"] = 0;
                    dataRow2["Passives"] = 8;
                    dataRow2["Impressions"] = 158;
                    dataRow2["Responses"] = 11;
                    dataTable2.Rows.Add(dataRow2);
                    generalStatistics.Tables.Add(dataTable2);
                    var dataTable3 = new DataTable("Table3") { Locale = CultureInfo.InvariantCulture };
                    dataTable3.Clear();
                    dataTable3.Columns.Add("Promoters", typeof(int));
                    dataTable3.Columns.Add("Detractors", typeof(int));
                    dataTable3.Columns.Add("Passives", typeof(int));
                    dataTable3.Columns.Add("Impressions", typeof(int));
                    dataTable3.Columns.Add("Responses", typeof(int));
                    var dataRow3 = dataTable3.NewRow();
                    dataRow3["Promoters"] = 14;
                    dataRow3["Detractors"] = 7;
                    dataRow3["Passives"] = 21;
                    dataRow3["Impressions"] = 540;
                    dataRow3["Responses"] = 42;
                    dataTable3.Rows.Add(dataRow3);
                    generalStatistics.Tables.Add(dataTable3);
                }
                return generalStatistics;
            }
        }

        /// <summary>
        /// Gets the general statistic with company data.
        /// </summary>
        /// <value>
        /// The general statistic with company data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GeneralStatisticWithCompanyData
        {
            get
            {
                var generalStatistics = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable1 = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
                    dataTable1.Clear();
                    dataTable1.Columns.Add("Promoters", typeof(int));
                    dataTable1.Columns.Add("Detractors", typeof(int));
                    dataTable1.Columns.Add("Passives", typeof(int));
                    dataTable1.Columns.Add("Impressions", typeof(int));
                    dataTable1.Columns.Add("Responses", typeof(int));
                    var dataRow = dataTable1.NewRow();
                    dataRow["Promoters"] = 40;
                    dataRow["Detractors"] = 9;
                    dataRow["Passives"] = 52;
                    dataRow["Impressions"] = 1168;
                    dataRow["Responses"] = 101;
                    dataTable1.Rows.Add(dataRow);
                    generalStatistics.Tables.Add(dataTable1);
                    var dataTable2 = new DataTable("Table2") { Locale = CultureInfo.InvariantCulture };
                    dataTable2.Clear();
                    dataTable2.Columns.Add("Promoters", typeof(int));
                    dataTable2.Columns.Add("Detractors", typeof(int));
                    dataTable2.Columns.Add("Passives", typeof(int));
                    dataTable2.Columns.Add("Impressions", typeof(int));
                    dataTable2.Columns.Add("Responses", typeof(int));
                    var dataRow2 = dataTable2.NewRow();
                    dataRow2["Promoters"] = 2;
                    dataRow2["Detractors"] = 0;
                    dataRow2["Passives"] = 8;
                    dataRow2["Impressions"] = 125;
                    dataRow2["Responses"] = 10;
                    dataTable2.Rows.Add(dataRow2);
                    generalStatistics.Tables.Add(dataTable2);
                    var dataTable3 = new DataTable("Table3") { Locale = CultureInfo.InvariantCulture };
                    dataTable3.Clear();
                    dataTable3.Columns.Add("Promoters", typeof(int));
                    dataTable3.Columns.Add("Detractors", typeof(int));
                    dataTable3.Columns.Add("Passives", typeof(int));
                    dataTable3.Columns.Add("Impressions", typeof(int));
                    dataTable3.Columns.Add("Responses", typeof(int));
                    var dataRow3 = dataTable3.NewRow();
                    dataRow3["Promoters"] = 11;
                    dataRow3["Detractors"] = 3;
                    dataRow3["Passives"] = 17;
                    dataRow3["Impressions"] = 320;
                    dataRow3["Responses"] = 31;
                    dataTable3.Rows.Add(dataRow3);
                    generalStatistics.Tables.Add(dataTable3);
                }
                return generalStatistics;
            }
        }

        /// <summary>
        /// Gets the general statistics with company admin data.
        /// </summary>
        /// <value>
        /// The general statistics with company admin data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GeneralStatisticsWithCompanyAdminData
        {
            get
            {
                var generalStatistics = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable1 = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
                    dataTable1.Clear();
                    dataTable1.Columns.Add("Promoters", typeof(int));
                    dataTable1.Columns.Add("Detractors", typeof(int));
                    dataTable1.Columns.Add("Passives", typeof(int));
                    dataTable1.Columns.Add("Impressions", typeof(int));
                    dataTable1.Columns.Add("Responses", typeof(int));
                    var dataRow = dataTable1.NewRow();
                    dataRow["Promoters"] = 114;
                    dataRow["Detractors"] = 22;
                    dataRow["Passives"] = 118;
                    dataRow["Impressions"] = 3246;
                    dataRow["Responses"] = 317;
                    dataTable1.Rows.Add(dataRow);
                    generalStatistics.Tables.Add(dataTable1);
                    var dataTable2 = new DataTable("Table2") { Locale = CultureInfo.InvariantCulture };
                    dataTable2.Clear();
                    dataTable2.Columns.Add("Promoters", typeof(int));
                    dataTable2.Columns.Add("Detractors", typeof(int));
                    dataTable2.Columns.Add("Passives", typeof(int));
                    dataTable2.Columns.Add("Impressions", typeof(int));
                    dataTable2.Columns.Add("Responses", typeof(int));
                    var dataRow2 = dataTable2.NewRow();
                    dataRow2["Promoters"] = 0;
                    dataRow2["Detractors"] = 0;
                    dataRow2["Passives"] = 0;
                    dataRow2["Impressions"] = 8;
                    dataRow2["Responses"] = 0;
                    dataTable2.Rows.Add(dataRow2);
                    generalStatistics.Tables.Add(dataTable2);
                    var dataTable3 = new DataTable("Table3") { Locale = CultureInfo.InvariantCulture };
                    dataTable3.Clear();
                    dataTable3.Columns.Add("Promoters", typeof(int));
                    dataTable3.Columns.Add("Detractors", typeof(int));
                    dataTable3.Columns.Add("Passives", typeof(int));
                    dataTable3.Columns.Add("Impressions", typeof(int));
                    dataTable3.Columns.Add("Responses", typeof(int));
                    var dataRow3 = dataTable3.NewRow();
                    dataRow3["Promoters"] = 2;
                    dataRow3["Detractors"] = 3;
                    dataRow3["Passives"] = 0;
                    dataRow3["Impressions"] = 63;
                    dataRow3["Responses"] = 5;
                    dataTable3.Rows.Add(dataRow3);
                    generalStatistics.Tables.Add(dataTable3);
                    var dataTable4 = new DataTable("Table4") { Locale = CultureInfo.InvariantCulture };
                    dataTable4.Clear();
                    dataTable4.Columns.Add("Promoters", typeof(int));
                    dataTable4.Columns.Add("Detractors", typeof(int));
                    dataTable4.Columns.Add("Passives", typeof(int));
                    dataTable4.Columns.Add("Impressions", typeof(int));
                    dataTable4.Columns.Add("Responses", typeof(int));
                    var dataRow4 = dataTable4.NewRow();
                    dataRow4["Promoters"] = 8;
                    dataRow4["Detractors"] = 7;
                    dataRow4["Passives"] = 4;
                    dataRow4["Impressions"] = 233;
                    dataRow4["Responses"] = 19;
                    dataTable4.Rows.Add(dataRow4);
                    generalStatistics.Tables.Add(dataTable4);
                    var dataTable5 = new DataTable("Table5") { Locale = CultureInfo.InvariantCulture };
                    dataTable5.Clear();
                    dataTable5.Columns.Add("Promoters", typeof(int));
                    dataTable5.Columns.Add("Detractors", typeof(int));
                    dataTable5.Columns.Add("Passives", typeof(int));
                    dataTable5.Columns.Add("Impressions", typeof(int));
                    dataTable5.Columns.Add("Responses", typeof(int));
                    var dataRow5 = dataTable5.NewRow();
                    dataRow5["Promoters"] = 3;
                    dataRow5["Detractors"] = 0;
                    dataRow5["Passives"] = 8;
                    dataRow5["Impressions"] = 158;
                    dataRow5["Responses"] = 11;
                    dataTable5.Rows.Add(dataRow5);
                    generalStatistics.Tables.Add(dataTable5);
                    var dataTable6 = new DataTable("Table6") { Locale = CultureInfo.InvariantCulture };
                    dataTable6.Clear();
                    dataTable6.Columns.Add("Promoters", typeof(int));
                    dataTable6.Columns.Add("Detractors", typeof(int));
                    dataTable6.Columns.Add("Passives", typeof(int));
                    dataTable6.Columns.Add("Impressions", typeof(int));
                    dataTable6.Columns.Add("Responses", typeof(int));
                    var dataRow6 = dataTable6.NewRow();
                    dataRow6["Promoters"] = 14;
                    dataRow6["Detractors"] = 7;
                    dataRow6["Passives"] = 21;
                    dataRow6["Impressions"] = 540;
                    dataRow6["Responses"] = 42;
                    dataTable6.Rows.Add(dataRow6);
                    generalStatistics.Tables.Add(dataTable6);
                }
                return generalStatistics;
            }
        }

        /// <summary>
        /// Gets the general statistic when company has not unique identifier data.
        /// </summary>
        /// <value>
        /// The general statistic when company has not unique identifier data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GeneralStatisticWhenCompanyHasNotUniqueIdData
        {
            get
            {
                var generalStatistics = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable1 = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
                    dataTable1.Clear();
                    dataTable1.Columns.Add("Promoters", typeof(int));
                    dataTable1.Columns.Add("Detractors", typeof(int));
                    dataTable1.Columns.Add("Passives", typeof(int));
                    dataTable1.Columns.Add("Impressions", typeof(int));
                    dataTable1.Columns.Add("Responses", typeof(int));
                    var dataRow = dataTable1.NewRow();
                    dataRow["Promoters"] = 40;
                    dataRow["Detractors"] = 9;
                    dataRow["Passives"] = 52;
                    dataRow["Impressions"] = 1168;
                    dataRow["Responses"] = 101;
                    dataTable1.Rows.Add(dataRow);
                    generalStatistics.Tables.Add(dataTable1);
                }
                return generalStatistics;
            }
        }

        #endregion
    }
}
