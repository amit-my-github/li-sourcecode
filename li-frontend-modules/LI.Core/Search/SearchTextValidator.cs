using LI.Core.Common.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.Core.Search
{
    /// <summary>
    /// Search text validator class
    /// </summary>
    public static class SearchTextValidator
    {
        #region Member variables

        /// <summary>
        /// The Quotation mark (check quotation is appearing in first position of a string)
        /// </summary>
        private const string DoubleQuotationMarkRegex = @"""";

        #endregion

        #region Methods

        /// <summary>
        /// Validates the search text.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>Return validation status</returns>
        public static SearchTextValidationStatus ValidateSearchText(string searchText)
        {
            var status = SearchTextValidationStatus.Success;
            if (string.IsNullOrWhiteSpace(searchText))
            {
                status = SearchTextValidationStatus.BlankSearchText;
            }
            else if (IsContainBlankPhrases(searchText))
            {
                status = SearchTextValidationStatus.BlankPhrase;
            }
            else
            {
                var doubleQuoteRegex = new Regex(DoubleQuotationMarkRegex, RegexOptions.None, TimeSpan.FromSeconds(60));
                var replacedSearchText = SearchTextFormatter.ReplaceSpecialCharacters(searchText).Trim();
                var result = doubleQuoteRegex.Matches(replacedSearchText);
                if (result.Count % 2 == 0)
                {
                    if (!IsValidPhrase(replacedSearchText))
                    {
                        status = SearchTextValidationStatus.InvalidWordCluster;
                    }
                    else if (IsNegativePhrase(replacedSearchText))
                    {
                        status = SearchTextValidationStatus.InvalidNotText;
                    }
                    else if (!IsContainNormalWords(searchText))
                    {
                        status = SearchTextValidationStatus.InvalidSearchText;
                    }
                }
                else
                {
                    status = SearchTextValidationStatus.InvalidWordCluster;
                }
            }
            return status;
        }

        /// <summary>
        /// Validates the title search text.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>Return validation status</returns>
        public static SearchTextValidationStatus ValidateTitleSearchText(string searchText)
        {
            //Issue No:6956
            //Validation of blank phrases and invalid phrases for title text starts
            var status = SearchTextValidationStatus.Success;
            if (IsContainBlankPhrases(searchText))
            {
                status = SearchTextValidationStatus.BlankPhrasesInTitleText;
            }
            else
            {
                var doubleQuotRegex = new Regex(DoubleQuotationMarkRegex, RegexOptions.None, TimeSpan.FromSeconds(60));
                var replacedSearchText = SearchTextFormatter.ReplaceSpecialCharacters(searchText).Trim();
                var result = doubleQuotRegex.Matches(replacedSearchText);
                if (result.Count % 2 == 0)
                {
                    if (!IsValidPhrase(replacedSearchText))
                    {
                        status = SearchTextValidationStatus.InvalidClusterInTitleText;
                    }
                    else if (IsNegativePhrase(replacedSearchText))
                    {
                        status = SearchTextValidationStatus.NotTextInTitleText;
                    }
                }
                else
                {
                    status = SearchTextValidationStatus.InvalidClusterInTitleText;
                }
            }
            return status;
        }

        /// <summary>
        /// Validates the not search text.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>Return validation status</returns>
        public static SearchTextValidationStatus ValidateNotSearchText(string searchText)
        {
            var status = SearchTextValidationStatus.Success;
            var singleQuotRegex = new Regex(DoubleQuotationMarkRegex, RegexOptions.None, TimeSpan.FromSeconds(60));
            var replacedSearchText = SearchTextFormatter.ReplaceSpecialCharacters(searchText).Trim();
            var singleQuoteRegexResult = singleQuotRegex.Matches(replacedSearchText);
            if (singleQuoteRegexResult.Count % 2 == 0)
            {
                if (!IsValidPhrase(replacedSearchText))
                {
                    status = SearchTextValidationStatus.InvalidWordCluster;
                }
            }
            else
            {
                status = SearchTextValidationStatus.InvalidWordCluster;
            }
            return status;
        }

        /// <summary>
        /// Validates the blank phrases.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Return true if searchText contain blank phrases otherwise false
        /// </returns>
        private static bool IsContainBlankPhrases(string searchText)
        {
            var final = new List<string>();
            var replacedSearchText = SearchTextFormatter.ReplaceSpecialCharacters(searchText).Trim();
            while (replacedSearchText.Length > 0)
            {
                var startValue = replacedSearchText.IndexOf(Convert.ToChar("\"", CultureInfo.InvariantCulture));
                if (startValue == -1)
                {
                    break;
                }
                var endValue = replacedSearchText.IndexOf(Convert.ToChar("\"", CultureInfo.InvariantCulture), startValue + 1);
                if (endValue == -1)
                {
                    break;
                }
                final.Add(replacedSearchText.Substring(startValue + 1, endValue - startValue - 1));
                replacedSearchText = replacedSearchText.Substring(endValue + 1);
            }
            return final.Exists(string.IsNullOrWhiteSpace);
        }

        /// <summary>
        /// Determines whether [is valid phrase] [the specified search text].
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Return true if searchText has a valid phrase otherwise false
        /// </returns>
        private static bool IsValidPhrase(string searchText)
        {
            var status = true;
            searchText = searchText.Replace("(", "").Replace(")", "");
            const string quotationMarkRegex = @"^[\w\d\S\s]*[""][""]+[\w\d\S\s]*$"; // The phrase regex (Check multiple " e.g "lorem ipsum""recht wapen", ("lorem ipsum")"recht wapen")
            var quotMarkRegex = new Regex(quotationMarkRegex, RegexOptions.None, TimeSpan.FromSeconds(60));
            if (quotMarkRegex.IsMatch(searchText))
            {
                status = false;
            }
            else
            {
                searchText = RemoveLeadingAndTrailingSpace(searchText);
                var searchWords = searchText.Split(' ').Where(word => word.Contains("\"")).ToList();
                if (searchWords.Any())
                {
                    var index = 0;
                    var isIncompletePharse = false;
                    var lastIndex = 0;
                    foreach (var word in searchWords)
                    {
                        if (IsPhraseFirstCharacterInWord(word))
                        {
                            if (searchWords.Count == 1)
                            {
                                status = IsPhraseLastCharacterInWord(word);
                                break;
                            }
                            isIncompletePharse = !IsPhraseLastCharacterInWord(word);
                            lastIndex = index;
                        }
                        else if ((IsHyphenFirstCharacterInWord(word) || IsFirstCharacterBooleanInWord(word)) && IsPhraseSecondCharacterInWord(word))
                        {
                            if (isIncompletePharse)
                            {
                                status = false;
                                break;
                            }
                            isIncompletePharse = !IsPhraseLastCharacterInWord(word);
                            lastIndex = index;
                        }
                        else if (IsPhraseLastCharacterInWord(word) && isIncompletePharse)
                        {
                            isIncompletePharse = (index - 1) != lastIndex;
                        }
                        else
                        {
                            status = false;
                            break;
                        }
                        index++;
                    }
                }
            }
            return status;
        }

        /// <summary>
        /// Determines whether the specified text is contains normal words(without NOT text).
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>Returns true if text contains normal text otherwise false</returns>
        public static bool IsContainNormalWords(string text)
        {
            var status = true;
            text = SearchTextFormatter.ReplaceSpecialCharacters(text).Trim();
            if (!string.IsNullOrWhiteSpace(text))
            {
                var normalWordCount = 0;
                var searchWords = text.Split(' ');
                for (var index = 0; index <= searchWords.Length - 1; index++)
                {
                    if (!IsHyphenFirstCharacterInWord(searchWords[index]) || IsFirstCharacterBooleanInWord(searchWords[index]))
                    {
                        normalWordCount++;
                    }
                }
                if (normalWordCount == 0)
                {
                    status = false;
                }
            }
            return status;
        }

        /// <summary>
        /// Determines whether the specified text is negative phrase.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>Returns true if negative phrase; otherwise false.</returns>
        public static bool IsNegativePhrase(string text)
        {
            const string searchNotTextRegex = @"^\s*-""[\w\s\d]+""$";
            var notTextRegex = new Regex(searchNotTextRegex, RegexOptions.None, TimeSpan.FromSeconds(60));
            return notTextRegex.IsMatch(text);
        }

        /// <summary>
        /// Validates the query syntax.
        /// </summary>
        /// <param name="inputText">The input text.</param>
        /// <returns>
        /// <returns>Return validation status</returns>
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes- If this function enables to parse input text then it considers as false")]
        public static bool ValidateQuerySyntax(string inputText)
        {
            var status = true;
            try
            {
                var queryParser = new Lucene.Net.QueryParsers.QueryParser(Lucene.Net.Util.Version.LUCENE_30, "", new Lucene.Net.Analysis.WhitespaceAnalyzer());
                queryParser.Parse(inputText);
            }
            catch
            {
                status = false;
            }
            return status;
        }

        /// <summary>
        /// Determines whether the specified search text is all search text.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        ///   <c>true</c> if the specified search text is all search text; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsAllSearchText(string searchText)
        {
            return string.IsNullOrWhiteSpace(searchText) || string.Equals(searchText, "*", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Determines whether [is phrase first character in word] [the specified word].
        /// </summary>
        /// <param name="word">The word.</param>
        /// <returns></returns>
        private static bool IsPhraseFirstCharacterInWord(string word)
        {
            return word.StartsWith("\"", StringComparison.Ordinal);
        }

        /// <summary>
        /// Determines whether [is phrase last character in word] [the specified word].
        /// </summary>
        /// <param name="word">The word.</param>
        /// <returns></returns>
        private static bool IsPhraseLastCharacterInWord(string word)
        {
            return word.EndsWith("\"", StringComparison.Ordinal);
        }

        /// <summary>
        /// Determines whether [is hyphen first character in word] [the specified word].
        /// </summary>
        /// <param name="word">The word.</param>
        /// <returns></returns>
        private static bool IsHyphenFirstCharacterInWord(string word)
        {
            return word.StartsWith("-", StringComparison.Ordinal);
        }

        /// <summary>
        /// Determines whether [is phrase second character in word] [the specified word].
        /// </summary>
        /// <param name="word">The word.</param>
        /// <returns></returns>
        private static bool IsPhraseSecondCharacterInWord(string word)
        {
            return word.Substring(1, 1) == "\"";
        }

        /// <summary>
        /// Removes the leading and trailing space.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns updated search text
        /// </returns>
        private static string RemoveLeadingAndTrailingSpace(string searchText)
        {
            const string phraseValidationRegex = @"("".+?"")";
            var phraseRegex = new Regex(phraseValidationRegex, RegexOptions.None, TimeSpan.FromSeconds(60));
            if (phraseRegex.IsMatch(searchText))
            {
                var matches = phraseRegex.Matches(searchText);
                const string leadingAndTrailingSpaceRegex = @"(^"")(\s+)|(\s+)(""$)";
                var commonSpaceRegex = new Regex(leadingAndTrailingSpaceRegex, RegexOptions.None, TimeSpan.FromSeconds(60));
                foreach (Match matchValue in matches)
                {
                    if (matchValue.Success)
                    {
                        var matchValues = commonSpaceRegex.Matches(matchValue.Value);
                        if (matchValues.Count > 0)
                        {
                            searchText = searchText.Replace(matchValue.Value, Regex.Replace(matchValue.Value, leadingAndTrailingSpaceRegex, "$1$4", RegexOptions.None, TimeSpan.FromSeconds(60)));
                        }
                    }
                }
            }
            return searchText;
        }

        /// <summary>
        /// Determines whether the specified word contains first boolean character.
        /// </summary>
        /// <param name="word">The word.</param>
        /// <returns>
        /// <c>true</c> if the specified word contains first boolean character; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsFirstCharacterBooleanInWord(string word)
        {
            return word.StartsWith("+", StringComparison.Ordinal) || word.StartsWith("?", StringComparison.Ordinal);
        }

        #endregion
    }
}

