using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Homepage user preference class
    /// </summary>
    public class RecentlyOpenedDocumentsProvider : BusinessBase, IRecentlyOpenedDocumentsProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        #endregion

        #region Constructors & Finalizers


        /// <summary>
        /// Initializes a new instance of the <see cref="RecentlyOpenedDocumentsProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        public RecentlyOpenedDocumentsProvider(string subSiteCode, ISolrSearcher solrSearcher, ISubSiteInformation subSiteInformation)
        {
            _solrSearcher = solrSearcher;
            _subSiteInformation = subSiteInformation;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the recently opened documents list.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns recently opened documents
        /// </returns>
        public HomepageRecentlyOpenedDocumentsResponse GetRecentlyOpenedDocuments(int userId)
        {
            var response = new HomepageRecentlyOpenedDocumentsResponse();
            if (userId > 0)
            {
                var siteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
                var documents = GetDocuments(userId, siteId);
                if (documents != null && documents.Any())
                {
                    var documentIDs = new List<string>();
                    documentIDs.AddRange(documents.Select(x => x.DocumentId));
                    var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                    var queryBuilder = new QueryBuilder(SolrQuery.All)
                    {
                        Rows = documents.Count(),
                        Fields = new[] { SearchIndex.Id, SearchIndex.PrimaryTitle },
                        FilterQueries = new List<ISolrQuery>
                        {
                            new SolrMultipleValueFieldQuery(SearchIndex.Id, documentIDs) { Operator = QueryOperator.Or },
                            new SolrMultipleValueFieldQuery(SearchIndex.DocumentVisibility, new List<string> {DocumentVisibility.Default, DocumentVisibility.Catalog}) { Operator = QueryOperator.Or },
                        },
                    };
                    var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                    if (result != null && result.NumberFound > 0 && result.Documents != null && result.Documents.Count > 0)
                    {
                        var docs = new List<RecentlyOpenedDocument>();
                        foreach (var document in result.Documents)
                        {
                            var doc = documents.FirstOrDefault(x => x.DocumentId == document.GetValue<string>(SearchIndex.Id));
                            if (doc != null)
                            {
                                doc.Title = document.GetValue<string>(SearchIndex.PrimaryTitle);
                                docs.Add(doc);
                            }
                        }
                        if (docs.Any())
                        {
                            response.Documents.AddRange(docs.OrderByDescending(x => x.Timestamp).Take(ConfigurationParameter.MaxRecentVisitedDocumentsShownOnHomepage).ToList());
                        }
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the unique documents ids.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns documents
        /// </returns>
        private IEnumerable<RecentlyOpenedDocument> GetDocuments(int userId, int siteId)
        {
            IEnumerable<RecentlyOpenedDocument> documents = null;
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var eventIds = new List<string>
                {
                EventType.DocumentAccessed.ToString(CultureInfo.InvariantCulture),
                EventType.LibraryCatalog.ToString(CultureInfo.InvariantCulture),
                EventType.OpenLibraryBook.ToString(CultureInfo.InvariantCulture),
                };
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = ConfigurationParameter.MaxDocumentsCount,
                FilterQueries = new List<ISolrQuery>
                {
                  new SolrMultipleValueFieldQuery(AppUsageIndex.EventId, eventIds) { Operator = QueryOperator.Or },
                  new SolrHasValueQuery(AppUsageIndex.DocumentId),
                  new SolrFieldQuery(AppUsageIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)),
                  new SolrFieldQuery(AppUsageIndex.SiteId, siteId.ToString(CultureInfo.InvariantCulture)),
                },
                Fields = new[] { AppUsageIndex.DocumentId, AppUsageIndex.Timestamp },
                OrderBy = new[] { new SortOrder(AppUsageIndex.Timestamp, SortingDirection.Desc) }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result != null && result.NumberFound > 0 && result.Documents != null && result.Documents.Count > 0)
            {
                documents = result.Documents.DistinctBy(document => document.GetValue<string>(AppUsageIndex.DocumentId)).Select(x => new RecentlyOpenedDocument { Title = string.Empty, DocumentId = x.GetValue<string>(AppUsageIndex.DocumentId), Timestamp = x.GetValue<DateTime?>(AppUsageIndex.Timestamp) });
            }
            return documents;
        }

        #endregion
    }
}