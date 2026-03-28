using LI.BusinessLayer.Report.UserSatisfactionScore;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.UserSatisfactionScore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.UserSatisfactionScore
{
    /// <summary>
    /// User satisfaction score report data provider test class
    /// </summary>
    [TestClass]
    public class UserSatisfactionScoreReportDataProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IUserSatisfactionScoreReportDataProvider _target;

        /// <summary>
        /// The chart data provider
        /// </summary>
        private Mock<IChartDataProvider> _mockChartDataProvider;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            _mockChartDataProvider= new Mock<IChartDataProvider>();
            _target = new UserSatisfactionScoreReportDataProvider(SubSiteCode.LegalIntelligence, _mockChartDataProvider.Object) 
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test "GetChartData" method with null request.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetChartDataNullTest()
        {
            //Arrange
            _mockChartDataProvider.Setup(x => x.GetChartData(It.IsAny<UserSatisfactionScoreReportRequest>())).Verifiable();

            //Act
            var actual = _target.GetChartData(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Charts.Count);
            Assert.AreEqual(0, actual.Years.Count);
            _mockChartDataProvider.Verify(x => x.GetChartData(It.IsAny<UserSatisfactionScoreReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetChartData" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetChartDataTest()
        {
            //Arrange
            _mockChartDataProvider.Setup(x => x.GetChartData(It.IsAny<UserSatisfactionScoreReportRequest>())).Returns(UserSatisfactionScoreData());

            //Act
            var actual = _target.GetChartData(UserSatisfactionScoreReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Charts.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the user satisfaction score report request.
        /// </summary>
        /// <value>
        /// The user satisfaction score report request.
        /// </value>
        private static UserSatisfactionScoreReportRequest UserSatisfactionScoreReportRequest => 
            new UserSatisfactionScoreReportRequest 
            { 
                ReportOption = SearchReportGroup.CurrentPeriod,
                ReportPeriod = ReportPeriod.Week,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };

        /// <summary>
        /// Users the satisfaction score data.
        /// </summary>
        /// <returns>
        /// Returns User satisfaction score data
        /// </returns>
        private static UserSatisfactionScoreData UserSatisfactionScoreData()
        {
            var userSatisfactionScoreReportData = new UserSatisfactionScoreData();
            userSatisfactionScoreReportData.Charts.AddRange(ChartData);
            userSatisfactionScoreReportData.Years.AddRange(Years);
            return userSatisfactionScoreReportData;
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        private static ICollection<ChartData> ChartData => new List<ChartData>
        {
            new ChartData{Name = "2023-01", Count = 12},
            new ChartData{Name = "2023-02", Count = 22},
            new ChartData{Name = "2023-03", Count = 32},
        };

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
                    "2023"
                };
            }
        }

        #endregion
    }
}
