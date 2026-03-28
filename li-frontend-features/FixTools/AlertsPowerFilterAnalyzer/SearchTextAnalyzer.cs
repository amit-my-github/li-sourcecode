using AlertsPowerFilterAnalyzer.Alerts;
using AlertsPowerFilterAnalyzer.Log;
using AutoMapper;
using LI.CommonAPI.Extensions;
using System;
using System.Data;
using System.Globalization;

namespace AlertsPowerFilterAnalyzer
{
    /// <summary>
    /// Search text analyzer class
    /// </summary>
    public class SearchTextAnalyzer : ISearchTextAnalyzer
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The alert information
        /// </summary>
        private Alert _alertInfo;

        /// <summary>
        /// The search text analyzer
        /// </summary>
        private readonly ISearchTextCleaner _filterText;

        /// <summary>
        /// The filter meta match
        /// </summary>
        private readonly IMetaMatchProcessor _filterMetaMatch;

        /// <summary>
        /// The etiketta search
        /// </summary>
        private readonly IEtikettaAnalyzer _etikettaSearch;

        /// <summary>
        /// The meta filter match
        /// </summary>
        private readonly IMetaFilterMatchProcessor _metaFilterMatch;

        /// <summary>
        /// The alert updater
        /// </summary>
        private readonly IAlertUpdater _alertUpdater;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the SearchTextAnalyzer class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="filterText">The filter text.</param>
        /// <param name="filterMetaMatch">The filter meta match.</param>
        /// <param name="etikettaSearch">The etiketta search.</param>
        /// <param name="metaFilterMatch">The meta filter match.</param>
        public SearchTextAnalyzer(ILogger logger, ISearchTextCleaner filterText, IMetaMatchProcessor filterMetaMatch, IEtikettaAnalyzer etikettaSearch, IMetaFilterMatchProcessor metaFilterMatch, IAlertUpdater alertUpdater)
        {
            _logger = logger;
            _filterText = filterText;
            _filterMetaMatch = filterMetaMatch;
            _etikettaSearch = etikettaSearch;
            _metaFilterMatch = metaFilterMatch;
            _alertUpdater = alertUpdater;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Executes the specified alert.
        /// </summary>
        /// <param name="alert">The alert.</param>
        /// <param name="isAlertMigrationRequired">Is alert migration required or not.</param>
        public void Execute(DataRow alert, bool isAlertMigrationRequired)
        {
            try
            {
                _alertInfo = Mapper.Map<DataRow, Alert>(alert);
                if (_alertInfo == null) return;
                if (_alertInfo.SearchInfo == null || string.IsNullOrWhiteSpace(_alertInfo.SearchInfo.SearchText)) return;
                var searchText = FilterSearchText();
                var result = new PowerFilterAnalysisResult();
                if (!(!string.IsNullOrWhiteSpace(_alertInfo.SearchInfo.IsBooleanWildcard) && (string.Equals(_alertInfo.SearchInfo.IsBooleanWildcard, "true", StringComparison.OrdinalIgnoreCase) || string.Equals(_alertInfo.SearchInfo.IsBooleanWildcard, "1", StringComparison.OrdinalIgnoreCase))))
                {
                    if (!string.IsNullOrWhiteSpace(searchText))
                    {
                        if (!(!string.IsNullOrWhiteSpace(_alertInfo.SearchInfo.IsExcludeThesaurus) && string.Equals(_alertInfo.SearchInfo.IsExcludeThesaurus, "1", StringComparison.OrdinalIgnoreCase)))
                        {
                            result = _etikettaSearch.Analyze(searchText, _alertInfo, isAlertMigrationRequired);
                        }
                    }
                    if (result != null && !string.IsNullOrWhiteSpace(result.SearchTerm))
                    {
                        result = _metaFilterMatch.GetPowerfilters(result, _alertInfo, isAlertMigrationRequired);
                    }
                }
                if (result != null)
                {
                    if (result.PowerFilters.HasItem())
                    {
                        bool? isAlertMigrated;
                        if (_alertInfo.AlertId > 0 && result.SolrFilters.HasItem() && isAlertMigrationRequired)
                        {
                            _alertUpdater.UpdateAlert(_alertInfo.AlertId, _alertInfo.FilterQueriesItem, result.SolrFilters);
                            isAlertMigrated = true;
                        }
                        else
                        {
                            isAlertMigrated = false;
                        }
                        _logger.Info(new LogData {AlertId = _alertInfo.AlertId, AlertName = _alertInfo.AlertName, SearchType = _alertInfo.SearchType, SendNotification = (_alertInfo.SendAlertEmail ? "Yes" : "No"), SearchText = _alertInfo.SearchInfo.SearchText, Words = string.Join(" , ", result.PowerFilters.ToArray()), UserId = _alertInfo.UserId.ToString(CultureInfo.InvariantCulture), UserName = _alertInfo.UserName, CompanyName = _alertInfo.CompanyName, IsAlertMigrated = isAlertMigrated});
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData {OtherDetails = ex.ToString(), AlertId = (int?) alert["ID"], AlertName = alert.Field<string>("Name"), SearchType = alert.Field<string>("SearchType"), UserId = Convert.ToInt64(alert["UserId"]).ToString(CultureInfo.InvariantCulture), UserName = alert.Field<string>("FullName"), CompanyName = alert.Field<string>("CompanyName"),});
            }

        }

        /// <summary>
        /// Filters the search text.
        /// </summary>
        /// <returns>
        /// Returns filter search term
        /// </returns>
        private string FilterSearchText()
        {
            var searchText = _filterText.Cleanup(_alertInfo.SearchInfo.SearchText);
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = _filterMetaMatch.Remove(searchText);
            }
            return searchText;
        }

        #endregion

    }
}