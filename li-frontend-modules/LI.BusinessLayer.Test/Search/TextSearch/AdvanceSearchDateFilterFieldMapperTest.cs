using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.BusinessLayer.Test.Search.TextSearch
{
    /// <summary>
    /// Advance search date filter field mapper test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AdvanceSearchDateFilterFieldMapperTest : TestBase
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
        /// Scenario: Test method for "GetMapping" with null.
        /// Expectation: Result should be empty string. 
        ///</summary>
        [TestMethod]
        public void GetMappingWithNullTest()
        {
            //Act
            var actual = AdvanceSearchDateFilterFieldMapper.GetMapping(null);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetMapping" with invalid field.
        /// Expectation: Result should be empty string. 
        ///</summary>
        [TestMethod]
        public void GetMappingWithInvalidFieldTest()
        {
            //Arrange
            const string value = "abc";

            //Act
            var actual = AdvanceSearchDateFilterFieldMapper.GetMapping(value);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetMapping".
        /// Expectation: Result should be DatePublication. 
        ///</summary>
        [TestMethod]
        public void GetMappingTest()
        {
            //Arrange
            const string value = AdvanceSearchDateFilter.PublicationDate;
            const string expected = SearchIndex.DatePublication;

            //Act
            var actual = AdvanceSearchDateFilterFieldMapper.GetMapping(value);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}