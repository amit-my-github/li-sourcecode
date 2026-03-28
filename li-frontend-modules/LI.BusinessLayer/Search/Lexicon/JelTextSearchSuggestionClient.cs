using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Search.Lexicon;
using LI.Model.BusinessModel.Search.Lexicon.Data;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.Lexicon
{
    /// <summary>
    /// Jel text search suggestion client class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IJelTextSearchSuggestionClient" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
    public class JelTextSearchSuggestionClient : BusinessBase, IJelTextSearchSuggestionClient
    {
        #region Member variables

        /// <summary>
        /// The jel text search suggestion reader
        /// </summary>
        private readonly IJelTextSearchSuggestionReader _jelTextSearchSuggestionReader;

        /// <summary>
        /// The jel dictionary provider
        /// </summary>
        private readonly IJelDictionaryProvider _jelDictionaryProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JelTextSearchSuggestionClient" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="jelTextSearchSuggestionReader">The jel text search suggestion reader.</param>
        /// <param name="jelDictionaryProvider">The jel dictionary provider.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "jel")]
        public JelTextSearchSuggestionClient(string subSiteCode, IJelTextSearchSuggestionReader jelTextSearchSuggestionReader, IJelDictionaryProvider jelDictionaryProvider)
        {
            _jelTextSearchSuggestionReader = jelTextSearchSuggestionReader;
            _jelDictionaryProvider = jelDictionaryProvider;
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
            _jelTextSearchSuggestionReader.SubSiteCode = subSiteCode;
            _jelDictionaryProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _jelTextSearchSuggestionReader.UiCultureCode = uiCultureCode;
            _jelDictionaryProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the jel text suggestions.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Jel text search suggestions response
        /// </returns>
        public JelTextSearchSuggestionResponse GetJelTextSuggestions(string searchText, int userId)
        {
            var response = new JelTextSearchSuggestionResponse();
            var accessibleDictionaries = _jelDictionaryProvider.GetDictionaries(userId);
            if (accessibleDictionaries.HasItem() && !string.IsNullOrWhiteSpace(searchText))
            {
                var jelApiUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.JuridischEconomischLexiconApiUrl, SubSiteCode);
                var requestUrl = string.Format(CultureInfo.InvariantCulture, jelApiUrl, searchText.ToUrlEncode());
                var textSearchSuggestionData = _jelTextSearchSuggestionReader.GetJelTextSearchSuggestionData(requestUrl);
                if (!string.IsNullOrWhiteSpace(textSearchSuggestionData))
                {
                    var jelTextSuggestionResponse = ParseJson(textSearchSuggestionData, searchText);
                    if (jelTextSuggestionResponse.Results != null)
                    {
                        jelTextSuggestionResponse.Results.Result = jelTextSuggestionResponse.Results.Result.GroupBy(y => new { y.Term, y.Dictionary, y.Meaning }).Select(x => x.First()).ToList();
                        var distinctSuggestions = jelTextSuggestionResponse.Results.Result;
                        var wordsToRemove = distinctSuggestions.Where(g => jelTextSuggestionResponse.Results.Result.Any(a => string.Equals($"to {g.Meaning}", a.Meaning, StringComparison.OrdinalIgnoreCase))).Select(g => g.Meaning).ToList();
                        if (wordsToRemove.Count != 0)
                        {
                            jelTextSuggestionResponse.Results.Result = jelTextSuggestionResponse.Results.Result.Where(x => !wordsToRemove.Contains(x.Meaning, StringComparer.Ordinal)).ToList();
                        }
                    }
                    response = ParseResult(jelTextSuggestionResponse, accessibleDictionaries);
                }
            }
            return response;
        }

        /// <summary>
        /// Parses the json.
        /// </summary>
        /// <param name="textSearchSuggestionData">The text search suggestion data.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns Jel text suggestion response
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private static JelTextSuggestionResponse ParseJson(string textSearchSuggestionData, string searchText)
        {
            var jelTextSuggestionResponse = new JelTextSuggestionResponse();
            if (!string.IsNullOrWhiteSpace(textSearchSuggestionData))
            {
                try
                {
                    var jsonObject = JObject.Parse(textSearchSuggestionData);
                    var responseData = jsonObject.SelectToken("results");
                    var token = responseData.SelectToken("result");
                    if (token is JArray)
                    {
                        jelTextSuggestionResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<JelTextSuggestionResponse>(textSearchSuggestionData);
                    }
                    else if (token is JObject)
                    {
                        var jelResult = token.ToObject<JelTextSuggestion>();
                        jelTextSuggestionResponse.Results = new JelTextSuggestionResults();
                        jelTextSuggestionResponse.Results.Result.Add(jelResult);
                    }
                }
                catch (Exception exception)
                {
                    ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "{0} {1} {2} ", "Exception occured while fetching Jel suggestions: " + exception, Environment.NewLine, "[Search text]: " + searchText));
                }
            }

            return jelTextSuggestionResponse;
        }

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="accessibleDictionaries">The accessible dictionaries.</param>
        /// <returns>
        /// Returns Jel text search suggestion response
        /// </returns>
        private static JelTextSearchSuggestionResponse ParseResult(JelTextSuggestionResponse response, ICollection<string> accessibleDictionaries)
        {
            var jelTextSearchSuggestionResponse = new JelTextSearchSuggestionResponse();
            if (response?.Results != null && response.Results.Result.Count > 0 && accessibleDictionaries != null && accessibleDictionaries.Count > 0)
            {
                var terms = response.Results.Result.Select(x => x.Term).Distinct().ToList();
                foreach (var term in terms)
                {
                    var dictionariesOrder = new Dictionary<string, string> {
                        { "jel_nlen", "1" },
                        { "jel_ennl", "2" },
                        { "jel_nlde", "3" },
                        { "jel_deen", "4" },
                        { "jel_ende", "5" },
                    };
                    var dictionaries = response.Results.Result.Where(x => string.Equals(x.Term, term, StringComparison.Ordinal) && accessibleDictionaries.Contains(x.Dictionary)).Select(x => x.Dictionary).OrderBy(x => dictionariesOrder.TryGetValue(x, out string key) ? key : x).Distinct().ToList();
                    if (dictionaries.Count == 0)
                    {
                        continue;
                    }
                    var jelResult = GetDictionaries(response, dictionaries, term);
                    if (!string.IsNullOrWhiteSpace(jelResult.Term) && jelResult.Dictionaries.Count > 0)
                    {
                        jelTextSearchSuggestionResponse.JelResult.Add(jelResult);
                    }
                }
            }
            return jelTextSearchSuggestionResponse;
        }

        /// <summary>
        /// Gets the dictionaries.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="dictionaries">The dictionaries.</param>
        /// <param name="term">The term.</param>
        private static JelResult GetDictionaries(JelTextSuggestionResponse response, ICollection<string> dictionaries, string term)
        {
            var jelResult = new JelResult
            {
                Term = term
            };
            foreach (var dictionary in dictionaries)
            {
                var meanings = response.Results.Result.Where(x => string.Equals(x.Term, term, StringComparison.Ordinal) && string.Equals(x.Dictionary, dictionary, StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(x.Meaning)).Select(x => x.Meaning).ToList();
                if (meanings.Count == 0)
                {
                    continue;
                }
                var deepLink = response.Results.Result.Where(x => string.Equals(x.Term, term, StringComparison.Ordinal) && string.Equals(x.Dictionary, dictionary, StringComparison.Ordinal)).Select(x => x.DeepLink).FirstOrDefault();
                var jelDictionary = new JelDictionary
                {
                    DeepLink = deepLink,
                    Dictionary = dictionary
                };
                jelDictionary.Meanings.AddRange(meanings);
                jelResult.Dictionaries.Add(jelDictionary);
            }
            return jelResult;
        }

        #endregion
    }
}

