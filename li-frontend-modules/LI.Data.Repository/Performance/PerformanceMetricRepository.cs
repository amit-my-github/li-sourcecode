using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Performance
{
    /// <summary>
    /// Performance metric repository
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IPerformanceMetricRepository" />
    public class PerformanceMetricRepository : RepositoryBase, IPerformanceMetricRepository
    {
        #region Methods

        /// <summary>
        /// Gets the pending performance metric sources.
        /// </summary>
        /// <param name="requestedMetricDate">The requested metric date.</param>
        /// <returns>
        /// Return pending to import performance metric sources.
        /// </returns>
        public ICollection<string> GetPendingPerformanceMetricSources(DateTime requestedMetricDate)
        {
            var pendingSources = new List<string>();
            var alreadyImportedPerformanceMetricIds = GetImportedPerformanceMetricIds(null, requestedMetricDate);
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.PerformanceMetrics.AsQueryable();
                if (alreadyImportedPerformanceMetricIds.Count > 0)
                {
                    query = query.Where(x => !alreadyImportedPerformanceMetricIds.Contains(x.Id));
                }
                var sources = query.Select(x => x.Source).Distinct().ToList();
                if (sources.Count > 0)
                {
                    pendingSources.AddRange(sources);
                }
            }
            return pendingSources;
        }

        /// <summary>
        /// Gets the pending performance metrics.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="requestedMetricDate">The requested metric date.</param>
        /// <returns>
        /// Return pending to import performance metrics.
        /// </returns>
        public ICollection<Entity.PerformanceMetric> GetPendingPerformanceMetrics(string source, DateTime requestedMetricDate)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var alreadyImportedPerformanceMetricIds = GetImportedPerformanceMetricIds(source, requestedMetricDate);
                var query = ctx.PerformanceMetrics.Where(x => x.Source == source);
                if (alreadyImportedPerformanceMetricIds.Count > 0)
                {
                    query = query.Where(x => !alreadyImportedPerformanceMetricIds.Contains(x.Id));
                }
                return query.Select(x => x).ToList();
            }
        }

        /// <summary>
        /// Gets the imported performance metric ids.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="requestedMetricDate">The requested metric date.</param>
        /// <returns>
        /// Return already imported performance metric identifiers
        /// </returns>
        private static ICollection<long> GetImportedPerformanceMetricIds(string source, DateTime requestedMetricDate)
        {
            var metricIds = new List<long>();
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                
                if (requestedMetricDate != DateTime.MinValue)
                {
                    var query = ctx.PerformanceMetricDetails.Join(ctx.PerformanceMetrics, pmd => pmd.PerformanceMetricId, pm => pm.Id, (pmd, pm) => new { PerformanceMetricDetails = pmd, PerformanceMetric = pm }).Where(x => x.PerformanceMetricDetails.MetricDate == requestedMetricDate);
                    if (!string.IsNullOrWhiteSpace(source))
                    {
                        query = query.Where(x => x.PerformanceMetric.Source == source);
                    }
                    metricIds.AddRange(query.Select(x => x.PerformanceMetricDetails.PerformanceMetricId).ToList());
                }
            }

            return metricIds;
        }

        #endregion
    }
}
