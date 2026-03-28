using LI.SolrClient.Commands;
using LI.SolrClient.Configuration;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Net;

namespace LI.SolrClient.Test.Commands
{
    /// <summary>
    /// Rollback command test class
    /// </summary>
    [TestClass]
    public class RollbackCommandTest : TestBase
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
            const HttpStatusCode expected = HttpStatusCode.OK;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK);

            //Act
            var target = new RollbackCommand(configuration);
            var actual = target.Execute(_mockSolrConnection.Object);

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
            
            //Act
            var target = new RollbackCommand(configuration);
            target.Execute(null);
        }

        #endregion
    }
}
