using LI.BusinessLayer.Report.AcademicBookshop;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.AcademicBookshop
{
    /// <summary>
    /// Result parser test class.
    /// </summary>
    [TestClass]
    public class ResultParserTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IResultParser _target;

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
            _target = new ResultParser("LI")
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
        /// Scenario: Method of parsing the data for chart null test
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ParserNullTest()
        {
            //Act
            var actual = _target.Parse(null, null);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the data for chart
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ParserPreviousYearTest()
        {
            //Act
            var actual = _target.Parse(BookshopPreviousYearMetadata(), GetBookshopPreviousYearReportRequest());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.PreviousYearChartData);
            Assert.IsNotNull(actual.Charts);
            Assert.AreEqual(55, actual.Charts.Count);
        }
        
        /// <summary>
        /// Scenario: Test method of parsing the data for chart
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ParserTest()
        {
            //Act
            var actual = _target.Parse(BookshopMetadata(), GetBookshopReportRequest());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Charts);
            Assert.AreEqual(6, actual.Charts.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the data for chart when result null 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void ParserYearlyTest()
        {
            //Act
            var actual = _target.Parse(BookshopYearlyMetadata(), GetBookshopYearlyReportRequest());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Charts);
            Assert.AreEqual(1, actual.Charts.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the data for chart when result null 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void ParserQuarterTest()
        {
            //Act
            var actual = _target.Parse(BookshopMetadata(), GetBookshopQuarterReportRequest());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Charts);
            Assert.AreEqual(2, actual.Charts.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Bookshops metadata.
        /// </summary>
        /// <returns>
        /// Returns bookshop metadata.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet BookshopMetadata()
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
            return data;
        }

        /// <summary>
        /// Bookshops yearly metadata.
        /// </summary>
        /// <returns>
        /// Returns bookshop yearly metadata.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet BookshopYearlyMetadata()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture, TableName = "CurrentYearData" };
            table.Columns.Add("ReportPeriod", typeof(string));
            table.Columns.Add("TotalCount", typeof(int));
            var row = table.NewRow();
            row["ReportPeriod"] = "2022";
            row["TotalCount"] = 21;
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Bookshops metadata.
        /// </summary>
        /// <returns>
        /// Returns bookshop metadata.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet BookshopPreviousYearMetadata()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture, TableName = "CurrentYearData" };
            table.Columns.Add("Year", typeof(string));
            table.Columns.Add("ReportPeriod", typeof(int));
            table.Columns.Add("TotalCount", typeof(int));
            var row = table.NewRow();
            row["Year"] = "2022";
            row["ReportPeriod"] = 22;
            row["TotalCount"] = 21;
            table.Rows.Add(row);
            data.Tables.Add(table);
            var table1 = new DataTable { TableName = "PreviousYearData", Locale = CultureInfo.InvariantCulture };
            table1.Columns.Add("Year", typeof(string));
            table1.Columns.Add("ReportPeriod", typeof(int));
            table1.Columns.Add("TotalCount", typeof(int));
            var row1 = table1.NewRow();
            row1["Year"] = "2022";
            row1["ReportPeriod"] = 22;
            row1["TotalCount"] = 21;
            table1.Rows.Add(row1);
            data.Tables.Add(table1);
            return data;
        }

        /// <summary>
        /// Gets the bookshop report request.
        /// </summary>
        /// <returns>Bookshop report request</returns>
        private static BookshopReportDataRequest GetBookshopPreviousYearReportRequest()
        {
            var request = new BookshopReportDataRequest
            {
                ReportPeriod = ReportPeriod.Week,
                ReportOption = SearchReportGroup.PreviousYear,
                StartDate = new DateTime(2021, 06, 20, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2022, 06, 20, 0, 0, 0, DateTimeKind.Unspecified)
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            request.Publishers.AddRange(new List<string> { "Kluwer", "Diversion", "BJU", "CROW", "Bibis" });
            return request;
        }

        /// <summary>
        /// Gets the bookshop report request.
        /// </summary>
        /// <returns>The bookshop report request</returns>
        private static BookshopReportDataRequest GetBookshopQuarterReportRequest()
        {
            var request = new BookshopReportDataRequest
            {
                ReportPeriod = ReportPeriod.Quarter,
                ReportOption = SearchReportGroup.PreviousYear,
                StartDate = new DateTime(2022, 01, 20, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2022, 06, 20, 0, 0, 0, DateTimeKind.Unspecified)
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            request.Publishers.AddRange(new List<string> { "Kluwer", "Diversion", "BJU", "CROW", "Bibis" });
            return request;
        }

        /// <summary>
        /// Gets the bookshop report request.
        /// </summary>
        /// <returns>The bookshop report request</returns>
        private static BookshopReportDataRequest GetBookshopYearlyReportRequest()
        {
            var request = new BookshopReportDataRequest
            {
                ReportPeriod = ReportPeriod.Year,
                ReportOption = SearchReportGroup.PreviousYear,
                StartDate = new DateTime(2022, 01, 20, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2022, 06, 20, 0, 0, 0, DateTimeKind.Unspecified)
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            request.Publishers.AddRange(new List<string> { "Kluwer", "Diversion", "BJU", "CROW", "Bibis" });
            return request;
        }

        /// <summary>
        /// Gets the bookshop report request.
        /// </summary>
        /// <returns>The bookshop report request</returns>
        private static BookshopReportDataRequest GetBookshopReportRequest()
        {
            var request = new BookshopReportDataRequest
            {
                ReportPeriod = ReportPeriod.Month,
                ReportOption = SearchReportGroup.CurrentPeriod,
                StartDate = new DateTime(2022, 01, 20, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2022, 06, 20, 0, 0, 0, DateTimeKind.Unspecified)
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            request.Publishers.AddRange(new List<string> { "Kluwer", "Diversion", "BJU", "CROW", "Bibis" });
            return request;
        }

        #endregion

    }
}
