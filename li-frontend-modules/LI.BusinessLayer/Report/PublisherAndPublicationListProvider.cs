using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Report.SourceUsage;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.Source;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report
{
    /// <summary>
    /// Publisher and publication provider.
    /// </summary>
    public class PublisherAndPublicationListProvider : BusinessBase, IPublisherAndPublicationListProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The publisher repository
        /// </summary>
        private readonly IPublisherRepository _publisherRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The source provider
        /// </summary>
        private readonly ISourceProvider _sourceProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherAndPublicationListProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="publisherRepository">The publisher repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="sourceProvider">The source provider.</param>
        public PublisherAndPublicationListProvider(string subSiteCode, ISolrSearcher solrSearcher, IPublisherRepository publisherRepository, ICompanyRepository companyRepository, IAppUserRepository appUserRepository, ISourceProvider sourceProvider)
        {
            SubSiteCode = subSiteCode;
            _solrSearcher = solrSearcher;
            _publisherRepository = publisherRepository;
            _companyRepository = companyRepository;
            _appUserRepository = appUserRepository;
            _sourceProvider = sourceProvider;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets publisher with title.
        /// </summary>
        /// <returns>
        /// Returns the publisher and document source from solr.
        /// </returns>
        public ICollection<PublicationData> GetPublisherWithTitle()
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            var solrTime = 0;
            try
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeoutForSourceUsageReportExport);
                var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    Start = 0,
                    Rows = 0,
                    Facet = new FacetParameters
                    {
                        Facets = new ISolrFacet[]
                        {
                            new SolrFacetPivot
                            {
                                Fields = new[] {new PivotFieldCollection(AppUsageIndex.Publisher, AppUsageIndex.DocumentSource, AppUsageIndex.SourceType, AppUsageIndex.IsbnIssn) }
                            }
                        },
                        MinCount = 1,
                        Limit = -1
                    },
                    FilterQueries = new List<ISolrQuery>
                    {
                        new SolrHasValueQuery(AppUsageIndex.DocumentSource),
                        new SolrNotQuery(new SolrMultipleValueFieldQuery(AppUsageIndex.DocumentSource, ExcludedSources.Sources) {Operator = QueryOperator.Or}),
                        new SolrHasValueQuery(AppUsageIndex.PublisherSearch)
                    }
                };
                SetSolrShards(queryBuilder);
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                solrTime = result?.Header?.QueryTime ?? 0;
                return ParseAllPublisherWithTitleResult(result);
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Debug("SourceUsageLog - [GetPublisherWithTitle]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture) + " [SolrTime]: " + solrTime.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Gets the publication titles.
        /// </summary>
        /// <param name="publisherAndPublicationRequest">The publisher and publication request.</param>
        /// <returns>
        /// Returns the publication titles with display code.
        /// </returns>
        public Dictionary<string, string> GetPublicationTitles(PublisherAndPublicationRequest publisherAndPublicationRequest)
        {
            if (publisherAndPublicationRequest == null)
            {
                return new Dictionary<string, string>();
            }
            if (publisherAndPublicationRequest.LoggedInUserId > 0)
            {
                var publisherData = _publisherRepository.GetPublisherByUserId(publisherAndPublicationRequest.LoggedInUserId);
                if (publisherData != null)
                {
                    publisherAndPublicationRequest.Publisher = publisherData.Name;
                    if (publisherAndPublicationRequest.CompanyIds.Any())
                    {
                        var publisherId = publisherData.ID;
                        var companyData = _companyRepository.GetCompaniesByName(string.Empty, publisherId, true).Where(item => item.CompID == Convert.ToInt32(publisherAndPublicationRequest.CompanyIds[0])).ToList();
                        if (companyData.Count <= 0)
                        {
                            return new Dictionary<string, string>();
                        }
                    }
                }
            }
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = publisherAndPublicationRequest.CompanyIds.Any() ? new QueryBuilder(new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, publisherAndPublicationRequest.CompanyIds.Select(item => item.ToString(CultureInfo.InvariantCulture))))
                                   : new QueryBuilder(SolrQuery.All);
            queryBuilder.Start = 0;
            queryBuilder.Rows = 0;
            queryBuilder.Facet = new FacetParameters
            {
                Facets = new ISolrFacet[]
                        {
                            new SolrFacetField(AppUsageIndex.DocumentSource)
                        },
                MinCount = 1,
                Limit = -1
            };
            queryBuilder.FilterQueries = GetFilterQueries(_appUserRepository.IsPublisherUser(publisherAndPublicationRequest.LoggedInUserId), publisherAndPublicationRequest);
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return ParsePublicationTitleSearchResult(result, AppUsageIndex.DocumentSource);
        }

        /// <summary>
        /// Gets the publication titles.
        /// </summary>
        /// <param name="publicationRequest">The publication request.</param>
        /// <returns>
        /// Returns publication titles
        /// </returns>
        public IDictionary<string, string> GetPublicationTitles(PublicationRequest publicationRequest)
        {
            var publicationTitles = new Dictionary<string, string>();
            if (publicationRequest != null && publicationRequest.Publishers.HasItem())
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryBuilder = publicationRequest.CompanyIds.Any() ? new QueryBuilder(new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, publicationRequest.CompanyIds.Select(item => item.ToString(CultureInfo.InvariantCulture))))
                    : new QueryBuilder(SolrQuery.All);
                queryBuilder.Start = 0;
                queryBuilder.Rows = 0;
                queryBuilder.Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrFacetField(AppUsageIndex.DocumentSource)
                    },
                    MinCount = 1,
                    Limit = -1
                };
                queryBuilder.FilterQueries = new List<ISolrQuery> { new SolrMultipleValueFieldQuery(AppUsageIndex.PublisherSearch, publicationRequest.Publishers) };
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                var parsedPublicationTitles = ParsePublicationTitleSearchResult(result, AppUsageIndex.DocumentSource);
                if (parsedPublicationTitles.HasItem())
                {
                    publicationTitles.AddRange(parsedPublicationTitles.OrderBy(x => x.Value).ToList());
                }
            }
            return publicationTitles;
        }

        /// <summary>
        /// Gets the publishers of companies.
        /// </summary>
        /// <param name="companies">The companies.</param>
        /// <returns>
        /// Returns publisher based on company logs
        /// </returns>
        public ICollection<string> GetPublishersOfCompanies(ICollection<int> companies)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = companies.HasItem() ? new QueryBuilder(new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, companies.Select(item => item.ToString(CultureInfo.InvariantCulture)))) : new QueryBuilder(SolrQuery.All);
            queryBuilder.Start = 0;
            queryBuilder.Rows = 0;
            queryBuilder.Facet = new FacetParameters
            {
                Facets = new ISolrFacet[]
                {
                    new SolrFacetField(AppUsageIndex.Publisher)
                },
                MinCount = 1,
                Limit = -1
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return ParsePublisherSearchResult(result, AppUsageIndex.Publisher);
        }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <returns>
        /// Returns publishers 
        /// </returns>
        public ICollection<string> GetPublishers()
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[] { new SolrFacetField(AppUsageIndex.Publisher) },
                    MinCount = 1,
                    Limit = -1
                },
                FilterQueries = new List<ISolrQuery> { new SolrHasValueQuery(AppUsageIndex.PublisherSearch) }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return ParsePublisherSearchResult(result, AppUsageIndex.Publisher);
        }

        /// <summary>
        /// Gets all publishers.
        /// </summary>
        /// <param name="publisherAndPublicationRequest">The publisher and publication request.</param>
        /// <returns>
        /// Returns the list of all publishers.
        /// </returns>
        public List<string> GetPublishers(PublisherAndPublicationRequest publisherAndPublicationRequest)
        {
            if (publisherAndPublicationRequest == null)
            {
                return new List<string>();
            }
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = publisherAndPublicationRequest.CompanyIds.Any() ? new QueryBuilder(new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, publisherAndPublicationRequest.CompanyIds.Select(item => item.ToString(CultureInfo.InvariantCulture))))
                                   : new QueryBuilder(SolrQuery.All);
            queryBuilder.Start = 0;
            queryBuilder.Rows = 0;
            queryBuilder.Facet = new FacetParameters
            {
                Facets = new ISolrFacet[]
                        {
                            new SolrFacetField(AppUsageIndex.Publisher)
                        },
                MinCount = 1,
                Limit = -1
            };

            queryBuilder.FilterQueries = new List<ISolrQuery>
            {
                !string.IsNullOrWhiteSpace(publisherAndPublicationRequest.Publisher) ? new SolrStartWithQuery(AppUsageIndex.PublisherSearch, publisherAndPublicationRequest.Publisher) : (ISolrQuery)new SolrHasValueQuery(AppUsageIndex.PublisherSearch)
            };

            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return ParsePublisherSearchResult(result, AppUsageIndex.Publisher);
        }

        /// <summary>
        /// Gets the source types.
        /// </summary>
        /// <returns>
        /// Returns the list of the source type data.
        /// </returns>
        public ICollection<SourceTypeData> GetSourceTypes()
        {
            var sourceTypes = new List<SourceTypeData>();
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters { Facets = new ISolrFacet[] { new SolrFacetField(SearchIndex.SourceType) }, MinCount = 1, Limit = -1 },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source), new SolrNotQuery(new SolrMultipleValueFieldQuery(SearchIndex.Source, ExcludedSources.Sources) { Operator = QueryOperator.Or })
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result?.FacetFields != null && result.FacetFields.HasItem() && result.FacetFields.ContainsKey(SearchIndex.SourceType))
            {
                sourceTypes.AddRange(result.FacetFields[SearchIndex.SourceType].OrderBy(x => x.Key).Select(item => new SourceTypeData { Text = SourceUtility.GetText(item.Key, UiCultureCode), Type = item.Key }));
            }
            return sourceTypes;
        }

        /// <summary>
        /// Gets the filter queries.
        /// </summary>
        /// <param name="isPublisherUser">if user is publisher or not.</param>
        /// <param name="publisherAndPublicationRequest">The publisher and publication request.</param>
        /// <returns>Return the filter query</returns>
        private ICollection<ISolrQuery> GetFilterQueries(bool isPublisherUser, PublisherAndPublicationRequest publisherAndPublicationRequest)
        {
            var query = new List<ISolrQuery>
            {
                string.IsNullOrWhiteSpace(publisherAndPublicationRequest.Publisher) || string.Equals(publisherAndPublicationRequest.Publisher, "0", StringComparison.OrdinalIgnoreCase)
                    ? (ISolrQuery) new SolrHasValueQuery(AppUsageIndex.PublisherSearch)
                    : new SolrStartWithQuery(AppUsageIndex.PublisherSearch, publisherAndPublicationRequest.Publisher),
                !string.IsNullOrWhiteSpace(publisherAndPublicationRequest.PublicationTitle)
                    ? (ISolrQuery) new SolrStartWithQuery(AppUsageIndex.DocumentSourceSearch, publisherAndPublicationRequest.PublicationTitle)
                    : new SolrHasValueQuery(AppUsageIndex.DocumentSourceSearch)
            };
            if (isPublisherUser)
            {
                var sources = _sourceProvider.GetSources(publisherAndPublicationRequest.Publisher, publisherAndPublicationRequest.LoggedInUserId);
                if (sources.Count > 0)
                {
                    query.Add(new SolrNotQuery(new SolrMultipleValueFieldQuery(AppUsageIndex.DocumentSource, sources) { Operator = QueryOperator.Or }));
                }
            }
            return query;
        }

        /// <summary>
        /// Parses the search result of publisher.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="facetField">The facet field.</param>
        /// <returns>
        /// Returns the list of publisher.
        /// </returns>
        private static List<string> ParsePublisherSearchResult(SolrResult result, string facetField)
        {
            if (result?.FacetFields != null && result.FacetFields.Count > 0 && result.FacetFields.ContainsKey(facetField))
            {
                var solrFacetData = result.FacetFields[facetField].Where(item => !string.IsNullOrWhiteSpace(item.Key)).ToList();
                if (solrFacetData.Any())
                {
                    return solrFacetData.Select(keyValuePair => keyValuePair.Key).OrderBy(publisherName => publisherName).Distinct().ToList();
                }
            }
            return new List<string>();
        }

        /// <summary>
        /// Parses the search result of publication titles.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="facetField">The facet field.</param>
        /// <returns>
        /// Returns the list of publication titles with display code.
        /// </returns>
        private Dictionary<string, string> ParsePublicationTitleSearchResult(SolrResult result, string facetField)
        {
            if (result?.FacetFields != null && result.FacetFields.Count > 0 && result.FacetFields.ContainsKey(facetField))
            {
                var solrFacetData = result.FacetFields[facetField].Where(item => !string.IsNullOrWhiteSpace(item.Key)).ToList();
                if (solrFacetData.Any())
                {
                    var facetData = solrFacetData.Select(keyValuePair => keyValuePair.Key.ToUpper(CultureInfo.InvariantCulture)).Distinct().ToList();
                    var publicationTitles = new Dictionary<string, string>();
                    var publicationTitlesForPublisherReport = _publisherRepository.GetPublicationTitles();
                    foreach (var item in facetData)
                    {
                        var allPublicationTitles = publicationTitlesForPublisherReport.Find(publication => string.Equals(publication.Displaycode, item, StringComparison.OrdinalIgnoreCase));
                        if (allPublicationTitles != null)
                        {
                            publicationTitles.Add(allPublicationTitles.Displaycode, string.Equals(allPublicationTitles.Name.Trim(), allPublicationTitles.Displaycode.Trim(), StringComparison.OrdinalIgnoreCase) ? allPublicationTitles.Displaycode : string.Format(CultureInfo.InvariantCulture, "{0}-{1}", allPublicationTitles.Displaycode, allPublicationTitles.Name));
                        }
                        else
                        {
                            publicationTitles.Add(item, item);
                        }
                    }
                    return publicationTitles;
                }
            }
            return new Dictionary<string, string>();
        }

        /// <summary>
        /// Parses all publisher with title result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>Returns the solr list of publisher and document source result.</returns>
        private ICollection<PublicationData> ParseAllPublisherWithTitleResult(SolrResult result)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                var publications = new List<PublicationData>();
                if (result.FacetPivots != null && result.FacetPivots.Count > 0)
                {
                    var solrFacetData = (from item in result.FacetPivots["Publisher,DocumentSource,SourceType,ISBNISSN"] select item).ToList();
                    if (solrFacetData.Any())
                    {
                        var publicationTitles = _publisherRepository.GetPublicationTitles();
                        var pivotData = solrFacetData.Where(x => x.ChildPivots != null && x.ChildPivots.Count > 0).Select(x => x).ToList();
                        if (publicationTitles != null)
                        {
                            publications.AddRange(GetPublicationData(publicationTitles, pivotData));
                        }
                        var processedSources = GetProcessedSources(publications);
                        foreach (var dr in publicationTitles ?? new List<PublicationTitleDTO>())
                        {
                            var keyName = GetKeyFormat(dr.PublisherName, dr.Displaycode);
                            if (processedSources.ContainsKey(keyName)) continue;
                            publications.Add(new PublicationData { PublisherName = dr.PublisherName, DisplayCode = dr.Displaycode, PublicationTitle = dr.Name });
                            processedSources.Add(keyName, 0);
                        }
                        return publications;
                    }
                }
                return publications;
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Debug("SourceUsageLog - [ParseAllPublisherWithTitleResult]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Gets the processed sources.
        /// </summary>
        /// <param name="publications">The publications.</param>
        /// <returns>
        /// Returns processed sources
        /// </returns>
        private static Dictionary<string, int> GetProcessedSources(ICollection<PublicationData> publications)
        {
            return publications.Select(x => GetKeyFormat(x.PublisherName, x.DisplayCode)).Distinct().ToDictionary(x => x, x => 0);
        }

        /// <summary>
        /// Gets the key format.
        /// </summary>
        /// <param name="publisher">The publisher.</param>
        /// <param name="displayCode">The display code.</param>
        /// <returns>
        /// Returns key
        /// </returns>
        private static string GetKeyFormat(string publisher, string displayCode)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0}±{1}", publisher != null ? publisher.Trim() : string.Empty, displayCode != null ? displayCode.Trim() : string.Empty);
        }

        /// <summary>
        /// Gets the publication data.
        /// </summary>
        /// <param name="publicationTitles">The publication titles.</param>
        /// <param name="solrFacetData">The solr facet data.</param>
        /// <returns>
        /// Returns Publication data
        /// </returns>
        private static ICollection<PublicationData> GetPublicationData(ICollection<PublicationTitleDTO> publicationTitles, ICollection<Pivot> solrFacetData)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            var solrFacetDataCount = 0;
            var sourceDataCount = 0;
            try
            {
                var publications = new List<PublicationData>();
                solrFacetDataCount = solrFacetData.Count;
                var publicationTitleData = ConvertToPublicationTitlesDictionary(publicationTitles);
                foreach (var item in solrFacetData.Where(x => x.ChildPivots.HasItem()))
                {
                    foreach (var source in item.ChildPivots.Where(x => !string.IsNullOrWhiteSpace(x.Value)))
                    {
                        var publicationData = new PublicationData { PublisherName = item.Value, DisplayCode = source.Value, PublicationTitle = source.Value };
                        if (publicationTitleData.ContainsKey(source.Value))
                        {
                            var publicationTitle = publicationTitleData[source.Value];
                            publicationData.PublicationTitle = publicationTitle != null ? publicationTitle.Name : source.Value;
                        }
                        if (source.ChildPivots.HasItem())
                        {
                            foreach (var sourceTypePivot in source.ChildPivots)
                            {
                                publicationData.SourceType = sourceTypePivot.Value;
                                if (sourceTypePivot.ChildPivots.HasItem())
                                {
                                    var isbn = sourceTypePivot.ChildPivots.Where(doc => !string.IsNullOrWhiteSpace(doc.Value)).Select(doc => doc.Value).FirstOrDefault();
                                    publicationData.Isbn = isbn;
                                }
                            }
                        }
                        publications.Add(publicationData);
                    }
                }
                return publications;
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Debug("SourceUsageLog - [GetPublicationData]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture) + " [solrFacetDataCount]: " + solrFacetDataCount.ToString(CultureInfo.InvariantCulture) + " [sourceDataCount]: " + sourceDataCount.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Convert to publication titles dictionary
        /// </summary>
        /// <param name="publicationTitles">The publication titles</param>
        /// <returns>Returns publication titles dictionary</returns>
        private static Dictionary<string, PublicationTitleDTO> ConvertToPublicationTitlesDictionary(ICollection<PublicationTitleDTO> publicationTitles)
        {
            var publicationTitlesDictionary = new Dictionary<string, PublicationTitleDTO>(StringComparer.OrdinalIgnoreCase);
            if (publicationTitles.HasItem())
            {
                foreach (var publicationTitle in publicationTitles)
                {
                    if (!publicationTitlesDictionary.ContainsKey(publicationTitle.Displaycode))
                    {
                        publicationTitlesDictionary.Add(publicationTitle.Displaycode, publicationTitle);
                    }
                }
            }
            return publicationTitlesDictionary;
        }

        /// <summary>
        /// Sets the solr shards.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        private void SetSolrShards(QueryBuilder queryBuilder)
        {
            var shards = SolrUrlProvider.GetLoggingIndexShards(SubSiteCode);
            if (shards.Count > 0)
            {
                queryBuilder.ShardParameters = new ShardParameters(ShardSeparator.Combine, shards);
            }
        }

        #endregion
    }
}
