using LI.BusinessLayer.Report;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace LI.BusinessLayer.Test.Report
{
    /// <summary>
    /// Export UserVisit ResultParserTest test class.
    /// </summary>
    [TestClass]
    public class ExportUserVisitResultParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IExportUserVisitResultParser _target;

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
            _target = new ExportUserVisitResultParser("LI")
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
        /// Scenario: Test method of parsing source the data for export 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseSourceTestForWeekly()
        {
            //Act
            var actual = _target.ParseVisitUsage(ExportUserVisitParserTestData.SolrPublisherAndPublication, ExportUserVisitParserTestData.ExportRequestDataForAllDepartment);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing source the data for export 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseSourceForWeekly()
        {
            //Act
            var actual = _target.ParseVisitUsage(ExportUserVisitParserTestData.SolrPublisherAndPublication, ExportUserVisitParserTestData.ExportRequestDataSolr);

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
            var actual = _target.ParseVisitUsage(null, null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing source the data for export when single publication title selected 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseSourceTestForSelectedPublicationTitle()
        {
            //Act
            var actual = _target.ParseVisitUsage(ExportUserVisitParserTestData.SolrPublisherAndPublicationForCompany, ExportUserVisitParserTestData.ExportRequestDataForAvailablePublicationTitle);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing source the data for export when label of year is empty 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseSourceSelectedPublicationTitleTest()
        {
            //Act
            var actual = _target.ParseVisitUsage(ExportUserVisitParserTestData.SolrPublisher, ExportUserVisitParserTestData.ExportRequestDataForAvailablePublicationTitle);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing source the data for export when label of year is empty 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseSourceSelectedUniqueUserTest()
        {
            //Act
            var actual = _target.ParseVisitUsage(ExportUserVisitParserTestData.SolrUniqueUsers, ExportUserVisitParserTestData.ExportRequestDataForAvailablePublicationTitle);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of missing visit usage. 
        /// Expectation: Result should not be null and count must be 2.
        /// </summary>
        [TestMethod]
        public void ExportMissingVisitUsageTest()
        {
            //Act
            var actual = _target.ParseVisitUsage(ExportUserVisitParserTestData.SolrUniqueMissingUsers, ExportUserVisitParserTestData.ExportRequestDataForAvailablePublicationTitle);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.UserVisitExportData.Count);
            var data1 = actual.UserVisitExportData.ElementAt(0)[ReportVisit.Geen];
            Assert.IsNotNull(data1);
            Assert.AreEqual(ReportVisit.Geen, data1.ElementAt(0).SegmentName);
            Assert.AreEqual(10, data1.ElementAt(0).TotalViewCount);
            Assert.AreEqual(8, data1.ElementAt(0).UniqueUserViewCount);
            Assert.AreEqual("2020", data1.ElementAt(0).Year);
            var data2 = actual.UserVisitExportData.ElementAt(1)[ReportVisit.Geen];
            Assert.IsNotNull(data2);
            Assert.AreEqual(ReportVisit.Geen, data2.ElementAt(1).SegmentName);
            Assert.AreEqual(8, data2.ElementAt(1).TotalViewCount);
            Assert.AreEqual(5, data2.ElementAt(1).UniqueUserViewCount);
            Assert.AreEqual("2021", data2.ElementAt(1).Year);
        }

        #endregion
    }
}