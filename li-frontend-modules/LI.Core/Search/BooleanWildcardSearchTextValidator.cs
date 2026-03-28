
using LI.Core.Common.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace LI.Core.Search
{
    /// <summary>
    /// Boolean wildcard search text validator class
    /// </summary>
    public static class BooleanWildcardSearchTextValidator
    {
        #region Methods

        /// <summary>
        /// Validates the specified search text.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="validateOnlyQuerySyntax">If True, then search-text is validated only for query syntax; rest validations are skipped</param>
        /// <returns>Return validation status</returns>
        public static SearchTextValidationStatus ValidateBooleanWildcardSearchText(string searchText, bool validateOnlyQuerySyntax)
        {
            //The NOT operator cannot be used with just one term.
            var notTextRegex = new Regex("^\\s+NOT\\s*\"[\\w\\s\\d]+\"$|^\\s+NOT\\s*\\w+$|^\\s*NOT\\s*\"[\\w\\s\\d]+\"$|^\\s*NOT\\s*\\w+$", RegexOptions.None, TimeSpan.FromSeconds(60));
            //You cannot use a * or ? operator multiple time e.g recht**, rech??t
            var operatorMultipleRegex = new Regex("^[\\w\\d\\S\\s]*[\\*\\?][\\*\\?]+[\\w\\d\\S\\s]*$", RegexOptions.None, TimeSpan.FromSeconds(60));
            var status = SearchTextValidationStatus.Success;
            if (!SearchTextValidator.ValidateQuerySyntax(searchText))
            {
                status = SearchTextValidationStatus.IncorrectSyntax;
            }
            else if (validateOnlyQuerySyntax)
            {
                status = SearchTextValidationStatus.Success;
            }
            else if (notTextRegex.IsMatch(searchText))
            {
                status = SearchTextValidationStatus.InvalidNotText;
            }
            else if (!ValidateBooleanOperatorSign(searchText))
            {
                status = SearchTextValidationStatus.IncorrectBooleanOperator;
            }
            else if (operatorMultipleRegex.IsMatch(searchText))
            {
                status = SearchTextValidationStatus.InvalidWordCluster;
            }
            else
            {
                if (!ValidatePhraseForWildCard(searchText))
                {
                    status = SearchTextValidationStatus.InvalidPhraseWordCluster;
                }
            }
            return status;
        }

        /// <summary>
        /// Validates search-text to check if it contains the Boolean operator sign.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>Return validation status</returns>
        private static bool ValidateBooleanOperatorSign(string searchText)
        {
            var status = true;
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                foreach (var word in GetPhraseWithWordList(searchText))
                {
                    //You cannot use a + or - symbol as the first character in a word.
                    var operatorRegex = new Regex("^\\s*[\\+-]\\s*[\\w\\s\\d\\W]*$", RegexOptions.None, TimeSpan.FromSeconds(60));
                    if (operatorRegex.IsMatch(word))
                    {
                        status = false;
                        break;
                    }
                    //You cannot use a + symbol as the last character in a word.
                    operatorRegex = new Regex("^[\\w\\s\\d\\W]+\\s*[\\+-]\\s*$", RegexOptions.None, TimeSpan.FromSeconds(60));
                    if (!operatorRegex.IsMatch(word)) continue;
                    status = false;
                    break;
                }
            }
            return status;
        }

        /// <summary>
        /// Gets the phrase with word list.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns list of phrases and words
        /// </returns>
        private static IEnumerable<string> GetPhraseWithWordList(string searchText)
        {
            searchText = searchText.Trim();
            var phrases = new List<string>();
            var phraseText = new StringBuilder();
            for (var i = 0; i <= searchText.Length - 1; i++)
            {
                if (searchText[i] == Convert.ToChar(" ", CultureInfo.InvariantCulture))
                {
                    if (!string.IsNullOrWhiteSpace(phraseText.ToString()))
                    {
                        phrases.Add(phraseText.ToString().Trim());
                        phraseText.Clear();
                    }
                }
                else if (searchText[i] == Convert.ToChar("\"", CultureInfo.InvariantCulture))
                {
                    if (!string.IsNullOrWhiteSpace(phraseText.ToString()))
                    {
                        phrases.Add(phraseText.ToString().Trim());
                    }
                    phraseText = new StringBuilder(searchText[i].ToString(CultureInfo.InvariantCulture));
                    for (var j = i + 1; j <= searchText.Length - 1; j++)
                    {
                        if (searchText[j] == Convert.ToChar("\"", CultureInfo.InvariantCulture))
                        {
                            if (!string.IsNullOrWhiteSpace(phraseText.ToString()))
                            {
                                phraseText.Append(searchText[j]);
                                phrases.Add(phraseText.ToString().Trim());
                                phraseText.Clear();
                            }
                            i += 1;
                            break;
                        }
                        phraseText.Append(searchText[j]);
                        i += 1;
                    }
                }
                else
                {
                    phraseText.Append(searchText[i]);
                }
            }
            if (!string.IsNullOrWhiteSpace(phraseText.ToString()))
            {
                phrases.Add(phraseText.ToString().Trim());
            }
            return phrases;
        }

        /// <summary>
        /// Validates the phrase for wild card.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>Return validation status</returns>
        private static bool ValidatePhraseForWildCard(string searchText)
        {
            var status = true;
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var regex = new Regex("^[\\w\\s\\d\\W]*[\\?\\*\\(\\)][\\w\\s\\d\\W]*$", RegexOptions.None, TimeSpan.FromSeconds(60));
                if ((from word in GetPhrases(searchText) let operatorMultipleRegex = regex where operatorMultipleRegex.IsMatch(word) select operatorMultipleRegex).Any())
                {
                    status = false;
                }
            }
            return status;
        }

        /// <summary>
        /// Gets the phrases.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns phrases
        /// </returns>
        private static IEnumerable<string> GetPhrases(string searchText)
        {
            searchText = searchText.Trim();
            var phrases = new List<string>();
            for (var i = 0; i <= searchText.Length - 1; i++)
            {
                if (searchText[i] != Convert.ToChar("\"", CultureInfo.InvariantCulture)) continue;
                var phraseText = new StringBuilder(searchText[i].ToString(CultureInfo.InvariantCulture));
                for (var j = i + 1; j <= searchText.Length - 1; j++)
                {
                    if (searchText[j] == Convert.ToChar("\"", CultureInfo.InvariantCulture))
                    {
                        if (!string.IsNullOrWhiteSpace(phraseText.ToString()))
                        {
                            phraseText.Append(searchText[j]);
                            phrases.Add(phraseText.ToString());
                            phraseText.Clear();
                        }
                        i += 1;
                        break;
                    }
                    phraseText.Append(searchText[j]);
                    i += 1;
                }
            }
            return phrases;
        }

        #endregion
    }

}
