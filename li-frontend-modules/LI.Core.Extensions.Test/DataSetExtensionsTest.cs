using LI.Core.Extensions.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data;
using System.Globalization;

namespace LI.Core.Extensions.Test
{
    /// <summary>
    /// Data set extensions test class
    /// </summary>
    [TestClass]
    public class DataSetExtensionsTest : TestBase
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
        /// Scenario: Test HasData method with null data set
        /// Expectation: Result should be false
        ///</summary>
        [TestMethod]
        public void HasDataWhenDataSetIsNullTest()
        {
            //Arrange
            var data = GetNullDataSet();
            const bool expected = false;

            //Act
            var actual = data.HasData();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test HasData method with null data set and by name
        /// Expectation: Result should be false
        ///</summary>
        [TestMethod]
        public void HasDataByNameWhenDataSetIsNullTest()
        {
            //Arrange
            var data = GetNullDataSet();
            const bool expected = false;

            //Act
            var actual = data.HasData("table1");

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test HasData method with null data set
        /// Expectation: Result should be false
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void HasDataWithInvalidIndexTest()
        {
            //Arrange
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            const bool expected = false;

            //Act
            var actual = data.HasData(0);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test HasData method
        /// Expectation: Result should be true
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void HasDataTest()
        {
            //Arrange
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Name", typeof(string));
            var dr = table.NewRow();
            dr["ID"] = 1;
            dr["Name"] = "User1";
            table.Rows.Add(dr);
            data.Tables.Add(table);
            const bool expected = true;

            //Act
            var actual = data.HasData();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test HasData method by name
        /// Expectation: Result should be true
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void HasDataByNameTest()
        {
            //Arrange
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            const string tableName = "table1";
            var table = new DataTable(tableName) { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Name", typeof(string));
            var dr = table.NewRow();
            dr["ID"] = 1;
            dr["Name"] = "User1";
            table.Rows.Add(dr);
            data.Tables.Add(table);
            const bool expected = true;

            //Act
            var actual = data.HasData(tableName);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Gets the null data set.
        /// </summary>
        /// <returns>
        /// Returns Data set
        /// </returns>
        private static DataSet GetNullDataSet()
        {
            return null;
        }

        #endregion
    }
}
