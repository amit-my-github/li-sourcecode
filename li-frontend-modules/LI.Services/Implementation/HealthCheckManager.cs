using LI.BusinessLayer.HealthCheck;
using LI.Core.Extensions;
using LI.Services.DataContracts;
using System;
using System.Linq;

namespace LI.Services.Implementation
{
    /// <summary>
    /// Health check manager class
    /// </summary>
    /// <seealso cref="IHealthCheckManager" />
    public class HealthCheckManager : IHealthCheckManager
    {
        #region Member variables

        /// <summary>
        /// The health check monitor
        /// </summary>
        private readonly IHealthCheckMonitor _healthCheckMonitor;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes the component.
        /// </summary>
        public HealthCheckManager(IHealthCheckMonitor healthCheckMonitor)
        {
            _healthCheckMonitor = healthCheckMonitor;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <returns>
        /// Return wcf service dependencies health information
        /// </returns>
        public HealthStatus GetStatus()
        {
            var healthStatus = new HealthStatus();
            var healthStatusData = _healthCheckMonitor.CheckHealth();
            if (healthStatusData != null)
            {
                healthStatus.Status = healthStatusData.Status;
                healthStatus.BuildNumber = healthStatusData.BuildNumber;
                healthStatus.MachineName = Environment.MachineName;
                healthStatus.Components.AddRange(healthStatusData.Components.Select(x => new HealthInfo { Status = x.Status, Name = x.Name }).ToList());
            }
            return healthStatus;
        }

        #endregion
    }
}
