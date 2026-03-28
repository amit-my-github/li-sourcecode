using LI.Core.Document;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Document
{
    /// <summary>
    /// Query string generator test class
    /// </summary>
    [TestClass]
    public class QueryStringGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private QueryStringGenerator _target;

        #endregion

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
            _target = new QueryStringGenerator();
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
        /// Scenario: Test "Generate" method with no data
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GenerateWithNoDataTest()
        {
            //Arrange
            var expected = string.Empty;

            //Act
            var actual = _target.Generate();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Generate" method
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GenerateTest()
        {
            //Arrange
            _target.OpenFrom = "basic search";
            _target.AlertId = 12453;
            const string expected = "?srcfrm=basic+search&alertId=12453";

            //Act
            var actual = _target.Generate();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Generate" method when Fallback and Highlight on
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GenerateWhenFallbackAndHighlightOnTest()
        {
            //Arrange
            _target.Highlight = true;
            _target.Fallback = true;
            const string expected = "?fb=1&hl=1";

            //Act
            var actual = _target.Generate();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Generate" method when Fallback and Highlight off
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GenerateWhenFallbackAndHighlightOffTest()
        {
            //Arrange
            _target.Highlight = false;
            _target.Fallback = false;
            const string expected = "?fb=0&hl=0";

            //Act
            var actual = _target.Generate();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Generate" method with Url
        /// Expectation: Actual should be same as expectation
        ///</summary>
        [TestMethod]
        public void GenerateWithUrlTest()
        {
            //Arrange
            _target.Url = "http://wetten.overheid.nl/BWBR0001886";
            _target.OpenFrom = "PHResults";
            const string expected = "?srcfrm=PHResults&url=http%3a%2f%2fwetten.overheid.nl%2fBWBR0001886";

            //Act
            var actual = _target.Generate();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
