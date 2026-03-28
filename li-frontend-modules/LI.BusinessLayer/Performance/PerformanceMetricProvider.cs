using LI.Data.Repository.Performance;
using LI.Model.BusinessModel.Performance;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Performance
{
    /// <summary>
    /// Performance metric provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IPerformanceMetricProvider" />
    public class PerformanceMetricProvider : BusinessBase, IPerformanceMetricProvider
    {
        #region Member variables

        /// <summary>
        /// The performance metric repository
        /// </summary>
        private readonly IPerformanceMetricRepository _performanceMetricRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PerformanceMetricProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="performanceMetricRepository">The performance metric repository.</param>
        public PerformanceMetricProvider(string subSiteCode, IPerformanceMetricRepository performanceMetricRepository)
        {
            _performanceMetricRepository = performanceMetricRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the pending performance metric sources of specific dates or yesterday.
        /// </summary>
        /// <param name="requestedMetricDate">The requested metric date.</param>
        /// <returns>
        /// Return pending to import performance metric sources of specific dates or yesterday
        /// </returns>
        public ICollection<string> GetPendingPerformanceMetricSources(DateTime requestedMetricDate)
        {
            var metricSources = new List<string>();
            if (requestedMetricDate != DateTime.MinValue)
            {
                metricSources.AddRange(_performanceMetricRepository.GetPendingPerformanceMetricSources(requestedMetricDate));
            }
            return metricSources;
        }

        /// <summary>
        /// Gets the pending performance metrics of specific dates or yesterday.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="requestedMetricDate">The requested metric date.</param>
        /// <returns>
        /// Return pending to import performance metrics of specific dates or yesterday.
        /// </returns>
        public ICollection<PerformanceMetric> GetPendingPerformanceMetrics(string source, DateTime requestedMetricDate)
        {
            var response = new List<PerformanceMetric>();
            if (!string.IsNullOrWhiteSpace(source) && requestedMetricDate != DateTime.MinValue)
            {
                var transactions = _performanceMetricRepository.GetPendingPerformanceMetrics(source, requestedMetricDate);
                if (transactions.Count > 0)
                {
                    response.AddRange(AutoMapper.Mapper.Map<ICollection<Data.Entity.PerformanceMetric>, ICollection<PerformanceMetric>>(transactions));
                }
            }
            return response;
        }

        #endregion

    }
}
