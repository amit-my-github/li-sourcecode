using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.SpecialFeature
{
    /// <summary>
    /// Law browser special feature provider test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LawBrowserSpecialFeatureProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILawBrowserSpecialFeatureProvider _target;

        /// <summary>
        /// The mock special feature document information provider
        /// </summary>
        private Mock<ISpecialFeatureDocumentInformationProvider> _mockSpecialFeatureDocumentInformationProvider;

        /// <summary>
        /// The mock special feature provider
        /// </summary>
        private Mock<ISpecialFeatureProvider> _mockSpecialFeatureProvider;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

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
            _mockSpecialFeatureProvider = new Mock<ISpecialFeatureProvider>();
            _mockSpecialFeatureProvider.SetupGet(x => x.SolrDocuments).Returns(new List<SolrDocument>());
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _target = new LawBrowserSpecialFeatureProvider(subSiteCode, _mockSpecialFeatureDocumentInformationProvider.Object, _mockSpecialFeatureProvider.Object, _mockAppUserRepository.Object)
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
        /// Scenario: Test "GetSpecialFeature" without user idntifier.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetSpecialFeaturesWithoutUserIdTest()
        {
            //Arrange
            var request = new LawBrowserSpecialFeatureRequest { DocumentId = "10001" };

            //Act
            var actual = _target.GetSpecialFeatures(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeature" without user.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetSpecialFeaturesWithInvalidUserIdentifierTest()
        {
            //Arrange
            var request = new LawBrowserSpecialFeatureRequest { DocumentId = "10001", UserId = 114907 };
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns((int?)null);

            //Act
            var actual = _target.GetSpecialFeatures(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeature" without document.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetSpecialFeaturesWithoutDocumentIdentifierTest()
        {
            //Arrange
            var request = new LawBrowserSpecialFeatureRequest { UserId = 114907 };
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);

            //Act
            var actual = _target.GetSpecialFeatures(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeature" with nauthorized document.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetSpecialFeaturesWithUnauthorizedDocumentIdentifierTest()
        {
            //Arrange
            var request = new LawBrowserSpecialFeatureRequest { UserId = 114907, DocumentId = "123456" };
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);
            _mockSpecialFeatureDocumentInformationProvider.Setup(x => x.GetDocumentInformation(It.IsAny<string>())).Returns((SolrDocument)null);

            //Act
            var actual = _target.GetSpecialFeatures(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeature" with un-authorised document.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetSpecialFeaturesTest()
        {
            //Arrange
            var request = new LawBrowserSpecialFeatureRequest { UserId = 114907, DocumentId = "10001" };
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);
            _mockSpecialFeatureDocumentInformationProvider.Setup(x => x.GetDocumentInformation(It.IsAny<string>())).Returns(GetDocument());
            _mockSpecialFeatureProvider.Setup(x => x.GetSpecialFeatures()).Returns(GetDocumentSpecialFeatures());
            var expectedSequenceOfSpecialFeatures = new[] { SpecialFeatureLinkType.LawHistory, SpecialFeatureLinkType.What, SpecialFeatureLinkType.LawReference, SpecialFeatureLinkType.Mentions };

            //Act
            var actual = _target.GetSpecialFeatures(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("1", actual.ArticleNumber);
            Assert.AreEqual("BWBR0001840", actual.SearchNumber);
            Assert.IsNotNull(actual.SpecialFeatureLinks);
            CollectionAssert.AreEqual(expectedSequenceOfSpecialFeatures, actual.SpecialFeatureLinks.Select(x => x.Name).ToList());
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <returns>Returns solr document</returns>
        private static SolrDocument GetDocument()
        {
            return new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "10001"),
                    new DocumentField(SearchIndex.SearchNumber, "BWBR0001840"),
                    new DocumentField(SearchIndex.SearchNumbers, new[] {"BWBR0001840"}),
                    new DocumentField(SearchIndex.TitleText, "Auteurswet Artikel 1"),
                    new DocumentField(SearchIndex.PrimaryTitle, "Auteurswet Artikel 1"),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"23456", "34562"}),
                    new DocumentField(SearchIndex.LawId, "BWBR0001840"),
                    new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840"),
                    new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                    new DocumentField(SearchIndex.SpecialFeatures, new[]
                    {
                        "LAW_HISTORY|fq={!simple qf=ParlDossierNumber v=\"23247 24614 \"} OR {!simple qf=SearchNumbers v=\"STB/1915/000446 STB/1914/000489 \"}",
                        "LAW_REFERENCE|SearchNumbers",
                        "LAW_RELATION|SearchNumbers",
                        "MENTIONS|fq={!raw%20f=Text_Text_2}BWBR0001886"
                    })
                }
            };
        }

        /// <summary>
        /// Gets the document special features.
        /// </summary>
        /// <returns>Returns special features of document.</returns>
        private static IDictionary<string, ICollection<SpecialFeatureLink>> GetDocumentSpecialFeatures()
        {
            var documentSpecialFeatures = new Dictionary<string, ICollection<SpecialFeatureLink>>
            {
                {
                    "10001", new List<SpecialFeatureLink>
                    {
                        new SpecialFeatureLink { Name = SpecialFeatureLinkType.LawHistory, LabelOnSearchResultPage = "Geschiedenis", Action = SpecialFeatureLinkAction.Search},
                        new SpecialFeatureLink { Name = SpecialFeatureLinkType.What, LabelOnSearchResultPage = "Overzicht", Action = SpecialFeatureLinkAction.Search},
                        new SpecialFeatureLink { Name = SpecialFeatureLinkType.LawReference, LabelOnSearchResultPage = "Verwijzingen naar deze regeling", Action = SpecialFeatureLinkAction.Search},
                        new SpecialFeatureLink { Name = SpecialFeatureLinkType.Mentions, LabelOnSearchResultPage = "Vermeldingen", Action = SpecialFeatureLinkAction.Search}
                    }
                }
            };
            return documentSpecialFeatures;
        }

        #endregion
    }
}
