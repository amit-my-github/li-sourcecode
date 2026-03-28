using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.ApplicationUsage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using IQueryGenerator = LI.BusinessLayer.Report.ApplicationUsage.IQueryGenerator;

namespace LI.BusinessLayer.Test.Report.ApplicationUsage
{
    /// <summary>
    /// Drilldown test class
    /// </summary>
    [TestClass]
    public class DrilldownTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDrilldown _target;

        /// <summary>
        /// The mock query generator
        /// </summary>
        private Mock<IQueryGenerator> _mockQueryGenerator;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock chart result parser
        /// </summary>
        private Mock<IChartResultParser> _mockChartResultParser;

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
            _mockChartResultParser = new Mock<IChartResultParser>();
            _target = new Drilldown("LI", _mockSolrSearcher.Object, _mockQueryGenerator.Object, _mockChartResultParser.Object)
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
        /// Scenario: Test method for getting drill down data
        /// Expectation: Result should not be null and should return data for drill down
        /// </summary>
        [TestMethod]
        public void GetDrilldownDataTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<ApplicationUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockChartResultParser.Setup(x => x.ParseDrilldown(It.IsAny<SolrResult>(), "Year")).Returns(ReportTestData.ApplicationUsageReportData);

            //Act
            var actual = _target.GetDrilldownData(ReportTestData.ApplicationUsageReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting drill down data null
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetDrilldownDataNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult()).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<ApplicationUsageReportRequest>())).Returns(ReportTestData.Query);

            //Act
            var actual = _target.GetDrilldownData(ReportTestData.ApplicationUsageReportRequest);

            //Assert
            Assert.IsNull(actual);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting drill down data where request is null
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetDrilldownRequestNullTest()
        {
            //Act
            var actual = _target.GetDrilldownData(null);

            //Assert
            Assert.AreEqual(null, actual);
        }

        #endregion
    }
}