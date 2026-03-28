using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert selector document provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAlertSelectorDocumentProvider" />
    public class AlertSelectorDocumentProvider : BusinessBase, IAlertSelectorDocumentProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertSelectorDocumentProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public AlertSelectorDocumentProvider(string subSiteCode, ISolrSearcher solrSearcher)
        {
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the processed document.
        /// </summary>
        /// <param name="resultDocuments">The result documents.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the processed document.
        /// </returns>
        public ICollection<string> GetProcessedDocument(ICollection<Model.BusinessModel.SearchV2.Document> resultDocuments, int alertId, int userId)
        {
            var document = new List<string>();
            if (userId > 0 && alertId > 0)
            {
                var start = 0;
                var totalDocuments = 0;
                var documentCount = 0;
                int documentSearched;
                var documentIds = resultDocuments.Select(x => x.Id.ToString(CultureInfo.InvariantCulture)).ToList();

                var solrFilters = new List<ISolrQuery>
                {
                   new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert)
                };
                var fieldQuery = new List<ISolrQuery>
                {
                    new SolrMultipleCriteriaQuery(new ISolrQuery[]
                    {
                        new SolrMultipleValueFieldQuery(AwarenessBoxIndex.DocumentId, documentIds){ Operator = QueryOperator.Or },
                        new SolrFieldQuery(AwarenessBoxIndex.SpecialDocumentType, AwarenessSpecialDocumentType.Weblink).Not(),
                        new SolrFieldQuery(AwarenessBoxIndex.AwarenessId, alertId.ToString(CultureInfo.InvariantCulture)),
                        new SolrFieldQuery(AwarenessBoxIndex.UserId, userId.ToString(CultureInfo.InvariantCulture))
                    }, QueryOperator.And)
                };
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                do
                {
                    documentSearched = 0;
                    var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(fieldQuery, QueryOperator.And))
                    {
                        Start = start,
                        Rows = 100,
                        Fields = new[] { AwarenessBoxIndex.DocumentId },
                        FilterQueries = solrFilters
                    };
                    var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                    if (result?.Documents != null && result.Documents.Count > 0)
                    {
                        document.AddRange(result.Documents.SelectMany(x => x.GetValue<string[]>(AwarenessBoxIndex.DocumentId)).ToList());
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
