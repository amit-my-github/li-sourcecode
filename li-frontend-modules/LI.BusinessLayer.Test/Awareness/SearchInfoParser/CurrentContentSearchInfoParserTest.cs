using LI.BusinessLayer.Awareness.Data;
using LI.BusinessLayer.Awareness.SearchInfoParser;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using AlertSearchInformation = LI.Model.BusinessModel.Awareness.AlertSearchInformation;

namespace LI.BusinessLayer.Test.Awareness.SearchInfoParser
{

    /// <summary>
    /// Current Content Search Info Parser Test Class
    /// </summary>
    [TestClass]
    public class CurrentContentSearchInfoParserTest : TestBase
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
            _target = new CurrentContentSearchInfoParser(SubSiteCode.LegalIntelligence)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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
        /// Scenario: This test method is verifying search info options and create a new object.   
        /// Expectation: Expected object should not be null.  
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
        /// Scenario: This test method is verifying search info options of current content search.   
        /// Expectation: Returned parsed object should have SearchText,breadcrumb and others properties.
        ///</summary>
        [TestMethod]
        public void ParseSearchInfoTest()
        {
            //Arrange
            var searchInfo = new AlertSearchInformation
            {
                Breadcrumb = "Alle resultaten > 2014",
                CurrentContentSources = "Tijds. v. Gezondheidsrecht (2014/05)|De Gemeentestem (2013/7392)",
                PublicationId = "1045,124"
            };
            var alertInfo = new AlertDataRowToObjectModel
            {
                SearchType = SearchType.CurrentContent,
                IsSendAlertEmail = true,
                IsSeparateCc = true
            };

            //Act
            var actual = _target.Parse(searchInfo, alertInfo);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchType.CurrentContent, actual.SearchType, "Search type should be same");
            Assert.AreEqual("Alle resultaten > 2014", actual.Breadcrumb, "breadcrumb text should be same");
            Assert.AreEqual(2, actual.Sources.Count, "Source count item should be same");
            Assert.AreEqual("Tijds. v. Gezondheidsrecht", actual.Sources.ElementAt(0), "Source should be same");
            Assert.AreEqual("De Gemeentestem", actual.Sources.ElementAt(1), "Source should be same");
            Assert.AreEqual(true, actual.ShowSeparateCcMessage);
        }

        #endregion
    }
}