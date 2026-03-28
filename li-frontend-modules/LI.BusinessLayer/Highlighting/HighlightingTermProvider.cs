using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Highlighting.Data;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.IO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Documents;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Color = System.Drawing.Color;

namespace LI.BusinessLayer.Highlighting
{
    /// <summary>
    /// Highlighting terms provider class
    /// </summary>
    public class HighlightingTermProvider : BusinessBase, IHighlightingTermProvider
    {
        #region Member variables

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The highlighting data provider
        /// </summary>
        private readonly IHighlightingDataProvider _highlightingDataProvider;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HighlightingTermProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="highlightingDataProvider">The highlighting data provider.</param>
        /// <param name="fileWrapper">The file wrapper.</param>
        public HighlightingTermProvider(string subSiteCode, IAppUserRepository appUserRepository, IHighlightingDataProvider highlightingDataProvider, IFileWrapper fileWrapper)
        {
            _appUserRepository = appUserRepository;
            _highlightingDataProvider = highlightingDataProvider;
            _fileWrapper = fileWrapper;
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
            _highlightingDataProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _highlightingDataProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the highlight terms.
        /// </summary>
        /// <param name="scopedSearcherRequest">The scoped searcher request.</param>
        /// <returns>
        /// Returns the highlighting terms.
        /// </returns>
        public ICollection<string> GetHighlightTerms(ScopedSearcherRequest scopedSearcherRequest)
        {
            var highlightTerms = new List<string>();
            if(scopedSearcherRequest != null)
            {
                var userData = _appUserRepository.GetBasicInformation(scopedSearcherRequest.UserId);
                if (userData != null)
                {
                    var textHighlightingTermsDetail = new TextHighlightingTermsDetail
                    {
                        DocumentId = scopedSearcherRequest.DocumentId,
                        UserId = scopedSearcherRequest.UserId,
                        SearchText = scopedSearcherRequest.SearchText,
                        CompanyId = userData.CompID,
                        IsBooleanWildcardSearch = false
                    };
                    var terms = GetFreeTextHighlightTerms(textHighlightingTermsDetail);
                    var termList = GetFreeTextHighlightedTerms(terms);
                    if (termList != null)
                    {
                        termList = GetRefineTerms(termList);
                        highlightTerms.AddRange(termList.Terms.Select(highlightTerm => highlightTerm.Text));
                    }
                }
            }
            return highlightTerms;
        }

        /// <summary>
        /// Gets the free text highlight terms.
        /// </summary>
        /// <param name="textHighlightingTermsDetail">The text highlighting terms detail.</param>
        /// <returns>
        /// Returns highlight terms list
        /// </returns>
        public IDictionary<string, ICollection<Word>> GetFreeTextHighlightTerms(TextHighlightingTermsDetail textHighlightingTermsDetail)
        {
            var highlightTerms = new Dictionary<string, ICollection<Word>>();
            if (!string.IsNullOrWhiteSpace(textHighlightingTermsDetail.SearchText))
            {
                _highlightingDataProvider.DocumentIds = new List<string> { textHighlightingTermsDetail.DocumentId };
                _highlightingDataProvider.SearchText = textHighlightingTermsDetail.SearchText;
                _highlightingDataProvider.UserId = textHighlightingTermsDetail.UserId;
                _highlightingDataProvider.CompanyId = textHighlightingTermsDetail.CompanyId;
                _highlightingDataProvider.BooleanWildcardSearch = textHighlightingTermsDetail.IsBooleanWildcardSearch;
                var documentSnippets = _highlightingDataProvider.Execute();
                if (documentSnippets != null && documentSnippets.Count > 0 && documentSnippets.ElementAt(0).Snippets.Count > 0)
                {
                    foreach (var snippet in documentSnippets.ElementAt(0).Snippets)
                    {
                        CollectHighlightTerm(snippet, highlightTerms);
                    }
                }
            }
            return highlightTerms;
        }

        /// <summary>
        /// Gets the free text highlighted terms.
        /// </summary>
        /// <param name="terms">The terms.</param>
        /// <returns>
        /// Returns term list
        /// </returns>
        public TermResult GetFreeTextHighlightedTerms(IDictionary<string, ICollection<Word>> terms)
        {
            var termResult = new TermResult();
            if (terms != null)
            {
                foreach (KeyValuePair<string, ICollection<Word>> keyValuePair in terms)
                {
                    if (!string.IsNullOrWhiteSpace(keyValuePair.Key))
                    {
                        var term = new Term { Text = keyValuePair.Key, ForegroundColor = Color.Black, BackgroundColor = HtmlHighlighter.FirstHighlightColor, Position = 0 };
                        term.SurroundingWords.AddRange(keyValuePair.Value);
                        termResult.Terms.Add(term);
                    }
                }
            }
            return termResult;
        }

        /// <summary>
        /// Gets the refine terms.
        /// </summary>
        /// <param name="termResult">The term result.</param>
        /// <returns>
        /// Returns refine term list
        /// </returns>
        public TermResult GetRefineTerms(TermResult termResult)
        {
            var processedTerms = new Hashtable();
            var refineTermResult = new TermResult();
            if(termResult != null)
            {
                foreach (var term in termResult.Terms)
                {
                    if (term != null && !string.IsNullOrWhiteSpace(term.Text) && term.Text.Trim().Split(new[] {' '}, StringSplitOptions.RemoveEmptyEntries).Length > 1)
                    {
                        term.IsMultipleWords = true;
                    }
                    if (term != null && !string.IsNullOrWhiteSpace(term.Text) && !processedTerms.ContainsKey(term.Text.ToLower(CultureInfo.CurrentCulture)))
                    {
                        processedTerms.Add(term.Text.ToLower(CultureInfo.CurrentCulture), "");
                        refineTermResult.Terms.Add(term);
                    }
                }
            }
            return refineTermResult;
        }

        /// <summary>
        /// Collects the highlight term.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="highlightTerms">The highlight terms.</param>
        private void CollectHighlightTerm(string text, IDictionary<string, ICollection<Word>> highlightTerms)
        {
            Regex rx;
            text = new Regex("</em>\\s+<em>", RegexOptions.None, TimeSpan.FromSeconds(300)).Replace(text, " ");
            // Process Wordseparators ([<em>NJ</em> <em>2005</em>, <em>1</em>] becomes [<em>NJ 2005, 1</em>]
            var wordSeparators = ConfigurationParameter.WordSeparators;
            if (!string.IsNullOrWhiteSpace(wordSeparators))
            {
                wordSeparators = HtmlHighlighter.ReplaceSpecialWordSeparators(wordSeparators);
                var h1Words = "[" + wordSeparators + "]*\\s+";
                rx = new Regex("</em>" + h1Words + "<em>", RegexOptions.None, TimeSpan.FromSeconds(300));
                foreach (Match match in rx.Matches(text))
                {
                    var h1Term = match.Value.Trim().Replace("<em>", "").Replace("</em>", "");
                    if (!string.IsNullOrWhiteSpace(match.Value))
                    {
                        text = text.Replace(match.Value, h1Term);
                    }
                }
            }
            // Process Stopwords [<em>recht</em> <em>van</em> <em>gebruik</em> en <em>bewoning</em> <em>voor</em> de <em>langstlevende</em>] becomes [<em>recht van gebruik en bewoning voor de langstlevende</em>]
            var stopWords = GetStopWords();
            if (!string.IsNullOrWhiteSpace(stopWords))
            {
                var stopWordsBetweenFindPattern = $"(</em>(?<space1>\\s+)(?<stopword>{stopWords})(?<space2>\\s+)<em>)";
                var stopWordsBetweenReplacePattern = "${space1}${stopword}${space2}";
                var stopWordsBetweenRegex = new Regex(stopWordsBetweenFindPattern, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(300));
                text = stopWordsBetweenRegex.Replace(text, stopWordsBetweenReplacePattern);
            }
            text = ExtendWordClusters(text);
            rx = new Regex("<em>(.*?)</em>", RegexOptions.Singleline, TimeSpan.FromSeconds(300));
            var matches = rx.Matches(text);
            foreach (Match match in matches)
            {
                var matchedText = match.Groups[1].Value;
                var word = GetPrePostWords(text, match);
                if (!highlightTerms.ContainsKey(matchedText))
                {
                    highlightTerms.Add(matchedText, new List<Word> { word });
                }
                else
                {
                    var words = highlightTerms[matchedText].ToList();
                    if (words.Find(x => string.Equals(x.PreText, word.PreText, StringComparison.OrdinalIgnoreCase) && string.Equals(x.PostText, word.PostText, StringComparison.OrdinalIgnoreCase)) == null)
                    {
                        words.Add(word);
                    }
                    highlightTerms[matchedText] = words;
                }
            }
        }

        /// <summary>
        /// Gets the stop words.
        /// </summary>
        /// <returns>
        /// Returns file content
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private string GetStopWords()
        {
            var stopWordFile = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.StopWordsFile, SubSiteCode);
            var fileContent = string.Empty;
            if (!string.IsNullOrWhiteSpace(stopWordFile) && _fileWrapper.Exists(stopWordFile))
            {
                fileContent = _fileWrapper.ReadAllText(stopWordFile);
            }
            if (!string.IsNullOrWhiteSpace(fileContent))
            {
                fileContent = fileContent.Replace("\r\n", "|");
            }
            return fileContent;
        }

        /// <summary>
        /// Extends the word cluster.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns text
        /// </returns>
        private static string ExtendWordClusters(string text)
        {
            var regex = new Regex("</em>\\w+", RegexOptions.None, TimeSpan.FromSeconds(300));
            string finalMatch;
            foreach (Match match in regex.Matches(text))
            {
                finalMatch = match.Value.IndexOf("_", StringComparison.Ordinal) != -1 ? match.Value.Substring(0, match.Value.IndexOf("_", StringComparison.Ordinal)) : match.Value;
                if (!string.IsNullOrWhiteSpace(finalMatch))
                {
                    var extendTerm = finalMatch.Substring(5) + "</em>";
                    text = text.Replace(finalMatch, extendTerm);
                }
            }
            regex = new Regex("\\w+<em>", RegexOptions.None, TimeSpan.FromSeconds(300));
            foreach (Match match in regex.Matches(text))
            {
                finalMatch = match.Value.IndexOf("_", StringComparison.Ordinal) != -1 ? match.Value.Substring(match.Value.IndexOf("_", StringComparison.Ordinal)) : match.Value;
                if (!string.IsNullOrWhiteSpace(finalMatch))
                {
                    var extendTerm = "<em>" + finalMatch.Substring(0, finalMatch.Length - 4);
                    text = text.Replace(finalMatch, extendTerm.Trim());
                }
            }
            return text;
        }

        /// <summary>
        /// Gets the pre post words.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="match">The match.</param>
        /// <returns>
        /// Returns pre post words
        /// </returns>
        private static Word GetPrePostWords(string text, Match match)
        {
            const int highlightWordLookupLength = Highlight.StrictHighlightWordLookupLength;
            const int toleranceForEmTag = 5;
            const int riskAvoidLength = 20;
            var startIndex = match.Index - highlightWordLookupLength - toleranceForEmTag;
            var length = highlightWordLookupLength + toleranceForEmTag;
            if (startIndex < 0)
            {
                startIndex = 0;
            }
            var preWord = text.Substring(startIndex, Math.Min(length, riskAvoidLength));
            startIndex = match.Index + match.Length;
            if (length > text.Length - startIndex)
            {
                length = text.Length - startIndex;
            }
            var postWord = text.Substring(startIndex, Math.Min(length, riskAvoidLength));
            var word = new Word
            {
                PreText = Right(Regex.Replace(preWord, "</(.*)>", "", RegexOptions.None, TimeSpan.FromSeconds(300)).ToHtmlEncode(), highlightWordLookupLength),
                PostText = Left(Regex.Replace(postWord, "<(.*)>", "", RegexOptions.None, TimeSpan.FromSeconds(300)).ToHtmlEncode(), highlightWordLookupLength)
            };
            return word;
        }

        /// <summary>
        /// Rights the specified value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="length">The length.</param>
        /// <returns>
        /// Returns pre text word
        /// </returns>
        private static string Right(string value, int length)
        {
            return value.Length <= length ? value : value.Substring(value.Length - length);
        }

        /// <summary>
        /// Lefts the specified value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="length">The length.</param>
        /// <returns>
        /// Returns post text word
        /// </returns>
        private static string Left(string value, int length)
        {
            return value.Length <= length ? value : value.Substring(0, length);
        }

        #endregion
    }
}
