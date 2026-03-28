using LI.Core.Extensions.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Extensions.Test
{
    /// <summary>
    /// Exception extensions test class
    /// </summary>
    [TestClass]
    public class ExceptionExtensionsTest : TestBase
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
        /// Scenario: Test "GetData" method when data exist
        /// Expectation: Method should return data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void GetDataTest()
        {
            //Arrange
            Exception exception = new IndexOutOfRangeException();
            object key = "Key1";
            object expected = "Value1";
            exception.Data.Add(key, expected);

            //Act
            var actual = exception.GetData(key);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetData" method when key not exist
        /// Expectation: Method should return null
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void GetDataWhenKeyNotExistTest()
        {
            //Arrange
            Exception exception = new IndexOutOfRangeException();
            object key = "Key1";
            
            //Act
            var actual = exception.GetData(key);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test "GetData" method when exception is null
        /// Expectation: Method should return null
        ///</summary>
        [TestMethod]
        public void GetDataOnNullExceptionTest()
        {
            //Arrange
            Exception exception = GetException();
            object key = "Key1";

            //Act
            var actual = exception.GetData(key);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test "GetStackTrace" method
        /// Expectation: Method should return stack trace
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void GetStackTraceTest()
        {
            //Arrange
            var exception = new Exception("test", new IndexOutOfRangeException());
            
            //Act
            var actual = exception.GetStackTrace();

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetStackTrace" method when exception is null
        /// Expectation: Method should return empty string
        ///</summary>
        [TestMethod]
        public void GetStackTraceOnNullExceptionTest()
        {
            //Arrange
            Exception exception = GetException();
            
            //Act
            var actual = exception.GetStackTrace();

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Gets the exception.
        /// </summary>
        /// <returns>
        /// Returns Exception
        /// </returns>
        private static Exception GetException()
        {
            return null;
        }

        #endregion
    }
}
