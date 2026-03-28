using LI.BusinessLayer.Report.AutoComplete;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Reports.AutoComplete;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.AutoComplete
{
    /// <summary>
    /// Automatic complete report exporter test class
    /// </summary>
    [TestClass]
    public class AutoCompleteReportExporterTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAutoCompleteReportExporter _target;

        /// <summary>
        /// The company list provider.
        /// </summary>
        private Mock<IAutoCompleteReportChartProvider> _mockAutoCompleteReportChartProvider;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The excel generator
        /// </summary>
        private Mock<IExcelGenerator> _mockExcelGenerator;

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
            _mockAutoCompleteReportChartProvider = new Mock<IAutoCompleteReportChartProvider>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockExcelGenerator = new Mock<IExcelGenerator>();
            _target = new AutoCompleteReportExporter("LI", _mockAutoCompleteReportChartProvider.Object, _mockCompanyRepository.Object, _mockExcelGenerator.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method for getting Totals the clicks export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void TotalClicksExportTest()
        {
            //Arrange
            _mockAutoCompleteReportChartProvider.Setup(x => x.GetChartData(It.IsAny<AutoCompleteReportRequest>())).Returns(AutoCompleteReportData);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<AutoCompleteReportRequest>(), It.IsAny<AutoCompleteReportData>(), It.IsAny<string>())).Returns(GetBytes);

            //Act
            var actual = _target.TotalClicksExport(AutoCompleteReportRequest);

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
            //Arrange
            _mockAutoCompleteReportChartProvider.Setup(x => x.GetChartData(It.IsAny<AutoCompleteReportRequest>())).Returns(AutoCompleteReportMonthlyData);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<AutoCompleteReportRequest>(), It.IsAny<AutoCompleteReportData>(), It.IsAny<string>())).Returns(GetBytes);

            //Act
            var actual = _target.TotalClicksExport(AutoCompleteReportRequestWithoutCompany);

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
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockAutoCompleteReportChartProvider.Setup(x => x.GetChartData(It.IsAny<AutoCompleteReportRequest>())).Returns(AutoCompleteReportMonthlyData);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<AutoCompleteReportRequest>(), It.IsAny<AutoCompleteReportData>(), It.IsAny<string>())).Returns(GetBytes);

            //Act
            var actual = _target.TotalClicksExport(AutoCompleteReportRequestWithSegment);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void TotalClicksExportForNullRequestTest()
        {
            //Act
            var actual = _target.TotalClicksExport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting Totals clicks export when no data found.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void TotalClicksExportWithNoDataTest()
        {
            //Act
            var actual = _target.TotalClicksExport(AutoCompleteReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting positions the clicked histogram export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void PositionClickedHistogramExportTest()
        {
            //Arrange
            _mockAutoCompleteReportChartProvider.Setup(x => x.GetPositionClickedHistogramChartData(It.IsAny<AutoCompleteReportRequest>())).Returns(PositionClickedHistogramMonthlyData);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<AutoCompleteReportRequest>(), It.IsAny<AutoCompleteReportData>(), It.IsAny<string>())).Returns(GetBytes);

            //Act
            var actual = _target.PositionClickedHistogramExport(AutoCompleteReportRequest);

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
            //Arrange
            _mockAutoCompleteReportChartProvider.Setup(x => x.GetPositionClickedHistogramChartData(It.IsAny<AutoCompleteReportRequest>())).Returns(PositionClickedHistogramMonthlyData);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<AutoCompleteReportRequest>(), It.IsAny<AutoCompleteReportData>(), It.IsAny<string>())).Returns(GetBytes);

            //Act
            var actual = _target.PositionClickedHistogramExport(AutoCompleteReportRequestWithoutCompany);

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
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockAutoCompleteReportChartProvider.Setup(x => x.GetPositionClickedHistogramChartData(It.IsAny<AutoCompleteReportRequest>())).Returns(PositionClickedHistogramReportDataForCompany);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<AutoCompleteReportRequest>(), It.IsAny<AutoCompleteReportData>(), It.IsAny<string>())).Returns(GetBytes);

            //Act
            var actual = _target.PositionClickedHistogramExport(AutoCompleteReportRequestWithSegment);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void PositionClickedHistogramExportForNullRequestTest()
        {
            //Act
            var actual = _target.PositionClickedHistogramExport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting positions clicked histogram export when no data found.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void PositionClickedHistogramExportWithNoDataTest()
        {
            //Act
            var actual = _target.PositionClickedHistogramExport(AutoCompleteReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting exports the unique users data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportUniqueUsersTest()
        {
            //Arrange
            _mockAutoCompleteReportChartProvider.Setup(x => x.GetUniqueUsersReport(It.IsAny<AutoCompleteReportRequest>())).Returns(AutoCompleteReportData);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<AutoCompleteReportRequest>(), It.IsAny<AutoCompleteReportData>(), It.IsAny<string>())).Returns(GetBytes);

            //Act
            var actual = _target.ExportUniqueUsers(AutoCompleteReportRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting exports the unique users data without pass company Id
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportUniqueUsersWithoutCompanyTest()
        {
            //Arrange
            _mockAutoCompleteReportChartProvider.Setup(x => x.GetUniqueUsersReport(It.IsAny<AutoCompleteReportRequest>())).Returns(AutoCompleteReportMonthlyData);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<AutoCompleteReportRequest>(), It.IsAny<AutoCompleteReportData>(), It.IsAny<string>())).Returns(GetBytes);

            //Act
            var actual = _target.ExportUniqueUsers(AutoCompleteReportRequestWithoutCompany);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting exports the unique users data with pass custom segment Id
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportUniqueUsersWithCustomSegmentTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockAutoCompleteReportChartProvider.Setup(x => x.GetUniqueUsersReport(It.IsAny<AutoCompleteReportRequest>())).Returns(AutoCompleteReportMonthlyData);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<AutoCompleteReportRequest>(), It.IsAny<AutoCompleteReportData>(), It.IsAny<string>())).Returns(GetBytes);

            //Act
            var actual = _target.ExportUniqueUsers(AutoCompleteReportRequestWithSegment);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void ExportUniqueUsersForNullRequestTest()
        {
            //Act
            var actual = _target.ExportUniqueUsers(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting exports unique users when no data found.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ExportUniqueUsersWithNoDataTest()
        {
            //Act
            var actual = _target.ExportUniqueUsers(AutoCompleteReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for keystrokes saved export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void KeystrokesSavedExportTest()
        {
            //Arrange
            _mockAutoCompleteReportChartProvider.Setup(x => x.GetTotalKeystrokesSavedChartData(It.IsAny<AutoCompleteReportRequest>())).Returns(KeystrokesSavedMonthlyData);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<AutoCompleteReportRequest>(), It.IsAny<AutoCompleteReportData>(), It.IsAny<string>())).Returns(GetBytes);

            //Act
            var actual = _target.ExportTotalKeystrokesSaved(AutoCompleteReportRequest);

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
            //Arrange
            _mockAutoCompleteReportChartProvider.Setup(x => x.GetTotalKeystrokesSavedChartData(It.IsAny<AutoCompleteReportRequest>())).Returns(KeystrokesSavedMonthlyData);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<AutoCompleteReportRequest>(), It.IsAny<AutoCompleteReportData>(), It.IsAny<string>())).Returns(GetBytes);

            //Act
            var actual = _target.ExportTotalKeystrokesSaved(AutoCompleteReportRequestWithoutCompany);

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
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockAutoCompleteReportChartProvider.Setup(x => x.GetTotalKeystrokesSavedChartData(It.IsAny<AutoCompleteReportRequest>())).Returns(KeystrokesSavedReportDataForCompany);
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<AutoCompleteReportRequest>(), It.IsAny<AutoCompleteReportData>(), It.IsAny<string>())).Returns(GetBytes);

            //Act
            var actual = _target.ExportTotalKeystrokesSaved(AutoCompleteReportRequestWithSegment);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void KeystrokesSavedExportForNullRequestTest()
        {
            //Act
            var actual = _target.ExportTotalKeystrokesSaved(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for keystrokes saved export when no data found.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void KeystrokesSavedExportWithNoDataTest()
        {
            //Act
            var actual = _target.ExportTotalKeystrokesSaved(AutoCompleteReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the get bytes.
        /// </summary>
        /// <value>
        /// The get bytes.
        /// </value>
        private static byte[] GetBytes
        {
            get
            {
                const string someScenario = "R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==";
                return Convert.FromBase64String(someScenario);
            }
        }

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
                    StartDate = new DateTime(2020, 05, 06, 00, 00, 00, DateTimeKind.Unspecified),
                    EndDate = new DateTime(2020, 06, 05, 00, 00, 00, DateTimeKind.Unspecified),
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.PreviousYear
                };
                autoCompleteReportRequest.CompanyIds.AddRange(new List<int> { 1 });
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
                autoCompleteReportData.ChartData.AddRange(AutoCompleteReportChartProviderTest.ChartData);
                autoCompleteReportData.PreviousYearChartData.AddRange(AutoCompleteReportChartProviderTest.PreviousYearChartData);
                autoCompleteReportData.Years.AddRange(Years);
                autoCompleteReportData.Categories.AddRange(GetCategory);
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static ICollection<string> Years => new List<string> { "2020" };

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
                    StartDate = new DateTime(2020, 02, 06, 00, 00, 00, DateTimeKind.Unspecified),
                    EndDate = new DateTime(2020, 06, 05, 00, 00, 00, DateTimeKind.Unspecified),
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
            StartDate = new DateTime(2020, 02, 06, 00, 00, 00, DateTimeKind.Unspecified),
            EndDate = new DateTime(2020, 06, 05, 00, 00, 00, DateTimeKind.Unspecified),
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
            new TotalClicksReportData { Name = AutoCompleteCategory.Law, Year ="2020" , Period = "4",  TotalCount = 10 },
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
        private static ICollection<string> GetCategory => new List<string> { AutoCompleteCategory.Law, AutoCompleteCategory.LawArticle, AutoCompleteCategory.Author, AutoCompleteCategory.SourceTitle, AutoCompleteCategory.Publication, AutoCompleteCategory.Authority, AutoCompleteCategory.DocumentType, AutoCompleteCategory.Thesaurus };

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
        /// Gets the keystrokes saved monthly data.
        /// </summary>
        /// <value>
        /// The keystrokes saved monthly data.
        /// </value>
        private static AutoCompleteReportData KeystrokesSavedMonthlyData
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(KeystrokesSavedChartData);
                autoCompleteReportData.Years.AddRange(new List<string> { "2020-02", "2020-03", "2020-04", "2020-05", "2020-06" });
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the keystrokes saved chart data.
        /// </summary>
        /// <value>
        /// The keystrokes saved chart data.
        /// </value>
        private static List<TotalClicksReportData> KeystrokesSavedChartData => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "2020-01", TotalKeystrokesSavedCount = 11 },
            new TotalClicksReportData { Name = "2020-02", TotalKeystrokesSavedCount = 114 },
            new TotalClicksReportData { Name = "2020-03", TotalKeystrokesSavedCount = 12 },
            new TotalClicksReportData { Name = "2020-04", TotalKeystrokesSavedCount = 11 },
            new TotalClicksReportData { Name = "2020-05", TotalKeystrokesSavedCount = 1 }
        };

        /// <summary>
        /// Gets the keystrokes saved report data for company.
        /// </summary>
        /// <value>
        /// The keystrokes saved report data for company.
        /// </value>
        private static AutoCompleteReportData KeystrokesSavedReportDataForCompany
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(KeystrokesSavedChartDataForCompany);
                autoCompleteReportData.Years.AddRange(new List<string> { "2020-19", "2020-20", "2020-21", "2020-22", "2020-23" });
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the keystrokes saved chart data for company.
        /// </summary>
        /// <value>
        /// The keystrokes saved chart data for company.
        /// </value>
        public static ICollection<TotalClicksReportData> KeystrokesSavedChartDataForCompany => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "2020-01", TotalKeystrokesSavedCount = 11 },
            new TotalClicksReportData { Name = "2020-02", TotalKeystrokesSavedCount = 114 },
            new TotalClicksReportData { Name = "2020-03", TotalKeystrokesSavedCount = 12 },
            new TotalClicksReportData { Name = "2020-04", TotalKeystrokesSavedCount = 11 },
            new TotalClicksReportData { Name = "2020-05", TotalKeystrokesSavedCount = 1 }
        };

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static List<CompanyDTO> CompanyData => new List<CompanyDTO>
        {
            new CompanyDTO { CompID = 1, Name = "Test1" },
            new CompanyDTO { CompID = 2, Name = "Test2" },
            new CompanyDTO { CompID = 3, Name = "Test3" }
        };

        #endregion
    }
}
