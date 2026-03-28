using LI.BusinessLayer.Search.SpecialFeature;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search;
using LI.Core.Solr.Field;
using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Search.ScenarioSearch
{
    /// <summary>
    /// Scenario search analyzer class
    /// </summary>
    public class ScenarioSearchAnalyzer : BusinessBase, IScenarioSearchAnalyzer
    {
        #region Member variables
        
        /// <summary>
        /// The special feature provider
        /// </summary>
        private readonly ISpecialFeatureProvider _specialFeatureProvider;
        
        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioSearchAnalyzer" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="specialFeatureProvider">The special feature provider.</param>
        public ScenarioSearchAnalyzer(string subSiteCode, ISpecialFeatureProvider specialFeatureProvider)
        {
            _specialFeatureProvider = specialFeatureProvider;
            TopResults = new List<Data.TopResult>();
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the document.
        /// </summary>
        /// <value>
        /// The document.
        /// </value>
        public SolrDocument Document { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the top results.
        /// </summary>
        /// <value>
        /// The top results.
        /// </value>
        public ICollection<Data.TopResult> TopResults { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _specialFeatureProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _specialFeatureProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Analyzes the specified concepts.
        /// </summary>
        /// <param name="queryTerms">The query terms.</param>
        /// <param name="topScenarios">The top scenarios.</param>
        /// <returns>
        /// Returns scenario search details
        /// </returns>
        public Model.BusinessModel.Search.ScenarioSearch Analyze(ICollection<QueryTerm> queryTerms, ICollection<TopScenario> topScenarios)
        {
            if (queryTerms != null && queryTerms.Count > 0 && topScenarios !=null && topScenarios.Count > 0 && IsPreferredResult() && IsValid())
            {
                var concepts = queryTerms.Where(item => string.Equals("concept", item.Id, StringComparison.OrdinalIgnoreCase)).Select(item => item.Concepts).FirstOrDefault();
                if (concepts != null && concepts.Count > 0)
                {
                    const string pattern = "ScenarioSearch\\/[0-9]+$"; // pattern to identify and verify scenario search in concepts
                    var scenarioSearchConcept = concepts.Where(item => !string.IsNullOrWhiteSpace(item.Id) && Regex.IsMatch(item.Id, pattern, RegexOptions.None, TimeSpan.FromSeconds(60))).Select(item => item).FirstOrDefault();
                    var topScenario = topScenarios.First();
                    if (scenarioSearchConcept != null && !string.IsNullOrWhiteSpace(topScenario?.Filter))
                    {
                        return GetScenarioSearchDetails(queryTerms, topScenario, scenarioSearchConcept);
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the scenario search details.
        /// </summary>
        /// <param name="queryTerms">The query terms.</param>
        /// <param name="topScenario">The top scenario.</param>
        /// <param name="scenarioSearchConcept">The scenario search concept.</param>
        /// <returns>Return scenario search details</returns>
        private Model.BusinessModel.Search.ScenarioSearch GetScenarioSearchDetails(ICollection<QueryTerm> queryTerms, TopScenario topScenario, Concept scenarioSearchConcept)
        {
            var specialFeature = topScenario.Filter.Trim();
            if (HasSpecialFeature(specialFeature))
            {
                var scenarioSearchDetails = new Model.BusinessModel.Search.ScenarioSearch { SpecialFeature = specialFeature };
                if (scenarioSearchConcept.Positions != null && scenarioSearchConcept.Positions.Count > 0)
                {
                    var position = scenarioSearchConcept.Positions.First();
                    scenarioSearchDetails.ScenarioFeedbackText = GetFeedbackText(SearchText, position.Start, position.End);
                    scenarioSearchDetails.RemainingSearchText = GetRemainingSearchText(SearchText, position, queryTerms);
                }
                scenarioSearchDetails.DocumentId = Document.GetValue<string>(SearchIndex.Id);
                return scenarioSearchDetails;
            }
            return null;
        }

        /// <summary>
        /// Gets the remaining search text.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="position">The position.</param>
        /// <param name="queryTerms">The query terms.</param>
        /// <returns>Returns remaining search text</returns>
        private string GetRemainingSearchText(string searchText, Position position, ICollection<QueryTerm> queryTerms)
        {
            var positions = new List<Position> {position};
            if (TopResults != null && TopResults.Count > 0)
            {
                var topResult = TopResults.FirstOrDefault(t => !string.IsNullOrWhiteSpace(t.Id) && t.IsMatch(Document));
                if (topResult != null)
                {
                    var matchConcepts = queryTerms.Where(q => q.Concepts != null && q.Concepts.Count > 0).SelectMany(q => q.Concepts).Where(c => string.Equals(c.Id, topResult.Id, StringComparison.OrdinalIgnoreCase) && c.Positions != null && c.Positions.Count > 0).ToList();
                    positions.AddRange(matchConcepts.SelectMany(c => c.Positions));
                }
            }
            return RemoveConcepts(searchText, positions);
        }

        /// <summary>
        /// Removes the concepts.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="positions">The positions.</param>
        /// <returns>Returns cleaned text without specified concept.</returns>
        private static string RemoveConcepts(string searchText, ICollection<Position> positions)
        {
            var newSearchText = new StringBuilder(searchText);
            foreach (var position in positions)
            {
                if (position.Start < newSearchText.Length && position.ActualEnd < newSearchText.Length)
                {
                    for (var i = position.Start; i <= position.ActualEnd; i++)
                    {
                        newSearchText[i] = ' ';
                    }
                }
            }
            return SearchTextFormatter.RemoveSpecialCharacterWord(newSearchText.ToString()).Trim();
        }

        /// <summary>
        /// Gets the feedback text.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="start">The start.</param>
        /// <param name="end">The end.</param>
        /// <returns>
        /// Returns feedback text for normal search
        /// </returns>
        private static string GetFeedbackText(string searchText, int start, int end)
        {
            var value = searchText.Insert(start, "\"");
            return value.Insert(end + 1, "\"");
        }
        
        /// <summary>
        /// Determines whether the document has specified special feature.
        /// </summary>
        /// <param name="specialFeature">The special feature.</param>
        /// <returns>
        ///   <c>true</c> if document has special feature; otherwise, <c>false</c>.
        /// </returns>
        private bool HasSpecialFeature(string specialFeature)
        {
            _specialFeatureProvider.Reset();
            _specialFeatureProvider.LinkDisplayType = DocumentLinkDisplayType.All;
            _specialFeatureProvider.SolrDocuments.Add(Document);
            _specialFeatureProvider.UserId = UserId;
            var documentSpecialFeatures = _specialFeatureProvider.GetSpecialFeatures();
            if (documentSpecialFeatures != null && documentSpecialFeatures.Count > 0)
            {
                var documentId = Document.GetValue<string>(SearchIndex.Id);
                var specialFeatures = documentSpecialFeatures.HasItem() && documentSpecialFeatures.ContainsKey(documentId) ? documentSpecialFeatures[documentId] : null;
                return specialFeatures != null && specialFeatures.Any(x => string.Equals(x.Name, specialFeature, StringComparison.Ordinal));
            }
            return false;
        }

        /// <summary>
        /// Determines whether the specified call is valid or not.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if the specified call is valid; otherwise, <c>false</c>.
        /// </returns>
        private bool IsValid()
        {
            return Document != null && UserId > 0 && CompanyId > 0 && !string.IsNullOrWhiteSpace(SearchText);
        }

        /// <summary>
        /// Determines whether preferred result or not.
        /// </summary>
        /// <returns>
        ///  Returns true if preferred result otherwise false.
        /// </returns>
        private bool IsPreferredResult()
        {
            return Document != null && (Document.GetValue<bool?>(SearchIndex.TopResult) ?? false);
        }

        #endregion
    }
}
