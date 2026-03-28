using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.SpecialFeature
{
    /// <summary>
    /// Special feature provider test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SpecialFeatureProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISpecialFeatureProvider _target;

        /// <summary>
        /// The mock special feature client
        /// </summary>
        private Mock<ISpecialFeatureClient> _mockSpecialFeatureClient;

        /// <summary>
        /// The mock feature access provider
        /// </summary>
        private Mock<IFeatureAccessProvider> _mockFeatureAccessProvider;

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
            _mockSpecialFeatureClient = new Mock<ISpecialFeatureClient>();
            _mockFeatureAccessProvider = new Mock<IFeatureAccessProvider>();
            _target = new SpecialFeatureProvider(subSiteCode, _mockSpecialFeatureClient.Object, _mockFeatureAccessProvider.Object)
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
        /// Scenario: Test "Reset" method.
        /// Expectation: Result should match with expectation. 
        ///</summary>
        [TestMethod]
        public void ResetTest()
        {
            //Arrange 
            _target.SolrDocuments.Add(new SolrDocument { Fields = new List<DocumentField> { new DocumentField(SearchIndex.Id, "10001") } });
            _target.WithFilterQuery = true;
            _target.LinkDisplayType = DocumentLinkDisplayType.Result;
            _target.UserId = 114907;

            //Act
            _target.Reset();

            //Assert
            Assert.AreEqual(0, _target.SolrDocuments.Count);
            Assert.AreEqual(0, _target.UserId);
            Assert.IsFalse(_target.WithFilterQuery);
            Assert.IsTrue(string.IsNullOrWhiteSpace(_target.LinkDisplayType));
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeatures" method without any documents.
        /// Expectation: Result should match with expectation. 
        ///</summary>
        [TestMethod]
        public void ProcessWithoutAnyDocumentsTest()
        {
            //Arrange
            _target.Reset();
            _mockSpecialFeatureClient.Setup(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Verifiable();

            //Act
            var actualSpecialFeatures = _target.GetSpecialFeatures();

            //Assert
            Assert.IsNotNull(actualSpecialFeatures);
            Assert.IsFalse(actualSpecialFeatures.HasItem());
            _mockSpecialFeatureClient.Verify(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeatures" method when documents have special feature but doesn't require to call BE service to get related special feature.
        /// Expectation: Expectation must be match with actual result. 
        ///</summary>
        [TestMethod]
        public void ProcessWithDocumentWhichNotRequireServiceTest()
        {
            //Arrange
            var documents = SolrDocumentWhichDoesNotRequireService;
            var expectedDocumentId = documents.First().GetValue<string>(SearchIndex.Id);
            _target.Reset();
            _target.UserId = 114907;
            _target.SolrDocuments.AddRange(documents);
            _mockSpecialFeatureClient.Setup(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Verifiable();
            _mockFeatureAccessProvider.SetupSequence(x => x.IsEnable(It.IsAny<int>(), FeatureCode.SpecialFeatureMentions)).Returns(false);
            _mockFeatureAccessProvider.SetupSequence(x => x.IsEnable(It.IsAny<int>(), FeatureCode.ApplyInViewLabelChanges)).Returns(false);

            //Act
            var actualSpecialFeatures = _target.GetSpecialFeatures();

            //Assert        
            Assert.IsNotNull(actualSpecialFeatures);
            Assert.IsTrue(actualSpecialFeatures.ContainsKey(expectedDocumentId));
            var documentSpecialFeatures = actualSpecialFeatures[expectedDocumentId];
            Assert.IsNotNull(documentSpecialFeatures);
            Assert.AreEqual(1, documentSpecialFeatures.Count);
            var firstDocument = documentSpecialFeatures.First();
            Assert.AreEqual(SpecialFeatureLinkType.LawNavigator, firstDocument.Name);
            Assert.AreEqual("SpecialFeature_LAW_NAVIGATOR", firstDocument.LabelOnSearchResultPage);
            Assert.AreEqual("SpecialFeature_LAW_NAVIGATOR", firstDocument.LabelOnFilterPanel);
            Assert.AreEqual("SpecialFeature_Tooltip_LAW_NAVIGATOR", firstDocument.Tooltip);
            _mockFeatureAccessProvider.Verify(x => x.IsEnable(It.IsAny<int>(), It.IsAny<string>()), Times.Exactly(2));
            _mockSpecialFeatureClient.Verify(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeatures" method when documents have special feature but doesn't require to call BE service to get related special feature and InView label change feature is active.
        /// Expectation: Expectation must be match with actual result. 
        ///</summary>
        [TestMethod]
        public void ProcessWithDocumentWhenInViewLabelChangeFeatureActiveTest()
        {
            //Arrange
            var documents = SolrDocumentWhichDoesNotRequireService;
            var expectedDocumentId = documents.First().GetValue<string>(SearchIndex.Id);
            _target.Reset();
            _target.UserId = 114907;
            _target.SolrDocuments.AddRange(documents);
            _mockSpecialFeatureClient.Setup(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Verifiable();
            _mockFeatureAccessProvider.SetupSequence(x => x.IsEnable(It.IsAny<int>(), FeatureCode.SpecialFeatureMentions)).Returns(false);
            _mockFeatureAccessProvider.SetupSequence(x => x.IsEnable(It.IsAny<int>(), FeatureCode.ApplyInViewLabelChanges)).Returns(true);

            //Act
            var actualSpecialFeatures = _target.GetSpecialFeatures();

            //Assert        
            Assert.IsNotNull(actualSpecialFeatures);
            Assert.IsTrue(actualSpecialFeatures.ContainsKey(expectedDocumentId));
            var documentSpecialFeatures = actualSpecialFeatures[expectedDocumentId];
            Assert.IsNotNull(documentSpecialFeatures);
            Assert.AreEqual(1, documentSpecialFeatures.Count);
            Assert.AreEqual(SpecialFeatureLinkType.LawNavigator, documentSpecialFeatures.First().Name);
            Assert.AreEqual("SpecialFeature_LAW_INVIEW", documentSpecialFeatures.First().LabelOnSearchResultPage);
            Assert.AreEqual("SpecialFeature_LAW_INVIEW", documentSpecialFeatures.First().LabelOnFilterPanel);
            Assert.AreEqual("SpecialFeature_Tooltip_LAW_INVIEW", documentSpecialFeatures.First().Tooltip);
            _mockFeatureAccessProvider.Verify(x => x.IsEnable(It.IsAny<int>(), It.IsAny<string>()), Times.Exactly(2));
            _mockSpecialFeatureClient.Verify(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeatures" method when documents have special feature and require to call BE service to get related special feature of "LAW_REFERENCE".
        /// Expectation: Expectation must be match with actual result. 
        ///</summary>
        [TestMethod]
        public void ProcessWithLawReferenceDocumentsTest()
        {
            //Arrange
            var documents = DocumentsWithLawReferenceSpecialFeature;
            var expectedFirstDocumentId = documents.First().GetValue<string>(SearchIndex.Id);
            _target.Reset();
            _target.UserId = 114907;
            _target.SolrDocuments.AddRange(documents);
            _target.WithFilterQuery = true;
            var expectedSpecialFeatureLinks = new[] { SpecialFeatureLinkType.LawDelegated, SpecialFeatureLinkType.LawReference, SpecialFeatureLinkType.LawNavigator, SpecialFeatureLinkType.Mentions };
            const string expectedFilterQuery = "SearchReferences:SearchNumbers\\:SN10001\\|LAW_RELATION\\|LAW_DELEGATED";
            _mockSpecialFeatureClient.Setup(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Returns(SpecialFeatureResponseForLawReferenceOnly);
            _mockFeatureAccessProvider.SetupSequence(x => x.IsEnable(It.IsAny<int>(), FeatureCode.SpecialFeatureMentions)).Returns(true);
            _mockFeatureAccessProvider.SetupSequence(x => x.IsEnable(It.IsAny<int>(), FeatureCode.ApplyInViewLabelChanges)).Returns(false);

            //Act
            var actualSpecialFeatures = _target.GetSpecialFeatures();

            //Assert        
            Assert.IsNotNull(actualSpecialFeatures);
            Assert.AreEqual(3, actualSpecialFeatures.Count);
            Assert.IsTrue(actualSpecialFeatures.ContainsKey(expectedFirstDocumentId));
            var firstDocumentSpecialFeatures = actualSpecialFeatures[expectedFirstDocumentId];
            Assert.IsNotNull(firstDocumentSpecialFeatures, "Document special feature links object is null.");
            Assert.AreEqual(4, firstDocumentSpecialFeatures.Count, "Document Special feature links count not matched.");
            Assert.AreEqual(SpecialFeatureLinkType.LawDelegated, firstDocumentSpecialFeatures.First().Name, "First document first special feature link not matched.");
            var actualSpecialFeatureLinks = firstDocumentSpecialFeatures.Select(x => x.Name).ToArray();
            CollectionAssert.AreEqual(expectedSpecialFeatureLinks, actualSpecialFeatureLinks, "Links are not as expected.");
            Assert.AreEqual(expectedFilterQuery, firstDocumentSpecialFeatures.First().FilterQuery, "Document Special feature link filter query not matched.");
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeatures" method when documents have special feature and require to call BE service to get related special feature.
        /// Expectation: Expectation must be match with actual result. 
        ///</summary>
        [TestMethod]
        public void ProcessTest()
        {
            //Arrange
            var documents = DocumentsWithSpecialFeatureWithAllPossibleScenarioForServiceCall;
            _target.Reset();
            _target.UserId = 114907;
            _target.SolrDocuments.AddRange(documents);
            var expectedFirstDocumentId = DocumentsWithSpecialFeatureWithAllPossibleScenarioForServiceCall.First().GetValue<string>(SearchIndex.Id);
            var expectedSecondDocumentId = DocumentsWithSpecialFeatureWithAllPossibleScenarioForServiceCall.ElementAt(1).GetValue<string>(SearchIndex.Id);
            var expectedFifthDocumentId = DocumentsWithSpecialFeatureWithAllPossibleScenarioForServiceCall.ElementAt(4).GetValue<string>(SearchIndex.Id);
            var expectedSpecialFeatureLinksOfFirstDocument = new[] { SpecialFeatureLinkType.LawDelegated, SpecialFeatureLinkType.LawNavigator };
            var expectedSpecialFeatureLinksOfFifthDocument = new[] { SpecialFeatureLinkType.LawDelegated, SpecialFeatureLinkType.LawPolicy, SpecialFeatureLinkType.LawReference, SpecialFeatureLinkType.LawNavigator };
            _mockSpecialFeatureClient.SetupSequence(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Returns(SpecialFeatureResponseForLawReference).Returns(SpecialFeatureResponseForLawReferenceWithPublisher).Returns(SpecialFeatureResponseForLawRelation).Returns(SpecialFeatureResponseForParliamentaryDossier);

            //Act
            var actualSpecialFeatures = _target.GetSpecialFeatures();

            //Assert        
            Assert.IsNotNull(actualSpecialFeatures);
            Assert.AreEqual(5, actualSpecialFeatures.Count, "Document count not match.");
            Assert.IsTrue(actualSpecialFeatures.ContainsKey(expectedFirstDocumentId));
            var firstDocumentSpecialFeatures = actualSpecialFeatures[expectedFirstDocumentId];
            Assert.IsTrue(actualSpecialFeatures.ContainsKey(expectedFifthDocumentId));
            var fifthDocumentSpecialFeatures = actualSpecialFeatures[expectedFifthDocumentId];
            Assert.IsFalse(actualSpecialFeatures.ContainsKey(expectedSecondDocumentId), "Document special feature links should be null.");
            Assert.AreEqual(2, firstDocumentSpecialFeatures.Count, "Document Special feature links count not matched.");
            Assert.AreEqual(4, fifthDocumentSpecialFeatures.Count, "Document Special feature links count not matched.");
            Assert.IsNotNull(actualSpecialFeatures.Last().Value, "Document special feature links object is null.");
            Assert.AreEqual(1, actualSpecialFeatures.Last().Value.Count, "Document Special feature links count not matched.");
            Assert.AreEqual(SpecialFeatureLinkType.LawDelegated, firstDocumentSpecialFeatures.First().Name, "First document first special feature link not matched.");
            Assert.AreEqual(SpecialFeatureLinkType.LawNavigator, fifthDocumentSpecialFeatures.Last().Name, "Fifth document last special feature link not matched.");
            var actualSpecialFeatureLinksOfFirstDocument = firstDocumentSpecialFeatures.Select(x => x.Name).ToArray();
            CollectionAssert.AreEqual(expectedSpecialFeatureLinksOfFirstDocument, actualSpecialFeatureLinksOfFirstDocument, "Links are not as expected.");
            var actualSpecialFeatureLinksFifthDocument = fifthDocumentSpecialFeatures.Select(x => x.Name).ToArray();
            CollectionAssert.AreEqual(expectedSpecialFeatureLinksOfFifthDocument, actualSpecialFeatureLinksFifthDocument, "Links are not as expected.");
        }

        /// <summary>
        /// Scenario: Test get version link special feature.
        /// Expectation: Expectation must be match with actual result.
        /// </summary>
        [TestMethod]
        public void GetVersionLinkSpecialFeaturesWithoutTopResultsTest()
        {
            //Arrange
            var documents = SolrDocumentsForVersionLink;
            _target.Reset();
            _target.UserId = 114907;
            _target.SolrDocuments.AddRange(documents);
            _mockSpecialFeatureClient.Setup(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Verifiable();

            //Act
            var actualSpecialFeatures = _target.GetVersionLinkSpecialFeatures();

            //Assert
            Assert.IsNotNull(actualSpecialFeatures);
            Assert.IsFalse(actualSpecialFeatures.HasItem());
            _mockSpecialFeatureClient.Verify(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test get version link special feature.
        /// Expectation: Expectation must be match with actual result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetVersionLinkSpecialFeaturesTest()
        {
            //Arrange
            var documents = SolrDocumentsForVersionLink;
            var expectedDocumentId = documents.First().GetValue<string>(SearchIndex.Id);
            const string expectedVersionLinkDisplayText = "Versie 1-5-2017";
            _target.Reset();
            _target.UserId = 114907;
            _target.SolrDocuments.AddRange(documents);
            _target.ExtendedResult = new ExtendedResult();
            _target.ExtendedResult.TopResults.AddRange(new List<SolrClient.Results.TopResult>
            {
                new SolrClient.Results.TopResult {Id = "term", Value = "ECLI:NL:RBGEL:2016:3037", Filter = "SearchNumber:2015/127228"}
            });
            _target.ExtendedResult.QueryTerms.AddRange(new List<QueryTerm> { new QueryTerm() });
            _target.ExtendedResult.QueryTerms.First().Id = "DD_DATE";
            _target.ExtendedResult.QueryTerms.First().Concepts.AddRange(new List<Concept>
            {
                new Concept {Id = "DD_DATE/1", Term = "01-05-2017"}
            });
            _mockSpecialFeatureClient.Setup(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Verifiable();

            //Act
            var actualSpecialFeatures = _target.GetVersionLinkSpecialFeatures();

            //Assert
            Assert.IsNotNull(actualSpecialFeatures);
            Assert.IsTrue(actualSpecialFeatures.ContainsKey(expectedDocumentId));
            var versionLinkSpecialFeature = actualSpecialFeatures[expectedDocumentId];
            Assert.IsNotNull(versionLinkSpecialFeature);
            Assert.AreEqual(SpecialFeatureLinkType.NederlandVersionLink, versionLinkSpecialFeature.ElementAt(0).Name);
            Assert.AreEqual(expectedVersionLinkDisplayText, versionLinkSpecialFeature.ElementAt(0).LabelOnSearchResultPage);
            _mockSpecialFeatureClient.Verify(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test get special features when extra date filters in response.
        /// Expectation: Expectation must be match with actual result.
        /// </summary>
        [TestMethod]
        public void GetSpecialFeaturesForVersionLinkDateWithYearFilterTest()
        {
            //Arrange
            var documents = SolrDocumentsForVersionLink;
            var expectedDocumentId = documents.First().GetValue<string>(SearchIndex.Id);
            _target.Reset();
            _target.UserId = 114907;
            _target.SolrDocuments.AddRange(documents);
            _target.ExtendedResult = new ExtendedResult();
            _target.ExtendedResult.QueryTerms.AddRange(new List<QueryTerm>());
            _target.ExtendedResult.QueryTerms.Add(new QueryTerm { Id = "DD_DATE" });
            _target.ExtendedResult.QueryTerms.Add(new QueryTerm { Id = "DD_YEAR" });
            _target.ExtendedResult.TopResults.AddRange(new List<SolrClient.Results.TopResult>
            {
                new SolrClient.Results.TopResult {Id = "term", Value = "ECLI:NL:RBGEL:2016:3037", Filter = "SearchNumber:2015/127228"}
            });
            _mockSpecialFeatureClient.Setup(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Verifiable();

            //Act
            var actualSpecialFeatures = _target.GetSpecialFeatures();

            //Assert
            Assert.IsNotNull(actualSpecialFeatures);
            Assert.IsTrue(actualSpecialFeatures.ContainsKey(expectedDocumentId));
            var documentSpecialFeatures = actualSpecialFeatures[expectedDocumentId];
            Assert.IsTrue(documentSpecialFeatures.HasItem());
            Assert.AreEqual(2, documentSpecialFeatures.Count);
            Assert.AreEqual(SpecialFeatureLinkType.LawHistory, documentSpecialFeatures.First().Name);
            Assert.AreEqual(SpecialFeatureLinkType.What, documentSpecialFeatures.Last().Name);
            _mockSpecialFeatureClient.Verify(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test get special features when extra date filters in response.
        /// Expectation: Expectation must be match with actual result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSpecialFeaturesForVersionLinkDateWithoutEnactmentDateInDocumentTest()
        {
            //Arrange
            var documents = SolrDocumentsForVersionLinkWithoutEnactmentDate;
            _target.Reset();
            _target.UserId = 114907;
            _target.SolrDocuments.AddRange(documents);
            _target.ExtendedResult = new ExtendedResult();
            _target.ExtendedResult.TopResults.AddRange(new List<SolrClient.Results.TopResult>
            {
                new SolrClient.Results.TopResult {Id = "term", Value = "ECLI:NL:RBGEL:2016:3037", Filter = "SearchNumber:2015/127228"}
            });
            _target.ExtendedResult.QueryTerms.AddRange(new List<QueryTerm> { new QueryTerm() });
            _target.ExtendedResult.QueryTerms.First().Id = "DD_DATE";
            _target.ExtendedResult.QueryTerms.First().Concepts.AddRange(new List<Concept>
            {
                new Concept {Id = "DD_DATE/1", Term = "01-05-2017"}
            });
            _mockSpecialFeatureClient.Setup(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Verifiable();

            //Act
            var actualSpecialFeatures = _target.GetVersionLinkSpecialFeatures();

            //Assert
            Assert.IsNotNull(actualSpecialFeatures);
            Assert.IsFalse(actualSpecialFeatures.HasItem());
            _mockSpecialFeatureClient.Verify(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test get special features with version link with date inside URL.
        /// Expectation: Expectation must be match with actual result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetVersionLinkSpecialFeaturesWithDateInsideUrlTest()
        {
            //Arrange
            var documents = SolrDocumentsForVersionLinkWithDateInsideUrl;
            var expectedDocumentId = documents.First().GetValue<string>(SearchIndex.Id);
            const string expectedVersionLinkDisplayText = "Versie 1-5-2017";
            const string expectedVersionLinkUrl = "http://wetten.overheid.nl/BWBR0001840/geldigheidsdatum_01-05-2017";
            _target.Reset();
            _target.UserId = 114907;
            _target.SolrDocuments.AddRange(documents);
            _target.ExtendedResult = new ExtendedResult();
            _target.ExtendedResult.TopResults.AddRange(new List<SolrClient.Results.TopResult>
            {
                new SolrClient.Results.TopResult {Id = "term", Value = "ECLI:NL:RBGEL:2016:3037", Filter = "SearchNumber:2015/127228"}
            });
            _target.ExtendedResult.QueryTerms.AddRange(new List<QueryTerm> { new QueryTerm() });
            _target.ExtendedResult.QueryTerms.First().Id = "DD_DATE";
            _target.ExtendedResult.QueryTerms.First().Concepts.AddRange(new List<Concept>
            {
                new Concept {Id = "DD_DATE/1", Term = "01-05-2017"}
            });
            _mockSpecialFeatureClient.Setup(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Verifiable();

            //Act
            var actualSpecialFeatures = _target.GetVersionLinkSpecialFeatures();

            //Assert
            Assert.IsNotNull(actualSpecialFeatures);
            Assert.IsTrue(actualSpecialFeatures.ContainsKey(expectedDocumentId));
            var versionLinkSpecialFeature = actualSpecialFeatures[expectedDocumentId];
            Assert.IsNotNull(versionLinkSpecialFeature);
            Assert.AreEqual(SpecialFeatureLinkType.NederlandVersionLink, versionLinkSpecialFeature.ElementAt(0).Name);
            Assert.AreEqual(expectedVersionLinkDisplayText, versionLinkSpecialFeature.ElementAt(0).LabelOnSearchResultPage);
            Assert.AreEqual(expectedVersionLinkUrl, versionLinkSpecialFeature.ElementAt(0).Url);
            _mockSpecialFeatureClient.Verify(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test get special features with version link with date inside URL with different format.
        /// Expectation: Expectation must be match with actual result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetVersionLinkSpecialFeaturesWithDateInsideUrlWithDifferentFormatTest()
        {
            //Arrange
            var documents = SolrDocumentsForVersionLinkWithDateInsideUrlWithDifferentFormat;
            var expectedDocumentId = documents.First().GetValue<string>(SearchIndex.Id);
            const string expectedVersionLinkDisplayText = "Versie 1-5-2017";
            const string expectedVersionLinkUrl = "http://wetten.overheid.nl/BWBR0001840/geldigheidsdatum_01-05-2017";
            _target.Reset();
            _target.UserId = 114907;
            _target.SolrDocuments.AddRange(documents);
            _target.ExtendedResult = new ExtendedResult();
            _target.ExtendedResult.TopResults.AddRange(new List<SolrClient.Results.TopResult>
            {
                new SolrClient.Results.TopResult {Id = "term", Value = "ECLI:NL:RBGEL:2016:3037", Filter = "SearchNumber:2015/127228"}
            });
            _target.ExtendedResult.QueryTerms.AddRange(new List<QueryTerm> { new QueryTerm() });
            _target.ExtendedResult.QueryTerms.First().Id = "DD_DATE";
            _target.ExtendedResult.QueryTerms.First().Concepts.AddRange(new List<Concept>
            {
                new Concept {Id = "DD_DATE/1", Term = "01-05-2017"}
            });
            _mockSpecialFeatureClient.Setup(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Verifiable();

            //Act
            var actualSpecialFeatures = _target.GetVersionLinkSpecialFeatures();

            //Assert
            Assert.IsNotNull(actualSpecialFeatures);
            Assert.IsTrue(actualSpecialFeatures.ContainsKey(expectedDocumentId));
            var versionLinkSpecialFeature = actualSpecialFeatures[expectedDocumentId];
            Assert.IsNotNull(versionLinkSpecialFeature);
            Assert.AreEqual(SpecialFeatureLinkType.NederlandVersionLink, versionLinkSpecialFeature.ElementAt(0).Name);
            Assert.AreEqual(expectedVersionLinkDisplayText, versionLinkSpecialFeature.ElementAt(0).LabelOnSearchResultPage);
            Assert.AreEqual(expectedVersionLinkUrl, versionLinkSpecialFeature.ElementAt(0).Url);
            _mockSpecialFeatureClient.Verify(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test get special features with version link with invalid date.
        /// Expectation: Expectation must be match with actual result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSpecialFeaturesForVersionLinkWithInvalidDateTest()
        {
            //Arrange
            var documents = SolrDocumentsForVersionLinkWhenConvertToDateInvalidDate;
            _target.Reset();
            _target.UserId = 114907;
            _target.SolrDocuments.AddRange(documents);
            _target.ExtendedResult = new ExtendedResult();
            _target.ExtendedResult.TopResults.AddRange(new List<SolrClient.Results.TopResult>
            {
                new SolrClient.Results.TopResult {Id = "term", Value = "ECLI:NL:RBGEL:2016:3037", Filter = "SearchNumber:2015/127228"}
            });
            _target.ExtendedResult.QueryTerms.AddRange(new List<QueryTerm> { new QueryTerm() });
            _target.ExtendedResult.QueryTerms.First().Id = "DD_DATE";
            _target.ExtendedResult.QueryTerms.First().Concepts.AddRange(new List<Concept>
            {
                new Concept {Id = "DD_DATE/1", Term = "2015-03-03"}
            });
            _mockSpecialFeatureClient.Setup(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Verifiable();

            //Act
            var actualVersionLinkSpecialFeatures = _target.GetVersionLinkSpecialFeatures();

            //Assert
            Assert.IsNotNull(actualVersionLinkSpecialFeatures);
            Assert.IsFalse(actualVersionLinkSpecialFeatures.HasItem());
            _mockSpecialFeatureClient.Verify(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test get special features for law comment Behavior on not whole law document.
        /// Expectation: Expectation must be match with actual result.
        /// </summary>
        [TestMethod]
        public void GetSpecialFeaturesForLawCommentBehaviorOnNotWholeLawDocumentTest()
        {
            //Arrange
            var documents = SolrDocumentsForLawCommentBehaviorOnNotWholeLawDocument;
            _target.Reset();
            _target.UserId = 114907;
            _target.SolrDocuments.AddRange(documents);
            _mockSpecialFeatureClient.Setup(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Returns(SpecialFeatureLawCommentReference);
            const string expectedDocumentId = "10001";
            const string expectedLawCommentLabel = "Artikelsgewijs commentaar";

            //Act
            var actualSpecialFeature = _target.GetSpecialFeatures();

            //Assert
            Assert.IsNotNull(actualSpecialFeature);
            Assert.IsTrue(actualSpecialFeature.HasItem());
            Assert.IsTrue(actualSpecialFeature.ContainsKey(expectedDocumentId));
            var documentSpecialFeature = actualSpecialFeature[expectedDocumentId];
            Assert.IsNotNull(documentSpecialFeature);
            Assert.IsTrue(documentSpecialFeature.HasItem());
            var lawCommentSpecialFeature = documentSpecialFeature.FirstOrDefault();
            Assert.IsNotNull(lawCommentSpecialFeature);
            Assert.AreEqual(SpecialFeatureLinkType.LawComment, lawCommentSpecialFeature.Name);
            Assert.AreEqual(expectedLawCommentLabel, lawCommentSpecialFeature.LabelOnSearchResultPage);
            Assert.AreEqual(expectedLawCommentLabel, lawCommentSpecialFeature.LabelOnFilterPanel);
            _mockSpecialFeatureClient.Verify(x => x.GetSpecialFeatures(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the solr document which does not require service.
        /// </summary>
        /// <value>
        /// The solr document which does not require service.
        /// </value>
        private static ICollection<SolrDocument> SolrDocumentWhichDoesNotRequireService => new List<SolrDocument>
        {
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "10001"),
                    new DocumentField(SearchIndex.SpecialFeatures, new []
                    {
                        "MENTIONS|fq={!raw%20f=Text_Text_2}BWBR0010001/AANHEF",
                        "LAW_NAVIGATOR|link=https://navigator.nl/bwb/BWBR0010001?artikel=C00010001"
                    })
                }
            }
        };

        /// <summary>
        /// Gets the solr documents for version link.
        /// </summary>
        /// <value>
        /// The solr documents for version link.
        /// </value>
        private static ICollection<SolrDocument> SolrDocumentsForVersionLink => new List<SolrDocument>
        {
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "10001"),
                    new DocumentField(SearchIndex.SpecialFeatures, new []
                    {
                        "LAW_HISTORY|fq={!simple qf=ParlDossierNumber v=\"27920 32040\"}"
                    }),
                    new DocumentField(SearchIndex.SearchNumber, "2015/127228"),
                    new DocumentField(SearchIndex.LawId, "BWBR0037561"),
                    new DocumentField(SearchIndex.PrimaryTitle, "Regeling tarief notificatie medische hulpmiddelen"),
                    new DocumentField(SearchIndex.DateEnactment, new DateTime(2016, 01, 23, 00, 00, 00, DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.DateWithdrawal, new DateTime(2017, 08, 23, 00, 00, 00, DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                    new DocumentField(SearchIndex.PublicationNumber, "Gmb. 2015, 127228"),
                    new DocumentField(SearchIndex.SearchNumber, "2015/127228"),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840")
                }
            }
        };

        /// <summary>
        /// Gets the solr documents for version link with date inside URL.
        /// </summary>
        /// <value>
        /// The solr documents for version link with date inside URL.
        /// </value>
        private static ICollection<SolrDocument> SolrDocumentsForVersionLinkWithDateInsideUrl => new List<SolrDocument>
        {
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "10001"),
                    new DocumentField(SearchIndex.SpecialFeatures, new []
                    {
                        "LAW_HISTORY|fq={!simple qf=ParlDossierNumber v=\"27920 32040\"}"
                    }),
                    new DocumentField(SearchIndex.SearchNumber, "2015/127228"),
                    new DocumentField(SearchIndex.LawId, "BWBR0037561"),
                    new DocumentField(SearchIndex.PrimaryTitle, "Regeling tarief notificatie medische hulpmiddelen"),
                    new DocumentField(SearchIndex.DateEnactment, new DateTime(2016, 01, 23, 00, 00, 00, DateTimeKind.Utc)),
                    new DocumentField(SearchIndex.DateWithdrawal, new DateTime(2017, 08, 23, 00, 00, 00, DateTimeKind.Utc)),
                    new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                    new DocumentField(SearchIndex.PublicationNumber, "Gmb. 2015, 127228"),
                    new DocumentField(SearchIndex.SearchNumber, "2015/127228"),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840/geldigheidsdatum_03-03-2015")
                }
            }
        };

        /// <summary>
        /// Gets the solr documents for version link with date inside URL with different format.
        /// </summary>
        /// <value>
        /// The solr documents for version link with date inside URL with different format.
        /// </value>
        private static ICollection<SolrDocument> SolrDocumentsForVersionLinkWithDateInsideUrlWithDifferentFormat => new List<SolrDocument>
        {
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "10001"),
                    new DocumentField(SearchIndex.SpecialFeatures, new []
                    {
                        "LAW_HISTORY|fq={!simple qf=ParlDossierNumber v=\"27920 32040\"}"
                    }),
                    new DocumentField(SearchIndex.SearchNumber, "2015/127228"),
                    new DocumentField(SearchIndex.LawId, "BWBR0037561"),
                    new DocumentField(SearchIndex.PrimaryTitle, "Regeling tarief notificatie medische hulpmiddelen"),
                    new DocumentField(SearchIndex.DateEnactment, new DateTime(2016, 01, 23, 00, 00, 00, DateTimeKind.Utc)),
                    new DocumentField(SearchIndex.DateWithdrawal, new DateTime(2017, 08, 23, 00, 00, 00, DateTimeKind.Utc)),
                    new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                    new DocumentField(SearchIndex.PublicationNumber, "Gmb. 2015, 127228"),
                    new DocumentField(SearchIndex.SearchNumber, "2015/127228"),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840/2015-03-03")
                }
            }
        };

        //WhenConvertToDateInvalidDate
        /// <summary>
        /// Gets the solr documents for version link with date inside URL with different format.
        /// </summary>
        /// <value>
        /// The solr documents for version link with date inside URL with different format.
        /// </value>
        private static ICollection<SolrDocument> SolrDocumentsForVersionLinkWhenConvertToDateInvalidDate => new List<SolrDocument>
        {
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "10001"),
                    new DocumentField(SearchIndex.SpecialFeatures, new []
                    {
                        "LAW_HISTORY|fq={!simple qf=ParlDossierNumber v=\"27920 32040\"}"
                    }),
                    new DocumentField(SearchIndex.SearchNumber, "2015/127228"),
                    new DocumentField(SearchIndex.LawId, "BWBR0037561"),
                    new DocumentField(SearchIndex.PrimaryTitle, "Regeling tarief notificatie medische hulpmiddelen"),
                    new DocumentField(SearchIndex.DateEnactment, new DateTime(2016, 01, 23, 00, 00, 00, DateTimeKind.Utc)),
                    new DocumentField(SearchIndex.DateWithdrawal, new DateTime(2017, 08, 23, 00, 00, 00, DateTimeKind.Utc)),
                    new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                    new DocumentField(SearchIndex.PublicationNumber, "Gmb. 2015, 127228"),
                    new DocumentField(SearchIndex.SearchNumber, "2015/127228"),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840/2015-03-03")
                }
            }
        };

        /// <summary>
        /// Gets the solr documents for version link without enactment date.
        /// </summary>
        /// <value>
        /// The solr documents for version link without enactment date.
        /// </value>
        private static ICollection<SolrDocument> SolrDocumentsForVersionLinkWithoutEnactmentDate => new List<SolrDocument>
        {
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "10001"),
                    new DocumentField(SearchIndex.SpecialFeatures, new []
                    {
                        "LAW_HISTORY|fq={!simple qf=ParlDossierNumber v=\"27920 32040\"}"
                    }),
                    new DocumentField(SearchIndex.SearchNumber, "2015/127228"),
                    new DocumentField(SearchIndex.LawId, "BWBR0037561"),
                    new DocumentField(SearchIndex.PrimaryTitle, "Regeling tarief notificatie medische hulpmiddelen"),
                    new DocumentField(SearchIndex.DateWithdrawal, new DateTime(2017, 08, 23, 00, 00, 00, DateTimeKind.Utc)),
                    new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                    new DocumentField(SearchIndex.PublicationNumber, "Gmb. 2015, 127228"),
                    new DocumentField(SearchIndex.SearchNumber, "2015/127228"),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840")
                }
            }
        };

        /// <summary>
        /// Gets the solr documents for law comment Behavior on not whole law document.
        /// </summary>
        /// <value>
        /// The solr documents for law comment Behavior on not whole law document.
        /// </value>
        private static ICollection<SolrDocument> SolrDocumentsForLawCommentBehaviorOnNotWholeLawDocument => new List<SolrDocument>
        {
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "10001"),
                    new DocumentField(SearchIndex.SpecialFeatures, new []
                    {
                        "LAW_REFERENCE|SearchNumbers"
                    }),
                    new DocumentField(SearchIndex.SearchNumbers, new[] {"2015/127228", "BWBR0005289/162"}),
                    new DocumentField(SearchIndex.LawId, "BWBR0037561"),
                    new DocumentField(SearchIndex.PrimaryTitle, "Regeling tarief notificatie medische hulpmiddelen"),
                    new DocumentField(SearchIndex.DateEnactment, new DateTime(2016, 01, 23, 00, 00, 00, DateTimeKind.Utc)),
                    new DocumentField(SearchIndex.DateWithdrawal, new DateTime(2017, 08, 23, 00, 00, 00, DateTimeKind.Utc)),
                    new DocumentField(SearchIndex.PublicationNumber, "Gmb. 2015, 127228"),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840")
                }
            }
        };


        /// <summary>
        /// Gets the documents with law reference special feature new.
        /// </summary>
        /// <value>
        /// The documents with law reference special feature new.
        /// </value>
        private static ICollection<SolrDocument> DocumentsWithLawReferenceSpecialFeature => new List<SolrDocument>
        {
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "10001"),
                    new DocumentField(SearchIndex.SpecialFeatures, new []
                    {
                        "MENTIONS|fq={!raw%20f=Text_Text_2}BWBR0010001/AANHEF",
                        "LAW_NAVIGATOR|link=https://navigator.nl/bwb/BWBR0010001?artikel=C00010001"
                    }),
                    new DocumentField(SearchIndex.SearchNumbers, new [] {"BWBR0041875/C36625231", "BWBR0041875/C36625232"})
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "10002"),
                    new DocumentField(SearchIndex.SpecialFeatures, new []
                    {
                        "ECLI|fq=SearchNumbers:ECLI\\:NL\\:CRVB\\:2016\\:10002",
                        "LAW_NAVIGATOR|link=https://navigator.nl/bwb/BWBR0010001?artikel=C00010001"
                    }),
                    new  DocumentField(SearchIndex.SearchNumbers, new [] {"BWBR0041875/C36625231", "BWBR0041875/C36625232"})
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "10003"),
                    new DocumentField(SearchIndex.SpecialFeatures, new []
                    {
                        "LAW_NAVIGATOR|link=https://navigator.nl/bwb/BWBR0041875?artikel=C36625231-4",
                        "LAW_REFERENCE|SearchNumbers"
                    }),
                    new DocumentField(SearchIndex.SearchNumbers, new [] {"10003/1", "10003/2"})
                }}
        };

        /// <summary>
        /// Gets the documents with special feature with all possible scenario for service call.
        /// </summary>
        /// <value>
        /// The documents with special feature with all possible scenario for service call.
        /// </value>
        private static ICollection<SolrDocument> DocumentsWithSpecialFeatureWithAllPossibleScenarioForServiceCall => new List<SolrDocument>
        {
            new SolrDocument
            {
                Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "10001"),
                            new DocumentField(SearchIndex.SpecialFeatures, new []
                            {
                                "LAW_NAVIGATOR|link=https://navigator.nl/bwb/BWBR0041875?artikel=C36625231-1",
                                "LAW_REFERENCE|SearchNumbers"
                            }),
                            new DocumentField(SearchIndex.SearchNumbers, new [] {"BWBR0041875/C36625231", "BWBR0041875/C36625232"})
                        }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "10002")
                        }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "10003"),
                            new DocumentField(SearchIndex.SpecialFeatures, new []
                            {
                                "LAW_NAVIGATOR|link=https://navigator.nl/bwb/BWBR0041875?artikel=C36625231-4",
                                "LAW_REFERENCE|Publisher"
                            }),
                            new DocumentField(SearchIndex.Publisher, "Kluwer")
                        }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "10004"),
                            new DocumentField(SearchIndex.SpecialFeatures, new []
                            {
                                "LAW_NAVIGATOR|link=https://navigator.nl/bwb/BWBR0041875?artikel=C36625231-4",
                                "LAW_REFERENCE|SearchNumbers"
                            }),
                            new DocumentField(SearchIndex.SearchNumbers, new [] {"10004/1", "10004/2"})
                        }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "10005"),
                            new DocumentField(SearchIndex.SpecialFeatures, new [] {
                                                  "LAW_NAVIGATOR|link=https://navigator.nl/bwb/BWBR0041875?artikel=C36625231-4",
                                                  "LAW_REFERENCE|SearchNumbers",
                                                  "LAW_RELATION|SearchNumbers"
                            }),
                            new DocumentField(SearchIndex.SearchNumbers, new [] {"10005/1", "10005/2"})
                        }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "10006"),
                            new DocumentField(SearchIndex.SpecialFeatures, new [] { "PARL_DOSSIER|ParlDossierNumber" }),
                            new DocumentField(SearchIndex.ParlDossierNumber, new [] {"33252", "33253"})
                        }
            }
        };

        /// <summary>
        /// Gets the special feature response for law reference only.
        /// </summary>
        /// <value>
        /// The special feature response for law reference only.
        /// </value>
        private static Dictionary<string, ICollection<SpecialFeatureReferenceResponse>> SpecialFeatureResponseForLawReferenceOnly => JsonConvert.DeserializeObject<Dictionary<string, ICollection<SpecialFeatureReferenceResponse>>>(Common.TestResourceHelper.GetFileData("SpecialFeatureLawReferenceOnly.json"));

        /// <summary>
        /// Gets the special feature response for law reference.
        /// </summary>
        /// <value>
        /// The special feature response for law reference.
        /// </value>
        private static Dictionary<string, ICollection<SpecialFeatureReferenceResponse>> SpecialFeatureResponseForLawReference => JsonConvert.DeserializeObject<Dictionary<string, ICollection<SpecialFeatureReferenceResponse>>>(Common.TestResourceHelper.GetFileData("SpecialFeatureLawReference.json"));

        /// <summary>
        /// Gets the special feature response for law reference with publisher.
        /// </summary>
        /// <value>
        /// The special feature response for law reference with publisher.
        /// </value>
        private static Dictionary<string, ICollection<SpecialFeatureReferenceResponse>> SpecialFeatureResponseForLawReferenceWithPublisher => JsonConvert.DeserializeObject<Dictionary<string, ICollection<SpecialFeatureReferenceResponse>>>(Common.TestResourceHelper.GetFileData("SpecialFeatureLawReferenceWithPublisher.json"));

        /// <summary>
        /// Gets the special feature response for law relation.
        /// </summary>
        /// <value>
        /// The special feature response for law relation.
        /// </value>
        private static Dictionary<string, ICollection<SpecialFeatureReferenceResponse>> SpecialFeatureResponseForLawRelation => JsonConvert.DeserializeObject<Dictionary<string, ICollection<SpecialFeatureReferenceResponse>>>(Common.TestResourceHelper.GetFileData("SpecialFeatureLawRelation.json"));

        /// <summary>
        /// Gets the special feature response for parliamentary dossier.
        /// </summary>
        /// <value>
        /// The special feature response for parliamentary dossier.
        /// </value>
        private static Dictionary<string, ICollection<SpecialFeatureReferenceResponse>> SpecialFeatureResponseForParliamentaryDossier => JsonConvert.DeserializeObject<Dictionary<string, ICollection<SpecialFeatureReferenceResponse>>>(Common.TestResourceHelper.GetFileData("SpecialFeatureParliamentaryDossier.json"));

        /// <summary>
        /// Gets the special feature law comment special feature with help of backend service call.
        /// </summary>
        /// <value>
        /// The special feature law comment reference.
        /// </value>
        private static Dictionary<string, ICollection<SpecialFeatureReferenceResponse>> SpecialFeatureLawCommentReference => JsonConvert.DeserializeObject<Dictionary<string, ICollection<SpecialFeatureReferenceResponse>>>(Common.TestResourceHelper.GetFileData("SpecialFeatureLawCommentReference.json"));

        #endregion
    }
}
