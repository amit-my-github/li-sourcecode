using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Search.Spellcheck
{
    /// <summary>
    /// Suggestion provider class
    /// </summary>
    public class SuggestionProvider : BusinessBase, ISuggestionProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SuggestionProvider"/> class.
        /// </summary>
        public SuggestionProvider(string subSiteCode, ISolrSearcher solrSearcher)
        {
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the suggestions.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns suggestions for search text
        /// </returns>
        public Model.BusinessModel.Search.SpellcheckResult GetSuggestions(string searchText)
        {
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { Language = UiCultureCode }, SubSiteCode);
                var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    Spellchecking = new SpellcheckParameters { Query = searchText },
                    Start = 0,
                    Rows = 0,
                    ExtraParams = new List<KeyValuePair<string, string>>()
                };
                if (queryConstructor.SpellcheckParameters != null && queryConstructor.SpellcheckParameters.Count > 0)
                {
                    queryBuilder.ExtraParams.AddRange(queryConstructor.SpellcheckParameters);
                }
                queryBuilder.ParseQueryString(SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty));
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSpellcheckUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                return ParseResult(result, searchText, IsExtendedResultsEnabled(queryConstructor.SpellcheckParameters));
            }
            return null;
        }

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="isExtendedResult">if set to <c>true</c> [is extended result].</param>
        /// <returns>
        /// Returns suggestions
        /// </returns>
        private Model.BusinessModel.Search.SpellcheckResult ParseResult(SolrResult result, string searchText, bool isExtendedResult)
        {
            Model.BusinessModel.Search.SpellcheckResult spellcheckResult = null;
            if (result?.Spellcheck != null && result.Spellcheck.SpellcheckSuggestions.HasItem() && isExtendedResult)
            {
                spellcheckResult = HighlightSuggestedTerms(searchText, result.Spellcheck.SpellcheckSuggestions);
            }
            else if (result?.Spellcheck != null && result.Spellcheck.Collations.HasItem())
            {
                spellcheckResult = HighlightSuggestedTermsFromCollation(searchText, result.Spellcheck.Collations.FirstOrDefault());
            }
            return spellcheckResult;
        }

        /// <summary>
        /// Highlights the suggested terms.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="suggestions">The suggestions.</param>
        /// <returns>
        /// Returns spellcheck result
        /// </returns>
        private Model.BusinessModel.Search.SpellcheckResult HighlightSuggestedTerms(string searchText, ICollection<SpellcheckSuggestion> suggestions)
        {
            var suggestionsMapping = GetSuggestionsMapping(suggestions);
            var outputText = searchText.Trim();
            var finalResultText = searchText.Trim();
            var searchTextForSpellCheck = Regex.Split(searchText.Trim(), "[^\\p{L}0-9\\.]+", RegexOptions.None, TimeSpan.FromSeconds(60));
            if (suggestionsMapping.HasItem())
            {
                foreach (var word in searchTextForSpellCheck)
                {
                    if (suggestionsMapping.ContainsKey(word))
                    {
                        finalResultText = finalResultText.Replace(word, suggestionsMapping[word]);
                        outputText = outputText.Replace(word, string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", SpellcheckHighlight.StartTag, suggestionsMapping[word], SpellcheckHighlight.EndTag));
                    }
                }
                if (!string.Equals(searchText.Trim(), outputText, StringComparison.OrdinalIgnoreCase))
                {
                    return new Model.BusinessModel.Search.SpellcheckResult
                    {
                        DisplayText = outputText,
                        ReplaceText = finalResultText
                    };
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the suggestions mapping.
        /// </summary>
        /// <param name="suggestions">The suggestions.</param>
        /// <returns>
        /// Returns suggestion mapping
        /// </returns>
        private Dictionary<string, string> GetSuggestionsMapping(IEnumerable<SpellcheckSuggestion> suggestions)
        {
            var suggestionsMapping = new Dictionary<string, string>();
            var spellcheckMaxWordFrequency = SearchConfigurationManager.GetKey(SearchParameter.SpellcheckMaxWordFrequency, SubSiteCode, -1);
            var spellcheckMinAlternateFrequency = SearchConfigurationManager.GetKey(SearchParameter.SpellcheckMinAlternateFrequency, SubSiteCode, 0);
            foreach (var suggestion in suggestions)
            {
                if (spellcheckMaxWordFrequency != -1 && suggestion.Frequency > spellcheckMaxWordFrequency)
                {
                    continue;
                }
                if (suggestion.Suggestions.HasItem())
                {
                    foreach (var suggestedWord in suggestion.Suggestions)
                    {
                        if (suggestedWord.Frequency > spellcheckMinAlternateFrequency && !suggestionsMapping.ContainsKey(suggestion.QueryTerm))
                        {
                            suggestionsMapping.Add(suggestion.QueryTerm, suggestedWord.Word);
                            break;
                        }
                    }
                }
            }
            return suggestionsMapping.HasItem() ? suggestionsMapping : new Dictionary<string, string>();
        }

        /// <summary>
        /// Highlights the suggested terms from collation.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="resultText">The result text.</param>
        /// <returns>
        /// Returns spellcheck result
        /// </returns>
        private static Model.BusinessModel.Search.SpellcheckResult HighlightSuggestedTermsFromCollation(string searchText, string resultText)
        {
            if (!string.IsNullOrWhiteSpace(searchText) && !string.IsNullOrWhiteSpace(resultText))
            {
                var suggestionsMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                var freeSearchTexts = searchText.Split(" ".ToCharArray());
                var resultTexts = resultText.Split(" ".ToCharArray());
                if (freeSearchTexts.Length > 0 && resultTexts.Length > 0 && freeSearchTexts.Length == resultTexts.Length)
                {
                    for (var index = 0; index <= freeSearchTexts.Length - 1; index++)
                    {
                        if (!string.IsNullOrWhiteSpace(freeSearchTexts[index]) && !suggestionsMapping.ContainsKey(freeSearchTexts[index].Trim()))
                        {
                            suggestionsMapping.Add(freeSearchTexts[index].Trim(), resultTexts[index].Trim());
                        }
                    }
                }

                if (suggestionsMapping.HasItem())
                {
                    var outputText = searchText.Trim();
                    var finalResultText = searchText.Trim();
                    foreach (var key in suggestionsMapping.Keys.Where(key => !string.Equals(key.Trim(), suggestionsMapping[key].Trim(), StringComparison.OrdinalIgnoreCase)))
                    {
                        finalResultText = finalResultText.Replace(key, suggestionsMapping[key]);
                        outputText = outputText.Replace(key, string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", SpellcheckHighlight.StartTag, suggestionsMapping[key], SpellcheckHighlight.EndTag));
                    }
                    return new Model.BusinessModel.Search.SpellcheckResult
                    {
                        DisplayText = outputText,
                        ReplaceText = finalResultText
                    };
                }
            }
            return null;
        }

        /// <summary>
        /// Determines whether extended results enabled or not.
        /// </summary>
        /// <param name="parameters">The parameters.</param>
        /// <returns>
        /// Returns true if extended results enabled otherwise false.
        /// </returns>
        private static bool IsExtendedResultsEnabled(ICollection<KeyValuePair<string, string>> parameters)
        {
            return parameters.Where(x => string.Equals(x.Key, "spellcheck.extendedResults", StringComparison.Ordinal)).Select(x => string.Equals(x.Value, "true", StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
        }

        #endregion
    }
}