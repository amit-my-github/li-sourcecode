using LI.SolrClient.Commands;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;

namespace LI.SolrClient.Test.Commands
{
    /// <summary>
    /// Solr connection test class
    /// </summary>
    [TestClass]
    public class SolrConnectionTest : TestBase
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

        #region Test methods

        /// <summary>
        /// Scenario: Test for GetPostBytes method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void GetPostBytesTest()
        {
            //Arrange
            const string content = "test data";

            //Act
            var actual = SolrConnection.GetPostBytes(content);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test for GetRetryInterval method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void GetRetryIntervalTest()
        {
            //Act
            var pt = new PrivateType(typeof(SolrConnection));
            var actual =  pt.InvokeStatic("GetRetryInterval", new object[] {300}, CultureInfo.InvariantCulture);
            
            //Assert
            Assert.AreEqual(300, actual);
        }

        /// <summary>
        /// Scenario: Test for GetRetryInterval method null test
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void GetRetryIntervalNullTest()
        {
            //Act
            var pt = new PrivateType(typeof(SolrConnection));
            var actual = pt.InvokeStatic("GetRetryInterval", new object[] { null }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(30000, actual);
        }

        #endregion
    }
}
