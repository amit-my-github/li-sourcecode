using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Exceptions;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Source information provider class
    /// </summary>
    public class SourceInformationProvider : BusinessBase, ISourceInformationProvider
    {
        #region Member variables

        /// <summary>
        /// The solr index searcher
        /// </summary>
        private readonly ISolrIndexSearcher _solrIndexSearcher;

        /// <summary>
        /// The result parser
        /// </summary>
        private readonly IResultParser _resultParser;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;
        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceInformationProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrIndexSearcher">The solr index searcher.</param>
        /// <param name="resultParser">The result parser.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public SourceInformationProvider(string subSiteCode, ISolrIndexSearcher solrIndexSearcher, IResultParser resultParser, IAppUserRepository appUserRepository, IAccessCodeFilterProvider accessCodeFilterProvider, ISolrSearcher solrSearcher)
        {
            _solrIndexSearcher = solrIndexSearcher;
            _resultParser = resultParser;
            _appUserRepository = appUserRepository;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
            Initialize();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public ICollection<string> Sources { get; private set; }

        /// <summary>
        /// Gets or sets the publication title ids.
        /// </summary>
        /// <value>
        /// The publication title ids.
        /// </value>
        public ICollection<int> PublicationTitleIds { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent access code filter.
        /// </summary>
        /// <value>
        /// Returns <c>true</c> if prevent access code filter; otherwise, <c>false</c>.
        /// </value>
        public bool PreventAccessCodeFilter { get; set; }

        /// <summary>
        /// Gets or sets the filter queries.
        /// </summary>
        /// <value>
        /// The filter queries.
        /// </value>
        public ICollection<ISolrQuery> FilterQueries { get; private set; }

        #endregion

        #region Methods
        private void Initialize()
        {
            Sources = new List<string>();
            PublicationTitleIds = new List<int>();
            FilterQueries = new List<ISolrQuery>();
        }

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _solrIndexSearcher.SubSiteCode = subSiteCode;
            _resultParser.SubSiteCode = subSiteCode;
            _accessCodeFilterProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _solrIndexSearcher.UiCultureCode = uiCultureCode;
            _resultParser.UiCultureCode = uiCultureCode;
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the source information by access right check.
        /// </summary>
        /// <returns>
        /// Returns source information 
        /// </returns>
        public List<SourceItem> GetSourceInformation()
        {
            Validate();
            if (Sources.Count == 0 && PublicationTitleIds.Count == 0)
            {
                throw new MissingDataException("No source available.");
            }
            _solrIndexSearcher.FilterQueries.Clear();
            SetParameters();
            _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source));
            _solrIndexSearcher.FilterQueries.Add(new SolrNotQuery(new SolrMultipleValueFieldQuery(SearchIndex.Source, ExcludedSources.Sources) {Operator = QueryOperator.Or}));
            _solrIndexSearcher.FilterQueries.Add(GetQuery());
            _solrIndexSearcher.FilterQueries.AddRange(FilterQueries);
            _solrIndexSearcher.Start = 0;
            _solrIndexSearcher.Rows = GetRows();
            var fields = new List<string> { SearchIndex.Id, SearchIndex.Source, SearchIndex.LanguageCode, SearchIndex.SourceType, SearchIndex.Url, SearchIndex.SourceId, SearchIndex.IssueNumber, SearchIndex.DatePublication, SearchIndex.Publisher, SearchIndex.SpecialFeatures };
            fields.AddRange(LanguageField.GetFields(SearchIndex.PrimaryTitle));
            fields.AddRange(LanguageField.GetFields(SearchIndex.SourceHf));
            fields.AddRange(LanguageField.GetFields(SearchIndex.SummaryText));
            fields.AddRange(LanguageField.GetFields(SearchIndex.LawArea));
            _solrIndexSearcher.Fields.Clear();
            _solrIndexSearcher.Fields.AddRange(fields);
            _solrIndexSearcher.SolrFixedParameters = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode);
            var result = _solrIndexSearcher.Execute();
            _resultParser.Parse(result, UserId);
            return _resultParser.Sources.OrderBy(s => s.Title).ToList();
        }

        /// <summary>
        /// Gets the source identifier.
        /// </summary>
        /// <returns>
        /// Returns source identifier
        /// </returns>
        public int GetSourceId()
        {
            Validate();
            if (Sources.Count == 0)
            {
                throw new MissingDataException("No source available.");
            }
            _solrIndexSearcher.FilterQueries.Clear();
            SetParameters();
            var sourceId = 0;
            _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source));
            _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.Source, Sources.First()));
            _solrIndexSearcher.Start = 0;
            _solrIndexSearcher.Rows = 1;
            _solrIndexSearcher.Fields.Clear();
            _solrIndexSearcher.Fields.AddRange(new[] { SearchIndex.SourceId });
            _solrIndexSearcher.SolrFixedParameters = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode);
            var result = _solrIndexSearcher.Execute();
            if (result?.Documents != null && result.Documents.Count > 0)
            {
                sourceId = result.Documents[0].GetValue<int?>(SearchIndex.SourceId) ?? 0;
            }
            return sourceId;
        }

        /// <summary>
        /// Gets the sources by access rights.
        /// </summary>
        /// <param name="sourceAccessRequest">The source access request.</param>
        /// <returns>Returns sources according to access rights.</returns>
        public ICollection<string> GetSourcesByAccessRights(SourceAccessRequest sourceAccessRequest)
        {
            if (sourceAccessRequest != null && sourceAccessRequest.UserId > 0 && sourceAccessRequest.Sources.Count > 0)
            {
                UserId = sourceAccessRequest.UserId;
                SetCompanyId();
                if (CompanyId.HasValue && CompanyId.Value > 0)
                {
                    _solrIndexSearcher.Rows = _solrIndexSearcher.Start = 0;
                    _solrIndexSearcher.FilterQueries.Clear();
                    _solrIndexSearcher.Fields.Clear();
                    _solrIndexSearcher.Query = SolrQuery.All;
                    var accessCodeFilter = _accessCodeFilterProvider.GetAllSubSiteFilterByCompany(CompanyId.Value);
                    if (!string.IsNullOrWhiteSpace(accessCodeFilter))
                    {
                        _solrIndexSearcher.FilterQueries.Add(new SolrQuery(accessCodeFilter));
                    }
                    var excludedSourcesSolrFilter = _accessCodeFilterProvider.GetExcludedSourcesSolrFilter();
                    if (!string.IsNullOrWhiteSpace(excludedSourcesSolrFilter))
                    {
                        _solrIndexSearcher.FilterQueries.Add(new SolrQuery(excludedSourcesSolrFilter));
                    }
                    _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source));
                    _solrIndexSearcher.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.Source, sourceAccessRequest.Sources) { Operator = QueryOperator.Or });
                    _solrIndexSearcher.Facet = new FacetParameters
                    {
                        Facets = new ISolrFacet[]
                        {
                            new SolrJsonFacet(SearchIndex.Source, JsonFacetType.Terms)
                            {
                                TermsFacetParameters = new JsonTermsFacetParameters(SearchIndex.Source)
                                {
                                    Limit = -1,
                                    MinCount = 1
                                }
                            }
                        }
                    };
                    var result = _solrIndexSearcher.Execute();
                    return ParseJsonFacets(result);
                }
            }
            return new List<string>();
        }

        /// <summary>
        /// Gets the source by code or publisher.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns Solr document
        /// </returns>
        public SolrDocument GetSourceByCodeOrPublisher(string source, string publisher)
        {
            SolrDocument document = null;
            if (!string.IsNullOrWhiteSpace(source) || !string.IsNullOrWhiteSpace(publisher))
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    Start = 0,
                    Rows = 1,
                    Fields = new[] { SearchIndex.IsbnIssn, SearchIndex.SourceType },
                    FilterQueries = new List<ISolrQuery>
                    {
                        new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                    }
                };
                queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
                if (!string.IsNullOrWhiteSpace(source))
                {
                    queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.Source, source));
                }
                if (!string.IsNullOrWhiteSpace(publisher))
                {
                    queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.Publisher, publisher));
                }
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                document = result?.Documents?.FirstOrDefault();
            }
            return document;
        }

        /// <summary>
        /// Parses the json facets.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>Returns the display codes after parsing facets</returns>
        private static ICollection<string> ParseJsonFacets(SolrResult result)
        {
            if (result?.JsonFacet != null && result.JsonFacet.Facets.HasItem())
            {
                var displayCodes = new List<string>();
                foreach (var facets in result.JsonFacet.Facets)
                {
                    displayCodes.AddRange(facets.Value.Buckets.Select(bucket => bucket.Value).ToList());
                }
                return displayCodes;
            }
            return new List<string>();
        }

        /// <summary>
        /// Gets the rows.
        /// </summary>
        /// <returns>
        /// Returns row count
        /// </returns>
        private int GetRows()
        {
            var count = 0;
            if (Sources.Count > 0)
            {
                count += Sources.Count;
            }
            if (PublicationTitleIds.Count > 0)
            {
                count += PublicationTitleIds.Count;
            }
            return count;
        }

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <returns>
        /// Returns solr query
        /// </returns>
        private ISolrQuery GetQuery()
        {
            var fieldQuery = new List<ISolrQuery>();
            if (Sources.Count > 0)
            {
                fieldQuery.Add(new SolrMultipleValueFieldQuery(SearchIndex.Source, Sources) { Operator = QueryOperator.Or });
            }
            if (PublicationTitleIds.Count > 0)
            {
                fieldQuery.Add(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, PublicationTitleIds.Select(p => p.ToString(CultureInfo.InvariantCulture)).ToList()) { Operator = QueryOperator.Or });
            }
            return new SolrMultipleCriteriaQuery(fieldQuery, QueryOperator.Or);
        }

        /// <summary>
        /// Sets the company identifier.
        /// </summary>
        private void SetCompanyId()
        {
            var userData = _appUserRepository.GetBasicInformation(UserId);
            if (userData != null)
            {
                CompanyId = userData.CompID;
            }
        }

        /// <summary>
        /// Sets the parameters.
        /// </summary>
        private void SetParameters()
        {
            if (CompanyId == null || CompanyId.Value == 0) SetCompanyId();
            if (CompanyId.HasValue && !PreventAccessCodeFilter)
            {
                var accessCodeFilter = _accessCodeFilterProvider.GetFilterByUser(UserId, CompanyId.Value);
                if (!string.IsNullOrWhiteSpace(accessCodeFilter))
                {
                    _solrIndexSearcher.FilterQueries.Add(new SolrQuery(accessCodeFilter));
                }
            }
        }
        
        /// <summary>
        /// Validates this instance.
        /// </summary>
        /// <exception cref="MissingDataException">User details are not available.</exception>
        private void Validate()
        {
            if (UserId == 0)
            {
                throw new MissingDataException("User details are not available.");
            }
        }

        #endregion
    }
}