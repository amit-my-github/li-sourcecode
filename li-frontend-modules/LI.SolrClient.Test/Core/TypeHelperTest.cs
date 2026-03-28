using LI.SolrClient.Core;
using LI.SolrClient.Schema;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.SolrClient.Test.Core
{
    /// <summary>
    /// Type helper test class
    /// </summary>
    [TestClass]
    public class TypeHelperTest : TestBase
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
        /// Scenario: Test for nullable int type
        /// Expectation: Method should return int
        ///</summary>
        [TestMethod]
        public void GetUnderlyingNullableTypeTest()
        {
            //Arrange
            var expected = typeof (int);

            //Act
            var actual = TypeHelper.GetUnderlyingNullableType(typeof(int?));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for int type
        /// Expectation: Method should return int
        ///</summary>
        [TestMethod]
        public void GetUnderlyingNullableTypeNotNullableTest()
        {
            //Arrange
            var expected = typeof(int);

            //Act
            var actual = TypeHelper.GetUnderlyingNullableType(typeof(int));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test IsNullableType for int type
        /// Expectation: Method should return false
        ///</summary>
        [TestMethod]
        public void IsNullableTypeIntTest()
        {
            //Act
            var actual = TypeHelper.IsNullableType(typeof(int));

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test IsNullableType for int? type
        /// Expectation: Method should return true
        ///</summary>
        [TestMethod]
        public void IsNullableTypeNullableIntTest()
        {
            //Act
            var actual = TypeHelper.IsNullableType(typeof(int?));

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test IsNullSupportedByType for string type
        /// Expectation: Method should return true
        ///</summary>
        [TestMethod]
        public void IsNullSupportedByTypeStringTest()
        {
            //Act
            var actual = TypeHelper.IsNullSupportedByType(typeof(string));

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test IsNullSupportedByType for int type
        /// Expectation: Method should return false
        ///</summary>
        [TestMethod]
        public void IsNullSupportedByTypeIntTest()
        {
            //Act
            var actual = TypeHelper.IsNullSupportedByType(typeof(int));

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test IsNullSupportedByType for int? type
        /// Expectation: Method should return true
        ///</summary>
        [TestMethod]
        public void IsNullSupportedByTypeNullableIntTest()
        {
            //Act
            var actual = TypeHelper.IsNullSupportedByType(typeof(int?));

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test IsNullSupportedByType for SolrSchema type
        /// Expectation: Method should return true
        ///</summary>
        [TestMethod]
        public void IsNullSupportedByTypeSolrSchemaTypeTest()
        {
            //Act
            var actual = TypeHelper.IsNullSupportedByType(typeof(SolrSchema));

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test IsGenericAssignableFrom for same type
        /// Expectation: Method should return true
        ///</summary>
        [TestMethod]
        public void IsGenericAssignableFromTest()
        {
            //Act
            var actual = TypeHelper.IsGenericAssignableFrom(typeof(IList<>), typeof(IList<>));

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test IsGenericAssignableFrom with null
        /// Expectation: Method should return false
        ///</summary>
        [TestMethod]
        public void IsGenericAssignableFromWithNullTest()
        {
            //Act
            var actual = TypeHelper.IsGenericAssignableFrom(typeof(IList<>), null);

            //Assert
            Assert.AreEqual(false, actual);
        }

        #endregion
    }
}
