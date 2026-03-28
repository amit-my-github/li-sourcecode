using LI.BusinessLayer.Report.Search;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using SearchType = LI.Data.Entity.SearchType;

namespace LI.BusinessLayer.Test.Report.Search
{
    /// <summary>
    /// Excel generator test class
    /// </summary>
    [TestClass]
    public class ExcelGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IExcelGenerator _target;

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

        #region Methods

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void ExportForNullRequestTest()
        {
            //Act
            var actual = _target.Export(null, ExportReport, SearchTypes);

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
            var actual = _target.Export(GetSearchReportRequest, ExportReport, SearchTypes);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Test method for getting monthly export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetMonthlyExportTest()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.ReportPeriod = Core.Solr.Field.AppUsageIndex.Month;
            request.ReportOption = SearchReportGroup.CurrentPeriod;

            //Act
            var actual = _target.Export(request, ExportReport, SearchTypes);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Test method for getting yearly export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetYearlyExportTest()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.ReportPeriod = Core.Solr.Field.AppUsageIndex.Year;
            request.ReportOption = SearchReportGroup.CurrentPeriod;

            //Act
            var actual = _target.Export(request, ExportReport, SearchTypes);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Test method for getting quarterly export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetQuarterlyExportTest()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.ReportPeriod = Core.Solr.Field.AppUsageIndex.Quarter;
            request.ReportOption = SearchReportGroup.CurrentPeriod;

            //Act
            var actual = _target.Export(request, ExportReport, SearchTypes);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Test method for getting weekly export with previous year data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetWeeklyExportWithPreviousYearTest()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;

            //Act
            var actual = _target.Export(request, ExportReport, SearchTypes);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Test method for getting weekly export with unique user data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetWeeklyExportWithUniqueUserTest()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.IsApplyUniqueUser = true;

            //Act
            var actual = _target.Export(request, ExportReport, SearchTypes);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3955, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting monthly export with unique user data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetMonthlyExportWithUniqueUserTest()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.IsApplyUniqueUser = true;
            request.ReportPeriod = Core.Solr.Field.AppUsageIndex.Month;
            request.ReportOption = SearchReportGroup.CurrentPeriod;

            //Act
            var actual = _target.Export(request, ExportReport, SearchTypes);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3955, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting yearly export with unique user data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetYearlyExportWithUniqueUserTest()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.IsApplyUniqueUser = true;
            request.ReportPeriod = Core.Solr.Field.AppUsageIndex.Year;
            request.ReportOption = SearchReportGroup.CurrentPeriod;

            //Act
            var actual = _target.Export(request, ExportReport, SearchTypes);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3948, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting quarterly export with unique user data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetQuarterlyExportWithUniqueUserTest()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.IsApplyUniqueUser = true;
            request.ReportPeriod = Core.Solr.Field.AppUsageIndex.Quarter;
            request.ReportOption = SearchReportGroup.CurrentPeriod;

            //Act
            var actual = _target.Export(request, ExportReport, SearchTypes);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3955, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for exports the previous year weekly with unique user data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportPreviousYearWeeklyWithUniqueUserTest()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.IsApplyUniqueUser = true;
            request.ReportOption = SearchReportGroup.PreviousYear;

            //Act
            var actual = _target.Export(request, ExportReport, SearchTypes);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4552, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void ExportFrequentSearchesForNullRequestTest()
        {
            //Act
            var actual = _target.ExportFrequentSearches(null, ExportReport);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for exports the frequent searches data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportFrequentSearchesTest()
        {
            //Act
            var actual = _target.ExportFrequentSearches(GetSearchReportRequestForFrequentSearch, FrequentSearchReportData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4240, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void ExportSearchPerformanceForNullRequestTest()
        {
            //Act
            var actual = _target.ExportSearchPerformance(null, ExportReport);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for exports the search performance
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportSearchPerformanceTest()
        {
            //Act
            var actual = _target.ExportSearchPerformance(GetSearchReportRequestForSearchPerformance, ExportReport);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3857, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for exports the search performance with previous year data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportSearchPerformanceWithPreviousYearTest()
        {
            //Arrange
            var request = GetSearchReportRequestForSearchPerformance;
            request.ReportOption = SearchReportGroup.PreviousYear;

            //Act
            var actual = _target.ExportSearchPerformance(request, ExportReport);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4413, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for exports yearly the search performance
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportYearlySearchPerformanceTest()
        {
            //Arrange
            var request = GetSearchReportRequestForSearchPerformance;
            request.ReportPeriod = Core.Solr.Field.AppUsageIndex.Year;

            //Act
            var actual = _target.ExportSearchPerformance(request, ExportReport);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3849, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for exports weekly the search performance
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportWeeklySearchPerformanceTest()
        {
            //Arrange
            var request = GetSearchReportRequestForSearchPerformance;
            request.ReportPeriod = Core.Solr.Field.AppUsageIndex.Week;

            //Act
            var actual = _target.ExportSearchPerformance(request, ExportReport);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3855, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for exports monthly the search performance
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportMonthlySearchPerformanceTest()
        {
            //Arrange
            var request = GetSearchReportRequestForSearchPerformance;
            request.ReportPeriod = Core.Solr.Field.AppUsageIndex.Month;

            //Act
            var actual = _target.ExportSearchPerformance(request, ExportReport);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3857, actual.Length);
        }
        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void ExportTotalSearchesPerSegmentForNullRequestTest()
        {
            //Act
            var actual = _target.ExportTotalSearchesPerSegment(null, ExportReport);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for exports the total searches per segment
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportTotalSearchesPerSegmentTest()
        {
            //Act
            var actual = _target.ExportTotalSearchesPerSegment(SearchesPerSegmentReportRequest, ExportSearchesPerSegmentData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3882, actual.Length);
        }

        #endregion

        #region TestData     

        /// <summary>
        /// Gets the searches per segment report request.
        /// </summary>
        /// <value>
        /// The searches per segment report request.
        /// </value>
        public static SearchReportRequest SearchesPerSegmentReportRequest => new SearchReportRequest
        {
            StartDate = new DateTime(2020, 03, 23),
            EndDate = new DateTime(2020, 04, 24)
        };

        /// <summary>
        /// Gets the searches per segment data.
        /// </summary>
        /// <value>
        /// The searches per segment data.
        /// </value>
        private static ICollection<SegmentChartData> SearchesPerSegmentData => new List<SegmentChartData>
        {
            new SegmentChartData {Count = 0, Key = "0.0", Name = "CustomerSegmentUnit", ParentKey = ""},
            new SegmentChartData {Count = 6, Key = "leg", Name = "Legal", ParentKey = "0.0"},
            new SegmentChartData {Count = 6, Key = "reprorights", Name = "Reprorights", ParentKey = "leg"}
        };

        /// <summary>
        /// Gets the export searches per segment data.
        /// </summary>
        /// <value>
        /// The export searches per segment data.
        /// </value>
        private static ExportReport ExportSearchesPerSegmentData
        {
            get
            {
                var exportReport = new ExportReport();
                exportReport.ExportSegmentChartData.AddRange(SearchesPerSegmentData);
                return exportReport;
            }
        }

        /// <summary>
        /// Gets the get search report request for search performance.
        /// </summary>
        /// <value>
        /// The get search report request for search performance.
        /// </value>
        private static SearchReportRequest GetSearchReportRequestForSearchPerformance
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    ApplicationId = 1,
                    StartDate = new DateTime(2021, 10, 29),
                    EndDate = new DateTime(2021, 11, 29),
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Quarter,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    IsApplySearchPerformance = true
                };
                return searchReportRequest;
            }
        }


        /// <summary>
        /// Gets the export report.
        /// </summary>
        /// <value>
        /// The export report.
        /// </value>
        private static ExportReport ExportReport
        {
            get
            {
                var exportReport = new ExportReport();
                exportReport.ExportReportData.AddRange(ExportReportData);
                exportReport.ExportPreviousYearReportData.AddRange(ExportPreviousYearReportData);
                exportReport.ExportUniqueUserData.AddRange(ExportUniqueUserData);
                exportReport.ExportPreviousYearUniqueUserData.AddRange(ExportPreviousYearUniqueUserData);
                exportReport.ExportChartData.AddRange(ExportChartData);
                exportReport.PreviousYearExportChartData.AddRange(PreviousYearExportChartData);
                return exportReport;
            }
        }

        /// <summary>
        /// Gets the search types.
        /// </summary>
        /// <value>
        /// The search types.
        /// </value>
        private static ICollection<SearchType> SearchTypes => new List<SearchType> { new SearchType { SearchTypeID = 1, Name = "Test1" }, new SearchType { SearchTypeID = 22, Name = "Test2" }, new SearchType { SearchTypeID = 52, Name = "Test3" } };

        /// <summary>
        /// Gets the get search report request.
        /// </summary>
        /// <value>
        /// The get search report request.
        /// </value>
        private static SearchReportRequest GetSearchReportRequest
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    ApplicationId = 1,
                    StartDate = new DateTime(2021, 02, 23),
                    EndDate = new DateTime(2022, 01, 24),
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod
                };
                searchReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return searchReportRequest;
            }
        }

        /// <summary>
        /// Gets the export report data.
        /// </summary>
        /// <value>
        /// The export report data.
        /// </value>
        private static ICollection<ExportData> ExportReportData
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{ Year = 2022, Subtype = 1, SearchTypeId = 1, SearchesTotal = 10 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2022, Subtype = 1, SearchTypeId = 2, SearchesTotal = 20 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2022, Subtype = 1, SearchTypeId = 3, SearchesTotal = 30 ,TotalSearchTypes = TotalSearchTypes }
                };
            }
        }

        /// <summary>
        /// Gets the export previous year report data.
        /// </summary>
        /// <value>
        /// The export previous year report data.
        /// </value>
        private static ICollection<ExportData> ExportPreviousYearReportData
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{ Year = 2021, Subtype = 2, SearchTypeId = 1, SearchesTotal = 10 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, Subtype = 2, SearchTypeId = 2, SearchesTotal = 20 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, Subtype = 2, SearchTypeId = 3, SearchesTotal = 30 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, Subtype = 2, SearchTypeId = 4, SearchesTotal = 40 ,TotalSearchTypes = TotalSearchTypes }
                };
            }
        }

        /// <summary>
        /// Gets the export unique user data.
        /// </summary>
        /// <value>
        /// The export unique user data.
        /// </value>
        private static ICollection<ExportData> ExportUniqueUserData
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{ Year = 2021, Subtype = 3, SearchTypeId = 1, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, Subtype = 3, SearchTypeId = 2, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, Subtype = 3, SearchTypeId = 3, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, Subtype = 3, SearchTypeId = 4, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes }
                };
            }
        }

        /// <summary>
        /// Gets the export previous year unique user data.
        /// </summary>
        /// <value>
        /// The export previous year unique user data.
        /// </value>
        private static ICollection<ExportData> ExportPreviousYearUniqueUserData
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{ Year = 2021, SearchTypeId = 1, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, SearchTypeId = 2, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, SearchTypeId = 3, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, SearchTypeId = 4, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes }
                };
            }
        }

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

        /// <summary>
        /// Gets the search report request for frequent search.
        /// </summary>
        /// <returns>
        /// The search report request for frequent search.
        /// </returns>
        private static SearchReportRequest GetSearchReportRequestForFrequentSearch
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    StartDate = new DateTime(2019, 03, 23),
                    EndDate = new DateTime(2020, 04, 24),
                    DisplayLimit = 20
                };
                searchReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return searchReportRequest;
            }
        }

        /// <summary>
        /// Gets the frequent search report data.
        /// </summary>
        /// <value>
        /// The frequent search report data.
        /// </value>
        private static ExportReport FrequentSearchReportData
        {
            get
            {
                var exportReport = new ExportReport();
                exportReport.SearchData.AddRange(FrequentSearchChartData);
                return exportReport;
            }
        }

        /// <summary>
        /// Gets the frequent search chart data.
        /// </summary>
        /// <value>
        /// The frequent search chart data.
        /// </value>
        private static List<SearchData> FrequentSearchChartData => new List<SearchData>
        {
            new SearchData { SearchText = " artikel", Count= 1 },
            new SearchData { SearchText = " boek 1", Count= 1 },
            new SearchData { SearchText = " bw 6=162", Count= 1 },
            new SearchData { SearchText = " lokale bekendmakingen - oldebroek - 11-7-2019", Count= 1 },
            new SearchData { SearchText = " sf alert 14 oct", Count= 1 },
            new SearchData { SearchText = " software rechten", Count= 2 },
            new SearchData { SearchText = " test entry for", Count= 1 },
            new SearchData { SearchText = "\"recht auto\"", Count= 1 },
            new SearchData { SearchText = "\"recht\"rech\"", Count= 1 },
            new SearchData { SearchText = "\"recht\"rech\" gdgd", Count= 1 },
            new SearchData { SearchText = "\"recht\"rech\"gdgd", Count= 1 },
            new SearchData { SearchText = "<script>alert(1);</script>", Count= 1 },
            new SearchData { SearchText = "'", Count= 1 },
            new SearchData { SearchText = "*", Count= 2718 },
            new SearchData { SearchText = "*=*", Count= 7 },
            new SearchData { SearchText = "*sasafsaf", Count= 2 },
            new SearchData { SearchText = "+", Count= 1 },
            new SearchData { SearchText = "+(aa*)", Count= 8 },
            new SearchData { SearchText = "+(recht) -(auto)", Count= 1 },
            new SearchData { SearchText = "+(recht) -(van)", Count= 5 }
        };

        /// <summary>
        /// Gets the export chart data.
        /// </summary>
        /// <value>
        /// The export chart data.
        /// </value>
        private static List<ChartData> ExportChartData => new List<ChartData>
        {
            new ChartData {Name = "2020-3", Count = 10},
            new ChartData {Name = "2020-4", Count = 10},
            new ChartData {Name = "2020-5", Count = 10},
            new ChartData {Name = "2020-6", Count = 10}
        };

        /// <summary>
        /// Gets the previous year export chart data.
        /// </summary>
        /// <value>
        /// The previous year export chart data.
        /// </value>
        private static List<ChartData> PreviousYearExportChartData => new List<ChartData>
        {
            new ChartData {Name = "2019-3", Count = 10},
            new ChartData {Name = "2019-4", Count = 10},
            new ChartData {Name = "2019-5", Count = 10},
            new ChartData {Name = "2019-6", Count = 10}
        };

        #endregion
    }
}
