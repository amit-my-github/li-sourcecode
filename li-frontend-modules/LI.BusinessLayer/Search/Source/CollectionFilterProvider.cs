using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Data.Repository.Dossier;
using LI.SolrClient.Query;
using LI.SolrClient.Search.Facet;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Collection filter provider class
    /// </summary>
    public class CollectionFilterProvider : BusinessBase, ICollectionFilterProvider
    {
        #region Member variables

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

       
        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the CollectionFilterProvider class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        public CollectionFilterProvider(string subSiteCode, IDossierRepository dossierRepository)
        {
            CollectionNames = new List<string>();
            _dossierRepository = dossierRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name of the collection.
        /// </summary>
        /// <value>
        /// The name of the collection.
        /// </value>
        public ICollection<string> CollectionNames { get; private set; }

        #endregion

        #region Methods

        /// <summary>
        /// Generates facet query filter.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="filteredCollectionId">The filtered collection identifier.</param>
        /// <returns>
        /// Returns collection of query facet filters
        /// </returns>
        public ICollection<ISolrFacet> GenerateFacetQueryFilter(int userId, ICollection<long> filteredCollectionId)
        {
            filteredCollectionId = filteredCollectionId ?? new List<long>();
            var facetQuery = new List<ISolrFacet>();
            _dossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var userCollections = _dossierRepository.GetUserCollections(userId);
            if (userCollections.HasData())
            {
                var collectionIds = userCollections.Tables[0].AsEnumerable().Where(item => !filteredCollectionId.Contains(item.Field<long>("Id"))).Select(item => item.Field<long>("Id")).ToList();
                var collectionDetail = _dossierRepository.GetCollectionDetail(collectionIds);
                if (collectionDetail.HasItem())
                {
                    var distinctCollectionId = collectionDetail.Select(item => item.DossierID).Distinct().ToList();
                    foreach (var collectionId in distinctCollectionId)
                    {
                        var id = collectionId;
                        var sourceDocumentId = collectionDetail.Where(item => item.DossierID == id).Select(item => item.DocumentID).ToList();
                        var collectionName = collectionDetail.Where(item => item.DossierID == id).Select(item => item.DossierName).FirstOrDefault();
                        var sourceDocumentQuery = new SolrFacetQuery(new SolrMultipleValueFieldQuery(SearchIndex.Id, sourceDocumentId) { Operator = QueryOperator.Or }, string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}", CustomNavigations.SourceCollection, id, collectionName));
                        sourceDocumentQuery.ExcludedTags.Add(SolrTag.FieldCollapsing);
                        facetQuery.Add(sourceDocumentQuery);
                    }
                }
            }
            return facetQuery;
        }

        /// <summary>
        /// Generates navigation filter.
        /// </summary>
        /// <param name="collectionIds">The collection identifier.</param>
        /// <returns>
        /// Returns navigation filter query
        /// </returns>
        public ISolrQuery GenerateNavigationFilter(ICollection<long> collectionIds)
        {
            ISolrQuery navigationFilter = null;
            CollectionNames = new List<string>();
            var collectionDetail = _dossierRepository.GetCollectionDetail(collectionIds);
            if (collectionDetail != null && collectionDetail.Count > 0)
            {
                var collectionFilter = new List<ISolrQuery>();
                var distinctCollectionId = collectionDetail.Select(item => item.DossierID).Distinct().ToList();
                foreach (var collectionId in distinctCollectionId)
                {
                    CollectionNames.Add(collectionDetail.Where(item => item.DossierID == collectionId).Select(item => item.DossierName).FirstOrDefault());
                    var sourceDocumentId = collectionDetail.Where(item => item.DossierID == collectionId).Select(item => item.DocumentID).ToList();
                    collectionFilter.Add(new SolrMultipleValueFieldQuery(SearchIndex.Id, sourceDocumentId) { Operator = QueryOperator.Or });
                }
                navigationFilter = new SolrMultipleCriteriaQuery(collectionFilter, QueryOperator.Or);
            }
            return navigationFilter;
        }

        #endregion
    }
}
