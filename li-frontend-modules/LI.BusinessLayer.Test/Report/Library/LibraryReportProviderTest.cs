using LI.BusinessLayer.Company;
using LI.BusinessLayer.Report.Library;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using ILibraryReportChartDataProvider = LI.BusinessLayer.Report.Library.ILibraryReportChartDataProvider;
using LibraryReportData = LI.Model.BusinessModel.Reports.LibraryReportData;

namespace LI.BusinessLayer.Test.Report.Library
{
    /// <summary>
    /// Library report provider test.
    /// </summary>
    [TestClass]
    public class LibraryReportProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private LibraryReportProvider _target;

        /// <summary>
        /// The mock chart
        /// </summary>
        private Mock<ILibraryReportChartDataProvider> _mockChart;

        /// <summary>
        /// The company list provider.
        /// </summary>
        private Mock<ICompanyListProvider> _mockCompanyListProvider;

        /// <summary>
        /// The mock book purchase repository
        /// </summary>
        private Mock<IBookPurchaseRepository> _mockBookPurchaseRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockChart = new Mock<ILibraryReportChartDataProvider>();
            _mockCompanyListProvider = new Mock<ICompanyListProvider>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _target = new LibraryReportProvider("LI", _mockChart.Object, _mockCompanyListProvider.Object, _mockBookPurchaseRepository.Object)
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
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetChartDataWithNullRequestTest()
        {
            //Act
            var actual = _target.GetChart(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data when request does not have company data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetChartDataRequestWithoutCompanySelectionTest()
        {
            //Arrange
            _mockChart.Setup(x => x.GetChartData(It.IsAny<LibraryReportRequest>())).Returns(LibraryReportQuarterlyData);
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(string.Empty, false, 0, false)).Returns(CompanyData);

            //Act
            var actual = _target.GetChart(LibraryReportDataRequestWithoutCompanySelection);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(string.Empty, false, 0, false), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetChartDataRequestTest()
        {
            //Arrange
            _mockChart.Setup(x => x.GetChartData(It.IsAny<LibraryReportRequest>())).Returns(LibraryReportQuarterlyData);

            //Act
            var actual = _target.GetChart(LibraryReportDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for getting shop purchases chart data
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetShopPurchasesChartWithNullRequestTest()
        {
            //Act
            var actual = _target.GetShopPurchasesChart(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting shop purchases chart data when request does not have company data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetShopPurchasesChartDataRequestWithoutCompanySelectionTest()
        {
            //Arrange
            _mockChart.Setup(x => x.GetShopPurchasesChartData(It.IsAny<LibraryReportRequest>())).Returns(LibraryReportQuarterlyData);
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(string.Empty, false, 0, false)).Returns(CompanyData);

            //Act
            var actual = _target.GetShopPurchasesChart(LibraryShopPurchasesReportDataRequestWithoutCompanySelection);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(string.Empty, false, 0, false), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting shop purchases chart data
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetShopPurchasesChartDataRequestTest()
        {
            //Arrange
            _mockChart.Setup(x => x.GetShopPurchasesChartData(It.IsAny<LibraryReportRequest>())).Returns(LibraryReportQuarterlyData);

            //Act
            var actual = _target.GetShopPurchasesChart(LibraryShopPurchasesReportDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for getting library book sales statistics with null request
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetLibraryBookSalesStatisticsWithNullRequestTest()
        {
            //Act
            var actual = _target.GetLibraryBookSalesStatistics(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.TotalRecords);
        }

        /// <summary>
        /// Scenario: Test method for getting library book sales statistics when no company has been selected.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetLibraryBookSalesStatisticsWithAllCompanyTest()
        {
            //Arrange
            _mockBookPurchaseRepository.Setup(x => x.GetLibraryBookSalesStatistics(It.IsAny<Data.Repository.Publisher.Request.LibraryBookSalesStatisticsReportRequest>(), It.IsAny<int?>())).Returns(BookSalesStatistics);
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(string.Empty, false, 0, false)).Returns(CompanyData);

            //Act
            var actual = _target.GetLibraryBookSalesStatistics(BookStatisticsReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.TotalRecords);
            Assert.AreEqual("Test company - 1", actual.LibraryBookSalesStatistics.ElementAt(0).CompanyName);
            Assert.AreEqual(20, actual.LibraryBookSalesStatistics.ElementAt(0).TotalBooksPurchasedFromShop);
            Assert.AreEqual(1, actual.LibraryBookSalesStatistics.ElementAt(0).TotalLibraryConverterBooks);
            Assert.AreEqual(5, actual.LibraryBookSalesStatistics.ElementAt(0).TotalAllInBooks);
            Assert.AreEqual(0, actual.LibraryBookSalesStatistics.ElementAt(0).TotalCollectionAccessBooks);
            Assert.AreEqual(0, actual.LibraryBookSalesStatistics.ElementAt(0).TotalAnnualPackageBooks);
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(string.Empty, false, 0, false), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting library book sales statistics with selected company.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetLibraryBookSalesStatisticsWithSelectedCompanyTest()
        {
            //Arrange
            var request = BookStatisticsReportRequest;
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            _mockBookPurchaseRepository.Setup(x => x.GetLibraryBookSalesStatistics(It.IsAny<Data.Repository.Publisher.Request.LibraryBookSalesStatisticsReportRequest>(), It.IsAny<int?>())).Returns(BookSalesStatistics);
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(string.Empty, false, 0, false)).Returns(CompanyData);

            //Act
            var actual = _target.GetLibraryBookSalesStatistics(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.TotalRecords);
            Assert.AreEqual("Test company - 1", actual.LibraryBookSalesStatistics.ElementAt(0).CompanyName);
            Assert.AreEqual(20, actual.LibraryBookSalesStatistics.ElementAt(0).TotalBooksPurchasedFromShop);
            Assert.AreEqual(1, actual.LibraryBookSalesStatistics.ElementAt(0).TotalLibraryConverterBooks);
            Assert.AreEqual(5, actual.LibraryBookSalesStatistics.ElementAt(0).TotalAllInBooks);
            Assert.AreEqual(0, actual.LibraryBookSalesStatistics.ElementAt(0).TotalCollectionAccessBooks);
            Assert.AreEqual(0, actual.LibraryBookSalesStatistics.ElementAt(0).TotalAnnualPackageBooks);
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(string.Empty, false, 0, false), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for getting library book sales statistics when no data found.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetLibraryBookSalesStatisticsWhenNoDataFoundTest()
        {
            //Arrange
            var request = BookStatisticsReportRequest;
            request.StartOffset = 0;
            _mockBookPurchaseRepository.Setup(x => x.GetLibraryBookSalesStatistics(It.IsAny<Data.Repository.Publisher.Request.LibraryBookSalesStatisticsReportRequest>(), It.IsAny<int?>())).Returns((DataSet)null);
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(string.Empty, false, 0, false)).Returns((List<CompanyData>)null);

            //Act
            var actual = _target.GetLibraryBookSalesStatistics(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.TotalRecords);
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(string.Empty, false, 0, false), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static List<CompanyData> CompanyData => new List<CompanyData>
        {
            new CompanyData{CompanyId = 1,CompanyName = "Test1"},
            new CompanyData{CompanyId = 2,CompanyName = "Test2"},
            new CompanyData{CompanyId = 3,CompanyName = "Test3"}
        };

        /// <summary>
        /// Gets the library report data request without company selection.
        /// </summary>
        /// <value>
        /// The library report data request without company selection.
        /// </value>
        private static LibraryReportRequest LibraryReportDataRequestWithoutCompanySelection
        {
            get
            {
                const string startDate = "09/01/2019";
                const string endDate = "08/31/2020";
                var request = new LibraryReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = null
                };
                return request;
            }
        }

        /// <summary>
        /// Gets the library report data request.
        /// </summary>
        /// <value>
        /// The library report data request.
        /// </value>
        private static LibraryReportRequest LibraryReportDataRequest
        {
            get
            {
                const string startDate = "09/01/2019";
                const string endDate = "08/31/2020";
                var request = new LibraryReportRequest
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
        /// Gets the library report quarterly data.
        /// </summary>
        /// <value>
        /// The library report quarterly data.
        /// </value>
        private static LibraryReportData LibraryReportQuarterlyData
        {
            get
            {
                var libraryReportData = new LibraryReportData();
                libraryReportData.Charts.AddRange(AllChartData);
                libraryReportData.Years.AddRange(new List<string> { "2019-03", "2019-04", "2020-01", "2020-02", "2020-03" });
                return libraryReportData;
            }
        }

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
        /// Gets the order types.
        /// </summary>
        /// <value>
        /// The order types.
        /// </value>
        private static ICollection<string> OrderTypes => new List<string> 
        { 
            "SHOPPING_PAGE", "DIGIBIEB_ACCESS_RIGHT_PAGE_ANNUAL_PACKAGE", "DIGIBIEB_ACCESS_RIGHT_PAGE", "DIGIBIEB_OVERVIEW_PAGE", "SHOPPING_PAGE_CREDIT", "DIGIBIEB_ACCESS_RIGHT_PAGE_All_IN" 
        };

        /// <summary>
        /// Gets the library shop purchases report data request without company selection.
        /// </summary>
        /// <value>
        /// The library shop purchases report data request without company selection.
        /// </value>
        private static LibraryReportRequest LibraryShopPurchasesReportDataRequestWithoutCompanySelection
        {
            get
            {
                const string startDate = "09/01/2019";
                const string endDate = "08/31/2020";
                var request = new LibraryReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    ReportOption = SearchReportGroup.CurrentPeriod
                };
                request.OrderTypes.AddRange(new List<string> { OrderTypes.First(), OrderTypes.Last() });
                return request;
            }
        }

        /// <summary>
        /// Gets the library shop purchases report data request.
        /// </summary>
        /// <value>
        /// The library shop purchases report data request.
        /// </value>
        private static LibraryReportRequest LibraryShopPurchasesReportDataRequest
        {
            get
            {
                const string startDate = "09/01/2019";
                const string endDate = "08/31/2020";
                var request = new LibraryReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    ReportOption = SearchReportGroup.CurrentPeriod
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2 });
                request.OrderTypes.AddRange(new List<string> { OrderTypes.First(), OrderTypes.Last() });
                return request;
            }
        }

        /// <summary>
        /// Gets the library book sales statistics report request.
        /// </summary>
        /// <value>
        /// The library book sales statistics report request.
        /// </value>
        private static LibraryBookSalesStatisticsReportRequest BookStatisticsReportRequest
        {
            get
            {
                var request = new LibraryBookSalesStatisticsReportRequest
                {
                    StartDate = DateTime.Now.AddDays(-365).Date,
                    EndDate = DateTime.Now.Date,
                    PageSize = 50,
                    StartOffset= 1
                };
                request.Publishers.Add("Wolters Kluwer");
                request.PublicationTitles.Add("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019");
                return request;
            }
        }

        /// <summary>
        /// Book sales statistics.
        /// </summary>
        /// <returns>
        /// Returns book sales statistics
        /// </returns>
        private static DataSet BookSalesStatistics()
        {
            var BookStatisticsReport = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable.Columns.Add("CompanyName", typeof(string));
            dataTable.Columns.Add("TotalBooksPurchasedFromShop", typeof(int));
            dataTable.Columns.Add("TotalLibraryConverterBooks", typeof(int));
            dataTable.Columns.Add("TotalAllInBooks", typeof(int));
            dataTable.Columns.Add("TotalCollectionAccessBooks", typeof(int));
            dataTable.Columns.Add("TotalAnnualPackageBooks", typeof(int));
            dataTable.Columns.Add("TotalRows", typeof(int));

            var dataRow = dataTable.NewRow();
            dataRow["CompanyName"] = "Test company - 1";
            dataRow["TotalBooksPurchasedFromShop"] = 20;
            dataRow["TotalLibraryConverterBooks"] = 1;
            dataRow["TotalAllInBooks"] = 5;
            dataRow["TotalCollectionAccessBooks"] = 0;
            dataRow["TotalAnnualPackageBooks"] = 0;
            dataRow["TotalRows"] = 2;
            dataTable.Rows.Add(dataRow);

            dataRow = dataTable.NewRow();
            dataRow["CompanyName"] = "Test company - 2";
            dataRow["TotalBooksPurchasedFromShop"] = 10;
            dataRow["TotalLibraryConverterBooks"] = 5;
            dataRow["TotalAllInBooks"] = 15;
            dataRow["TotalCollectionAccessBooks"] = 10;
            dataRow["TotalAnnualPackageBooks"] = 2;
            dataRow["TotalRows"] = 2;
            dataTable.Rows.Add(dataRow);

            BookStatisticsReport.Tables.Add(dataTable);
            return BookStatisticsReport;
        }

        #endregion
    }
}
