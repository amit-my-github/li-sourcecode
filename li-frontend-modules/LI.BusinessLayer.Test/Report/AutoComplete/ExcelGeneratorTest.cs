using LI.BusinessLayer.Report.AutoComplete;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports.AutoComplete;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.AutoComplete
{
    /// <summary>
    /// Excel generator test class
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
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return empty..
        /// </summary>
        [TestMethod]
        public void GetExportForNullRequestTest()
        {
            //Act
            var actual = _target.Export(null, AutoCompleteReportData, AutoCompleteReportType.TotalClicks);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting Totals the clicks export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void TotalClicksExportTest()
        {
            //Act
            var actual = _target.Export(AutoCompleteReportRequest, AutoCompleteReportData, AutoCompleteReportType.TotalClicks);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting Totals the clicks export data without pass company Id
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void TotalClicksExportWithoutCompanyTest()
        {
            //Act
            var actual = _target.Export(AutoCompleteReportRequestWithoutCompany, AutoCompleteReportMonthlyData, AutoCompleteReportType.TotalClicks);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting Totals the clicks export data with pass custom segment Id
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void TotalClicksExportWithCustomSegmentTest()
        {
            //Act
            var actual = _target.Export(AutoCompleteReportRequestWithSegment, AutoCompleteReportMonthlyData, AutoCompleteReportType.TotalClicks);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting positions the clicked histogram export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void PositionClickedHistogramExportTest()
        {
            //Act
            var actual = _target.Export(AutoCompleteReportRequest, PositionClickedHistogramReportData, AutoCompleteReportType.PositionClickedHistogram);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting positions the clicked histogram export data without pass company Id
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void PositionClickedHistogramExportWithoutCompanyTest()
        {
            //Act
            var actual = _target.Export(AutoCompleteReportRequestWithoutCompany, PositionClickedHistogramMonthlyData, AutoCompleteReportType.PositionClickedHistogram);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting positions the clicked histogram export data with pass custom segment Id
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void PositionClickedHistogramExportWithCustomSegmentTest()
        {
            //Act
            var actual = _target.Export(AutoCompleteReportRequestWithSegment, PositionClickedHistogramReportDataForCompany, AutoCompleteReportType.PositionClickedHistogram);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void GetUniqueUsersExportForNullRequestTest()
        {
            //Act
            var actual = _target.Export(null, AutoCompleteReportData, AutoCompleteReportType.UniqueUsers);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting the unique users export data.
        /// Expectation: Result should not be null and should return data for export.
        /// </summary>
        [TestMethod]
        public void UniqueUsersExportTest()
        {
            //Act
            var actual = _target.Export(AutoCompleteReportRequest, AutoCompleteReportData, AutoCompleteReportType.UniqueUsers);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting the unique users export data without pass company Id.
        /// Expectation: Result should not be null and should return data for export.
        /// </summary>
        [TestMethod]
        public void UniqueUsersExportWithoutCompanyTest()
        {
            //Act
            var actual = _target.Export(AutoCompleteReportRequestWithoutCompany, AutoCompleteReportMonthlyData, AutoCompleteReportType.UniqueUsers);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting the unique users export data with pass custom segment Id.
        /// Expectation: Result should not be null and should return data for export.
        /// </summary>
        [TestMethod]
        public void UniqueUsersExportWithCustomSegmentTest()
        {
            //Act
            var actual = _target.Export(AutoCompleteReportRequestWithSegment, AutoCompleteReportMonthlyData, AutoCompleteReportType.UniqueUsers);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting keystrokes saved export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void KeystrokesSavedExportTest()
        {
            //Act
            var actual = _target.Export(AutoCompleteReportRequest, KeystrokeSavedReportData, AutoCompleteReportType.TotalKeystrokesSaved);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting keystrokes saved export data without pass company Id
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void KeystrokesSavedExportWithoutCompanyTest()
        {
            //Act
            var actual = _target.Export(AutoCompleteReportRequestWithoutCompany, KeystrokeSavedMonthlyData, AutoCompleteReportType.TotalKeystrokesSaved);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting keystrokes saved export data with pass custom segment Id
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void KeystrokesSavedExportWithCustomSegmentTest()
        {
            //Act
            var actual = _target.Export(AutoCompleteReportRequestWithSegment, KeystrokeSavedReportDataForCompany, AutoCompleteReportType.TotalKeystrokesSaved);

            //Assert
            Assert.IsNotNull(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the automatic complete report request.
        /// </summary>
        /// <value>
        /// The automatic complete report request.
        /// </value>
        public static AutoCompleteReportRequest AutoCompleteReportRequest
        {
            get
            {
                var autoCompleteReportRequest = new AutoCompleteReportRequest
                {
                    StartDate = new DateTime(2020, 05, 06),
                    EndDate = new DateTime(2020, 06, 05),
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.PreviousYear
                };
                autoCompleteReportRequest.CompanyIds.AddRange(new List<int> { -5034 });
                return autoCompleteReportRequest;
            }
        }

        /// <summary>
        /// Gets the AutoComplete report data.
        /// </summary>
        /// <value>
        /// The AutoComplete report data.
        /// </value>
        private static AutoCompleteReportData AutoCompleteReportData
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(ChartData);
                autoCompleteReportData.PreviousYearChartData.AddRange(PreviousYearChartData);
                autoCompleteReportData.Years.AddRange(Years);
                autoCompleteReportData.Categories.AddRange(GetCategory);
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        public static ICollection<TotalClicksReportData> ChartData => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "Wet", Year ="2020" , Period = "4",  TotalCount = 10 },
            new TotalClicksReportData { Year ="2020" , Period = "2",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "3",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "5",  TotalCount = 0 }
        };

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        public static ICollection<TotalClicksReportData> PreviousYearChartData => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "Wet", Year ="2020" , Period = "3",  TotalCount = 3 },
            new TotalClicksReportData { Year ="2019" , Period = "2",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2019" , Period = "4",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2019" , Period = "5",  TotalCount = 0 }
        };

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static ICollection<string> Years => new List<string> { "2020-02", "2020-03", "2020-04", "2020-05" };

        /// <summary>
        /// Gets the automatic complete report request with segment.
        /// </summary>
        /// <value>
        /// The automatic complete report request with segment.
        /// </value>
        public static AutoCompleteReportRequest AutoCompleteReportRequestWithSegment
        {
            get
            {
                var autoCompleteReportRequest = new AutoCompleteReportRequest
                {
                    StartDate = new DateTime(2020, 02, 06),
                    EndDate = new DateTime(2020, 06, 05),
                    ReportPeriod = ReportPeriod.Month,
                    ReportOption = SearchReportGroup.CurrentPeriod
                };
                autoCompleteReportRequest.CustomerSegmentNames.AddRange(new List<string> { "Tax Small" });
                return autoCompleteReportRequest;
            }
        }

        /// <summary>
        /// Gets the automatic complete report request without company.
        /// </summary>
        /// <value>
        /// The automatic complete report request without company.
        /// </value>
        public static AutoCompleteReportRequest AutoCompleteReportRequestWithoutCompany => new AutoCompleteReportRequest
        {
            StartDate = new DateTime(2020, 02, 06),
            EndDate = new DateTime(2020, 06, 05),
            ReportPeriod = ReportPeriod.Month,
            ReportOption = SearchReportGroup.CurrentPeriod
        };

        /// <summary>
        /// Gets the automatic complete report monthly data.
        /// </summary>
        /// <value>
        /// The automatic complete report monthly data.
        /// </value>
        private static AutoCompleteReportData AutoCompleteReportMonthlyData
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(ChartMonthlyData);
                autoCompleteReportData.Years.AddRange(MonthlyYears);
                autoCompleteReportData.Categories.AddRange(GetCategory);
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the chart monthly data.
        /// </summary>
        /// <value>
        /// The chart monthly data.
        /// </value>
        public static ICollection<TotalClicksReportData> ChartMonthlyData => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "Wet", Year ="2020" , Period = "4",  TotalCount = 10 },
            new TotalClicksReportData { Year ="2020" , Period = "2",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "3",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "5",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "6",  TotalCount = 0 }
        };

        /// <summary>
        /// Gets the monthly years.
        /// </summary>
        /// <value>
        /// The monthly years.
        /// </value>
        private static ICollection<string> MonthlyYears => new List<string> { "2020-02", "2020-03", "2020-04", "2020-05", "2020-06" };

        /// <summary>
        /// Gets the get category.
        /// </summary>
        /// <value>
        /// The get list of category.
        /// </value>
        private static ICollection<string> GetCategory => new List<string> { "Auteur", "Bron", "Brontitel", "Instantie", "Publicatie", "Wet", "Wetsartikel" };

        /// <summary>
        /// Gets the position clicked histogram monthly data.
        /// </summary>
        /// <value>
        /// The position clicked histogram monthly data.
        /// </value>
        private static AutoCompleteReportData PositionClickedHistogramMonthlyData
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(PositionClickedHistogramChartData);
                autoCompleteReportData.Years.AddRange(new List<string> { "2020-02", "2020-03", "2020-04", "2020-05", "2020-06" });
                return autoCompleteReportData;
            }
        }

        private static AutoCompleteReportData PositionClickedHistogramReportData
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(new List<TotalClicksReportData>
                {
                    new TotalClicksReportData { Name = "1", Year ="2020" , Period = "22",  TotalCount = 10 },
                    new TotalClicksReportData { Year ="2020" , Period = "19",  TotalCount = 0 },
                    new TotalClicksReportData { Year ="2020" , Period = "20",  TotalCount = 0 },
                    new TotalClicksReportData { Year ="2020" , Period = "21",  TotalCount = 0 },
                    new TotalClicksReportData { Year ="2020" , Period = "23",  TotalCount = 0 }
                });
                autoCompleteReportData.Years.AddRange(new List<string> { "2020-19", "2020-20", "2020-21", "2020-22", "2020-23" });
                autoCompleteReportData.PreviousYearChartData.AddRange(PreviousYearPositionClickedHistogramChartData);
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the position clicked histogram report data for company.
        /// </summary>
        /// <value>
        /// The position clicked histogram report data for company.
        /// </value>
        private static AutoCompleteReportData PositionClickedHistogramReportDataForCompany
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(PositionClickedHistogramChartDataForCompany);
                autoCompleteReportData.Years.AddRange(new List<string> { "2020-19", "2020-20", "2020-21", "2020-22", "2020-23" });
                autoCompleteReportData.PreviousYearChartData.AddRange(PreviousYearPositionClickedHistogramChartData);
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the position clicked histogram chart data.
        /// </summary>
        /// <value>
        /// The position clicked histogram chart data.
        /// </value>
        private static List<TotalClicksReportData> PositionClickedHistogramChartData => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "1", Year ="2020" , Period = "5",  TotalCount = 10 },
            new TotalClicksReportData { Year ="2020" , Period = "4",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "3",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "6`",  TotalCount = 0 }
        };

        /// <summary>
        /// Gets the previous year position clicked histogram chart data.
        /// </summary>
        /// <value>
        /// The previous year position clicked histogram chart data.
        /// </value>
        public static ICollection<TotalClicksReportData> PreviousYearPositionClickedHistogramChartData => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "1", Year ="2019" , Period = "23",  TotalCount = 10 },
            new TotalClicksReportData { Year ="2019" , Period = "19",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2019" , Period = "20",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2019" , Period = "21",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2019" , Period = "22",  TotalCount = 0 }
        };

        /// <summary>
        /// Gets the position clicked histogram chart data for company.
        /// </summary>
        /// <value>
        /// The position clicked histogram chart data for company.
        /// </value>
        public static ICollection<TotalClicksReportData> PositionClickedHistogramChartDataForCompany => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "1", Year ="2020" , Period = "22",  TotalCount = 10 },
            new TotalClicksReportData { Year ="2020" , Period = "19",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "20",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "21",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "23",  TotalCount = 0 }
        };

        /// <summary>
        /// Gets the keystroke saved monthly data.
        /// </summary>
        /// <value>
        /// The keystroke saved monthly data.
        /// </value>
        private static AutoCompleteReportData KeystrokeSavedMonthlyData
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(KeystrokeSavedChartData);
                autoCompleteReportData.Years.AddRange(new List<string> { "2020-02", "2020-03", "2020-04", "2020-05", "2020-06" });
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the keystroke saved report data.
        /// </summary>
        /// <value>
        /// The keystroke saved report data.
        /// </value>
        private static AutoCompleteReportData KeystrokeSavedReportData
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(new List<TotalClicksReportData>
                {
                    new TotalClicksReportData { Name = "2020-02", TotalKeystrokesSavedCount = 1},
                    new TotalClicksReportData { Name = "2020-03", TotalKeystrokesSavedCount = 1},
                    new TotalClicksReportData { Name = "2020-04", TotalKeystrokesSavedCount = 1},
                    new TotalClicksReportData { Name = "2020-05", TotalKeystrokesSavedCount = 1}
                });
                autoCompleteReportData.Years.AddRange(new List<string> { "2020-02", "2020-03", "2020-04", "2020-05" });
                autoCompleteReportData.PreviousYearChartData.AddRange(PreviousYearKeystrokeSavedChartData);
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the keystroke saved report data for company.
        /// </summary>
        /// <value>
        /// The keystroke saved report data for company.
        /// </value>
        private static AutoCompleteReportData KeystrokeSavedReportDataForCompany
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(KeystrokeSavedChartDataForCompany);
                autoCompleteReportData.PreviousYearChartData.AddRange(PreviousYearKeystrokeSavedChartData);
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the keystroke saved chart data.
        /// </summary>
        /// <value>
        /// The keystroke saved chart data.
        /// </value>
        private static List<TotalClicksReportData> KeystrokeSavedChartData => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "2020-02", TotalKeystrokesSavedCount = 1},
            new TotalClicksReportData { Name = "2020-03", TotalKeystrokesSavedCount = 1},
            new TotalClicksReportData { Name = "2020-04", TotalKeystrokesSavedCount = 1},
            new TotalClicksReportData { Name = "2020-05", TotalKeystrokesSavedCount = 1}
        };

        /// <summary>
        /// Gets the previous year keystroke saved chart data.
        /// </summary>
        /// <value>
        /// The previous year keystroke saved chart data.
        /// </value>
        public static ICollection<TotalClicksReportData> PreviousYearKeystrokeSavedChartData => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "2019-02", TotalKeystrokesSavedCount = 1},
            new TotalClicksReportData { Name = "2019-03", TotalKeystrokesSavedCount = 1},
            new TotalClicksReportData { Name = "2019-04", TotalKeystrokesSavedCount = 1},
            new TotalClicksReportData { Name = "2019-05", TotalKeystrokesSavedCount = 1}
        };

        /// <summary>
        /// Gets the position clicked histogram chart data for company.
        /// </summary>
        /// <value>
        /// The position clicked histogram chart data for company.
        /// </value>
        public static ICollection<TotalClicksReportData> KeystrokeSavedChartDataForCompany => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "2020-02", TotalKeystrokesSavedCount = 1},
            new TotalClicksReportData { Name = "2020-03", TotalKeystrokesSavedCount = 1},
            new TotalClicksReportData { Name = "2020-04", TotalKeystrokesSavedCount = 1},
            new TotalClicksReportData { Name = "2020-05", TotalKeystrokesSavedCount = 1}
        };

        #endregion
    }
}
