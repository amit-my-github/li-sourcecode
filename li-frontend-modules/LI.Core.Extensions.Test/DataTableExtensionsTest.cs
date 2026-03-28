using LI.Core.Extensions.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data;
using System.Globalization;

namespace LI.Core.Extensions.Test
{
    /// <summary>
    /// Data table extensions test class
    /// </summary>
    [TestClass]
    public class DataTableExtensionsTest : TestBase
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
        /// Scenario: Test HasRow method with null table
        /// Expectation: Result should be false
        ///</summary>
        [TestMethod]
        public void HasRowWhenTableIsNullTest()
        {
            //Arrange
            var table = GetNullDataTable();
            const bool expected = false;

            //Act
            var actual = table.HasRow();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test HasRow method with Empty table
        /// Expectation: Result should be false
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void HasRowWhenTableIsEmptyTest()
        {
            //Arrange
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            const bool expected = false;

            //Act
            var actual = table.HasRow();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test HasRow method
        /// Expectation: Result should be true
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void HasRowTest()
        {
            //Arrange
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Name", typeof(string));
            var dr = table.NewRow();
            dr["ID"] = 1;
            dr["Name"] = "User1";
            table.Rows.Add(dr);
            table.AcceptChanges();
            const bool expected = true;

            //Act
            var actual = table.HasRow();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Gets the null data table.
        /// </summary>
        /// <returns>
        /// Returns Data table
        /// </returns>
        private static DataTable GetNullDataTable()
        {
            return null;
        }

        #endregion
    }
}
