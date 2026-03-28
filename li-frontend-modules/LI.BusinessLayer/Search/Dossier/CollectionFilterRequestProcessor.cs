using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Search;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Search.Dossier
{
    /// <summary>
    /// Collection filter request processor.
    /// </summary>
    public class CollectionFilterRequestProcessor : BusinessBase, ICollectionFilterRequestProcessor
    {
        #region Member variables

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The dossier document repository
        /// </summary>
        private readonly IDossierDocRepository _dossierDocRepository;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CollectionFilterRequestProcessor" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="dossierDocRepository">The dossier document repository.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public CollectionFilterRequestProcessor(string subSiteCode, IDossierRepository dossierRepository, IDossierDocRepository dossierDocRepository, ISolrSearcher solrSearcher)
        {
            AppliedCollectionFilters = new List<CollectionFilterDetail>();
            _dossierRepository = dossierRepository;
            _dossierDocRepository = dossierDocRepository;
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the applied collection filters.
        /// </summary>
        /// <value>
        /// The applied collection filters.
        /// </value>
        public ICollection<CollectionFilterDetail> AppliedCollectionFilters { get; private set; }

        /// <summary>
        /// Gets or sets the filter query.
        /// </summary>
        /// <value>
        /// The filter query.
        /// </value>
        public ISolrQuery FilterQuery { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the collection filter.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="collectionFilterIds">The collection filter ids.</param>
        public void ProcessCollectionFilter(int userId, ICollection<long> collectionFilterIds)
        {
            AppliedCollectionFilters.Clear();
            FilterQuery = null;
            if (collectionFilterIds.HasItem())
            {
                _dossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var collectionFilterDetails = _dossierRepository.GetCollections(userId, collectionFilterIds);
                if (collectionFilterDetails.HasData())
                {
                    foreach (DataRow dataRow in collectionFilterDetails.Tables[0].Rows)
                    {
                        var filter = new CollectionFilterDetail
                        {
                            Id = dataRow.Field<long>("Id"),
                            Name = dataRow.Field<string>("Name")
                        };
                        AppliedCollectionFilters.Add(filter);
                    }
                    var documentIds = _dossierDocRepository.GetDocumentIds(collectionFilterDetails.Tables[0].AsEnumerable().Select(x => x.Field<long>("Id")).ToList());
                    if (documentIds.HasItem())
                    {
                        var result = GetSources(documentIds);
                        if (result?.Documents != null && result.Documents.Count > 0)
                        {
                            var sources = new List<string>();
                            foreach (var source in result.Documents.Select(x => x.GetValue<string[]>(SearchIndex.Source)[0].ToString()).ToList())
                            {
                                sources.Add(source);
                            }
                            FilterQuery = new SolrMultipleValueFieldQuery(SearchIndex.Source, sources) { Operator = QueryOperator.Or };
                        }
                    }
                }
                if (FilterQuery == null)
                {
                    FilterQuery = new SolrMultipleValueFieldQuery(SearchIndex.Source, Guid.NewGuid().ToString());
                }
            }
        }

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns source list
        /// </returns>
        private SolrResult GetSources(ICollection<string> documentIds)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = documentIds.Count,
                Fields = new[] { SearchIndex.Source },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrMultipleCriteriaQuery(new ISolrQuery[] { new SolrMultipleValueFieldQuery(SearchIndex.Id, documentIds) }),
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                }
            };
            var data = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return data;
        }

        #endregion
    }
}
