using LI.Core.Caching.DistributedCache;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.HealthCheck;
using System;

namespace LI.BusinessLayer.HealthCheck
{

    /// <summary>
    /// Distributed cache health check class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IHealthCheck" />
    public class DistributedCacheHealthCheck : BusinessBase, IHealthCheck
    {
        #region Member variables
        
        /// <summary>
        /// The distributed cache client
        /// </summary>
        private readonly IDistributedCacheClient _distributedCacheClient;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DistributedCacheHealthCheck" /> class.
        /// </summary>
        /// <param name="distributedCacheClient">The distributed cache client.</param>
        public DistributedCacheHealthCheck(IDistributedCacheClient distributedCacheClient)
        {
            _distributedCacheClient = distributedCacheClient;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Check the health.
        /// </summary>
        /// <returns>
        /// Return health info
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public HealthInfo CheckHealth()
        {
            var healthInfo = new HealthInfo { Name = Core.Common.Constants.HealthCheck.Memcached };
            try
            {
                healthInfo.Status = _distributedCacheClient.Store("HealthCheckTest", DateTime.Now) ? HealthCheckStatus.Ok : HealthCheckStatus.Dead;
            }
            catch (Exception ex)
            {
                LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
                healthInfo.Status = HealthCheckStatus.Dead;
            }
            return healthInfo;
        }

        #endregion
    }
}



