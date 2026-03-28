using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Integrations.OpenAI
{
    /// <summary>
    /// Chat response parser class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IChatResponseParser" />
    public class ChatResponseParser : BusinessBase, IChatResponseParser
    {
        #region Member variables

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The default law area
        /// </summary>
        private const string DefaultLawArea = "Algemeen";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatResponseParser" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public ChatResponseParser(string subSiteCode, ISolrSearcher solrSearcher)
        {
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Extracts the query.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns query
        /// </returns>
        public string ExtractQuery(string text)
        {
            var query = string.Empty;
            var queryMatches = Regex.Matches(text, ApplicationConfigurationManager.GetKey<string>(ConfigKeys.QueryAssistantQueryRegex, SubSiteCode), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            if (queryMatches.Count > 0)
            {
                var group = queryMatches[0].Groups["Query"];
                if (group != null && !string.IsNullOrWhiteSpace(group.Value))
                {
                    var value = group.Value.Trim();
                    if (SearchTextValidator.ValidateQuerySyntax(value))
                    {
                        query = value;
                    }
                    else
                    {
                        LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Warn($"Invalid Solr query in query assistant chat response. Query: {value}");
                    }
                }
            }
            return query;
        }

        /// <summary>
        /// Extracts the law areas.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns law areas
        /// </returns>
        public ICollection<string> ExtractLawAreas(string text)
        {
            var lawAreas = new List<string>();
            var lawAreaMatches = Regex.Matches(text, ApplicationConfigurationManager.GetKey<string>(ConfigKeys.QueryAssistantLawAreaRegex, SubSiteCode), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            if (lawAreaMatches.Count > 0)
            {
                var lawAreasFromResponse = new List<string>();
                foreach (Match match in lawAreaMatches)
                {
                    var lawAreaGroup = match.Groups["LawArea"];
                    if (lawAreaGroup != null && !string.IsNullOrWhiteSpace(lawAreaGroup.Value))
                    {
                        lawAreasFromResponse.Add(lawAreaGroup.Value.Trim());
                    }
                }
                lawAreas.AddRange(AppendDefault(ValidateLawArea(lawAreasFromResponse.Distinct().ToList())));
            }
            return lawAreas;
        }        

        /// <summary>
        /// Validates the law area.
        /// </summary>
        /// <param name="lawAreas">The law areas.</param>
        /// <returns>
        /// Returns law area
        /// </returns>
        private IList<string> ValidateLawArea(ICollection<string> lawAreas)
        {
            return lawAreas != null && lawAreas.Count > 0 ? GetLawAreasFromSolr(lawAreas) : new List<string>();
        }

        /// <summary>
        /// Gets the law areas from solr.
        /// </summary>
        /// <param name="lawAreas">The law areas.</param>
        /// <returns>
        /// Returns law areas from solr
        /// </returns>
        private IList<string> GetLawAreasFromSolr(ICollection<string> lawAreas)
        {
            var solrConfiguration = new SolrClient.Configuration.SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrFacetField(SearchIndex.LawArea)
                    },
                    MinCount = 1,
                    Limit = -1
                },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrMultipleValueFieldQuery(SearchIndex.LawArea, lawAreas)
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result?.FacetFields != null && result.FacetFields.Count > 0 && result.FacetFields.ContainsKey(SearchIndex.LawArea)
                ? result.FacetFields[SearchIndex.LawArea].Where(x => !string.IsNullOrWhiteSpace(x.Key) && lawAreas.Contains(x.Key, StringComparer.Ordinal)).Select(x => x.Key).ToList()
                : (IList<string>)new List<string>();
        }

        /// <summary>
        /// Appends the default.
        /// </summary>
        /// <param name="lawAreas">The law areas.</param>
        /// <returns>
        /// Returns law areas
        /// </returns>
        private static IList<string> AppendDefault(IList<string> lawAreas)
        {
            if(lawAreas != null && lawAreas.Count > 0 && !lawAreas.Contains(DefaultLawArea, StringComparer.Ordinal))
            {
                lawAreas.Insert(0, DefaultLawArea);
            }
            return lawAreas;
        }

        #endregion
    }
}
