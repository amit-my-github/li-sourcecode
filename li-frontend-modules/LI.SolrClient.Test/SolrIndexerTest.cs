using LI.SolrClient.Commands;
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
using System.Globalization;
using System.Net;

namespace LI.SolrClient.Test
{
    /// <summary>
    /// Solr indexer test class
    /// </summary>
    [TestClass]
    public class SolrIndexerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The solr connection
        /// </summary>
        private Mock<ISolrConnection> _mockSolrConnection;

        /// <summary>
        /// The configuration
        /// </summary>
        private SolrConfiguration _configuration;

        /// <summary>
        /// The solr command executor
        /// </summary>
        private ISolrCommandExecutor _solrCommandExecutor;

        /// <summary>
        /// The query serializer
        /// </summary>
        private ISolrQuerySerializer _querySerializer;

        /// <summary>
        /// The target
        /// </summary>
        private ISolrIndexer _target;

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
            _querySerializer = new DefaultQuerySerializer(new DefaultFieldSerializer());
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
        /// Scenario: Test for Add with null configuration
        /// Expectation: Method must throw exception
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void AddNullConfigurationTest()
        {
            //Arrange
            _solrCommandExecutor = new SolrCommandExecutor(_mockSolrConnection.Object, new DefaultFieldSerializer(), _querySerializer);

            //Act
            _target = new SolrIndexer(_solrCommandExecutor);
            _target.Add(null, new List<SolrDocument>());
        }

        /// <summary>
        /// Scenario: Test for Add with null documents
        /// Expectation: Method must throw exception
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void AddNullDocumentsTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Default_Master", 5000);
            _solrCommandExecutor = new SolrCommandExecutor(_mockSolrConnection.Object, new DefaultFieldSerializer(), _querySerializer);

            //Act
            _target = new SolrIndexer(_solrCommandExecutor);
            _target.Add(_configuration, null);
        }

        /// <summary>
        /// Scenario: Test for Add method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void AddTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Default_Master", 5000);
            ConnectionData actualConnectionData = null;
            string actualPostContent = null;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK)
                                     .Callback((ConnectionData connectionData, string postContent) =>
                                         {
                                             actualConnectionData = connectionData;
                                             actualPostContent = postContent;
                                         });
            _solrCommandExecutor = new SolrCommandExecutor(_mockSolrConnection.Object, new DefaultFieldSerializer(), _querySerializer);
            var testDate = new DateTime(2015, 11, 27, 15, 30, 23);
            var documents = new List<SolrDocument>
                {
                    new SolrDocument
                        {
                            Fields = new List<DocumentField>
                                {
                                    new DocumentField("ID", 1),
                                    new DocumentField("DocumentID", "765117189"),
                                    new DocumentField("Timestamp", testDate),
                                    new DocumentField("IsAllow", true)
                                }
                        }
                };

            //Act
            _target = new SolrIndexer(_solrCommandExecutor);
            var actual = _target.Add(_configuration, documents);

            //Assert
            Assert.AreEqual(HttpStatusCode.OK, actual);
            Assert.AreEqual("http://192.168.0.1:8080/solr/TST_Default_Master/update", actualConnectionData.Url);
            Assert.AreEqual("<?xml version=\"1.0\" encoding=\"utf-8\"?><add><doc><field name=\"ID\"><![CDATA[1]]></field><field name=\"DocumentID\"><![CDATA[765117189]]></field><field name=\"Timestamp\"><![CDATA[" + testDate.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture) + "]]></field><field name=\"IsAllow\"><![CDATA[true]]></field></doc></add>", actualPostContent);
            Assert.AreEqual("text/xml; charset=UTF-8", actualConnectionData.ContentType);
            Assert.AreEqual(5000, actualConnectionData.Timeout);
        }

        /// <summary>
        /// Scenario: Test for Update with null configuration
        /// Expectation: Method must throw exception
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void UpdateNullConfigurationTest()
        {
            //Arrange
            _solrCommandExecutor = new SolrCommandExecutor(_mockSolrConnection.Object, new DefaultFieldSerializer(), _querySerializer);

            //Act
            _target = new SolrIndexer(_solrCommandExecutor);
            _target.Update(null, new List<SolrDocument>());
        }

        /// <summary>
        /// Scenario: Test for Update with null documents
        /// Expectation: Method must throw exception
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void UpdateNullDocumentsTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Default_Master", 5000);
            _solrCommandExecutor = new SolrCommandExecutor(_mockSolrConnection.Object, new DefaultFieldSerializer(), _querySerializer);

            //Act
            _target = new SolrIndexer(_solrCommandExecutor);
            _target.Update(_configuration, null);
        }

        /// <summary>
        /// Scenario: Test for Update method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void UpdateTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Default_Master", 5000);
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK);
            _solrCommandExecutor = new SolrCommandExecutor(_mockSolrConnection.Object, new DefaultFieldSerializer(), _querySerializer);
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

            //Act
            _target = new SolrIndexer(_solrCommandExecutor);
            var actual = _target.Update(_configuration, documents);

            //Assert
            Assert.AreEqual(HttpStatusCode.OK, actual);
        }

        /// <summary>
        /// Scenario: Test for Commit with null configuration
        /// Expectation: Method must throw exception
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void CommitNullConfigurationTest()
        {
            //Arrange
            _solrCommandExecutor = new SolrCommandExecutor(_mockSolrConnection.Object, new DefaultFieldSerializer(), _querySerializer);

            //Act
            _target = new SolrIndexer(_solrCommandExecutor);
            _target.Commit(null);
        }

        /// <summary>
        /// Scenario: Test for Commit method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void CommitTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Default_Master", 5000);
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK);
            _solrCommandExecutor = new SolrCommandExecutor(_mockSolrConnection.Object, new DefaultFieldSerializer(), _querySerializer);

            //Act
            _target = new SolrIndexer(_solrCommandExecutor);
            var actual = _target.Commit(_configuration);

            //Assert
            Assert.AreEqual(HttpStatusCode.OK, actual);
        }

        /// <summary>
        /// Scenario: Test for Optimize with null configuration
        /// Expectation: Method must throw exception
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void OptimizeNullConfigurationTest()
        {
            //Arrange
            _solrCommandExecutor = new SolrCommandExecutor(_mockSolrConnection.Object, new DefaultFieldSerializer(), _querySerializer);

            //Act
            _target = new SolrIndexer(_solrCommandExecutor);
            _target.Optimize(null);
        }

        /// <summary>
        /// Scenario: Test for Optimize method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void OptimizeTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Default_Master", 5000);
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK);
            _solrCommandExecutor = new SolrCommandExecutor(_mockSolrConnection.Object, new DefaultFieldSerializer(), _querySerializer);

            //Act
            _target = new SolrIndexer(_solrCommandExecutor);
            var actual = _target.Optimize(_configuration);

            //Assert
            Assert.AreEqual(HttpStatusCode.OK, actual);
        }

        /// <summary>
        /// Scenario: Test for Rollback with null configuration
        /// Expectation: Method must throw exception
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void RollbackNullConfigurationTest()
        {
            //Arrange
            _solrCommandExecutor = new SolrCommandExecutor(_mockSolrConnection.Object, new DefaultFieldSerializer(), _querySerializer);

            //Act
            _target = new SolrIndexer(_solrCommandExecutor);
            _target.Rollback(null);
        }

        /// <summary>
        /// Scenario: Test for Rollback method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void RollbackTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Default_Master", 5000);
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK);
            _solrCommandExecutor = new SolrCommandExecutor(_mockSolrConnection.Object, new DefaultFieldSerializer(), _querySerializer);

            //Act
            _target = new SolrIndexer(_solrCommandExecutor);
            var actual = _target.Rollback(_configuration);

            //Assert
            Assert.AreEqual(HttpStatusCode.OK, actual);
        }

        /// <summary>
        /// Scenario: Test for Delete with null configuration
        /// Expectation: Method must throw exception
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void DeleteNullConfigurationTest()
        {
            //Arrange
            _solrCommandExecutor = new SolrCommandExecutor(_mockSolrConnection.Object, new DefaultFieldSerializer(), _querySerializer);
            IEnumerable<string> ids = new[] { "356322", "4525474" };
            IEnumerable<ISolrQuery> queries = new ISolrQuery[] { new SolrFieldQuery("Source", "ABC") };

            //Act
            _target = new SolrIndexer(_solrCommandExecutor);
            _target.Delete(null, ids, queries);
        }

        /// <summary>
        /// Scenario: Test for Delete method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Default_Master", 5000);
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK);
            _solrCommandExecutor = new SolrCommandExecutor(_mockSolrConnection.Object, new DefaultFieldSerializer(), _querySerializer);
            IEnumerable<string> ids = new[] { "356322", "4525474" };
            IEnumerable<ISolrQuery> queries = new ISolrQuery[] { new SolrFieldQuery("Source", "ABC") };

            //Act
            _target = new SolrIndexer(_solrCommandExecutor);
            var actual = _target.Delete(_configuration, ids, queries);

            //Assert
            Assert.AreEqual(HttpStatusCode.OK, actual);
        }

        /// <summary>
        /// Scenario: Test for Ping with null configuration
        /// Expectation: Method must throw exception
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void PingNullConfigurationTest()
        {
            //Arrange
            _solrCommandExecutor = new SolrCommandExecutor(_mockSolrConnection.Object, new DefaultFieldSerializer(), _querySerializer);

            //Act
            _target = new SolrIndexer(_solrCommandExecutor);
            _target.Ping(null);
        }

        /// <summary>
        /// Scenario: Test for Ping method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void PingTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Default_Master", 5000);
            _mockSolrConnection.Setup(x => x.GetStatusCode(It.IsAny<ConnectionData>())).Returns(HttpStatusCode.OK);
            _solrCommandExecutor = new SolrCommandExecutor(_mockSolrConnection.Object, new DefaultFieldSerializer(), _querySerializer);

            //Act
            _target = new SolrIndexer(_solrCommandExecutor);
            var actual = _target.Ping(_configuration);

            //Assert
            Assert.AreEqual(HttpStatusCode.OK, actual);
        }

        #endregion
    }
}
