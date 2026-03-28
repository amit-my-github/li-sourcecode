using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query.FieldSerializers;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Query.FieldSerializers
{
    /// <summary>
    /// Default field serializer test class
    /// </summary>
    [TestClass]
    public class DefaultFieldSerializerTest : TestBase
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
        /// Scenario: Test for CanHandleType method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void CanHandleTypeTest()
        {
            //Arrange
            var fieldType = new[] { typeof(int), typeof(string), typeof(float), typeof(double), typeof(float), typeof(DateTime), typeof(SolrDate), typeof(DateTime?), typeof(SolrDate?), typeof(bool), typeof(bool?), typeof(int?), typeof(string[]) };
            const bool expected = true;

            //Act
            var target = new DefaultFieldSerializer();
            var actual = true;
            foreach (var type in fieldType)
            {
                var result = target.CanHandleType(type);
                if (!result)
                {
                    actual = false;
                }
            }
            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
