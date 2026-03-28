using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.BusinessLayer.Test.Search.Navigation
{
    /// <summary>
    /// Publication year group provider test class
    /// </summary>
    [TestClass]
    public class PublicationYearGroupProviderTest : TestBase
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
        /// Scenario: Test method for "GetByName".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetByNameTest()
        {
            //Arrange
            const string name = "PublicationYearGroup$2010-heden";
            
            //Act
            var actual = PublicationYearGroupProvider.GetByName(name);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("2010-heden", actual.Name);
        }

        /// <summary>
        /// Scenario: Test method for "GetByName" with invalid key.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetByNameWithInvalidKeyTest()
        {
            //Arrange
            const string name = "PublicationYearGroup$2010";

            //Act
            var actual = PublicationYearGroupProvider.GetByName(name);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetByName" with null.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetByNameWithNullTest()
        {
            //Act
            var actual = PublicationYearGroupProvider.GetByName(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetFacets".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetFacetsTest()
        {
            //Act
            var actual = PublicationYearGroupProvider.GetFacets();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(6, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for "IsPublicationYearGroup" when value exist.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void IsPublicationYearGroupWhenValueExistTest()
        {
            //Arrange
            const string fieldName = "PublicationYearGroup$2010-heden";
            const bool expected = true;

            //Act
            var actual = PublicationYearGroupProvider.IsPublicationYearGroup(fieldName);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsPublicationYearGroup".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void IsPublicationYearGroupTest()
        {
            //Arrange
            const string fieldName = "PublicationYearGroup";
            const bool expected = true;

            //Act
            var actual = PublicationYearGroupProvider.IsPublicationYearGroup(fieldName);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsPublicationYearGroup" with invalid field.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void IsPublicationYearGroupWithInvalidFieldTest()
        {
            //Arrange
            const string fieldName = "PublicationYear";
            const bool expected = false;

            //Act
            var actual = PublicationYearGroupProvider.IsPublicationYearGroup(fieldName);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
