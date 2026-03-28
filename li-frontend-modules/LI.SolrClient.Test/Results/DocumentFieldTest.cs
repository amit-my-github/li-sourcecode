using LI.SolrClient.Results;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Results
{
    /// <summary>
    /// Document field test class
    /// </summary>
    [TestClass]
    public class DocumentFieldTest : TestBase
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
        /// Scenario: Test for DocumentField Constructor with null name
        /// Expectation: Method must throw exception
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "LI.SolrClient.Results.DocumentField")]
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void DocumentFieldConstructorWithNullNameTest()
        {
            // ReSharper disable once AssignmentIsFullyDiscarded
            _ = new DocumentField(null, "test", typeof(string));
        }

        /// <summary>
        /// Scenario: Test for DocumentField Constructor with null value
        /// Expectation: Method must throw exception
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "LI.SolrClient.Results.DocumentField")]
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void DocumentFieldConstructorWithNullValueTest()
        {
            // ReSharper disable once AssignmentIsFullyDiscarded
            _ = new DocumentField("ID", null, typeof(string));
        }

        /// <summary>
        /// Scenario: Test for DocumentField Constructor with null type
        /// Expectation: Method must throw exception
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "LI.SolrClient.Results.DocumentField")]
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void DocumentFieldConstructorWithNullTypeTest()
        {
            // ReSharper disable once AssignmentIsFullyDiscarded
            _ = new DocumentField("ID", "13131", null);
        }

        #endregion
    }
}
