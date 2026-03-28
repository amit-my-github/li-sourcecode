using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.SpecialFeature
{
    /// <summary>
    /// Special feature option provider test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SpecialFeatureOptionProviderTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISpecialFeatureOptionProvider _target;

        /// <summary>
        /// The mock special feature data provider
        /// </summary>
        private Mock<ISpecialFeatureDataProvider> _mockSpecialFeatureDataProvider;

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
            _mockSpecialFeatureDataProvider = new Mock<ISpecialFeatureDataProvider>();
            _mockSpecialFeatureProvider = new Mock<ISpecialFeatureProvider>();
            _mockSpecialFeatureProvider.SetupAllProperties();
            _mockAlternativePublicationProvider = new Mock<IAlternativePublicationProvider>();
            _mockAlternativePublicationProvider.SetupAllProperties();
            _target = new SpecialFeatureOptionProvider(subSiteCode, _mockSpecialFeatureDataProvider.Object, _mockSpecialFeatureProvider.Object, _mockAlternativePublicationProvider.Object)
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

        #region Test Methods

        /// <summary>
        /// Scenario: Test "GetSpecialFeatures" method with null request.
        /// Expectation: Result should match with expectation. 
        ///</summary>
        [TestMethod]
        public void GetSpecialFeaturesWithNullRequestTest()
        {
            //Act
            var actual = _target.GetSpecialFeatures(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.HasItem());
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeatures" method with invalid user identifier.
        /// Expectation: Result should match with expectation. 
        ///</summary>
        [TestMethod]
        public void GetSpecialFeaturesWithInvalidUserIdentifierInRequestTest()
        {
            //Arrange
            var request = new SpecialFeatureOptionRequest();
            request.DocumentIds.Add("100001");

            //Act
            var actual = _target.GetSpecialFeatures(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.HasItem());
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeatures" method without document identifiers.
        /// Expectation: Result should match with expectation. 
        ///</summary>
        [TestMethod]
        public void GetSpecialFeaturesWithoutDocumentIdentifiersInRequestTest()
        {
            //Arrange
            var request = new SpecialFeatureOptionRequest { UserId = 114907 };

            //Act
            var actual = _target.GetSpecialFeatures(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.HasItem());
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeatures" method without document identifiers.
        /// Expectation: Result should match with expectation. 
        ///</summary>
        [TestMethod]
        public void GetSpecialFeaturesWithInvalidDocumentsInRequestTest()
        {
            //Arrange
            var request = new SpecialFeatureOptionRequest { UserId = 114907 };
            request.DocumentIds.Add("100005");
            _mockSpecialFeatureDataProvider.Setup(x => x.GetSpecialFeatureDocuments(request)).Returns((ICollection<SolrDocument>)null);

            //Act
            var actual = _target.GetSpecialFeatures(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.HasItem());
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeatures" method without document identifiers.
        /// Expectation: Result should match with expectation. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSpecialFeaturesWithValidDocumentsInRequestTest()
        {
            //Arrange
            var request = new SpecialFeatureOptionRequest { UserId = 114907 };
            request.DocumentIds.Add("100005");
            var responseDocuments = new List<SolrDocument> { SolrDocumentForSpecalFeature, SolrDocumentWhichDoesNotProduceAlternativePublication, SolrDocumentWithInvalidEcliSpecialFeatureFilterQuery, SolrDocumentWhichProduceAlternativePublicationWithInvalidPublicationNumber };
            _mockSpecialFeatureDataProvider.Setup(x => x.GetSpecialFeatureDocuments(request)).Returns(responseDocuments);
            _mockSpecialFeatureProvider.Setup(x => x.GetSpecialFeatures()).Returns(DocumentSpecialFeatures);
            _mockAlternativePublicationProvider.SetupSequence(x => x.GetPublications()).Returns(AlternativePublications).Returns((AlternativePublicationResponse)null).Returns(AlternativePublicationResponseWithPublicationNumberInvalid);

            //Act
            var actual = _target.GetSpecialFeatures(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.HasItem());
            Assert.AreEqual(4, actual.Count);
            var firstDocumentOptions = actual.FirstOrDefault();
            Assert.IsNotNull(firstDocumentOptions);
            Assert.IsTrue(firstDocumentOptions.SpecialFeatures.HasItem());
            Assert.AreEqual(3, firstDocumentOptions.SpecialFeatures.Count);
            Assert.IsTrue(firstDocumentOptions.SpecialFeatures.Any(x => string.Equals(x.Name, SpecialFeatureLinkType.Ecli, StringComparison.OrdinalIgnoreCase)));
            Assert.IsFalse(firstDocumentOptions.SpecialFeatures.Any(x => string.Equals(x.Name, SpecialFeatureLinkType.Mentions, StringComparison.OrdinalIgnoreCase)));
            var secondDocumentOptions = actual.ElementAt(1);
            Assert.IsNotNull(secondDocumentOptions);
            Assert.IsTrue(secondDocumentOptions.SpecialFeatures.HasItem());
            Assert.AreEqual(2, secondDocumentOptions.SpecialFeatures.Count);
            Assert.IsTrue(secondDocumentOptions.SpecialFeatures.Any(x => string.Equals(x.Name, SpecialFeatureLinkType.Ecli, StringComparison.OrdinalIgnoreCase)));
            var lastDocumentOptions = actual.LastOrDefault();
            Assert.IsNotNull(lastDocumentOptions);
            Assert.IsFalse(lastDocumentOptions.SpecialFeatures.HasItem());
            _mockAlternativePublicationProvider.Verify(x => x.GetPublications(), Times.Exactly(4));
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeatures" method with show only searchable special features.
        /// Expectation: Result should match with expectation. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSearchableSpecialFeaturesTest()
        {
            //Arrange
            var request = new SpecialFeatureOptionRequest {UserId = 114907, ShowOnlySearchableSpecialFeature = true};
            request.DocumentIds.Add("100005");
            var responseDocuments = new List<SolrDocument> { SolrDocumentForSpecalFeature, SolrDocumentWhichDoesNotProduceAlternativePublication, SolrDocumentWithInvalidEcliSpecialFeatureFilterQuery, SolrDocumentWhichProduceAlternativePublicationWithInvalidPublicationNumber };
            _mockSpecialFeatureDataProvider.Setup(x => x.GetSpecialFeatureDocuments(request)).Returns(responseDocuments);
            _mockSpecialFeatureProvider.Setup(x => x.GetSpecialFeatures()).Returns(SearchableDocumentSpecialFeatures);
            _mockAlternativePublicationProvider.SetupSequence(x => x.GetPublications()).Returns(AlternativePublications).Returns((AlternativePublicationResponse)null).Returns(AlternativePublicationResponseWithPublicationNumberInvalid);

            //Act
            var actual = _target.GetSpecialFeatures(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.HasItem());
            Assert.AreEqual(4, actual.Count);
            var firstDocumentOptions = actual.FirstOrDefault();
            Assert.IsNotNull(firstDocumentOptions);
            Assert.IsTrue(firstDocumentOptions.SpecialFeatures.HasItem());
            Assert.AreEqual(2, firstDocumentOptions.SpecialFeatures.Count);
            Assert.IsFalse(firstDocumentOptions.SpecialFeatures.Any(x => string.Equals(x.Name, SpecialFeatureLinkType.Mentions, StringComparison.OrdinalIgnoreCase)));
            Assert.IsTrue(firstDocumentOptions.SpecialFeatures.Any(x => string.Equals(x.Name, SpecialFeatureLinkType.Ecli, StringComparison.OrdinalIgnoreCase)));
            var secondDocumentOptions = actual.ElementAt(1);
            Assert.IsNotNull(secondDocumentOptions);
            Assert.IsTrue(secondDocumentOptions.SpecialFeatures.HasItem());
            Assert.AreEqual(2, secondDocumentOptions.SpecialFeatures.Count);
            Assert.IsTrue(secondDocumentOptions.SpecialFeatures.Any(x => string.Equals(x.Name, SpecialFeatureLinkType.Ecli, StringComparison.OrdinalIgnoreCase)));
            var lastDocumentOptions = actual.LastOrDefault();
            Assert.IsNotNull(lastDocumentOptions);
            Assert.IsFalse(lastDocumentOptions.SpecialFeatures.HasItem());
            _mockAlternativePublicationProvider.Verify(x => x.GetPublications(), Times.Exactly(4));
            Assert.AreEqual(SpecialFeatureLinkAction.Search, _mockSpecialFeatureProvider.Object.LinkAction);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the solr document for specal feature.
        /// </summary>
        /// <value>
        /// The solr document for specal feature.
        /// </value>
        private static SolrDocument SolrDocumentForSpecalFeature => new SolrDocument
        {
            Fields = new List<DocumentField>
            {
                new DocumentField(SearchIndex.Id, "50001"),
                new DocumentField(SearchIndex.SpecialFeatures, new[]
                {
                    "MENTIONS|fq={!raw%20f=Text_Text_2}BWBR0041875/C36625231",
                    "LAW_NAVIGATOR|link=https://navigator.nl/bwb/BWBR0041875?artikel=C36625231",
                    "LAW_HISTORY|fq={!simple qf=SearchNumbers v=\"STCRT/2019/005620\"}",
                    "ECLI|fq=SearchNumbers:ECLI\\:NL\\:RBGEL\\:2016\\:3037 AND NOT ID:50001"
                }),
                new DocumentField(SearchIndex.SearchNumbers, new[] {"BWBR0041875/C36625231", "BWBR0041875/C36625232"}),
                new DocumentField(SearchIndex.SearchNumber, "ECLI:NL:RBGEL:2016:3037"),
                new DocumentField(SearchIndex.TopResult, true, typeof (bool?))
            }
        };
        
        /// <summary>
        /// Gets the solr document which does not produce alternative publication.
        /// </summary>
        /// <value>
        /// The solr document which does not produce alternative publication.
        /// </value>
        private static SolrDocument SolrDocumentWhichDoesNotProduceAlternativePublication => new SolrDocument
        {
            Fields = new List<DocumentField>
            {
                new DocumentField(SearchIndex.Id, "50002"),
                new DocumentField(SearchIndex.SpecialFeatures, new[]
                {
                    "LAW_NAVIGATOR|link=https://navigator.nl/bwb/BWBR0041875?artikel=C36625235",
                    "ECLI|fq=SearchNumbers:ECLI\\:NL\\:RBGEL\\:2016\\:3087 AND NOT ID:50002"
                }),
                new DocumentField(SearchIndex.SearchNumbers, new[] {"BWBR0041875/C36625238"}),
                new DocumentField(SearchIndex.SearchNumber, "ECLI:NL:RBGEL:2016:3087"),
                new DocumentField(SearchIndex.TopResult, true, typeof (bool?))
            }
        };

        /// <summary>
        /// Gets the solr document which does not produce alternative publication.
        /// </summary>
        /// <value>
        /// The solr document which does not produce alternative publication.
        /// </value>
        private static SolrDocument SolrDocumentWithInvalidEcliSpecialFeatureFilterQuery => new SolrDocument
        {
            Fields = new List<DocumentField>
            {
                new DocumentField(SearchIndex.Id, "50003"),
                new DocumentField(SearchIndex.SpecialFeatures, new[]
                {
                    "ECLI|link=https://www.google.com"
                }),
                new DocumentField(SearchIndex.SearchNumbers, new[] {"ECLI:NL:RBGEL:2016:3098"}),
                new DocumentField(SearchIndex.SearchNumber, "ECLI:NL:RBGEL:2016:3098"),
                new DocumentField(SearchIndex.TopResult, true, typeof (bool?))
            }
        };

        /// <summary>
        /// Gets the solr document which does not produce alternative publication.
        /// </summary>
        /// <value>
        /// The solr document which does not produce alternative publication.
        /// </value>
        private static SolrDocument SolrDocumentWhichProduceAlternativePublicationWithInvalidPublicationNumber => new SolrDocument
        {
            Fields = new List<DocumentField>
            {
                new DocumentField(SearchIndex.Id, "50004"),
                new DocumentField(SearchIndex.SpecialFeatures, new[]
                {
                    "ECLI|fq=SearchNumbers:ECLI\\:NL\\:GHSHE\\:2019\\:1912 AND NOT ID:50004"
                }),
                new DocumentField(SearchIndex.SearchNumbers, new[] {"200/255/745/01/EN/200/255/745/02", "ECLI:NL:GHSHE:2019:1912"}),
                new DocumentField(SearchIndex.SearchNumber, "ECLI:NL:GHSHE:2019:1912")
            }
        };
        
        /// <summary>
        /// Gets the document special features.
        /// </summary>
        /// <value>
        /// The document special features.
        /// </value>
        private static IDictionary<string, ICollection<SpecialFeatureLink>> DocumentSpecialFeatures
        {
            get
            {
                var documentSpecialFeatures = new Dictionary<string, ICollection<SpecialFeatureLink>>();
                
                var firstDocumentSpecialFeatures = SpecialFeatures;
                var firstDocumentEcliSpecialFeature = SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.Ecli, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands);
                firstDocumentEcliSpecialFeature.FilterQuery = "SearchNumbers:ECLI\\:NL\\:RBGEL\\:2016\\:3037 AND NOT ID:50001";
                firstDocumentSpecialFeatures.Add(firstDocumentEcliSpecialFeature);
                documentSpecialFeatures.Add("50001", firstDocumentSpecialFeatures);

                var secondDocumentSpecialFeature = new List<SpecialFeatureLink> {SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.LawNavigator, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands) };
                var secondDocumentEcliSpecialFeature = SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.Ecli, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands);
                secondDocumentEcliSpecialFeature.FilterQuery = "SearchNumbers:ECLI\\:NL\\:RBGEL\\:2016\\:3087 AND NOT ID:50002";
                secondDocumentSpecialFeature.Add(secondDocumentEcliSpecialFeature);
                documentSpecialFeatures.Add("50002", secondDocumentSpecialFeature);

                var thirdDocumentSpecialFeature = new List<SpecialFeatureLink> {SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.Ecli, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands) };
                documentSpecialFeatures.Add("50003", thirdDocumentSpecialFeature);

                var forthDocumentSpecialFeature = new List<SpecialFeatureLink>();
                var forthDocumentEcliSpecialFeature = SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.Ecli, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands);
                forthDocumentEcliSpecialFeature.FilterQuery = "SearchNumbers:ECLI\\:NL\\:GHSHE\\:2019\\:1912 AND NOT ID:50004";
                forthDocumentSpecialFeature.Add(forthDocumentEcliSpecialFeature);
                documentSpecialFeatures.Add("50004", forthDocumentSpecialFeature);

                return documentSpecialFeatures;
            }
        }
        
        /// <summary>
        /// Gets the searchable document special features.
        /// </summary>
        /// <value>
        /// The searchable document special features.
        /// </value>
        private static IDictionary<string, ICollection<SpecialFeatureLink>> SearchableDocumentSpecialFeatures
        {
            get
            {
                var documentSpecialFeatures = new Dictionary<string, ICollection<SpecialFeatureLink>>();

                var firstDocumentSpecialFeatures = new List<SpecialFeatureLink> { SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.Mentions, null, CultureCode.DutchNetherlands), SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.LawHistory, null, CultureCode.DutchNetherlands) };
                var firstDocumentEcliSpecialFeature = SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.Ecli, null, CultureCode.DutchNetherlands);
                firstDocumentEcliSpecialFeature.FilterQuery = "SearchNumbers:ECLI\\:NL\\:RBGEL\\:2016\\:3037 AND NOT ID:50001";
                firstDocumentSpecialFeatures.Add(firstDocumentEcliSpecialFeature);
                documentSpecialFeatures.Add("50001", firstDocumentSpecialFeatures);

                var secondDocumentSpecialFeature = new List<SpecialFeatureLink> { SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.LawNavigator, null, CultureCode.DutchNetherlands) };
                var secondDocumentEcliSpecialFeature = SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.Ecli, null, CultureCode.DutchNetherlands);
                secondDocumentEcliSpecialFeature.FilterQuery = "SearchNumbers:ECLI\\:NL\\:RBGEL\\:2016\\:3087 AND NOT ID:50002";
                secondDocumentSpecialFeature.Add(secondDocumentEcliSpecialFeature);
                documentSpecialFeatures.Add("50002", secondDocumentSpecialFeature);

                var thirdDocumentSpecialFeature = new List<SpecialFeatureLink> { SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.Ecli, null, CultureCode.DutchNetherlands) };
                documentSpecialFeatures.Add("50003", thirdDocumentSpecialFeature);

                var forthDocumentSpecialFeature = new List<SpecialFeatureLink>();
                var forthDocumentEcliSpecialFeature = SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.Ecli, null, CultureCode.DutchNetherlands);
                forthDocumentEcliSpecialFeature.FilterQuery = "SearchNumbers:ECLI\\:NL\\:GHSHE\\:2019\\:1912 AND NOT ID:50004";
                forthDocumentSpecialFeature.Add(forthDocumentEcliSpecialFeature);
                documentSpecialFeatures.Add("50004", forthDocumentSpecialFeature);

                return documentSpecialFeatures;
            }
        }

        /// <summary>
        /// Gets the special features.
        /// </summary>
        /// <value>
        /// The special features.
        /// </value>
        private static ICollection<SpecialFeatureLink> SpecialFeatures
        {
            get
            {
                var specialFeatures = new List<SpecialFeatureLink> {SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.Mentions, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands), SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.LawNavigator, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands), SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.LawHistory, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands) };
                return specialFeatures;
            }
        }

        /// <summary>
        /// Gets the alternative publications.
        /// </summary>
        /// <value>
        /// The alternative publications.
        /// </value>
        private static AlternativePublicationResponse AlternativePublications
        {
            get
            {
                var response = new AlternativePublicationResponse
                {
                    AlternativePublications = new List<AlternativePublication>
                    {
                        new AlternativePublication {PublicationNumber = "ECLI:NL:GHAMS:2012:BW6586"}
                    }
                };
                return response;
            }
        }
        
        /// <summary>
        /// Gets the alternative publication response with publication number invalid.
        /// </summary>
        /// <value>
        /// The alternative publication response with publication number invalid.
        /// </value>
        private static AlternativePublicationResponse AlternativePublicationResponseWithPublicationNumberInvalid
        {
            get
            {
                var response = new AlternativePublicationResponse
                {
                    AlternativePublications = new List<AlternativePublication>
                    {
                        new AlternativePublication {PublicationNumber = ""}
                    }
                };
                return response;
            }
        }

        #endregion

    }
}
