using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Search.Spellcheck;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Spellcheck
{
    /// <summary>
    /// Suggestion provider test class
    /// </summary>
    [TestClass]
    public class SuggestionProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISuggestionProvider _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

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
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new SuggestionProvider(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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
        /// Scenario: Test get suggestions with empty searchtext.
        /// Expectation: It should return null.
        /// </summary>
        [TestMethod]
        public void GetSuggestionsEmptySearchTextTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());

            //Act
            var actual = _target.GetSuggestions(string.Empty);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test get suggestions with empty spellcheck parameters.
        /// Expectation: It should return null.
        /// </summary>
        [TestMethod]
        public void GetSuggestionsEmptySpellcheckParametersTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());

            //Act
            var actual = _target.GetSuggestions("recth *fiits* indaa");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test get suggestions.
        /// Expectation: It should return suggestions from solr.
        /// </summary>
        [TestMethod]
        public void GetSuggestionsTest()
        {
            //Arrange
            var result = new SolrResult
            {
                Spellcheck = new SpellcheckResult()
            };
            result.Spellcheck.SpellcheckSuggestions.AddRange(new List<SpellcheckSuggestion>
            {
                new SpellcheckSuggestion
                {
                    Frequency = 0,
                    NumberFound = 3,
                    QueryTerm = "recth",
                    StartOffset = 0,
                    EndOffset = 5
                },
                new SpellcheckSuggestion
                {
                    Frequency = 1,
                    NumberFound = 3,
                    QueryTerm = "fiits",
                    StartOffset = 7,
                    EndOffset = 12
                },
                new SpellcheckSuggestion
                {
                    Frequency = 2,
                    NumberFound = 3,
                    QueryTerm = "indaa",
                    StartOffset = 14,
                    EndOffset = 19
                }
            });
            result.Spellcheck.SpellcheckSuggestions.ElementAt(0).Suggestions.AddRange(new List<SolrClient.Results.Suggestion>
            {
                new SolrClient.Results.Suggestion {Frequency = 1, Word = "rrecth"},
                new SolrClient.Results.Suggestion {Frequency = 1000, Word = "rech"},
                new SolrClient.Results.Suggestion {Frequency = 75, Word = "recht"}
            });
            result.Spellcheck.SpellcheckSuggestions.ElementAt(1).Suggestions.AddRange(new List<SolrClient.Results.Suggestion>
            {
                new SolrClient.Results.Suggestion {Frequency = 2673, Word = "faits"},
                new SolrClient.Results.Suggestion {Frequency = 1745, Word = "fits"},
                new SolrClient.Results.Suggestion {Frequency = 75, Word = "flits"}
            });
            result.Spellcheck.SpellcheckSuggestions.ElementAt(2).Suggestions.AddRange(new List<SolrClient.Results.Suggestion>
            {
                new SolrClient.Results.Suggestion {Frequency = 9774, Word = "india"},
                new SolrClient.Results.Suggestion {Frequency = 695, Word = "indat"},
                new SolrClient.Results.Suggestion {Frequency = 75, Word = "indra"}
            });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(result);
            const string expectedDisplayText = "@START@rech@END@ *@START@faits@END@* @START@india@END@";
            const string expectedReplaceText = "rech *faits* india";

            //Act
            var actual = _target.GetSuggestions("recth *fiits* indaa");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedDisplayText, actual.DisplayText);
            Assert.AreEqual(expectedReplaceText, actual.ReplaceText);
        }

        /// <summary>
        /// Scenario: Test get suggestions with no suggestions for specific terms.
        /// Expectation: It should return suggestions from solr and the terms with no suggestion should not highlight.
        /// </summary>
        [TestMethod]
        public void GetSuggestionsWithNoSuggestionsTest()
        {
            //Arrange
            var result = new SolrResult
            {
                Spellcheck = new SpellcheckResult()
            };
            result.Spellcheck.SpellcheckSuggestions.AddRange(new List<SpellcheckSuggestion>
            {
                new SpellcheckSuggestion
                {
                    Frequency = 0,
                    NumberFound = 3,
                    QueryTerm = "recth",
                    StartOffset = 0,
                    EndOffset = 5
                },
                new SpellcheckSuggestion
                {
                    Frequency = 1,
                    NumberFound = 3,
                    QueryTerm = "fiits",
                    StartOffset = 7,
                    EndOffset = 12
                },
                new SpellcheckSuggestion
                {
                    Frequency = 2,
                    NumberFound = 3,
                    QueryTerm = "indaa",
                    StartOffset = 14,
                    EndOffset = 19
                }
            });
            result.Spellcheck.SpellcheckSuggestions.ElementAt(1).Suggestions.AddRange(new List<SolrClient.Results.Suggestion>
            {
                new SolrClient.Results.Suggestion {Frequency = 2673, Word = "faits"},
                new SolrClient.Results.Suggestion {Frequency = 1745, Word = "fits"},
                new SolrClient.Results.Suggestion {Frequency = 75, Word = "flits"}
            });
            result.Spellcheck.SpellcheckSuggestions.ElementAt(2).Suggestions.AddRange(new List<SolrClient.Results.Suggestion>
            {
                new SolrClient.Results.Suggestion {Frequency = 9774, Word = "india"},
                new SolrClient.Results.Suggestion {Frequency = 695, Word = "indat"},
                new SolrClient.Results.Suggestion {Frequency = 75, Word = "indra"}
            });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(result);
            const string expectedDisplayText = "recth *@START@faits@END@* @START@india@END@";
            const string expectedReplaceText = "recth *faits* india";

            //Act
            var actual = _target.GetSuggestions("recth *fiits* indaa");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedDisplayText, actual.DisplayText);
            Assert.AreEqual(expectedReplaceText, actual.ReplaceText);
        }

        /// <summary>
        /// Scenario: Test get suggestions with validation for frequency of words.
        /// Expectation: It should return suggestions from solr and specific terms should not highlight as per frequency validation.
        /// </summary>
        [TestMethod]
        public void GetSuggestionsValidateFrequencyTest()
        {
            //Arrange
            var result = new SolrResult
            {
                Spellcheck = new SpellcheckResult()
            };
            result.Spellcheck.SpellcheckSuggestions.AddRange(new List<SpellcheckSuggestion>
            {
                new SpellcheckSuggestion
                {
                    Frequency = 10,
                    NumberFound = 3,
                    QueryTerm = "recth",
                    StartOffset = 0,
                    EndOffset = 5
                },
                new SpellcheckSuggestion
                {
                    Frequency = 1,
                    NumberFound = 3,
                    QueryTerm = "fiits",
                    StartOffset = 7,
                    EndOffset = 12
                },
                new SpellcheckSuggestion
                {
                    Frequency = 2,
                    NumberFound = 3,
                    QueryTerm = "indaa",
                    StartOffset = 14,
                    EndOffset = 19
                }
            });
            result.Spellcheck.SpellcheckSuggestions.ElementAt(0).Suggestions.AddRange(new List<SolrClient.Results.Suggestion>
            {
                new SolrClient.Results.Suggestion {Frequency = 1, Word = "rrecth"},
                new SolrClient.Results.Suggestion {Frequency = 1000, Word = "rech"},
                new SolrClient.Results.Suggestion {Frequency = 75, Word = "recht"}
            });
            result.Spellcheck.SpellcheckSuggestions.ElementAt(1).Suggestions.AddRange(new List<SolrClient.Results.Suggestion>
            {
                new SolrClient.Results.Suggestion {Frequency = 10, Word = "faits"},
                new SolrClient.Results.Suggestion {Frequency = 20, Word = "fits"},
                new SolrClient.Results.Suggestion {Frequency = 30, Word = "flits"}
            });
            result.Spellcheck.SpellcheckSuggestions.ElementAt(2).Suggestions.AddRange(new List<SolrClient.Results.Suggestion>
            {
                new SolrClient.Results.Suggestion {Frequency = 9774, Word = "india"},
                new SolrClient.Results.Suggestion {Frequency = 695, Word = "indat"},
                new SolrClient.Results.Suggestion {Frequency = 75, Word = "indra"}
            });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(result);
            const string expectedDisplayText = "recth *fiits* @START@india@END@";
            const string expectedReplaceText = "recth *fiits* india";

            //Act
            var actual = _target.GetSuggestions("recth *fiits* indaa");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedDisplayText, actual.DisplayText);
            Assert.AreEqual(expectedReplaceText, actual.ReplaceText);
        }

        /// <summary>
        /// Scenario: Test get suggestions null.
        /// Expectation: It should return null.
        /// </summary>
        [TestMethod]
        public void GetSuggestionsNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var actual = _target.GetSuggestions("recth *fiits* indaa");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test get suggestions from collation.
        /// Expectation: It should return suggestions from collations list.
        /// </summary>
        [TestMethod]
        public void GetSuggestionsFromCollationTest()
        {
            //Arrange
            var result = new SolrResult
            {
                Spellcheck = new SpellcheckResult()
            };
            result.Spellcheck.Collations.AddRange(new List<string> { "rech *faits* india", "recht *faits* india" });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(result);
            var queryConstructor = new QueryConstructor { Query = "_query_:\"{!lithes v=$userQuery qf=$queryFields boost=0.0}\"" };
            queryConstructor.SpellcheckParameters.Add(new KeyValuePair<string, string>("spellcheck.extendedResults", "false"));
            MockSearchConfigurationManager.Setup(x => x.GetQueryConstructor(It.IsAny<ApplicationParameter>(), It.IsAny<string>())).Returns(queryConstructor);
            const string expectedDisplayText = "@START@rech@END@ @START@*faits*@END@ @START@india@END@";
            const string expectedReplaceText = "rech *faits* india";

            //Act
            var actual = _target.GetSuggestions("recth *fiits* indaa");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedDisplayText, actual.DisplayText);
            Assert.AreEqual(expectedReplaceText, actual.ReplaceText);
        }

        /// <summary>
        /// Scenario: Test get suggestions when no collations.
        /// Expectation: It should return null.
        /// </summary>
        [TestMethod]
        public void GetSuggestionsWhenNoCollationsTest()
        {
            //Arrange
            var result = new SolrResult
            {
                Spellcheck = new SpellcheckResult()
            };
            result.Spellcheck.Collations.AddRange(new List<string> { "" });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(result);

            //Act
            var actual = _target.GetSuggestions("recth *fiits* indaa");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test get suggestions when suggestion is invalid.
        /// Expectation: It should return null.
        /// </summary>
        [TestMethod]
        public void GetSuggestionsInvalidForSuggestionTest()
        {
            //Arrange
            var result = new SolrResult
            {
                Spellcheck = new SpellcheckResult()
            };
            result.Spellcheck.SpellcheckSuggestions.AddRange(new List<SpellcheckSuggestion>
            {
                new SpellcheckSuggestion
                {
                    Frequency = 0,
                    NumberFound = 3,
                    QueryTerm = "recth",
                    StartOffset = 0,
                    EndOffset = 5
                }
            });
            result.Spellcheck.SpellcheckSuggestions.ElementAt(0).Suggestions.AddRange(new List<SolrClient.Results.Suggestion>
            {
                new SolrClient.Results.Suggestion {Frequency = 1, Word = "rrecth"}
            });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(result);

            //Act
            var actual = _target.GetSuggestions("recth");

            //Assert
            Assert.IsNull(actual);
        }

        #endregion
    }
}