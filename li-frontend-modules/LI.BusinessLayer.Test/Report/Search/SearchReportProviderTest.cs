using LI.BusinessLayer.Report.Search;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.Search
{
    /// <summary>
    /// Search report provider test class
    /// </summary>
    [TestClass]
    public class SearchReportProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private SearchReportProvider _target;

        /// <summary>
        /// The mock search report chart provider
        /// </summary>
        private Mock<ISearchReportChartProvider> _mockSearchReportChartProvider;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSearchReportChartProvider = new Mock<ISearchReportChartProvider>();
            _target = new SearchReportProvider("LI", _mockSearchReportChartProvider.Object)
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
        /// Scenario: Test method for getting total search report data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetTotalSearchesReportTest()
        {
            //Arrange
            _mockSearchReportChartProvider.Setup(x => x.GetChartData(It.IsAny<SearchReportRequest>())).Returns(SearchReportData);

            //Act
            var actual = _target.GetTotalSearchesReport(SearchQuarterReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchReportData.ChartData.Count, actual.ChartData.Count);
            Assert.AreEqual(SearchReportData.UniqueUserData.Count, actual.UniqueUserData.Count);
            Assert.AreEqual(SearchReportData.PreviousYearChartData.Count, actual.PreviousYearChartData.Count);
            Assert.AreEqual(SearchReportData.Years.Count, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void GetTotalSearchesReportNullTest()
        {
            //Act
            var actual = _target.GetTotalSearchesReport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.UniqueUserData.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method for getting frequent searches report data
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetFrequentSearchesReportTest()
        {
            //Arrange
            _mockSearchReportChartProvider.Setup(x => x.GetFrequentSearches(It.IsAny<SearchReportRequest>())).Returns(SearchReportDataForFrequentSearch);

            //Act
            var actual = _target.GetFrequentSearchesReport(GetSearchReportRequestForFrequentSearch);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchReportDataForFrequentSearch.SearchData.Count, actual.SearchData.Count);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void GetFrequentSearchesReportNullTest()
        {
            //Act
            var actual = _target.GetFrequentSearchesReport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.SearchData.Count);
        }

        /// <summary>
        /// Scenario: Test method for getting frequent searches With search query.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetFrequentSearchesReportWithSearchQueryTest()
        {
            //Arrange
            _mockSearchReportChartProvider.Setup(x => x.GetFrequentSearches(It.IsAny<SearchReportRequest>())).Returns(FrequentSearchReportDataWithSearchQuery);

            //Act
            var actual = _target.GetFrequentSearchesReport(GetSearchReportRequestForFrequentSearchWithSearchQuery);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(FrequentSearchReportDataWithSearchQuery.SearchData.Count, actual.SearchData.Count);
        }

        /// <summary>
        /// Scenario: Test method for getting frequent searches report data
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetTotalSearchesPerSegmentReportTest()
        {
            //Arrange
            _mockSearchReportChartProvider.Setup(x => x.GetTotalSearchesPerSegmentChartData(It.IsAny<SearchReportRequest>())).Returns(SearchesPerSegmentData);

            //Act
            var actual = _target.GetTotalSearchesPerSegmentReport(SearchesPerSegmentReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchesPerSegmentData.Count, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void GetTotalSearchesPerSegmentReportNullTest()
        {
            //Act
            var actual = _target.GetTotalSearchesPerSegmentReport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for getting total searches per segment report With search query.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetTotalSearchesPerSegmentReportWithSearchQueryTest()
        {
            //Arrange
            _mockSearchReportChartProvider.Setup(x => x.GetTotalSearchesPerSegmentChartData(It.IsAny<SearchReportRequest>())).Returns(SearchesPerSegmentDataWithSearchQuery);

            //Act
            var actual = _target.GetTotalSearchesPerSegmentReport(SearchesPerSegmentReportRequestWithSearchQuery);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchesPerSegmentDataWithSearchQuery.Count, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method to get the search performance report data.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetSearchPerformanceReportTest()
        {
            //Arrange
            var request = SearchQuarterReportRequest;
            request.IsApplySearchPerformance = true;
            _mockSearchReportChartProvider.Setup(x => x.GetSearchPerformanceReport(It.IsAny<SearchReportRequest>())).Returns(SearchPerformanceReportData);

            //Act
            var actual = _target.GetSearchPerformanceReport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchReportData.ChartData.Count, actual.ChartData.Count);
            Assert.AreEqual(SearchReportData.PreviousYearChartData.Count, actual.PreviousYearChartData.Count);
            Assert.AreEqual(SearchReportData.Years.Count, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void GetSearchPerformanceReportNullTest()
        {
            //Act
            var actual = _target.GetSearchPerformanceReport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the search quarter report request.
        /// </summary>
        /// <value>
        /// The search quarter report request.
        /// </value>
        private static SearchReportRequest SearchQuarterReportRequest => new SearchReportRequest
        {
            ApplicationId = 1,
            StartDate = new DateTime(2019, 03, 23),
            EndDate = new DateTime(2020, 04, 24),
            ReportPeriod = ReportPeriod.Quarter
        };

        /// <summary>
        /// Gets the search report data.
        /// </summary>
        /// <value>
        /// The search report data.
        /// </value>
        private static SearchReportData SearchReportData
        {
            get
            {
                var searchReportData = new SearchReportData();
                searchReportData.ChartData.AddRange(ChartData);
                searchReportData.UniqueUserData.AddRange(ChartData);
                searchReportData.PreviousYearChartData.AddRange(PreviousYearChartData);
                searchReportData.Years.AddRange(Years);
                return searchReportData;
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        private static List<ChartData> ChartData => new List<ChartData>
        {
            new ChartData {Name = "2020-3", Count = 10},
            new ChartData {Name = "2020-4", Count = 10},
            new ChartData {Name = "2020-5", Count = 10},
            new ChartData {Name = "2020-6", Count = 10}
        };

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        private static List<ChartData> PreviousYearChartData => new List<ChartData>
        {
            new ChartData {Name = "2019-3", Count = 10},
            new ChartData {Name = "2019-4", Count = 10},
            new ChartData {Name = "2019-5", Count = 10},
            new ChartData {Name = "2019-6", Count = 10}
        };

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static List<string> Years => new List<string> { "2019", "2020" };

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
        /// Gets the search report data for frequent search.
        /// </summary>
        /// <value>
        /// The search report data for frequent search.
        /// </value>
        private static SearchReportData SearchReportDataForFrequentSearch
        {
            get
            {
                var searchReportData = new SearchReportData();
                searchReportData.SearchData.AddRange(SearchDataForFrequentSearch);
                return searchReportData;
            }
        }

        /// <summary>
        /// Gets the search data for frequent search.
        /// </summary>
        /// <value>
        /// The search data for frequent search.
        /// </value>
        private static List<SearchData> SearchDataForFrequentSearch => new List<SearchData>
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
        /// Gets the search report request for frequent search with search query.
        /// </summary>
        /// <returns>
        /// The search report request for frequent search with search query.
        /// </returns>
        private static SearchReportRequest GetSearchReportRequestForFrequentSearchWithSearchQuery
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    StartDate = new DateTime(2019, 03, 23),
                    EndDate = new DateTime(2020, 04, 24),
                    DisplayLimit = 20,
                    SearchQuery = "SearchText_Search:*recht*"
                };
                searchReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return searchReportRequest;
            }
        }

        /// <summary>
        /// Gets the frequent search report data with search query.
        /// </summary>
        /// <value>
        /// The frequent search report data with search query.
        /// </value>
        private static SearchReportData FrequentSearchReportDataWithSearchQuery
        {
            get
            {
                var searchReportData = new SearchReportData();
                searchReportData.SearchData.AddRange(FrequentSearchChartDataWithSearchQuery);
                return searchReportData;
            }
        }

        /// <summary>
        /// Gets the frequent search chart data with search query.
        /// </summary>
        /// <value>
        /// The frequent search chart data with search query.
        /// </value>
        private static List<SearchData> FrequentSearchChartDataWithSearchQuery => new List<SearchData>
        {
            new SearchData { SearchText = "recht", Count = 614 },
            new SearchData { SearchText = "Recht", Count = 69 },
            new SearchData { SearchText = "wetten recht", Count = 49 },
            new SearchData { SearchText = "Onrechtmatige daad", Count = 25 },
            new SearchData { SearchText = "rechtspraak", Count = 11 },
            new SearchData { SearchText = "software rechten", Count = 10 },
            new SearchData { SearchText = "onrechtmatige daad", Count = 9 },
            new SearchData { SearchText = "rechtspraak.nl", Count = 8 },
            new SearchData { SearchText = "Collectie Burgerlijk Procesrecht Basis", Count = 6 },
            new SearchData { SearchText = "recht ", Count = 6 },
            new SearchData { SearchText = "+(recht) -(van)", Count = 5 },
            new SearchData { SearchText = "CENTRUM VOOR NOTARIEEL RECHT", Count = 5 },
            new SearchData { SearchText = "informatierecht grootouders", Count = 5 },
            new SearchData { SearchText = "Het nieuwe ambtenarenrecht - Druk", Count = 4 },
            new SearchData { SearchText = "Premiebetaling in het verzekeringsrecht: proefschrift - druk: 1 - 2011", Count = 4 },
            new SearchData { SearchText = "Rechtspraak.nl", Count = 4 },
            new SearchData { SearchText = "+(recht) ?(auto) -(van)", Count = 3 },
            new SearchData { SearchText = "Actie uit onrechtmatige daad", Count = 3 },
            new SearchData { SearchText = "Commentaar Jeugdrecht", Count = 3 },
            new SearchData { SearchText = "Erfrecht geschetst - druk: 1 - 2017", Count = 3 }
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
        /// Gets the searches per segment report request.
        /// </summary>
        /// <value>
        /// The searches per segment report request.
        /// </value>
        private static SearchReportRequest SearchesPerSegmentReportRequest => new SearchReportRequest
        {
            StartDate = new DateTime(2020, 03, 23),
            EndDate = new DateTime(2020, 04, 24)
        };

        /// <summary>
        /// Gets the searches per segment report request with search query.
        /// </summary>
        /// <value>
        /// The searches per segment report request with search query.
        /// </value>
        private static SearchReportRequest SearchesPerSegmentReportRequestWithSearchQuery => new SearchReportRequest
        {
            StartDate = new DateTime(2019, 10, 01),
            EndDate = new DateTime(2020, 05, 21),
            SearchQuery = "SearchText_Search:*recht*"
        };

        /// <summary>
        /// Gets the searches per segment data with search query.
        /// </summary>
        /// <value>
        /// The searches per segment data with search query.
        /// </value>
        private static ICollection<SegmentChartData> SearchesPerSegmentDataWithSearchQuery => new List<SegmentChartData>
        {
            new SegmentChartData { Count= 0, Key= "0.0", Name= "CustomerSegmentUnit", ParentKey= "" },
            new SegmentChartData { Count= 379, Key= "leg", Name= "Legal", ParentKey= "0.0" },
            new SegmentChartData { Count= 2, Key= "lawsmall", Name= "Law Small", ParentKey= "leg" },
            new SegmentChartData { Count= 377, Key= "reprorights", Name= "Reprorights", ParentKey= "leg" }
        };

        /// <summary>
        /// Gets the search performance report data.
        /// </summary>
        /// <value>
        /// The search performance report data.
        /// </value>
        private static SearchReportData SearchPerformanceReportData
        {
            get
            {
                var searchReportData = new SearchReportData();
                searchReportData.ChartData.AddRange(ChartData);
                searchReportData.PreviousYearChartData.AddRange(PreviousYearChartData);
                searchReportData.Years.AddRange(Years);
                return searchReportData;
            }
        }

        #endregion
    }
}
