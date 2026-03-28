using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.SpecialFeature
{
    /// <summary>
    /// Special feature search information provider test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SpecialFeatureSearchInformationProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISpecialFeatureSearchInformationProvider _target;

        /// <summary>
        /// The mock special feature document information provider
        /// </summary>
        private Mock<ISpecialFeatureDocumentInformationProvider> _mockSpecialFeatureDocumentInformationProvider;

        /// <summary>
        /// The mock special feature provider
        /// </summary>
        private Mock<ISpecialFeatureProvider> _mockSpecialFeatureProvider;

        /// <summary>
        /// The mock alternative publication provider
        /// </summary>
        private Mock<IAlternativePublicationProvider> _mockAlternativePublicationProvider;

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
            _mockSpecialFeatureDocumentInformationProvider = new Mock<ISpecialFeatureDocumentInformationProvider>();
            _mockAlternativePublicationProvider = new Mock<IAlternativePublicationProvider>();
            _mockSpecialFeatureProvider = new Mock<ISpecialFeatureProvider>();
            _mockSpecialFeatureProvider.SetupGet(x => x.SolrDocuments).Returns(new List<SolrDocument>());
            _target = new SpecialFeatureSearchInformationProvider(subSiteCode, _mockSpecialFeatureDocumentInformationProvider.Object, _mockSpecialFeatureProvider.Object, _mockAlternativePublicationProvider.Object)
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
        /// Scenario: Test "ResetTest" method to reset important properties and instances.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void ResetTest()
        {
            //Arrange
            _target.CompanyId = 729;
            _target.UserId = 114907;
            _target.SpecialFeatureSearch = new SpecialFeatureSearch();

            //Act
            _target.Reset();

            //Assert
            Assert.AreEqual(0, _target.UserId);
            Assert.AreEqual(0, _target.CompanyId);
            Assert.IsNull(_target.SpecialFeatureSearch);
        }

        /// <summary>
        /// Scenario: Test "GetInformation" method without special feature search information.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetInformationWithoutSpecialFeatureSearchTest()
        {
            //Arrange
            _target.Reset();
            _target.CompanyId = 729;
            _target.UserId = 114907;
            _target.SpecialFeatureSearch = null;
            
            //Act
            var actualSpecialFeatureSearchData = _target.GetInformation();

            //Assert
            Assert.IsNull(actualSpecialFeatureSearchData);
        }

        /// <summary>
        /// Scenario: Test "GetInformation" method without document identifire.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetInformationWithoutDocumentIdTest()
        {
            //Arrange
            _target.Reset();
            _target.CompanyId = 729;
            _target.UserId = 114907;
            _target.SpecialFeatureSearch = new SpecialFeatureSearch();

            //Act
            var actualSpecialFeatureSearchData = _target.GetInformation();

            //Assert
            Assert.IsNull(actualSpecialFeatureSearchData);
        }

        /// <summary>
        /// Scenario: Test "GetInformation" method with invalid document identifier in special feature search information.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetInformationWithInvalidDocumentIdentifierInSpecialFeatureSearchTest()
        {
            //Arrange
            _target.Reset();
            _target.CompanyId = 729;
            _target.UserId = 114907;
            _target.SpecialFeatureSearch = new SpecialFeatureSearch {DocumentId = "10001"};
            _mockSpecialFeatureDocumentInformationProvider.Setup(x => x.GetDocumentInformation(It.IsAny<string>())).Returns((SolrDocument)null);

            //Act
            var actualSpecialFeatureSearchData = _target.GetInformation();

            //Assert
            Assert.IsNull(actualSpecialFeatureSearchData);
        }

        /// <summary>
        /// Scenario: Test "GetInformation" method with valid document which doesnot have special feature.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetInformationWithValidDocumentWhichDoesNotHaveSpecialFeatureTest()
        {
            //Arrange
            _target.Reset();
            _target.CompanyId = 729;
            _target.UserId = 114907;
            _target.SpecialFeatureSearch = new SpecialFeatureSearch { DocumentId = "10001" };
            _mockSpecialFeatureDocumentInformationProvider.Setup(x => x.GetDocumentInformation(It.IsAny<string>())).Returns(GetDocumentWithoutSpecialFeature());
            _mockSpecialFeatureProvider.Setup(x => x.GetSpecialFeatures()).Returns(new Dictionary<string, ICollection<SpecialFeatureLink>>());

            //Act
            var actualSpecialFeatureSearchData = _target.GetInformation();

            //Assert
            Assert.IsNotNull(actualSpecialFeatureSearchData);
            Assert.IsNull(actualSpecialFeatureSearchData.CurrentSpecialFeatureLink);
            Assert.IsFalse(actualSpecialFeatureSearchData.SpecialFeatureLinks.HasItem());
        }

        /// <summary>
        /// Scenario: Test "GetInformation" method with valid document has special feature.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetInformationWithValidDocumentHasSpecialFeatureTest()
        {
            //Arrange
            _target.Reset();
            _target.CompanyId = 729;
            _target.UserId = 114907;
            _target.SpecialFeatureSearch = new SpecialFeatureSearch {DocumentId = "10001", SpecialFeatureName = SpecialFeatureLinkType.LawHistory};
            _mockSpecialFeatureDocumentInformationProvider.Setup(x => x.GetDocumentInformation(It.IsAny<string>())).Returns(GetDocument());
            _mockSpecialFeatureDocumentInformationProvider.Setup(x => x.GetDocumentIdByLawId(It.IsAny<string>())).Returns("20001");
            _mockSpecialFeatureProvider.Setup(x => x.GetSpecialFeatures()).Returns(GetSpecialFeatures());
            var expectedSpecialFeatures = new[] {SpecialFeatureLinkType.LawHistory, SpecialFeatureLinkType.Ecli};
            const string expectedDocumentIdOfLaw = "20001";

            //Act
            var actualSpecialFeatureSearchData = _target.GetInformation();

            //Assert
            Assert.IsNotNull(actualSpecialFeatureSearchData);
            Assert.IsNotNull(actualSpecialFeatureSearchData.CurrentSpecialFeatureLink);
            Assert.AreEqual(SpecialFeatureLinkType.LawHistory, actualSpecialFeatureSearchData.CurrentSpecialFeatureLink.Name);
            Assert.IsTrue(actualSpecialFeatureSearchData.SpecialFeatureLinks.HasItem());
            Assert.IsFalse(actualSpecialFeatureSearchData.IsLaw);
            Assert.IsTrue(actualSpecialFeatureSearchData.ShowLawLink);
            Assert.AreEqual(expectedDocumentIdOfLaw, actualSpecialFeatureSearchData.DocumentIdOfLaw);
            Assert.IsNotNull(actualSpecialFeatureSearchData.Query);
            var specialFeatureQuery = actualSpecialFeatureSearchData.Query as SolrQuery;
            Assert.IsNotNull(specialFeatureQuery);
            Assert.AreEqual("{!simple qf=SearchNumbers v=\"STB/1881/000035 STB/1886/000064\"}", specialFeatureQuery.Query);
            CollectionAssert.AreEqual(expectedSpecialFeatures, actualSpecialFeatureSearchData.SpecialFeatureLinks.Select(x => x.Name).ToList());
        }

        /// <summary>
        /// Scenario: Test "GetInformation" method with valid law document has special feature.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetInformationWithValidLawDocumentHasSpecialFeatureTest()
        {
            //Arrange
            _target.Reset();
            _target.CompanyId = 729;
            _target.UserId = 114907;
            _target.SpecialFeatureSearch = new SpecialFeatureSearch { DocumentId = "10001", SpecialFeatureName = SpecialFeatureLinkType.LawHistory };
            _mockSpecialFeatureDocumentInformationProvider.Setup(x => x.GetDocumentInformation(It.IsAny<string>())).Returns(GetLawDocument());
            _mockSpecialFeatureDocumentInformationProvider.Setup(x => x.GetDocumentIdByLawId(It.IsAny<string>())).Returns("20001");
            _mockSpecialFeatureProvider.Setup(x => x.GetSpecialFeatures()).Returns(GetSpecialFeatures());
            var expectedSpecialFeatures = new[] { SpecialFeatureLinkType.LawHistory, SpecialFeatureLinkType.Ecli };

            //Act
            var actualSpecialFeatureSearchData = _target.GetInformation();

            //Assert
            Assert.IsNotNull(actualSpecialFeatureSearchData);
            Assert.IsNotNull(actualSpecialFeatureSearchData.CurrentSpecialFeatureLink);
            Assert.AreEqual(SpecialFeatureLinkType.LawHistory, actualSpecialFeatureSearchData.CurrentSpecialFeatureLink.Name);
            Assert.IsTrue(actualSpecialFeatureSearchData.SpecialFeatureLinks.HasItem());
            Assert.IsTrue(actualSpecialFeatureSearchData.IsLaw);
            Assert.IsTrue(actualSpecialFeatureSearchData.ShowParliamentDossierNumberNavigation);
            Assert.IsFalse(actualSpecialFeatureSearchData.ShowLawLink);
            Assert.IsNotNull(actualSpecialFeatureSearchData.Query);
            var specialFeatureQuery = actualSpecialFeatureSearchData.Query as SolrQuery;
            Assert.IsNotNull(specialFeatureQuery);
            Assert.AreEqual("{!simple qf=SearchNumbers v=\"STB/1881/000035 STB/1886/000064\"}", specialFeatureQuery.Query);
            CollectionAssert.AreEqual(expectedSpecialFeatures, actualSpecialFeatureSearchData.SpecialFeatureLinks.Select(x => x.Name).ToList());
        }
        
        /// <summary>
        /// Scenario: Test "GetInformation" method when user had requested for ECLI special feature of document.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetInformationWithEcliSpecialFeatureTest()
        {
            //Arrange
            _target.Reset();
            _target.CompanyId = 729;
            _target.UserId = 114907;
            _target.SpecialFeatureSearch = new SpecialFeatureSearch { DocumentId = "10001", SpecialFeatureName = SpecialFeatureLinkType.Ecli };
            _mockSpecialFeatureDocumentInformationProvider.Setup(x => x.GetDocumentInformation(It.IsAny<string>())).Returns(GetDocumentWhichHasSingleSpecialFeature());
            _mockSpecialFeatureDocumentInformationProvider.Setup(x => x.GetDocumentIdByLawId(It.IsAny<string>())).Returns("20001");
            _mockSpecialFeatureProvider.Setup(x => x.GetSpecialFeatures()).Returns(GetSpecialFeaturesCollectionHavingSingleSpecialFeature());
            _mockAlternativePublicationProvider.Setup(x => x.GetPublications()).Returns(GetAlternativePublications());
            var expectedSpecialFeatures = new[] { SpecialFeatureLinkType.Ecli };

            //Act
            var actualSpecialFeatureSearchData = _target.GetInformation();

            //Assert
            Assert.IsNotNull(actualSpecialFeatureSearchData);
            Assert.IsNotNull(actualSpecialFeatureSearchData.CurrentSpecialFeatureLink);
            Assert.AreEqual(SpecialFeatureLinkType.Ecli, actualSpecialFeatureSearchData.CurrentSpecialFeatureLink.Name);
            Assert.IsTrue(actualSpecialFeatureSearchData.SpecialFeatureLinks.HasItem());
            Assert.IsNotNull(actualSpecialFeatureSearchData.AlternativePublications);
            Assert.IsTrue(actualSpecialFeatureSearchData.AlternativePublications.HasItem());
            Assert.AreEqual(2, actualSpecialFeatureSearchData.AlternativePublications.Count);
            Assert.AreEqual("ECLI:NL:GHAMS:2012:BW6586", actualSpecialFeatureSearchData.AlternativePublications.First());
            Assert.IsNotNull(actualSpecialFeatureSearchData.Query);
            var specialFeatureQuery = actualSpecialFeatureSearchData.Query as SolrQuery;
            Assert.IsNotNull(specialFeatureQuery);
            Assert.AreEqual("SearchNumbers:ECLI\\:NL\\:CRVB\\:2016\\:3592", specialFeatureQuery.Query);
            CollectionAssert.AreEqual(expectedSpecialFeatures, actualSpecialFeatureSearchData.SpecialFeatureLinks.Select(x => x.Name).ToList());
        }

        /// <summary>
        /// Scenario: Test "GetInformation" method when user had requested for not specific special feature.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetInformationWithoutSpecificSpecialFeatureFromDocumentTest()
        {
            //Arrange
            _target.Reset();
            _target.CompanyId = 729;
            _target.UserId = 114907;
            _target.SpecialFeatureSearch = new SpecialFeatureSearch { DocumentId = "10001" };
            _mockSpecialFeatureDocumentInformationProvider.Setup(x => x.GetDocumentInformation(It.IsAny<string>())).Returns(GetDocument());
            _mockSpecialFeatureDocumentInformationProvider.Setup(x => x.GetDocumentIdByLawId(It.IsAny<string>())).Returns("20001");
            _mockSpecialFeatureProvider.Setup(x => x.GetSpecialFeatures()).Returns(GetSpecialFeatures());
            var expectedSpecialFeatures = new[] { SpecialFeatureLinkType.LawHistory, SpecialFeatureLinkType.Ecli };

            //Act
            var actualSpecialFeatureSearchData = _target.GetInformation();

            //Assert
            Assert.IsNotNull(actualSpecialFeatureSearchData);
            Assert.IsNull(actualSpecialFeatureSearchData.CurrentSpecialFeatureLink);
            Assert.IsTrue(actualSpecialFeatureSearchData.SpecialFeatureLinks.HasItem());
            Assert.IsFalse(actualSpecialFeatureSearchData.IsLaw);
            CollectionAssert.AreEqual(expectedSpecialFeatures, actualSpecialFeatureSearchData.SpecialFeatureLinks.Select(x => x.Name).ToList());
            Assert.IsNotNull(actualSpecialFeatureSearchData.Query);
            var specialFeatureQueries = actualSpecialFeatureSearchData.Query as SolrMultipleCriteriaQuery;
            Assert.IsNotNull(specialFeatureQueries);
            Assert.AreEqual(2, specialFeatureQueries.Queries.Count());
            Assert.AreEqual(QueryOperator.Or, specialFeatureQueries.Operator);
            var actualLawHistoryQuery = specialFeatureQueries.Queries.ElementAt(0) as SolrQuery;
            Assert.IsNotNull(actualLawHistoryQuery);
            Assert.AreEqual("{!simple qf=SearchNumbers v=\"STB/1881/000035 STB/1886/000064\"}", actualLawHistoryQuery.Query);
            var actualEcliQuery = specialFeatureQueries.Queries.ElementAt(1) as SolrQuery;
            Assert.IsNotNull(actualEcliQuery);
            Assert.AreEqual("SearchNumbers:ECLI\\:NL\\:CRVB\\:2016\\:3592", actualEcliQuery.Query);
            CollectionAssert.AreEqual(expectedSpecialFeatures, actualSpecialFeatureSearchData.SpecialFeatureLinks.Select(x => x.Name).ToList());
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <returns>
        /// Returns document
        /// </returns>
        private static SolrDocument GetDocumentWithoutSpecialFeature()
        {
            return new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "12345678"),
                    new DocumentField(SearchIndex.SearchNumbers, new[] {"BWBR0001840"}),
                    new DocumentField(SearchIndex.PrimaryTitle, "Grondwet"),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"23456", "34562"}),
                    new DocumentField(SearchIndex.LawId, "BWBR0001840"),
                    new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840"),
                    new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw)
                }
            };
        }

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <returns>Returns document</returns>
        private static SolrDocument GetDocument()
        {
            return new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "12345678"),
                    new DocumentField(SearchIndex.SearchNumbers, new[] {"BWBR0001840"}),
                    new DocumentField(SearchIndex.PrimaryTitle, "Grondwet"),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"23456", "34562"}),
                    new DocumentField(SearchIndex.LawId, "BWBR0001840"),
                    new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840"),
                    new DocumentField(SearchIndex.LawDocumentType, ""),
                    new DocumentField(SearchIndex.SpecialFeatures, new[]
                    {
                        "LAW_HISTORY|fq={!simple qf=SearchNumbers v=\"STB/1881/000035 STB/1886/000064\"}",
                        "ECLI|fq=SearchNumbers:ECLI\\:NL\\:CRVB\\:2016\\:3592"
                    })
                }
            };
        }

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <returns>Returns document</returns>
        private static SolrDocument GetDocumentWhichHasSingleSpecialFeature()
        {
            return new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "12345678"),
                    new DocumentField(SearchIndex.SearchNumbers, new[] {"BWBR0001840"}),
                    new DocumentField(SearchIndex.PrimaryTitle, "Grondwet"),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"23456", "34562"}),
                    new DocumentField(SearchIndex.LawId, "BWBR0001840"),
                    new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840"),
                    new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                    new DocumentField(SearchIndex.PrimaryTitle, "Document primary title"),
                    new DocumentField(SearchIndex.SpecialFeatures, new[]
                    {
                        "ECLI|fq=SearchNumbers:ECLI\\:NL\\:CRVB\\:2016\\:3592"
                    })
                }
            };
        }

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <returns>Returns document</returns>
        private static SolrDocument GetLawDocument()
        {
            return new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "12345678"),
                    new DocumentField(SearchIndex.SearchNumbers, new[] {"BWBR0001840"}),
                    new DocumentField(SearchIndex.PrimaryTitle, "Grondwet"),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"23456"}),
                    new DocumentField(SearchIndex.LawId, "BWBR0001840"),
                    new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840"),
                    new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                    new DocumentField(SearchIndex.SpecialFeatures, new[]
                    {
                        "LAW_HISTORY|fq={!simple qf=SearchNumbers v=\"STB/1881/000035 STB/1886/000064\"}",
                        "ECLI|fq=SearchNumbers:ECLI\\:NL\\:CRVB\\:2016\\:3592"
                    })
                }
            };
        }

        /// <summary>
        /// Gets the special features.
        /// </summary>
        /// <returns>Returns special features of document.</returns>
        private static IDictionary<string, ICollection<SpecialFeatureLink>> GetSpecialFeatures()
        {   
            return new Dictionary<string, ICollection<SpecialFeatureLink>>
            {
                {
                    "12345678", new List<SpecialFeatureLink>
                    {
                        LawHistorySpecialFeatureWithFilterQuery,
                        EcliSpecialFeatureWithFilterQuery
                    }
                }
            };
        }

        /// <summary>
        /// Gets the special features collection having single special feature.
        /// </summary>
        /// <returns>
        /// Returns special features collection having single special feature.
        /// </returns>
        private static IDictionary<string, ICollection<SpecialFeatureLink>> GetSpecialFeaturesCollectionHavingSingleSpecialFeature()
        {
            return new Dictionary<string, ICollection<SpecialFeatureLink>>
            {
                {
                    "12345678", new List<SpecialFeatureLink>
                    {
                        EcliSpecialFeatureWithFilterQuery
                    }
                }
            };
        }
        
        /// <summary>
        /// Gets the law history special feature with filter query.
        /// </summary>
        /// <value>
        /// The law history special feature with filter query.
        /// </value>
        private static SpecialFeatureLink LawHistorySpecialFeatureWithFilterQuery
        {
            get
            {
                var specialFeature = SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.LawHistory, DocumentLinkDisplayType.Filter, CultureCode.DutchNetherlands);
                specialFeature.FilterQuery = "{!simple qf=SearchNumbers v=\"STB/1881/000035 STB/1886/000064\"}";
                return specialFeature;
            }
        }

        /// <summary>
        /// Gets the ecli special feature with filter query.
        /// </summary>
        /// <value>
        /// The ecli special feature with filter query.
        /// </value>
        private static SpecialFeatureLink EcliSpecialFeatureWithFilterQuery
        {
            get
            {
                var specialFeature = SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.Ecli, DocumentLinkDisplayType.Filter, CultureCode.DutchNetherlands);
                specialFeature.FilterQuery = "SearchNumbers:ECLI\\:NL\\:CRVB\\:2016\\:3592";
                return specialFeature;
            }
        }

        /// <summary>
        /// Gets the alternative publications.
        /// </summary>
        /// <returns>Returns alternative publications.</returns>
        private static AlternativePublicationResponse GetAlternativePublications()
        {
            var response = new AlternativePublicationResponse
            {
                AlternativePublications = new List<AlternativePublication>
                {
                    new AlternativePublication {PublicationNumber = "ECLI:NL:GHAMS:2012:BW6586"},
                    new AlternativePublication {PublicationNumber = "RN 2012/75"}
                }
            };
            return response;
        }

        #endregion
    }
}
