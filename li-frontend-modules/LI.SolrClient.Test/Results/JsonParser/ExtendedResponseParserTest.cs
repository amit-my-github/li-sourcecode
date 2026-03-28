using LI.SolrClient.Results;
using LI.SolrClient.Results.JsonParser;
using LI.SolrClient.Schema;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;
using System;

namespace LI.SolrClient.Test.Results.JsonParser
{
    /// <summary>
    /// Extended response parser test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ExtendedResponseParserTest : TestBase
    {
        #region Member variables
        
        /// <summary>
        /// The target
        /// </summary>
        private ISolrResponseParser _target;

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
            _target = new ExtendedResponseParser();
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
        /// Scenario: Test for Parse method when null result
        /// Expectation: Result should be null
        ///</summary>
        [TestMethod]
        public void ParseTest()
        {
            //Arrange
            var response = new JObject();
            var schema = new SolrSchema();
            var result = GetNull();
            
            //Act
            _target.Parse(response, schema, result);

            //Assert
            Assert.IsNull(result);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the null.
        /// </summary>
        /// <returns>Returns solr result</returns>
        private static SolrResult GetNull()
        {
            return null;
        }

        #endregion
    }
}
