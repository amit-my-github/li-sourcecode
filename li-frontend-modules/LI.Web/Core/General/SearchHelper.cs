using LI.Core.Extensions;
using LI.Web.Core.Resources;
using LI.Web.ViewModel.Search;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using SearchType = LI.Web.Core.General.WebConstants.SearchType;

namespace LI.Web.Core.General
{
    /// <summary>
    /// Search helper class
    /// </summary>
    public static class SearchHelper
    {
        #region Methods

        /// <summary>
        /// Gets the type of the valid search.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>Return search type</returns>
        public static string GetValidSearchType(string searchType)
        {
            var validSearchType = LI.Core.Common.Constants.SearchType.Basic;
            if (!string.IsNullOrWhiteSpace(searchType))
            {
                switch (searchType.ToLower(CultureInfo.CurrentCulture))
                {
                    case SearchType.BasicSearch:
                        validSearchType = LI.Core.Common.Constants.SearchType.Basic;
                        break;
                    case SearchType.ParliamentHistorySearch:
                        validSearchType = LI.Core.Common.Constants.SearchType.ParliamentHistory;
                        break;
                    case SearchType.ComprehensiveSearch:
                        validSearchType = LI.Core.Common.Constants.SearchType.Comprehensive;
                        break;
                    case SearchType.DossierSearch:
                        validSearchType = LI.Core.Common.Constants.SearchType.Dossier;
                        break;
                    case SearchType.SourcesSearch:
                        validSearchType = LI.Core.Common.Constants.SearchType.DocumentBrowserWithBron;
                        break;
                    case SearchType.CurrentContent:
                        validSearchType = LI.Core.Common.Constants.SearchType.CurrentContent;
                        break;
                    case SearchType.InternalContents:
                        validSearchType = LI.Core.Common.Constants.SearchType.InternalContents;
                        break;
                    case SearchType.LibraryCatalog:
                        validSearchType = LI.Core.Common.Constants.SearchType.LibraryCatalogs;
                        break;
                    case SearchType.QueryAssistantSearch:
                        validSearchType = LI.Core.Common.Constants.SearchType.QueryAssistantSearch;
                        break;
                }
            }
            return validSearchType;
        }

        /// <summary>
        /// Gets the type of the resource text for search.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <returns></returns>
        public static string GetResourceTextForSearchType(string searchType)
        {
            string validResourceSearchType;
            switch (searchType)
            {
                case LI.Core.Common.Constants.SearchType.Basic:
                    validResourceSearchType = TextResources.SearchTypeBasicSearch;
                    break;
                case LI.Core.Common.Constants.SearchType.ParliamentHistory:
                    validResourceSearchType = TextResources.References;
                    break;
                case LI.Core.Common.Constants.SearchType.Comprehensive:
                    validResourceSearchType = TextResources.SearchTypeComprehensiveSearch;
                    break;
                case LI.Core.Common.Constants.SearchType.Dossier:
                    validResourceSearchType = TextResources.Dossier;
                    break;
                case LI.Core.Common.Constants.SearchType.DocumentBrowserWithBron:
                    validResourceSearchType = TextResources.SearchTypeDocumentBrowserWithBron;
                    break;
                case LI.Core.Common.Constants.SearchType.CurrentContent:
                    validResourceSearchType = TextResources.RecentlyAppeared;
                    break;
                case LI.Core.Common.Constants.SearchType.SourceAndCatalog:
                    validResourceSearchType = TextResources.SearchTypeSourceAndCatalog;
                    break;
                default:
                    validResourceSearchType = searchType;
                    break;
            }
            return validResourceSearchType;
        }

        /// <summary>
        /// Gets the comprehensive search query string.
        /// </summary>
        /// <param name="searchRequest">The search request.</param>
        /// <param name="isCallFromComprehensiveSearch">if set to <c>true</c> then call from comprehensive search.</param>
        /// <returns>
        /// Returns comprehensive search query string
        /// </returns>
        public static string GetComprehensiveSearchQueryString(ComprehensiveSearchViewModel searchRequest, bool isCallFromComprehensiveSearch)
        {
            if (searchRequest == null) return string.Empty;
            var queryString = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(searchRequest.SearchText))
            {
                queryString.Append(string.Concat("q=", HttpUtility.UrlEncode(searchRequest.SearchText)));
            }
            if (!string.IsNullOrWhiteSpace(searchRequest.TitleSearchText))
            {
                queryString.Append(string.Format(CultureInfo.InvariantCulture, "{0}q.title=" + searchRequest.TitleSearchText.ToUrlEncode(), queryString.Length > 0 ? "&" : string.Empty));
            }
            if (!string.IsNullOrWhiteSpace(searchRequest.AuthorSearchText))
            {
                queryString.Append(string.Format(CultureInfo.InvariantCulture, "{0}q.author=" + searchRequest.AuthorSearchText.ToUrlEncode(), queryString.Length > 0 ? "&" : string.Empty));
            }
            if (searchRequest.IsBooleanWildcardSearch)
            {
                queryString.Append(string.Format(CultureInfo.InvariantCulture, "{0}q.bool=true", queryString.Length > 0 ? "&" : string.Empty));
            }
            GetComprehensiveSearchDateFilterQueryString(queryString, searchRequest);
            if (searchRequest.AlertId.HasValue)
            {
                queryString.Append(string.Format(CultureInfo.InvariantCulture, "{0}alertId=" + searchRequest.AlertId.Value.ToString(CultureInfo.InvariantCulture), queryString.Length > 0 ? "&" : string.Empty));
                if (isCallFromComprehensiveSearch)
                {
                    queryString.Append("&executionmode=edit");
                }
            }
            if (!string.IsNullOrWhiteSpace(searchRequest.SearchType))
            {
                queryString.Append(string.Format(CultureInfo.InvariantCulture, "{0}st=" + searchRequest.SearchType, queryString.Length > 0 ? "&" : string.Empty));
            }
            return queryString.Length > 0 ? string.Concat("?", queryString.ToString()) : string.Empty;
        }

        /// <summary>
        /// Gets the search type abbreviation.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        public static string GetSearchTypeAbbreviation(string searchType)
        {
            var searchTypeAbbreviation = string.Empty;
            switch (searchType)
            {
                case LI.Core.Common.Constants.SearchType.Basic:
                    searchTypeAbbreviation = SearchType.BasicSearch;
                    break;
                case LI.Core.Common.Constants.SearchType.ParliamentHistory:
                    searchTypeAbbreviation = SearchType.ParliamentHistorySearch;
                    break;
                case LI.Core.Common.Constants.SearchType.Comprehensive:
                    searchTypeAbbreviation = SearchType.ComprehensiveSearch;
                    break;
                case LI.Core.Common.Constants.SearchType.Dossier:
                    searchTypeAbbreviation = SearchType.DossierSearch;
                    break;
                case LI.Core.Common.Constants.SearchType.DocumentBrowserWithBron:
                case LI.Core.Common.Constants.SearchType.CurrentContent:
                    searchTypeAbbreviation = SearchType.SourcesSearch;
                    break;
                case LI.Core.Common.Constants.SearchType.SourceAndCatalog:
                    searchTypeAbbreviation = SearchType.SourceAndCatalog;
                    break;
            }
            return searchTypeAbbreviation;
        }

        /// <summary>
        /// Gets the comprehensive search date filter query string.
        /// </summary>
        /// <param name="queryString">The query string.</param>
        /// <param name="searchRequest">The search request.</param>
        /// <returns>
        /// Returns comprehensive search date filter  query string
        /// </returns>
        private static void GetComprehensiveSearchDateFilterQueryString(StringBuilder queryString, ComprehensiveSearchViewModel searchRequest)
        {
            if (!string.IsNullOrWhiteSpace(searchRequest.DateFilterField))
            {
                queryString.Append(string.Format(CultureInfo.InvariantCulture, "{0}q.dtf=" + searchRequest.DateFilterField.ToUrlEncode(), queryString.Length > 0 ? "&" : string.Empty));
            }
            if (!string.IsNullOrWhiteSpace(searchRequest.DateFilterField) && !string.IsNullOrWhiteSpace(searchRequest.DateFilterStartValue))
            {
                queryString.Append(string.Format(CultureInfo.InvariantCulture, "{0}q.sdate=" + searchRequest.DateFilterStartValue.ToUrlEncode(), queryString.Length > 0 ? "&" : string.Empty));
            }
            if (!string.IsNullOrWhiteSpace(searchRequest.DateFilterField) && !string.IsNullOrWhiteSpace(searchRequest.DateFilterEndValue))
            {
                queryString.Append(string.Format(CultureInfo.InvariantCulture, "{0}q.edate=" + searchRequest.DateFilterEndValue.ToUrlEncode(), queryString.Length > 0 ? "&" : string.Empty));
            }
        }

        /// <summary>
        /// Adds the search text.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the documents by adding search text in url.
        /// </returns>
        public static void AddSearchTextV2(ICollection<LI.Model.BusinessModel.SearchV2.Document> documents, string searchText)
        {
            if (documents != null && documents.Count > 0 && !string.IsNullOrWhiteSpace(searchText))
            {
                foreach (var document in documents.Where(item => !string.IsNullOrWhiteSpace(item.Url)))
                {
                    document.Url = ConcatenateSearchText(document.Url, searchText);
                }
            }
        }

        /// <summary>
        /// Concatenates the search text.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns url
        /// </returns>
        private static string ConcatenateSearchText(string url, string searchText)
        {
            return string.Concat(url, url.IndexOf('?') > -1 ? "&" : "?", "stext=", HttpUtility.UrlEncode(searchText));
        }

        #endregion

    }
}