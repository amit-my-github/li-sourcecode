using LI.SolrClient.Core.DataType;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;

namespace LI.SolrClient.Test.Core.DataType
{
    /// <summary>
    /// Solr date test class
    /// </summary>
    [TestClass]
    public class SolrDateTest : TestBase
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
        /// Scenario: Test for SolrDate Constructor
        /// Expectation: Date must be converted in universal time
        ///</summary>
        [TestMethod]
        public void SolrDateConstructorTest()
        {
            //Arrange
            var testDate = new DateTime(2015, 4, 24, 4, 30, 10, 234);
            var expected = testDate.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);

            //Act
            var date = new SolrDate(testDate);
            var actual = date.ToString();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrDate Constructor with universal time
        /// Expectation: Date must be same as provided
        ///</summary>
        [TestMethod]
        public void SolrDateConstructorWithUniversalTimeTest()
        {
            //Arrange
            const string expected = "2015-04-24T04:30:10.234Z";

            //Act
            var date = new SolrDate(new DateTime(2015, 4, 24, 4, 30, 10, 234), true);
            var actual = date.ToString();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrDate Constructor with universal time and zero hour
        /// Expectation: Date must be same as provided
        ///</summary>
        [TestMethod]
        public void SolrDateConstructorWithUniversalTimeAndZeroHourTest()
        {
            //Arrange
            const string expected = "2015-04-24T00:00:00.000Z";

            //Act
            var date = new SolrDate(new DateTime(2015, 4, 24, 4, 30, 10, 234).Date, true);
            var actual = date.ToString();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
