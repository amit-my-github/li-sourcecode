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
    /// Automatic complete report provider test class
    /// </summary>
    [TestClass]
    public class AutoCompleteReportProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private AutoCompleteReportProvider _target;

        /// <summary>
        /// The mock automatic complete report chart provider
        /// </summary>
        private Mock<IAutoCompleteReportChartProvider> _mockAutoCompleteReportChartProvider;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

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
            _target = new AutoCompleteReportProvider("LI", _mockAutoCompleteReportChartProvider.Object, _mockCompanyRepository.Object)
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
        /// Scenario: Test method for getting total clicks report data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetTotalClicksReportTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockAutoCompleteReportChartProvider.Setup(x => x.GetChartData(It.IsAny<AutoCompleteReportRequest>())).Returns(AutoCompleteReportData);

            //Act
            var actual = _target.GetTotalClicksReport(AutoCompleteReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AutoCompleteReportData.ChartData.Count, actual.ChartData.Count);
            Assert.AreEqual(AutoCompleteReportData.PreviousYearChartData.Count, actual.PreviousYearChartData.Count);
            Assert.AreEqual(AutoCompleteReportData.Years.Count, actual.Years.Count);
            _mockCompanyRepository.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void GetTotalClicksReportNullTest()
        {
            //Act
            var actual = _target.GetTotalClicksReport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method for getting position clicked histogram report data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetPositionClickedHistogramReportTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockAutoCompleteReportChartProvider.Setup(x => x.GetPositionClickedHistogramChartData(It.IsAny<AutoCompleteReportRequest>())).Returns(PositionClickedHistogramReportData);

            //Act
            var actual = _target.GetPositionClickedHistogramReport(AutoCompleteReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(PositionClickedHistogramReportData.ChartData.Count, actual.ChartData.Count);
            Assert.AreEqual(PositionClickedHistogramReportData.PreviousYearChartData.Count, actual.PreviousYearChartData.Count);
            Assert.AreEqual(PositionClickedHistogramReportData.Years.Count, actual.Years.Count);
            _mockCompanyRepository.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void GetPositionClickedHistogramReportNullTest()
        {
            //Act
            var actual = _target.GetPositionClickedHistogramReport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method for getting the unique users report data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetUniqueUsersReportTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockAutoCompleteReportChartProvider.Setup(x => x.GetUniqueUsersReport(It.IsAny<AutoCompleteReportRequest>())).Returns(AutoCompleteReportData);

            //Act
            var actual = _target.GetUniqueUsersReport(AutoCompleteReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AutoCompleteReportData.ChartData.Count, actual.ChartData.Count);
            Assert.AreEqual(AutoCompleteReportData.PreviousYearChartData.Count, actual.PreviousYearChartData.Count);
            Assert.AreEqual(AutoCompleteReportData.Years.Count, actual.Years.Count);
            _mockCompanyRepository.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void GetUniqueUsersReportNullTest()
        {
            //Act
            var actual = _target.GetUniqueUsersReport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method for getting total keystrokes saved report data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetTotalKeystrokesSavedReportTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockAutoCompleteReportChartProvider.Setup(x => x.GetTotalKeystrokesSavedChartData(It.IsAny<AutoCompleteReportRequest>())).Returns(TotalKeystrokesSavedReportData);

            //Act
            var actual = _target.GetTotalKeystrokesSavedReportData(AutoCompleteReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TotalKeystrokesSavedReportData.ChartData.Count, actual.ChartData.Count);
            Assert.AreEqual(TotalKeystrokesSavedReportData.PreviousYearChartData.Count, actual.PreviousYearChartData.Count);
            _mockCompanyRepository.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void GetTotalKeystrokesSavedReportNullTest()
        {
            //Act
            var actual = _target.GetTotalKeystrokesSavedReportData(null);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the automatic complete report request.
        /// </summary>
        /// <value>
        /// The automatic complete report request.
        /// </value>
        public static AutoCompleteReportRequest AutoCompleteReportRequest => new AutoCompleteReportRequest
        {
            StartDate = new DateTime(2020, 05, 06),
            EndDate = new DateTime(2020, 06, 05),
            ReportPeriod = ReportPeriod.Week,
            ReportOption = SearchReportGroup.PreviousYear
        };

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
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static ICollection<string> Years => new List<string> { "2020-02", "2020-03", "2020-04", "2020-05" };

        /// <summary>
        /// Gets the position clicked histogram report data.
        /// </summary>
        /// <value>
        /// The position clicked histogram report data.
        /// </value>
        private static AutoCompleteReportData PositionClickedHistogramReportData
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(PositionClickedHistogramChartData);
                autoCompleteReportData.Years.AddRange(new List<string> { "2020-19", "2020-20", "2020-21", "2020-22", "2020-23" });
                autoCompleteReportData.PreviousYearChartData.AddRange(PreviousYearPositionClickedHistogramChartData);
                return autoCompleteReportData;
            }
        }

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
        /// Gets the position clicked histogram chart data.
        /// </summary>
        /// <value>
        /// The position clicked histogram chart data.
        /// </value>
        public static ICollection<TotalClicksReportData> PositionClickedHistogramChartData => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "1", Year ="2020" , Period = "22",  TotalCount = 10 },
            new TotalClicksReportData { Year ="2020" , Period = "19",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "20",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "21",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "23",  TotalCount = 0 }
        };

        /// <summary>
        /// Gets the total keystrokes saved report data.
        /// </summary>
        /// <value>
        /// The total keystrokes saved report data.
        /// </value>
        private static AutoCompleteReportData TotalKeystrokesSavedReportData
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(TotalKeystrokesSavedChartData);
                autoCompleteReportData.Years.AddRange(new List<string> { "2020-19", "2020-20", "2020-21", "2020-22", "2020-23" });
                autoCompleteReportData.PreviousYearChartData.AddRange(PreviousYearTotalKeystrokesSavedChartData);
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the previous year total keystrokes saved chart data.
        /// </summary>
        /// <value>
        /// The previous year total keystrokes saved chart data.
        /// </value>
        public static ICollection<TotalClicksReportData> PreviousYearTotalKeystrokesSavedChartData => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "2019-01", TotalKeystrokesSavedCount = 110 },
            new TotalClicksReportData { Name = "2019-02", TotalKeystrokesSavedCount = 115 },
            new TotalClicksReportData { Name = "2019-03", TotalKeystrokesSavedCount = 123 },
            new TotalClicksReportData { Name = "2019-04", TotalKeystrokesSavedCount = 12 },
            new TotalClicksReportData { Name = "2019-05", TotalKeystrokesSavedCount = 9 }
        };

        /// <summary>
        /// Gets the total keystrokes saved chart data.
        /// </summary>
        /// <value>
        /// The total keystrokes saved chart data.
        /// </value>
        public static ICollection<TotalClicksReportData> TotalKeystrokesSavedChartData => new List<TotalClicksReportData>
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
