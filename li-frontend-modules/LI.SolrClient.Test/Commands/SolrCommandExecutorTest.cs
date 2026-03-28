using LI.SolrClient.Commands;
using LI.SolrClient.Commands.Parameters;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Query.FieldSerializers;
using LI.SolrClient.Query.QuerySerializers;
using LI.SolrClient.Results;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Net;

namespace LI.SolrClient.Test.Commands
{
    /// <summary>
    /// Solr command executor test class
    /// </summary>
    [TestClass]
    public class SolrCommandExecutorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The solr connection
        /// </summary>
        private Mock<ISolrConnection> _mockSolrConnection;

        /// <summary>
        /// The solr field serializer
        /// </summary>
        private ISolrFieldSerializer _solrFieldSerializer;

        /// <summary>
        /// The query serializer
        /// </summary>
        private ISolrQuerySerializer _querySerializer;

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
            _solrFieldSerializer = new DefaultFieldSerializer();
            _querySerializer = new DefaultQuerySerializer(_solrFieldSerializer);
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
        /// Scenario: Test for Add method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void AddTest()
        {
            //Arrange
            var configuration = new SolrConfiguration("http://10.0.1.2:8080/solr-4.8.1/MailBoxItem", 5000);
            var options = new UpdateOptions { CommitWithin = 10, CommitAfterUpdate = true };
            var documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                            {
                                new DocumentField("ID", "1"),
                                new DocumentField("DocumentID","765117189")
                            }
                    }
                };
            const HttpStatusCode expected = HttpStatusCode.OK;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK);

            //Act
            var target = new SolrCommandExecutor(_mockSolrConnection.Object, _solrFieldSerializer, _querySerializer);
            var actual = target.Add(configuration, documents, options);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for Commit method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void CommitTest()
        {
            //Arrange
            var configuration = new SolrConfiguration("http://10.0.1.2:8080/solr-4.8.1/MailBoxItem", 5000);
            var options = new CommitOptions();
            const HttpStatusCode expected = HttpStatusCode.OK;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK);

            //Act
            var target = new SolrCommandExecutor(_mockSolrConnection.Object, _solrFieldSerializer, _querySerializer);
            var actual = target.Commit(configuration, options);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for Delete method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            var configuration = new SolrConfiguration("http://10.0.1.2:8080/solr-4.8.1/MailBoxItem", 5000);
            var options = new DeleteOptions();
            IEnumerable<string> ids = new[] { "356322", "4525474" };
            IEnumerable<ISolrQuery> queries = new ISolrQuery[] { new SolrFieldQuery("Source", "ABC") };
            const HttpStatusCode expected = HttpStatusCode.OK;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK);

            //Act
            var target = new SolrCommandExecutor(_mockSolrConnection.Object, _solrFieldSerializer, _querySerializer);
            var actual = target.Delete(configuration, ids, queries, options);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for Optimize method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void OptimizeTest()
        {
            //Arrange
            var configuration = new SolrConfiguration("http://10.0.1.2:8080/solr-4.8.1/MailBoxItem", 5000);
            var options = new OptimizeOptions();
            const HttpStatusCode expected = HttpStatusCode.OK;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK);

            //Act
            var target = new SolrCommandExecutor(_mockSolrConnection.Object, _solrFieldSerializer, _querySerializer);
            var actual = target.Optimize(configuration, options);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for Ping method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void PingTest()
        {
            //Arrange
            var configuration = new SolrConfiguration("http://10.0.1.2:8080/solr-4.8.1/MailBoxItem", 5000);
            const HttpStatusCode expected = HttpStatusCode.OK;
            _mockSolrConnection.Setup(x => x.GetStatusCode(It.IsAny<ConnectionData>())).Returns(HttpStatusCode.OK);

            //Act
            var target = new SolrCommandExecutor(_mockSolrConnection.Object, _solrFieldSerializer, _querySerializer);
            var actual = target.Ping(configuration);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for Rollback method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void RollbackTest()
        {
            //Arrange
            var configuration = new SolrConfiguration("http://10.0.1.2:8080/solr-4.8.1/MailBoxItem", 5000);
            const HttpStatusCode expected = HttpStatusCode.OK;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK);

            //Act
            var target = new SolrCommandExecutor(_mockSolrConnection.Object, _solrFieldSerializer, _querySerializer);
            var actual = target.Rollback(configuration);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for Update method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void UpdateTest()
        {
            //Arrange
            var configuration = new SolrConfiguration("http://10.0.1.2:8080/solr-4.8.1/MailBoxItem", 5000);
            var options = new UpdateOptions { CommitWithin = 10, CommitAfterUpdate = true };
            var documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                            {
                                new DocumentField("ID", "1"),
                                new DocumentField("DocumentID","765117189"){FieldUpdateMode = UpdateMode.Set}
                            }
                    }
                };
            const HttpStatusCode expected = HttpStatusCode.OK;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK);

            //Act
            var target = new SolrCommandExecutor(_mockSolrConnection.Object, _solrFieldSerializer, _querySerializer);
            var actual = target.Update(configuration, documents, options);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
