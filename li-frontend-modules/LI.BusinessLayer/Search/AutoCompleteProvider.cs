using AutoMapper;
using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Source;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search;
using LI.SolrClient.Query;
using LI.SolrClient.Query.QuerySerializers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Auto complete provider class
    /// </summary>
    public class AutoCompleteProvider : BusinessBase, IAutoCompleteProvider
    {
        #region Member variables

        /// <summary>
        /// The text search auto complete suggestions reader
        /// </summary>
        private readonly ITextSearchAutoCompleteSuggestionsReader _textSearchAutoCompleteSuggestionsReader;

        /// <summary>
        /// The access code provider
        /// </summary>
        private readonly IAccessCodeProvider _accessCodeProvider;

        /// <summary>
        /// The query serializer
        /// </summary>
        private readonly ISolrQuerySerializer _querySerializer;

        /// <summary>
        /// The recent search repository
        /// </summary>
        private readonly IRecentSearchRepository _recentSearchRepository;

        /// <summary>
        /// The excluded public source access provider
        /// </summary>
        private readonly IExcludedPublicSourceAccessProvider _excludedPublicSourceAccessProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoCompleteProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="textSearchAutoCompleteSuggestionsReader">The text search automatic complete suggestions reader.</param>
        /// <param name="accessCodeProvider">The access code provider.</param>
        /// <param name="querySerializer">The query serializer.</param>
        /// <param name="recentSearchRepository">The recent search repository.</param>
        /// <param name="excludedPublicSourceAccessProvider">The excluded public source access provider.</param>
        public AutoCompleteProvider(string subSiteCode, ITextSearchAutoCompleteSuggestionsReader textSearchAutoCompleteSuggestionsReader, IAccessCodeProvider accessCodeProvider, ISolrQuerySerializer querySerializer, IRecentSearchRepository recentSearchRepository, IExcludedPublicSourceAccessProvider excludedPublicSourceAccessProvider)
        {
            _textSearchAutoCompleteSuggestionsReader = textSearchAutoCompleteSuggestionsReader;
            _accessCodeProvider = accessCodeProvider;
            _querySerializer = querySerializer;
            _recentSearchRepository = recentSearchRepository;
            _excludedPublicSourceAccessProvider = excludedPublicSourceAccessProvider;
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
            _textSearchAutoCompleteSuggestionsReader.SubSiteCode = subSiteCode;
            _accessCodeProvider.SubSiteCode = subSiteCode;
            _excludedPublicSourceAccessProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _textSearchAutoCompleteSuggestionsReader.UiCultureCode = uiCultureCode;
            _accessCodeProvider.UiCultureCode = uiCultureCode;
            _excludedPublicSourceAccessProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the text search suggestions.
        /// </summary>
        /// <param name="autoCompleteSuggestionRequest">The auto complete suggestion request.</param>
        /// <returns>
        /// Returns the text search suggestions.
        /// </returns>
        public ICollection<AutoCompleteGroup> GetTextSearchSuggestions(AutoCompleteSuggestionRequest autoCompleteSuggestionRequest)
        {            
            if (autoCompleteSuggestionRequest != null && !string.IsNullOrWhiteSpace(autoCompleteSuggestionRequest.SearchText))
            {
                var autoCompleteSuggestions = GetTextSearchAutoCompleteSuggestions(autoCompleteSuggestionRequest);
                if(autoCompleteSuggestions != null && autoCompleteSuggestions.Count > 0)
                {
                    return autoCompleteSuggestions;
                }                
            }
            return new List<AutoCompleteGroup>();
        }

        /// <summary>
        /// Gets the law suggestions.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the law suggestions.
        /// </returns>
        public ICollection<string> GetLawSuggestions(string searchText)
        {
            var result = new List<string>();
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var lawSearchAutoCompleteParams = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.LawSearchAutoCompleteParams, SubSiteCode);
                var autoCompleteSuggestions = GetLaws(searchText, new List<string> { AutoCompleteCategory.Law, AutoCompleteCategory.LawArticle }, lawSearchAutoCompleteParams);
                if (autoCompleteSuggestions.Count > 0)
                {
                    result.AddRange(autoCompleteSuggestions);
                }
            }
            return result;
        }

        /// <summary>
        /// Gets the text search auto complete suggestions.
        /// </summary>
        /// <param name="autoCompleteSuggestionRequest">The auto complete suggestion request.</param>
        /// <returns>
        /// Returns the text search auto complete suggestions.
        /// </returns>
        /// <exception cref="WebException"></exception>
        private ICollection<AutoCompleteGroup> GetTextSearchAutoCompleteSuggestions(AutoCompleteSuggestionRequest autoCompleteSuggestionRequest)
        {
            ICollection<AutoCompleteGroup> result = new List<AutoCompleteGroup>();
            var autoCompleteApiUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.TextSearchAutoCompleteApiUrl, SubSiteCode);
            var autoCompleteParams = ApplicationConfigurationManager.GetKey<string>(autoCompleteSuggestionRequest.IsSourceRequest ? ConfigKeys.SourceAutoCompleteParams : ConfigKeys.TextSearchAutoCompleteParams, SubSiteCode);
            NameValueCollection configParam = null;
            if (!string.IsNullOrEmpty(autoCompleteParams))
            {
                configParam = HttpUtility.ParseQueryString(autoCompleteParams);
                var accessCodeFilter = GetAccessCodeFilter(autoCompleteSuggestionRequest.UserId, autoCompleteSuggestionRequest.CompanyId);
                if (configParam.HasKeys())
                {
                    //NOTE: parameter name is case sensitive in BE.
                    configParam.Add("search", autoCompleteSuggestionRequest.SearchText);
                    configParam.Add("accessCodeFilter", accessCodeFilter);
                }
            }
            var output = _textSearchAutoCompleteSuggestionsReader.DownloadData(autoCompleteApiUrl, ConfigurationParameter.TextSearchAutoCompleteSuggestionsRequestTimeout, configParam);
            if (!string.IsNullOrWhiteSpace(output))
            {
                var autocompleteGroupData = JsonConvert.DeserializeObject<List<Data.AutoCompleteGroup>>(output);
                var groups = Mapper.Map<ICollection<Data.AutoCompleteGroup>, ICollection<AutoCompleteGroup>>(autocompleteGroupData);
                if (groups != null && groups.Count > 0)
                {
                    result.AddRange(autoCompleteSuggestionRequest.IsSourceRequest ? groups : groups.OrderByDescending(x => string.Equals(x.Name, AutoCompleteCategory.Thesaurus, StringComparison.OrdinalIgnoreCase)).Select(x => x).ToList());
                    SetInViewUrls(result);
                }
            }
            if (!autoCompleteSuggestionRequest.IsSourceRequest)
            {
                GetRecentSearchSuggestions(autoCompleteSuggestionRequest.UserId, autoCompleteSuggestionRequest.SearchText, result);
            }
            return result;
        }

        /// <summary>
        /// Gets the access code filter.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns access code filter
        /// </returns>
        private string GetAccessCodeFilter(int userId, int companyId)
        {
            var freeAccessCodes = _accessCodeProvider.GetFreeAccessCodes(companyId) ?? new List<string>();
            var paidAccessCodes = _accessCodeProvider.GetAccessCodesByUser(userId, companyId);
            var accessCodes = new List<string>(freeAccessCodes);
            if (paidAccessCodes?.AccessCodes != null)
            {
                accessCodes.AddRange(paidAccessCodes.AccessCodes);
            }
            var excludedPublicSources = _excludedPublicSourceAccessProvider.GetExcludedPublicSourceByCompany(companyId);
            var query = accessCodes.Count > 0 ? (ISolrQuery)new SolrMultipleValueFieldQuery(AutoCompleteIndex.AccessCode, accessCodes) { Operator = QueryOperator.Or } : new SolrFieldQuery(SearchIndex.AccessCode, AccessCodeFilterGenerator.DummyAccessCode);
            var excludedPublicSourceQuery = excludedPublicSources != null && excludedPublicSources.Count > 0 ? new SolrMultipleCriteriaQuery(new List<ISolrQuery> { new SolrMultipleValueFieldQuery(AutoCompleteIndex.AutoComplete, excludedPublicSources) { Operator = QueryOperator.Or }, new SolrFieldQuery(AutoCompleteIndex.Type, AutoCompleteCategory.SourceTitle) }, QueryOperator.And).Not() : null;
            var queries = excludedPublicSourceQuery != null ? new SolrMultipleCriteriaQuery(new List<ISolrQuery> { query, excludedPublicSourceQuery }, QueryOperator.And) : query;
            return _querySerializer.Serialize(queries);
        }

        /// <summary>
        /// Gets the author suggestions.
        /// </summary>
        /// <param name="authorSearchText">The author search text.</param>
        /// <returns>
        /// Returns the author suggestions.
        /// </returns>
        public ICollection<string> GetAuthorSuggestions(string authorSearchText)
        {
            var results = new List<string>();
            if (!string.IsNullOrWhiteSpace(authorSearchText))
            {
                var autoCompleteAuthors = GetAuthors(authorSearchText);
                if (autoCompleteAuthors.Count > 0)
                {
                    results.AddRange(autoCompleteAuthors);
                }
            }
            return results;
        }

        /// <summary>
        /// Gets the authors.
        /// </summary>
        /// <param name="authorSearchText">The author search text.</param>
        /// <returns>
        /// Returns authors
        /// </returns>
        private ICollection<string> GetAuthors(string authorSearchText)
        {
            var results = new List<string>();
            var authorSearchAutoCompleteApiUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.TextSearchAutoCompleteApiUrl, SubSiteCode);
            var authorSearchAutoCompleteParams = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.AuthorSearchAutoCompleteParams, SubSiteCode);
            NameValueCollection configParam = null;
            if (!string.IsNullOrWhiteSpace(authorSearchAutoCompleteParams))
            {
                configParam = HttpUtility.ParseQueryString(authorSearchAutoCompleteParams);
                if (configParam.HasKeys())
                {
                    configParam.Add("search", authorSearchText);
                }
            }
            var output = _textSearchAutoCompleteSuggestionsReader.DownloadData(authorSearchAutoCompleteApiUrl, ConfigurationParameter.AuthorSearchAutoCompleteSuggestionsRequestTimeout, configParam);
            if (!string.IsNullOrWhiteSpace(output))
            {
                var autocompleteAuthorData = JsonConvert.DeserializeObject<List<Data.AutoCompleteAuthor>>(output);
                if (autocompleteAuthorData.HasItem())
                {
                    var data = autocompleteAuthorData.Find(x => string.Equals(x.Name, AutoCompleteCategory.Author, StringComparison.OrdinalIgnoreCase))?.AutoCompleteAuthorSuggestions.Select(y => y.Author).ToList();
                    if (data != null && data.Count > 0)
                    {
                        results.AddRange(data);
                    }
                }
            }
            return results;
        }

        /// <summary>
        /// Gets the laws.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="groups">The groups.</param>
        /// <param name="parameters">The parameters.</param>
        /// <returns>
        /// Returns laws
        /// </returns>
        private ICollection<string> GetLaws(string searchText, ICollection<string> groups, string parameters)
        {
            var result = new List<string>();
            var textSearchAutoCompleteApiUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.TextSearchAutoCompleteApiUrl, SubSiteCode);

            NameValueCollection configParam = null;
            if (!string.IsNullOrEmpty(parameters))
            {
                configParam = HttpUtility.ParseQueryString(parameters);
                if (configParam.HasKeys())
                {
                    configParam.Add("search", searchText);
                }
            }
            var output = _textSearchAutoCompleteSuggestionsReader.DownloadData(textSearchAutoCompleteApiUrl, ConfigurationParameter.SearchAutoCompleteSuggestionsRequestTimeout, configParam);
            if (!string.IsNullOrWhiteSpace(output))
            {
                var autocompleteAuthorData = JsonConvert.DeserializeObject<List<Data.AutoCompleteGroup>>(output);
                if (autocompleteAuthorData.HasItem())
                {
                    var data = new List<string>();
                    foreach (var group in autocompleteAuthorData.Where(x => groups.Any(y => string.Equals(y, x.Name, StringComparison.OrdinalIgnoreCase))))
                    {
                        data.AddRange(group.AutoCompleteSuggestions.Select(autoCompleteSuggestion => autoCompleteSuggestion.Suggestion));
                    }
                    if (data.Count > 0)
                    {
                        result.AddRange(data);
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Gets the recent search suggestions.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="result">The result.</param>
        private void GetRecentSearchSuggestions(int userId, string searchText, ICollection<AutoCompleteGroup> result)
        {
            var recentSearchSuggestions = _recentSearchRepository.GetRecentSearchSuggestionsByUserId(userId, searchText, ConfigurationParameter.MaxRecentSearchesShownInAutoComplete);
            if (recentSearchSuggestions.HasItem())
            {
                var recentSearches = new AutoCompleteGroup { Name = AutoCompleteCategory.RecentSearches };
                var autoCompleteSuggestions = recentSearchSuggestions.Select(recentSearchSuggestion => new AutoCompleteSuggestion { Suggestion = recentSearchSuggestion, SearchBehavior = string.Format(CultureInfo.InvariantCulture, "q={0}", recentSearchSuggestion.ToUrlEncode()) }).ToList();
                recentSearches.AutoCompleteSuggestions.AddRange(autoCompleteSuggestions);
                var index = result.Any(x => string.Equals(x.Name, AutoCompleteCategory.Thesaurus, StringComparison.OrdinalIgnoreCase)) ? 1 : 0;
                result.Insert(index, recentSearches);
            }
        }

        /// <summary>
        /// Sets the in view urls.
        /// </summary>
        /// <param name="result">The result.</param>
        private static void SetInViewUrls(ICollection<AutoCompleteGroup> result)
        {
            if (result.Any(x => string.Equals(x.Name, AutoCompleteCategory.InView, StringComparison.OrdinalIgnoreCase)))
            {
                var autocompleteInViewGroupData = result.Where(x => string.Equals(x.Name, AutoCompleteCategory.InView, StringComparison.OrdinalIgnoreCase)).Select(x => x).FirstOrDefault();
                if (autocompleteInViewGroupData != null && autocompleteInViewGroupData.AutoCompleteSuggestions != null && autocompleteInViewGroupData.AutoCompleteSuggestions.Count > 0)
                {
                    foreach (var suggestion in autocompleteInViewGroupData.AutoCompleteSuggestions)
                    {
                        suggestion.Url = $"{suggestion.Url}{(suggestion.Url.IndexOf("?", StringComparison.Ordinal) > -1 ? "&" : "?")}idp=LegalIntelligence";
                    }
                }
            }
        }

        #endregion
    }
}