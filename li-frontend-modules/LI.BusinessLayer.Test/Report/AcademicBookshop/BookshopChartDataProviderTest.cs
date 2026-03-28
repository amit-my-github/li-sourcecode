using LI.BusinessLayer.Report.AcademicBookshop;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Repository.AcademicBookshop;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.AcademicBookshop
{
    /// <summary>
    /// Bookshop chart provider test class.
    /// </summary>
    [TestClass]
    public class BookshopChartDataProviderTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IBookshopChartDataProvider _target;

        /// <summary>
        /// The mock query generator
        /// </summary>
        private Mock<IBookshopOrderRepository> _mockBookshopOrderRepository;

        /// <summary>
        /// The mock result parser
        /// </summary>
        private Mock<IResultParser> _mockResultParser;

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
            _mockBookshopOrderRepository = new Mock<IBookshopOrderRepository>();
            _mockResultParser = new Mock<IResultParser>();
            _target = new BookshopChartDataProvider("LI", _mockBookshopOrderRepository.Object, _mockResultParser.Object)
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
        /// Scenario: GetShopPurchaseReportData method null test
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetShopPurchaseReportNullTest()
        {
            //Act
            var actual = _target.GetShopPurchaseReportData(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Charts.Count);
        }

        /// <summary>
        /// Scenario: Test GetShopPurchaseReportData method
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetShopPurchaseReportDataTest()
        {
            //Arrange
            var request = GetBookshopReportRequest();
            _mockBookshopOrderRepository.Setup(x => x.GetBookshopPurchaseStatistics(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<ICollection<string>>(), It.IsAny<ICollection<string>>(), It.IsAny<ICollection<int>>())).Returns(BookshopPurchaseStatistics);
            _mockResultParser.Setup(x => x.Parse(It.IsAny<DataSet>(), It.IsAny<BookshopReportDataRequest>())).Returns(BookshopReportResponse());

            //Act
            var actual = _target.GetShopPurchaseReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Charts);
            Assert.AreEqual(4, actual.Charts.Count);
            Assert.IsNotNull(actual.Years);
            Assert.AreEqual(2, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test GetShopPurchaseReportData method for previous year
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetShopPurchasePreviousYearReportDataTest()
        {
            //Arrange
            var request = GetBookshopPreviousYearReportRequest();
            _mockBookshopOrderRepository.Setup(x => x.GetBookshopPurchaseStatistics(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<ICollection<string>>(), It.IsAny<ICollection<string>>(), It.IsAny<ICollection<int>>())).Returns(BookshopPurchasePreviousYearStatistics);
            _mockResultParser.Setup(x => x.Parse(It.IsAny<DataSet>(), It.IsAny<BookshopReportDataRequest>())).Returns(BookshopPreviousYearReportResponse());

            //Act
            var actual = _target.GetShopPurchaseReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Charts);
            Assert.AreEqual(4, actual.Charts.Count);
            Assert.IsNotNull(actual.PreviousYearChartData);
            Assert.AreEqual(4, actual.PreviousYearChartData.Count);
            Assert.IsNotNull(actual.Years);
            Assert.AreEqual(2, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: GetShopEarningReportData method null test
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetShopEarningReportNullTest()
        {
            //Act
            var actual = _target.GetShopEarningReportData(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Charts.Count);
        }

        /// <summary>
        /// Scenario: Test GetShopEarningReportData method
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetShopEarningReportDataTest()
        {
            //Arrange
            var request = GetBookshopReportRequest();
            _mockBookshopOrderRepository.Setup(x => x.GetBookshopEarningStatistics(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<ICollection<string>>(), It.IsAny<ICollection<string>>(), It.IsAny<ICollection<int>>())).Returns(BookshopEarningStatistics);
            _mockResultParser.Setup(x => x.Parse(It.IsAny<DataSet>(), It.IsAny<BookshopReportDataRequest>())).Returns(BookshopReportResponse());

            //Act
            var actual = _target.GetShopEarningReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Charts);
            Assert.AreEqual(4, actual.Charts.Count);
            Assert.IsNotNull(actual.Years);
            Assert.AreEqual(2, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test GetShopEarningReportData method for previous year
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetShopEarningPreviousYearReportDataTest()
        {
            //Arrange
            var request = GetBookshopPreviousYearReportRequest();
            _mockBookshopOrderRepository.Setup(x => x.GetBookshopEarningStatistics(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<ICollection<string>>(), It.IsAny<ICollection<string>>(), It.IsAny<ICollection<int>>())).Returns(BookshopEarningPreviousYearStatistics);
            _mockResultParser.Setup(x => x.Parse(It.IsAny<DataSet>(), It.IsAny<BookshopReportDataRequest>())).Returns(BookshopPreviousYearReportResponse());

            //Act
            var actual = _target.GetShopEarningReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Charts);
            Assert.AreEqual(4, actual.Charts.Count);
            Assert.IsNotNull(actual.PreviousYearChartData);
            Assert.AreEqual(4, actual.PreviousYearChartData.Count);
            Assert.IsNotNull(actual.Years);
            Assert.AreEqual(2, actual.Years.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the bookshop previous year report request.
        /// </summary>
        /// <returns>
        /// Returns Bookshop report data request
        /// </returns>
        private static BookshopReportDataRequest GetBookshopPreviousYearReportRequest()
        {
            var request = new BookshopReportDataRequest
            {
                ReportPeriod = ReportPeriod.Quarter,
                ReportOption = SearchReportGroup.PreviousYear,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            request.Publishers.AddRange(new List<string> { "Kluwer", "Diversion", "BJU", "CROW", "Bibis" });
            return request;
        }

        /// <summary>
        /// Gets the bookshop report request.
        /// </summary>
        /// <returns>
        /// Returns Bookshop report data request
        /// </returns>
        private static BookshopReportDataRequest GetBookshopReportRequest()
        {
            var request = new BookshopReportDataRequest
            {
                ReportPeriod = ReportPeriod.Quarter,
                ReportOption = SearchReportGroup.CurrentPeriod,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            request.Publishers.AddRange(new List<string> { "Kluwer", "Diversion", "BJU", "CROW", "Bibis" });
            return request;
        }

        /// <summary>
        /// Bookshops the purchase Statistics.
        /// </summary>
        /// <returns>
        /// Returns bookshop purchase yearly data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet BookshopPurchasePreviousYearStatistics()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture, TableName = "CurrentYearData" };
            table.Columns.Add("Year", typeof(string));
            table.Columns.Add("ReportPeriod", typeof(int));
            table.Columns.Add("TotalCount", typeof(int));
            var row = table.NewRow();
            row["Year"] = "2022";
            row["ReportPeriod"] = 2;
            row["TotalCount"] = 21;
            table.Rows.Add(row);
            data.Tables.Add(table);
            var table1 = new DataTable { TableName = "PreviousYearData", Locale = CultureInfo.InvariantCulture };
            table1.Columns.Add("Year", typeof(string));
            table1.Columns.Add("ReportPeriod", typeof(int));
            table1.Columns.Add("TotalCount", typeof(int));
            var row1 = table1.NewRow();
            row1["Year"] = "2021";
            row1["ReportPeriod"] = 2;
            row1["TotalCount"] = 21;
            table1.Rows.Add(row1);
            data.Tables.Add(table1);
            return data;
        }

        /// <summary>
        /// Bookshops the purchase Statistics.
        /// </summary>
        /// <returns>
        /// Returns bookshop purchase data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet BookshopPurchaseStatistics()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture , TableName = "CurrentYearData" };
            table.Columns.Add("Year", typeof(string));
            table.Columns.Add("ReportPeriod", typeof(int));
            table.Columns.Add("TotalCount", typeof(int));
            var row = table.NewRow();
            row["Year"] = "2022";
            row["ReportPeriod"] = 2;
            row["TotalCount"] = 21;
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Bookshops the report response.
        /// </summary>
        /// <returns>
        /// Returns bookshop purchase response
        /// </returns>
        private static BookshopReportResponse BookshopReportResponse()
        {
            var bookshopReportResponse = new BookshopReportResponse();
            bookshopReportResponse.Charts.AddRange(ChartData);
            bookshopReportResponse.Years.AddRange(Years);
            return bookshopReportResponse;
        }

        /// <summary>
        /// Bookshops the previous year report response.
        /// </summary>
        /// <returns>
        /// Returns bookshop purchase yearly response
        /// </returns>
        private static BookshopReportResponse BookshopPreviousYearReportResponse()
        {
            var bookshopReportResponse = new BookshopReportResponse();
            bookshopReportResponse.PreviousYearChartData.AddRange(PreviousYearChartData);
            bookshopReportResponse.Charts.AddRange(ChartData);
            bookshopReportResponse.Years.AddRange(Years);
            return bookshopReportResponse;
        }

        /// <summary>
        /// Bookshops the earning Statistics.
        /// </summary>
        /// <returns>
        /// Returns bookshop earning data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet BookshopEarningStatistics()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture, TableName = "CurrentYearData" };
            table.Columns.Add("Year", typeof(string));
            table.Columns.Add("ReportPeriod", typeof(int));
            table.Columns.Add("TotalEarnings", typeof(decimal));
            var row = table.NewRow();
            row["Year"] = "2022";
            row["ReportPeriod"] = 2;
            row["TotalEarnings"] = 21.0m;
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Bookshops the earning Statistics.
        /// </summary>
        /// <returns>
        /// Returns bookshop earning yearly data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet BookshopEarningPreviousYearStatistics()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture, TableName = "CurrentYearData" };
            table.Columns.Add("Year", typeof(string));
            table.Columns.Add("ReportPeriod", typeof(int));
            table.Columns.Add("TotalEarnings", typeof(decimal));
            var row = table.NewRow();
            row["Year"] = "2022";
            row["ReportPeriod"] = 2;
            row["TotalEarnings"] = 21.0m;
            table.Rows.Add(row);
            data.Tables.Add(table);
            var table1 = new DataTable { TableName = "PreviousYearData", Locale = CultureInfo.InvariantCulture };
            table1.Columns.Add("Year", typeof(string));
            table1.Columns.Add("ReportPeriod", typeof(int));
            table1.Columns.Add("TotalEarnings", typeof(int));
            var row1 = table1.NewRow();
            row1["Year"] = "2021";
            row1["ReportPeriod"] = 2;
            row1["TotalEarnings"] = 21.0m;
            table1.Rows.Add(row1);
            data.Tables.Add(table1);
            return data;
        }

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        private static ICollection<BookshopChartData> PreviousYearChartData
        {
            get
            {
                return new List<BookshopChartData>
                {
                    new BookshopChartData {Name = "2021-5", Count = 10},
                    new BookshopChartData {Name = "2021-6", Count = 10},
                    new BookshopChartData {Name = "2021-7", Count = 10},
                    new BookshopChartData {Name = "2021-8", Count = 10}
                };
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        private static ICollection<BookshopChartData> ChartData
        {
            get
            {
                return new List<BookshopChartData>
                {
                    new BookshopChartData {Name = "2022-5", Count = 10},
                    new BookshopChartData {Name = "2022-6", Count = 10},
                    new BookshopChartData {Name = "2022-7", Count = 10},
                    new BookshopChartData {Name = "2022-8", Count = 10}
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
                    "2021","2022"

                };
            }
        }

        #endregion

    }
}
