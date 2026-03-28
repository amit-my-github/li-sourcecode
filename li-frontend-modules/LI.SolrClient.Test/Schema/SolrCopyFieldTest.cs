using LI.SolrClient.Schema;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Schema
{
    /// <summary>
    /// Solr copy field test class
    /// </summary>
    [TestClass]
    public class SolrCopyFieldTest : TestBase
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
        /// Scenario: Test for SolrCopyField Constructor with null source
        /// Expectation: Method must throw exception
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "LI.SolrClient.Schema.SolrCopyField")]
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void SolrCopyFieldConstructorNullSourceTest()
        {
            //Arrange
            const string destination = "Source";

            //Act            
            _ = new SolrCopyField(null, destination);
        }

        /// <summary>
        /// Scenario: Test for SolrCopyField Constructor with null destination
        /// Expectation: Method must throw exception
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "LI.SolrClient.Schema.SolrCopyField")]
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void SolrCopyFieldConstructorNullDestinationTest()
        {
            //Arrange
            const string source = "ID";

            //Act            
            _ = new SolrCopyField(source, null);
        }

        /// <summary>
        /// Scenario: Test for SolrCopyField Constructor
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void SolrCopyFieldConstructorTest()
        {
            //Arrange
            const string source = "ID";
            const string destination = "Source";

            //Act
            var target = new SolrCopyField(source, destination);

            //Assert
            Assert.AreEqual(source, target.Source);
            Assert.AreEqual(destination, target.Destination);
        }

        #endregion
    }
}
