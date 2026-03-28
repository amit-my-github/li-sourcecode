using LI.BusinessLayer.Report.AuditTrail;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports.AuditTrail;
using LI.SolrClient.Query;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Report.AuditTrail
{
    /// <summary>
    /// Filter generator test class
    /// </summary>
    [TestClass]
    public class FilterGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IFilterGenerator _target;

        /// <summary>
        /// The search text analyzer
        /// </summary>
        private ISearchTextAnalyzer _searchTextAnalyzer;

        #endregion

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
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _searchTextAnalyzer = new SearchTextAnalyzer(SubSiteCode.LegalIntelligence)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _target = new FilterGenerator(SubSiteCode.LegalIntelligence, _searchTextAnalyzer)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method for generate a solr query with requested parameters.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GenerateTest()
        {
            //Arrange
            var request = new AuditTrailRequest
            {
                StartOffset = 0,
                SearchText = "Add",
                CompanyId = 1,
                EndDate = new DateTime(2015, 06, 10),
                PageSize = 20,
                Rows = 30,
                StartDate = new DateTime(2015, 05, 23)
            };

            //Act
            var actual = _target.Generate(request);

            //Assert
            Assert.AreEqual(4, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for null request.
        /// Expectation: Result should be not null. 
        ///</summary>
        [TestMethod]
        public void GenerateWithNullRequestTest()
        {
            //Act
            var actual = _target.Generate(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }


        /// <summary>
        /// Scenario: Test method for AddSearchTextQuery without search text.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void AddSearchTextQueryWithoutSearchTextTest()
        {
            //Arrange
            string searchText = null;

            //Act
            var po = new PrivateObject(_target);
            // ReSharper disable ExpressionIsAlwaysNull
            po.Invoke("AddSearchTextQuery", new object[] { searchText }, CultureInfo.InvariantCulture);
            // ReSharper restore ExpressionIsAlwaysNull

            //Assert
            var filters = po.GetFieldOrProperty("_filters") as List<ISolrQuery>;
            Assert.IsNotNull(filters);
            Assert.AreEqual(0, filters.Count);
        }

        

        /// <summary>
        /// Scenario: Test method for add searchtext query with valid searchtext.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void AddSearchTextQuerySimpleTest()
        {
            //Arrange
            const string searchText = "remove user";
            const string expectedQuery = "ChangesMade_Search:(\"remove\" AND \"user\")";

            //Act
            var po = new PrivateObject(_target);
            po.Invoke("AddSearchTextQuery", new object[] { searchText }, CultureInfo.InvariantCulture);

            //Assert
            var filters = po.GetFieldOrProperty("_filters") as List<ISolrQuery>;
            Assert.IsNotNull(filters);
            Assert.AreEqual(1, filters.Count);
            Assert.AreEqual(expectedQuery, QuerySerializer.Serialize(filters.First()));
        }

        /// <summary>
        /// Scenario: Test method for add searchtext query with valid searchtext.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void AddSearchTextQueryForNegativeTextTest()
        {
            //Arrange
            const string searchText = "remove -user \"add user\" -\"update user\"";
            const string expectedQuery = "(ChangesMade_Search:(\"remove\") AND NOT ChangesMade_Search:(\"user\") AND ChangesMade_Search:(\"add user\") AND NOT ChangesMade_Search:(\"update user\"))";

            //Act
            var po = new PrivateObject(_target);
            po.Invoke("AddSearchTextQuery", new object[] { searchText }, CultureInfo.InvariantCulture);

            //Assert
            var filters = po.GetFieldOrProperty("_filters") as List<ISolrQuery>;
            Assert.IsNotNull(filters);
            Assert.AreEqual(1, filters.Count);
            Assert.AreEqual(expectedQuery, QuerySerializer.Serialize(filters.First()));
        }

        #endregion
    }
}
