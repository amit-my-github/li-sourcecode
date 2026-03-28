using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.SolrClient.Query;
using LI.SolrClient.Search.Facet;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using INavigationRequestProcessor = LI.BusinessLayer.Search.TextSearch.INavigationRequestProcessor;
using NavigationRequestProcessor = LI.BusinessLayer.Search.TextSearch.NavigationRequestProcessor;

namespace LI.BusinessLayer.Test.Search.TextSearch
{
    /// <summary>
    /// Navigation request processor test class
    /// </summary>
    [TestClass]
    public class NavigationRequestProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INavigationRequestProcessor _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock collection filter provider
        /// </summary>
        private Mock<ICollectionFilterProvider> _mockCollectionFilterProvider;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCollectionFilterProvider = new Mock<ICollectionFilterProvider>();
            _target = new NavigationRequestProcessor(subSiteCode, new NavigationSelectionParser(subSiteCode, _mockAppUserRepository.Object, _mockCollectionFilterProvider.Object))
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
        /// Scenario: Test method for "Process".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ProcessTest()
        {
            //Arrange
            _target.ShowAuthorsFacet = true;
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");

            //Act
            _target.Process();

            //Assert
            Assert.AreEqual(0, _target.Filters.Count);
            Assert.AreEqual(13, _target.Facets.Count);
            Assert.AreEqual(SearchIndex.JurisdictionHf, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[0]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.SourceHf, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[1]).TermsFacetParameters.Field);
            Assert.AreEqual("1|", ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[0]).TermsFacetParameters.Prefix);
            Assert.AreEqual("0|", ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[1]).TermsFacetParameters.Prefix);
            Assert.AreEqual("Source_HF@Internal", ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[2]).Key);
            Assert.AreEqual("1|100_Intern", ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[2]).TermsFacetParameters.Prefix);
            Assert.AreEqual(SearchIndex.LawArea, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[3]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.Publisher, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[4]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.Authors, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[5]).TermsFacetParameters.Field);
            Assert.IsNotNull(((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[6]).QueryFacetParameters.Query);
            Assert.IsNotNull(((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[7]).QueryFacetParameters.Query);
            Assert.IsNotNull(((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[8]).QueryFacetParameters.Query);
            Assert.IsNotNull(((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[9]).QueryFacetParameters.Query);
            Assert.IsNotNull(((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[10]).QueryFacetParameters.Query);
            Assert.AreEqual(SearchIndex.DatePublication, ((SolrFacetRange)((List<ISolrFacet>)_target.Facets)[12]).Field);
        }

        /// <summary>
        /// Scenario: Test method for "Process".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ProcessWithSourceAndJurisdictionFilterTest()
        {
            //Arrange
            _target.Navigations.Clear();
            _target.Navigations.AddRange(new List<string>
            {
                "Jurisdiction_HF:1|010_Nederland|010_Rechtspraak$$1|015_Europa|000_Internationaal",
                "Source_HF:0|500_Naslagwerken",
                "Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Prejudiciële spoedprocedure (PPU)"
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _target.FacetQueries.Add(new SolrFacetQuery(new SolrFieldQuery("ID", "35353252"), "facet_query_1"));

            //Act
            _target.Process();

            //Assert
            Assert.AreEqual(3, _target.Filters.Count);
            Assert.AreEqual(15, _target.Facets.Count);
            Assert.AreEqual(SearchIndex.JurisdictionHf, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[0]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.IssuingInstitutionHf, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[1]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.Annotated, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[2]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.DocumentTypes, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[3]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.SourceHf, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[4]).TermsFacetParameters.Field);
            Assert.AreEqual("3|010_Nederland|010_Rechtspraak|250_Prejudiciële spoedprocedure (PPU)|", ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[0]).TermsFacetParameters.Prefix);
            Assert.AreEqual("0|", ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[1]).TermsFacetParameters.Prefix);
            Assert.AreEqual("1|500_Naslagwerken|", ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[4]).TermsFacetParameters.Prefix);
        }

        /// <summary>
        /// Scenario: Test method for "Process".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ProcessWithSourceFilterOnlyTest()
        {
            //Arrange
            _target.Navigations.Clear();
            _target.Navigations.AddRange(new List<string>
            {
                "Source_HF:0|500_Naslagwerken"
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");

            //Act
            _target.Process();

            //Assert
            Assert.AreEqual(1, _target.Filters.Count);
            Assert.AreEqual(11, _target.Facets.Count);
            Assert.AreEqual(SearchIndex.JurisdictionHf, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[0]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.SourceHf, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[1]).TermsFacetParameters.Field);
            Assert.AreEqual("1|", ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[0]).TermsFacetParameters.Prefix);
            Assert.AreEqual("1|500_Naslagwerken|", ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[1]).TermsFacetParameters.Prefix);
        }

        /// <summary>
        /// Scenario: Test method for "Process".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ProcessWithSourceAndJurisdictionAndIssuingInstitutionFilterTest()
        {
            //Arrange
            _target.Navigations.Clear();
            _target.Navigations.AddRange(new List<string>
            {
                "Source_HF:0|200_Tijdschriften",
                "Jurisdiction_HF:1|010_Nederland|010_Rechtspraak",
                "IssuingInstitution_HF:0|001_Centrale Nederlandse rechtscolleges"
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");

            //Act
            _target.Process();

            //Assert
            Assert.AreEqual(3, _target.Filters.Count);
            Assert.AreEqual(15, _target.Facets.Count);
            Assert.AreEqual(SearchIndex.JurisdictionHf, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[0]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.IssuingInstitutionHf, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[1]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.Annotated, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[2]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.DocumentTypes, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[3]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.SourceHf, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[4]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.CategoriesHf, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[5]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.LawArea, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[6]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.Publisher, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[7]).TermsFacetParameters.Field);
            Assert.AreEqual("2|010_Nederland|010_Rechtspraak|", ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[0]).TermsFacetParameters.Prefix);
            Assert.AreEqual("1|001_Centrale Nederlandse rechtscolleges|", ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[1]).TermsFacetParameters.Prefix);
            Assert.AreEqual("1|200_Tijdschriften|", ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[4]).TermsFacetParameters.Prefix);
        }

        /// <summary>
        /// Scenario: Test method for "Process" with auto filter.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ProcessWithAutoFilterTest()
        {
            //Arrange
            _target.ExcludedFilters.Clear();
            _target.ExcludedFilters.AddRange(new List<string>
            {
                "Source:NJ"
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");

            //Act
            _target.Process();

            //Assert
            Assert.AreEqual(0, _target.Filters.Count);
            Assert.AreEqual(12, _target.Facets.Count);
            Assert.AreEqual(1, _target.ExcludedFilterQueries.Count);
        }


        /// <summary>
        /// Scenario: Test method for "Process" when Source_HF level is grater than one Test.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ProcessWhenSourceHfLevelIsGraterThanOneTest()
        {
            //Arrange
            _target.Navigations.Clear();
            _target.Navigations.AddRange(new List<string>
            {
                "Source_HF:1|500_Naslagwerken|250_Wetten.nl"
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");

            //Act
            _target.Process();

            //Assert
            Assert.AreEqual(1, _target.Filters.Count);
            Assert.AreEqual(14, _target.Facets.Count);
            Assert.AreEqual(SearchIndex.JurisdictionHf, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[0]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.SourceHf, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[1]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.Topic, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[2]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.Status, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[3]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.CategoriesHf, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[4]).TermsFacetParameters.Field);
            Assert.AreEqual("1|", ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[0]).TermsFacetParameters.Prefix);
            Assert.AreEqual("2|500_Naslagwerken|250_Wetten.nl|", ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[1]).TermsFacetParameters.Prefix);
            Assert.AreEqual("0|", ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[4]).TermsFacetParameters.Prefix);
        }

        /// <summary>
        /// Scenario: Test method for "Process" when Source_HF level is grater than one and categories_HF selected Test.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ProcessWhenSourceHfLevelIsGraterThanOneAndCategoriesHfSelectedTest()
        {
            //Arrange
            _target.Navigations.Clear();
            _target.Navigations.AddRange(new List<string>
            {
                "Source_HF:1|200_Tijdschriften|250_AR Updates",
                "Categories_HF:0|250_Arbeidsongeschiktheid en ziekte"
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");

            //Act
            _target.Process();

            //Assert
            Assert.AreEqual(2, _target.Filters.Count);
            Assert.AreEqual(14, _target.Facets.Count);
            Assert.AreEqual(SearchIndex.JurisdictionHf, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[0]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.SourceHf, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[1]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.Topic, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[2]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.Status, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[3]).TermsFacetParameters.Field);
            Assert.AreEqual(SearchIndex.CategoriesHf, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[4]).TermsFacetParameters.Field);
            Assert.AreEqual("1|", ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[0]).TermsFacetParameters.Prefix);
            Assert.AreEqual("2|200_Tijdschriften|250_AR Updates|", ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[1]).TermsFacetParameters.Prefix);
            Assert.AreEqual("1|250_Arbeidsongeschiktheid en ziekte|", ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[4]).TermsFacetParameters.Prefix);
        }

        /// <summary>
        /// Scenario: Test "Process" method to check single selection.
        /// Expectation: Non-HF facet with single item selection should not be displayed again. 
        ///</summary>
        [TestMethod]
        public void ProcessToCheckSingleSelectionTest()
        {
            //Arrange
            _target.Navigations.Clear();
            _target.Navigations.AddRange(new List<string>
            {
                "Source_HF:1|200_Tijdschriften|250_AR Updates",
                "Jurisdiction_HF:1|010_Nederland|010_Rechtspraak",
                "IssuingInstitution_HF:0|001_Centrale Nederlandse rechtscolleges",
                "LawArea:Algemeen",
                "Annotated:/*Geannoteerd*/True",
                "Topic:Arbeid",
                "Status:Bijlage$$Onopgemaakt"
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");

            //Act
            _target.Process();

            //Assert
            Assert.AreEqual(7, _target.Filters.Count);
            Assert.AreEqual(14, _target.Facets.Count);
            Assert.AreEqual(0, _target.Facets.Count(x => x is SolrJsonFacet facet && string.Equals(facet.Key, SearchIndex.LawArea)));
            Assert.AreEqual(0, _target.Facets.Count(x => x is SolrJsonFacet facet && string.Equals(facet.Key, SearchIndex.Annotated)));
            Assert.AreEqual(0, _target.Facets.Count(x => x is SolrJsonFacet facet && string.Equals(facet.Key, SearchIndex.Topic)));
            Assert.AreEqual(1, _target.Facets.Count(x => x is SolrJsonFacet facet && string.Equals(facet.Key, SearchIndex.Status)));
        }

        /// <summary>
        /// Scenario: Test method for "Process" when ShowParliamentDossierFacet is true.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ProcessWithShowParliamentDossierFacetTest()
        {
            //Arrange
            _target.Navigations.Clear();
            _target.ShowParliamentDossierFacet = true;
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");

            //Act
            _target.Process();

            //Assert
            Assert.AreEqual(0, _target.Filters.Count);
            Assert.AreEqual(13, _target.Facets.Count);
            Assert.AreEqual(SearchIndex.ParlDossierNumber, ((SolrJsonFacet)((List<ISolrFacet>)_target.Facets)[5]).TermsFacetParameters.Field);
        }

        #endregion
    }
}
