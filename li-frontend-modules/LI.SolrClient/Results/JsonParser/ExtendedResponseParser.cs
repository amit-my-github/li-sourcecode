using LI.SolrClient.Exceptions;
using LI.SolrClient.Extensions;
using LI.SolrClient.Schema;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;

namespace LI.SolrClient.Results.JsonParser
{
    /// <summary>
    /// Extended response parser class
    /// </summary>
    public class ExtendedResponseParser : ISolrResponseParser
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
            if (result == null) return;
            var extendedResult = Parse(response);
            if (extendedResult != null)
            {
                result.ExtendedResult = extendedResult;
            }
        }

        /// <summary>
        /// Parses the specified response.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <returns>Returns extended result.</returns>
        private static ExtendedResult Parse(JToken response)
        {
            var responseHeader = response.SelectToken("responseHeader");
            var ext = responseHeader?.Value<JArray>("li.ext");
            if (ext == null || !ext.HasValues)
            {
                return null;
            }
            var extendedResult = new ExtendedResult();
            foreach (var content in ext.Children<JToken>())
            {
                if (content.Count() < 2)
                {
                    throw new SolrClientParseException("Data should be in key value pair.", ext.ToString(Formatting.None));
                }
                if (content[0].IsNullOrEmpty())
                {
                    throw new SolrClientParseException("Key should not be null", ext.ToString(Formatting.None));
                }
                var key = ((JValue)content[0]).Value.ToString();
                switch (key)
                {
                    case "li.queryterms":
                        ParseQueryTerms(extendedResult, content[1]);
                        break;
                    case "li.topresults":
                        ParseTopResults(extendedResult, content[1]);
                        break;
                    case "li.autofilters":
                        ParseAutoFilters(extendedResult, content[1]);
                        break;
                    case "li.powerfilters":
                        ParsePowerFilters(extendedResult, content[1]);
                        break;
                    case "li.topscenarios":
                        ParseTopScenarios(extendedResult, content[1]);
                        break;
                }
            }

            return extendedResult;
        }

        /// <summary>
        /// Parses the query terms.
        /// </summary>
        /// <param name="extendedResult">The extended result.</param>
        /// <param name="queryTerms">The query terms.</param>
        private static void ParseQueryTerms(ExtendedResult extendedResult, JToken queryTerms)
        {
            extendedResult.QueryTerms.Clear();
            foreach (var content in queryTerms.Children<JToken>())
            {
                if (content.Count() < 2)
                {
                    throw new SolrClientParseException("Data should be in key value pair.", queryTerms.ToString(Formatting.None));
                }
                if (content[0].IsNullOrEmpty() || content[1].IsNullOrEmpty())
                {
                    throw new SolrClientParseException("Key or Value should not be null", queryTerms.ToString(Formatting.None));
                }
                var queryTerm = new QueryTerm
                {
                    Id = ((JValue)content[0]).Value.ToString()
                };
                ParseConcepts(queryTerm, content[1]);
                extendedResult.QueryTerms.Add(queryTerm);
            }
        }

        /// <summary>
        /// Parses the power filters.
        /// </summary>
        /// <param name="extendedResult">The extended result.</param>
        /// <param name="powerFilters">The power filters.</param>
        private static void ParsePowerFilters(ExtendedResult extendedResult, JToken powerFilters)
        {
            extendedResult.PowerFilters.Clear();
            foreach (var content in powerFilters.Children<JArray>())
            {
                var childs = content.Children<JToken>();
                if (childs.Count() <= 1) continue;
                var powerFilter = new PowerFilter();
                var index = 0;
                foreach (var child in childs)
                {
                    if (child.Count() > 1)
                    {
                        if (child[0].IsNullOrEmpty() || child[1].IsNullOrEmpty())
                        {
                            throw new SolrClientParseException("Key or Value should not be null", powerFilters.ToString(Formatting.None));
                        }
                        switch (index)
                        {
                            case 0:
                                powerFilter.Id = ((JValue)child[0]).Value.ToString();
                                powerFilter.Value = ((JValue)child[1]).Value.ToString();
                                break;
                            default:
                                if (string.Equals(((JValue)child[0]).Value.ToString(), "filter", StringComparison.OrdinalIgnoreCase))
                                {
                                    powerFilter.Filter = ((JValue)child[1]).Value.ToString();
                                }
                                if (string.Equals(((JValue)child[0]).Value.ToString(), "occur", StringComparison.OrdinalIgnoreCase))
                                {
                                    powerFilter.Occur = ((JValue)child[1]).Value.ToString();
                                }
                                break;
                        }
                    }
                    index++;
                }
                extendedResult.PowerFilters.Add(powerFilter);
            }
        }

        /// <summary>
        /// Parses the automatic filters.
        /// </summary>
        /// <param name="extendedResult">The extended result.</param>
        /// <param name="autoFilters">The automatic filters.</param>
        private static void ParseAutoFilters(ExtendedResult extendedResult, JToken autoFilters)
        {
            extendedResult.AutoFilters.Clear();
            foreach (var content in autoFilters.Children<JArray>())
            {
                var childs = content.Children<JToken>();
                if (childs.Count() <= 1) continue;
                var autoResult = new AutoFilter();
                var index = 0;
                foreach (var child in childs)
                {
                    if (child.Count() > 1)
                    {
                        if (child[0].IsNullOrEmpty() || child[1].IsNullOrEmpty())
                        {
                            throw new SolrClientParseException("Key or Value should not be null", autoFilters.ToString(Formatting.None));
                        }
                        switch (index)
                        {
                            case 0:
                                autoResult.Id = ((JValue)child[0]).Value.ToString();
                                autoResult.Value = ((JValue)child[1]).Value.ToString();
                                break;
                            default:
                                if (string.Equals(((JValue)child[0]).Value.ToString(), "filter", StringComparison.OrdinalIgnoreCase))
                                {
                                    autoResult.Filter = ((JValue)child[1]).Value.ToString();
                                }
                                if (string.Equals(((JValue)child[0]).Value.ToString(), "occur", StringComparison.OrdinalIgnoreCase))
                                {
                                    autoResult.Occur = ((JValue)child[1]).Value.ToString();
                                }
                                break;
                        }
                    }
                    index++;
                }
                extendedResult.AutoFilters.Add(autoResult);
            }
        }

        /// <summary>
        /// Parses the top results.
        /// </summary>
        /// <param name="extendedResult">The extended result.</param>
        /// <param name="topResults">The top results.</param>
        private static void ParseTopResults(ExtendedResult extendedResult, JToken topResults)
        {
            extendedResult.TopResults.Clear();
            foreach (var content in topResults.Children<JArray>())
            {
                var childs = content.Children<JToken>();
                if (childs.Count() <= 1) continue;
                var topResult = new TopResult();
                var index = 0;
                foreach (var child in childs)
                {
                    if (child.Count() > 1)
                    {
                        if (child[0].IsNullOrEmpty() || child[1].IsNullOrEmpty())
                        {
                            throw new SolrClientParseException("Key or Value should not be null", topResults.ToString(Formatting.None));
                        }
                        switch (index)
                        {
                            case 0:
                                topResult.Id = ((JValue)child[0]).Value.ToString();
                                topResult.Value = ((JValue)child[1]).Value.ToString();
                                break;
                            default:
                                if (string.Equals(((JValue)child[0]).Value.ToString(), "filter", StringComparison.OrdinalIgnoreCase))
                                {
                                    topResult.Filter = ((JValue)child[1]).Value.ToString();
                                }
                                break;
                        }
                    }
                    index++;
                }
                extendedResult.TopResults.Add(topResult);
            }
        }

        /// <summary>
        /// Parses the top scenarios.
        /// </summary>
        /// <param name="extendedResult">The extended result.</param>
        /// <param name="topScenarios">The top scenarios.</param>
        /// <exception cref="SolrClientParseException">Key or Value should not be null</exception>
        private static void ParseTopScenarios(ExtendedResult extendedResult, JToken topScenarios)
        {
            extendedResult.TopScenarios.Clear();
            foreach (var content in topScenarios.Children<JArray>())
            {
                var childs = content.Children<JToken>();
                if (childs.Count() <= 1) continue;
                var topScenario = new TopScenario();
                var index = 0;
                foreach (var child in childs)
                {
                    if (child.Count() > 1)
                    {
                        if (child[0].IsNullOrEmpty() || child[1].IsNullOrEmpty())
                        {
                            throw new SolrClientParseException("Key or Value should not be null", topScenarios.ToString(Formatting.None));
                        }
                        switch (index)
                        {
                            case 0:
                                topScenario.Id = ((JValue)child[0]).Value.ToString();
                                topScenario.Value = ((JValue)child[1]).Value.ToString();
                                break;
                            default:
                                if (string.Equals(((JValue)child[0]).Value.ToString(), "filter", StringComparison.OrdinalIgnoreCase))
                                {
                                    topScenario.Filter = ((JValue)child[1]).Value.ToString();
                                }
                                if (string.Equals(((JValue)child[0]).Value.ToString(), "occur", StringComparison.OrdinalIgnoreCase))
                                {
                                    topScenario.Occur = ((JValue)child[1]).Value.ToString();
                                }
                                break;
                        }
                    }
                    index++;
                }
                extendedResult.TopScenarios.Add(topScenario);
            }
        }

        /// <summary>
        /// Parses the concepts.
        /// </summary>
        /// <param name="queryTerm">The query terms.</param>
        /// <param name="concepts">The concepts.</param>
        private static void ParseConcepts(QueryTerm queryTerm, JToken concepts)
        {
            queryTerm.Concepts.Clear();
            foreach (var content in concepts.Children<JArray>())
            {
                queryTerm.Concepts.Add(ParseConcept(content));
            }
        }

        /// <summary>
        /// Parses the concept.
        /// </summary>
        /// <param name="conceptItems">The concept items.</param>
        /// <returns>
        /// Returns Concept
        /// </returns>
        private static Concept ParseConcept(JToken conceptItems)
        {
            var concept = new Concept();
            foreach (var content in conceptItems.Children<JToken>())
            {
                if (content.Count() < 2)
                {
                    throw new SolrClientParseException("Data should be in key value pair.", conceptItems.ToString(Formatting.None));
                }
                if (content[0].IsNullOrEmpty() || content[1].IsNullOrEmpty())
                {
                    throw new SolrClientParseException("Key or Value should not be null", conceptItems.ToString(Formatting.None));
                }
                var key = ((JValue)content[0]).Value.ToString();
                switch (key)
                {
                    case "ID":
                        concept.Id = ((JValue)content[1]).Value.ToString();
                        break;
                    case "term":
                        concept.Term = ((JValue)content[1]).Value.ToString();
                        break;
                    case "occur":
                        concept.Occur = ((JValue)content[1]).Value.ToString();
                        break;
                    case "NT":
                        foreach (var nt in content[1].Children<JArray>())
                        {
                            concept.NarrowTerms.Add(ParseConcept(nt));
                        }
                        break;
                    case "pos":
                        foreach (var pos in content[1].Children<JArray>())
                        {
                            concept.Positions.Add(ParsePosition(pos));
                        }
                        break;
                    case "synonyms":
                        foreach (var synonym in content[1].Children<JToken>())
                        {
                            concept.Synonyms.Add(synonym.ToString());
                        }
                        break;
                }
            }
            return concept;
        }

        /// <summary>
        /// Parses the position.
        /// </summary>
        /// <param name="conceptItems">The concept items.</param>
        /// <returns>
        /// Returns Position
        /// </returns>
        private static Position ParsePosition(JToken conceptItems)
        {
            if (conceptItems.Count() < 2)
            {
                throw new SolrClientParseException("Start or End position is missing.", conceptItems.ToString(Formatting.None));
            }
            if (conceptItems[0].IsNullOrEmpty() || conceptItems[1].IsNullOrEmpty())
            {
                throw new SolrClientParseException("Start or End position should not be null", conceptItems.ToString(Formatting.None));
            }
            var position = new Position
            {
                Start = (int)conceptItems[0],
                End = (int)conceptItems[1]
            };
            return position;
        }

        #endregion
    }
}
