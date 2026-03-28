using LI.Core.Test.TestConfiguration;
using LI.Core.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Text
{
    /// <summary>
    /// Encoding helper test class
    /// </summary>
    [TestClass]
    public class EncodingHelperTest : TestBase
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
        /// Scenario: Test GetEncoding method
        /// Expectation: Result should not be null and return encoding.
        /// </summary>
        [TestMethod]
        public void GetEncodingForValidEncodingTest()
        {
            //Arrange 
            const string expected = "Unicode (UTF-8)";

            //Act
            var actual = EncodingHelper.GetEncoding("utf-8", System.Text.Encoding.UTF8);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual.EncodingName, "Name is not equal");
        }

        /// <summary>
        /// Scenario: Test GetEncoding method
        /// Expectation: Result should not be null and return encoding.
        /// </summary>
        [TestMethod]
        public void GetEncodingForInvalidEncodingTest()
        {
            //Arrange 
            const string expected = "Unicode (UTF-8)";

            //Act
            var actual = EncodingHelper.GetEncoding("UTF8", System.Text.Encoding.UTF8);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual.EncodingName, "Name is not equal");
        }

        /// <summary>
        /// Scenario: Test GetEncodingCharSetWebName method
        /// Expectation: Result should not be null and returns webname.
        /// </summary>
        [TestMethod]
        public void GetEncodingCharSetWebNameTest()
        {
            //Arrange 
            const string charSet = "ISO-8859-1";
            const string expected = "iso-8859-1";

            //Act
            var actual = EncodingHelper.GetEncodingCharSetWebName(charSet);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetEncodingCharSetWebName method for null value
        /// Expectation: Result should not be null and returns utf-8 as a result for null value.
        /// </summary>
        [TestMethod]
        public void GetEncodingCharSetWebNameNullTest()
        {
            //Arrange 
            const string charSet = null;
            const string expected = "utf-8";

            //Act
            var actual = EncodingHelper.GetEncodingCharSetWebName(charSet);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetEncodingCharSetWebName method for empty value
        /// Expectation: Result should not be null and returns utf-8 as a result for empty value.
        /// </summary>
        [TestMethod]
        public void GetEncodingCharSetWebNameBlankValueTest()
        {
            //Arrange 
            var charSet = string.Empty;
            const string expected = "utf-8";

            //Act
            var actual = EncodingHelper.GetEncodingCharSetWebName(charSet);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetEncodingCharSetWebName method for invalid value
        /// Expectation: Result should not be null and returns utf-8 as a result for invalid value.
        /// </summary>
        [TestMethod]
        public void GetEncodingCharSetWebNameInvalidValueTest()
        {
            //Arrange 
            const string charSet = "abc";
            const string expected = "utf-8";

            //Act
            var actual = EncodingHelper.GetEncodingCharSetWebName(charSet);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion

    }
}
