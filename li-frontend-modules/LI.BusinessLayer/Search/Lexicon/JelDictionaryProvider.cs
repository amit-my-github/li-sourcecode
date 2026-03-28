using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Search.Lexicon
{
    /// <summary>
    /// Jel dictionary provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IJelDictionaryProvider" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
    public class JelDictionaryProvider : BusinessBase, IJelDictionaryProvider
    {
        #region  Properties

        /// <summary>
        /// The sources
        /// </summary>
        private static readonly Dictionary<string, string> Sources = new Dictionary<string, string>
        {
            {"Juridisch-Economisch Lexicon NL-EN", JelDictionaries.DutchEnglish},
            {"Juridisch-Economisch Lexicon EN-DE", JelDictionaries.EnglishGerman},
            {"Juridisch-Economisch Lexicon DE-EN", JelDictionaries.GermanEnglish},
            {"Juridisch-Economisch Lexicon NL-DE (Wolters Kluwer)", JelDictionaries.DutchGerman},
            {"Juridisch-Economisch Lexicon EN-NL", JelDictionaries.EnglishDutch}
        };

        /// <summary>
        /// The access codes
        /// </summary>
        private static readonly Dictionary<string, string> AccessCodes = new Dictionary<string, string>
        {
            {"KLU_JUR_LEX_EN", JelDictionaries.EnglishDutch},
            {"KLU_JUR_LEX_ND", JelDictionaries.DutchGerman},
            {"KLU_Jur_Lex", JelDictionaries.DutchEnglish},
            {"KLU_JUR_LEX_DE", JelDictionaries.GermanEnglish},
            {"KLU_JUR_LEX_ED", JelDictionaries.EnglishGerman}
        };

        #endregion

        #region Member Variables

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JelDictionaryProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        public JelDictionaryProvider(string subSiteCode, ICompanyRepository companyRepository, ISolrSearcher solrSearcher, IAccessCodeFilterProvider accessCodeFilterProvider)
        {
            _companyRepository = companyRepository;
            _solrSearcher = solrSearcher;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the dictionaries.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the collection of dictionaries.
        /// </returns>
        public ICollection<string> GetDictionaries(int userId)
        {
            var jelData = GetJelData(userId);
            var accessCodes = jelData.AccessCodes;
            var sources = jelData.Sources;
            var dictionaries = new List<string>();
            if (accessCodes.HasItem())
            {
                foreach (var key in AccessCodes.Keys)
                {
                    if (accessCodes.Contains(key))
                    {
                        dictionaries.Add(AccessCodes[key]);
                    }
                }
            }
            if (sources.HasItem())
            {
                dictionaries.AddRange(sources.Where(source => !dictionaries.Contains(Sources[source])).Select(source => Sources[source]).ToList());
            }
            return dictionaries;
        }

        /// <summary>
        /// Gets the jel data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns jel data.
        /// </returns>
        private JelResponse GetJelData(int userId)
        {
            var sources = Sources.Select(x => x.Key).ToList();
            var companyId = _companyRepository.GetCompanyId(userId);
            var accessCodeFilter = _accessCodeFilterProvider.GetFilterByUser(userId, companyId);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters { Facets = new List<ISolrFacet> { new SolrFacetField(SearchIndex.Source), new SolrFacetField(SearchIndex.AccessCode) }, MinCount = 1, Limit = -1 },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source),
                    new SolrMultipleValueFieldQuery(SearchIndex.Source, sources)
                }
            };
            if (!string.IsNullOrWhiteSpace(accessCodeFilter))
            {
                queryBuilder.FilterQueries.Add(new SolrQuery(accessCodeFilter));
            }
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return ParseResult(result);
        }

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>
        /// Returns the result
        /// </returns>
        private static JelResponse ParseResult(SolrResult result)
        {
            var response = new JelResponse();
            if (result?.FacetFields != null && result.FacetFields.Count > 0)
            {
                if (result.FacetFields.ContainsKey(SearchIndex.Source))
                {
                    response.Sources.AddRange(result.FacetFields[SearchIndex.Source].Where(item => !string.IsNullOrWhiteSpace(item.Key)).Select(item => item.Key).ToList());
                }
                if (result.FacetFields.ContainsKey(SearchIndex.AccessCode))
                {
                    response.AccessCodes.AddRange(result.FacetFields[SearchIndex.AccessCode].Where(item => !string.IsNullOrWhiteSpace(item.Key)).Select(item => item.Key).ToList());
                }
            }
            return response;
        }

        #endregion
    }
}
