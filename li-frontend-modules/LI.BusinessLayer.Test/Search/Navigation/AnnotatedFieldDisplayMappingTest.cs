using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.BusinessLayer.Test.Search.Navigation
{
    /// <summary>
    /// Annotated field display mapping test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AnnotatedFieldDisplayMappingTest : TestBase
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
        /// Scenario: Test method "GetMapping" with true.
        /// Expectation: Result should be "Geannoteerd". 
        ///</summary>
        [TestMethod]
        public void GetMappingWithTrueTest()
        {
            //Arrange
            const string value = "true";
            const string expected = "Annotated";

            //Act
            var actual = AnnotatedFieldDisplayMapping.GetMapping(value, CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method "GetMapping" with false.
        /// Expectation: Result should be "Niet geannoteerd". 
        ///</summary>
        [TestMethod]
        public void GetMappingWithFalseTest()
        {
            //Arrange
            const string value = "false";
            const string expected = "Not annotated";

            //Act
            var actual = AnnotatedFieldDisplayMapping.GetMapping(value, CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method "GetMapping" with unknown value.
        /// Expectation: Result should be "1". 
        ///</summary>
        [TestMethod]
        public void GetMappingWithUnknownValueTest()
        {
            //Arrange
            const string value = "1";
            const string expected = "1";

            //Act
            var actual = AnnotatedFieldDisplayMapping.GetMapping(value, CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method "GetMapping" with empty value.
        /// Expectation: Result should be empty value. 
        ///</summary>
        [TestMethod]
        public void GetMappingWithEmptyValueTest()
        {
            //Arrange
            const string value = "";
            const string expected = "";

            //Act
            var actual = AnnotatedFieldDisplayMapping.GetMapping(value, CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}