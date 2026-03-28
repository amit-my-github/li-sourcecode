using AutoMapper;
using LI.Data.Repository.Performance;
using LI.Model.BusinessModel.Performance;
using System.Collections.Generic;

namespace LI.BusinessLayer.Performance
{
    /// <summary>
    /// Performance metric details management
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IPerformanceMetricDetailManagement" />
    public class PerformanceMetricDetailManagement : BusinessBase, IPerformanceMetricDetailManagement
    {
        #region Member variables

        /// <summary>
        /// The performance metric detail repository
        /// </summary>
        private readonly IPerformanceMetricDetailRepository _performanceMetricDetailRepository;

        #endregion

        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PerformanceMetricDetailManagement"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="performanceMetricDetailRepository">The performance metric detail repository.</param>
        public PerformanceMetricDetailManagement(string subSiteCode, IPerformanceMetricDetailRepository performanceMetricDetailRepository)
        {
            _performanceMetricDetailRepository = performanceMetricDetailRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Adds the specified performance metrics.
        /// </summary>
        /// <param name="performanceMetrics">The performance metrics.</param>
        public void Add(ICollection<PerformanceMetricDetailResponse> performanceMetrics)
        {
            if (performanceMetrics != null && performanceMetrics.Count > 0)
            {
                _performanceMetricDetailRepository.Add(Mapper.Map<ICollection<PerformanceMetricDetailResponse>, ICollection<Data.Entity.PerformanceMetricDetail>>(performanceMetrics));
            }
        }

        #endregion

    }
}
