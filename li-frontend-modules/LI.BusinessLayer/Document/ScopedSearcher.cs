using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Scoped searcher class
    /// </summary>
    public class ScopedSearcher : BusinessBase, IScopedSearcher
    {
        #region Member variables

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ScopedSearcher" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public ScopedSearcher(string subSiteCode, IAppUserRepository appUserRepository, IAccessCodeFilterProvider accessCodeFilterProvider, ISolrSearcher solrSearcher)
        {
            _appUserRepository = appUserRepository;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _solrSearcher = solrSearcher;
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
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Executes the specified scoped search request.
        /// </summary>
        /// <param name="scopedSearcherRequest">The scoped searcher request.</param>
        /// <returns>
        /// Returns result of search.
        /// </returns>
        public ICollection<ScopedSearcherResult> Execute(ScopedSearcherRequest scopedSearcherRequest)
        {
            ICollection<ScopedSearcherResult> response = null;
            if (scopedSearcherRequest != null && !string.IsNullOrWhiteSpace(scopedSearcherRequest.SearchText))
            {
                var companyId = GetCompanyId(scopedSearcherRequest.UserId);
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = scopedSearcherRequest.SearchText, Language = UiCultureCode }, SubSiteCode);
                var queryBuilder = new QueryBuilder(new SolrQuery(queryConstructor.Query))
                {
                    Fields = new List<string> { SearchIndex.Id, SearchIndex.Url, LanguageField.GetTitleTextField(UiCultureCode) },
                    FilterQueries = new List<ISolrQuery>
                    {
                        new SolrQuery(ConfigurationParameter.SearchVisibilityFilter)
                    },
                    ExtraParams = new List<KeyValuePair<string, string>>()
                };
                if (string.Equals(scopedSearcherRequest.SearchFrom, ScopedSearch.LILibrary, StringComparison.OrdinalIgnoreCase) || string.Equals(scopedSearcherRequest.SearchFrom, ScopedSearch.LocalPresentation, StringComparison.OrdinalIgnoreCase))
                {
                    queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.Search2Fc, GetSearchFc(scopedSearcherRequest)));
                }
                else if (string.Equals(scopedSearcherRequest.SearchFrom, ScopedSearch.LawBrowser, StringComparison.OrdinalIgnoreCase))
                {
                    queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.LawId, scopedSearcherRequest.LawId));
                }
                if (string.Equals(scopedSearcherRequest.SearchFrom, ScopedSearch.LawBrowser, StringComparison.OrdinalIgnoreCase) || string.Equals(scopedSearcherRequest.SearchFrom, ScopedSearch.LocalPresentation, StringComparison.OrdinalIgnoreCase))
                {
                    queryBuilder.OrderBy = new Collection<SortOrder> { new SortOrder(SearchIndex.SortNumber, SortingDirection.Asc) };
                }
                if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
                {
                    queryBuilder.ExtraParams.AddRange(queryConstructor.QueryParameters);
                }
                queryBuilder.ParseQueryString(SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty));
                SetAccessCodeFilters(scopedSearcherRequest.UserId, companyId, queryBuilder);
                queryBuilder.ExcludedFilterQueries = new List<ISolrQuery>
                {
                    new SolrQuery("*")
                };
                var documents = GetSolrDocuments(queryBuilder, solrConfiguration);
                if (documents.HasItem())
                {
                    response = ParseDocument(documents, scopedSearcherRequest.SearchFrom);
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the reference documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns reference documents
        /// </returns>
        public ICollection<ReferenceSearchDocument> GetReferenceDocuments(ReferenceSearchRequest request)
        {
            var referenceSearchDocuments = new List<ReferenceSearchDocument>();
            if (request != null && !string.IsNullOrWhiteSpace(request.DocumentId))
            {
                var searchFc = GetSearchFcById(request.DocumentId);
                if (!string.IsNullOrWhiteSpace(searchFc))
                {
                    var companyId = GetCompanyId(request.UserId);
                    var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                    var queryBuilder = new QueryBuilder(SolrQuery.All)
                    {
                        Fields = new List<string> { SearchIndex.Id, LanguageField.GetPrimaryTitleField(UiCultureCode) },
                        FilterQueries = new List<ISolrQuery>
                        {
                            new SolrQuery(ConfigurationParameter.SearchVisibilityFilter),
                            new SolrFieldQuery(SearchIndex.Search2Fc, searchFc),
                            new SolrFieldQuery(SearchIndex.Id, request.DocumentId).Not()
                        },
                        OrderBy = new Collection<SortOrder> { new SortOrder(SearchIndex.SortNumber, SortingDirection.Asc) }
                    };
                    queryBuilder.ParseQueryString(SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty));
                    SetAccessCodeFilters(request.UserId, companyId, queryBuilder);
                    var documents = GetSolrDocuments(queryBuilder, solrConfiguration);
                    if (documents != null && documents.Count > 0)
                    {
                        referenceSearchDocuments.AddRange(ParseReferenceDocuments(documents));
                    }
                }
            }
            return referenceSearchDocuments;
        }

        /// <summary>
        /// Gets the Solr document Search2Fc filter.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>Solr document Search2Fc filter</returns>
        public string GetDocumentSearchFcFilter(string documentId)
        {
            if (!string.IsNullOrWhiteSpace(documentId))
            {
                var searchFc = GetSearchFcById(documentId);
                if (!string.IsNullOrWhiteSpace(searchFc))
                {
                    return string.Format(CultureInfo.InvariantCulture, "{0}:{1}", SearchIndex.Search2Fc, NavigationUtility.EscapeFieldValueSeparator(searchFc));
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the solr documents.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="solrConfiguration">The solr configuration.</param>
        /// <returns>
        /// Returns the solr documents.
        /// </returns>
        private ICollection<SolrDocument> GetSolrDocuments(QueryBuilder queryBuilder, SolrConfiguration solrConfiguration)
        {
            var start = 0;
            const int rows = 20;
            var currentCount = 0;
            var totalCount = 0;
            List<SolrDocument> documents = null;
            do
            {
                queryBuilder.Start = start;
                queryBuilder.Rows = rows;
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result != null && result.Documents.HasItem())
                {
                    if (documents == null)
                    {
                        documents = (List<SolrDocument>)result.Documents;
                    }
                    else
                    {
                        documents.AddRange(result.Documents);
                    }
                    if (start == 0)
                    {
                        totalCount = result.NumberFound;
                    }
                    currentCount += result.Documents.Count;
                    start += rows;
                }
            } while (totalCount > currentCount);
            return documents;
        }

        /// <summary>
        /// Gets the search fc.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns search fc.
        /// </returns>
        private string GetSearchFc(ScopedSearcherRequest request)
        {
            SolrFieldQuery fieldQuery = null;
            if ((string.Equals(request.SearchFrom, ScopedSearch.LILibrary, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchFrom, ScopedSearch.LocalPresentation, StringComparison.OrdinalIgnoreCase)) && !string.IsNullOrWhiteSpace(request.Source))
            {
                fieldQuery = new SolrFieldQuery(SearchIndex.Source, request.Source);
            }
            else if (string.Equals(request.SearchFrom, ScopedSearch.LocalPresentation, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(request.DocumentId))
            {
                fieldQuery = new SolrFieldQuery(SearchIndex.Id, request.DocumentId);
            }
            var searchFc = Guid.NewGuid().ToString();
            if (fieldQuery != null)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryBuilder = new QueryBuilder(fieldQuery)
                {
                    Start = 0,
                    Rows = 1,
                    Fields = new[] { SearchIndex.Search2Fc }
                };
                queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
                if ((string.Equals(request.SearchFrom, ScopedSearch.LILibrary, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchFrom, ScopedSearch.LocalPresentation, StringComparison.OrdinalIgnoreCase)) && !string.IsNullOrWhiteSpace(request.Source))
                {
                    queryBuilder.FilterQueries = new Collection<ISolrQuery> { new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source) };
                }

                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result.Documents.HasItem())
                {
                    var value = result.Documents.FirstOrDefault().GetValue<string>(SearchIndex.Search2Fc);
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        searchFc = Regex.Replace(value, "^RAW#", "BOOK#", RegexOptions.None, TimeSpan.FromSeconds(60));  //Hack for BEST-2014
                    }
                }
            }
            return searchFc;
        }

        /// <summary>
        /// Parses the document.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="searchFrom">The search from.</param>
        /// <returns>
        /// Returns scoped search result.
        /// </returns>
        private ICollection<ScopedSearcherResult> ParseDocument(ICollection<SolrDocument> documents, string searchFrom)
        {
            var result = new List<ScopedSearcherResult>();
            if (string.Equals(searchFrom, ScopedSearch.LILibrary, StringComparison.OrdinalIgnoreCase))
            {
                result = documents.Select(document => new ScopedSearcherResult
                {
                    DocumentId = document.GetValue<string>(SearchIndex.Id),
                    TitleText = document.GetValue<string>(LanguageField.GetTitleTextField(UiCultureCode)),
                    PageNo = GetQueryStringValue(document.GetValue<string>(SearchIndex.Url), DocumentOpenConfiguration.LibraryBookPageQueryString)
                }).OrderBy(x => x.PageNo).ToList();
            }
            else if (string.Equals(searchFrom, ScopedSearch.LawBrowser, StringComparison.OrdinalIgnoreCase) || string.Equals(searchFrom, ScopedSearch.LocalPresentation, StringComparison.OrdinalIgnoreCase))
            {
                result = documents.Select(document => new ScopedSearcherResult
                {
                    DocumentId = document.GetValue<string>(SearchIndex.Id),
                    TitleText = document.GetValue<string>(LanguageField.GetTitleTextField(UiCultureCode))
                }).ToList();
            }
            return result;
        }

        /// <summary>
        /// Parses the reference documents.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <returns>
        /// Returns reference documents
        /// </returns>
        private ICollection<ReferenceSearchDocument> ParseReferenceDocuments(ICollection<SolrDocument> documents)
        {
            return documents.Select(document => new ReferenceSearchDocument
            {
                DocumentId = document.GetValue<string>(SearchIndex.Id),
                Title = document.GetValue<string>(LanguageField.GetPrimaryTitleField(UiCultureCode))
            }).ToList();
        }

        /// <summary>
        /// Gets the query string value.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns page no.
        /// </returns>
        private static int GetQueryStringValue(string url, string key)
        {
            var uri = new Uri(url);
            var queryItems = HttpUtility.ParseQueryString(uri.Query);
            return Convert.ToInt32(queryItems.Get(key), CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Gets the company identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns company identifier
        /// </returns>
        private int GetCompanyId(int userId)
        {
            var companyId = 0;
            var userData = _appUserRepository.GetBasicInformation(userId);
            if (userData != null)
            {
                companyId = userData.CompID;
            }

            return companyId;
        }

        /// <summary>
        /// Sets the access code filters.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="queryBuilder">The query builder.</param>
        private void SetAccessCodeFilters(int userId, int companyId, QueryBuilder queryBuilder)
        {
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
        }

        /// <summary>
        /// Gets the Search2Fc by identifier.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns Search2Fc by identifier
        /// </returns>
        private string GetSearchFcById(string documentId)
        {
            var searchFc = string.Empty;
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Id, documentId))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.Search2Fc }
            };
            queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result.Documents.HasItem())
            {
                searchFc = result.Documents.FirstOrDefault().GetValue<string>(SearchIndex.Search2Fc);
            }
            return searchFc;
        }

        #endregion
    }
}
