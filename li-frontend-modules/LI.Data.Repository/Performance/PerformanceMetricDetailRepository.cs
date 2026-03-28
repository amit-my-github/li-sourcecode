using LI.Data.Framework;
using System.Collections.Generic;

namespace LI.Data.Repository.Performance
{
    /// <summary>
    /// Performance metric detail repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IPerformanceMetricDetailRepository" />
    public class PerformanceMetricDetailRepository : RepositoryBase, IPerformanceMetricDetailRepository
    {
        #region Methods
        
        /// <summary>
        /// Adds the specified performance metric details.
        /// </summary>
        /// <param name="performanceMetricDetails">The performance metric details.</param>
        public void Add(ICollection<Entity.PerformanceMetricDetail> performanceMetricDetails)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                ctx.PerformanceMetricDetails.AddRange(performanceMetricDetails);
                ctx.SaveChanges();
            }
        }

        #endregion
    }
}
