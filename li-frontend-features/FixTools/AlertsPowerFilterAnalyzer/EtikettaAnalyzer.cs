using System.Text;
using System.Web;
using AlertsPowerFilterAnalyzer.Alerts;
using AlertsPowerFilterAnalyzer.Log;
using LI.Common.General;
using LI.CommonAPI.Extensions;
using LI.Core.Common.Constants;
using LI.Etiketta;
using LI.Etiketta.Data;
using LI.Etiketta.Extensions;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ApplicationSetting = AlertsPowerFilterAnalyzer.Configuration.ApplicationSetting;
using Constants = LI.Etiketta.Constants;

namespace AlertsPowerFilterAnalyzer
{

    /// <summary>
    /// Etiketta analyzer class
    /// </summary>
    public class EtikettaAnalyzer : IEtikettaAnalyzer
    {

        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the EtikettaSearch class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        public EtikettaAnalyzer(ILogger logger)
        {
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Do the Etiketta search.
        /// </summary>
        /// <param name="cleanedSearchtext">The filter text.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="isAlertMigrationRequired">Is alert migration required or not.</param>
        /// <returns>
        /// Returns power filter analysis result
        /// </returns>
        public PowerFilterAnalysisResult Analyze(string cleanedSearchtext, Alert alertInfo, bool isAlertMigrationRequired)
        {
            var search = cleanedSearchtext.Trim();

            var powerFilters = new List<string>();
            var solrFilters = new List<string>();
            IEtikettaClient client = new EtikettaClient(new EtikettaReader());
            client.Url = ApplicationSetting.EtikettaUrl;
            client.Timeout = Convert.ToInt16(ApplicationSetting.EtikettaRequestTimeout);
            var result = client.ProcessText(search);
            if (result != null)
            {
                if (result.Clusters.HasItem())
                {
                    foreach (Cluster clusterItem in result.Clusters)
                    {
                        if (clusterItem == null || !clusterItem.Concepts.HasItem()) continue;
                        foreach (Concept conceptItem in clusterItem.Concepts)
                        {
                            if (!string.IsNullOrWhiteSpace(conceptItem.ThesaurusName) && string.Equals(conceptItem.ThesaurusName, "DocRef", StringComparison.OrdinalIgnoreCase))
                            {
                                var wordRegexString = GetWordStringRegexPattern(clusterItem);
                                if (!string.IsNullOrWhiteSpace(wordRegexString))
                                {
                                    try
                                    {
                                        var reg = new Regex(wordRegexString, RegexOptions.IgnoreCase);
                                        if (!string.IsNullOrWhiteSpace(search))
                                        {
                                            search = reg.Replace(search, string.Empty);
                                        }
                                    }
                                    catch (ArgumentException ex)
                                    {
                                        _logger.Error(new LogData { OtherDetails = ex.ToString(), AlertId = alertInfo.AlertId, AlertName = alertInfo.AlertName, SearchText = alertInfo.SearchInfo.SearchText });
                                        throw;
                                    }

                                }

                            }
                            if (conceptItem.Metadata == null) continue;
                            if (!string.IsNullOrWhiteSpace(conceptItem.Metadata.MetadataType) && string.Equals(conceptItem.Metadata.MetadataType, Constants.MetadataType.MetaFilter, StringComparison.OrdinalIgnoreCase))
                            {
                                if (isAlertMigrationRequired)
                                {
                                    solrFilters.Add(GenerateFilter(conceptItem.Metadata.SolrFilter, conceptItem.Metadata.MetaFilterField, conceptItem.Term));    
                                }
                                if (!string.IsNullOrWhiteSpace(conceptItem.Metadata.MetaFilterType) && String.Equals(conceptItem.Metadata.MetaFilterType, MetaFilterType.PowerFilter, StringComparison.OrdinalIgnoreCase))
                                {
                                    var wordString = clusterItem.GetWordString();
                                    powerFilters.Add(wordString);    
                                }
                            }

                        }
                    }
                }
            }
            return new PowerFilterAnalysisResult {PowerFilters = powerFilters, SearchTerm = search, SolrFilters = solrFilters};
        }

        /// <summary>
        /// Gets the word string regex pattern.
        /// </summary>
        /// <param name="objCluster">The object cluster.</param>
        /// <returns>
        /// Returns word string regex pattern.
        /// </returns>
        private static string GetWordStringRegexPattern(Cluster objCluster)
        {
            var wordStringRegex = new StringBuilder();
            var words = objCluster.GetSortedWords();
            var lastWordEndPosition = 0;
            if (words != null && words.Count > 0)
            {
                foreach (var item in words)
                {
                    if (!String.IsNullOrWhiteSpace(item.Term))
                    {
                        if (lastWordEndPosition > 0 && (item.Start - lastWordEndPosition) > 0)
                        {
                            wordStringRegex.Append(".{" + (item.Start - lastWordEndPosition) + "}");
                        }
                        wordStringRegex.Append(CommonFunctions.ReplaceRegexSpecialChars(item.Term));
                        lastWordEndPosition = item.Start + item.Length;
                    }
                }
            }
            return wordStringRegex.ToString();
        }

        /// <summary>
        /// Generates the filter.
        /// </summary>
        /// <param name="solrFilter">The solr filter.</param>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="fieldValue">The field value.</param>
        /// <returns>
        /// Returns filter
        /// </returns>
        private static string GenerateFilter(string solrFilter,string fieldName,string fieldValue)
        {
            if (!string.IsNullOrWhiteSpace(solrFilter))
            {
                return solrFilter;
            }
            if (!string.IsNullOrWhiteSpace(fieldValue))
            {
                return  fieldName + ":\"" + HttpUtility.UrlEncode(CommonFunctions.ReplaceSolrEscapeChars(fieldValue, Enums.SolrEscapeCharactersType.All.ToString())) + "\"";
            }
            return string.Empty;
        }

        #endregion

    }
}