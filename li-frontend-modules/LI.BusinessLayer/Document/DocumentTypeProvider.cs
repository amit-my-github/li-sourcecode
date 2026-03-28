using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Document type provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IDocumentTypeProvider" />
    public class DocumentTypeProvider : BusinessBase, IDocumentTypeProvider
    {
        #region Member variable

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The access code provider
        /// </summary>
        private readonly IAccessCodeProvider _accessCodeProvider;

        #endregion

        #region Controller and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentTypeProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="accessCodeProvider">The access code provider.</param>
        public DocumentTypeProvider(string subSiteCode, ISolrSearcher solrSearcher, IAccessCodeProvider accessCodeProvider)
        {
            _solrSearcher = solrSearcher;
            _accessCodeProvider = accessCodeProvider;            
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _accessCodeProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessCodeProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the document types.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns document type list
        /// </returns>
        public ICollection<string> GetDocumentTypes(int companyId, string query)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrJsonFacet(SearchIndex.SourceHf, JsonFacetType.Terms)
                        {
                            TermsFacetParameters = new JsonTermsFacetParameters(SearchIndex.SourceHf)
                            {
                                Limit = -1,
                                Prefix = "2|",
                                MinCount = 1
                            }
                        }
                    }
                },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.AccessCode, AccessCodeProvider.GetInternalContentAccessCode(companyId, SubSiteCode)),
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.InternalContent)
                }
            };
            var excludedSourcesId = _accessCodeProvider.GetExcludedSourcesId();
            if (excludedSourcesId != null && excludedSourcesId.Count > 0)
            {
                queryBuilder.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, excludedSourcesId.Select(x => x.ToString(CultureInfo.InvariantCulture)).ToList()).Not());

            }
            queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            var parsedResult = ParseSearchResult(result, SearchIndex.SourceHf, true);
            return (parsedResult.HasItem() && !string.IsNullOrWhiteSpace(query)) ? parsedResult.Where(item => item.StartsWith(query, StringComparison.OrdinalIgnoreCase)).Select(item => item).ToList() : parsedResult;
        }

        /// <summary>
        /// Gets the document subtypes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns document subtype list
        /// </returns>
        public ICollection<string> GetDocumentSubtypes(int companyId, string query)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrFacetField(SearchIndex.Topic) {Sort = FacetSortOrder.Index}
                    }
                },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.AccessCode, AccessCodeProvider.GetInternalContentAccessCode(companyId, SubSiteCode)),
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.InternalContent)
                }
            };
            var excludedSourcesId = _accessCodeProvider.GetExcludedSourcesId();
            if (excludedSourcesId != null && excludedSourcesId.Count > 0)
            {
                queryBuilder.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.Source, excludedSourcesId.Select(x => x.ToString(CultureInfo.InvariantCulture)).ToList()).Not());

            }
            queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            var parsedResult = ParseSearchResult(result, SearchIndex.Topic, false);
            return (parsedResult.HasItem() && !string.IsNullOrWhiteSpace(query)) ? parsedResult.Where(item => item.StartsWith(query, StringComparison.OrdinalIgnoreCase)).Select(item => item).ToList() : parsedResult;
        }

        /// <summary>
        /// Parses the search result.
        /// </summary>
        /// <param name="result">The search result.</param>
        /// <param name="facetField">The facet field item.</param>
        /// <param name="isJsonFacet">if set to <c>true</c> is json facet.</param>
        /// <returns>
        /// Returns List of values for requested facet field item
        /// </returns>
        private static List<string> ParseSearchResult(SolrResult result, string facetField, bool isJsonFacet)
        {
            List<string> facets = null;
            if (isJsonFacet)
            {
                if (result?.JsonFacet?.Facets != null && result.JsonFacet.Facets.Count > 0 && result.JsonFacet.Facets.ContainsKey(facetField))
                {
                    facets = (from facetItem in result.JsonFacet.Facets[facetField].Buckets select NavigationUtility.ParseFilterValue(facetItem.Value) into parsedData where parsedData != null select parsedData.Value).OrderBy(x => x).ToList();
                }
            }
            else
            {
                if (result?.FacetFields != null && result.FacetFields.Count > 0 && result.FacetFields.ContainsKey(facetField))
                {
                    facets = result.FacetFields[facetField].Select(item => item.Key).ToList();
                }
            }
            return facets;
        }

        #endregion

    }
}
