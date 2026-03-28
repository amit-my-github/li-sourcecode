using LI.BusinessLayer.Report.Nps;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports.Nps;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.Nps
{
    /// <summary>
    /// NPS report excel generator test class
    /// </summary>
    [TestClass]
    public class NpsReportExcelGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INpsReportExcelGenerator _target;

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
            _target = new NpsReportExcelGenerator("LI")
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
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void ExportForNullRequestTest()
        {
            //Act
            var actual = _target.Export(null, GetNpsReportResponse());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting weekly export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetWeeklyExportTest()
        {
            //Act
            var actual = _target.Export(NpsReportRequest, GetNpsReportResponse());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3879, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting monthly export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetMonthlyExportTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Month;
            request.ReportOption = SearchReportGroup.CurrentPeriod;

            //Act
            var actual = _target.Export(request, GetNpsReportResponse());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3880, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting yearly export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetYearlyExportTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Year;
            request.ReportOption = SearchReportGroup.CurrentPeriod;

            //Act
            var actual = _target.Export(request, GetNpsReportResponse());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3872, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting quarterly export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetQuarterlyExportTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Quarter;
            request.ReportOption = SearchReportGroup.CurrentPeriod;

            //Act
            var actual = _target.Export(request, GetNpsReportResponse());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Test method ExportMonthlyData with empty list.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void ExportMonthlyDataWithEmptyListTest()
        {
            //Act
            var actual = _target.ExportMonthlyData(new List<NpsMonthlyReportData>());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting weekly export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportMonthlyDataTest()
        {
            //Act
            var actual = _target.ExportMonthlyData(GetNpsMonthlyReportData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Test method for driver export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportDriverDataTest()
        {
            //Act
            var actual = _target.ExportDriversData(GetNpsDriverReportResponse());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(10697, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for driver with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void ExportDriverForNullRequestTest()
        {
            //Act
            var actual = _target.ExportDriversData(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting quarterly export data for previous year
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetQuarterlyExportPreviousYearTest()
        {
            //Arrange
            var request = NpsReportRequestForPreviousYear;
            request.ReportPeriod = ReportPeriod.Quarter;
            request.ReportOption = SearchReportGroup.PreviousYear;

            //Act
            var actual = _target.Export(request, NpsReportResponsePreviousYearChartData());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4447, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for nps responses export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportNpsResponsesDataTest()
        {
            //Act
            var actual = _target.ExportNpsResponsesData(GetNpsResponsesReportResponse());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void ExportNpsResponsesDataForNullRequestTest()
        {
            //Act
            var actual = _target.ExportNpsResponsesData(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for usage type with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void ExportUsageTypeForNullRequestTest()
        {
            //Act
            var actual = _target.ExportUsageTypeData(null, GetNpsUsageTypeReportResponse());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting weekly export data for usage type
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetWeeklyExportForUsageTypeTest()
        {
            //Act
            var actual = _target.ExportUsageTypeData(NpsReportRequest, GetNpsUsageTypeReportResponse());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3838, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting monthly export data for usage type
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetMonthlyExportForUsageTypeTestTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Month;
            request.ReportOption = SearchReportGroup.CurrentPeriod;

            //Act
            var actual = _target.ExportUsageTypeData(request, GetNpsUsageTypeReportResponse());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Test method for getting yearly export data for usage type
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetYearlyExportForUsageTypeTestTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Year;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            request.UsageType = NpsUsageType.All;

            //Act
            var actual = _target.ExportUsageTypeData(request, GetNpsUsageTypeReportResponse());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3830, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting quarterly export data for usage type
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetQuarterlyExportForUsageTypeTestTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Quarter;
            request.ReportOption = SearchReportGroup.CurrentPeriod;

            //Act
            var actual = _target.ExportUsageTypeData(request, GetNpsUsageTypeReportResponse());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3839, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting quarterly export data for previous year
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetQuarterlyUsageTypeExportPreviousYearTest()
        {
            //Arrange
            var request = NpsReportRequestForPreviousYear;
            request.ReportPeriod = ReportPeriod.Quarter;
            request.ReportOption = SearchReportGroup.PreviousYear;

            //Act
            var actual = _target.ExportUsageTypeData(request, GetNpsUsageTypeReportPreviousYearResponse());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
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
        private static NpsReportResponse NpsReportResponsePreviousYearChartData()
        {
            var npsReportResponse = new NpsReportResponse();
            npsReportResponse.NpsScore.AddRange(NpsScore);
            npsReportResponse.PreviousYearNpsScore.AddRange(PreviousYearNpsScore);
            npsReportResponse.Years.AddRange(Years);
            return npsReportResponse;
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
                IntermediateUsers= "2",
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
        /// Gets the NPS report request for previous year.
        /// </summary>
        /// <value>
        /// The NPS report request for previous year.
        /// </value>
        public static NpsReportRequest NpsReportRequestForPreviousYear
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
                    ReportOption = SearchReportGroup.PreviousYear,
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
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
                Contact  = "Yes",
                UserType = "Promoter"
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
                Contact  = "Yes",
                UserType = "Passive"
            },
            new NpsResponsesReportData
            {
                Id = 2,
                CampaignDate = "2022-11-16 10:25:23.807",
                CompanyName = "Test company",
                UserName = "test User",
                UserId= 2,
                Score = 6,
                UsageType = NpsUsageType.Intermediate,
                Comment  = "Test Nps",
                Contact  = "Yes",
                UserType = "Detractor"
            }
        };

        /// <summary>
        /// Gets the NPS usage types.
        /// </summary>
        /// <value>
        /// The NPS usage types.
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
            npsUsageTypeReportResponse.UsageTypes.AddRange(UsageType);
            return npsUsageTypeReportResponse;
        }

        /// <summary>
        /// Gets the type of the usage.
        /// </summary>
        /// <value>
        /// The type of the usage.
        /// </value>
        private static ICollection<string> UsageType => new List<string> { "FIRST", "MATURE", "INTERMEDIATE" };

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

        #endregion
    }
}
