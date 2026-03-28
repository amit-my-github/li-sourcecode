using LI.Core.Extensions.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data;
using System.Globalization;

namespace LI.Core.Extensions.Test
{
    /// <summary>
    /// Data row extensions test class
    /// </summary>
    [TestClass]
    public class DataRowExtensionsTest : TestBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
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
        /// Scenario: Test ToTable method with null
        /// Expectation: Result should be null
        ///</summary>
        [TestMethod]
        public void ToTableNullTest()
        {
            //Arrange
            var value = GetNullValue();

            //Act
            var actual = value.ToTable();

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test ToTable method
        /// Expectation: Result should be data table
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void ToTableTest()
        {
            //Arrange
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("col1", typeof(string));
            var value = table.NewRow();
            value["col1"] = "data";
            table.Rows.Add(value);
            table.AcceptChanges();

            //Act
            var actual = table.Rows[0].ToTable();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Rows.Count);
            Assert.AreEqual(actual.Rows[0]["col1"], value["col1"]);
        }

        /// <summary>
        /// Gets the null value.
        /// </summary>
        /// <returns>
        /// Returns Data row
        /// </returns>
        private static DataRow GetNullValue()
        {
            return null;
        }

        #endregion
    }
}
