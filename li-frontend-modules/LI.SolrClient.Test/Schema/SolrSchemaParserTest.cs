using LI.SolrClient.Commands;
using LI.SolrClient.Configuration;
using LI.SolrClient.Schema;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.SolrClient.Test.Schema
{
    /// <summary>
    /// Solr schema parser test class
    /// </summary>
    [TestClass]
    public class SolrSchemaParserTest : TestBase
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
        /// The target
        /// </summary>
        private ISolrSchemaParser _target;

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
        /// Scenario: Test for GetSchema method with search instance
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void GetSchemaForSearchInstanceTest()
        {
            var actual = SolrSchema("http://192.168.0.1:8080/solr/TST_Default_Master", "schema_search.json");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("ID", actual.UniqueKey);
            Assert.AreEqual("Text_Text_2", actual.DefaultSearchField);
            Assert.AreEqual("AND", actual.DefaultOperator);
            Assert.AreEqual(36, actual.SolrFieldTypes.Count);
            Assert.AreEqual(43, actual.SolrFields.Count);
            Assert.AreEqual(1, actual.SolrDynamicFields.Count);
            Assert.AreEqual(2, actual.SolrCopyFields.Count);
        }

        /// <summary>
        /// Scenario: Test for GetSchema method with AwarenessBox instance
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void GetSchemaForAwarenessBoxInstanceTest()
        {
            var actual = SolrSchema("http://192.168.0.1:8080/solr/TST_AwarenessBox", "schema_awarenessBox.json");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Id", actual.UniqueKey);
            Assert.AreEqual("DocumentId", actual.DefaultSearchField);
            Assert.AreEqual("AND", actual.DefaultOperator);
            Assert.AreEqual(7, actual.SolrFieldTypes.Count);
            Assert.AreEqual(15, actual.SolrFields.Count);
            Assert.AreEqual(0, actual.SolrDynamicFields.Count);
            Assert.AreEqual(0, actual.SolrCopyFields.Count);
        }

        /// <summary>
        /// Scenario: Test for GetSchema method with Autocomplete instance
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void GetSchemaForAutoCompleteInstanceTest()
        {
            var actual = SolrSchema("http://192.168.0.1:8080/solr/TST_Autocomplete", "schema_autocomplete.json");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Signature", actual.UniqueKey);
            Assert.AreEqual("AutoComplete", actual.DefaultSearchField);
            Assert.AreEqual("AND", actual.DefaultOperator);
            Assert.AreEqual(7, actual.SolrFieldTypes.Count);
            Assert.AreEqual(8, actual.SolrFields.Count);
            Assert.AreEqual(0, actual.SolrDynamicFields.Count);
            Assert.AreEqual(1, actual.SolrCopyFields.Count);
        }

        /// <summary>
        /// Scenario: Test for GetSchema method with Logging instance
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void GetSchemaForLoggingInstanceTest()
        {
            var actual = SolrSchema("http://192.168.0.1:8080/solr/TST_Logging_Master", "schema_logging.json");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("ID", actual.UniqueKey);
            Assert.AreEqual(null, actual.DefaultSearchField);
            Assert.AreEqual(null, actual.DefaultOperator);
            Assert.AreEqual(9, actual.SolrFieldTypes.Count);
            Assert.AreEqual(37, actual.SolrFields.Count);
            Assert.AreEqual(0, actual.SolrDynamicFields.Count);
            Assert.AreEqual(5, actual.SolrCopyFields.Count);
        }

        /// <summary>
        /// Scenario: Test for GetSchema method with no field
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void GetSchemaForNoFieldTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/Dummy_Master", 5000);
            _mockSolrConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_nofield.json"));
            //Act
            _target = new SolrSchemaParser(_mockSolrConnection.Object);
            SolrSchemaParser.FlushSchemaCache();
            var actual = _target.GetSchema(_configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.SolrFieldTypes.Count);
            Assert.AreEqual(1, actual.SolrFields.Count);
            Assert.AreEqual(0, actual.SolrDynamicFields.Count);
            Assert.AreEqual(0, actual.SolrCopyFields.Count);
        }

        /// <summary>
        /// Scenario: Test for GetSchema method with empty json
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void GetSchemaForEmptyJsonTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/Dummy2_Master", 5000);
            _mockSolrConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(string.Empty);
            //Act
            _target = new SolrSchemaParser(_mockSolrConnection.Object);
            SolrSchemaParser.FlushSchemaCache();
            var actual = _target.GetSchema(_configuration);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Solr schema.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns Solr schema
        /// </returns>
        private SolrSchema SolrSchema(string url, string fileName)
        {
            //Arrange
            _configuration = new SolrConfiguration(url, 5000);
            _mockSolrConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData(fileName));

            //Act
            _target = new SolrSchemaParser(_mockSolrConnection.Object);
            SolrSchemaParser.FlushSchemaCache();
            var actual = _target.GetSchema(_configuration);
            return actual;
        }

        #endregion
    }
}
