using LI.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.Core.Search
{
    /// <summary>
    /// Search text processor class
    /// </summary>
    public static class SearchTextProcessor
    {
        #region Member variables

        /// <summary>
        /// The non word chars regex
        /// </summary>
        private const string NonWordCharsRegex = "\\[\\]\\(\\)\\*\\}\\{";

        /// <summary>
        /// The phrase regex
        /// </summary>
        private const string PhraseRegex = "\"(.*?)\"";

        /// <summary>
        /// The boolean operators group regex, excluding NOT
        /// </summary>
        private const string BooleanOperatorsGroupRegex = "(AND|OR)";

        /// <summary>
        /// The negative boolean operators group regex
        /// </summary>
        private const string NegativeBooleanOperatorsGroupRegex = "(NOT)";

        /// <summary>
        /// The word and phrase regex
        /// </summary>
        private const string WordAndPhraseRegex = "(?:\"(.*?)\")|([\\w-_&$€%']+)";

        /// <summary>
        /// The boolean operators
        /// </summary>
        private static readonly string[] BooleanOperators = { "AND", "OR", "NOT" };

        /// <summary>
        /// The OR operator regex
        /// </summary>
        private const string OrOperatorRegex = "(?:\\sOR\\s)";

        /// <summary>
        /// The and relation exist at end regex
        /// </summary>
        private const string AndRelationExistAtEndRegex = "(?:\\sAND\\s\\\"?\\b\\w+\\\"?)$";

        /// <summary>
        /// The query wrapped with parentheses regex
        /// </summary>
        private const string QueryWrappedWithParenthesesRegex = "(?<WrappedQuery>\\((?>\\((?<c>)|[^()]+|\\)(?<-c>))*(?(c)(?!))\\))";

        /// <summary>
        /// The empty braces regex
        /// </summary>
        private const string EmptyBracesRegex = "\\((\\s+)?\\)";

        #endregion

        #region Methods

        /// <summary>
        /// Filters the negative text.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="cleanNegativeText">if set to <c>true</c> if allow negative text cleanup.</param>
        /// <param name="negativeWords">The negative words.</param>
        /// <param name="negativePhrases">The negative phrases.</param>
        /// <returns>
        /// Returns original text if <c>cleanNegativeText</c> set to false; otherwise cleaned text
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "2")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "3")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#")]
        public static string FilterNegativeText(string text, bool cleanNegativeText, out List<string> negativeWords, out List<string> negativePhrases)
        {
            negativeWords = new List<string>();
            negativePhrases = new List<string>();
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            text = text.Trim();
            var lookupRegex = new Regex("(^|\\s+)-\"[\\w\\s\\d" + NonWordCharsRegex + "]+\"|(^|\\s+)-[\\w" + NonWordCharsRegex + "]+", RegexOptions.None, TimeSpan.FromSeconds(60));
            var matches = lookupRegex.Matches(text);
            if (matches.Count > 0)
            {
                foreach (Match match in matches)
                {
                    var negativeText = match.Value.Trim().TrimStart('-').Trim();
                    if (negativeText.StartsWith("\"", StringComparison.Ordinal))
                    {
                        negativeText = negativeText.Trim('"').Trim();
                        if (negativePhrases.IndexOf(negativeText) == -1)
                        {
                            negativePhrases.Add(negativeText);
                        }
                    }
                    else if (negativeWords.IndexOf(negativeText) == -1)
                    {
                        negativeWords.Add(negativeText);
                    }
                    if (cleanNegativeText)
                    {
                        text = text.Replace(match.Value, string.Empty);
                    }
                }
                text = SearchTextFormatter.RemoveMultipleSpaces(text);
            }
            return text.Trim();
        }

        /// <summary>
        /// Gets the phrases.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns phrases
        /// </returns>
        public static IList<string> GetPhrases(string text)
        {
            var phrases = new List<string>();
            if (!string.IsNullOrWhiteSpace(text))
            {
                var lookupRegex = new Regex(PhraseRegex, RegexOptions.None, TimeSpan.FromSeconds(60));
                var matches = lookupRegex.Matches(text);
                if (matches.Count > 0)
                {
                    foreach (Match match in matches)
                    {
                        var phrase = match.Groups[1].Value;
                        if (phrases.IndexOf(phrase) == -1 && !string.IsNullOrWhiteSpace(phrase.Trim()))
                        {
                            phrases.Add(phrase.Trim());
                        }
                    }
                }
            }
            return phrases;
        }

        /// <summary>
        /// Gets the words and phrases.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns list of words and phrase
        /// </returns>
        public static IList<string> GetQueryTerms(string query)
        {
            var queryTerms = new List<string>();
            if (!string.IsNullOrWhiteSpace(query))
            {
                var lookupRegex = new Regex(WordAndPhraseRegex, RegexOptions.None, TimeSpan.FromSeconds(60));
                var matches = lookupRegex.Matches(query);
                if (matches.Count > 0)
                {
                    foreach (Match match in matches)
                    {
                        if (match.Groups.Count == 3)
                        {
                            var phrase = match.Groups[1].Value;
                            var word = match.Groups[2].Value;
                            var queryTerm = !string.IsNullOrWhiteSpace(phrase) ? phrase : word;
                            if (queryTerms.IndexOf(queryTerm) == -1 && !string.IsNullOrWhiteSpace(queryTerm) && !BooleanOperators.ContainsWithoutCase(queryTerm))
                            {
                                queryTerms.Add(queryTerm.Trim());
                            }
                        }
                    }
                }
            }
            return queryTerms;
        }

        /// <summary>
        /// Gets the text without phrases.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns text without phrases
        /// </returns>
        public static string GetTextWithoutPhrases(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            var lookupRegex = new Regex(PhraseRegex, RegexOptions.None, TimeSpan.FromSeconds(60));
            text = lookupRegex.Replace(text, string.Empty);
            return SearchTextFormatter.RemoveMultipleSpaces(text).Trim();
        }

        /// <summary>
        /// Gets the words.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns words
        /// </returns>
        public static IList<string> GetWords(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? new List<string>() : text.Split(new[] { ' ' }, StringSplitOptions.None).Where(w => !string.IsNullOrWhiteSpace(w)).Distinct().ToList();
        }

        /// <summary>
        /// Adds the phrase.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="keyword">The text.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        public static string AddPhrase(string query, string keyword)
        {
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var newPhrase = keyword.Trim().ReplaceAll(new[] { "\"" }, string.Empty);
                if (string.IsNullOrWhiteSpace(query))
                {
                    return $"\"{newPhrase}\"";
                }
                var isOrRelationshipExistInQuery = Regex.IsMatch(query, OrOperatorRegex, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                var isQueryAlreadyWrappedWithParentheses = IsQueryAlreadyWrappedWithParentheses(query);
                var isAndRelationExistAtEnd = Regex.IsMatch(query, AndRelationExistAtEndRegex, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                return isOrRelationshipExistInQuery && !(isQueryAlreadyWrappedWithParentheses || isAndRelationExistAtEnd) ? $"({query}) AND \"{newPhrase}\"" : $"{query} AND \"{newPhrase}\"";
            }
            return query;
        }

        /// <summary>
        /// Removes the phrases.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="phrasesToRemove">The phrases to remove.</param>
        /// <returns>
        /// Returns query
        /// </returns>
        public static string RemovePhrases(string query, ICollection<string> phrasesToRemove)
        {
            if (!string.IsNullOrWhiteSpace(query) && phrasesToRemove != null && phrasesToRemove.Count > 0)
            {
                query = Regex.Replace(query, @"\s+", " ", RegexOptions.None, TimeSpan.FromSeconds(60));
                foreach (var phrase in phrasesToRemove.Where(x => !string.IsNullOrWhiteSpace(x)))
                {
                    query = Regex.Replace(query, $"(\\s?{NegativeBooleanOperatorsGroupRegex}?\\s?((?:\"{phrase}\"\\s?)|(?:({phrase}\\s?\\b?{BooleanOperatorsGroupRegex}))|({phrase}(?=\\)))|(\\b[^\"]{phrase}+$\\b)){BooleanOperatorsGroupRegex}?)", string.Empty, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                }
                query = Regex.Replace(query, $"\\s{BooleanOperatorsGroupRegex}\\s?\\)", ")", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                query = Regex.Replace(query, $"\\s?\\b{NegativeBooleanOperatorsGroupRegex}?\\b\\s?\\((\\s+)?\\)\\s?(\\b{BooleanOperatorsGroupRegex}\\b)?", string.Empty, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                query = Regex.Replace(query, $"\\(\\)\\s{BooleanOperatorsGroupRegex}\\s?", string.Empty, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                query = Regex.Replace(query, $"\\s{BooleanOperatorsGroupRegex}\\s?\\(\\)", string.Empty, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                query = Regex.Replace(query, $"^(\\s?\\b{BooleanOperatorsGroupRegex}\\b\\s?)|(\\s?\\b{BooleanOperatorsGroupRegex}\\b\\s?)$", string.Empty, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                query = Regex.Replace(query, @"\((\s+)?", "(", RegexOptions.None, TimeSpan.FromSeconds(60));
                query = Regex.Replace(query, $"\\s+?{BooleanOperatorsGroupRegex}?(\\s+)?\\)", ")", RegexOptions.None, TimeSpan.FromSeconds(60));                
                query = CleanupEmptyBraces(query);
                query = Regex.Replace(query, @"(^\s|\s+$)", string.Empty, RegexOptions.None, TimeSpan.FromSeconds(60));
            }
            return query;
        }
        
        /// <summary>
        /// Determines whether is query already wrapped with parentheses.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        ///   <c>true</c> if is query already wrapped with parentheses; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsQueryAlreadyWrappedWithParentheses(string query)
        {
            var isQueryAlreadyWrappedWithParentheses = false;
            var wrappedQueryMatch = Regex.Match(query, QueryWrappedWithParenthesesRegex, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            if (wrappedQueryMatch != null && wrappedQueryMatch.Groups.Count > 0)
            {
                var matchedQuery = wrappedQueryMatch.Groups["WrappedQuery"].Value;
                isQueryAlreadyWrappedWithParentheses = string.Equals(matchedQuery, query, StringComparison.OrdinalIgnoreCase);
            }
            return isQueryAlreadyWrappedWithParentheses;
        }

        /// <summary>
        /// Cleanups the empty braces.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns query without empty braces and boolean query relationship if any
        /// </returns>
        private static string CleanupEmptyBraces(string query)
        {
            while (Regex.IsMatch(query, EmptyBracesRegex, RegexOptions.None, TimeSpan.FromSeconds(60)))
            {
                query = Regex.Replace(query, $"(\\s+)?{EmptyBracesRegex}(\\s+)?{BooleanOperatorsGroupRegex}?(\\s+)?", string.Empty, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            }
            return query;
        }

        #endregion
    }
}
