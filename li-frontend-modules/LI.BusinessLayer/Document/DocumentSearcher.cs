using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Document;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Document searcher class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IDocumentSearcher" />
    public class DocumentSearcher: BusinessBase, IDocumentSearcher
    {
        #region Member variables
        
        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The navigation request processor
        /// </summary>
        private readonly INavigationRequestProcessor _navigationRequestProcessor;

        /// <summary>
        /// The document searcher unit of work
        /// </summary>
        private readonly IDocumentSearcherUnitOfWork _documentSearcherUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentSearcher" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="navigationRequestProcessor">The navigation request processor.</param>
        /// <param name="documentSearcherUnitOfWork">The document searcher unit of work.</param>
        public DocumentSearcher(string subSiteCode, IAccessCodeFilterProvider accessCodeFilterProvider, ISolrSearcher solrSearcher, INavigationRequestProcessor navigationRequestProcessor, IDocumentSearcherUnitOfWork documentSearcherUnitOfWork)
        {
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _solrSearcher = solrSearcher;
            _navigationRequestProcessor = navigationRequestProcessor;
            _documentSearcherUnitOfWork = documentSearcherUnitOfWork;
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
            _navigationRequestProcessor.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
            _navigationRequestProcessor.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the content of the modified.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return modified content
        /// </returns>
        public ModifiedContentResponse GetModifiedContent(ModifiedContentRequest request)
        {
            ModifiedContentResponse response = null;
            if (request != null && request.UserId > 0)
            {
                var publishers = GetPublishers(request.UserId);
                if (publishers.HasItem() && request.FromDate != DateTime.MinValue && request.ToDate != DateTime.MinValue)
                {
                    var baseQuery = new SolrRangeQuery<SolrDate>(SearchIndex.DateModification, new SolrDate(request.FromDate), new SolrDate(request.ToDate));
                    
                    var queryBuilder = new QueryBuilder(baseQuery)
                    {
                        Start = request.Start,
                        Rows = request.Rows,
                        FilterQueries = GetFilterQueries(request.FilterQueries),
                        OrderBy = new List<SortOrder>{new SortOrder(SearchIndex.DateModification, SortingDirection.Desc)}
                    };
                    queryBuilder.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.Publisher, publishers));
                    var result = Search(queryBuilder, request.UserId);
                    response = ParseModifiedContentResult(result);
                } 
            }
            return response;
        }

        /// <summary>
        /// Gets the content of the deleted.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns deleted content</returns>
        public DeletedContentResponse GetDeletedContent(DeletedContentRequest request)
        {
            DeletedContentResponse response = null;
            if (request != null)
            {
                _documentSearcherUnitOfWork.DocumentMetadataRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var startRow = request.Start + 1;
                var endRow = request.Start + request.Rows;
                var deletedContentTables = _documentSearcherUnitOfWork.DocumentMetadataRepository.GetDeletedDocuments(request.FromDate, request.ToDate, startRow, endRow);
                if (deletedContentTables.HasData())
                {
                    response = new DeletedContentResponse {Count = deletedContentTables.Tables[0].Rows[0].Field<int>("TotalCount")};
                    if (deletedContentTables.HasData(1))
                    {
                        response.DocumentIds.AddRange(deletedContentTables.Tables[1].AsEnumerable().Select(x => x.Field<long>("DocumentId").ToString(CultureInfo.InvariantCulture)).ToList());
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Searches the specified query builder.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return search result</returns>
        private SolrResult Search(QueryBuilder queryBuilder, int userId)
        {
            SolrResult result = null;
            if (queryBuilder != null && userId > 0)
            {
                var companyId = _documentSearcherUnitOfWork.AppUserRepository.GetBasicInformation(userId)?.CompID ?? 0;
                queryBuilder.Fields = new[] { SearchIndex.Id };
                var accessCodeFilter = _accessCodeFilterProvider.GetFilterByUser(userId, companyId);
                if (!string.IsNullOrWhiteSpace(accessCodeFilter))
                {
                    queryBuilder.FilterQueries.Add(new SolrQuery(accessCodeFilter));
                }
                var excludedSourcesSolrFilter = _accessCodeFilterProvider.GetExcludedSourcesSolrFilter();
                if (!string.IsNullOrWhiteSpace(excludedSourcesSolrFilter))
                {
                    queryBuilder.FilterQueries.Add(new SolrQuery(excludedSourcesSolrFilter));
                }

                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            }
            return result;
        }

        /// <summary>
        /// Parses the document search result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>
        /// Returns Search document response
        /// </returns>
        private static ModifiedContentResponse ParseModifiedContentResult(SolrResult result)
        {
            var response = new ModifiedContentResponse();
            if (result != null)
            {
                response.Count = result.NumberFound;
                if (result.Documents != null && result.Documents.Count > 0)
                {
                    response.DocumentIds.AddRange(result.Documents.Select(x => x.GetValue<string>(SearchIndex.Id)).ToList());
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the filter queries.
        /// </summary>
        /// <param name="queries">The queries.</param>
        /// <returns>
        /// Returns standard filter query.
        /// </returns>
        private ICollection<ISolrQuery> GetFilterQueries(ICollection<string> queries)
        {
            var filterQueries = new List<ISolrQuery>{new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Default)};
            if (queries.HasItem())
            {
                _navigationRequestProcessor.Navigations.Clear();
                _navigationRequestProcessor.Navigations.AddRange(queries);
                _navigationRequestProcessor.Process();
                if (_navigationRequestProcessor.Filters.HasItem())
                {
                    filterQueries.AddRange(_navigationRequestProcessor.Filters);
                }
            }
            return filterQueries;
        }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns publishers
        /// </returns>
        private ICollection<string> GetPublishers(int userId)
        {
            var publishers = new List<string>();
            if (userId > 0)
            {
                var accessiblePublisher = _documentSearcherUnitOfWork.ContentApiPublisherAccessRepository.GetPublisherAccessByUserId(userId);
                if (accessiblePublisher.HasItem())
                {
                    publishers.AddRange(accessiblePublisher);
                }
            }
            return publishers;
        }

        #endregion

    }
}
