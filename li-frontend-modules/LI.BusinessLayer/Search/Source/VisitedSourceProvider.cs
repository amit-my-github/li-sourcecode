using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Source;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Visited source list provider class
    /// </summary>
    public class VisitedSourceProvider : BusinessBase, IVisitedSourceProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="VisitedSourceProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public VisitedSourceProvider(string subSiteCode, ISolrSearcher solrSearcher)
        {
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the visited source by user.
        /// </summary>
        /// <param name="visitedSourceRequest">The visited source request.</param>
        /// <returns>
        /// Returns the list of source last visited
        /// </returns>
        public ICollection<VisitedSourceResponse> GetVisitedSourceByUser(VisitedSourceRequest visitedSourceRequest)
        {
            var visitedSourceResponse = new List<VisitedSourceResponse>();
            if (visitedSourceRequest != null && visitedSourceRequest.UserId > 0 && visitedSourceRequest.Sources.HasItem())
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryBuilder = new QueryBuilder(new SolrFieldQuery(AppUsageIndex.UserId, visitedSourceRequest.UserId.ToString(CultureInfo.InvariantCulture)))
                {
                    Rows = visitedSourceRequest.Sources.Count,
                    Fields = new[] { AppUsageIndex.VisitedSource, AppUsageIndex.Timestamp },
                    FilterQueries = new List<ISolrQuery>
                    {
                        new SolrFieldQuery(AppUsageIndex.EventId, EventType.VisitedSource.ToString(CultureInfo.InvariantCulture)),
                        new SolrNoCacheQuery(new SolrMultipleValueFieldQuery(AppUsageIndex.VisitedSource, visitedSourceRequest.Sources))
                    },
                    Grouping = new GroupingParameters
                    {
                        Fields = new[] { AppUsageIndex.VisitedSource },
                        Format = GroupingFormat.Simple,
                        Limit = 1,
                        OrderBy = new List<SortOrder>
                        {
                            new SortOrder(AppUsageIndex.Timestamp, SortingDirection.Desc)
                        }
                    }
                };
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result != null && result.GroupedResults[AppUsageIndex.VisitedSource] != null && result.GroupedResults[AppUsageIndex.VisitedSource].FlatResult.Documents != null && result.GroupedResults[AppUsageIndex.VisitedSource].FlatResult.Documents.Count > 0)
                {
                    visitedSourceResponse.AddRange(CheckLogDateAndPublicationDate(result.GroupedResults[AppUsageIndex.VisitedSource].FlatResult.Documents));
                }
            }
            return visitedSourceResponse;
        }

        /// <summary>
        /// Checks the log date and publication date.
        /// </summary>
        /// <param name="requestedSources">The requested sources.</param>
        /// <returns>
        /// Returns the list of sources visited by comparing the last visited date and latest publication date
        /// </returns>
        private ICollection<VisitedSourceResponse> CheckLogDateAndPublicationDate(ICollection<SolrDocument> requestedSources)
        {
            var visitedSource = new List<VisitedSourceResponse>();
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = requestedSources.Count,
                Fields = new[] { SearchIndex.Source, SearchIndex.DatePublication },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source),
                    new SolrNoCacheQuery(new SolrMultipleValueFieldQuery(SearchIndex.Source, requestedSources.Select(x => x.GetValue<string>(AppUsageIndex.VisitedSource)).ToList()))
                }
            };
            queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            visitedSource.AddRange(ParseVisitedSourceResponses(requestedSources, result));
            return visitedSource;
        }

        /// <summary>
        /// Parses the visited source responses.
        /// </summary>
        /// <param name="requestedSources">The requested sources.</param>
        /// <param name="result">The result.</param>
        /// <returns>Returns visited sources</returns>
        private static ICollection<VisitedSourceResponse> ParseVisitedSourceResponses(ICollection<SolrDocument> requestedSources, SolrResult result)
        {
            var visitedSources = new List<VisitedSourceResponse>();
            if (result?.Documents != null && result.Documents.Count > 0)
            {
                foreach (var source in result.Documents)
                {
                    var visitedSourceResponse = new VisitedSourceResponse();
                    var sourceName = requestedSources.ToList().Find(AppUsageIndex.VisitedSource, source.GetValue<string[]>(SearchIndex.Source)[0])[0];
                    if (sourceName != null)
                    {
                        var datePublication = source.GetValue<DateTime?>(SearchIndex.DatePublication);
                        visitedSourceResponse.Source = source.GetValue<string[]>(SearchIndex.Source)[0];
                        var dateTime = sourceName.GetValue<DateTime?>(AppUsageIndex.Timestamp);
                        var finalPublicationDate = datePublication?.ToUniversalTime();
                        visitedSourceResponse.IsNewDocumentAdded = finalPublicationDate.HasValue && dateTime.HasValue && finalPublicationDate.Value > dateTime.Value.Date;
                        if (finalPublicationDate.HasValue && visitedSourceResponse.IsNewDocumentAdded)
                        {
                            visitedSourceResponse.PublicationDate = finalPublicationDate;
                        }
                        visitedSources.Add(visitedSourceResponse);
                    }
                }
            }
            return visitedSources;
        }

        #endregion
    }
}