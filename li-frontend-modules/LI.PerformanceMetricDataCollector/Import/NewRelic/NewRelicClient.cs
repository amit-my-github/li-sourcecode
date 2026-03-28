using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Performance;
using LI.PerformanceMetricDataCollector.Data.NewRelic;
using LI.PerformanceMetricDataCollector.Log;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.PerformanceMetricDataCollector.Import.NewRelic
{
    /// <summary>
    /// New relic client class
    /// </summary>
    /// <seealso cref="INewRelicClient" />
    public class NewRelicClient : INewRelicClient
    {
        #region Member variables

        /// <summary>
        /// The new relic reader
        /// </summary>
        private readonly INewRelicReader _newRelicReader;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;
        
        /// <summary>
        /// The transaction request body
        /// </summary>
        private const string TransactionRequestBody = "{{actor{{account(id:{0}){{nrql(query:\"{1}\"){{results}}}}}}}}";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NewRelicClient" /> class.
        /// </summary>
        /// <param name="newRelicReader">The new relic reader.</param>
        /// <param name="logger">The logger.</param>
        public NewRelicClient(INewRelicReader newRelicReader, ILogger logger)
        {
            _newRelicReader = newRelicReader;
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the transactions.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns new relic transactions
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.PerformanceMetricDataCollector.Log.LogData.set_Message(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1305:SpecifyIFormatProvider", MessageId = "System.String.Format(System.String,System.Object)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1305:SpecifyIFormatProvider", MessageId = "System.String.Format(System.String,System.Object,System.Object)")]
        public ICollection<PerformanceMetricDetailResponse> GetTransactions(PerformanceMetricDetailRequest request)
        {
            var newRelicPerformanceMetrics = new List<PerformanceMetricDetailResponse>();
            if (IsValidRequest(request))
            {
                var newRelicAccountId = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NewRelicAccountId, SubSiteCode.LegalIntelligence);
                if (!string.IsNullOrWhiteSpace(newRelicAccountId))
                {
                    _logger.Info(new LogData { Message = "Getting metric statistics process started." });
                    _logger.Info(new LogData { Message = $"Transaction period : {request.FromDate:s} - {request.ToDate:s}" });
                    var requestUrl = $"{ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NewRelicApiBaseUrl, SubSiteCode.LegalIntelligence)}{ApplicationConfigurationManager.GetKey<string>(ConfigKeys.GraphQLEndpoint, SubSiteCode.LegalIntelligence)}";
                    var newRelicApiKey = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NewRelicApiUserKey, SubSiteCode.LegalIntelligence);
                    foreach (var metric in request.PerformanceMetrics)
                    {
                        _logger.Info(new LogData { Message = "Getting transaction of metric.", Category = metric.Category, Code = metric.Code, Source = metric.Source});
                        var partialQuery = string.Format(CultureInfo.InvariantCulture, metric.Query, $"{request.FromDate:s}", $"{request.ToDate:s}");
                        var query = string.Format(CultureInfo.InvariantCulture, TransactionRequestBody, newRelicAccountId, partialQuery);
                        var response = _newRelicReader.DownloadData(requestUrl, query, newRelicApiKey);
                        AddTransaction(request.FromDate, response, metric, newRelicPerformanceMetrics);
                    }
                    _logger.Info(new LogData { Message = "Getting metric statistics process finished." });
                }
                else
                {
                    _logger.Error(new LogData { Message = "New relic account identifier missing." });
                }
            }
            else
            {
                _logger.Error(new LogData{Message = "Request is not valid."});
            }
            return newRelicPerformanceMetrics;
        }

        /// <summary>
        /// Adds the transaction.
        /// </summary>
        /// <param name="metricDate">The metric date.</param>
        /// <param name="transactionJsonData">The transaction json data.</param>
        /// <param name="metric">The metric.</param>
        /// <param name="newRelicPerformanceMetrics">The new relic performance metrics.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.PerformanceMetricDataCollector.Log.LogData.set_Message(System.String)")]
        private void AddTransaction(DateTime metricDate, string transactionJsonData, PerformanceMetric metric, ICollection<PerformanceMetricDetailResponse> newRelicPerformanceMetrics)
        {
            var log = new LogData {Category = metric.Category, Code = metric.Code, Source = metric.Source};
            if (!string.IsNullOrWhiteSpace(transactionJsonData))
            {   
                var newRelicTransaction = Parse(transactionJsonData);
                if (newRelicTransaction != null)
                {
                    var averageDuration = newRelicTransaction.Statistics?.Actor?.Account?.NewRelicQueryResult?.Results?.FirstOrDefault()?.AverageDuration;
                    var percentileAtEighty = newRelicTransaction.Statistics?.Actor?.Account?.NewRelicQueryResult?.Results?.FirstOrDefault()?.P80?.Eighty;
                    if (newRelicTransaction.TransactionErrors != null && newRelicTransaction.TransactionErrors.Count > 0)
                    {
                        log.Message = $"{JsonConvert.SerializeObject(newRelicTransaction.TransactionErrors)}";
                        _logger.Error(log);
                    }
                    else if (averageDuration.HasValue && percentileAtEighty.HasValue)
                    {
                        newRelicPerformanceMetrics.Add(new PerformanceMetricDetailResponse { PerformanceMetricId = metric.Id, MetricValue = Math.Round(averageDuration.Value, 2), Percentile = Math.Round(percentileAtEighty.Value, 2), PercentileLevel = 80, MetricDate = metricDate, DateAdded = DateTime.Now});
                        log.Message = "Transaction has been captured.";
                        _logger.Info(log);
                    }
                    else
                    {
                        log.Message = "Not found any transaction.";
                        _logger.Warning(log);
                    }
                }
            }
            else
            {
                log.Message = "Not found any transaction.";
                _logger.Warning(log);
            }
        }

        /// <summary>
        /// Determines whether the specified request is valid to get the transactions.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        ///   <c>true</c> if the specified request is valid to get the transactions; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsValidRequest(PerformanceMetricDetailRequest request)
        {
            return request != null && request.PerformanceMetrics.Count > 0 && request.FromDate != DateTime.MinValue && request.ToDate != DateTime.MinValue && request.FromDate <= request.ToDate;
        }

        /// <summary>
        /// Parses the specified transaction json data.
        /// </summary>
        /// <param name="transactionJsonData">The transaction json data.</param>
        /// <returns>Return new relic transaction</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private NewRelicTransaction Parse(string transactionJsonData)
        {
            try
            {
                return JsonConvert.DeserializeObject<NewRelicTransaction>(transactionJsonData);
            }
            catch (Exception ex)
            {
                var errorMessage = new StringBuilder("Not able to parse transaction.");
                errorMessage.AppendLine($"{JsonConvert.SerializeObject(ex)}");
                _logger.Error(new LogData { Message = errorMessage.ToString() });
            }

            return null;
        }

        #endregion

    }
}
