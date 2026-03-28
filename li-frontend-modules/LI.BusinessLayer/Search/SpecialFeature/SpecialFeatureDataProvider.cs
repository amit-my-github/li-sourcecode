using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Special feature data provider class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISpecialFeatureDataProvider" />
    public class SpecialFeatureDataProvider : BusinessBase, ISpecialFeatureDataProvider
    {
        #region Member variables

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SpecialFeatureDataProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public SpecialFeatureDataProvider(string subSiteCode, IAppUserRepository appUserRepository, IAccessCodeFilterProvider accessCodeFilterProvider, ISolrSearcher solrSearcher)
        {
            _appUserRepository = appUserRepository;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _solrSearcher = solrSearcher;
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
            _accessCodeFilterProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the special feature URL.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns special feature URL.
        /// </returns>
        public string GetUrl(SpecialFeatureDataRequest request)
        {
            StringBuilder documentUrl = null;
            if (!string.IsNullOrWhiteSpace(request?.Name))
            {
                var response = GetData(request);
                if (response != null && HasUrl(response.Data))
                {
                    var queryStringDictionary = new Dictionary<string, string> { { "url", response.Data.Substring(response.Data.IndexOf('=') + 1) } };

                    if(string.Equals(request.Name, SpecialFeatureLinkType.LawNavigator, StringComparison.OrdinalIgnoreCase))
                    {
                        queryStringDictionary.Add("sf", request.Name);
                    }

                    documentUrl = new StringBuilder(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd("/".ToCharArray()));
                    documentUrl.Append("/documents?" + QueryStringValidator.GetQueryStringWithChecksum(queryStringDictionary, "ucs"));
                }
            }
            return documentUrl?.ToString();
        }

        /// <summary>
        /// Gets the special feature URL.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="specialFeatureName">Name of the special feature.</param>
        /// <returns>
        /// Returns document special feature URL
        /// </returns>
        public string GetUrl(string documentId, string specialFeatureName)
        {
            string documentUrl = null;
            if (!string.IsNullOrWhiteSpace(documentId) && !string.IsNullOrWhiteSpace(specialFeatureName))
            {
                var result = GetSpecialFeatures(documentId);
                var specialFeatureData = Parse(specialFeatureName, result);
                if (specialFeatureData != null && HasUrl(specialFeatureData.Data))
                {
                    documentUrl = specialFeatureData.Data.Substring(specialFeatureData.Data.IndexOf('=') + 1);
                }
            }
            return documentUrl;
        }
        
        /// <summary>
        /// Gets the special feature documents.
        /// </summary>
        /// <param name="request">The special feature option request.</param>
        /// <returns>
        /// Return special feature documents.
        /// </returns>
        public ICollection<SolrDocument> GetSpecialFeatureDocuments(SpecialFeatureOptionRequest request)
        {
            ICollection<SolrDocument> solrDocuments = null;
            if (request?.UserId > 0 && request.DocumentIds.HasItem())
            {
                var companyId = _appUserRepository.GetCompanyId(request.UserId) ?? 0;
                if (companyId > 0)
                {
                    var queryBuilder = new QueryBuilder(new SolrMultipleValueFieldQuery(SearchIndex.Id, request.DocumentIds))
                    {
                        Start = 0,
                        Rows = request.DocumentIds.Count,
                        Fields = SearchField.GetFields(UiCultureCode),
                        FilterQueries = GetFilterQueries(request.UserId, companyId)
                    };
                    var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                    var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                    if (result.Documents.HasItem())
                    {
                        solrDocuments = result.Documents;
                    }
                }
            }
            return solrDocuments;
        }

        /// <summary>
        /// Gets the special feature information of document.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns special feature information of document.</returns>
        private SpecialFeatureData GetData(SpecialFeatureDataRequest request)
        {
            SpecialFeatureData response = null;
            if (request != null && !string.IsNullOrWhiteSpace(request.DocumentId) && !string.IsNullOrWhiteSpace(request.Name))
            {
                var result = Search(request);
                response = Parse(request.Name, result);
            }
            return response;
        }

        /// <summary>
        /// Searches the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns result for special feature document link.</returns>
        private SolrResult Search(SpecialFeatureDataRequest request)
        {
            SolrResult result = null;
            if (request.UserId > 0)
            {
                var companyId = _appUserRepository.GetCompanyId(request.UserId) ?? 0;
                if (companyId > 0)
                {
                    var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Id, request.DocumentId))
                    {
                        Start = 0,
                        Rows = 1,
                        Fields = new List<string> { SearchIndex.Id, SearchIndex.SpecialFeatures, SearchIndex.SearchNumbers, SearchIndex.ParlDossierNumber },
                        FilterQueries = GetFilterQueries(request.UserId, companyId)
                    };
                    var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                    result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                }
            }
            return result;
        }

        /// <summary>
        /// Gets document special features
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns document special features
        /// </returns>
        private SolrResult GetSpecialFeatures(string documentId)
        {            
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Id, documentId))
            {
                Start = 0,
                Rows = 1,
                Fields = new List<string> { SearchIndex.SpecialFeatures }
            };
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            return _solrSearcher.Search(solrConfiguration, queryBuilder);
        }

        /// <summary>
        /// Parses the specified result.
        /// </summary>
        /// <param name="documentLinkName">Name of the document link.</param>
        /// <param name="result">The result.</param>
        /// <returns>
        /// Returns special feature document link.
        /// </returns>
        private static SpecialFeatureData Parse(string documentLinkName, SolrResult result)
        {
            SpecialFeatureData response = null;
            if (result != null && result.Documents.HasItem())
            {
                var solrDocument = result.Documents.FirstOrDefault();
                if (solrDocument != null)
                {
                    var specialFeatures = solrDocument.GetValue<string[]>(SearchIndex.SpecialFeatures);
                    if (specialFeatures.HasItem())
                    {
                        response = new SpecialFeatureData
                        {
                            DocumentId = solrDocument.GetValue<string>(SearchIndex.Id),
                            Data = !string.Equals(documentLinkName, SpecialFeatureLinkType.LawReference, StringComparison.OrdinalIgnoreCase) ? SpecialFeatureLinkGenerator.GetValue(specialFeatures, documentLinkName) : null
                        };
                    }
                }
            }
            return response;
        }
        
        /// <summary>
        /// Gets the filter queries.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns access code filter query list based on request.</returns>
        private ICollection<ISolrQuery> GetFilterQueries(int userId, int companyId)
        {
            var filterQueries = new List<ISolrQuery>();
            var accessCodeFilter = _accessCodeFilterProvider.GetFilterByUser(userId, companyId);
            if (!string.IsNullOrWhiteSpace(accessCodeFilter))
            {
                filterQueries.Add(new SolrQuery(accessCodeFilter));
            }
            var excludedSourcesSolrFilter = _accessCodeFilterProvider.GetExcludedSourcesSolrFilter();
            if (!string.IsNullOrWhiteSpace(excludedSourcesSolrFilter))
            {
                filterQueries.Add(new SolrQuery(excludedSourcesSolrFilter));
            }
            return filterQueries;
        }

        /// <summary>
        /// Determines whether the specified filter query has URL.
        /// </summary>
        /// <param name="filterQuery">The filter query.</param>
        /// <returns>
        ///   <c>true</c> if the specified filter query has URL; otherwise, <c>false</c>.
        /// </returns>
        private static bool HasUrl(string filterQuery)
        {
            return !string.IsNullOrWhiteSpace(filterQuery) && (filterQuery.StartsWith("link=", StringComparison.OrdinalIgnoreCase) || filterQuery.StartsWith("url=", StringComparison.OrdinalIgnoreCase));
        }

        #endregion
    }
}
