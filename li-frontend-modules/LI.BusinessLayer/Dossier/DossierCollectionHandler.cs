using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Dossier;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace LI.BusinessLayer.Dossier
{

    /// <summary>
    /// Dossier collection handler class
    /// </summary>
    public class DossierCollectionHandler : BusinessBase, IDossierCollectionHandler
    {
        #region Member variables

        /// <summary>
        /// The dossier document repository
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
        /// Initializes a new instance of the <see cref="DossierCollectionHandler" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="dossierDocRepository">The dossier document repository.</param>
        /// <param name="solrSearcher">The solr solrSearcher.</param>
        public DossierCollectionHandler(string subSiteCode, IDossierRepository dossierRepository, IDossierDocRepository dossierDocRepository, ISolrSearcher solrSearcher)
        {
            _dossierRepository = dossierRepository;
            _dossierDocRepository = dossierDocRepository;
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Checks the type of the dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// return true when dossier is collection type otherwise false
        /// </returns>
        public bool IsDossierCollectionType(long dossierId)
        {
            return _dossierRepository.IsDossierCollectionType(dossierId);
        }

        /// <summary>
        /// Gets the source from solr.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns List of sources
        /// </returns>
        public List<string> GetSources(long dossierId)
        {
            List<string> sourceList = null;
            var documentIds = _dossierDocRepository.GetDocumentIds(dossierId, DossierDocumentType.Source);
            if (documentIds.HasItem())
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    Start = 0,
                    Rows = documentIds.Count,
                    Fields = new[] { SearchIndex.Source }
                };
                if (documentIds.HasItem())
                {
                    queryBuilder.FilterQueries = new Collection<ISolrQuery> { new SolrMultipleValueFieldQuery(SearchIndex.Id, documentIds) { Operator = QueryOperator.Or }, new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source) };
                }
                queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result != null && result.Documents.HasItem())
                {
                    sourceList = result.Documents.Select(docItems => docItems.GetValue<string[]>(SearchIndex.Source)[0]).ToList();
                }
            }
            return sourceList;
        }

        /// <summary>
        /// Determines whether dossier has catalog document.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        ///   <c>true</c> if dossier has catalog document; otherwise, <c>false</c>.
        /// </returns>
        public bool HasCatalogDocument(long dossierId)
        {
            var hasCatalogDocument = false;
            if (dossierId > 0)
            {
                hasCatalogDocument = _dossierDocRepository.HasCatalogDocument(dossierId);
            }
            return hasCatalogDocument;
        }

        #endregion
    }
}
