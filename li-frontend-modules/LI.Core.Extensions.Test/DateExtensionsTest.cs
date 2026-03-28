using LI.Core.Extensions.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Extensions.Test
{
    /// <summary>
    /// Date extensions test class
    /// </summary>
    [TestClass]
    public class DateExtensionsTest : TestBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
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

        #region Methods

        /// <summary>
        /// Scenario: Test ToSolrFormat method
        /// Expectation: Result should be solr date format
        ///</summary>
        [TestMethod]
        public void ToSolrFormatTest()
        {
            //Arrange
            var value = new DateTime(2013, 5, 10, 10, 49, 20, 200, DateTimeKind.Utc);
            const string expected = "2013-05-10T10:49:20.200Z";

            //Act
            var actual = value.ToSolrFormat();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
