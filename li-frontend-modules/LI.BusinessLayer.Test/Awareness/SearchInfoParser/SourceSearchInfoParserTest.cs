using LI.BusinessLayer.Awareness.Data;
using LI.BusinessLayer.Awareness.SearchInfoParser;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Publisher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using AlertSearchInformation = LI.Model.BusinessModel.Awareness.AlertSearchInformation;

namespace LI.BusinessLayer.Test.Awareness.SearchInfoParser
{

    /// <summary>
    /// Source Search Info Parser Test
    /// </summary>
    [TestClass]
    public class SourceSearchInfoParserTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private ISearchInfoParser _target;

        /// <summary>
        /// The mock publication titles repository
        /// </summary>
        private Mock<IPublicationTitlesRepository> _mockPublicationTitlesRepository;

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
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _target = new SourceSearchInfoParser(SubSiteCode.LegalIntelligence, _mockPublicationTitlesRepository.Object)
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
        /// Scenario: This test method is verifying search info options of source search.      
        /// Expectation: Returned parsed object should have SearchType,breadcrumb and others properties. 
        ///</summary>
        [TestMethod]
        public void ParseSearchInfoTest()
        {
            //Arrange
            var searchInfo = new AlertSearchInformation
            {
                Sources = "ñJINñTREMAñSCñAdvocatenblad KroniekenñAdvocatenbladñ",
                Breadcrumb = "Alle resultaten > Europa/Rechtspraak",
                SourceSelectedNodes = "503,2450,619,2478,632"
            };
            var alertInfo = new AlertDataRowToObjectModel
            {
                SearchType = SearchType.DocumentBrowserWithBron
            };
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationNames(It.IsAny<List<int>>())).Returns(TestData.PublicationTitleNames);

            //Act
            var actual = _target.Parse(searchInfo, alertInfo);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchType.DocumentBrowserWithBron, actual.SearchType, "Search type should be same");
            Assert.AreEqual("Alle resultaten > Europa/Rechtspraak", actual.Breadcrumb, "breadcrumb text should be same");
            Assert.AreEqual(5, actual.Sources.Count, "Sources item count should be same");
        }

        /// <summary>
        /// Scenario: This test method is verifying search info options of source search.      
        /// Expectation: Returned parsed object should have SearchType,breadcrumb and others properties. 
        ///</summary>
        [TestMethod]
        public void ParseSearchInfoShowSeparateMessagePropertyTest()
        {
            //Arrange
            var searchInfo = new AlertSearchInformation
            {
                Sources = "ñJINñTREMAñSCñAdvocatenblad KroniekenñAdvocatenbladñ",
                Breadcrumb = "Alle resultaten > Europa/Rechtspraak",
                SourceSelectedNodes = "503,2450,619,2478,632"
            };
            var alertInfo = new AlertDataRowToObjectModel
            {
                SearchType = SearchType.DocumentBrowserWithBron,
                IsSeparateCc = true,
                IsSendAlertEmail = true,
            };
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationNames(It.IsAny<List<int>>())).Returns(TestData.PublicationTitleNames);

            //Act
            var actual = _target.Parse(searchInfo, alertInfo);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchType.DocumentBrowserWithBron, actual.SearchType, "Search type should be same");
            Assert.AreEqual("Alle resultaten > Europa/Rechtspraak", actual.Breadcrumb, "breadcrumb text should be same");
            Assert.AreEqual(5, actual.Sources.Count, "Sources item count should be same");
            Assert.AreEqual(true, actual.ShowSeparateCcMessage, "Sources item count should be same");
        }

        #endregion

    }
}