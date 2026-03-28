using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Dossier;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Dossier collection handler test class
    /// </summary>
    [TestClass]
    public class DossierCollectionHandlerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The _target
        /// </summary>
        private IDossierCollectionHandler _target;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The _mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The _mock solr serarch
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSerarch;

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
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockSolrSerarch = new Mock<ISolrSearcher>();
            _mockDossierRepository.Setup(x => x.IsDossierCollectionType(It.IsAny<long>())).Returns(true);
            _target = new DossierCollectionHandler("LI", _mockDossierRepository.Object, _mockDossierDocRepository.Object, _mockSolrSerarch.Object)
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
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario:Test method for verifying an extracting of sources from solr
        /// based on document Id provided from Dossier doc table.
        /// Expectation:Expected behaviour should be same 
        ///</summary>
        [TestMethod]
        public void GetSourceFromSolrTest()
        {
            //Arrange 
            _mockDossierDocRepository.Setup(x => x.GetDocumentIds(It.IsAny<long>(), It.IsAny<string>())).Returns(new List<string> { "12616124", "12616359", "12616384", "12616369" });
            _mockSolrSerarch.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SourceInformationProviderTest.ResultTestData());
            var expected = new List<string> { "AA", "Rechtspraak & Regelgeving - Aanbestedingsrecht", "BJu boeken - Financieel recht", "Algemene voorwaarden" };

            //Act
            var actual = _target.GetSources(It.IsAny<long>());

            //Assert
            Assert.AreEqual(expected[0], actual[0]);
        }

        /// <summary>
        /// Scenario:Test method for verifying an type of dossier
        /// Expectation:Expected behaviour should be same 
        ///</summary>
        [TestMethod]
        public void IsDossierCollectionTypeTest()
        {
            //Act
            var actual = _target.IsDossierCollectionType(It.IsAny<long>());

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario:Test method for verifying dossier has any catalog document
        /// Expectation:Result should match with expectations.
        ///</summary>
        [TestMethod]
        public void HasCatalogDocumentTest()
        {
            //Arrange
            _mockDossierDocRepository.Setup(x => x.HasCatalogDocument(It.IsAny<long>())).Returns(true);
            
            //Act
            var actual = _target.HasCatalogDocument(1124);

            //Assert
            Assert.IsTrue(actual);
        }

        #endregion

    }
}
