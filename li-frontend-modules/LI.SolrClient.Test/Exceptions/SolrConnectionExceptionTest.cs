using LI.SolrClient.Exceptions;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace LI.SolrClient.Test.Exceptions
{
    /// <summary>
    /// Solr connection exception test class
    /// </summary>
    [TestClass]
    public class SolrConnectionExceptionTest : TestBase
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
        /// Scenario: Test for SolrConnectionException Constructor with exception
        /// Expectation: Actual result should match assert check
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void SolrConnectionExceptionConstructorWithExceptionTest()
        {
            //Arrange
            var innerException = new Exception("Test");

            //Act
            var target = new SolrConnectionException(innerException);

            //Assert
            Assert.IsNotNull(target);
            Assert.AreEqual("Test", target.Message);
        }

        /// <summary>
        /// Scenario: Test for SolrConnectionException Constructor with message
        /// Expectation: Actual result should match assert check
        ///</summary>
        [TestMethod]
        public void SolrConnectionExceptionConstructorWithMessageTest()
        {
            //Arrange
            const string message = "Test";

            //Act
            var target = new SolrConnectionException(message);

            //Assert
            Assert.IsNotNull(target);
            Assert.AreEqual("Test", target.Message);
        }

        /// <summary>
        /// Scenario: Test for SolrConnectionException Constructor with message and exception
        /// Expectation: Actual result should match assert check
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void SolrConnectionExceptionConstructorWithMessageAndExceptionTest()
        {
            //Arrange
            const string message = "Test";
            var innerException = new Exception("Test");

            //Act
            var target = new SolrConnectionException(message, innerException);

            //Assert
            Assert.IsNotNull(target);
            Assert.AreEqual("Test", target.Message);
        }

        /// <summary>
        /// Scenario: Test for SolrConnectionException Constructor with exception
        /// Expectation: Actual result should match assert check
        ///</summary>
        [TestMethod]
        public void SolrConnectionExceptionConstructorTest()
        {
            //Act
            var target = new SolrConnectionException();

            //Assert
            Assert.IsNotNull(target);
        }

        /// <summary>
        /// Scenario: Test for SolrConnectionException Constructor with Serialization
        /// Expectation: Actual result should match assert check
        ///</summary>
        [TestMethod]
        public void SolrConnectionExceptionSerializationConstructorTest()
        {
            //Arrange
            const string message = "Test";

            //Act
            var target = new SolrConnectionException(message);
            var exceptionToString = target.ToString();

            var bf = new BinaryFormatter();
            using (var ms = new MemoryStream())
            {
                // "Save" object state
                bf.Serialize(ms, target);

                // Re-use the same stream for de-serialization
                ms.Seek(0, 0);

                // Replace the original exception with de-serialized one
                target = (SolrConnectionException)bf.Deserialize(ms);
            }

            //Assert
            Assert.IsNotNull(target);
            Assert.AreEqual("Test", target.Message);
            Assert.AreEqual(exceptionToString, target.ToString());
        }

        #endregion
    }
}
