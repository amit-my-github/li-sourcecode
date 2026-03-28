using LI.SolrClient.Commands;
using LI.SolrClient.Commands.Parameters;
using LI.SolrClient.Configuration;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Globalization;
using System.Net;

namespace LI.SolrClient.Test.Commands
{
    /// <summary>
    /// Optimize command test class
    /// </summary>
    [TestClass]
    public class OptimizeCommandTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The solr connection
        /// </summary>
        private Mock<ISolrConnection> _mockSolrConnection;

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
            _mockSolrConnection = new Mock<ISolrConnection>();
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
        /// Scenario: Test for Execute method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void ExecuteTest()
        {
            //Arrange
            var configuration = new SolrConfiguration("http://10.0.1.2:8080/solr-4.8.1/MailBoxItem", 5000);
            var options = new OptimizeOptions();
            const HttpStatusCode expected = HttpStatusCode.OK;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK);

            //Act
            var target = new OptimizeCommand(configuration, options);
            HttpStatusCode actual = target.Execute(_mockSolrConnection.Object);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for Execute method with null
        /// Expectation: Result should be Exception
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void ExecuteWithNullTest()
        {
            //Arrange
            var configuration = new SolrConfiguration("http://10.0.1.2:8080/solr-4.8.1/MailBoxItem", 5000);
            var options = new OptimizeOptions();
            
            //Act
            var target = new OptimizeCommand(configuration, options);
            target.Execute(null);
        }

        /// <summary>
        /// Scenario: Test for convert to xml
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void ConvertToXmlTest()
        {
            //Arrange
            var configuration = new SolrConfiguration("http://10.0.1.2:8080/solr-4.8.1/MailBoxItem", 5000);
            var options = new OptimizeOptions { SoftCommit = true, WaitFlush = true, WaitSearcher = true, MaxSegments = 10 };
            const string expectedResult = "<?xml version=\"1.0\" encoding=\"utf-8\"?><optimize waitFlush=\"true\" softCommit=\"true\" waitSearcher=\"true\" maxSegments=\"10\" />";

            //Act
            var target = new OptimizeCommand(configuration, options);
            var po = new PrivateObject(target);
            var actual = po.Invoke("ConvertToXml", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expectedResult, actual);
        }

        #endregion
    }
}
