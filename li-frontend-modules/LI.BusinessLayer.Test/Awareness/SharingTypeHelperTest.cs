using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Sharing type helper test class
    /// </summary>
    [TestClass]
    public class SharingTypeHelperTest : TestBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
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
        /// Scenario: Test method to get sharing type name
        /// Expectation: Result should not be null and return sharing type name
        /// </summary>
        [TestMethod]
        public void GetSharingTypeNamePrivateTest()
        {
            //Arrange
            const int typeId = 2501;

            //Act
            var actual = SharingTypeHelper.GetSharingTypeName(typeId, CultureCode.EnglishUnitedStates);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Private", actual);
        }

        /// <summary>
        /// Scenario: Test method to get sharing type name
        /// Expectation: Result should not be null and return sharing type name
        /// </summary>
        [TestMethod]
        public void GetSharingTypeNameCompanyTest()
        {
            //Arrange
            const int typeId = 2504;

            //Act
            var actual = SharingTypeHelper.GetSharingTypeName(typeId, CultureCode.EnglishUnitedStates);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Company", actual);
        }

        /// <summary>
        /// Scenario: Test method to get sharing type name
        /// Expectation: Result should not be null and return sharing type name
        /// </summary>
        [TestMethod]
        public void GetSharingTypeNameGroupTest()
        {
            //Arrange
            const int typeId = 2502;

            //Act
            var actual = SharingTypeHelper.GetSharingTypeName(typeId, CultureCode.EnglishUnitedStates);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Group", actual);
        }

        /// <summary>
        /// Scenario: Test method to get sharing type name
        /// Expectation: Result should not be null and return sharing type name
        /// </summary>
        [TestMethod]
        public void GetSharingTypeNamePublicTest()
        {
            //Arrange
            const int typeId = -1;

            //Act
            var actual = SharingTypeHelper.GetSharingTypeName(typeId, CultureCode.EnglishUnitedStates);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Public", actual);
        }

        /// <summary>
        /// Scenario: Test method to get sharing type for private
        /// Expectation: Result should not be null and return sharing type name
        /// </summary>
        [TestMethod]
        public void GetSharingTypePrivateTest()
        {
            //Arrange
            const int typeId = 2501;

            //Act
            var actual = SharingTypeHelper.GetSharingType(typeId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SharingTypeName.Private, actual);
        }

        /// <summary>
        /// Scenario: Test method to get sharing type for company
        /// Expectation: Result should not be null and return sharing type name
        /// </summary>
        [TestMethod]
        public void GetSharingTypeCompanyTest()
        {
            //Arrange
            const int typeId = 2504;

            //Act
            var actual = SharingTypeHelper.GetSharingType(typeId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SharingTypeName.Company, actual);
        }

        /// <summary>
        /// Scenario: Test method to get sharing type for private
        /// Expectation: Result should not be null and return sharing type name
        /// </summary>
        [TestMethod]
        public void GetSharingTypeGroupTest()
        {
            //Arrange
            const int typeId = 2502;

            //Act
            var actual = SharingTypeHelper.GetSharingType(typeId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SharingTypeName.Group, actual);
        }

        /// <summary>
        /// Scenario: Test method to get sharing type for Public
        /// Expectation: Result should not be null and return sharing type name
        /// </summary>
        [TestMethod]
        public void GetSharingTypePublicTest()
        {
            //Arrange
            const int typeId = -1;

            //Act
            var actual = SharingTypeHelper.GetSharingType(typeId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SharingTypeName.Public, actual);
        }

        #endregion
    }
}
