using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.IO;
using LI.Core.Solr.Field;
using LI.Data.Repository.Document;
using LI.Model.BusinessModel.Documents;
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
using System.IO;
using System.Linq;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Highlighting data provider class
    /// </summary>
    public class HighlightingDataProvider : BusinessBase, IHighlightingDataProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The highlight document repository
        /// </summary>
        private readonly IHighlightDocumentRepository _highlightDocumentRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HighlightingDataProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="highlightDocumentRepository">The highlight document repository.</param>
        public HighlightingDataProvider(string subSiteCode, ISolrSearcher solrSearcher, IHighlightDocumentRepository highlightDocumentRepository)
        {
            _solrSearcher = solrSearcher;
            _highlightDocumentRepository = highlightDocumentRepository;
            ExcludedFilters = new List<string>();
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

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
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether boolean wildcard search.
        /// </summary>
        /// <value>
        /// <c>true</c> if boolean wildcard search; otherwise, <c>false</c>.
        /// </value>
        public bool BooleanWildcardSearch { get; set; }

        /// <summary>
        /// Gets or sets the document ids.
        /// </summary>
        /// <value>
        /// The document ids.
        /// </value>
        public ICollection<string> DocumentIds { get; set; }

        /// <summary>
        /// Gets or sets the excluded filters.
        /// </summary>
        /// <value>
        /// The excluded filters.
        /// </value>
        public ICollection<string> ExcludedFilters { get; private set; }

        #endregion

        #region Methods

        /// <summary>
        /// Executes this instance.
        /// </summary>
        /// <returns>
        /// Returns highlighted data
        /// </returns>
        public ICollection<DocumentSnippet> Execute()
        {
            ICollection<DocumentSnippet> documentSnippets = new List<DocumentSnippet>();
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = SearchText, BooleanWildcardSearch = BooleanWildcardSearch, Language = UiCultureCode }, SubSiteCode);
                var queryBuilder = new QueryBuilder(new SolrQuery(queryConstructor.Query))
                {
                    Start = 0,
                    Rows = DocumentIds.Count,
                    Fields = new List<string> { SearchIndex.Id },
                    FilterQueries = new List<ISolrQuery> { new SolrNoCacheQuery(new SolrMultipleValueFieldQuery(SearchIndex.Id, DocumentIds) { Operator = QueryOperator.Or }) },
                    Highlighting = new HighlightingParameters(),
                    ExtraParams = new List<KeyValuePair<string, string>>()
                };
                if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
                {
                    queryBuilder.ExtraParams.AddRange(queryConstructor.QueryParameters);
                }
                ICollection<string> highlightingFields = null;
                if (queryConstructor.HighlightParameters != null && queryConstructor.HighlightParameters.Count > 0)
                {
                    queryBuilder.ExtraParams.AddRange(queryConstructor.HighlightParameters);
                    var fields = queryConstructor.HighlightParameters.Where(x => string.Equals(x.Key, QueryStringParameter.HighlightingFields, StringComparison.Ordinal)).Select(x => x.Value).FirstOrDefault();
                    highlightingFields = ParseField(fields);
                }
                queryBuilder.ExcludedFilterQueries = new List<ISolrQuery>
                {
                    new SolrQuery("*")
                };
                queryBuilder.ParseQueryString(SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty));
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                foreach (var documentId in DocumentIds)
                {
                    var documentSnippet = ParseResult(result, highlightingFields, documentId);
                    if (documentSnippet != null)
                    {
                        documentSnippets.Add(documentSnippet);
                    }
                }
            }
            return documentSnippets;
        }

        /// <summary>
        /// Gets the document snippets.
        /// </summary>
        /// <returns>
        /// Returns highlighted data
        /// </returns>
        public ICollection<DocumentSnippet> GetSnippets()
        {
            ICollection<DocumentSnippet> documentSnippets = new List<DocumentSnippet>();
            if (!string.IsNullOrWhiteSpace(SearchText) && !string.Equals(Highlight.AllDocumentSearchText, SearchText, StringComparison.Ordinal))
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = SearchText, BooleanWildcardSearch = BooleanWildcardSearch, Language = UiCultureCode }, SubSiteCode);
                var queryBuilder = new QueryBuilder(new SolrQuery(queryConstructor.Query))
                {
                    Start = 0,
                    Rows = DocumentIds.Count,
                    Fields = new[] { SearchIndex.Id },
                    FilterQueries = new List<ISolrQuery> { new SolrNoCacheQuery(new SolrMultipleValueFieldQuery(SearchIndex.Id, DocumentIds) { Operator = QueryOperator.Or }) },
                    Highlighting = new HighlightingParameters()
                    {
                        Snippets = Highlight.SnippetsCount,
                        FragmentSize = Highlight.SnippetFragmentSize
                    },
                    ExtraParams = new List<KeyValuePair<string, string>>()
                };
                if(ExcludedFilters.Count > 0)
                {
                    foreach (var excludedFilter in ExcludedFilters.Where(excludedFilter => NavigationUtility.IsValidFilter(excludedFilter)))
                    {
                        queryBuilder.ExcludedFilterQueries = new List<ISolrQuery>
                        {
                            new SolrQuery(excludedFilter)
                        };
                    }
                }
                if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
                {
                    queryBuilder.ExtraParams.AddRange(queryConstructor.QueryParameters);
                }
                ICollection<string> highlightingFields = null;
                if (queryConstructor.HighlightParameters != null && queryConstructor.HighlightParameters.Count > 0)
                {
                    queryBuilder.ExtraParams.AddRange(queryConstructor.HighlightParameters);
                    var fields = queryConstructor.HighlightParameters.Where(x => string.Equals(x.Key, QueryStringParameter.HighlightingFields, StringComparison.Ordinal)).Select(x => x.Value).FirstOrDefault();
                    highlightingFields = ParseField(fields);
                }
                queryBuilder.ParseQueryString(SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty));
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                foreach (var documentId in DocumentIds)
                {
                    var documentSnippet = ParseResult(result, highlightingFields, documentId);
                    if (documentSnippet != null)
                    {
                        documentSnippets.Add(documentSnippet);
                    }
                }
            }
            return documentSnippets;
        }

        /// <summary>
        /// Gets the document snippets.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns documentSnippets
        /// </returns>
        public ICollection<DocumentSnippet> GetDocumentSnippets(DocumentSnippetsRequest request)
        {
            DocumentIds = request.DocumentIds;
            SearchText = request.SearchText;
            UserId = request.UserId;
            CompanyId = request.CompanyId;
            BooleanWildcardSearch = request.IsBooleanWildcardSearch;
            ExcludedFilters = request.ExcludedFilters;
            return GetSnippets();
        }

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="highlightingFields">The highlighting fields.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns highlighted data
        /// </returns>
        private static DocumentSnippet ParseResult(SolrResult result, ICollection<string> highlightingFields, string documentId)
        {
            var highlightedData = new DocumentSnippet { DocumentId = documentId };
            if (result != null && result.HighlightedDocuments != null && result.HighlightedDocuments.Count > 0 && highlightingFields != null && highlightingFields.Count > 0)
            {
                foreach (var field in highlightingFields)
                {
                    var highlightedFieldData = result.HighlightedDocuments.GetTexts(documentId, field);
                    if (highlightedFieldData != null && highlightedFieldData.Count > 0)
                    {
                        highlightedData.Snippets.AddRange(highlightedFieldData);
                    }
                }
            }
            return highlightedData;
        }
        
        /// <summary>
        /// Parses the field.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>Returns fields</returns>
        public static ICollection<string> ParseField(string value)
        {
            ICollection<string> highlightingFields = null;
            if (!string.IsNullOrWhiteSpace(value))
            {
                highlightingFields = value.Split(value.Contains(",") ? ',' : ' ').Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToList();
            }
            return highlightingFields;
        }

        /// <summary>
        /// Checks the eligibility for highlighting document.
        /// </summary>
        /// <param name="documentUrl">The document URL.</param>
        /// <returns>Returns true if document URL is eligible for highlighting, else false</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public bool CheckEligibilityForHighlightingDocument(Uri documentUrl)
        {
            if (documentUrl != null)
            {
                var fileExtension = Path.GetExtension(PathFormatter.RemoveInvalidCharsFromPath(documentUrl.LocalPath))?.ToLower(CultureInfo.CurrentCulture);
                if (!string.IsNullOrWhiteSpace(fileExtension) && Array.IndexOf(ConfigurationParameter.GetFileExtensionsForHighlighting(), fileExtension) == -1)
                {
                    return false;
                }
                var documentUrlPrefix = documentUrl.Scheme + Uri.SchemeDelimiter + documentUrl.Host;
                if (!string.IsNullOrWhiteSpace(documentUrlPrefix))
                {
                    var highlightingInfo = _highlightDocumentRepository.GetHighlightingInformation(documentUrlPrefix);
                    return highlightingInfo != null;
                }
            }
            return false;
        }

        #endregion

    }
}