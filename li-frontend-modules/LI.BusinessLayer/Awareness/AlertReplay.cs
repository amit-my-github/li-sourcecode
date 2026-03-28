using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Awareness;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert replay class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAlertReplay" />
    public class AlertReplay : BusinessBase, IAlertReplay
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the AlertSenderSearcher class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public AlertReplay(string subSiteCode, ISolrSearcher solrSearcher)
        {
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the awareness view time created date.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>
        /// Returns awareness view time created date
        /// </returns>
        public DateTime? GetLatestAwarenessBoxDocumentTimeCreated(string viewId)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(AwarenessBoxIndex.ViewId, viewId))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] {AwarenessBoxIndex.TimeCreated},
                OrderBy = new[] {new SortOrder(AwarenessBoxIndex.TimeCreated, SortingDirection.Desc)},
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert)
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return (result?.Documents != null && result.Documents.Count > 0) ? result.Documents[0].GetValue<DateTime?>(AwarenessBoxIndex.TimeCreated) : null;
        }


        /// <summary>
        /// Gets the awareness time created date.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>
        /// Returns Alert replay information
        /// </returns>
        public AlertReplayInfo GetAwarenessDetail(string viewId)
        {
            var alertReplayResponse = new AlertReplayInfo();
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(AwarenessBoxIndex.ViewId, viewId))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { AwarenessBoxIndex.TimeCreated, AwarenessBoxIndex.TimeSent },
                OrderBy = new[] { new SortOrder(AwarenessBoxIndex.TimeCreated, SortingDirection.Desc) },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert),
                    new SolrHasValueQuery(AwarenessBoxIndex.TimeSent)
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result != null && result.Documents.HasItem())
            {
                var document = result.Documents[0];
                alertReplayResponse.TimeCreated = document.GetValue<DateTime?>(AwarenessBoxIndex.TimeCreated);
                alertReplayResponse.TimeSent = document.GetValue<DateTime?>(AwarenessBoxIndex.TimeSent);
            }
            return alertReplayResponse;
        }

        /// <summary>
        /// Gets the alert identifier by view identifier.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>Returns alert identifier</returns>
        public int? GetAlertIdByViewId(string viewId)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(AwarenessBoxIndex.ViewId, viewId))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { AwarenessBoxIndex.AwarenessId },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert)
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return (result?.Documents != null && result.Documents.Count > 0) ? result.Documents[0].GetValue<int?>(AwarenessBoxIndex.AwarenessId) : null;
        }

        /// <summary>
        /// Gets the sources by view identifier.
        /// </summary>
        /// <param name="viewId">The view identifier.</param> 
        /// <returns>Returns sources</returns>
        public ICollection<string> GetSourcesByViewId(string viewId)
        {
            var sources = new List<string>();
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(AwarenessBoxIndex.ViewId, viewId))
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[] { new SolrFacetField(AwarenessBoxIndex.Source) }
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result != null && result.FacetFields != null && result.FacetFields.HasItem() && result.FacetFields.ContainsKey(AwarenessBoxIndex.Source))
            {
                sources.AddRange(result.FacetFields[AwarenessBoxIndex.Source].Select(item => item.Key));
            }
            return sources;
        }
        
        /// <summary>
        /// Gets the documents for dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>Returns the document ids with respect to user identifier, alert identifier and view identifier.</returns>
        public ICollection<string> GetDocumentsForDossier(int userId, string viewId)
        {
            var document = new List<string>();
            if (userId > 0 && !string.IsNullOrEmpty(viewId))
            {
                var fieldQuery = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AwarenessBoxIndex.ViewId, viewId)
                };
                var start = 0;
                var totalDocuments = 0;
                var documentCount = 0;
                var documentSearched = 0;
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                do
                {
                    var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(fieldQuery, QueryOperator.And))
                    {
                        Start = start,
                        Rows = 100,
                        Fields = new[] { AwarenessBoxIndex.DocumentId, AwarenessBoxIndex.SpecialDocumentType },
                        FilterQueries = new List<ISolrQuery>
                        {
                            new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert)
                        }
                    };
                    var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                    if (result != null && result.Documents != null && result.Documents.Count > 0)
                    {
                        document.AddRange(result.Documents.Where(x => string.IsNullOrWhiteSpace(x.GetValue<string>(AwarenessBoxIndex.SpecialDocumentType)) && !string.Equals(x.GetValue<string>(AwarenessBoxIndex.SpecialDocumentType), AwarenessSpecialDocumentType.Weblink, StringComparison.OrdinalIgnoreCase)).SelectMany(x => x.GetValue<string[]>(AwarenessBoxIndex.DocumentId)).ToList());
                        if (start == 0)
                        {
                            totalDocuments = result.NumberFound;
                        }
                        documentSearched = result.Documents.Count;
                        documentCount = documentCount + documentSearched;
                        start = start + 100;
                    }
                } while (totalDocuments > documentCount && documentSearched != 0);
            }
            return document;
        }

        #endregion
    }
}