using AlertsPowerFilterAnalyzer.Alerts;
using AlertsPowerFilterAnalyzer.Log;
using LI.CommonAPI.Extensions;
using LI.Configuration.ApplicationServer;
using LI.Core.Common.Constants;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;

namespace AlertsPowerFilterAnalyzer
{

    /// <summary>
    /// Meta filter match processor class
    /// </summary>
    public class MetaFilterMatchProcessor : IMetaFilterMatchProcessor
    {
        #region Member variables

        /// <summary>
        /// The meta search
        /// </summary>
        private readonly IMetaSearchConfig _metaSearch;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the MetaFilterMatch class.
        /// </summary>
        /// <param name="metaSearch">The meta search.</param>
        /// <param name="logger">The logger.</param>
        public MetaFilterMatchProcessor(IMetaSearchConfig metaSearch, ILogger logger)
        {
            _metaSearch = metaSearch;
            _logger = logger;

        }

        #endregion

        #region Methods

        /// <summary>
        /// Does the match.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="isAlertMigrationRequired">Is alert migration required or not.</param>
        /// <returns>
        /// Returns power filter analysis result
        /// </returns>
        public PowerFilterAnalysisResult GetPowerfilters(PowerFilterAnalysisResult result, Alert alertInfo, bool isAlertMigrationRequired)
        {
            var search = string.Empty;
            var powerFilterWords = new List<string>();
            var solrFilters = new List<string>();

            if (result != null)
            {
                search = result.SearchTerm.Trim();
                powerFilterWords = result.PowerFilters ?? new List<string>();
                solrFilters = result.SolrFilters?? new List<string>();
            }

            var metaFilterMatch = _metaSearch.GetData("LI");
            if (metaFilterMatch.HasData())
            {
                DataRow[] metaPowerFilter = metaFilterMatch.Tables["MetaFilterMatch"].AsEnumerable().Where(drRow => drRow.Field<string>("MetaFilterType") == MetaFilterType.PowerFilter).Select(dr => dr).ToArray();
                if (metaPowerFilter.Length > 0)
                {
                    foreach (DataRow metaMatchItem in metaPowerFilter)
                    {
                        var regExMain = metaMatchItem.Field<string>("MatchRegexp");
                        var filterCase = metaMatchItem.Table.Columns.Contains("Case") ? metaMatchItem.Field<string>("Case") : string.Empty;
                        var applyWildcard = metaMatchItem.Table.Columns.Contains("ApplyWildCard") ? metaMatchItem.Field<string>("ApplyWildCard") : string.Empty;
                        if (regExMain.IndexOf("\\i", StringComparison.Ordinal) != -1)
                        {
                            regExMain = regExMain.Replace("\\i", string.Empty);
                        }
                        try
                        {
                            if (string.IsNullOrWhiteSpace(search)) continue;
                            var reg = new Regex(regExMain, RegexOptions.IgnoreCase);
                            var match = reg.Matches(search);
                            if (match.Count <= 0) continue;
                            foreach (Match matchItem in match)
                            {
                                if (matchItem.Index >= 0)
                                {
                                    powerFilterWords.Add(matchItem.Value);
                                    if (isAlertMigrationRequired)
                                    {
                                        solrFilters.Add(GenerateFilter(metaMatchItem.Field<string>("MetaFilter"), matchItem, filterCase, applyWildcard));    
                                    }
                                }
                                if (!string.IsNullOrWhiteSpace(search))
                                {
                                    search = Regex.Replace(search, matchItem.Value, string.Empty, RegexOptions.IgnoreCase);
                                }
                            }
                        }
                        catch (ArgumentException ex)
                        {
                            _logger.Error(new LogData { OtherDetails = ex.ToString(), AlertId = alertInfo.AlertId, AlertName = alertInfo.AlertName, SearchText = alertInfo.SearchInfo.SearchText });
                            throw;
                        }
                    }
                }
            }
            return new PowerFilterAnalysisResult {PowerFilters = powerFilterWords, SolrFilters = solrFilters};
        }

        /// <summary>
        /// Generates the filter.
        /// </summary>
        /// <param name="metaFilter">The meta filter.</param>
        /// <param name="matchItem">The match item.</param>
        /// <param name="filterCase">The filter case.</param>
        /// <param name="applyWildcard">The apply wildcard.</param>
        /// <returns>
        /// Returns filter
        /// </returns>
        private static string GenerateFilter(string metaFilter,Match matchItem, string filterCase,string applyWildcard)
        {
            var metaFilterData = new List<string>();
            var regExpFindFormat = new Regex("format\\(\\$\\d+, '\\w+'\\)");
            var regExpFindDollar = new Regex("\\$\\d+");
            foreach (Match mtch in regExpFindFormat.Matches(metaFilter))
            {
                var paddingPatternStartIndex = mtch.Value.IndexOf("'", StringComparison.Ordinal);
                var paddingPatternEndIndex = mtch.Value.LastIndexOf("'", StringComparison.Ordinal);
                var paddingPattern = mtch.Value.Substring(paddingPatternStartIndex + 1, paddingPatternEndIndex - paddingPatternStartIndex - 1);
                var dollarString = (regExpFindDollar.Matches(mtch.Value)[0]).Value;
                metaFilterData.Add(mtch.Value + "#" + dollarString + "#" + paddingPattern[0] + "#" + paddingPattern.Length);
            }

            for (var i = 1; i < matchItem.Groups.Count; i++)
            {
                foreach (var metaFilterDataItem in metaFilterData)
                {
                    var findValue = metaFilterDataItem.Split("#".ToCharArray())[0];
                    var dollarString = metaFilterDataItem.Split("#".ToCharArray())[1];
                    var paddingPattern = metaFilterDataItem.Split("#".ToCharArray())[2];
                    var paddingLength = Convert.ToInt32(metaFilterDataItem.Split("#".ToCharArray())[3]);
                    if (string.Equals(dollarString,"$" + i,StringComparison.OrdinalIgnoreCase))
                    {
                        if (string.Equals(filterCase, "U", StringComparison.OrdinalIgnoreCase))
                        {
                            metaFilter = metaFilter.Replace(findValue, matchItem.Groups[i].Value.ToUpper().PadLeft(paddingLength, Convert.ToChar(paddingPattern)));
                        }
                        else if (string.Equals(filterCase, "L", StringComparison.OrdinalIgnoreCase))
                        {
                            metaFilter = metaFilter.Replace(findValue, matchItem.Groups[i].Value.ToLower().PadLeft(paddingLength, Convert.ToChar(paddingPattern)));
                            metaFilter = ReplaceGroupValue(metaFilter, applyWildcard, i, matchItem.Groups[i].Value.ToLower());
                        }
                        else
                        {
                            metaFilter = metaFilter.Replace(findValue, matchItem.Groups[i].Value.ToLower().PadLeft(paddingLength, Convert.ToChar(paddingPattern)));
                            metaFilter = ReplaceGroupValue(metaFilter, applyWildcard, i, matchItem.Groups[i].Value);
                        }
                    }
                }
                if (string.Equals(filterCase, "U", StringComparison.OrdinalIgnoreCase))
                {
                    metaFilter = ReplaceGroupValue(metaFilter, applyWildcard, i, matchItem.Groups[i].Value.ToUpper());
                }
                else if (string.Equals(filterCase, "L", StringComparison.OrdinalIgnoreCase))
                {
                    metaFilter = ReplaceGroupValue(metaFilter, applyWildcard, i, matchItem.Groups[i].Value.ToLower());
                }
                else
                {
                    metaFilter = ReplaceGroupValue(metaFilter, applyWildcard, i, matchItem.Groups[i].Value);
                }
            }
            return metaFilter;
        }

        /// <summary>
        /// Replaces the group value.
        /// </summary>
        /// <param name="metaFilter">The meta filter.</param>
        /// <param name="applyWildcard">The apply wildcard.</param>
        /// <param name="groupNumber">The group number.</param>
        /// <param name="groupValue">The group value.</param>
        /// <returns>
        /// Returns filter
        /// </returns>
        private static string ReplaceGroupValue(string metaFilter, string applyWildcard, int groupNumber,string groupValue)
        {
            if (string.Equals(applyWildcard, "$" + groupNumber))
            {
                groupValue = Regex.Replace(groupValue, "\\s", "");
            }
            if (string.Equals(applyWildcard, "$" + groupNumber) && groupValue.Length == 5)
            {
                metaFilter = metaFilter.Replace("$" + groupNumber, groupValue + "*");
            }
            else
            {
                metaFilter = metaFilter.Replace("$" + groupNumber, groupValue);
            }
            return metaFilter;
        }

        #endregion

    }
}