using LI.BusinessLayer.Company;
using LI.BusinessLayer.Report.SourceUsage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using IChart = LI.BusinessLayer.Report.SourceUsage.IChart;
using IDrilldown = LI.BusinessLayer.Report.SourceUsage.IDrilldown;

namespace LI.BusinessLayer.Test.Report.SourceUsage
{
    /// <summary>
    /// Source usage report chart provider test.
    /// </summary>
    [TestClass]
    public class SourceUsageReportChartProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private SourceUsageReportChartProvider _target;

        /// <summary>
        /// The export
        /// </summary>
        private Mock<IChart> _mockChart;

        /// <summary>
        /// The search type repository.
        /// </summary>
        private Mock<IDrilldown> _mockDrilldown;

        /// <summary>
        /// The company list provider.
        /// </summary>
        private Mock<ICompanyListProvider> _mockCompanyListProvider;

        /// <summary>
        /// The mock publisher repository
        /// </summary>
        private Mock<IPublisherRepository> _mockPublisherRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockChart = new Mock<IChart>();
            _mockDrilldown = new Mock<IDrilldown>();
            _mockCompanyListProvider = new Mock<ICompanyListProvider>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _target = new SourceUsageReportChartProvider("LI", _mockChart.Object, _mockDrilldown.Object, _mockCompanyListProvider.Object, _mockPublisherRepository.Object)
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
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetChartTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockChart.Setup(x => x.GetChartData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData);

            //Act
            var actual = _target.GetChart(SourceUsageReportRequestWeeklyDemo);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data where request is null
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetChartNullTest()
        {
            //Act
            var actual = _target.GetChart(null);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method for getting publisher chart data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetPublisherChartDataTest()
        {
            //Arrange
            var actualPublisher = string.Empty;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockChart.Setup(x => x.GetChartData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData).Callback((SourceUsageReportRequest request) => { actualPublisher = request.Publisher; });
            _mockPublisherRepository.Setup(x => x.GetPublisherByCompanyId(It.IsAny<int>())).Returns(new PublisherDTO { Name = "kluwer" });

            //Act
            var actual = _target.GetChart(SourceUsageReportRequestForPublisher);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("kluwer", actualPublisher);
        }

        /// <summary>
        /// Scenario: Test method for getting publisher chart data with invalid publisher name
        /// Expectation: Result should be not null and actual publisher data should return
        /// </summary>
        [TestMethod]
        public void GetPublisherChartDataWithInvalidPublisherTest()
        {
            //Arrange
            var actualPublisher = string.Empty;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockChart.Setup(x => x.GetChartData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData).Callback((SourceUsageReportRequest request) => { actualPublisher = request.Publisher; });
            _mockPublisherRepository.Setup(x => x.GetPublisherByCompanyId(It.IsAny<int>())).Returns(new PublisherDTO { Name = "SDU" });
            _mockCompanyListProvider.Setup(x => x.CheckIsSduPublisherCompany(It.IsAny<ICollection<int>>())).Returns(new List<int> { 1, 2 });
            _mockCompanyListProvider.Setup(x => x.CheckIsBjuPublisherCompany(It.IsAny<ICollection<int>>())).Returns(new List<int>());

            //Act
            var actual = _target.GetChart(SourceUsageReportRequestForPublisher);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("SDU", actualPublisher);
            _mockCompanyListProvider.Verify(x => x.CheckIsSduPublisherCompany(It.IsAny<ICollection<int>>()), Times.Once);
            _mockCompanyListProvider.Verify(x => x.CheckIsBjuPublisherCompany(It.IsAny<ICollection<int>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for getting publisher chart data with bju publisher name
        /// Expectation: Result should be not null and actual publisher data should return
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        [TestMethod]
        public void CheckIsBjuPublisherCompanyTest()
        {
            //Arrange
            var actualPublisher = string.Empty;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockChart.Setup(x => x.GetChartData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData).Callback((SourceUsageReportRequest request) => { actualPublisher = request.Publisher; });
            _mockPublisherRepository.Setup(x => x.GetPublisherByCompanyId(It.IsAny<int>())).Returns(new PublisherDTO { Name = "BJU" });
            _mockCompanyListProvider.Setup(x => x.CheckIsSduPublisherCompany(It.IsAny<ICollection<int>>())).Returns(new List<int>());
            _mockCompanyListProvider.Setup(x => x.CheckIsBjuPublisherCompany(It.IsAny<ICollection<int>>())).Returns(new List<int> { 1, 2 });

            //Act
            var actual = _target.GetChart(SourceUsageReportRequestForBjuPublisher);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("BJU", actualPublisher);
            _mockCompanyListProvider.Verify(x => x.CheckIsSduPublisherCompany(It.IsAny<ICollection<int>>()), Times.Never);
            _mockCompanyListProvider.Verify(x => x.CheckIsBjuPublisherCompany(It.IsAny<ICollection<int>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting publisher chart data without company ids
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetPublisherChartDataWithoutCompanyIdTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockPublisherRepository.Setup(x => x.GetPublisherByCompanyId(It.IsAny<int>())).Returns(new PublisherDTO { Name = "SDU" });
            _mockCompanyListProvider.Setup(x => x.CheckIsSduPublisherCompany(It.IsAny<ICollection<int>>())).Returns(new List<int>());
            _mockCompanyListProvider.Setup(x => x.CheckIsBjuPublisherCompany(It.IsAny<ICollection<int>>())).Returns(new List<int>());

            //Act
            var actual = _target.GetChart(SourceUsageReportRequestForPublisher);

            //Assert
            Assert.IsNull(actual);
            _mockCompanyListProvider.Verify(x => x.CheckIsSduPublisherCompany(It.IsAny<ICollection<int>>()), Times.Once);
            _mockCompanyListProvider.Verify(x => x.CheckIsBjuPublisherCompany(It.IsAny<ICollection<int>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for getting publisher chart data
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetPublisherChartDataNullTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyNullData);
            _mockChart.Setup(x => x.GetChartData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData);

            //Act
            var actual = _target.GetChart(SourceUsageReportRequestForPublisher);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting chart weekly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetChartWeeklyPeriodTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockChart.Setup(x => x.GetChartData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData);

            //Act
            var actual = _target.GetChart(SourceUsageReportWeeklyTypeData);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting chart Quarterly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetChartQuarterlyPeriodTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockChart.Setup(x => x.GetChartData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData);

            //Act
            var actual = _target.GetChart(SourceUsageReportQuarterlyTypeData);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting chart monthly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetChartMonthlyPeriodTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockChart.Setup(x => x.GetChartData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData);

            //Act
            var actual = _target.GetChart(SourceUsageReportMonthlyTypeData);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting chart yearly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetChartYearlyPeriodTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockChart.Setup(x => x.GetChartData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData);

            //Act
            var actual = _target.GetChart(SourceUsageReportYearlyTypeData);

            //Assert
            Assert.IsNotNull(actual);
        }
        /// <summary>
        /// Scenario: Test method for getting drill down weekly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetDrilldownWeeklyTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData);

            //Act
            var actual = _target.GetDrilldown(SourceUsageReportRequestWeeklyDemo);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down Quarterly data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetDrilldownQuarterlyTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData);

            //Act
            var actual = _target.GetDrilldown(SourceUsageReportRequestQuarterlyDemo);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down monthly first Quarter data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetDrilldownMonthlyFirstQuarterTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData);

            //Act
            var actual = _target.GetDrilldown(SourceUsageReportRequestMonthlyFirstQuarterDemo);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down monthly second Quarter data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetDrilldownMonthlySecondQuarterTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData);

            //Act
            var actual = _target.GetDrilldown(SourceUsageReportRequestMonthlySecondQuarterDemo);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down monthly third Quarter data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetDrilldownMonthlyThirdQuarterTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData);

            //Act
            var actual = _target.GetDrilldown(SourceUsageReportRequestMonthlyThirdQuarterDemo);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down monthly fourth Quarter data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetDrilldownMonthlyFourthQuarterTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData);

            //Act
            var actual = _target.GetDrilldown(SourceUsageReportRequestMonthlyFourthQuarterDemo);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down monthly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetDrilldownMonthlyTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData);

            //Act
            var actual = _target.GetDrilldown(SourceUsageReportRequestMonthlySecondQuarterDemo);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down yearly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetDrilldownYearlyTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData);

            //Act
            var actual = _target.GetDrilldown(SourceUsageReportRequestYearlyDemo);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down where request is null
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetDrilldownNullTest()
        {
            //Act
            var actual = _target.GetDrilldown(null);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method for getting chart null company data
        /// Expectation: Result should not be null 
        /// </summary>
        [TestMethod]
        public void GetChartNullCompanyTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockChart.Setup(x => x.GetChartData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData);

            //Act
            var actual = _target.GetChart(SourceUsageReportRequestWithoutCompany);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down null company data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetDrilldownNullCompanyTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData);

            //Act
            var actual = _target.GetDrilldown(SourceUsageReportRequestWithoutCompany);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting publisher drill down data
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetPublisherDrilldownNullTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyNullData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData);

            //Act
            var actual = _target.GetDrilldown(SourceUsageReportRequestForPublisher);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting publisher drill down data for valid publisher
        /// Expectation: Result should be not null
        /// </summary>
        [TestMethod]
        public void GetPublisherDrilldownValidPublisherTest()
        {
            //Arrange
            var actualPublisher = string.Empty;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData).Callback((SourceUsageReportRequest request) => { actualPublisher = request.Publisher; });
            _mockPublisherRepository.Setup(x => x.GetPublisherByCompanyId(It.IsAny<int>())).Returns(new PublisherDTO { Name = "kluwer" });

            //Act
            var actual = _target.GetDrilldown(SourceUsageReportRequestForPublisher);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("kluwer", actualPublisher);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down data with invalid publisher name
        /// Expectation: Result should be null and actual publisher data should return
        /// </summary>
        [TestMethod]
        public void GetDrilldownWithInvalidPublisherTest()
        {
            //Arrange
            var actualPublisher = string.Empty;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<SourceUsageReportRequest>())).Returns(SourceUsageReportData).Callback((SourceUsageReportRequest request) => { actualPublisher = request.Publisher; });
            _mockPublisherRepository.Setup(x => x.GetPublisherByCompanyId(It.IsAny<int>())).Returns(new PublisherDTO { Name = "SDU" });
            _mockCompanyListProvider.Setup(x => x.CheckIsSduPublisherCompany(It.IsAny<ICollection<int>>())).Returns(new List<int> { 1, 2 }).Verifiable();
            _mockCompanyListProvider.Setup(x => x.CheckIsBjuPublisherCompany(It.IsAny<ICollection<int>>())).Returns(new List<int>()).Verifiable();

            //Act
            var actual = _target.GetDrilldown(SourceUsageReportRequestForPublisher);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("SDU", actualPublisher);
            _mockCompanyListProvider.Verify(x => x.CheckIsSduPublisherCompany(It.IsAny<ICollection<int>>()), Times.Once);
            _mockCompanyListProvider.Verify(x => x.CheckIsBjuPublisherCompany(It.IsAny<ICollection<int>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetChartDataWithNullRequestTest()
        {
            //Act
            var actual = _target.GetChartData(null);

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
            _mockChart.Setup(x => x.GetChartData(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(SourceUsageReportQuarterlyData);
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(string.Empty, false, 0, false)).Returns(CompanyData);

            //Act
            var actual = _target.GetChartData(SourceUsageReportDataRequestWithoutCompanySelection);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ReportPeriod.Quarter, actual.TotalSearchType);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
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
            _mockChart.Setup(x => x.GetChartData(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(SourceUsageReportQuarterlyData);

            //Act
            var actual = _target.GetChartData(SourceUsageReportDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ReportPeriod.Quarter, actual.TotalSearchType);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for getting total source usages per segment report data
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetTotalUsagesPerSegmentReportTest()
        {
            //Arrange
            _mockChart.Setup(x => x.GetTotalUsagesPerSegmentChartData(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(SourceUsagesPerSegmentData);

            //Act
            var actual = _target.GetTotalUsagesPerSegmentReport(GetSourceUsageReportRequestForTotalUsagesPerSegmentReport);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SourceUsagesPerSegmentData.Count, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void GetTotalUsagesPerSegmentReportNullTest()
        {
            //Act
            var actual = _target.GetTotalUsagesPerSegmentReport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetChartData" method for getting chart data when request with account manager.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetChartDataRequestWithAccountManagerSelectionTest()
        {
            //Arrange
            _mockChart.Setup(x => x.GetChartData(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(SourceUsageReportQuarterlyData);
            _mockCompanyListProvider.Setup(x => x.GetCompanyIdsByAccountManagers(It.IsAny<ICollection<string>>())).Returns(new List<int> { 729 });

            //Act
            var actual = _target.GetChartData(SourceUsageReportDataRequestWithAccountManagersSelection);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ReportPeriod.Quarter, actual.TotalSearchType);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            _mockCompanyListProvider.Verify(x => x.GetCompanyIdsByAccountManagers(It.IsAny<ICollection<string>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetTotalUsagesPerSegmentReport" method for getting total source usages per segment report data with account manager.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetTotalUsagesPerSegmentReportWithAccountManagerSelectionTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompanyIdsByAccountManagers(It.IsAny<ICollection<string>>())).Returns(new List<int> { 729 });
            _mockChart.Setup(x => x.GetTotalUsagesPerSegmentChartData(It.IsAny<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>())).Returns(SourceUsagesPerSegmentData);

            //Act
            var actual = _target.GetTotalUsagesPerSegmentReport(SourceUsageReportDataRequestWithAccountManagersSelection);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SourceUsagesPerSegmentData.Count, actual.Count);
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
        /// Gets the company null data.
        /// </summary>
        /// <value>
        /// The company null data.
        /// </value>
        private static List<CompanyData> CompanyNullData
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the get source usage report request.
        /// </summary>
        /// <value>
        /// The get source usage report request.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestQuarterlyDemo
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2015";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Quarter,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null
                };
            }
        }

        /// <summary>
        /// Gets the get source usage report request.
        /// </summary>
        /// <value>
        /// The get source usage report request.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestMonthlyFirstQuarterDemo
        {
            get
            {
                const string startDate = "02-02-2014";
                const string endDate = "08-08-2016";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Month,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null
                };
            }
        }

        /// <summary>
        /// Gets the Source usage report request monthly second Quarter demo.
        /// </summary>
        /// <value>
        /// The Source usage report request monthly second Quarter demo.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestMonthlySecondQuarterDemo
        {
            get
            {
                const string startDate = "10-03-2014";
                const string endDate = "10-09-2015";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Month,
                    FilterQueryData = SecondFilterQueryData,
                    SubSiteId = null
                };
            }
        }

        /// <summary>
        /// Gets the source usage report request monthly third Quarter demo.
        /// </summary>
        /// <value>
        /// The source usage report request monthly third Quarter demo.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestMonthlyThirdQuarterDemo
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Month,
                    FilterQueryData = ThirdFilterQueryData,
                    SubSiteId = null
                };
            }
        }

        /// <summary>
        /// Gets the source usage report request monthly fourth Quarter demo.
        /// </summary>
        /// <value>
        /// The source usage report request monthly fourth Quarter demo.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestMonthlyFourthQuarterDemo
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Month,
                    FilterQueryData = ForthFilterQueryData,
                    SubSiteId = null
                };
            }
        }

        /// <summary>
        /// Gets the get source usage report request.
        /// </summary>
        /// <value>
        /// The get source usage report request.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestWeeklyDemo
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2015";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Week,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null,
                };
            }
        }

        /// <summary>
        /// Gets the source usage report request for publisher.
        /// </summary>
        /// <value>
        /// The source usage report request for publisher.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestForPublisher
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2015";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Week,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null,
                    IsPublisher = true,
                    Publisher = "kluwer"
                };
            }
        }

        /// <summary>
        /// Gets the source usage report request for bju publisher.
        /// </summary>
        /// <value>
        /// The source usage report request for bju publisher.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        public static SourceUsageReportRequest SourceUsageReportRequestForBjuPublisher
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2015";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Week,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null,
                    IsPublisher = true,
                    Publisher = "Bju"
                };
            }
        }

        /// <summary>
        /// Gets the get application usage report request.
        /// </summary>
        /// <value>
        /// The get application usage report request.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestYearlyDemo
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null
                };
            }
        }

        /// <summary>
        /// Gets the get source usage report request.
        /// </summary>
        /// <value>
        /// The get source usage report request.
        /// </value>
        public static SourceUsageReportData SourceUsageReportData
        {
            get
            {
                return new SourceUsageReportData
                {
                    Charts = ChartData,
                    UniqueUsers = ChartData,
                    Years = Years,
                    TotalSearchType = "Year"
                };
            }
        }

        /// <summary>
        /// Gets the get source usage report request.
        /// </summary>
        /// <value>
        /// The get source usage report request.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportYearlyTypeData
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2015";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Year,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null
                };
            }
        }

        /// <summary>
        /// Gets the get source usage report request.
        /// </summary>
        /// <value>
        /// The get source usage report request.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportMonthlyTypeData
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2015";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Month,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null
                };
            }
        }

        /// <summary>
        /// Gets the get source usage report request.
        /// </summary>
        /// <value>
        /// The get source usage report request.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportWeeklyTypeData
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2015";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Week,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null
                };
            }
        }

        /// <summary>
        /// Gets the get source usage report request.
        /// </summary>
        /// <value>
        /// The get source usage report request.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportQuarterlyTypeData
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2015";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null
                };
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        public static ICollection<ChartData> ChartData
        {
            get
            {
                return new List<ChartData>
                    {
                        new ChartData {Name = "2015-5", Count = 10, Drilldown = true, Level = 1},
                        new ChartData {Name = "2015-6", Count = 10, Drilldown = true, Level = 2},
                        new ChartData {Name = "2016-7", Count = 10, Drilldown = true, Level = 3},
                        new ChartData {Name = "2016-8", Count = 10, Drilldown = true, Level = 4}
                    };
            }
        }

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public static ICollection<string> Years
        {
            get
            {
                return new List<string>
                    {
                        "2015","2016"

                    };
            }
        }

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public static ICollection<string> FirstFilterQueryData
        {
            get
            {
                return new List<string>
                    {
                        "2015","01"

                    };
            }
        }

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public static ICollection<string> SecondFilterQueryData
        {
            get
            {
                return new List<string>
                    {
                        "2015","02"

                    };
            }
        }

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public static ICollection<string> ThirdFilterQueryData
        {
            get
            {
                return new List<string>
                    {
                        "2015","03"

                    };
            }
        }

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public static ICollection<string> ForthFilterQueryData
        {
            get
            {
                return new List<string>
                    {
                        "2015","04"

                    };
            }
        }

        /// <summary>
        /// Gets the source usage report request without company.
        /// </summary>
        /// <value>
        /// The source usage report request demo without company.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestWithoutCompany
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    FilterQueryData = FirstFilterQueryData,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    SubSiteId = null
                };
            }
        }

        /// <summary>
        /// Gets the source usage report data request without company selection.
        /// </summary>
        /// <value>
        /// The source usage report data request without company selection.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportDataRequestWithoutCompanySelection
        {
            get
            {
                const string startDate = "09/01/2019";
                const string endDate = "08/31/2020";
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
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
        /// Gets the source usage report data request.
        /// </summary>
        /// <value>
        /// The source usage report data request.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportDataRequest
        {
            get
            {
                const string startDate = "09/01/2019";
                const string endDate = "08/31/2020";
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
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
        /// Gets the source usage report quarterly data.
        /// </summary>
        /// <value>
        /// The source usage report quarterly data.
        /// </value>
        private static SourceUsageReportData SourceUsageReportQuarterlyData => new SourceUsageReportData
        {
            Charts = AllChartData,
            Years = new List<string> { "2019-03", "2019-04", "2020-01", "2020-02", "2020-03" },
            TotalSearchType = ReportPeriod.Quarter
        };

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
        /// Gets the source usage report request for total usages per segment report.
        /// </summary>
        /// <returns> 
        /// The source usage report request for total usages per segment report
        /// </returns>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest GetSourceUsageReportRequestForTotalUsagesPerSegmentReport
        {
            get
            {
                const string startDate = "09/01/2019";
                const string endDate = "08/31/2020";
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    SubSiteId = null
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2 });
                request.Publishers.AddRange(new List<string> { "Kluwer" });
                return request;
            }
        }

        /// <summary>
        /// Gets the source usages per segment data.
        /// </summary>
        /// <value>
        /// The source usages per segment data.
        /// </value>
        private static ICollection<SegmentChartData> SourceUsagesPerSegmentData => new List<SegmentChartData>
        {
            new SegmentChartData {Count = 0, Key = "0.0", Name = "CustomerSegmentUnit", ParentKey = ""},
            new SegmentChartData {Count = 6, Key = "leg", Name = "Legal", ParentKey = "0.0"},
            new SegmentChartData {Count = 6, Key = "reprorights", Name = "Reprorights", ParentKey = "leg"}
        };

        /// <summary>
        /// Gets the source usage report data request with account managers selection.
        /// </summary>
        /// <value>
        /// The source usage report data request with account managers selection.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportDataRequestWithAccountManagersSelection
        {
            get
            {
                const string startDate = "05/01/2021";
                const string endDate = "06/02/2021";
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = null
                };
                request.AccountManagers.AddRange(new List<string> { "Mr. smit" });
                return request;
            }
        }


        #endregion
    }
}
