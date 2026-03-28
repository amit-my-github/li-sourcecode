using LI.BusinessLayer.Awareness.SearchInfoParser;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using LI.BusinessLayer.Awareness;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.Publisher;
using Moq;

namespace LI.BusinessLayer.Test.Awareness.SearchInfoParser
{
    /// <summary>
    /// Search Info Parser Factory Test Class
    /// </summary>
    [TestClass]
    public class SearchInfoParserFactoryTest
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

        /// <summary>
        /// The _target
        /// </summary>
        private SearchInfoParserFactory _target;

        /// <summary>
        /// The mock custom formatter
        /// </summary>
        private Mock<ICustomFilterProvider> _mockCustomFormatter;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock publication titles repository
        /// </summary>
        private Mock<IPublicationTitlesRepository> _mockPublicationTitlesRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockCustomFormatter = new Mock<ICustomFilterProvider>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _target = new SearchInfoParserFactory(SubSiteCode.LegalIntelligence, new BasicSearchInfoParser(SubSiteCode.LegalIntelligence), new ComprehensiveSearchInfoParser(SubSiteCode.LegalIntelligence, _mockCustomFormatter.Object), new DossierSearchInfoParser(SubSiteCode.LegalIntelligence, _mockDossierRepository.Object), new CurrentContentSearchInfoParser(SubSiteCode.LegalIntelligence), new SourceSearchInfoParser(SubSiteCode.LegalIntelligence, _mockPublicationTitlesRepository.Object), new ParliamentHistorySearchInfoParser(SubSiteCode.LegalIntelligence));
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
        /// Scenario: Method for verifying the instance of comprehensive search Info parser class 
        /// when search type is comprehensive search content. 
        /// Expectation: Expected result should be an instance of comprehensive search info parser class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfComprehensiveSearchInfoParserTest()
        {
            //Arrange
            const string searchType = SearchType.Comprehensive;

            //Act
            var actual = _target.GetSearchInfoParser(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(ComprehensiveSearchInfoParser), "Should be comprehensive search info parser instance");
        }

        /// <summary>
        /// Scenario: Method for verifying the instance of current content search Info parser class 
        /// when search type is current content. 
        /// Expectation: Expected result should be an instance of current content search info parser class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfCurrentContentSearchInfoParserTest()
        {
            //Arrange
            const string searchType = SearchType.CurrentContent;

            //Act
            var actual = _target.GetSearchInfoParser(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(CurrentContentSearchInfoParser), "Should be current content search info parser instance");
        }

        /// <summary>
        /// Scenario: Method for verifying the instance of source search Info parser class 
        /// when search type is source search. 
        /// Expectation: Expected result should be an instance of source search info parser class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfSourceSearchInfoParserTest()
        {
            //Arrange
            const string searchType = SearchType.DocumentBrowserWithBron;

            //Act
            var actual = _target.GetSearchInfoParser(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(SourceSearchInfoParser), "Should be current source search info parser instance");
        }

        /// <summary>
        /// Scenario: Method for verifying the instance of basic search Info parser class 
        /// when search type is basic search. 
        /// Expectation: Expected result should be an instance of basic search info parser class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfBasicSearchInfoParserTest()
        {
            //Arrange
            const string searchType = SearchType.Basic;

            //Act
            var actual = _target.GetSearchInfoParser(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(BasicSearchInfoParser), "Should be basic search info parser instance");
        }

        /// <summary>
        /// Scenario: Method for verifying the instance of library search Info parser class 
        /// when search type is library search. 
        /// Expectation: Expected result should be an instance of basic search info parser class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfLibrarySearchInfoParserTest()
        {
            //Arrange
            const string searchType = SearchType.Library;

            //Act
            var actual = _target.GetSearchInfoParser(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(BasicSearchInfoParser), "Should be library search info parser instance");
        }

        /// <summary>
        /// Scenario: Method for verifying the instance of dossier search Info parser class 
        /// when search type is dossier search. 
        /// Expectation: Expected result should be an instance of dossier search info parser class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfDossierSearchInfoParserTest()
        {
            //Arrange
            const string searchType = SearchType.Dossier;

            //Act
            var actual = _target.GetSearchInfoParser(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(DossierSearchInfoParser), "Should be dossier info parser instance");
        }

        /// <summary>
        /// Scenario: Method for verifying the instance of parliament history search Info parser class 
        /// when search type is parliament history. 
        /// Expectation: Expected result should be an instance of parliament history search info parser class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfParliamentHistorySearchInfoParserTest()
        {
            //Arrange
            const string searchType = SearchType.ParliamentHistory;

            //Act
            var actual = _target.GetSearchInfoParser(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(ParliamentHistorySearchInfoParser), "Should be parliament history info parser instance");
        }

        #endregion
    }
}
