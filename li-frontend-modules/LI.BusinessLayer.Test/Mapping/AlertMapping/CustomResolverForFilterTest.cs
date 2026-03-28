using AutoMapper;
using LI.BusinessLayer.Mapping.AlertMapping;
using LI.BusinessLayer.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Mapping.AlertMapping
{
    /// <summary>
    /// Custom resolver for filter test class
    /// </summary>
    [TestClass]
    public class CustomResolverForFilterTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private CustomResolverForFilter _target;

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
        /// Scenario: Test method for verifying filter queries values. 
        /// Expectation: Expected result should be same.
        ///</summary>
        [TestMethod]
        public void ResolveTest()
        {

            //Arrange
            _target = new CustomResolverForFilter("FilterQueries", "fq");
            var res = new ResolutionResult(ResolutionContext.New(AlertInfo));

            //Act
            var actual = _target.Resolve(res);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Value);
            var items = (List<string>) actual.Value;
            Assert.AreEqual(1,items.Count,"Count is not same");
            Assert.AreEqual("Jurisdiction_HF:1|010_Nederland|010_Rechtspraak", items[0], "filterqueries is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying invalid column. 
        /// Expectation: Expected result should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void ResolveInvalidColumnTest()
        {
            //Arrange
            var tempAlert = new DataTable { Locale = CultureInfo.InvariantCulture };
            tempAlert.Columns.Add("FilterQueries", typeof(string));
            tempAlert.Rows.Add("");
            _target = new CustomResolverForFilter("FilterQuerie", "fq");
            var res = new ResolutionResult(ResolutionContext.New(tempAlert.Rows[0]));

            //Act
            var actual = _target.Resolve(res);

            //Assert
            Assert.IsNull(actual.Value);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable data. 
        /// Expectation: Result result should be null.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void ResolveNullDataTest()
        {
            //Arrange
            var tempAlert = new DataTable { Locale = CultureInfo.InvariantCulture };
            tempAlert.Columns.Add("FilterQueries", typeof(string));
            tempAlert.Rows.Add("");
            _target = new CustomResolverForFilter("FilterQueries", "fq");
            var res = new ResolutionResult(ResolutionContext.New(tempAlert.Rows[0]));

            //Act
            var actual = _target.Resolve(res);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Value);
            var items = (List<string>)actual.Value;
            Assert.AreEqual(0, items.Count);
        }

        /// <summary>
        /// Scenario: Test method for null data. 
        /// Expectation: Result result should be null.
        ///</summary>
        [TestMethod]
        public void ResolveNullTest()
        {
            //Arrange
            _target = new CustomResolverForFilter("FilterQueries", "fq");

            //Act
            var actual = _target.Resolve(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to resolve nofq. 
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void ResolveWithNoFqTest()
        {

            //Arrange
            _target = new CustomResolverForFilter("FilterQueries", "nofq");
            var res = new ResolutionResult(ResolutionContext.New(GetAlertWithNoFq().Rows[0]));

            //Act
            var actual = _target.Resolve(res);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Value);
            var items = (List<string>)actual.Value;
            Assert.AreEqual(1, items.Count);
            Assert.AreEqual("Source:NJ", items[0]);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        private static DataRow AlertInfo
        {
            get
            {
                var drRow = GetAlert();
                return drRow.Rows[0];
            }
        }

        /// <summary>
        /// Gets the alert.
        /// </summary>
        /// <returns>
        /// Returns Data for alert
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataTable GetAlert()
        {
            var tempAlert = new DataTable {Locale = CultureInfo.InvariantCulture};
            tempAlert.Columns.Add("ID", typeof(int));
            tempAlert.Columns.Add("UserID", typeof(int));
            tempAlert.Columns.Add("SearchInfo", typeof(string));
            tempAlert.Columns.Add("FilterQueries", typeof(string));
            tempAlert.Rows.Add(1, 11810, "<all><searchtext><![CDATA[groene]]></searchtext><SortBy>score</SortBy></all>", "<filterqueries><query><fq><![CDATA[Jurisdiction_HF:1|010_Nederland|010_Rechtspraak]]></fq></query></filterqueries>");
            return tempAlert;
        }

        /// <summary>
        /// Gets the alert with no fq.
        /// </summary>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataTable GetAlertWithNoFq()
        {
            var tempAlert = new DataTable { Locale = CultureInfo.InvariantCulture };
            tempAlert.Columns.Add("ID", typeof(int));
            tempAlert.Columns.Add("UserID", typeof(int));
            tempAlert.Columns.Add("SearchInfo", typeof(string));
            tempAlert.Columns.Add("FilterQueries", typeof(string));
            tempAlert.Rows.Add(1, 11810, "<all><searchtext><![CDATA[groene]]></searchtext><SortBy>score</SortBy></all>", "<filterqueries><query><fq><![CDATA[Jurisdiction_HF:1|011_Lokaal|030_Officiële publicaties]]></fq></query><query><nofq><![CDATA[Source:NJ]]></nofq></query></filterqueries>");
            return tempAlert;
        }

        #endregion
    }
}