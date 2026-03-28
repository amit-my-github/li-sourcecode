using LI.SolrClient.Commands;
using LI.SolrClient.Commands.Parameters;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Query.FieldSerializers;
using LI.SolrClient.Query.QuerySerializers;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;

namespace LI.SolrClient.Test.Commands
{
    /// <summary>
    /// Delete command test class
    /// </summary>
    [TestClass]
    public class DeleteCommandTest : TestBase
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
            var options = new DeleteOptions();
            IEnumerable<string> ids = new[] { "356322", "4525474" };
            IEnumerable<ISolrQuery> queries = new ISolrQuery[] { new SolrFieldQuery("Source", "ABC") };
            ISolrQuerySerializer querySerializer = new DefaultQuerySerializer(new DefaultFieldSerializer());
            const HttpStatusCode expected = HttpStatusCode.OK;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK);

            //Act
            var target = new DeleteCommand(configuration, ids, queries, options, querySerializer);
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
            var options = new DeleteOptions();
            IEnumerable<string> ids = new[] { "356322", "4525474" };
            IEnumerable<ISolrQuery> queries = new ISolrQuery[] { new SolrFieldQuery("Source", "ABC") };
            ISolrQuerySerializer querySerializer = new DefaultQuerySerializer(new DefaultFieldSerializer());
            
            //Act
            var target = new DeleteCommand(configuration, ids, queries, options, querySerializer);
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
            var options = new DeleteOptions { CommitWithin = 10 };
            IEnumerable<string> ids = new[] { "356322", "4525474" };
            IEnumerable<ISolrQuery> queries = new ISolrQuery[] { new SolrFieldQuery("Source", "ABC") };
            ISolrQuerySerializer querySerializer = new DefaultQuerySerializer(new DefaultFieldSerializer());
            const string expectedResult = "<?xml version=\"1.0\" encoding=\"utf-8\"?><delete commitWithin=\"10\"><id>356322</id><id>4525474</id><query><![CDATA[Source:(\"ABC\")]]></query></delete>";

            //Act
            var target = new DeleteCommand(configuration, ids, queries, options, querySerializer);
            var po = new PrivateObject(target);
            var actual = po.Invoke("ConvertToXml", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expectedResult, actual);
        }

        #endregion
    }
}
