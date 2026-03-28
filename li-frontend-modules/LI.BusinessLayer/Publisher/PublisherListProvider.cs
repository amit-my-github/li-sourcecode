using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Publisher;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Publisher list provider class
    /// </summary>
    public class PublisherListProvider : BusinessBase, IPublisherListProvider
    {
        #region Member variables

        /// <summary>
        /// The publisher repository
        /// </summary>
        private readonly IPublisherRepository _publisherRepository;

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherListProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="publisherRepository">The publisher repository.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public PublisherListProvider(string subSiteCode, IPublisherRepository publisherRepository, ISolrSearcher solrSearcher)
        {
            _publisherRepository = publisherRepository;
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the publisher details.
        /// </summary>
        /// <returns>
        /// Returns Publishers
        /// </returns>
        public List<PublisherDetail> GetPublishers()
        {
            var publisherDetail = _publisherRepository.GetPublishers();
            var response = Mapper.Map<List<LI.Data.Entity.Publisher>, List<PublisherDetail>>(publisherDetail);
            return response;
        }

        /// <summary>
        /// Gets all publisher.
        /// </summary>
        /// <returns>
        /// Returns List of publisher
        /// </returns>
        public ICollection<PublisherData> GetAllPublisher()
        {
            var publisherList = _publisherRepository.GetAllPublishers();
            var response = Mapper.Map<ICollection<PublisherDTO>, ICollection<PublisherData>>(publisherList);
            return response;
        }

        /// <summary>
        /// Gets the publisher.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Publisher data
        /// </returns>
        public PublisherData GetPublisher(int userId)
        {
            PublisherData publisherData = null;
            if (userId > 0)
            {
                var publisherInformation = _publisherRepository.GetPublisherByUserId(userId);
                publisherData = Mapper.Map<PublisherDTO, PublisherData>(publisherInformation);
            }
            return publisherData;
        }

        /// <summary>
        /// Gets the publishers from solr.
        /// </summary>
        /// <returns>
        /// Returns publishers.
        /// </returns>
        public ICollection<string> GetPublishersFromSolr()
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters { Facets = new List<ISolrFacet> { new SolrFacetField(SearchIndex.Publisher) }, Limit = -1, MinCount = 1, Sort = SearchIndex.Publisher },
                FilterQueries = new List<ISolrQuery> { new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source) }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return ParseSearchResult(result);
        }

        /// <summary>
        /// Parses the search result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>
        /// Returns result publishers.
        /// </returns>
        private static ICollection<string> ParseSearchResult(SolrResult result)
        {
            if (result?.FacetFields != null && result.FacetFields.Count > 0 && result.FacetFields.ContainsKey(SearchIndex.Publisher))
            {
                var publishers = result.FacetFields[SearchIndex.Publisher].Where(item => !string.IsNullOrWhiteSpace(item.Key)).ToList();
                if (publishers.Count > 0)
                {
                    return publishers.Select(x => x.Key).ToList();
                }
            }
            return new List<string>();
        }

        #endregion
    }
}
