using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Document provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IDocumentProvider" />
    public class DocumentProvider : BusinessBase, IDocumentProvider
    {

        #region Member variables

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The solr document parser
        /// </summary>
        private readonly ISolrDocumentParser _solrDocumentParser;

        /// <summary>
        /// The boost query format
        /// </summary>
        private const string BoostQueryFormat = "map(query($d{0}),0,0,0,{1}),";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="solrDocumentParser">The solr document parser.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public DocumentProvider(string subSiteCode, ISolrSearcher solrSearcher, IAccessCodeFilterProvider accessCodeFilterProvider, ISolrDocumentParser solrDocumentParser, IAppUserRepository appUserRepository)
        {
            _solrSearcher = solrSearcher;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _solrDocumentParser = solrDocumentParser;
            _appUserRepository = appUserRepository;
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
            _solrDocumentParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
            _solrDocumentParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Searches the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return search response.
        /// </returns>
        public SearchResponse Search(EmailSearchResultRequest request)
        {
            var response = new SearchResponse();
            request.CompanyId = _appUserRepository.GetCompanyId(request.UserId) ?? 0;
            var result = PerformSearch(request);
            ParseDocuments(request, response, result);
            return response;
        }

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns solr result with document(s).
        /// </returns>
        private SolrResult PerformSearch(EmailSearchResultRequest request)
        {
            SolrResult result = null;
            if (request.UserId > 0 && request.CompanyId > 0)
            {
                var documents = GetFilteredDocuments(request);
                if (documents.HasItem())
                {
                    var queryBuilder = new QueryBuilder(new SolrQuery("_query_:{!func}$sortFunc"))
                    {
                        Start = 0,
                        Rows = documents.Count,
                        FilterQueries = GetFilterQueries(request),
                        ExtraParams = GetExtraParameters(documents),
                        Fields = new List<string>(SearchField.GetFields(UiCultureCode))
                    };
                    queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
                    var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                    result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                }
            }
            return result;
        }

        /// <summary>
        /// Gets the filtered documents which doesn't have any pending dossier note records.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns filtered documents which doesn't have any pending dossier note records.</returns>
        private static ICollection<EmailResultDocumentMetadata> GetFilteredDocuments(EmailSearchResultRequest request)
        {
            return request.SelectedDocuments.Where(s => string.IsNullOrWhiteSpace(s.SpecialDocumentType) || string.Equals(s.SpecialDocumentType, DossierDocumentType.General, StringComparison.OrdinalIgnoreCase) || string.Equals(s.SpecialDocumentType, DossierDocumentType.Catalog, StringComparison.OrdinalIgnoreCase) || (string.Equals(s.SpecialDocumentType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase) && !(s.IsPendingNote.HasValue && s.IsPendingNote.Value))).Distinct().ToList();
        }


        /// <summary>
        /// Gets the access code filter queries.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns access code filter query list based on request.</returns>
        private ICollection<ISolrQuery> GetFilterQueries(EmailSearchResultRequest request)
        {
            var filterQueries = new List<ISolrQuery>();
            if (!(request.DossierId.HasValue && request.DossierId.Value > 0))
            {
                filterQueries.Add(new SolrQuery(ConfigurationParameter.SearchVisibilityFilter));
            }
            var documentIds = GetFilteredDocuments(request)?.Select(s => s.DocumentId).ToList();
            if (documentIds.HasItem())
            {
                filterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.Id, documentIds) { Operator = QueryOperator.Or });
                if (request.DossierId.HasValue && request.DossierId.Value > 0)
                {
                    var dossierAccessCodeFilter = _accessCodeFilterProvider.GetAllSubSiteFilterForDossierByUser(request.UserId, request.CompanyId, request.DossierId.Value);
                    if (!string.IsNullOrWhiteSpace(dossierAccessCodeFilter))
                    {
                        filterQueries.Add(new SolrQuery(dossierAccessCodeFilter));
                    }
                }
                else
                {
                    var accessCodeFilter = _accessCodeFilterProvider.GetFilterByUser(request.UserId, request.CompanyId);
                    if (!string.IsNullOrWhiteSpace(accessCodeFilter))
                    {
                        filterQueries.Add(new SolrQuery(accessCodeFilter));
                    }
                }
                var excludedSourcesSolrFilter = _accessCodeFilterProvider.GetExcludedSourcesSolrFilter();
                if (!string.IsNullOrWhiteSpace(excludedSourcesSolrFilter))
                {
                    filterQueries.Add(new SolrQuery(excludedSourcesSolrFilter));
                }
            }
            return filterQueries;
        }

        /// <summary>
        /// Gets the extra parameters.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <returns>
        /// Returns extra parameters which has boosted sorting query.
        /// </returns>
        private static ICollection<KeyValuePair<string, string>> GetExtraParameters(ICollection<EmailResultDocumentMetadata> documents)
        {
            var extraParameters = new List<KeyValuePair<string, string>>();
            if (documents.HasItem())
            {
                var resultDocumentMappingIds = new List<KeyValuePair<string, string>>();
                var functionalQuery = new StringBuilder();
                var count = 1;
                foreach (var document in documents)
                {
                    functionalQuery.Append(string.Format(CultureInfo.InvariantCulture, BoostQueryFormat, count, ConfigurationParameter.MaxResultsAllowedToShareViaMultipleSelection - count));
                    resultDocumentMappingIds.Add(new KeyValuePair<string, string>(string.Format(CultureInfo.InvariantCulture, "d{0}", count.ToString(CultureInfo.InvariantCulture)), string.Format(CultureInfo.InvariantCulture, "ID:{0}", document.DocumentId)));
                    count++;
                }
                var sortFunctionalQuery = functionalQuery.ToString();
                extraParameters.Add(new KeyValuePair<string, string>("sortFunc", string.Format(CultureInfo.InvariantCulture, "sum({0})", !string.IsNullOrWhiteSpace(sortFunctionalQuery) ? sortFunctionalQuery.Substring(0, sortFunctionalQuery.Length - 1) : sortFunctionalQuery)));
                extraParameters.AddRange(resultDocumentMappingIds);
            }
            return extraParameters;
        }

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <param name="result">The result.</param>
        /// <returns>
        /// Returns parsed documents.
        /// </returns>
        private void ParseDocuments(EmailSearchResultRequest request, SearchResponse response, SolrResult result)
        {
            if (result != null && result.Documents.HasItem())
            {
                _solrDocumentParser.ExpandedResults.Clear();
                _solrDocumentParser.TopResults.Clear();
                _solrDocumentParser.SearchType = request.SearchType;
                _solrDocumentParser.CompanyId = request.CompanyId;
                _solrDocumentParser.UserId = request.UserId;
                _solrDocumentParser.DossierId = request.DossierId;
                _solrDocumentParser.IncludeSearchTypeInUrl = true;
                _solrDocumentParser.PreventDocumentLinks = true;
                _solrDocumentParser.PreventAlternativePublications = true;
                response.Documents.AddRange(_solrDocumentParser.Parse(result.Documents));
            }
        }

        #endregion
    }
}