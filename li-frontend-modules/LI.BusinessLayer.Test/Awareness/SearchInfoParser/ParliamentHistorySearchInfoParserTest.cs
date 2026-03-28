using LI.BusinessLayer.Awareness.Data;
using LI.BusinessLayer.Awareness.SearchInfoParser;
using LI.BusinessLayer.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using LI.Core.Common.Constants;
using AlertSearchInformation = LI.Model.BusinessModel.Awareness.AlertSearchInformation;

namespace LI.BusinessLayer.Test.Awareness.SearchInfoParser
{

    /// <summary>
    /// Parliament History Search Info Parser Test Class
    /// </summary>
    [TestClass]
    public class ParliamentHistorySearchInfoParserTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private ISearchInfoParser _target;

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
            _target = new ParliamentHistorySearchInfoParser(SubSiteCode.LegalIntelligence);
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            _target = null;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method for verifying search operation.   
        /// Expectation: Document count should be same.  
        ///</summary>
        [TestMethod]
        public void ParseTest()
        {
            //Arrange
            var alertInfo = new AlertDataRowToObjectModel();

            //Act
            var actual = _target.Parse(null, alertInfo);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.SearchType);
        }

        /// <summary>
        /// Scenario: This test method is verifying search info options of parliament history search.      
        /// Expectation: Returned parsed object should have PHSearchText,breadcrumb and others properties.
        ///</summary>
        [TestMethod]
        public void ParseSearchInfoTest()
        {
            //Arrange
            var searchInfo = new AlertSearchInformation
            {
                Breadcrumb = "Alle verwijzingen > Geschiedenis 1.1",
                ParliamentHistoryText = "Grondwet"
            };
            var alertInfo = new AlertDataRowToObjectModel
            {
                SearchType = SearchType.ParliamentHistory
            };

            //Act
            var actual = _target.Parse(searchInfo, alertInfo);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchType.ParliamentHistory, actual.SearchType, "Search type should be same");
            Assert.AreEqual("Alle verwijzingen > Geschiedenis 1.1", actual.Breadcrumb, "breadcrumb text should be same");
            Assert.AreEqual("Grondwet", actual.SearchText, "breadcrumb text should be same");
        }

        #endregion
    }
}