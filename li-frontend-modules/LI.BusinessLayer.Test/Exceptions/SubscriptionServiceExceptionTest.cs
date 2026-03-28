using LI.BusinessLayer.Exceptions;
using LI.BusinessLayer.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace LI.BusinessLayer.Test.Exceptions
{
    /// <summary>
    /// Subscription service exception test class
    /// </summary>
    [TestClass]
    public class SubscriptionServiceExceptionTest : TestBase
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

        #region Methods

        /// <summary>
        /// Scenario: Test SubscriptionServiceException constructor.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SubscriptionServiceExceptionConstructorTest()
        {
            //Act
            var target = new SubscriptionServiceException();

            //Assert
            Assert.IsNotNull(target);
        }

        /// <summary>
        /// Scenario: Test SubscriptionServiceException Constructor with message
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SubscriptionServiceExceptionWithMessageTest()
        {
            //Arrange
            const string message = "Test";

            //Act
            var target = new SubscriptionServiceException(message);

            //Assert
            Assert.IsNotNull(target);
            Assert.AreEqual("Test", target.Message);
        }

        /// <summary>
        /// Scenario: Test SubscriptionServiceException Constructor with message and exception
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void SubscriptionServiceExceptionWithMessageAndExceptionTest()
        {
            //Arrange
            const string message = "Test";
            var innerException = new Exception("Test");

            //Act
            var target = new SubscriptionServiceException(message, innerException);

            //Assert
            Assert.IsNotNull(target);
            Assert.AreEqual("Test", target.Message);
        }

        /// <summary>
        /// Scenario: Test SubscriptionServiceException Constructor with Serialization
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SubscriptionServiceExceptionSerializationConstructorTest()
        {
            //Arrange
            const string message = "Test";

            //Act
            var target = new SubscriptionServiceException(message);
            var exceptionToString = target.ToString();

            var bf = new BinaryFormatter();
            using (var ms = new MemoryStream())
            {
                // "Save" object state
                bf.Serialize(ms, target);

                // Re-use the same stream for de-serialization
                ms.Seek(0, 0);

                // Replace the original exception with de-serialized one
                target = (SubscriptionServiceException)bf.Deserialize(ms);
            }

            //Assert
            Assert.IsNotNull(target);
            Assert.AreEqual("Test", target.Message);
            Assert.AreEqual(exceptionToString, target.ToString());
        }

        #endregion
    }
}
