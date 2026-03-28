using LI.SolrClient.Core;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.SolrClient.Test.Query
{
    /// <summary>
    /// Solr multiple value field query test class
    /// </summary>
    [TestClass]
    public class SolrMultipleValueFieldQueryTest : TestBase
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
        /// Scenario: Test for SolrMultipleValueFieldQuery Constructor with null value
        /// Expectation: Serialize query must be null
        ///</summary>
        [TestMethod]
        public void SolrMultipleValueFieldQueryConstructorNullValueTest()
        {
            //Arrange
            const string fieldName = "Source";
            IEnumerable<string> values = null;
            
            //Act
// ReSharper disable ExpressionIsAlwaysNull
            var query = new SolrMultipleValueFieldQuery(fieldName, values);
// ReSharper restore ExpressionIsAlwaysNull
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test for SolrMultipleValueFieldQuery Constructor with string array
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrMultipleValueFieldQueryConstructorWithStringValueTest()
        {
            //Arrange
            const string fieldName = "Source";
            IEnumerable<string> values = new[] { "Rechtspraak.nl", "De bevrijdende verjaring \"R&P\"", "Asser (ad) Algemeen deel**", "Tweede Kamer - Wetgevingsoverleg", "Bijblad Industriële Eigendom", "Boek7-10.nl", "Officiële publicaties", "’k Moet eerlijk zeggen", "Asser (bzo) 5-IV (Archief 2004) Verbruikleen, altijddurende rente, bruikleen, ea" };
            const string expectedQuery = "Source:(\"Rechtspraak.nl\" OR \"De bevrijdende verjaring \\\"R&P\\\"\" OR \"Asser \\(ad\\) Algemeen deel\\*\\*\" OR \"Tweede Kamer \\- Wetgevingsoverleg\" OR \"Bijblad Industriële Eigendom\" OR \"Boek7\\-10.nl\" OR \"Officiële publicaties\" OR \"’k Moet eerlijk zeggen\" OR \"Asser \\(bzo\\) 5\\-IV \\(Archief 2004\\) Verbruikleen, altijddurende rente, bruikleen, ea\")";

            //Act
            var query = new SolrMultipleValueFieldQuery(fieldName, values);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrMultipleValueFieldQuery Constructor with object array
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrMultipleValueFieldQueryConstructorWithObjectArrayTest()
        {
            //Arrange
            const string fieldName = "AccessCode";
            IEnumerable<FieldValue> values = new[] { new FieldValue("_FREE_"), new FieldValue("BP_Wettekst_*", false) { EscapeType = SpecialCharacterEscapeType.BooleanQuery }, new FieldValue("KLU_H&I_*", false) { EscapeType = SpecialCharacterEscapeType.BooleanQuery }, new FieldValue("KLU_T&C_RV_NW") };
            const string expectedQuery = "AccessCode:(\"_FREE_\" OR BP_Wettekst_* OR KLU_H&I_* OR \"KLU_T&C_RV_NW\")";

            //Act
            var query = new SolrMultipleValueFieldQuery(fieldName, values);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrMultipleValueFieldQuery Constructor with AND operator
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrMultipleValueFieldQueryConstructorWithAndOperatorTest()
        {
            //Arrange
            const string fieldName = "Source";
            IEnumerable<string> values = new[] { "EB Tijds. v. Scheidingsrecht", "Harry Honée-bundel", "Hoe beschaafd is Nederland?" };
            const string expectedQuery = "Source:(\"EB Tijds. v. Scheidingsrecht\" AND \"Harry Honée\\-bundel\" AND \"Hoe beschaafd is Nederland\\?\")";

            //Act
            var query = new SolrMultipleValueFieldQuery(fieldName, values) {Operator = QueryOperator.And};
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrMultipleValueFieldQuery Constructor with string param
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrMultipleValueFieldQueryConstructorWithStringParameterTest()
        {
            //Arrange
            const string fieldName = "Source";
            const string expectedQuery = "Source:(\"Rechtspraak.nl\" OR \"Asser \\(ad\\) Algemeen deel\\*\\*\")";

            //Act
            var query = new SolrMultipleValueFieldQuery(fieldName, "Rechtspraak.nl", "Asser (ad) Algemeen deel**");
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrMultipleValueFieldQuery Constructor with object param
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrMultipleValueFieldQueryConstructorWithObjectParameterTest()
        {
            //Arrange
            const string fieldName = "AccessCode";
            const string expectedQuery = "AccessCode:(\"_FREE_\" OR BP_Wettekst_*)";

            //Act
            var query = new SolrMultipleValueFieldQuery(fieldName, new FieldValue("_FREE_"), new FieldValue("BP_Wettekst_*", false) { EscapeType = SpecialCharacterEscapeType.BooleanQuery });
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrMultipleValueFieldQuery Constructor with object param and boost
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrMultipleValueFieldQueryConstructorWithObjectParameterAndBoostTest()
        {
            //Arrange
            const string fieldName = "ID";
            const string expectedQuery = "ID:(\"145698\"^100 OR \"85372347\"^99 OR 78457474^98)";

            //Act
            var query = new SolrMultipleValueFieldQuery(fieldName, new FieldValue("145698") { Factor = 100 }, new FieldValue("85372347") { Factor = 99 }, new FieldValue("78457474", false) { Factor = 98 });
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        #endregion
    }
}
