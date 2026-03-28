using LI.SolrClient.Exceptions;
using LI.SolrClient.Query.FieldSerializers;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.SolrClient.Test.Query.FieldSerializers
{
    /// <summary>
    /// Aggregate field serializer test class
    /// </summary>
    [TestClass]
    public class AggregateFieldSerializerTest : TestBase
    {
        #region Member variables

        IEnumerable<ISolrFieldSerializer> _serializers;

        #endregion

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
            _serializers = new ISolrFieldSerializer[]
                {
                    new NullableFieldSerializer(new BoolFieldSerializer())
                };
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
        /// Scenario: Test for Serialize method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void SerializeNullTest()
        {
            //Act
            var target = new AggregateFieldSerializer(_serializers);
            var actual = target.Serialize(null);

            //Assert
            Assert.AreEqual(0, actual.Count());
        }

        /// <summary>
        /// Scenario: Test for Serialize method with invalid type
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1804:RemoveUnusedLocals", MessageId = "actual"), TestMethod]
        [ExpectedException(typeof(SolrClientException))]
        public void SerializeInvalidTypeTest()
        {
            //Act
            var target = new AggregateFieldSerializer(_serializers);            
            _ = target.Serialize("test");            
        }

        #endregion
    }
}
