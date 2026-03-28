using LI.Core.IO;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using System.Text;

namespace LI.Core.Test.IO
{
    /// <summary>
    /// Compress file encoding test class
    /// </summary>
    [TestClass]
    public class CompressFileEncodingTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private CompressFileEncoding _target;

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
            _target = new CompressFileEncoding();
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
        /// Scenario: Test GetBytes with normal string
        /// Expectation: Actual and expected bytearray should be same
        /// </summary>
        [TestMethod]
        public void GetBytesWithStringTest()
        {
            //Arrange 
            const string input = "test";
            var expected = Encoding.UTF8.GetBytes(input);

            //Act
            var actual=_target.GetBytes(input);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(expected.SequenceEqual(actual));
        }


        /// <summary>
        /// Scenario: Test GetBytes with string containing backslash
        /// Expectation: Actual and expected bytearray should be same
        /// </summary>
        [TestMethod]
        public void GetBytesWithStringContainingBackslashTest()
        {
            //Arrange 
            const string input = "test\\";
            var expected = Encoding.UTF8.GetBytes("test/");

            //Act
            var actual = _target.GetBytes(input);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(expected.SequenceEqual(actual));
        }

        /// <summary>
        /// Scenario: Test GetBytes with normal string
        /// Expectation: Actual and expected bytearray should be same
        /// </summary>
        [TestMethod]
        public void GetBytesWithEmptyStringTest()
        {
            //Arrange 
            const string input = "";
            var expected = Encoding.UTF8.GetBytes(input);

            //Act
            var actual = _target.GetBytes(input);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(expected.SequenceEqual(actual));
        }

        #endregion

    }
}
