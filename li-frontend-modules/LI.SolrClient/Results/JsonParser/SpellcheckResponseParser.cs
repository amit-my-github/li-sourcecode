using LI.SolrClient.Schema;
using Newtonsoft.Json.Linq;
using System;

namespace LI.SolrClient.Results.JsonParser
{
    /// <summary>
    /// Spellcheck response parser class
    /// </summary>
    public class SpellcheckResponseParser : ISolrResponseParser
    {
        #region Methods

        /// <summary>
        /// Parses the specified response.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="schema">The schema.</param>
        /// <param name="result">The result.</param>
        public void Parse(JObject response, SolrSchema schema, SolrResult result)
        {
            if (response != null && result != null)
            {
                var spellcheck = Parse(response);
                if (spellcheck != null)
                {
                    result.Spellcheck = spellcheck;
                }
            }
        }

        /// <summary>
        /// Parses the specified response.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <returns>Returns spell check result</returns>
        private static SpellcheckResult Parse(JObject response)
        {
            var spellcheckNode = response.SelectToken("spellcheck");
            if (spellcheckNode == null)
                return null;
            var suggestionsNode = spellcheckNode.SelectToken("suggestions");
            var spellcheckResult = new SpellcheckResult();

            foreach (var suggestionNode in suggestionsNode.Children())
            {
                var nodeValue = suggestionNode.First.Value<string>();
                if (!string.IsNullOrWhiteSpace(nodeValue) && suggestionNode.First.Next.GetType() == typeof(JObject))
                {
                    var suggestionItem = suggestionNode.First.Next;
                    var spellcheckSuggestion = new SpellcheckSuggestion
                    {
                        QueryTerm = nodeValue,
                        NumberFound = suggestionItem.Value<int>("numFound"),
                        StartOffset = suggestionItem.Value<int>("startOffset"),
                        EndOffset = suggestionItem.Value<int>("endOffset"),
                        Frequency = suggestionItem.Value<int?>("origFreq"),
                    };
                    var suggestions = suggestionItem.SelectToken("suggestion");
                    if (suggestions != null)
                    {
                        foreach (var suggestion in suggestions.Children())
                        {
                            if (suggestion.GetType() == typeof(JObject))
                            {
                                spellcheckSuggestion.Suggestions.Add(new Suggestion
                                {
                                    Word = suggestion.Value<string>("word"),
                                    Frequency = suggestion.Value<int?>("freq")
                                });
                            }
                            else if (suggestion.GetType() == typeof(JValue))
                            {
                                spellcheckSuggestion.Suggestions.Add(new Suggestion
                                {
                                    Word = suggestion.Value<string>()
                                });
                            }
                        }
                    }
                    spellcheckResult.SpellcheckSuggestions.Add(spellcheckSuggestion);
                }
            }
            var collationsNode = spellcheckNode.SelectToken("collations");
            if (collationsNode != null)
            {
                foreach (var collationNode in collationsNode.Children())
                {
                    var nodeValue = collationNode.First.Value<string>();
                    if (!string.IsNullOrWhiteSpace(nodeValue) && string.Equals(nodeValue, "collation", StringComparison.OrdinalIgnoreCase) && collationNode.First.Next.GetType() == typeof(JValue))
                    {
                        spellcheckResult.Collations.Add(collationNode.First.Next.Value<string>());
                    }
                } 
            }
            return spellcheckResult;
        }

        #endregion
    }
}
