using LI.SolrClient.Exceptions;
using LI.SolrClient.Query.QuerySerializers;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Query.QuerySerializers
{
    /// <summary>
    /// Aggregate query serializer test class
    /// </summary>
    [TestClass]
    public class AggregateQuerySerializerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The serializers
        /// </summary>
        ISolrQuerySerializer[] _serializers;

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
            _serializers = new ISolrQuerySerializer[]
                {
                    new FieldQuerySerializer()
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
            var target = new AggregateQuerySerializer(_serializers);
            var actual = target.Serialize(null);

            //Assert
            Assert.AreEqual(string.Empty, actual);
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
            var target = new AggregateQuerySerializer(_serializers);
            _ = target.Serialize("test");

        }

        #endregion
    }
}
