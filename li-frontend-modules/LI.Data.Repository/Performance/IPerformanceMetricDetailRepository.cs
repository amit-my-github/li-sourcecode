using System.Collections.Generic;

namespace LI.Data.Repository.Performance
{
    /// <summary>
    /// Performance metric detail repository interface
    /// </summary>
    public interface IPerformanceMetricDetailRepository
    {
        #region Methods

        /// <summary>
        /// Adds the specified performance metric details.
        /// </summary>
        /// <param name="performanceMetricDetails">The performance metric details.</param>
        void Add(ICollection<Entity.PerformanceMetricDetail> performanceMetricDetails);

        #endregion
    }
}
