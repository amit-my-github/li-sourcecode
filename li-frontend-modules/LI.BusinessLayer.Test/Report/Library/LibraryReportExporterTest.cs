using LI.BusinessLayer.Report.Library;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.Library
{
    /// <summary>
    /// Library report exporter test class
    /// </summary>
    [TestClass]
    public class LibraryReportExporterTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryReportExporter _target;

        /// <summary>
        /// The mock library report provider
        /// </summary>
        private Mock<ILibraryReportProvider> _mockLibraryReportProvider;

        /// <summary>
        /// The mock library report excel generator
        /// </summary>
        private Mock<ILibraryReportExcelGenerator> _mockLibraryReportExcelGenerator;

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
            _mockLibraryReportProvider = new Mock<ILibraryReportProvider>();
            _mockLibraryReportExcelGenerator = new Mock<ILibraryReportExcelGenerator>();
            _target = new LibraryReportExporter("LI", _mockLibraryReportProvider.Object, _mockLibraryReportExcelGenerator.Object)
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
        /// Scenario: Test method GetTotalUsageOfLibraryBooksDataToExport with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void GetTotalUsageOfLibraryBooksDataToExportForNullRequestTest()
        {
            //Act
            var actual = _target.GetTotalUsageOfLibraryBooksDataToExport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting weekly total usage of library books data export.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetWeeklyTotalUsageOfLibraryBooksDataExportTest()
        {
            //Arrange
            _mockLibraryReportProvider.Setup(x => x.GetChart(It.IsAny<LibraryReportRequest>())).Returns(LibraryBookTotalUsageData()).Verifiable();
            _mockLibraryReportExcelGenerator.Setup(x => x.ExportTotalUsage(It.IsAny<LibraryReportRequest>(), It.IsAny<Model.BusinessModel.Reports.LibraryReportData>())).Returns(TestData.GetBytes).Verifiable();

            //Act
            var actual = _target.GetTotalUsageOfLibraryBooksDataToExport(LibraryBookTotalUsageReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting monthly total usage of library books data export.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetMonthlyTotalUsageOfLibraryBooksDataExportTest()
        {
            //Arrange
            var request = LibraryBookTotalUsageReportRequest;
            request.ReportPeriod = ReportPeriod.Month;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockLibraryReportProvider.Setup(x => x.GetChart(It.IsAny<LibraryReportRequest>())).Returns(LibraryBookTotalUsageData()).Verifiable();
            _mockLibraryReportExcelGenerator.Setup(x => x.ExportTotalUsage(It.IsAny<LibraryReportRequest>(), It.IsAny<Model.BusinessModel.Reports.LibraryReportData>())).Returns(TestData.GetBytes).Verifiable();

            //Act
            var actual = _target.GetTotalUsageOfLibraryBooksDataToExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting yearly total usage of library books data export.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetYearlyTotalUsageOfLibraryBooksDataExportTest()
        {
            //Arrange
            var request = LibraryBookTotalUsageReportRequest;
            request.ReportPeriod = ReportPeriod.Year;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockLibraryReportProvider.Setup(x => x.GetChart(It.IsAny<LibraryReportRequest>())).Returns(LibraryBookTotalUsageData()).Verifiable();
            _mockLibraryReportExcelGenerator.Setup(x => x.ExportTotalUsage(It.IsAny<LibraryReportRequest>(), It.IsAny<Model.BusinessModel.Reports.LibraryReportData>())).Returns(TestData.GetBytes).Verifiable();

            //Act
            var actual = _target.GetTotalUsageOfLibraryBooksDataToExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting quarterly total usage of library books data export.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetQuarterlyTotalUsageOfLibraryBooksDataExportTest()
        {
            //Arrange
            var request = LibraryBookTotalUsageReportRequest;
            request.ReportPeriod = ReportPeriod.Quarter;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockLibraryReportProvider.Setup(x => x.GetChart(It.IsAny<LibraryReportRequest>())).Returns(LibraryBookTotalUsageData()).Verifiable();
            _mockLibraryReportExcelGenerator.Setup(x => x.ExportTotalUsage(It.IsAny<LibraryReportRequest>(), It.IsAny<Model.BusinessModel.Reports.LibraryReportData>())).Returns(TestData.GetBytes).Verifiable();

            //Act
            var actual = _target.GetTotalUsageOfLibraryBooksDataToExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for total usage of library books data export with previous year data.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetTotalUsageOfLibraryBooksDataToExportWithPreviousYearTest()
        {
            //Arrange
            var request = LibraryBookTotalUsageReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockLibraryReportProvider.Setup(x => x.GetChart(It.IsAny<LibraryReportRequest>())).Returns(LibraryBookTotalUsageReportPreviousYearChartData()).Verifiable();
            _mockLibraryReportExcelGenerator.Setup(x => x.ExportTotalUsage(It.IsAny<LibraryReportRequest>(), It.IsAny<Model.BusinessModel.Reports.LibraryReportData>())).Returns(TestData.GetBytes).Verifiable();

            //Act   
            var actual = _target.GetTotalUsageOfLibraryBooksDataToExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting total usage of library books data export without pass company Id(s).
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetTotalUsageOfLibraryBooksDataToExportWithoutCompanyTest()
        {
            //Arrange
            var request = LibraryBookTotalUsageReportRequest;
            request.CompanyIds.Clear();
            _mockLibraryReportProvider.Setup(x => x.GetChart(It.IsAny<LibraryReportRequest>())).Returns(LibraryBookTotalUsageReportPreviousYearChartData()).Verifiable();
            _mockLibraryReportExcelGenerator.Setup(x => x.ExportTotalUsage(It.IsAny<LibraryReportRequest>(), It.IsAny<Model.BusinessModel.Reports.LibraryReportData>())).Returns(TestData.GetBytes).Verifiable();

            //Act   
            var actual = _target.GetTotalUsageOfLibraryBooksDataToExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting total usage of library books data export with customer segment.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetTotalUsageOfLibraryBooksDataToExportWithCustomerSegmentTest()
        {
            //Arrange
            var request = LibraryBookTotalUsageReportRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.AddRange(new List<long> { 1, 2, 3 });
            _mockLibraryReportProvider.Setup(x => x.GetChart(It.IsAny<LibraryReportRequest>())).Returns(LibraryBookTotalUsageReportPreviousYearChartData()).Verifiable();
            _mockLibraryReportExcelGenerator.Setup(x => x.ExportTotalUsage(It.IsAny<LibraryReportRequest>(), It.IsAny<Model.BusinessModel.Reports.LibraryReportData>())).Returns(TestData.GetBytes).Verifiable();

            //Act   
            var actual = _target.GetTotalUsageOfLibraryBooksDataToExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting total usage of library books data export  with customer segment unit.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetTotalUsageOfLibraryBooksDataToExportWithCustomerSegmentUnitTest()
        {
            //Arrange
            var request = LibraryBookTotalUsageReportRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.Clear();
            request.CustomerSegmentUnitIds.AddRange(new List<long> { 1, 2, 3 });
            _mockLibraryReportProvider.Setup(x => x.GetChart(It.IsAny<LibraryReportRequest>())).Returns(LibraryBookTotalUsageReportPreviousYearChartData()).Verifiable();
            _mockLibraryReportExcelGenerator.Setup(x => x.ExportTotalUsage(It.IsAny<LibraryReportRequest>(), It.IsAny<Model.BusinessModel.Reports.LibraryReportData>())).Returns(TestData.GetBytes).Verifiable();

            //Act   
            var actual = _target.GetTotalUsageOfLibraryBooksDataToExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
        }

        #endregion

        #region TestData     

        /// <summary>
        /// Gets the library book total usage report request.
        /// </summary>
        /// <value>
        /// The library book total usage report request.
        /// </value>
        private static LibraryReportRequest LibraryBookTotalUsageReportRequest
        {
            get
            {
                const string startDate = "01-01-2023";
                const string endDate = "03-13-2023";
                var request = new LibraryReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ApplicationId = 1,
                    ReportPeriod = ReportPeriod.Week,
                    SubSiteId = 1,
                    ReportOption = SearchReportGroup.CurrentPeriod
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                request.Publishers.Add("Wolters Kluwer");
                request.PublicationTitles.Add("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019");
                return request;
            }
        }

        /// <summary>
        /// Libraries the book total usage data.
        /// </summary>
        /// <returns>
        /// Returns Library report data
        /// </returns>
        private static Model.BusinessModel.Reports.LibraryReportData LibraryBookTotalUsageData()
        {
            var libraryReportData = new Model.BusinessModel.Reports.LibraryReportData();
            libraryReportData.Charts.AddRange(ChartData);
            libraryReportData.Years.AddRange(Years);
            return libraryReportData;
        }

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static ICollection<string> Years => new List<string> { "2023-01", "2023-02", "2023-03", "2023-04", "2023-05" };

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        private static List<ChartData> ChartData => new List<ChartData>
        {
            new ChartData {Name = "2023-01", Count = 10},
            new ChartData {Name = "2023-02", Count = 12},
            new ChartData {Name = "2023-03", Count = 11},
            new ChartData {Name = "2023-04", Count = 16},
            new ChartData {Name = "2023-05", Count = 12}
        };

        /// <summary>
        /// Libraries the book total usage report previous year chart data.
        /// </summary>
        /// <returns>
        /// Returns Library report data
        /// </returns>
        private static Model.BusinessModel.Reports.LibraryReportData LibraryBookTotalUsageReportPreviousYearChartData()
        {
            var libraryReportData = new Model.BusinessModel.Reports.LibraryReportData();
            libraryReportData.Charts.AddRange(ChartData);
            libraryReportData.Years.AddRange(Years);
            libraryReportData.PreviousYearChartData.AddRange(PreviousYearLibraryBookTotalUsage);
            return libraryReportData;
        }

        /// <summary>
        /// Gets the previous year library book total usage.
        /// </summary>
        /// <value>
        /// The previous year library book total usage.
        /// </value>
        public static ICollection<ChartData> PreviousYearLibraryBookTotalUsage => new List<ChartData>
        {
            new ChartData { Name ="2022-4", Count = 1 },
            new ChartData { Name ="2022-2", Count = 0 },
            new ChartData { Name ="2022-1", Count = 1 },
            new ChartData { Name ="2022-3", Count = 3 },
            new ChartData { Name ="2022-5", Count = 1 }
        };

        #endregion
    }
}
