using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Profile;
using LI.BusinessLayer.Search.ScenarioSearch;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Search.ScenarioSearch
{
    /// <summary>
    /// Scenario search analyzer test class
    /// </summary>
    [TestClass]
    public class ScenarioSearchAnalyzerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IScenarioSearchAnalyzer _target;

        /// <summary>
        /// The mock special feature provider
        /// </summary>
        private Mock<ISpecialFeatureProvider> _mockSpecialFeatureProvider;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSpecialFeatureProvider = new Mock<ISpecialFeatureProvider>();
            _target = new ScenarioSearchAnalyzer(SubSiteCode.LegalIntelligence, _mockSpecialFeatureProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockSpecialFeatureProvider.SetupGet(x => x.SolrDocuments).Returns(new List<SolrDocument>());
        }

        /// <summary>
        /// The test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test analyze.
        /// Expectation: It should return scenario search result.
        /// </summary>
        [TestMethod]
        public void AnalyzeTest()
        {
            //Arrange
            _mockSpecialFeatureProvider.Setup(x => x.Reset());
            _mockSpecialFeatureProvider.Setup(x => x.GetSpecialFeatures()).Returns(new Dictionary<string, ICollection<SpecialFeatureLink>> { { "13399756", new List<SpecialFeatureLink> { new SpecialFeatureLink { Name = "LAW_HISTORY" } } } });
            GetPropertyData();
            _target.SearchText = "PG gw art. 1 recht";
            var queryTerms = new List<QueryTerm> { new QueryTerm { Id = ExtendedResultElement.Concept }, new QueryTerm { Id = ExtendedResultElement.DocumentReference }, new QueryTerm { Id = ExtendedResultElement.Word } };
            var conceptList1 = new List<Concept> { new Concept { Id = "ScenarioSearch/0", Term = "Parlementaire geschiedenis", Occur = "+" } };
            conceptList1[0].Positions.Add(new Position { Start = 0, End = 2 });
            var conceptList2 = new List<Concept> { new Concept { Id = "DocRef/2267", Term = "Grondwet artikel 1", Occur = "+" } };
            conceptList2[0].Positions.Add(new Position { Start = 3, End = 5 });
            conceptList2[0].Positions.Add(new Position { Start = 6, End = 9 });
            conceptList2[0].Positions.Add(new Position { Start = 11, End = 12 });
            var conceptList3 = new List<Concept> { new Concept { Term = "recht", Occur = "+" } };
            conceptList3[0].Positions.Add(new Position { Start = 13, End = 18 });
            queryTerms[0].Concepts.AddRange(conceptList1);
            queryTerms[1].Concepts.AddRange(conceptList2);
            queryTerms[1].Concepts.AddRange(conceptList3);

            //Act
            var actual = _target.Analyze(queryTerms, GetTopScenarios());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("LAW_HISTORY", actual.SpecialFeature);
            Assert.AreEqual("\"PG\" gw art. 1 recht", actual.ScenarioFeedbackText);
            Assert.AreEqual("recht", actual.RemainingSearchText);
        }

        /// <summary>
        /// Scenario: Test analyze with null.
        /// Expectation: It should return null.
        /// </summary>
        [TestMethod]
        public void AnalyzeWithNullTest()
        {
            //Act
            var actual = _target.Analyze(null, null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test analyze with no documentlink.
        /// Expectation: It should return null.
        /// </summary>
        [TestMethod]
        public void AnalyzeWithNoDocumentLinkTest()
        {
            //Arrange
            GetPropertyData();
            _target.SearchText = "pg gw";

            //Act
            var actual = _target.Analyze(GetQueryTerms(), GetTopScenarios());

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test analyze with no special feature.
        /// Expectation: It should return null.
        /// </summary>
        [TestMethod]
        public void AnalyzeWithNoSpecialFeatureTest()
        {
            //Arrange
            _mockSpecialFeatureProvider.Setup(x => x.Reset());
            _mockSpecialFeatureProvider.Setup(x => x.GetSpecialFeatures()).Returns((Dictionary<string, ICollection<SpecialFeatureLink>>)null);
            GetPropertyData();
            _target.SearchText = "pg gw";

            //Act
            var actual = _target.Analyze(GetQueryTerms(), GetTopScenarios());

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test analyze with invalid special feature.
        /// Expectation: It should return null.
        /// </summary>
        [TestMethod]
        public void AnalyzeWithInvalidSpecialFeatureTest()
        {
            //Arrange
            _mockSpecialFeatureProvider.Setup(x => x.Reset());
            _mockSpecialFeatureProvider.Setup(x => x.GetSpecialFeatures()).Returns(new Dictionary<string, ICollection<SpecialFeatureLink>> { { "13399756", new List<SpecialFeatureLink> { new SpecialFeatureLink { Name = SpecialFeatureLinkType.LawDelegated } } } });
            GetPropertyData();
            _target.SearchText = "pg gw";

            //Act
            var actual = _target.Analyze(GetQueryTerms(), GetTopScenarios());

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test IsValid method.
        /// Expectation: It should return true.
        /// </summary>
        [TestMethod]
        public void IsValidTest()
        {
            //Arrange
            GetPropertyData();
            _target.SearchText = "pg gw";
            var po = new PrivateObject(_target);

            //Act
            var actual = po.Invoke("IsValid", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsTrue((bool)actual);
        }

        /// <summary>
        /// Scenario: Test IsValid method for document null.
        /// Expectation: It should return false.
        /// </summary>
        [TestMethod]
        public void IsValidWithDocumentNullTest()
        {
            //Arrange
            GetPropertyData();
            _target.SearchText = "pg gw";
            _target.Document = null;
            var po = new PrivateObject(_target);

            //Act
            var actual = po.Invoke("IsValid", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsFalse((bool)actual);
        }

        /// <summary>
        /// Scenario: Test IsValid method for userId zero.
        /// Expectation: It should return false.
        /// </summary>
        [TestMethod]
        public void IsValidWithUserIdZeroTest()
        {
            //Arrange
            GetPropertyData();
            _target.SearchText = "pg gw";
            _target.UserId = 0;
            var po = new PrivateObject(_target);

            //Act
            var actual = po.Invoke("IsValid", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsFalse((bool)actual);
        }

        /// <summary>
        /// Scenario: Test IsValid method for companyId zero.
        /// Expectation: It should return false.
        /// </summary>
        [TestMethod]
        public void IsValidWithCompanyIdZeroTest()
        {
            //Arrange
            GetPropertyData();
            _target.SearchText = "pg gw";
            _target.CompanyId = 0;
            var po = new PrivateObject(_target);

            //Act
            var actual = po.Invoke("IsValid", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsFalse((bool)actual);
        }

        /// <summary>
        /// Scenario: Test IsValid method for search-text null.
        /// Expectation: It should return false.
        /// </summary>
        [TestMethod]
        public void IsValidWithSearchTextNullTest()
        {
            //Arrange
            GetPropertyData();
            _target.SearchText = null;
            var po = new PrivateObject(_target);

            //Act
            var actual = po.Invoke("IsValid", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsFalse((bool)actual);
        }

        /// <summary>
        /// Scenario: Test IsValid method for search-text empty.
        /// Expectation: It should return false.
        /// </summary>
        [TestMethod]
        public void IsValidWithSearchTextEmptyTest()
        {
            //Arrange
            GetPropertyData();
            _target.SearchText = string.Empty;
            var po = new PrivateObject(_target);

            //Act
            var actual = po.Invoke("IsValid", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsFalse((bool)actual);
        }

        /// <summary>
        /// Scenario: Test IsPreferredResult method.
        /// Expectation: It should return true.
        /// </summary>
        [TestMethod]
        public void IsPreferredResultTest()
        {
            //Arrange
            _target.Document = new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "13399756"),
                    new DocumentField(SearchIndex.SearchNumber, "BWBR0001840"),
                    new DocumentField(SearchIndex.TopResult, true, typeof (bool?))
                }
            };
            var po = new PrivateObject(_target);

            //Act
            var actual = po.Invoke("IsPreferredResult", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsTrue((bool)actual);
        }

        /// <summary>
        /// Scenario: Test IsPreferredResult method for not matched.
        /// Expectation: It should return false.
        /// </summary>
        [TestMethod]
        public void IsPreferredResultNotMatchedTest()
        {
            //Arrange
            _target.Document = new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "13399756"),
                    new DocumentField(SearchIndex.SearchNumber, "BWBR0001844")
                }
            };
            _target.TopResults.AddRange(new List<BusinessLayer.Search.Data.TopResult> { new BusinessLayer.Search.Data.TopResult("SearchNumber:BWBR0021505") { Id = "DocRef/23471" }, new BusinessLayer.Search.Data.TopResult("SearchNumber:BWBR0001840") { Id = "DocRef/45471" } });
            var po = new PrivateObject(_target);

            //Act
            var actual = po.Invoke("IsPreferredResult", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsFalse((bool)actual);
        }

        /// <summary>
        /// Scenario: Test IsPreferredResult method for null top results.
        /// Expectation: It should return false.
        /// </summary>
        [TestMethod]
        public void IsPreferredResultForNullTopResultTest()
        {
            //Arrange
            _target.Document = new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "13399756"),
                    new DocumentField(SearchIndex.SearchNumber, "BWBR0001844")
                }
            };
            var po = new PrivateObject(_target);

            //Act
            var actual = po.Invoke("IsPreferredResult", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsFalse((bool)actual);
        }

        /// <summary>
        /// Scenario: Test analyze with concept identified in between search text.
        /// Expectation: It should return scenario search result and feedback text as expected.
        /// </summary>
        [TestMethod]
        public void AnalyzeWithConceptInBetweenSearchTextTest()
        {
            //Arrange
            const string expectedSpecialFeatureLinkName = "LAW_HISTORY";
            const string expectedFeedbackText = "auteurswet \"geschiedenis\"";
            _mockSpecialFeatureProvider.Setup(x => x.Reset());
            _mockSpecialFeatureProvider.Setup(x => x.GetSpecialFeatures()).Returns(new Dictionary<string, ICollection<SpecialFeatureLink>> { { "13399756", new List<SpecialFeatureLink> { new SpecialFeatureLink { Name = "LAW_HISTORY" } } } });
            GetPropertyData();
            _target.SearchText = "auteurswet geschiedenis";

            //Act
            var actual = _target.Analyze(GetConceptsInBetweenSearchText(), GetTopScenarios());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedSpecialFeatureLinkName, actual.SpecialFeature);
            Assert.AreEqual(expectedFeedbackText, actual.ScenarioFeedbackText);
        }

        /// <summary>
        /// Scenario: Test analyze with concept identified in between search text.
        /// Expectation: It should return scenario search result and feedback text as expected.
        /// </summary>
        [TestMethod]
        public void AnalyzeWithConceptWhenConceptIdNullTest()
        {
            //Arrange
            const string expectedSpecialFeatureLinkName = "LAW_HISTORY";
            const string expectedFeedbackText = "auteurswet \"geschiedenis\"";
            _mockSpecialFeatureProvider.Setup(x => x.Reset());
            _mockSpecialFeatureProvider.Setup(x => x.GetSpecialFeatures()).Returns(new Dictionary<string, ICollection<SpecialFeatureLink>> { { "13399756", new List<SpecialFeatureLink> { new SpecialFeatureLink { Name = "LAW_HISTORY" } } } });
            GetPropertyData();
            _target.SearchText = "auteurswet geschiedenis";

            //Act
            var actual = _target.Analyze(GetConceptsWithNullId(), GetTopScenarios());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedSpecialFeatureLinkName, actual.SpecialFeature);
            Assert.AreEqual(expectedFeedbackText, actual.ScenarioFeedbackText);
        }

        /// <summary>
        /// Scenario: Test RemoveConcepts method.
        /// Expectation: It should be "recht".
        /// </summary>
        [TestMethod]
        public void RemoveConceptsTest()
        {
            //Arrange
            const string expectedText = "recht";
            var po = new PrivateType(typeof(ScenarioSearchAnalyzer));

            //Act
            var actual = po.InvokeStatic("RemoveConcepts", new object[] { "PG gw art. 1 recht", new List<Position> { new Position { Start = 0, End = 2 }, new Position { Start = 3, End = 5 }, new Position { Start = 6, End = 9 }, new Position { Start = 11, End = 12 } } }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expectedText, actual);
        }

        /// <summary>
        /// Scenario: Test RemoveConcepts method when other text at starting position.
        /// Expectation: It should be "recht".
        /// </summary>
        [TestMethod]
        public void RemoveConceptsWhenOtherTextAtStartingPositionTest()
        {
            //Arrange
            const string expectedText = "recht";
            var po = new PrivateType(typeof(ScenarioSearchAnalyzer));

            //Act
            var actual = po.InvokeStatic("RemoveConcepts", new object[] { "recht PG gw art. 1", new List<Position> { new Position { Start = 6, End = 8 }, new Position { Start = 9, End = 11 }, new Position { Start = 12, End = 15 }, new Position { Start = 17, End = 18 } } }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expectedText, actual);
        }

        /// <summary>
        /// Scenario: Test RemoveConcepts method when other text at middle position.
        /// Expectation: It should be "recht".
        /// </summary>
        [TestMethod]
        public void RemoveConceptsWhenOtherTextAtMiddlePositionTest()
        {
            //Arrange
            const string expectedText = "recht \"auto van\"";
            var po = new PrivateType(typeof(ScenarioSearchAnalyzer));

            //Act
            var actual = po.InvokeStatic("RemoveConcepts", new object[] { "PG recht \"auto van\" gw art. 1", new List<Position> { new Position { Start = 0, End = 2 }, new Position { Start = 20, End = 22 }, new Position { Start = 23, End = 26 }, new Position { Start = 28, End = 29 } } }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expectedText, actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the query terms.
        /// </summary>
        /// <returns>Returns query terms</returns>
        private static ICollection<QueryTerm> GetQueryTerms()
        {
            var queryTerms = new List<QueryTerm> { new QueryTerm { Id = ExtendedResultElement.Concept }, new QueryTerm { Id = ExtendedResultElement.DocumentReference } };
            var conceptList1 = new List<Concept> { new Concept { Id = "ScenarioSearch/0", Term = "Parlementaire geschiedenis" } };
            conceptList1[0].Positions.Add(new Position { Start = 0, End = 2 });
            var conceptList2 = new List<Concept> { new Concept { Id = "DocRef/2267", Term = "Grondwet" } };
            conceptList2[0].Positions.Add(new Position { Start = 3, End = 5 });
            queryTerms[0].Concepts.AddRange(conceptList1);
            queryTerms[1].Concepts.AddRange(conceptList2);
            return queryTerms;
        }

        /// <summary>
        /// Gets the property data.
        /// </summary>
        private void GetPropertyData()
        {
            _target.Document = new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.LawId, "BWBR0001840"),
                    new DocumentField(SearchIndex.TitleText, "Grondwet artikel 1"),
                    new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 01, 23, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.DateWithdrawal, DateTime.SpecifyKind(new DateTime(2016, 08, 23, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                    new DocumentField(SearchIndex.Id, "13399756"),
                    new DocumentField(SearchIndex.SearchNumber, "BWBR0001840"),
                    new DocumentField(SearchIndex.TopResult, true, typeof (bool?))
                }
            };
            _target.UserId = 1;
            _target.CompanyId = 1;
            _target.TopResults.Add(new BusinessLayer.Search.Data.TopResult("SearchNumber:BWBR0001840") { Id = "DocRef/2267" });
        }

        /// <summary>
        /// Gets the concepts when concept identified in between search text.
        /// </summary>
        /// <returns>
        /// Returns concepts
        /// </returns>
        private static ICollection<QueryTerm> GetConceptsInBetweenSearchText()
        {
            var queryTerms = new List<QueryTerm> { new QueryTerm { Id = "concept" } };
            var concepts = new List<Concept> { new Concept { Id = "DocRef/11109", Term = "Auteurswet - BWBR0001886" }, new Concept { Id = "ScenarioSearch/0", Term = "Parlementaire geschiedenis" } };
            concepts[0].Positions.Add(new Position { Start = 0, End = 10 });
            concepts[1].Positions.Add(new Position { Start = 11, End = 23 });
            queryTerms[0].Concepts.AddRange(concepts);
            return queryTerms;
        }

        /// <summary>
        /// Gets the concepts with null identifier.
        /// </summary>
        /// <returns>
        /// Returns concepts
        /// </returns>
        private static ICollection<QueryTerm> GetConceptsWithNullId()
        {
            var queryTerms = new List<QueryTerm> { new QueryTerm { Id = "concept" } };
            var concepts = new List<Concept> { new Concept { Term = "Auteurswet - BWBR0001886" }, new Concept { Id = "ScenarioSearch/0", Term = "Parlementaire geschiedenis" } };
            concepts[0].Positions.Add(new Position { Start = 0, End = 10 });
            concepts[1].Positions.Add(new Position { Start = 11, End = 23 });
            queryTerms[0].Concepts.AddRange(concepts);
            return queryTerms;
        }

        /// <summary>
        /// Gets the top scenarios.
        /// </summary>
        /// <returns>Returns top scenarios</returns>
        private static ICollection<TopScenario> GetTopScenarios()
        {
            return new List<TopScenario>
            {
                new TopScenario
                {
                    Id = "ScenarioSearch/0",
                    Value = "Parlementaire geschiedenis",
                    Filter = "LAW_HISTORY",
                    Occur = "+"
                }
            };
        }

        #endregion
    }
}