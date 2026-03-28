using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Company;
using LI.SolrClient;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;
using System.Linq;


namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Content Api Access Rights Provider Class.
    /// </summary>
    public class ContentApiAccessRightsProvider : BusinessBase, IContentApiAccessRightsProvider
    {
        #region Member variables

        /// <summary>
        /// The content API whitelisted ip address repository.
        /// </summary>
        private readonly IContentApiWhitelistedIpAddressRepository _contentApiWhitelistedIpAddressRepository;

        /// <summary>
        /// The content API publisher access repository.
        /// </summary>
        private readonly IContentApiPublisherAccessRepository _contentApiPublisherAccessRepository;

        /// <summary>
        /// The solr searcher.
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentApiAccessRightsProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="contentApiWhitelistedIpAddressRepository">The content API whitelisted ip address repository.</param>
        /// <param name="contentApiPublisherAccessRepository">The content API publisher access repository.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        public ContentApiAccessRightsProvider(string subSiteCode, IContentApiWhitelistedIpAddressRepository contentApiWhitelistedIpAddressRepository, IContentApiPublisherAccessRepository contentApiPublisherAccessRepository, ISolrSearcher solrSearcher, IAccessCodeFilterProvider accessCodeFilterProvider)
        {
            _contentApiWhitelistedIpAddressRepository = contentApiWhitelistedIpAddressRepository;
            _contentApiPublisherAccessRepository = contentApiPublisherAccessRepository;
            _solrSearcher = solrSearcher;
            _accessCodeFilterProvider = accessCodeFilterProvider;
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
        /// Gets the ip address.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return collection of ip address.
        /// </returns>
        public ICollection<string> GetIpAddress(int companyId)
        {
            return _contentApiWhitelistedIpAddressRepository.GetIpAddress(companyId);
        }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns collection of publishers.
        /// </returns>
        public ICollection<ContentApiPublisherAccess> GetPublishers(int companyId)
        {
            var grantedPublishers = _contentApiPublisherAccessRepository.GetPublishers(companyId);
            var contentApiPublishers = new List<ContentApiPublisherAccess>();
            var solrConfiguration = new SolrClient.Configuration.SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var accessCodeFilter = _accessCodeFilterProvider.GetAllSubSiteFilterByCompany(companyId);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrFacetField(SearchIndex.Publisher)
                    },
                    MinCount = 1,
                    Limit = -1
                },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                }
            };
            if (!string.IsNullOrWhiteSpace(accessCodeFilter))
            {
                queryBuilder.FilterQueries = new List<ISolrQuery> {new SolrQuery(accessCodeFilter)};
            }
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result?.FacetFields != null && result.FacetFields.HasItem() && result.FacetFields.ContainsKey(SearchIndex.Publisher))
            {
                contentApiPublishers.AddRange(result.FacetFields[SearchIndex.Publisher].Select(item => new ContentApiPublisherAccess { Publisher = item.Key, HasAccess = grantedPublishers.HasItem() && grantedPublishers.Any(x => x == item.Key) }));
            }
            if (grantedPublishers.HasItem() && contentApiPublishers.HasItem())
            {
                var excludedPublishers = (from item in grantedPublishers where contentApiPublishers.TrueForAll(x => x.Publisher != item) select new ContentApiPublisherAccess { IsAccessExcluded = true, Publisher = item }).ToList();
                if (excludedPublishers.HasItem())
                {
                    contentApiPublishers.AddRange(excludedPublishers);
                }
            }
            return contentApiPublishers.OrderBy(x => x.Publisher).ToList();
        }

        #endregion

    }
}
