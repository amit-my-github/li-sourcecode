using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.SpecialFeature
{
    /// <summary>
    /// Special feature link generator test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SpecialFeatureLinkGeneratorTest : TestBase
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

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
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
        /// Scenario: Test Get method without any parameters to get specific special link object.
        /// Expectation: Result should not be null and expectation match.
        /// </summary>
        [TestMethod]
        public void GetSpecificSpecialFeatureTest()
        {
            //Arrange
            const string specialFeatureName = SpecialFeatureLinkType.LawNavigator;

            //Act
            var actualSpecialFeatures = SpecialFeatureLinkGenerator.Get(specialFeatureName, null, CultureCode.DutchNetherlands);

            //Asserts
            Assert.IsNotNull(actualSpecialFeatures);
            Assert.AreEqual(specialFeatureName, actualSpecialFeatures.Name);
        }

        /// <summary>
        /// Scenario: Test Get method without any parameters to get specific special link object which display in result.
        /// Expectation: Result should not be null and expectation match.
        /// </summary>
        [TestMethod]
        public void GetSpecialFeatureWhichDisplayInResultTest()
        {
            //Arrange
            const string specialFeatureName = SpecialFeatureLinkType.LawNavigator;

            //Act
            var actualSpecialFeatures = SpecialFeatureLinkGenerator.Get(specialFeatureName, DocumentLinkDisplayType.Filter, CultureCode.DutchNetherlands);

            //Asserts
            Assert.IsNotNull(actualSpecialFeatures);
            Assert.AreEqual(specialFeatureName, actualSpecialFeatures.Name);
        }

        /// <summary>
        /// Scenario: Test Get method without any parameters to get specific special link object which display in filters.
        /// Expectation: Result should not be null and expectation match.
        /// </summary>
        [TestMethod]
        public void GetSpecialFeatureWhichDisplayInFilterTest()
        {
            //Arrange
            const string specialFeatureName = SpecialFeatureLinkType.LawHistory;

            //Act
            var actualSpecialFeatures = SpecialFeatureLinkGenerator.Get(specialFeatureName, DocumentLinkDisplayType.Filter, CultureCode.DutchNetherlands);

            //Asserts
            Assert.IsNotNull(actualSpecialFeatures);
            Assert.AreEqual(specialFeatureName, actualSpecialFeatures.Name);
        }

        /// <summary>
        /// Scenario: Test Get method without any parameters to get specific special link object which doesn't display in filters.
        /// Expectation: Result should not be null and expectation match.
        /// </summary>
        [TestMethod]
        public void GetSpecialFeatureWhichDoesNotDisplayInFilterTest()
        {
            //Arrange
            const string specialFeatureName = SpecialFeatureLinkType.What;

            //Act
            var actualSpecialFeatures = SpecialFeatureLinkGenerator.Get(specialFeatureName, DocumentLinkDisplayType.Filter, CultureCode.DutchNetherlands);

            //Asserts
            Assert.IsNull(actualSpecialFeatures);
        }

        /// <summary>
        /// Scenario: Test Get method without any parameters to get specific special link object which display in preview.
        /// Expectation: Result should not be null and expectation match.
        /// </summary>
        [TestMethod]
        public void GetSpecialFeatureWhichDisplayInPreviewTest()
        {
            //Arrange
            const string specialFeatureName = SpecialFeatureLinkType.LawDelegated;

            //Act
            var actualSpecialFeatures = SpecialFeatureLinkGenerator.Get(specialFeatureName, DocumentLinkDisplayType.Preview, CultureCode.DutchNetherlands);

            //Asserts
            Assert.IsNotNull(actualSpecialFeatures);
            Assert.AreEqual(specialFeatureName, actualSpecialFeatures.Name);
        }

        /// <summary>
        /// Scenario: Test Get method without any parameters to get specific special link object.
        /// Expectation: Result should not be null and expectation match.
        /// </summary>
        [TestMethod]
        public void GetValueOfSpecialFeatureTest()
        {
            //Arrange
            var specialFeatures = new[] {"LAW_HISTORY|fq={!simple qf=SearchNumbers v=\"STCRT/2019/005620\"}",
                                          "LAW_NAVIGATOR|link=https://navigator.nl/bwb/BWBR0041875?artikel=Intitule",
                                          "LAW_REFERENCE|SearchNumbers",
                                          "MENTIONS|fq={!raw%20f=Text_Text_2}BWBR0041875/INTITULE"};
            const string specialFeatureType = SpecialFeatureLinkType.Mentions;
            const string expected = "fq={!raw%20f=Text_Text_2}BWBR0041875/INTITULE";

            //Act
            var actual = SpecialFeatureLinkGenerator.GetValue(specialFeatures, specialFeatureType);

            //Asserts
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test Get method without any parameters to get specific special link object.
        /// Expectation: Result should not be null and expectation match.
        /// </summary>
        [TestMethod]
        public void GetValueOfSpecialFeatureWhichIsNotExistInDocumentTest()
        {
            //Arrange
            var specialFeatures = new[] {"LAW_HISTORY|fq={!simple qf=SearchNumbers v=\"STCRT/2019/005620\"}",
                                          "LAW_NAVIGATOR|link=https://navigator.nl/bwb/BWBR0041875?artikel=Intitule",
                                          "LAW_REFERENCE|SearchNumbers",
                                          "MENTIONS|fq={!raw%20f=Text_Text_2}BWBR0041875/INTITULE",
                                          "|fq={!raw%20f=Text_Text_2}BWBR0041875/INTITULE",
                                          "fq=SearchNumbers=BWBR0041875"};
            const string specialFeatureType = SpecialFeatureLinkType.LawPolicy;

            //Act
            var actual = SpecialFeatureLinkGenerator.GetValue(specialFeatures, specialFeatureType);

            //Asserts
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test generate method without solr document.
        /// Expectation: Result should not be null and expectation match.
        /// </summary>
        [TestMethod]
        public void GenerateSpecialFeatureWithoutSolrDocumentTest()
        {
            //Act
            var actualSpecialFeatureLinks = SpecialFeatureLinkGenerator.Generate(null, DocumentLinkDisplayType.Result, null, false, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNull(actualSpecialFeatureLinks);
        }

        /// <summary>
        /// Scenario: Test Generate method to get related special feature of document for result page.
        /// Expectation: Result should not be null and expectation match.
        /// </summary>
        [TestMethod]
        public void GenerateSpecialFeatureForResultPageTest()
        {
            //Arrange
            var solrDocument = GetDocumentForResult();
            var expectedSpecialFeatures = new[] { SpecialFeatureLinkType.LawHistory, SpecialFeatureLinkType.What, SpecialFeatureLinkType.LawReference, SpecialFeatureLinkType.LawNavigator, SpecialFeatureLinkType.Mentions };

            //Act
            var actualSpecialFeatureLinks = SpecialFeatureLinkGenerator.Generate(solrDocument, DocumentLinkDisplayType.Result, null, false, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actualSpecialFeatureLinks);
            Assert.AreEqual(5, actualSpecialFeatureLinks.Count);
            var actualSpecialFeatures = actualSpecialFeatureLinks.Select(x => x.Name).ToArray();
            CollectionAssert.AreEqual(expectedSpecialFeatures, actualSpecialFeatures);
        }

        /// <summary>
        /// Scenario: Test Generate method to get related special feature of document for result page.
        /// Expectation: Result should not be null and expectation match.
        /// </summary>
        [TestMethod]
        public void GenerateSpecialFeatureWithSourceIdAsReferenceForResultPageTest()
        {
            //Arrange
            var solrDocument = GetDocumentResult();
            var expectedSpecialFeatures = new[] { SpecialFeatureLinkType.LawHistory, SpecialFeatureLinkType.What, SpecialFeatureLinkType.LawReference };

            //Act
            var actualSpecialFeatureLinks = SpecialFeatureLinkGenerator.Generate(solrDocument, DocumentLinkDisplayType.Result, null, false, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actualSpecialFeatureLinks);
            Assert.AreEqual(3, actualSpecialFeatureLinks.Count);
            var actualSpecialFeatures = actualSpecialFeatureLinks.Select(x => x.Name).ToArray();
            CollectionAssert.AreEqual(expectedSpecialFeatures, actualSpecialFeatures);
        }

        /// <summary>
        /// Scenario: Test Generate method to get related special feature of document for preview.
        /// Expectation: Result should not be null and expectation match.
        /// </summary>
        [TestMethod]
        public void GenerateSpecialFeatureForPreviewTest()
        {
            //Arrange
            var solrDocument = GetDocumentForDocumentPreview();
            var expectedSpecialFeatures = new[] { SpecialFeatureLinkType.LawReference };

            //Act
            var actualSpecialFeatureLinks = SpecialFeatureLinkGenerator.Generate(solrDocument, DocumentLinkDisplayType.Preview, null, false, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actualSpecialFeatureLinks);
            Assert.AreEqual(1, actualSpecialFeatureLinks.Count);
            var actualSpecialFeatures = actualSpecialFeatureLinks.Select(x => x.Name).ToArray();
            CollectionAssert.AreEqual(expectedSpecialFeatures, actualSpecialFeatures);
        }

        /// <summary>
        /// Scenario: Test Generate method to get related special feature of document.
        /// Expectation: Result should not be null and expectation match.
        /// </summary>
        [TestMethod]
        public void GenerateSpecialFeatureTest()
        {
            //Arrange
            var solrDocument = GetDocumentForResult();
            var expectedSpecialFeatures = new[] { SpecialFeatureLinkType.LawHistory, SpecialFeatureLinkType.What, SpecialFeatureLinkType.LawReference, SpecialFeatureLinkType.LawNavigator, SpecialFeatureLinkType.Mentions };

            //Act
            var actualSpecialFeatureLinks = SpecialFeatureLinkGenerator.Generate(solrDocument, null, null, false, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actualSpecialFeatureLinks);
            Assert.AreEqual(5, actualSpecialFeatureLinks.Count);
            var actualSpecialFeatures = actualSpecialFeatureLinks.Select(x => x.Name).ToArray();
            CollectionAssert.AreEqual(expectedSpecialFeatures, actualSpecialFeatures);
        }

        /// <summary>
        /// Scenario: Test Generate method to get related special feature of document.
        /// Expectation: Result should not be null and expectation match.
        /// </summary>
        [TestMethod]
        public void GenerateSpecialFeatureRefinedByActionTest()
        {
            //Arrange
            var solrDocument = GetDocumentForResult();
            var expectedSpecialFeatures = new[] { SpecialFeatureLinkType.LawHistory, SpecialFeatureLinkType.LawReference, SpecialFeatureLinkType.Mentions };

            //Act
            var actualSpecialFeatureLinks = SpecialFeatureLinkGenerator.Generate(solrDocument, null, SpecialFeatureLinkAction.Search, false, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actualSpecialFeatureLinks);
            Assert.AreEqual(3, actualSpecialFeatureLinks.Count);
            var actualSpecialFeatures = actualSpecialFeatureLinks.Select(x => x.Name).ToArray();
            CollectionAssert.AreEqual(expectedSpecialFeatures, actualSpecialFeatures);
        }

        /// <summary>
        /// Scenario: Test Generate method to get related special feature of document.
        /// Expectation: Result should not be null and expectation match.
        /// </summary>
        [TestMethod]
        public void GenerateSpecialFeatureForParliamentaryDossierDocumentTest()
        {
            //Arrange
            var solrDocument = GetParlDossierDocumentForResult();

            //Act
            var actualSpecialFeatureLinks = SpecialFeatureLinkGenerator.Generate(solrDocument, null, null, false, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actualSpecialFeatureLinks);
            Assert.AreEqual(1, actualSpecialFeatureLinks.Count);
            Assert.AreEqual(SpecialFeatureLinkType.ParliamentaryDossier, actualSpecialFeatureLinks.First().Name);
        }

        /// <summary>
        /// Scenario: Test Generate method to get related special feature of document where the requested special feature document field is string type.
        /// Expectation: Result should not be null and expectation match.
        /// </summary>
        [TestMethod]
        public void GenerateSpecialFeatureForPublisherBaseDocumentTest()
        {
            //Arrange
            var solrDocument = GetPublisherBasedDocumentForResult();

            //Act
            var actualSpecialFeatureLinks = SpecialFeatureLinkGenerator.Generate(solrDocument, null, null, false, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actualSpecialFeatureLinks);
            Assert.AreEqual(1, actualSpecialFeatureLinks.Count);
            Assert.AreEqual(SpecialFeatureLinkType.LawReference, actualSpecialFeatureLinks.First().Name);
        }

        /// <summary>
        /// Scenario: Test "GetFilterQuery" method to get query from the specified special feature.
        /// Expectation: Result should not be null and expectation match.
        /// </summary>
        [TestMethod]
        public void GetFilterQueryTest()
        {
            //Arrange
            var specialFeatures = new[]
            {
                "LAW_REFERENCE|SearchNumbers",
                "ECLI|fq=SearchNumbers:ECLI\\:NL\\:GHAMS\\:2012\\:BW6586"
            };
            const string expectedFilterQuery = "SearchNumbers:ECLI\\:NL\\:GHAMS\\:2012\\:BW6586";

            //Act
            var actualFilterQuery = SpecialFeatureLinkGenerator.GetFilterQuery(specialFeatures, SpecialFeatureLinkType.Ecli);

            //Assert
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualFilterQuery));
            Assert.AreEqual(expectedFilterQuery, actualFilterQuery);
        }

        /// <summary>
        /// Scenario: Test "GetSearchableSpecialFeaturesName" method to get searchable special features name.
        /// Expectation: Result should not be null and expectation match.
        /// </summary>
        [TestMethod]
        public void GetSearchableSpecialFeaturesNameTest()
        {
            //Act
            var actual = SpecialFeatureLinkGenerator.GetSearchableSpecialFeaturesName();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(14, actual.Count);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the document for result.
        /// </summary>
        /// <returns>Returns solr document.</returns>
        private static SolrDocument GetDocumentForResult()
        {
            return new SolrDocument
            {
                Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SpecialFeatures, new [] {"LAW_HISTORY|fq={!simple qf=SearchNumbers v=\"STCRT/2019/005620\"}",
                                                  "LAW_NAVIGATOR|link=https://navigator.nl/bwb/BWBR0041875?artikel=C36625231",
                                                  "LAW_REFERENCE|SearchNumbers",
                                                  "MENTIONS|fq={!raw%20f=Text_Text_2}BWBR0041875/C36625231"
                            }),
                            new DocumentField(SearchIndex.SearchNumbers, new [] {"BWBR0041875/C36625231", "BWBR0041875/C36625232"})
                        }
            };
        }

        /// <summary>
        /// Gets the document for result.
        /// </summary>
        /// <returns>Returns solr document.</returns>
        private static SolrDocument GetDocumentResult()
        {
            return new SolrDocument
            {
                Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SpecialFeatures, new [] {"LAW_HISTORY|fq={!simple qf=SearchNumbers v=\"STCRT/2019/005620\"}",
                                                  "LAW_REFERENCE|Publisher"
                            })
                        }
            };
        }

        /// <summary>
        /// Gets the document for document preview.
        /// </summary>
        /// <returns>Return solr document</returns>
        private static SolrDocument GetDocumentForDocumentPreview()
        {
            return new SolrDocument
            {
                Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SpecialFeatures, new [] {"LAW_HISTORY|fq={!simple qf=SearchNumbers v=\"STCRT/2019/005620\"}", "LAW_REFERENCE|SearchNumbers"}),
                            new DocumentField(SearchIndex.SearchNumbers, new [] {"BWBR0041875/C36625231", "BWBR0041875/C36625232"})
                        }
            };
        }

        /// <summary>
        /// Gets the parl dossier document.
        /// </summary>
        /// <returns>Returns solr document.</returns>
        private static SolrDocument GetParlDossierDocumentForResult()
        {
            return new SolrDocument
            {
                Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SpecialFeatures, new [] {"PARL_DOSSIER|ParlDossierNumber"}),
                            new DocumentField(SearchIndex.ParlDossierNumber, new [] {"33626"})
                        }
            };
        }

        /// <summary>
        /// Gets the publisher based document for result.
        /// </summary>
        /// <returns>Returns solr document.</returns>
        private static SolrDocument GetPublisherBasedDocumentForResult()
        {
            return new SolrDocument
            {
                Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SpecialFeatures, new [] {"LAW_REFERENCE|Publisher"}),
                            new DocumentField(SearchIndex.Publisher, "Diversen")
                        }
            };
        }

        #endregion


    }
}
