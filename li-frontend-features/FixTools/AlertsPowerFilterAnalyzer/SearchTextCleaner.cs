using LI.Common.General;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace AlertsPowerFilterAnalyzer
{
    /// <summary>
    /// Search text cleaner class
    /// </summary>
    public class SearchTextCleaner : ISearchTextCleaner
    {
        #region Member variables

        /// <summary>
        /// The search text analyzer
        /// </summary>
        private readonly LI.BusinessLayer.Search.ISearchTextAnalyzer _searchTextAnalyzer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the SearchTextCleaner class.
        /// </summary>
        /// <param name="searchTextAnalyzer">The search text analyzer.</param>
        public SearchTextCleaner(LI.BusinessLayer.Search.ISearchTextAnalyzer searchTextAnalyzer)
        {
            _searchTextAnalyzer = searchTextAnalyzer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Cleanup the specified search text.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns filter search text after clean up the negative and positive phrases.
        /// </returns>
        public string Cleanup(string searchText)
        {
            _searchTextAnalyzer.Execute(searchText);
            if (_searchTextAnalyzer.Phrases.Count > 0)
            {
                searchText = FilterSearchText(searchText, _searchTextAnalyzer.Phrases, false);
            }
            if (_searchTextAnalyzer.NegativePhrases.Count > 0 && !string.IsNullOrWhiteSpace(searchText))
            {
                searchText = FilterSearchText(searchText, _searchTextAnalyzer.NegativePhrases, true);
            }
            return searchText;
        }

        /// <summary>
        /// Filters the search text.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="phrases">The phrases.</param>
        /// <param name="isNegativePhrases">if set to <c>true</c> [is negative phrases].</param>
        /// <returns>
        /// Returns filter search text
        /// </returns>
        private string FilterSearchText(string searchText, IEnumerable<string> phrases, bool isNegativePhrases)
        {
            var filterSearchTerm = searchText;
            foreach (var phraseItem in phrases)
            {
                string newPhraseItem;
                if (isNegativePhrases)
                {
                    newPhraseItem = "-\"" + phraseItem + "\"";
                }
                else
                {
                    newPhraseItem = "\"" + phraseItem + "\"";
                }
                var reg = new Regex(CommonFunctions.ReplaceRegexSpecialChars(newPhraseItem), RegexOptions.IgnoreCase);
                if (!string.IsNullOrWhiteSpace(filterSearchTerm))
                {
                    filterSearchTerm = reg.Replace(filterSearchTerm, string.Empty);
                }
            }
            return filterSearchTerm;
        }

        #endregion

    }
}