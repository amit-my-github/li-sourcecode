using LI.Core.Common.Constants;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Language helper class
    /// </summary>
    public static class LanguageHelper
    {
        #region Methods

        /// <summary>
        /// Gets the language code filter for document search.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        public static ISolrQuery GetLanguageCodeFilterForDocumentSearch(string uiCultureCode)
        {
            ISolrQuery filterQuery = null;
            if (string.Equals(uiCultureCode, CultureCode.DutchBelgium, StringComparison.OrdinalIgnoreCase))
            {
                filterQuery = new SolrMultipleValueFieldQuery(SearchIndex.LanguageCode, new List<string> {LanguageCode.DutchBelgium, LanguageCode.EnglishUnitedStates});
            }
            else if (string.Equals(uiCultureCode, CultureCode.FrenchBelgium, StringComparison.OrdinalIgnoreCase))
            {
                filterQuery = new SolrMultipleValueFieldQuery(SearchIndex.LanguageCode, new List<string> { LanguageCode.FrenchBelgium, LanguageCode.EnglishUnitedStates });
            }
            return filterQuery;
        }

        /// <summary>
        /// Gets the language code filter for source.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        public static ISolrQuery GetLanguageCodeFilterForSource(string uiCultureCode)
        {
            ISolrQuery filterQuery = null;
            if (string.Equals(uiCultureCode, CultureCode.DutchBelgium, StringComparison.OrdinalIgnoreCase))
            {
                filterQuery = new SolrFieldQuery(SearchIndex.LanguageCode, LanguageCode.DutchBelgium);
            }
            else if (string.Equals(uiCultureCode, CultureCode.FrenchBelgium, StringComparison.OrdinalIgnoreCase))
            {
                filterQuery = new SolrFieldQuery(SearchIndex.LanguageCode, LanguageCode.FrenchBelgium);
            }
            return filterQuery;
        }

        /// <summary>
        /// Gets the culture code.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="defaultCultureCode">The default culture code.</param>
        /// <returns>
        /// Returns culture code
        /// </returns>
        public static string GetCultureCode(SolrDocument document, string defaultCultureCode)
        {
            var languageCode = document.GetValue<string>(SearchIndex.LanguageCode);
            if (!string.IsNullOrWhiteSpace(languageCode))
            {
                var mappedCode = LanguageCode.GetCultureCode(languageCode);
                return !string.IsNullOrWhiteSpace(mappedCode) ? mappedCode : defaultCultureCode;
            }
            return defaultCultureCode;
        }

        #endregion
    }
}
