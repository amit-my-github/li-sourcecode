using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.SolrClient.Test.Extensions
{
    /// <summary>
    /// Solr document test class
    /// </summary>
    [TestClass]
    public class SolrDocumentExtensionsTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private SolrDocument _target;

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
            _target = new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField("ID", "35353535"),
                    new DocumentField("PublicationYear", 2010, typeof (int)),
                    new DocumentField("Source", new[] {"Recht.nl", "AB"}),
                    new DocumentField("timestamp", new DateTime(2015, 5, 6, 13, 23, 12, 345, DateTimeKind.Unspecified), typeof (DateTime)),
                    new DocumentField("PublicationYears", new[] {2010, 2011}, typeof (int[]))
                }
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
        /// Scenario: Test for GetValue extension method with null name
        /// Expectation: Method must throw exception
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void GetValueNullFieldNameTest()
        {
            //Act            
            _ = _target.GetValue<string>(null);
        }

        /// <summary>
        /// Scenario: Test for GetValue extension method with invalid type
        /// Expectation: Method must throw exception
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidCastException))]
        public void GetValueInvalidTypeTest()
        {
            //Act            
            _ = _target.GetValue<int>("PublicationYear");            
        }

        /// <summary>
        /// Scenario: Test for GetValue extension method with invalid cast
        /// Expectation: Method must throw exception
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidCastException))]
        public void GetValueInvalidCastTest()
        {
            //Act            
            _ = _target.GetValue<string>("Source");
        }

        /// <summary>
        /// Scenario: Test for GetValue extension method with string array
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void GetValueTest()
        {
            //Arrange
            const int expectedCount = 2;

            //Act
            var actual = _target.GetValue<string[]>("Source");

            //Assert
            Assert.AreEqual(expectedCount, actual.Length);
        }

        /// <summary>
        /// Scenario: Test for GetValue extension method with DateTime
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void GetValueWithDateTimeTest()
        {
            //Arrange
            var expected = new DateTime(2015, 5, 6, 13, 23, 12, 345, DateTimeKind.Unspecified);

            //Act
            var actual = _target.GetValue<DateTime?>("timestamp");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected.ToString(CultureInfo.InvariantCulture), actual.Value.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Scenario: Test for GetValue extension method with non exist field
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void GetValueWithNonExistFieldTest()
        {
            //Act
            var actual = _target.GetValue<DateTime?>("abc");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test for HasField extension method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void HasFieldTest()
        {
            //Act
            var actual = _target.HasField("timestamp");

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test for HasField extension method with non exist field
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void HasFieldFailTest()
        {
            //Act
            var actual = _target.HasField("abc");

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test for Find extension method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void FindTest()
        {
            //Act
            var actual = _target.Find("Source");

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test Find extension method with value
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void FindWithValueTest()
        {
            //Act
            var actual = _target.Find("Source", "AB");

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test for Find extension method to find string type value
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void FindStringValueTest()
        {
            //Arrange
            var documents = Documents();


            //Act
            var actual = documents.Find("ID", "32547584");

            //Assert
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test for Find extension method to find integer type value
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void FindIntegerValueTest()
        {
            //Arrange
            var documents = Documents();
            
            //Act
            var actual = documents.Find("PublicationYear", 2010);

            //Assert
            Assert.AreEqual(2, actual.Count);
        }

        /// <summary>
        /// Scenario: Test for Find extension method to find integer array type value
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void FindIntegerArrayValueTest()
        {
            //Arrange
            var documents = Documents();
            
            //Act
            var actual = documents.Find("PublicationYears", 2011);

            //Assert
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test for Find extension method to find value from array
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void FindValueFromArrayTest()
        {
            //Arrange
            var documents = Documents();

            //Act
            var actual = documents.Find("Source", "Recht.nl");

            //Assert
            Assert.AreEqual(2, actual.Count);
        }

        /// <summary>
        /// Scenario: Test for Find extension method to find DateTime type value
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void FindDateTimeValueTest()
        {
            //Arrange
            var documents = Documents();


            //Act
            var actual = documents.Find("timestamp", new DateTime(2015, 5, 6, 13, 23, 12, 345, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(2, actual.Count);
        }

        /// <summary>
        /// Scenario: Test for Find extension method to find DateTime type value
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void FindNoMatchTest()
        {
            //Arrange
            var documents = Documents();


            //Act
            var actual = documents.Find("timestamp", "test");

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test for ConvertToDictionary method
        /// Expectation: Result should be same as expected
        ///</summary>
        [TestMethod]
        public void ConvertToDictionaryTest()
        {
            //Arrange
            var documents = Documents();


            //Act
            var actual = documents.ConvertToDictionary<string>("ID");

            //Assert
            Assert.AreEqual(3, actual.Count);
            Assert.IsTrue(actual.ContainsKey("35353535"));
            Assert.IsTrue(actual.ContainsKey("32547584"));
            Assert.IsTrue(actual.ContainsKey("979856352"));
        }

        /// <summary>
        /// Scenario: Test for ConvertToDictionaryNullable method
        /// Expectation: Result should be same as expected
        ///</summary>
        [TestMethod]
        public void ConvertToDictionaryNullableSameValueTest()
        {
            //Arrange
            var documents = Documents();


            //Act
            var actual = documents.ConvertToDictionaryNullable<int>("PublicationYear");

            //Assert
            Assert.AreEqual(1, actual.Count);
            Assert.IsTrue(actual.ContainsKey(2010));
            Assert.AreEqual(2, actual[2010].Count);
        }

        /// <summary>
        /// Scenario: Test for ConvertToDictionary method
        /// Expectation: Result should be same as expected
        ///</summary>
        [TestMethod]
        public void ConvertToDictionarySameValueTest()
        {
            //Arrange
            var documents = Documents();


            //Act
            var actual = documents.ConvertToDictionary<string>("Publisher");

            //Assert
            Assert.AreEqual(1, actual.Count);
            Assert.IsTrue(actual.ContainsKey("Diversen"));
            Assert.AreEqual(2, actual["Diversen"].Count);
        }

        /// <summary>
        /// Scenario: Test for ConvertToDictionaryMultivalued method
        /// Expectation: Result should be same as expected
        ///</summary>
        [TestMethod]
        public void ConvertToDictionaryMultivaluedTest()
        {
            //Arrange
            var documents = Documents();


            //Act
            var actual = documents.ConvertToDictionaryMultivalued<string>("Source");

            //Assert
            Assert.AreEqual(3, actual.Count);
            Assert.IsTrue(actual.ContainsKey("Recht.nl"));
            Assert.IsTrue(actual.ContainsKey("AB"));
            Assert.IsTrue(actual.ContainsKey("NJ"));
            Assert.AreEqual(2, actual["NJ"].Count);
        }

        /// <summary>
        /// Get documents.
        /// </summary>
        /// <returns>Returns documents</returns>
        private static IList<SolrDocument> Documents()
        {
            return new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField("ID", "35353535"),
                        new DocumentField("PublicationYear", 2010, typeof (int?)),
                        new DocumentField("Source", new[] {"Recht.nl", "AB"}),
                        new DocumentField("timestamp", new DateTime(2015, 5, 6, 13, 23, 12, 345, DateTimeKind.Unspecified), typeof (DateTime?)),
                        new DocumentField("Publisher", "Diversen")
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField("ID", "32547584"),
                        new DocumentField("Source", new[] {"Recht.nl", "NJ"}),
                        new DocumentField("timestamp", new DateTime(2014, 5, 6, 13, 23, 12, 345, DateTimeKind.Unspecified), typeof (DateTime?)),
                        new DocumentField("PublicationYears", new[] {2010, 2011}, typeof (int[]))
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField("ID", "979856352"),
                        new DocumentField("PublicationYear", 2010, typeof (int)),
                        new DocumentField("Source", new[] {"NJ", "AB"}),
                        new DocumentField("timestamp", new DateTime(2015, 5, 6, 13, 23, 12, 345, DateTimeKind.Unspecified), typeof (DateTime?)),
                        new DocumentField("Publisher", "Diversen")
                    }
                }
            };
        }

        #endregion
    }
}
