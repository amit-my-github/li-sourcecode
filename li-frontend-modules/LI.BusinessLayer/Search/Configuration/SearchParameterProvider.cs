using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.SolrClient.Core;
using LI.SolrClient.Query;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace LI.BusinessLayer.Search.Configuration
{
    /// <summary>
    /// Search parameter provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISearchParameterProvider" />
    public class SearchParameterProvider : BusinessBase, ISearchParameterProvider
    {
        #region Member variables

        /// <summary>
        /// The configuration
        /// </summary>
        private static IDictionary<string, SearchParameterData> _config;

        /// <summary>
        /// The lock slim
        /// </summary>
        private static readonly ReaderWriterLockSlim LockSlim = new ReaderWriterLockSlim();
        
        /// <summary>
        /// All search
        /// </summary>
        private const string AllSearch = "*:*";
        
        /// <summary>
        /// The search parameter configuration reader
        /// </summary>
        private readonly ISearchParameterConfigReader _searchParameterConfigReader;

        /// <summary>
        /// The dynamic placeholder regex
        /// </summary>
        private static readonly Regex DynamicPlaceholderRegex = new Regex("{dynamic:([^{}]+)}", RegexOptions.Compiled | RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
        
        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchParameterProvider"/> class.
        /// </summary>
        /// <param name="searchParameterConfigReader">The search parameter configuration reader.</param>
        public SearchParameterProvider(ISearchParameterConfigReader searchParameterConfigReader)
        {
            _searchParameterConfigReader = searchParameterConfigReader;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the key.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <returns>
        /// Returns value of key
        /// </returns>
        public T GetKey<T>(string key, string subSiteCode, T defaultValue)
        {
            ReadConfig();
            return GetValue(key, subSiteCode, defaultValue);
        }

        /// <summary>
        /// Gets the query constructor.
        /// </summary>
        /// <param name="applicationParameter">The application parameter.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns query parameters
        /// </returns>
        public QueryConstructor GetQueryConstructor(ApplicationParameter applicationParameter, string subSiteCode)
        {
            ReadConfig();
            var queryConstructor = new QueryConstructor();
            SetQueryParameters(queryConstructor, applicationParameter ?? new ApplicationParameter(), subSiteCode);
            SetHighlightParameters(queryConstructor, applicationParameter ?? new ApplicationParameter(), subSiteCode);
            SetSpellCheckParameters(queryConstructor, applicationParameter ?? new ApplicationParameter(), subSiteCode);
            return queryConstructor;
        }

        /// <summary>
        /// Gets the personal filter query.
        /// </summary>
        /// <param name="applicationParameter">The application parameter.</param>
        /// <param name="parameterSuffix">The parameter suffix.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns query parameters
        /// </returns>
        public QueryConstructor GetPersonalFilterQuery(ApplicationParameter applicationParameter, string parameterSuffix, string subSiteCode)
        {
            ReadConfig();
            return SetPersonalFilterQueryParameters(applicationParameter ?? new ApplicationParameter(), parameterSuffix, subSiteCode);
        }

        /// <summary>
        /// Gets the more like this query constructor.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="language">The language.</param>
        /// <returns>
        /// Returns more like this query query constructor.
        /// </returns>
        public QueryConstructor GetMoreLikeThisQueryConstructor(string subSiteCode, string language)
        {
            ReadConfig();
            var moreLikeThisQueryConstructor = new QueryConstructor();
            ICollection<QueryParameterV2> moreLikeThisParameters = null;
            if (!string.IsNullOrWhiteSpace(subSiteCode) && _config.ContainsKey(subSiteCode))
            {
                moreLikeThisParameters = _config[subSiteCode].MoreLikeThisParameters;
            }
            else if (_config.ContainsKey(SearchParameterConfigReader.DefaultConfig))
            {
                moreLikeThisParameters = _config[SearchParameterConfigReader.DefaultConfig].MoreLikeThisParameters;
            }
            moreLikeThisParameters = FilterParameterByLanguage(moreLikeThisParameters, language);
            if (moreLikeThisParameters?.Count > 0)
            {
                var parameters = moreLikeThisParameters.Where(p => p != null).Select(p => new KeyValuePair<string, string>(p.Name, p.Value)).ToList();
                if (parameters.Count > 0)
                {
                    moreLikeThisQueryConstructor.MoreLikeThisParameters.AddRange(parameters);
                }
            }
            return moreLikeThisQueryConstructor;
        }

        /// <summary>
        /// Reads the configuration.
        /// </summary>
        private void ReadConfig()
        {
            LockSlim.EnterUpgradeableReadLock();
            try
            {
                if (_config == null)
                {
                    LockSlim.EnterWriteLock();
                    try
                    {
#pragma warning disable S2696 // Instance members should not write to "static" fields
                        _config = _searchParameterConfigReader.Read();
#pragma warning restore S2696 // Instance members should not write to "static" fields
                    }
                    finally
                    {
                        LockSlim.ExitWriteLock();
                    }
                }
            }
            finally
            {
                LockSlim.ExitUpgradeableReadLock();
            }
        }

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <returns>Returns value</returns>
        private static T GetValue<T>(string key, string subSiteCode, T defaultValue)
        {
            if (_config.Count > 0)
            {
                object value = null;
                if (!string.IsNullOrWhiteSpace(subSiteCode) && _config.ContainsKey(subSiteCode) && _config[subSiteCode].Parameters.ContainsKey(key))
                {
                    value = _config[subSiteCode].Parameters[key];
                }
                else if (_config.ContainsKey(SearchParameterConfigReader.DefaultConfig) && _config[SearchParameterConfigReader.DefaultConfig].Parameters.ContainsKey(key))
                {
                    value = _config[SearchParameterConfigReader.DefaultConfig].Parameters[key];
                }
                if (value != null)
                {
                    return LI.Configuration.ApplicationServer.CommonFunctions.GetValue(value, defaultValue);
                }
            }
            return defaultValue;
        }

        /// <summary>
        /// Sets the query parameters.
        /// </summary>
        /// <param name="queryConstructor">The query constructor.</param>
        /// <param name="applicationParameter">The application parameter.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        private static void SetQueryParameters(QueryConstructor queryConstructor, ApplicationParameter applicationParameter, string subSiteCode)
        {
            var ignoredQueryParameters = new List<string>();
            var queryParameters = GetQueryParameters(subSiteCode, applicationParameter?.Language);
            if (queryParameters == null || queryParameters.Count == 0) return;
            queryConstructor.Query = GetQuery(queryParameters, applicationParameter, ignoredQueryParameters);
            var filterParameters = GetFilterQueries(queryParameters, applicationParameter, ignoredQueryParameters);
            if (filterParameters != null && filterParameters.Count > 0)
            {
                queryConstructor.QueryParameters.AddRange(filterParameters);
            }
            var otherParameters = queryParameters.Where(p => p != null && !string.Equals(p.Name, SearchParameterName.Query, StringComparison.OrdinalIgnoreCase) && !string.Equals(p.Name, SearchParameterName.FilterQuery, StringComparison.OrdinalIgnoreCase) && !ignoredQueryParameters.Contains(p.Name, StringComparer.OrdinalIgnoreCase)).Select(p => new KeyValuePair<string, string>(p.Name, ReplacePlaceholder(p.Value, p.Escape, applicationParameter))).ToList();
            if (otherParameters.Count > 0)
            {
                queryConstructor.QueryParameters.AddRange(otherParameters);
            }
        }

        /// <summary>
        /// Sets the highlight parameters.
        /// </summary>
        /// <param name="queryConstructor">The query constructor.</param>
        /// <param name="applicationParameter">The application parameter.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        private static void SetHighlightParameters(QueryConstructor queryConstructor, ApplicationParameter applicationParameter, string subSiteCode)
        {
            ICollection<QueryParameterV2> highlightParameters = null;
            if (!string.IsNullOrWhiteSpace(subSiteCode) && _config.ContainsKey(subSiteCode))
            {
                highlightParameters = _config[subSiteCode].HighlightParameters;
            }
            else if (_config.ContainsKey(SearchParameterConfigReader.DefaultConfig))
            {
                highlightParameters = _config[SearchParameterConfigReader.DefaultConfig].HighlightParameters;
            }
            highlightParameters = FilterParameterByLanguage(highlightParameters, applicationParameter?.Language);
            if (highlightParameters == null || highlightParameters.Count == 0) return;
            FilterHighlightParameters(queryConstructor, highlightParameters, applicationParameter);
        }

        /// <summary>
        /// Filters the highlight parameters.
        /// </summary>
        /// <param name="queryConstructor">The query constructor.</param>
        /// <param name="highlightParameters">The highlight parameters.</param>
        /// <param name="applicationParameter">The application parameter.</param>
        private static void FilterHighlightParameters(QueryConstructor queryConstructor, ICollection<QueryParameterV2> highlightParameters, ApplicationParameter applicationParameter)
        {
            var parameters = highlightParameters.Where(p => p != null && !string.Equals(p.Function, applicationParameter.BooleanWildcardSearch ? SearchFunction.SimpleSearch : SearchFunction.AdvancedSearch, StringComparison.OrdinalIgnoreCase)).Select(p => new KeyValuePair<string, string>(p.Name, p.Value)).ToList();
            if (parameters.Count > 0)
            {
                queryConstructor.HighlightParameters.AddRange(parameters);
            }
        }

        /// <summary>
        /// Sets the personal filter query parameters.
        /// </summary>
        /// <param name="applicationParameter">The application parameter.</param>
        /// <param name="parameterSuffix">The parameter suffix.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>Returns query parameters</returns>
        private static QueryConstructor SetPersonalFilterQueryParameters(ApplicationParameter applicationParameter, string parameterSuffix, string subSiteCode)
        {
            var queryConstructor = new QueryConstructor();
            var queryParameters = GetQueryParameters(subSiteCode, applicationParameter?.Language);
            if (queryParameters == null || queryParameters.Count == 0) return queryConstructor;
            var query = GetPersonalFilterQuery(applicationParameter, queryParameters);
            if (query.Length > 0)
            {
                ReplaceDynamicPlaceholder(applicationParameter, parameterSuffix, query.ToString(), queryParameters, queryConstructor);
            }
            return queryConstructor;
        }

        /// <summary>
        /// Replaces the dynamic placeholder.
        /// </summary>
        /// <param name="applicationParameter">The application parameter.</param>
        /// <param name="parameterSuffix">The parameter suffix.</param>
        /// <param name="query">The query.</param>
        /// <param name="queryParameters">The query parameters.</param>
        /// <param name="queryConstructor">The query constructor.</param>
        private static void ReplaceDynamicPlaceholder(ApplicationParameter applicationParameter, string parameterSuffix, string query, ICollection<QueryParameterV2> queryParameters, QueryConstructor queryConstructor)
        {
            var matches = DynamicPlaceholderRegex.Matches(query);
            if (matches.Count > 0)
            {
                foreach (Match match in matches)
                {
                    if (match.Groups.Count > 1)
                    {
                        var placeholderName = match.Groups[1].Value.Trim().TrimStart('$');
                        var parameter = FindParameterByName(queryParameters, placeholderName);
                        if (parameter != null)
                        {
                            var newPlaceholderName = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", placeholderName, parameterSuffix);
                            query = Regex.Replace(query, Regex.Escape(match.Value), string.Format(CultureInfo.InvariantCulture, "${0}", newPlaceholderName), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>(newPlaceholderName, ReplacePlaceholder(parameter.Value.Trim(), parameter.Escape, applicationParameter)));
                        }
                    }
                }
            }
            queryConstructor.Query = string.Format(CultureInfo.InvariantCulture, "({0})", query);
        }

        /// <summary>
        /// Gets the personal filter query.
        /// </summary>
        /// <param name="applicationParameter">The application parameter.</param>
        /// <param name="queryParameters">The query parameters.</param>
        /// <returns>Returns query</returns>
        private static StringBuilder GetPersonalFilterQuery(ApplicationParameter applicationParameter, ICollection<QueryParameterV2> queryParameters)
        {
            var query = new StringBuilder();
            var parameter = FindFilterParameter(queryParameters, applicationParameter.BooleanWildcardSearch ? SearchFunction.PersonalFilterAdvancedSearch : SearchFunction.PersonalFilterSimpleSearch);
            if (parameter != null)
            {
                query.Append(ReplacePlaceholder(parameter.Value.Trim(), parameter.Escape, applicationParameter));
            }
            if (!string.IsNullOrWhiteSpace(applicationParameter.NotQuery))
            {
                parameter = FindFilterParameter(queryParameters, SearchFunction.PersonalFilterNotSearch);
                if (parameter != null)
                {
                    if (query.Length > 0)
                    {
                        query.Append(string.Format(CultureInfo.InvariantCulture, " {0} ", QueryOperator.And));
                    }
                    query.Append(ReplacePlaceholder(parameter.Value.Trim(), parameter.Escape, applicationParameter));
                }
            }
            return query;
        }

        /// <summary>
        /// Gets the query parameters.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="language">The language.</param>
        /// <returns>
        /// Returns query parameters
        /// </returns>
        private static ICollection<QueryParameterV2> GetQueryParameters(string subSiteCode, string language)
        {
            ICollection<QueryParameterV2> queryParameters = null;
            if (!string.IsNullOrWhiteSpace(subSiteCode) && _config.ContainsKey(subSiteCode))
            {
                queryParameters = _config[subSiteCode].QueryParameters;
            }
            else if (_config.ContainsKey(SearchParameterConfigReader.DefaultConfig))
            {
                queryParameters = _config[SearchParameterConfigReader.DefaultConfig].QueryParameters;
            }
            queryParameters = FilterParameterByLanguage(queryParameters, language);
            return queryParameters;
        }

        /// <summary>
        /// Replaces the placeholder.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="escapeValue">if set to <c>true</c> escape value.</param>
        /// <param name="applicationParameter">The application parameter.</param>
        /// <returns>
        /// Return replaced value
        /// </returns>
        private static string ReplacePlaceholder(string value, bool escapeValue, ApplicationParameter applicationParameter)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                var placeholders = new Dictionary<string, string>
                {
                    {ApplicationPlaceholder.UserQuery, string.IsNullOrWhiteSpace(applicationParameter.UserQuery) || string.Equals(applicationParameter.UserQuery, "*", StringComparison.Ordinal) ? AllSearch : GetPlaceholderValue(applicationParameter.UserQuery, escapeValue, applicationParameter.BooleanWildcardSearch)},
                    {ApplicationPlaceholder.TitleQuery, string.IsNullOrWhiteSpace(applicationParameter.TitleQuery) ? AllSearch : GetPlaceholderValue(applicationParameter.TitleQuery, escapeValue, applicationParameter.BooleanWildcardSearch)},
                    {ApplicationPlaceholder.AuthorQuery, string.IsNullOrWhiteSpace(applicationParameter.AuthorQuery) ? AllSearch : GetPlaceholderValue(applicationParameter.AuthorQuery, escapeValue, false)},
                    {ApplicationPlaceholder.NotQuery, string.IsNullOrWhiteSpace(applicationParameter.NotQuery) ? AllSearch : GetPlaceholderValue(applicationParameter.NotQuery, escapeValue, false)},
                    {ApplicationPlaceholder.QueryOperator, string.Equals(applicationParameter.QueryOperator, QueryOperator.Or, StringComparison.OrdinalIgnoreCase) ? QueryOperator.Or : QueryOperator.And}
                };
                foreach (var placeholder in placeholders)
                {
                    value = value.Replace(placeholder.Key, placeholder.Value);
                }
            }
            return value;
        }

        /// <summary>
        /// Gets the placeholder value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="escapeValue">if set to <c>true</c> escape value.</param>
        /// <param name="booleanWildcardSearch">if set to <c>true</c> if boolean wildcard search.</param>
        /// <returns>
        /// Return value based on escapeValue
        /// </returns>
        private static string GetPlaceholderValue(string value, bool escapeValue, bool booleanWildcardSearch)
        {
            var escapeType = booleanWildcardSearch ? SpecialCharacterEscapeType.BooleanQuery : SpecialCharacterEscapeType.AllCharacters;
            return escapeValue ? EscapeUtility.EscapeSpecialCharacters(value, escapeType) : value;
        }

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <param name="queryParameters">The query parameters.</param>
        /// <param name="applicationParameter">The application parameter.</param>
        /// <param name="ignoredQueryParameters">The ignored query parameters.</param>
        /// <returns>
        /// Returns query
        /// </returns>
        private static string GetQuery(ICollection<QueryParameterV2> queryParameters, ApplicationParameter applicationParameter, ICollection<string> ignoredQueryParameters)
        {
            var query = new StringBuilder();
            GetMainQuery(queryParameters, applicationParameter, ignoredQueryParameters, query);
            if (!applicationParameter.BooleanWildcardSearch)
            {
                ignoredQueryParameters.Add(SearchParameterName.UserAdvanceQuery);
            }
            if (!string.IsNullOrWhiteSpace(applicationParameter.TitleQuery))
            {
                AppendQuery(queryParameters, applicationParameter, query, SearchFunction.TitleSearch);
            }
            else
            {
                ignoredQueryParameters.Add(SearchParameterName.TitleQuery);
            }
            if (!string.IsNullOrWhiteSpace(applicationParameter.AuthorQuery))
            {
                AppendQuery(queryParameters, applicationParameter, query, SearchFunction.AuthorSearch);
            }
            else
            {
                ignoredQueryParameters.Add(SearchParameterName.AuthorQuery);
            }
            return query.ToString();
        }

        /// <summary>
        /// Gets the main query.
        /// </summary>
        /// <param name="queryParameters">The query parameters.</param>
        /// <param name="applicationParameter">The application parameter.</param>
        /// <param name="ignoredQueryParameters">The ignored query parameters.</param>
        /// <param name="query">The query.</param>
        private static void GetMainQuery(ICollection<QueryParameterV2> queryParameters, ApplicationParameter applicationParameter, ICollection<string> ignoredQueryParameters, StringBuilder query)
        {
            if (applicationParameter.QueryWithoutRanking)
            {
                AppendQuery(queryParameters, applicationParameter, query, SearchFunction.SimpleSearchWithoutRanking);
                ignoredQueryParameters.AddRange(new[] {SearchParameterName.ScaleQuery, SearchParameterName.RechtspraakQuery, SearchParameterName.NewsQuery, SearchParameterName.AnnotatedQuery, SearchParameterName.HighCourtQuery, SearchParameterName.LowRankQuery, SearchParameterName.LegislationQuery, SearchParameterName.LegislationBoostQuery, SearchParameterName.ExpiredQuery, SearchParameterName.TextQueryWeightFunction, SearchParameterName.DateBoostFunction, SearchParameterName.BibliometricBoostFunction});
            }
            else if (applicationParameter.IsBoostWithFilter)
            {
                AppendQuery(queryParameters, applicationParameter, query, SearchFunction.BoostWithFilter);
                ignoredQueryParameters.AddRange(new[] { SearchParameterName.RechtspraakQuery, SearchParameterName.NewsQuery, SearchParameterName.AnnotatedQuery, SearchParameterName.HighCourtQuery, SearchParameterName.LowRankQuery, SearchParameterName.LegislationQuery, SearchParameterName.LegislationBoostQuery, SearchParameterName.ExpiredQuery, SearchParameterName.TextQueryWeightFunction, SearchParameterName.DateBoostFunction, SearchParameterName.BibliometricBoostFunction });
            }
            else if (applicationParameter.IsBoostWithoutFilter)
            {
                AppendQuery(queryParameters, applicationParameter, query, SearchFunction.BoostWithoutFilter);
                ignoredQueryParameters.AddRange(new[] {SearchParameterName.RechtspraakQuery, SearchParameterName.NewsQuery, SearchParameterName.AnnotatedQuery, SearchParameterName.HighCourtQuery, SearchParameterName.LowRankQuery, SearchParameterName.LegislationQuery, SearchParameterName.LegislationBoostQuery, SearchParameterName.ExpiredQuery, SearchParameterName.TextQueryWeightFunction, SearchParameterName.DateBoostFunction, SearchParameterName.BibliometricBoostFunction});
            }
            else
            {
                AppendQuery(queryParameters, applicationParameter, query, applicationParameter.UseCitationIndex ? SearchFunction.AllCitationIndex : SearchFunction.All);
                AppendQuery(queryParameters, applicationParameter, query, applicationParameter.BooleanWildcardSearch ? SearchFunction.AdvancedSearch : SearchFunction.SimpleSearch);
            }
        }

        /// <summary>
        /// Gets the filter queries.
        /// </summary>
        /// <param name="queryParameters">The query parameters.</param>
        /// <param name="applicationParameter">The application parameter.</param>
        /// <param name="ignoredQueryParameters">The ignored query parameters.</param>
        /// <returns>
        /// Returns filter queries
        /// </returns>
        private static ICollection<KeyValuePair<string, string>> GetFilterQueries(IEnumerable<QueryParameterV2> queryParameters, ApplicationParameter applicationParameter, ICollection<string> ignoredQueryParameters)
        {
            var filterParameters = new List<KeyValuePair<string, string>>();
            if (!string.IsNullOrWhiteSpace(applicationParameter.NotQuery))
            {
                var parameter = FindFilterParameter(queryParameters, SearchFunction.NotSearch);
                if (!string.IsNullOrWhiteSpace(parameter?.Value))
                {
                    filterParameters.Add(new KeyValuePair<string, string>(parameter.Name, ReplacePlaceholder(parameter.Value.Trim(), parameter.Escape, applicationParameter)));
                }
            }
            else
            {
                ignoredQueryParameters.Add(SearchParameterName.NotQuery);
            }
            return filterParameters;
        }

        /// <summary>
        /// Appends the query.
        /// </summary>
        /// <param name="queryParameters">The query parameters.</param>
        /// <param name="applicationParameter">The application parameter.</param>
        /// <param name="query">The query.</param>
        /// <param name="function">The function.</param>
        private static void AppendQuery(IEnumerable<QueryParameterV2> queryParameters, ApplicationParameter applicationParameter, StringBuilder query, string function)
        {
            var parameter = FindQueryParameter(queryParameters, function);
            if (!string.IsNullOrWhiteSpace(parameter?.Value))
            {
                if (query.Length > 0)
                {
                    query.Append(" ");
                }
                query.Append(ReplacePlaceholder(parameter.Value.Trim(), parameter.Escape, applicationParameter));
            }
        }

        /// <summary>
        /// Finds the query parameter.
        /// </summary>
        /// <param name="queryParameters">The query parameters.</param>
        /// <param name="function">The function.</param>
        /// <returns>Returns query parameter</returns>
        private static QueryParameterV2 FindQueryParameter(IEnumerable<QueryParameterV2> queryParameters, string function)
        {
            return queryParameters.FirstOrDefault(p => p != null && string.Equals(p.Name, SearchParameterName.Query, StringComparison.OrdinalIgnoreCase) && string.Equals(p.Function, function, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Finds the filter parameter.
        /// </summary>
        /// <param name="queryParameters">The query parameters.</param>
        /// <param name="function">The function.</param>
        /// <returns>Returns filter parameter</returns>
        private static QueryParameterV2 FindFilterParameter(IEnumerable<QueryParameterV2> queryParameters, string function)
        {
            return queryParameters.FirstOrDefault(p => p != null && string.Equals(p.Name, SearchParameterName.FilterQuery, StringComparison.OrdinalIgnoreCase) && string.Equals(p.Function, function, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Sets the spell-check parameters.
        /// </summary>
        /// <param name="queryConstructor">The query constructor.</param>
        /// <param name="applicationParameter">The application parameter.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        private static void SetSpellCheckParameters(QueryConstructor queryConstructor, ApplicationParameter applicationParameter, string subSiteCode)
        {
            ICollection<QueryParameterV2> spellcheckParameters = null;
            if (!string.IsNullOrWhiteSpace(subSiteCode) && _config.ContainsKey(subSiteCode))
            {
                spellcheckParameters = _config[subSiteCode].SpellcheckParameters;
            }
            else if (_config.ContainsKey(SearchParameterConfigReader.DefaultConfig))
            {
                spellcheckParameters = _config[SearchParameterConfigReader.DefaultConfig].SpellcheckParameters;
            }
            spellcheckParameters = FilterParameterByLanguage(spellcheckParameters, applicationParameter?.Language);
            if (spellcheckParameters == null || spellcheckParameters.Count == 0) return;
            var parameters = spellcheckParameters.Where(p => p != null).Select(p => new KeyValuePair<string, string>(p.Name, p.Value)).ToList();
            if (parameters.Count > 0)
            {
                queryConstructor.SpellcheckParameters.AddRange(parameters);
            }
        }
        
        /// <summary>
        /// Finds the parameter by name.
        /// </summary>
        /// <param name="queryParameters">The query parameters.</param>
        /// <param name="name">The name.</param>
        /// <returns>Returns parameter</returns>
        private static QueryParameterV2 FindParameterByName(IEnumerable<QueryParameterV2> queryParameters, string name)
        {
            return queryParameters.FirstOrDefault(p => p != null && string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
        }
        
        /// <summary>
        /// Filters the parameter by language.
        /// </summary>
        /// <param name="queryParameters">The query parameters.</param>
        /// <param name="language">The language.</param>
        /// <returns>
        /// Returns parameters
        /// </returns>
        private static ICollection<QueryParameterV2> FilterParameterByLanguage(ICollection<QueryParameterV2> queryParameters, string language)
        {
            language = !string.IsNullOrWhiteSpace(language) ? language : CultureCode.DutchNetherlands;
            return queryParameters?.Where(x => x.Languages.Count == 0 || x.Languages.Contains(language, StringComparer.OrdinalIgnoreCase)).ToList();
        }
        
        #endregion
    }
}
