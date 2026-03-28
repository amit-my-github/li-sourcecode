using LI.SolrClient.Schema;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Schema
{
    /// <summary>
    /// Solr field type mapping test class
    /// </summary>
    [TestClass]
    public class SolrFieldTypeMappingTest : TestBase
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
        /// Scenario: Test for GetNativeType for solr.BoolField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeBoolFieldTest()
        {
            //Arrange
            var expected = typeof(bool?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.BoolField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for GetNativeType for solr.SortableIntField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeSortableIntFieldTest()
        {
            //Arrange
            var expected = typeof(int?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.SortableIntField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for GetNativeType for solr.IntField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeIntFieldTest()
        {
            //Arrange
            var expected = typeof(int?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.IntField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for GetNativeType for solr.TrieIntField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Trie")]
        [TestMethod]
        public void GetNativeTypeTrieIntFieldTest()
        {
            //Arrange
            var expected = typeof(int?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.TrieIntField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for GetNativeType for multivalued solr.TrieIntField 
        /// Expectation: Result type should match with expected type
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Trie")]
        [TestMethod]
        public void GetNativeTypeMultivaluedTrieIntFieldTest()
        {
            //Arrange
            var expected = typeof(int[]);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.TrieIntField, true);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for GetNativeType for solr.SortableLongField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeSortableLongFieldTest()
        {
            //Arrange
            var expected = typeof(long?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.SortableLongField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for GetNativeType for solr.LongField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeLongFieldTest()
        {
            //Arrange
            var expected = typeof(long?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.LongField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for GetNativeType for solr.TrieLongField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Trie")]
        [TestMethod]
        public void GetNativeTypeTrieLongFieldTest()
        {
            //Arrange
            var expected = typeof(long?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.TrieLongField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for GetNativeType for solr.SortableFloatField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeSortableFloatFieldTest()
        {
            //Arrange
            var expected = typeof(float?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.SortableFloatField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for GetNativeType for solr.FloatField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeFloatFieldTest()
        {
            //Arrange
            var expected = typeof(float?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.FloatField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for GetNativeType for solr.TrieFloatField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Trie")]
        [TestMethod]
        public void GetNativeTypeTrieFloatFieldTest()
        {
            //Arrange
            var expected = typeof(float?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.TrieFloatField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for GetNativeType for solr.SortableDoubleField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeSortableDoubleFieldTest()
        {
            //Arrange
            var expected = typeof(double?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.SortableDoubleField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for GetNativeType for solr.DoubleField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeDoubleFieldTest()
        {
            //Arrange
            var expected = typeof(double?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.DoubleField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for GetNativeType for solr.TrieDoubleField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Trie")]
        [TestMethod]
        public void GetNativeTypeTrieDoubleFieldTest()
        {
            //Arrange
            var expected = typeof(double?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.TrieDoubleField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for GetNativeType for solr.DateField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeDateFieldTest()
        {
            //Arrange
            var expected = typeof(DateTime?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.DateField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for GetNativeType for solr.TrieDateField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Trie")]
        [TestMethod]
        public void GetNativeTypeTrieDateFieldTest()
        {
            //Arrange
            var expected = typeof(DateTime?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.TrieDateField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for GetNativeType for solr.StrField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Str")]
        [TestMethod]
        public void GetNativeTypeStrFieldTest()
        {
            //Arrange
            var expected = typeof(string[]);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.StringField, true);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetNativeType for solr.IntPointField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeIntPointFieldTest()
        {
            //Arrange
            var expected = typeof(int?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.IntPointField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetNativeType for solr.IntPointField (Multivalued)
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeIntPointFieldMultivaluedTest()
        {
            //Arrange
            var expected = typeof(int[]);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.IntPointField, true);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetNativeType for solr.DoublePointField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeDoublePointFieldTest()
        {
            //Arrange
            var expected = typeof(double?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.DoublePointField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetNativeType for solr.DoublePointField (Multivalued)
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeDoublePointFieldMultivaluedTest()
        {
            //Arrange
            var expected = typeof(double[]);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.DoublePointField, true);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetNativeType for solr.FloatPointField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeFloatPointFieldTest()
        {
            //Arrange
            var expected = typeof(float?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.FloatPointField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetNativeType for solr.FloatPointField (Multivalued)
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeFloatPointFieldMultivaluedTest()
        {
            //Arrange
            var expected = typeof(float[]);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.FloatPointField, true);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetNativeType for solr.LongPointField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeLongPointFieldTest()
        {
            //Arrange
            var expected = typeof(long?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.LongPointField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetNativeType for solr.LongPointField (Multivalued)
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeLongPointFieldMultivaluedTest()
        {
            //Arrange
            var expected = typeof(long[]);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.LongPointField, true);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetNativeType for solr.DatePointField
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeDatePointFieldTest()
        {
            //Arrange
            var expected = typeof(DateTime?);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.DatePointField, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetNativeType for solr.DatePointField (Multivalued)
        /// Expectation: Result type should match with expected type
        ///</summary>
        [TestMethod]
        public void GetNativeTypeDatePointFieldMultivaluedTest()
        {
            //Arrange
            var expected = typeof(DateTime[]);

            //Act
            var actual = SolrFieldTypeMapping.GetNativeType(SolrBaseFieldType.DatePointField, true);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
