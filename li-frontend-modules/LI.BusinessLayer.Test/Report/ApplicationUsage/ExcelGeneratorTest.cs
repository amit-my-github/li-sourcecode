using LI.BusinessLayer.Report.ApplicationUsage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;
using SearchType = LI.Data.Entity.SearchType;

namespace LI.BusinessLayer.Test.Report.ApplicationUsage
{
    /// <summary>
    /// Excel generator test class.
    /// </summary>
    [TestClass]
    public class ExcelGeneratorTest : TestBase
    {
        #region Member variables

        private ExcelGenerator _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new ExcelGenerator("LI")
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
        /// Scenario: Test method for getting export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetExportTest()
        {
            //Act
            var actual = _target.Export(ApplicationUsageReportRequest, ExportReportData, SearchTypes);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return empty..
        /// </summary>
        [TestMethod]
        public void GetExportForNullRequestTest()
        {
            //Act
            var actual = _target.Export(null, ExportReportData, SearchTypes);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the get application usage report request.
        /// </summary>
        /// <value>
        /// The get application usage report request.
        /// </value>
        private static ApplicationUsageReportRequest ApplicationUsageReportRequest
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        private static ExportReportData ExportReportData => new ExportReportData
        {
            WeeklyData = ExportDataWeekly,
            QuarterlyData = ExportDataQuarterly,
            MonthlyData = ExportDataMonthly,
            YearlyData = ExportDataYearly,
            ExportMonthlyData = ExportDataMonthly,
            ExportMonthlyUserData = ExportDataMonthly,
            ExportWeeklyUserData = ExportDataWeekly,
            ExportWeeklyData = ExportDataWeekly,
            ExportYearlyData = ExportDataYearly,
            ExportYearlyUserData = ExportDataYearly,
            ExportQuarterlyData = ExportDataQuarterly,
            ExportQuarterlyUserData = ExportDataQuarterly,
        };

        /// <summary>
        /// Gets the export data weekly.
        /// </summary>
        /// <value>
        /// The export data weekly.
        /// </value>
        private static List<ExportData> ExportDataWeekly => new List<ExportData>
        {
            new ExportData{ReportType = "2015-1",TotalSearchTypes = TotalSearchTypes},
        };

        /// <summary>
        /// Gets the export data monthly.
        /// </summary>
        /// <value>
        /// The export data monthly.
        /// </value>
        private static List<ExportData> ExportDataMonthly => new List<ExportData>
        {
            new ExportData{ReportType = "2015-02",TotalSearchTypes = TotalSearchTypes},
        };

        /// <summary>
        /// Gets the export data quarterly.
        /// </summary>
        /// <value>
        /// The export data quarterly.
        /// </value>
        private static List<ExportData> ExportDataQuarterly => new List<ExportData>
        {
            new ExportData{ReportType = "2015-01",TotalSearchTypes = TotalSearchTypes},
        };

        /// <summary>
        /// Gets the export data yearly.
        /// </summary>
        /// <value>
        /// The export data yearly.
        /// </value>
        private static List<ExportData> ExportDataYearly => new List<ExportData>
        {
            new ExportData{ReportType = "2015",TotalSearchTypes = TotalSearchTypes},
        };

        /// <summary>
        /// Gets the search types.
        /// </summary>
        /// <value>
        /// The search types.
        /// </value>
        private static List<SearchType> SearchTypes => new List<SearchType>
        {
            new SearchType{SearchTypeID = 1,Name = "Test1"},
            new SearchType{SearchTypeID = 22,Name = "Test2"},
            new SearchType{SearchTypeID = 23,Name = "Test3"},
            new SearchType{SearchTypeID = 54,Name = "Test4"}
        };

        /// <summary>
        /// Gets the search types.
        /// </summary>
        /// <value>
        /// The search types.
        /// </value>
        private static Dictionary<string, int> TotalSearchTypes => new Dictionary<string, int>
        {
            {"Test1",1},
            {"Test" , 9},
            {"Test 3" , 10}
        };

        #endregion

    }
}
