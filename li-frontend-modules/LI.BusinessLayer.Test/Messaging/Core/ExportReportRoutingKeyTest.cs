using LI.BusinessLayer.Messaging.Core;
using LI.BusinessLayer.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.BusinessLayer.Test.Messaging.Core
{
    /// <summary>
    /// Export report routing key test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ExportReportRoutingKeyTest : TestBase
    {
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
        /// Scenario: Test method for "GetMatchExpression".
        /// Expectation: Result should be "export.report.*". 
        ///</summary>
        [TestMethod]
        public void GetMatchExpressionTest()
        {
            //Act
            var actual = ExportReportRoutingKey.GetMatchExpression();

            //Assert
            Assert.AreEqual("export.report.*", actual);
        }


        /// <summary>
        /// Scenario: Test method for "GetKey".
        /// Expectation: Result should be "export.report.search-report". 
        ///</summary>
        [TestMethod]
        public void GetKeyTest()
        {
            //Act
            var actual = ExportReportRoutingKey.GetKey(ExportReportName.SearchReport);

            //Assert
            Assert.AreEqual("export.report.search-report", actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetName".
        /// Expectation: Result should be "search-report". 
        ///</summary>
        [TestMethod]
        public void GetNameTest()
        {
            //Arrange
            const string routingKey = "export.report.search-report";

            //Act
            var actual = ExportReportRoutingKey.GetName(routingKey);

            //Assert
            Assert.AreEqual("search-report", actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetName" with invalid key.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetNameInvalidTest()
        {
            //Arrange
            const string routingKey = "abc.report.search-report";

            //Act
            var actual = ExportReportRoutingKey.GetName(routingKey);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion
    }
}