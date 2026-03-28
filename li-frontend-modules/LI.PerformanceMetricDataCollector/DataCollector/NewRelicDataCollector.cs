using LI.BusinessLayer.Performance;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Performance;
using LI.PerformanceMetricDataCollector.Import.NewRelic;
using LI.PerformanceMetricDataCollector.Log;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.PerformanceMetricDataCollector.DataCollector
{

    /// <summary>
    /// New relic data collector
    /// </summary>
    /// <seealso cref="IDataCollector" />
    public class NewRelicDataCollector : IDataCollector
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The new relic client
        /// </summary>
        private readonly INewRelicClient _newRelicClient;

        /// <summary>
        /// The performance metric provider
        /// </summary>
        private readonly IPerformanceMetricProvider _performanceMetricProvider;
        
        /// <summary>
        /// The performance metric detail management
        /// </summary>
        private readonly IPerformanceMetricDetailManagement _performanceMetricDetailManagement;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NewRelicDataCollector"/> class.
        /// </summary>
        /// <param name="performanceMetricProvider">The performance metric provider.</param>
        /// <param name="newRelicClient">The new relic client.</param>
        /// <param name="performanceMetricDetailManagement">The performance metric detail management.</param>
        /// <param name="logger">The logger.</param>
        public NewRelicDataCollector(IPerformanceMetricProvider performanceMetricProvider, INewRelicClient newRelicClient, IPerformanceMetricDetailManagement performanceMetricDetailManagement, ILogger logger)
        {
            _performanceMetricProvider = performanceMetricProvider;
            _performanceMetricDetailManagement = performanceMetricDetailManagement;
            _newRelicClient = newRelicClient;
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Imports new relic transactions.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1305:SpecifyIFormatProvider", MessageId = "System.String.Format(System.String,System.Object)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.PerformanceMetricDataCollector.Log.LogData.set_Message(System.String)")]
        public void Collect(DateTime metricDate)
        {
            if (metricDate != DateTime.MinValue)
            {
                _logger.Info(new LogData { Message = $"New relic transaction import process started for {metricDate.ToString(DateFormat.ApplicationDefaultShortDate, CultureInfo.InvariantCulture)} date." });
                var performanceMetrics = _performanceMetricProvider.GetPendingPerformanceMetrics(PerformanceMetricSource.NewRelic, metricDate);
                if (performanceMetrics != null && performanceMetrics.Count > 0)
                {
                    ProcessPerformanceMetrics(metricDate, performanceMetrics);
                }
                else
                {
                    _logger.Info(new LogData { Message = $"There is no pending New relic transaction metric to import for {metricDate:s}." });
                }
                _logger.Info(new LogData { Message = $"New relic transaction import process finished for {metricDate.ToString(DateFormat.ApplicationDefaultShortDate, CultureInfo.InvariantCulture)} date." });
            }
            else
            {
                _logger.Info(new LogData { Message = "Incorrect requested metric date." });
            }
        }

        /// <summary>
        /// Gets the new relic transactions.
        /// </summary>
        /// <param name="metricDate">The metric date.</param>
        /// <param name="performanceMetrics">The performance metrics.</param>
        /// <returns>
        /// Return new relic performance metrics details
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.PerformanceMetricDataCollector.Log.LogData.set_Message(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1305:SpecifyIFormatProvider", MessageId = "System.String.Format(System.String,System.Object)")]
        private void ProcessPerformanceMetrics(DateTime metricDate,ICollection<PerformanceMetric> performanceMetrics)
        {
            _logger.Info(new LogData { Message = $"Total {performanceMetrics.Count} new New relic transaction(s) need to import." });
           var newRelicTransactionRequest = new PerformanceMetricDetailRequest
            {
                FromDate = metricDate,
                ToDate = metricDate.AddDays(1).AddTicks(-1)
            };
            newRelicTransactionRequest.PerformanceMetrics.AddRange(performanceMetrics);
            var newTransactions = _newRelicClient.GetTransactions(newRelicTransactionRequest);
            SaveTransactions(newTransactions);
        }

        /// <summary>
        /// Saves the transactions.
        /// </summary>
        /// <param name="newPerformanceMetrics">The new performance metrics.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.PerformanceMetricDataCollector.Log.LogData.set_Message(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1305:SpecifyIFormatProvider", MessageId = "System.String.Format(System.String,System.Object)")]
        private void SaveTransactions(ICollection<PerformanceMetricDetailResponse> newPerformanceMetrics)
        {
            if (newPerformanceMetrics != null && newPerformanceMetrics.Count > 0)
            {
                _logger.Info(new LogData { Message = $"Total {newPerformanceMetrics.Count} new New relic transaction(s) imported." });
                _performanceMetricDetailManagement.Add(newPerformanceMetrics);
                _logger.Info(new LogData { Message = "All imported New relic transactions saved to database." });
            }
            else
            {
                _logger.Info(new LogData { Message = "New relic transaction not found." });
            }
        }

        #endregion
    }
}
