using LI.SolrClient.Schema;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Schema
{
    /// <summary>
    /// Solr schema test class
    /// </summary>
    [TestClass]
    public class SolrSchemaTest : TestBase
    {
        #region Member variables

        private SolrSchema _target;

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
            _target = new SolrSchema();
            _target.SolrFieldTypes.Add(new SolrFieldType("string", SolrBaseFieldType.StringField));
            _target.SolrFieldTypes.Add(new SolrFieldType("boolean", SolrBaseFieldType.BoolField));
            _target.SolrFields.Add(new SolrField("Source", new SolrFieldType("string", SolrBaseFieldType.StringField), true));
            _target.SolrFields.Add(new SolrField("Annotated", new SolrFieldType("boolean", SolrBaseFieldType.BoolField), false));
            _target.SolrDynamicFields.Add(new SolrField("*_HF", new SolrFieldType("string", SolrBaseFieldType.StringField), true));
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
        /// Scenario: Test for FindSolrFieldByName
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void FindSolrFieldByNameTest()
        {
            //Arrange
            const string name = "Source";

            //Act
            var actual = _target.FindSolrFieldByName(name);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(name, actual.Name);
        }

        /// <summary>
        /// Scenario: Test for FindSolrFieldByName with DynamicField
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void FindSolrFieldByNameDynamicFieldTest()
        {
            //Arrange
            const string name = "Source_HF";

            //Act
            var actual = _target.FindSolrFieldByName(name);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("*_HF", actual.Name);
        }

        /// <summary>
        /// Scenario: Test for FindSolrFieldByName with no match
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void FindSolrFieldByNameNoMatchTest()
        {
            //Arrange
            const string name = "ABC";

            //Act
            var actual = _target.FindSolrFieldByName(name);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test for FindSolrFieldTypeByName
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void FindSolrFieldTypeByNameTest()
        {
            //Arrange
            const string name = "string";

            //Act
            var actual = _target.FindSolrFieldTypeByName(name);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(name, actual.Name);
        }

        /// <summary>
        /// Scenario: Test for FindSolrFieldTypeByName with no match
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void FindSolrFieldTypeByNameNoMatchTest()
        {
            //Arrange
            const string name = "ABC";

            //Act
            var actual = _target.FindSolrFieldTypeByName(name);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion
    }
}
