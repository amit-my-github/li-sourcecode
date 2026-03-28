using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Awareness.Data;
using LI.BusinessLayer.Awareness.SearchInfoParser;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using AlertSearchInformation = LI.Model.BusinessModel.Awareness.AlertSearchInformation;

namespace LI.BusinessLayer.Test.Awareness.SearchInfoParser
{

    /// <summary>
    /// Comprehensive Search Info Parser Test
    /// </summary>
    [TestClass]
    public class ComprehensiveSearchInfoParserTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private ISearchInfoParser _target;

        /// <summary>
        /// The mock custom filter provider
        /// </summary>
        private Mock<ICustomFilterProvider> _mockCustomFilterProvider;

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
            _mockCustomFilterProvider = new Mock<ICustomFilterProvider>();
            _target = new ComprehensiveSearchInfoParser(SubSiteCode.LegalIntelligence, _mockCustomFilterProvider.Object)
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
        /// Scenario: This test method is verifying search info options of basic search.    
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
        /// Scenario: This test method is verifying search info options of basic search.   
        /// Expectation: Returned parsed object should have SearchText,breadcrumb and others properties.  
        ///</summary>
        [TestMethod]
        public void ParseSearchInfoTest()
        {
            //Arrange
            var searchInfo = new AlertSearchInformation
            {
                SearchText = "Recht",
                ComprehensiveSearchBreadcrumb = "{\"Filters\":[\"Jurisdiction_HF:1|015_Europa|010_Rechtspraak\"]}",
                Breadcrumb = "Alle resultaten > -Europa/Rechtspraak > Advies",
                AuthorText = "van",
                NotText = "rd",
                TitleText = "India",
                IsBooleanWildcard = "False"
            };
            var alertInfo = new AlertDataRowToObjectModel
            {
                SearchType = SearchType.Comprehensive
            };
            _mockCustomFilterProvider.Setup(x => x.GetNavigationFilters(It.IsAny<string>(), It.IsAny<int>())).Returns(new List<string>{ "Rechtspraak" });

            //Act
            var actual = _target.Parse(searchInfo, alertInfo);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchType.Comprehensive, actual.SearchType, "Search type should be same");
            Assert.AreEqual("Alle resultaten > -Europa/Rechtspraak > Advies", actual.Breadcrumb, "breadcrumb text should be same");
            Assert.AreEqual("India", actual.TitleText, "Title text should be same");
            Assert.AreEqual("Recht", actual.SearchText, "Search Text should be same");
        }

        #endregion
    }
}