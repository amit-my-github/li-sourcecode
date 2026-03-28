using LI.SolrClient.Schema;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Schema
{
    /// <summary>
    /// Solr field type test class
    /// </summary>
    [TestClass]
    public class SolrFieldTypeTest : TestBase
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
        /// Scenario: Test for SolrFieldType Constructor
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void SolrFieldTypeConstructorTest()
        {
            //Arrange
            const string name = "string";
            const string solrType = "solr.StrField";

            //Act
            var target = new SolrFieldType(name, solrType);

            //Assert
            Assert.AreEqual(name, target.Name);
            Assert.AreEqual(solrType, target.SolrType);
        }

        /// <summary>
        /// Scenario: Test for SolrFieldType Constructor with null name
        /// Expectation: Method must throw exception
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "LI.SolrClient.Schema.SolrFieldType")]
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void SolrFieldTypeConstructorNullNameTest()
        {
            //Arrange
            const string solrType = "solr.StrField";

            //Act            
            _ = new SolrFieldType(null, solrType);
        }

        /// <summary>
        /// Scenario: Test for SolrFieldType Constructor with null type
        /// Expectation: Method must throw exception
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "LI.SolrClient.Schema.SolrFieldType")]
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void SolrFieldTypeConstructorNullTypeTest()
        {
            //Arrange
            const string name = "string";

            //Act            
            _ = new SolrFieldType(name, null);
        }

        #endregion
    }
}
