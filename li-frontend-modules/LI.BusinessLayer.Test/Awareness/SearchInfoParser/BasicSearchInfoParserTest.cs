using LI.BusinessLayer.Awareness.Data;
using LI.BusinessLayer.Awareness.SearchInfoParser;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using AlertSearchInformation = LI.Model.BusinessModel.Awareness.AlertSearchInformation;

namespace LI.BusinessLayer.Test.Awareness.SearchInfoParser
{

    /// <summary>
    /// Basic Search Info Parser Test Class
    /// </summary>
    [TestClass]
    public class BasicSearchInfoParserTest : TestBase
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
            _target = new BasicSearchInfoParser(SubSiteCode.LegalIntelligence);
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
        /// Scenario: This test method is verifying search info options of basic search.   
        /// Expectation: Returned parsed object should not be null.  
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
        /// Scenario: This test method is verifying search info options of basic search.   
        /// Expectation: Returned parsed object should have SearchText and breadcrumb properties.  
        ///</summary>
        [TestMethod]
        public void ParseSearchInfoTest()
        {
            //Arrange
            var searchInfo = new AlertSearchInformation
            {
                SearchText = "wetten.nl",
                Breadcrumb = "Verwijder alle filters > wetten.nl"
            };
            var alertInfo = new AlertDataRowToObjectModel
            {
                SearchType = SearchType.Basic
            };

            //Act
            var actual = _target.Parse(searchInfo, alertInfo);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchType.Basic, actual.SearchType, "Search type should be same");
            Assert.AreEqual("Verwijder alle filters > wetten.nl", actual.Breadcrumb, "breadcrumb text should be same");
        }

        #endregion
    }
}