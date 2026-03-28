using LI.SolrClient.Schema;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Schema
{
    /// <summary>
    /// Solr field test class
    /// </summary>
    [TestClass]
    public class SolrFieldTest : TestBase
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
        /// Scenario: Test for SolrField Constructor
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void SolrFieldConstructorTest()
        {
            //Arrange
            const string name = "Source";
            var type = new SolrFieldType("string", "solr.StrField");

            //Act
            var target = new SolrField(name, type, true);

            //Assert
            Assert.AreEqual(name, target.Name);
            Assert.AreEqual(true, target.IsMultivalued);
            Assert.AreEqual(typeof(string[]), target.NativeType);
        }

        /// <summary>
        /// Scenario: Test for SolrField Constructor with null name
        /// Expectation: Method must throw exception
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "LI.SolrClient.Schema.SolrField")]
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void SolrFieldConstructorNullNameTest()
        {
            //Arrange
            var type = new SolrFieldType("string", "solr.StrField");

            //Act            
            _ = new SolrField(null, type, true);
        }

        /// <summary>
        /// Scenario: Test for SolrField Constructor with null type
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "LI.SolrClient.Schema.SolrField")]
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void SolrFieldConstructorNullTypeTest()
        {
            //Arrange
            const string name = "Source";

            //Act
            _ = new SolrField(name, null, true);            
        }

        #endregion
    }
}
