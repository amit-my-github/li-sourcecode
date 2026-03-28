using LI.Core.Extensions.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Text;

namespace LI.Core.Extensions.Test
{
    /// <summary>
    /// Stream extensions test class
    /// </summary>
    [TestClass]
    public class StreamExtensionsTest : TestBase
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
        /// Scenario: Test ToByteArray method
        /// Expectation: Result should be byte arrary
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Extensions.Test.StreamExtensionsTest.GetStream(System.String)")]
        [TestMethod]
        public void ToByteArrayTest()
        {
            //Arrange
            var input = GetStream("test text");

            //Act
            var actual = input.ToByteArray();

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test ToByteArray method
        /// Expectation: Result should be null
        ///</summary>
        [TestMethod]
        public void ToByteArrayNullTest()
        {
            //Arrange
            var input = GetNullStream();

            //Act
            var actual = input.ToByteArray();

            //Assert
            Assert.AreEqual(0, actual.Length);
        }

        private static Stream GetStream(string text)
        {
            var byteArray = Encoding.UTF8.GetBytes(text);
            return new MemoryStream(byteArray);
        }

        /// <summary>
        /// Gets the null stream.
        /// </summary>
        /// <returns>
        /// Returns Stream
        /// </returns>
        private static Stream GetNullStream()
        {
            return null;
        }

        #endregion
    }
}
