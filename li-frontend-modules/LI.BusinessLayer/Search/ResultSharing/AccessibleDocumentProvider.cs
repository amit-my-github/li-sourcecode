using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Search.ResultSharing
{
    /// <summary>
    /// Accessible document provider class
    /// </summary>
    public class AccessibleDocumentProvider : BusinessBase, IAccessibleDocumentProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessibleDocumentProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public AccessibleDocumentProvider(string subSiteCode, ISolrSearcher solrSearcher, IAccessCodeFilterProvider accessCodeFilterProvider, IAppUserRepository appUserRepository)
        {
            _solrSearcher = solrSearcher;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _appUserRepository = appUserRepository;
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
        /// Gets the document ids.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns accessible document ids
        /// </returns>
        public ICollection<string> GetDocumentIds(ICollection<string> documentIds, int userId)
        {
            if (documentIds != null && documentIds.HasItem() && userId > 0)
            {
                var companyId = _appUserRepository.GetBasicInformation(userId).CompID;
                var accessCodeFilter = _accessCodeFilterProvider.GetFilterByUser(userId, companyId);
                var excludedSourcesSolrFilter = _accessCodeFilterProvider.GetExcludedSourcesSolrFilter();
                var queryBuilder = new QueryBuilder(new SolrMultipleValueFieldQuery(SearchIndex.Id, documentIds) { Operator = QueryOperator.Or })
                {
                    Start = 0,
                    Rows = documentIds.Count,
                    FilterQueries = new List<ISolrQuery>
                            {
                                new SolrQuery(accessCodeFilter),
                                new SolrQuery(excludedSourcesSolrFilter),
                                new SolrQuery(ConfigurationParameter.SearchVisibilityFilter)
                            },
                    Fields = new[] { SearchIndex.Id }
                };
                queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                return result != null && result.Documents.HasItem() ? result.Documents.Select(document => document.GetValue<string>(SearchIndex.Id)).ToList() : new List<string>(); 
            }
            return new List<string>();
        }

        #endregion
    }
}