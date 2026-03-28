using LI.BusinessLayer.Report;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace LI.BusinessLayer.Test.Report
{
    /// <summary>
    /// Export result parser test class.
    /// </summary>
    [TestClass]
    public class ExportResultParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IExportResultParser _target;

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
            _target = new ExportResultParser("LI")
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
        /// Scenario: Test method of parsing the data for export 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseTestForWeekly()
        {
            //Act
            var actual = _target.Parse(ExportResultParserTestData.SolrWeekResult);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the data for export monthly
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseTestForMonthly()
        {
            //Act
            var actual = _target.Parse(ExportResultParserTestData.SolrMonthlyResult);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the data for export Quarterly 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseTestForQuarterly()
        {
            //Act
            var actual = _target.Parse(ExportResultParserTestData.SolrQuarterResult);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the data for export yearly
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseTestForYearly()
        {
            //Act
            var actual = _target.Parse(ExportResultParserTestData.SolrYearResult);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the data for export 
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void ParseNullTest()
        {
            //Act
            var actual = _target.Parse(ExportResultParserTestData.SolrNullResult);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing source the data for export 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseSourceTestForWeekly()
        {
            //Act
            var actual = _target.ParseSourceUsage(ExportResultParserTestData.SolrPublisherAndPublication, ExportResultParserTestData.ExportRequestDataSolr);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing source the data where key is empty for export 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseSourceWithoutFacetKeyTest()
        {
            //Act
            var actual = _target.ParseSourceUsage(ExportResultParserTestData.SolrSourceUsageDataWithoutFacetKey, ExportResultParserTestData.ExportRequestDataSolrWithoutFacetKey);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of source usage parsing the data for export 
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageNullTest()
        {
            //Act
            var actual = _target.ParseSourceUsage(ExportResultParserTestData.SolrNullResult, ExportResultParserTestData.ExportRequestNullData);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing source the data for export when single publicationtitle selected 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseSourceTestForSelectedPublicationTitle()
        {
            //Act
            var actual = _target.ParseSourceUsage(ExportResultParserTestData.SolrPublisherAndPublicationForCompany, ExportResultParserTestData.ExportRequestDataForAvailablePublicationTitle);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing source the data for export when all department selected with single company
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseSourceTestForAllDepartment()
        {
            //Act
            var actual = _target.ParseSourceUsage(ExportResultParserTestData.SolrPublisherAndPublicationForAllDepartment, ExportResultParserTestData.ExportRequestDataForAllDepartment);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.SourceUsageExportData.ElementAt(0).Value.Count);
            Assert.AreEqual(1, actual.SourceUsageExportData.ElementAt(1).Value.Count);
        }

        #endregion
    }
}
