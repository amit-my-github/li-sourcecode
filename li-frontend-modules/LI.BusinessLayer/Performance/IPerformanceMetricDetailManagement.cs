using LI.Model.BusinessModel.Performance;
using System.Collections.Generic;

namespace LI.BusinessLayer.Performance
{
    /// <summary>
    /// Performance metric details management
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IPerformanceMetricDetailManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Adds the specified performance metrics.
        /// </summary>
        /// <param name="performanceMetrics">The performance metrics.</param>
        void Add(ICollection<PerformanceMetricDetailResponse> performanceMetrics);

        #endregion
    }
}
