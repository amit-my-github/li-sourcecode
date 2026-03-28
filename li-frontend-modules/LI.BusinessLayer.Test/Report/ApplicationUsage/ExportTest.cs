using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.ApplicationUsage;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using Export = LI.BusinessLayer.Report.ApplicationUsage.Export;
using IQueryGenerator = LI.BusinessLayer.Report.ApplicationUsage.IQueryGenerator;

namespace LI.BusinessLayer.Test.Report.ApplicationUsage
{
    /// <summary>
    /// Export test class
    /// </summary>
    [TestClass]
    public class ExportTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IExport _target;

        /// <summary>
        /// The mock query generator
        /// </summary>
        private Mock<IQueryGenerator> _mockQueryGenerator;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock export result parser
        /// </summary>
        private Mock<IExportResultParser> _mockExportResultParser;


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
            _mockQueryGenerator = new Mock<IQueryGenerator>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockExportResultParser = new Mock<IExportResultParser>();
            _target = new Export("LI", _mockSolrSearcher.Object, _mockQueryGenerator.Object, _mockExportResultParser.Object)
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
        /// Scenario: Test method to get facet for unique user
        /// Expectation: Result should not be null and the facet should contain unique user 
        /// </summary>
        [TestMethod]
        public void GetFacetsTest()
        {
            //Arrange
            const string expectedFacet = "{\"Year,Week,SearchTypeID\":{\"type\":\"terms\",\"field\":\"Year\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Week\":{\"type\":\"terms\",\"field\":\"Week\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"SearchTypeID\":{\"type\":\"terms\",\"field\":\"SearchTypeID\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"UniqueUsers\":\"unique(UserID)\"}}}}}}}";

            //Act
            var type = new PrivateType(typeof(Export));
            var actual = (ISolrFacet[])type.InvokeStatic("GetFacets", null, CultureInfo.InvariantCulture);
            var actualFacet = FacetSerializer.Serialize(actual[0]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length == 4);
            Assert.AreEqual(expectedFacet, actualFacet[0].Value, "Facets are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get facet time period wise for year
        /// Expectation: Result should not be null and the facet should be for year
        /// </summary>
        [TestMethod]
        public void GetFacetTimePeriodWiseForYearTest()
        {
            //Arrange
            const string expectedFacet = "{\"Year,SearchTypeID\":{\"type\":\"terms\",\"field\":\"Year\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"SearchTypeID\":{\"type\":\"terms\",\"field\":\"SearchTypeID\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"UniqueUsers\":\"unique(UserID)\"}}}}}";

            //Act
            var type = new PrivateType(typeof(Export));
            var actual = (SolrJsonFacet)type.InvokeStatic("GetFacetTimePeriodWise", new object[] { AppUsageIndex.Year }, CultureInfo.InvariantCulture);
            var actualFacet = FacetSerializer.Serialize(actual);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacet, actualFacet[0].Value, "Facets are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get facet time period wise 
        /// Expectation: Result should not be null and the facet be for other period
        /// </summary>
        [TestMethod]
        public void GetFacetTimePeriodWiseTest()
        {
            //Arrange
            const string expectedFacet = "{\"Year,Week,SearchTypeID\":{\"type\":\"terms\",\"field\":\"Year\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"Week\":{\"type\":\"terms\",\"field\":\"Week\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"SearchTypeID\":{\"type\":\"terms\",\"field\":\"SearchTypeID\",\"limit\":-1,\"sort\":{\"index\":\"asc\"},\"facet\":{\"UniqueUsers\":\"unique(UserID)\"}}}}}}}";

            //Act
            var type = new PrivateType(typeof(Export));
            var actual = (SolrJsonFacet)type.InvokeStatic("GetFacetTimePeriodWise", new object[] { AppUsageIndex.Week }, CultureInfo.InvariantCulture);
            var actualFacet = FacetSerializer.Serialize(actual);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacet, actualFacet[0].Value, "Facets are not equal");
        }

        /// <summary>
        /// Scenario: Test method for getting export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetApplicationDataToExportTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<ApplicationUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockExportResultParser.Setup(x => x.Parse(It.IsAny<SolrResult>())).Returns(ExportReportData);

            //Act
            var actual = _target.GetApplicationDataToExport(ReportTestData.ApplicationUsageReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting export data return null
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetApplicationDataToExportNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult()).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<ApplicationUsageReportRequest>())).Returns(ReportTestData.Query);

            //Act
            var actual = _target.GetApplicationDataToExport(ReportTestData.ApplicationUsageReportRequest);

            //Assert
            Assert.IsNull(actual);
            _mockSolrSearcher.Verify();
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        public static ExportReportData ExportReportData
        {
            get
            {
                return new ExportReportData
                {
                    WeeklyData = ExportDataWeekly,
                    QuarterlyData = ExportDataQuarterly,
                    MonthlyData = ExportDataMonthly,
                    YearlyData = ExportDataYearly
                };
            }
        }

        /// <summary>
        /// Gets the export data weekly.
        /// </summary>
        /// <value>
        /// The export data weekly.
        /// </value>
        public static List<ExportData> ExportDataWeekly
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{Year = 2015,Subtype = 1,SearchTypeId = 1,UniqueUsers = 2,SearchesTotal = 10},
                   new ExportData{Year = 2015,Subtype = 1,SearchTypeId = 2,UniqueUsers = 2,SearchesTotal = 20},
                   new ExportData{Year = 2015,Subtype = 1,SearchTypeId = 3,UniqueUsers = 2,SearchesTotal = 30},
                   new ExportData{Year = 2015,Subtype = 1,SearchTypeId = 4,UniqueUsers = 2,SearchesTotal = 40}
                };
            }
        }
        /// <summary>
        /// Gets the export data monthly.
        /// </summary>
        /// <value>
        /// The export data monthly.
        /// </value>
        public static List<ExportData> ExportDataMonthly
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{Year = 2015,Subtype = 2,SearchTypeId = 1,UniqueUsers = 2,SearchesTotal = 10},
                   new ExportData{Year = 2015,Subtype = 2,SearchTypeId = 2,UniqueUsers = 2,SearchesTotal = 20},
                   new ExportData{Year = 2015,Subtype = 2,SearchTypeId = 3,UniqueUsers = 2,SearchesTotal = 30},
                   new ExportData{Year = 2015,Subtype = 2,SearchTypeId = 4,UniqueUsers = 2,SearchesTotal = 40}
                };
            }
        }

        /// <summary>
        /// Gets the export data Quarterly.
        /// </summary>
        /// <value>
        /// The export data Quarterly.
        /// </value>
        public static List<ExportData> ExportDataQuarterly
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{Year = 2015,Subtype = 3,SearchTypeId = 1,UniqueUsers = 2,SearchesTotal = 10},
                   new ExportData{Year = 2015,Subtype = 3,SearchTypeId = 2,UniqueUsers = 2,SearchesTotal = 20},
                   new ExportData{Year = 2015,Subtype = 3,SearchTypeId = 3,UniqueUsers = 2,SearchesTotal = 30},
                   new ExportData{Year = 2015,Subtype = 3,SearchTypeId = 4,UniqueUsers = 2,SearchesTotal = 40}
                };
            }
        }

        /// <summary>
        /// Gets the export data yearly.
        /// </summary>
        /// <value>
        /// The export data yearly.
        /// </value>
        public static List<ExportData> ExportDataYearly
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{Year = 2015,SearchTypeId = 1,UniqueUsers = 2,SearchesTotal = 10},
                   new ExportData{Year = 2015,SearchTypeId = 2,UniqueUsers = 2,SearchesTotal = 20},
                   new ExportData{Year = 2015,SearchTypeId = 3,UniqueUsers = 2,SearchesTotal = 30},
                   new ExportData{Year = 2015,SearchTypeId = 4,UniqueUsers = 2,SearchesTotal = 40}
                };
            }
        }

        #endregion
    }
}