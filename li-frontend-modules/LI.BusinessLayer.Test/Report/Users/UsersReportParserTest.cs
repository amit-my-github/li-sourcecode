using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.Users;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Report.Users
{
    /// <summary>
    /// Users report parser test class
    /// </summary>
    [TestClass]
    public class UsersReportParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private UsersReportParser _target;

        /// <summary>
        /// The mock fill empty facet
        /// </summary>
        private Mock<IEmptyFacetFiller> _mockEmptyFacetFiller;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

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
            _mockEmptyFacetFiller = new Mock<IEmptyFacetFiller>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _target = new UsersReportParser("LI", _mockEmptyFacetFiller.Object, _mockSubSiteInformation.Object)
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
        /// Scenario: Test method of parsing the users report data where bucket is null for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseNullBucketDataTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.SubSiteUniqueUsersRefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.FacetWithoutBucketResult, ReportTestData.UsersReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the users report weekly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseWeeklyTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.SubSiteUniqueUsersRefillFacets);
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SiteInformationDetails);

            //Act
            var actual = _target.Parse(ReportTestData.SubSitesUniqueUsersWeekResult, ReportTestData.UsersReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(14, actual.ChartData.Count);
            Assert.AreEqual(12, actual.Years.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.SubSites.Count);
            Assert.AreEqual("LI", actual.ChartData.ElementAt(0).Name);
            Assert.AreEqual("2022", actual.ChartData.ElementAt(0).Year);
            Assert.AreEqual("02", actual.ChartData.ElementAt(0).Period);
            Assert.AreEqual(6, actual.ChartData.ElementAt(0).Count);
            Assert.AreEqual("TI", actual.ChartData.ElementAt(1).Name);
            Assert.AreEqual(4, actual.ChartData.ElementAt(1).Count);
            Assert.AreEqual("02", actual.ChartData.ElementAt(1).Period);
            Assert.AreEqual("2022", actual.ChartData.ElementAt(1).Year);
        }

        /// <summary>
        /// Scenario: Test method of parsing the users report monthly end year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseMonthlyEndYearTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.SubSiteUniqueUsersRefillFacets);
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SiteInformationDetails);

            //Act
            var actual = _target.Parse(ReportTestData.SubSiteUniqueUsersMonthResultEndYear, ReportTestData.UsersReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(14, actual.ChartData.Count);
            Assert.AreEqual(12, actual.Years.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.SubSites.Count);
            Assert.AreEqual("LI", actual.ChartData.ElementAt(0).Name);
            Assert.AreEqual("2022", actual.ChartData.ElementAt(0).Year);
            Assert.AreEqual("02", actual.ChartData.ElementAt(0).Period);
            Assert.AreEqual(6, actual.ChartData.ElementAt(0).Count);
            Assert.AreEqual("TI", actual.ChartData.ElementAt(1).Name);
            Assert.AreEqual(4, actual.ChartData.ElementAt(1).Count);
            Assert.AreEqual("02", actual.ChartData.ElementAt(1).Period);
            Assert.AreEqual("2022", actual.ChartData.ElementAt(1).Year);
        }

        /// <summary>
        /// Scenario: Test method of parsing the users report the data for chart when result null
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void ParseNullTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.SubSiteUniqueUsersRefillFacets);

            //Act
            var actual = _target.Parse(null, ReportTestData.UsersReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void ParseForNullRequestTest()
        {
            //Act   
            var actual = _target.Parse(ReportTestData.SubSiteUniqueUsersWeekResult, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the users report monthly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseMonthlyTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.SubSiteUniqueUsersRefillFacets);
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SiteInformationDetails);

            //Act
            var actual = _target.Parse(ReportTestData.SubSiteUniqueUsersMonthResult, ReportTestData.UsersReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(14, actual.ChartData.Count);
            Assert.AreEqual(12, actual.Years.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.SubSites.Count);
            Assert.AreEqual("LI", actual.ChartData.ElementAt(0).Name);
            Assert.AreEqual("2022", actual.ChartData.ElementAt(0).Year);
            Assert.AreEqual("02", actual.ChartData.ElementAt(0).Period);
            Assert.AreEqual(6, actual.ChartData.ElementAt(0).Count);
            Assert.AreEqual("TI", actual.ChartData.ElementAt(1).Name);
            Assert.AreEqual(4, actual.ChartData.ElementAt(1).Count);
            Assert.AreEqual("02", actual.ChartData.ElementAt(1).Period);
            Assert.AreEqual("2022", actual.ChartData.ElementAt(1).Year);
        }

        /// <summary>
        /// Scenario: Test method of parsing the users report Weekly with previous year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseWeeklyWithPreviousYearTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.SubSiteUniqueUsersRefillFacets);
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SiteInformationDetails);

            //Act
            var actual = _target.Parse(ReportTestData.SubSiteUniqueUsersWithPreviousWeekResult, ReportTestData.UsersReportRequestWeeklyWithPreviousYear);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(14, actual.ChartData.Count);
            Assert.AreEqual(12, actual.Years.Count);
            Assert.AreEqual(14, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.SubSites.Count);
            Assert.AreEqual("LI", actual.ChartData.ElementAt(0).Name);
            Assert.AreEqual("2022", actual.ChartData.ElementAt(0).Year);
            Assert.AreEqual("02", actual.ChartData.ElementAt(0).Period);
            Assert.AreEqual(6, actual.ChartData.ElementAt(0).Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the users report monthly the data without sub facet for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseMonthlyWithoutSubFacetTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.SubSiteUniqueUsersRefillFacets);
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SiteInformationDetails);

            //Act
            var actual = _target.Parse(ReportTestData.FacetResultMonthlyWithoutSubFacet, ReportTestData.UsersReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(14, actual.ChartData.Count);
            Assert.AreEqual(12, actual.Years.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.SubSites.Count);
            Assert.AreEqual("LI", actual.ChartData.ElementAt(0).Name);
            Assert.AreEqual("2022", actual.ChartData.ElementAt(0).Year);
            Assert.AreEqual("02", actual.ChartData.ElementAt(0).Period);
            Assert.AreEqual(6, actual.ChartData.ElementAt(0).Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the users report yearly with previous year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseYearlyWithPreviousYearTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.SubSiteUniqueUsersYearlyRefillFacets);
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SiteInformationDetails);

            //Act
            var actual = _target.Parse(ReportTestData.SubSiteUniqueUsersWithPreviousYearResult, ReportTestData.UsersReportRequestYearlyWithPreviousYear);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.ChartData.Count);
            Assert.AreEqual(3, actual.Years.Count);
            Assert.AreEqual(5, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.SubSites.Count);             
        }

        /// <summary>
        /// Scenario: Test method of parsing the users report yearly the data without sub facet for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseYearlyWithoutSubFacetTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.SubSiteUniqueUsersYearlyRefillFacets);
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SiteInformationDetails);

            //Act
            var actual = _target.Parse(ReportTestData.SubSiteUniqueUsersYearlyWithoutSubFacet, ReportTestData.UsersReportRequestYearly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.ChartData.Count);
            Assert.AreEqual(3, actual.Years.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.SubSites.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the users report monthly without sub facet the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseMonthlyDataWithoutSubFacetTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.SubSiteUniqueUsersRefillFacets);
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SiteInformationDetails);

            //Act
            var actual = _target.Parse(ReportTestData.SubSiteUniqueUsersMonthlyWithoutSubFacetResult, ReportTestData.UsersReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(14, actual.ChartData.Count);
            Assert.AreEqual(12, actual.Years.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.SubSites.Count);
            Assert.AreEqual("LI", actual.ChartData.ElementAt(0).Name);
            Assert.AreEqual("2022", actual.ChartData.ElementAt(0).Year);
            Assert.AreEqual("02", actual.ChartData.ElementAt(0).Period);
            Assert.AreEqual(6, actual.ChartData.ElementAt(0).Count);
            Assert.AreEqual("TI", actual.ChartData.ElementAt(1).Name);
            Assert.AreEqual(4, actual.ChartData.ElementAt(1).Count);
            Assert.AreEqual("02", actual.ChartData.ElementAt(1).Period);
            Assert.AreEqual("2022", actual.ChartData.ElementAt(1).Year);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the site information details.
        /// </summary>
        /// <value>
        /// The site information details.
        /// </value>
        public static ICollection<Model.BusinessModel.SubSite.SubSiteInformation> SiteInformationDetails => new List<Model.BusinessModel.SubSite.SubSiteInformation>
        {
            new Model.BusinessModel.SubSite.SubSiteInformation
            {
                Id = 1,
                Name = "Legal Intelligence",
                Code = "LI",
                DefaultTheme = "Red",
                IsDefault = true
            },
            new Model.BusinessModel.SubSite.SubSiteInformation
            {
                Id = 2,
                Name = "Tax Intelligence",
                Code = "TI",
                DefaultTheme = "TaxIntelligence",
                IsDefault = false
            },
            new Model.BusinessModel.SubSite.SubSiteInformation
            {
                Id = 3,
                Name = "Public Intelligence",
                Code = "PI",
                DefaultTheme = "PublicIntelligence",
                IsDefault = false
            }
        };

        #endregion
    }
}
