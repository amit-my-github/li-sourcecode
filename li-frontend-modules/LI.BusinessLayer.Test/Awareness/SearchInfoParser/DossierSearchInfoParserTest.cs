using LI.BusinessLayer.Awareness.Data;
using LI.BusinessLayer.Awareness.SearchInfoParser;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using AlertSearchInformation = LI.Model.BusinessModel.Awareness.AlertSearchInformation;

namespace LI.BusinessLayer.Test.Awareness.SearchInfoParser
{

    /// <summary>
    /// Dossier Search Info Parser Test
    /// </summary>
    [TestClass]
    public class DossierSearchInfoParserTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private ISearchInfoParser _target;


        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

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
            _mockDossierRepository = new Mock<IDossierRepository>();
            _target = new DossierSearchInfoParser(SubSiteCode.LegalIntelligence, _mockDossierRepository.Object)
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
        /// Scenario: This test method is verifying search info options of dossier search.      
        /// Expectation: Returned parsed object should have SearchType,breadcrumb and others properties.
        ///</summary>
        [TestMethod]
        public void ParseSearchInfoTest()
        {
            //Arrange
            var searchInfo = new AlertSearchInformation
            {
                DossierId = 8697,
                Breadcrumb = "All dossiers > Source-Dossier"
            };
            var alertInfo = new AlertDataRowToObjectModel
            {
                SearchType = SearchType.Dossier
            };
            _mockDossierRepository.Setup(x => x.GetDossierName(It.IsAny<long>())).Returns("Dossier-1");

            //Act
            var actual = _target.Parse(searchInfo, alertInfo);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchType.Dossier, actual.SearchType, "Search type should be same");
            Assert.AreEqual("All dossiers > Source-Dossier", actual.Breadcrumb, "breadcrumb text should be same");
            Assert.AreEqual("Dossier-1", actual.DossierName, "breadcrumb text should be same");
        }

        #endregion
    }
}