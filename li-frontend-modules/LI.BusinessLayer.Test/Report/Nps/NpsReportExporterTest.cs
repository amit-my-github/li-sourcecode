using LI.BusinessLayer.Report.Nps;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports.Nps;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.Nps
{
    /// <summary>
    /// NPS report exporter test class
    /// </summary>
    [TestClass]
    public class NpsReportExporterTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INpsReportExporter _target;

        /// <summary>
        /// The mock NPS report chart
        /// </summary>
        private Mock<INpsReportChart> _mockNpsReportChart;

        /// <summary>
        /// The mock NPS report excel generator
        /// </summary>
        private Mock<INpsReportExcelGenerator> _mockNpsReportExcelGenerator;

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
            _mockNpsReportChart = new Mock<INpsReportChart>();
            _mockNpsReportExcelGenerator = new Mock<INpsReportExcelGenerator>();
            _target = new NpsReportExporter("LI", _mockNpsReportChart.Object, _mockNpsReportExcelGenerator.Object)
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
        /// Scenario: Test method GetNpsScoreDataToExport with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void GetNpsScoreDataToExportForNullRequestTest()
        {
            //Act
            var actual = _target.GetNpsScoreDataToExport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting weekly nps score export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetWeeklyNpsScoreDataExportTest()
        {
            //Arrange
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>())).Returns(GetNpsReportResponse()).Verifiable();
            _mockNpsReportExcelGenerator.Setup(x => x.Export(It.IsAny<NpsReportRequest>(), It.IsAny<NpsReportResponse>())).Returns(TestData.GetBytes).Verifiable();

            //Act
            var actual = _target.GetNpsScoreDataToExport(NpsReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting monthly nps score export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetMonthlyNpsScoreDataExportTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Month;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>())).Returns(GetNpsReportResponse()).Verifiable();
            _mockNpsReportExcelGenerator.Setup(x => x.Export(It.IsAny<NpsReportRequest>(), It.IsAny<NpsReportResponse>())).Returns(TestData.GetBytes).Verifiable();

            //Act
            var actual = _target.GetNpsScoreDataToExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting yearly nps score export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetYearlyNpsScoreDataExportTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Year;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>())).Returns(GetNpsReportResponse()).Verifiable();
            _mockNpsReportExcelGenerator.Setup(x => x.Export(It.IsAny<NpsReportRequest>(), It.IsAny<NpsReportResponse>())).Returns(TestData.GetBytes).Verifiable();

            //Act
            var actual = _target.GetNpsScoreDataToExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting quarterly nps score export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetQuarterlyNpsScoreDataExportTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Quarter;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>())).Returns(GetNpsReportResponse()).Verifiable();
            _mockNpsReportExcelGenerator.Setup(x => x.Export(It.IsAny<NpsReportRequest>(), It.IsAny<NpsReportResponse>())).Returns(TestData.GetBytes).Verifiable();

            //Act
            var actual = _target.GetNpsScoreDataToExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for nps score export with previous year data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetNpsScoreDataToExportWithPreviousYearTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>())).Returns(NpsReportResponsePreviousYearChartData).Verifiable();
            _mockNpsReportExcelGenerator.Setup(x => x.Export(It.IsAny<NpsReportRequest>(), It.IsAny<NpsReportResponse>())).Returns(TestData.GetBytes).Verifiable();

            //Act   
            var actual = _target.GetNpsScoreDataToExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method GetNpsMonthlyDataToExport with empty list.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void GetNpsMonthlyDataToExportWithEmptyListTest()
        {
            //Act
            var actual = _target.GetNpsMonthlyDataToExport(new List<NpsMonthlyReportData>());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for nps monthly data export
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetNpsMonthlyDataToExportTest()
        {
            //Arrange
            _mockNpsReportExcelGenerator.Setup(x => x.ExportMonthlyData(It.IsAny<List<NpsMonthlyReportData>>())).Returns(TestData.GetBytes);

            //Act
            var actual = _target.GetNpsMonthlyDataToExport(GetNpsMonthlyReportData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void NpsDriverForNullRequestTest()
        {
            //Act
            var actual = _target.GetNpsDriversData(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for driver export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportDriverDataTest()
        {
            //Arrange
            _mockNpsReportExcelGenerator.Setup(x => x.ExportDriversData(It.IsAny<NpsDriverExportReportResponse>())).Returns(TestData.GetBytes);

            //Act
            var actual = _target.GetNpsDriversData(GetNpsDriverReportResponse());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void GetNpsResponsesDataToExportForNullRequestTest()
        {
            //Act
            var actual = _target.GetNpsResponsesDataToExport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for nps responses export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetNpsResponsesDataToExportTest()
        {
            //Arrange
            _mockNpsReportExcelGenerator.Setup(x => x.ExportNpsResponsesData(It.IsAny<NpsReportResponse>())).Returns(TestData.GetBytes).Verifiable();

            //Act
            var actual = _target.GetNpsResponsesDataToExport(GetNpsResponsesReportResponse());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method GetNpsUsageTypeDataToExport with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void GetNpsUsageTypeDataForNullRequestTest()
        {
            //Act
            var actual = _target.GetNpsUsageTypeData(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting weekly nps usage type export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetWeeklyNpsUsageTypeDataExportTest()
        {
            //Arrange
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>())).Returns(GetNpsUsageTypeReportResponse()).Verifiable();
            _mockNpsReportExcelGenerator.Setup(x => x.ExportUsageTypeData(It.IsAny<NpsReportRequest>(), It.IsAny<NpsUsageTypeReportResponse>())).Returns(TestData.GetBytes).Verifiable();

            //Act
            var actual = _target.GetNpsUsageTypeData(NpsReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting monthly nps usage type export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetMonthlyNpsUsageTypeDataExportTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Month;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>())).Returns(GetNpsUsageTypeReportResponse()).Verifiable();
            _mockNpsReportExcelGenerator.Setup(x => x.ExportUsageTypeData(It.IsAny<NpsReportRequest>(), It.IsAny<NpsUsageTypeReportResponse>())).Returns(TestData.GetBytes).Verifiable();

            //Act
            var actual = _target.GetNpsUsageTypeData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting yearly nps usage type export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetYearlyNpsUsageTypeDataExportTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Year;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>())).Returns(GetNpsUsageTypeReportResponse()).Verifiable();
            _mockNpsReportExcelGenerator.Setup(x => x.ExportUsageTypeData(It.IsAny<NpsReportRequest>(), It.IsAny<NpsUsageTypeReportResponse>())).Returns(TestData.GetBytes).Verifiable();

            //Act
            var actual = _target.GetNpsUsageTypeData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting quarterly nps usage type export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetQuarterlyNpsUsageTypeDataExportTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Quarter;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>())).Returns(GetNpsUsageTypeReportResponse()).Verifiable();
            _mockNpsReportExcelGenerator.Setup(x => x.ExportUsageTypeData(It.IsAny<NpsReportRequest>(), It.IsAny<NpsUsageTypeReportResponse>())).Returns(TestData.GetBytes).Verifiable();

            //Act
            var actual = _target.GetNpsUsageTypeData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for nps usage type export with previous year data.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetNpsUsageTypeDataWithPreviousYearTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>())).Returns(GetNpsUsageTypeReportPreviousYearResponse).Verifiable();
            _mockNpsReportExcelGenerator.Setup(x => x.ExportUsageTypeData(It.IsAny<NpsReportRequest>(), It.IsAny<NpsUsageTypeReportResponse>())).Returns(TestData.GetBytes).Verifiable();

            //Act   
            var actual = _target.GetNpsUsageTypeData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for nps usage type export when company is not exist.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetNpsUsageTypeDataWhenCompanyIsNotExist()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(false);

            //Act
            var actual = _target.GetNpsUsageTypeData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
            _mockNpsReportChart.Verify(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>()), Times.Never());
            _mockNpsReportExcelGenerator.Verify(x => x.ExportUsageTypeData(It.IsAny<NpsReportRequest>(), It.IsAny<NpsUsageTypeReportResponse>()), Times.Never());
        }

        /// <summary>
        /// Scenario: Test method for nps usage type export when no data found.
        /// Expectation: Result should send no record found mail.
        /// </summary>
        [TestMethod]
        public void GetNpsUsageTypeDataWhenNoDataFound()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>())).Returns(GetNpsUsageTypeReportWithZeroResponse).Verifiable();

            //Act
            var actual = _target.GetNpsUsageTypeData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for nps score export when company is not exist.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetNpsScoreDataWhenCompanyIsNotExist()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(false);

            //Act
            var actual = _target.GetNpsUsageTypeData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
            _mockNpsReportExcelGenerator.Verify(x => x.ExportUsageTypeData(It.IsAny<NpsReportRequest>(), It.IsAny<NpsUsageTypeReportResponse>()), Times.Never());
        }

        /// <summary>
        /// Scenario: Test method for nps score export when no data found.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetNpsScoreDataWhenNoDataFound()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>())).Returns(GetNpsReportResponseWithZeroResponse).Verifiable();

            //Act
            var actual = _target.GetNpsScoreDataToExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
            _mockNpsReportExcelGenerator.Verify(x => x.ExportUsageTypeData(It.IsAny<NpsReportRequest>(), It.IsAny<NpsUsageTypeReportResponse>()), Times.Never());
        }

        #endregion

        #region TestData     

        /// <summary>
        /// Gets the Nps report response.
        /// </summary>
        /// <returns>
        /// The Nps report response.
        /// </returns>
        private static NpsReportResponse GetNpsReportResponse()
        {
            var npsReportResponse = new NpsReportResponse();
            npsReportResponse.NpsScore.AddRange(NpsScore);
            npsReportResponse.Years.AddRange(Years);
            npsReportResponse.NpsDrivers.AddRange(NpsDrivers);
            return npsReportResponse;
        }

        /// <summary>
        /// Gets the Nps report response previous year chart data.
        /// </summary>
        /// <value>
        /// The Nps report response previous year chart data.
        /// </value>
        private static NpsReportResponse NpsReportResponsePreviousYearChartData
        {
            get
            {
                var npsReportResponse = new NpsReportResponse();
                npsReportResponse.NpsScore.AddRange(NpsScore);
                npsReportResponse.PreviousYearNpsScore.AddRange(PreviousYearNpsScore);
                npsReportResponse.Years.AddRange(Years);
                return npsReportResponse;
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        public static ICollection<NpsReportChartData> NpsScore => new List<NpsReportChartData>
        {
            new NpsReportChartData { Year ="2023-3", Score = 3 },
            new NpsReportChartData { Year ="2023-2", Score = 5 },
            new NpsReportChartData { Year ="2023-4", Score = 8 },
            new NpsReportChartData { Year ="2023-5", Score = 15 }
        };

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        public static ICollection<NpsReportChartData> PreviousYearNpsScore => new List<NpsReportChartData>
        {
            new NpsReportChartData { Year ="2022-4", Score = 1 },
            new NpsReportChartData { Year ="2022-2", Score = 0 },
            new NpsReportChartData { Year ="2022-3", Score = 3 },
            new NpsReportChartData { Year ="2022-5", Score = 1 }
        };

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static ICollection<string> Years => new List<string> { "2023-02", "2023-03", "2023-04", "2023-05" };

        /// <summary>
        /// Gets the get Nps report request.
        /// </summary>
        /// <value>
        /// The get Nps report request.
        /// </value>
        public static NpsReportRequest NpsReportRequest
        {
            get
            {
                const string startDate = "01-01-2023";
                const string endDate = "02-13-2023";
                var request = new NpsReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        /// <summary>
        /// Gets the get NPS monthly report data.
        /// </summary>
        /// <value>
        /// The get NPS monthly report data.
        /// </value>
        private static ICollection<NpsMonthlyReportData> GetNpsMonthlyReportData => new List<NpsMonthlyReportData>
        {
            new NpsMonthlyReportData
            {
                Month = "January",
                Score = "10",
                Impressions = "5",
                Responses= "2",
                Promoters= "1",
                Passives= "0",
                Detractors= "1",
                FirstUsers= "4",
                IntermediateUsers= "1",
                MatureUsers= "10"
            }
        };

        /// <summary>
        /// Gets the NPS drivers.
        /// </summary>
        /// <value>
        /// The NPS drivers.
        /// </value>
        public static ICollection<NpsReportChartData> NpsDrivers => new List<NpsReportChartData>
        {
            new NpsReportChartData { DriverCode ="OVERALL_EXPERIENCE", Count = 2 },
            new NpsReportChartData { DriverCode ="ACTIVATION_OTHERS", Count = 1 },
            new NpsReportChartData { DriverCode ="PRODUCT_EXPERIENCE_ALERT_USAGE", Count = 3 },
            new NpsReportChartData { DriverCode ="PRODUCT", Count = 1 }
        };

        /// <summary>
        /// Gets the type of the NPS usage.
        /// </summary>
        /// <value>
        /// The type of the NPS usage.
        /// </value>
        public static ICollection<NpsReportChartData> NpsUsageTypes => new List<NpsReportChartData>
        {
            new NpsReportChartData { Year ="2023-3", UsageType = NpsUsageType.First, Count=11 },
            new NpsReportChartData { Year ="2023-2", UsageType = NpsUsageType.Intermediate, Count=2 },
            new NpsReportChartData { Year ="2023-4", UsageType = NpsUsageType.Mature, Count=5 },
        };

        /// <summary>
        /// Gets the previous year NPS usage types.
        /// </summary>
        /// <value>
        /// The previous year NPS usage types.
        /// </value>
        public static ICollection<NpsReportChartData> PreviousYearNpsUsageTypes => new List<NpsReportChartData>
        {
            new NpsReportChartData { Year ="2022-3", UsageType = NpsUsageType.First, Count=7 },
            new NpsReportChartData { Year ="2022-2", UsageType = NpsUsageType.Intermediate, Count=0 },
            new NpsReportChartData { Year ="2022-4", UsageType = NpsUsageType.Mature, Count=2 },
        };

        /// <summary>
        /// Gets the NPS usage type report response.
        /// </summary>
        /// <returns>
        /// Returns NPS usage type report response
        /// </returns>
        private static NpsUsageTypeReportResponse GetNpsUsageTypeReportResponse()
        {
            var npsUsageTypeReportResponse = new NpsUsageTypeReportResponse();
            npsUsageTypeReportResponse.NpsUsageType.AddRange(NpsUsageTypes);
            npsUsageTypeReportResponse.Years.AddRange(Years);
            return npsUsageTypeReportResponse;
        }

        /// <summary>
        /// Gets the NPS usage type report previous year response.
        /// </summary>
        /// <returns>
        /// Returns NPS usage type report response
        /// </returns>
        private static NpsUsageTypeReportResponse GetNpsUsageTypeReportPreviousYearResponse()
        {
            var npsUsageTypeReportResponse = new NpsUsageTypeReportResponse();
            npsUsageTypeReportResponse.NpsUsageType.AddRange(NpsUsageTypes);
            npsUsageTypeReportResponse.Years.AddRange(Years);
            npsUsageTypeReportResponse.PreviousYearNpsUsageType.AddRange(PreviousYearNpsUsageTypes);
            return npsUsageTypeReportResponse;
        }

        /// <summary>
        /// Gets the get NPS responses report response.
        /// </summary>
        /// <value>
        /// The get NPS responses report response.
        /// </value>
        private static NpsReportResponse GetNpsResponsesReportResponse()
        {
            var npsReportResponse = new NpsReportResponse();
            npsReportResponse.NpsResponseDetails.AddRange(NpsResponseDetails);
            return npsReportResponse;
        }

        /// <summary>
        /// Gets the NPS response details.
        /// </summary>
        /// <value>
        /// The NPS response details.
        /// </value>
        private static ICollection<NpsResponsesReportData> NpsResponseDetails => new List<NpsResponsesReportData>
        {
            new NpsResponsesReportData
            {
                Id = 1,
                CampaignDate = "2022-10-15 15:58:00.930",
                UserName = "Test User",
                CompanyName = "Test company",
                UserId = 1,
                Score = 10,
                UsageType = NpsUsageType.First,
                Comment  = "Test Nps",
                Contact  = "Yes"
            },
            new NpsResponsesReportData
            {
                Id = 2,
                CampaignDate = "2021-10-15 12:54:58.283",
                CompanyName = "Test company",
                UserName = "test User",
                UserId= 1,
                Score = 8,
                UsageType = NpsUsageType.Intermediate,
                Comment  = "Test Nps",
                Contact  = "Yes"
            },
            new NpsResponsesReportData
            {
                Id = 2,
                CampaignDate = "2022-11-16 10:25:23.807",
                CompanyName = "Test company",
                UserName = "test User",
                UserId= 2,
                Score = 8,
                UsageType = NpsUsageType.Intermediate,
                Comment  = "Test Nps",
                Contact  = "Yes"
            }
        };

        /// <summary>
        /// Gets the NPS driver export data.
        /// </summary>
        /// <value>
        /// The NPS driver export data.
        /// </value>
        public static ICollection<NpsDriverExportData> NpsDriverExportData => new List<NpsDriverExportData>
        {
            new NpsDriverExportData { DriverCode ="OVERALL_EXPERIENCE", FirstPromoterCount = 2 },
            new NpsDriverExportData { DriverCode ="ACTIVATION_OTHERS", FirstPassiveCount = 1 },
            new NpsDriverExportData { DriverCode ="PRODUCT_EXPERIENCE_ALERT_USAGE", FirstDetractorsCount = 3 },
            new NpsDriverExportData { DriverCode ="PRODUCT", IntermediatePassiveCount = 1 },
            new NpsDriverExportData { DriverCode ="OVERALL_EXPERIENCE", IntermediateDetractorsCount = 2 },
            new NpsDriverExportData { DriverCode ="ACTIVATION_OTHERS", IntermediatePromoterCount = 1 },
            new NpsDriverExportData { DriverCode ="PRODUCT_EXPERIENCE_ALERT_USAGE", MatureDetractorsCount = 3 },
            new NpsDriverExportData { DriverCode ="PRODUCT_EXPERIENCE_ALERT_USAGE", MaturePassiveCount = 3 },
            new NpsDriverExportData { DriverCode ="PRODUCT", MaturePromoterCount = 1 }
        };

        /// <summary>
        /// Gets the NPS driver report response.
        /// </summary>
        /// <returns>
        /// Returns NPS driver export report response
        /// </returns>
        private static NpsDriverExportReportResponse GetNpsDriverReportResponse()
        {
            var npsReportResponse = new NpsDriverExportReportResponse();
            npsReportResponse.NpsDriverExportData.AddRange(NpsDriverExportData);
            return npsReportResponse;
        }

        /// <summary>
        /// Gets the NPS usage type report with zero response.
        /// </summary>
        /// <returns>
        /// Returns NPS usage type report response
        /// </returns>
        private static NpsUsageTypeReportResponse GetNpsUsageTypeReportWithZeroResponse()
        {
            var npsUsageTypeReportResponse = new NpsUsageTypeReportResponse();
            npsUsageTypeReportResponse.NpsUsageType.AddRange(NpsUsageTypesWithZeroCount);
            npsUsageTypeReportResponse.Years.AddRange(Years);
            npsUsageTypeReportResponse.PreviousYearNpsUsageType.AddRange(PreviousYearNpsUsageTypesWithZeroCount);
            return npsUsageTypeReportResponse;
        }

        /// <summary>
        /// Gets the NPS usage types with zero count.
        /// </summary>
        /// <value>
        /// The NPS usage types with zero count.
        /// </value>
        public static ICollection<NpsReportChartData> NpsUsageTypesWithZeroCount => new List<NpsReportChartData>
        {
            new NpsReportChartData { Year ="2023-3", UsageType = NpsUsageType.First, Count = 0 },
            new NpsReportChartData { Year ="2023-2", UsageType = NpsUsageType.Intermediate, Count = 0 },
            new NpsReportChartData { Year ="2023-4", UsageType = NpsUsageType.Mature, Count = 0 },
        };

        /// <summary>
        /// Gets the previous year NPS usage types with zero count.
        /// </summary>
        /// <value>
        /// The previous year NPS usage types with zero count.
        /// </value>
        public static ICollection<NpsReportChartData> PreviousYearNpsUsageTypesWithZeroCount => new List<NpsReportChartData>
        {
            new NpsReportChartData { Year ="2022-3", UsageType = NpsUsageType.First, Count = 0 },
            new NpsReportChartData { Year ="2022-2", UsageType = NpsUsageType.Intermediate, Count = 0 },
            new NpsReportChartData { Year ="2022-4", UsageType = NpsUsageType.Mature, Count = 0 },
        };

        /// <summary>
        /// Gets the NPS report response with zero response.
        /// </summary>
        /// <value>
        /// The NPS report response with zero response.
        /// </value>
        private static NpsReportResponse GetNpsReportResponseWithZeroResponse()
        {
            var npsReportResponse = new NpsReportResponse();
            npsReportResponse.NpsScore.AddRange(NpsScoreWithZeroCount);
            npsReportResponse.PreviousYearNpsScore.AddRange(PreviousYearNpsScoreWithZeroCount);
            npsReportResponse.Years.AddRange(Years);
            return npsReportResponse;
        }

        /// <summary>
        /// Gets the NPS score with zero count.
        /// </summary>
        /// <value>
        /// The NPS score with zero count.
        /// </value>
        public static ICollection<NpsReportChartData> NpsScoreWithZeroCount => new List<NpsReportChartData>
        {
            new NpsReportChartData { Year ="2023-3", Score = 0 },
            new NpsReportChartData { Year ="2023-2", Score = 0 },
            new NpsReportChartData { Year ="2023-4", Score = 0 },
            new NpsReportChartData { Year ="2023-5", Score = 0 }
        };

        /// <summary>
        /// Gets the previous year NPS score with zero count.
        /// </summary>
        /// <value>
        /// The previous year NPS score with zero count.
        /// </value>
        public static ICollection<NpsReportChartData> PreviousYearNpsScoreWithZeroCount => new List<NpsReportChartData>
        {
            new NpsReportChartData { Year ="2022-4", Score = 0 },
            new NpsReportChartData { Year ="2022-2", Score = 0 },
            new NpsReportChartData { Year ="2022-3", Score = 0 },
            new NpsReportChartData { Year ="2022-5", Score = 0 }
        };

        #endregion
    }
}
