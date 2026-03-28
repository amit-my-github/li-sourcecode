using LI.BusinessLayer.Report.CatalogUsage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.CatalogUsage;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.CatalogUsage
{
    /// <summary>
    /// Catalog usage report excel generator test class
    /// </summary>
    [TestClass]
    public class CatalogUsageReportExcelGeneratorTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private CatalogUsageReportExcelGenerator _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new CatalogUsageReportExcelGenerator("LI")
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

        #region Method

        /// <summary>
        /// Scenario: Request to export catalog usage report.
        /// Expectation: The Export function execute with report response and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void GetTotalUsageReportDataTest()
        {
            //Act
            var actual = _target.GetCatalogUsageReportData(CatalogUsageReportRequest, CatalogUsageReportResponse(), true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Request to export with total usage previous year report response model.
        /// Expectation: The Export function execute with total usage previous year report response and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void GetTotalUsageReportPreviousYearDataTest()
        {
            //Act
            var actual = _target.GetCatalogUsageReportData(CatalogUsageReportPreviousYearRequest, CatalogUsagePreviousYearReportResponse(), true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Request to export catalog check in checkout usage report.
        /// Expectation: The Export function execute with report response and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void GetCatalogCheckInCheckoutReportDataTest()
        {
            //Act
            var actual = _target.GetCatalogUsageReportData(CatalogCheckInCheckoutReportRequest, CatalogUsageReportResponse(), true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Request to export with catalog checkIn checkout previous year report response model.
        /// Expectation: The Export function execute with total usage previous year report response and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void GetCatalogCheckInCheckoutReportPreviousYearDataTest()
        {
            //Act
            var actual = _target.GetCatalogUsageReportData(CatalogCheckInCheckoutReportPreviousYearRequest, CatalogUsagePreviousYearReportResponse(), true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the catalog usage report request.
        /// </summary>
        /// <value>
        /// The catalog usage report request.
        /// </value>
        private static CatalogUsageReportRequest CatalogUsageReportRequest =>
            new CatalogUsageReportRequest
            {
                UserId = 115,
                StartDate = new DateTime(2021, 05, 12),
                EndDate = new DateTime(2022, 05, 12),
                ReportOption = SearchReportGroup.CurrentPeriod,
                ReportPeriod = ReportPeriod.Week,
                ReportType = CatalogUsageReportType.DocumentUsageReport
            };

        /// <summary>
        /// Gets the catalog usage report previous year request.
        /// </summary>
        /// <value>
        /// The catalog usage report previous year request.
        /// </value>
        private static CatalogUsageReportRequest CatalogUsageReportPreviousYearRequest =>
            new CatalogUsageReportRequest
            {
                UserId = 115,
                StartDate = new DateTime(2021, 05, 12),
                EndDate = new DateTime(2022, 05, 12),
                ReportOption = SearchReportGroup.PreviousYear,
                ReportPeriod = ReportPeriod.Week,
                ReportType = CatalogUsageReportType.DocumentUsageReport
            };

        /// <summary>
        /// Gets the catalog check in checkout report request.
        /// </summary>
        /// <value>
        /// The catalog check in checkout report request.
        /// </value>
        private static CatalogUsageReportRequest CatalogCheckInCheckoutReportRequest =>
            new CatalogUsageReportRequest
            {
                UserId = 115,
                StartDate = new DateTime(2021, 05, 12),
                EndDate = new DateTime(2022, 05, 12),
                ReportOption = SearchReportGroup.CurrentPeriod,
                ReportPeriod = ReportPeriod.Month,
                ReportType = CatalogUsageReportType.CheckInCheckOutReport
            };

        /// <summary>
        /// Gets the catalog check in checkout report previous year request.
        /// </summary>
        /// <value>
        /// The catalog check in checkout report previous year request.
        /// </value>
        private static CatalogUsageReportRequest CatalogCheckInCheckoutReportPreviousYearRequest =>
            new CatalogUsageReportRequest
            {
                UserId = 115,
                StartDate = new DateTime(2021, 05, 12),
                EndDate = new DateTime(2022, 05, 12),
                ReportOption = SearchReportGroup.PreviousYear,
                ReportPeriod = ReportPeriod.Week,
                ReportType = CatalogUsageReportType.CheckInCheckOutReport
            };

        /// <summary>
        /// Catalogs the usage report response.
        /// </summary>
        /// <returns>
        /// Returns Catalog usage report response
        /// </returns>
        private static CatalogUsageReportResponse CatalogUsageReportResponse()
        {
            var catalogUsageResponse = new CatalogUsageReportResponse();
            catalogUsageResponse.Charts.AddRange(ChartData);
            catalogUsageResponse.Years.Add("2022");
            return catalogUsageResponse;
        }

        /// <summary>
        /// Catalogs the usage previous year report response.
        /// </summary>
        /// <returns>
        /// Returns Catalog usage report response
        /// </returns>
        private static CatalogUsageReportResponse CatalogUsagePreviousYearReportResponse()
        {
            var catalogUsageResponse = new CatalogUsageReportResponse();
            catalogUsageResponse.PreviousYearChartData.AddRange(PreviousYearChartData);
            catalogUsageResponse.Years.Add("2022");
            return catalogUsageResponse;
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        private static ICollection<ChartData> ChartData =>
            new List<ChartData>
            {
                new ChartData {Name = "2022-5", Count = 10},
                new ChartData {Name = "2022-6", Count = 10},
                new ChartData {Name = "2022-7", Count = 10},
                new ChartData {Name = "2022-8", Count = 10}
            };

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        private static List<ChartData> PreviousYearChartData => new List<ChartData>
        {
            new ChartData {Name = "2021-3", Count = 10},
            new ChartData {Name = "2021-4", Count = 10},
            new ChartData {Name = "2021-5", Count = 10},
            new ChartData {Name = "2021-6", Count = 10}
        };

        #endregion
    }
}
