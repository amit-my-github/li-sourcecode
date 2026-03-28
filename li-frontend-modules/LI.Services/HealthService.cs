using LI.Core.Common.Constants;
using LI.Services.DataContracts;
using LI.Services.Implementation;
using LI.Services.ServiceContracts;
using StructureMap;
using System;
using System.Diagnostics.CodeAnalysis;

namespace LI.Services
{
    /// <summary>
    /// Health service class
    /// </summary>
    /// <seealso cref="IHealthService" />
    public class HealthService : IHealthService
    {
        #region Member variables

        private readonly IHealthCheckManager _healthCheckManager;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        [ExcludeFromCodeCoverage]
        public HealthService()
            : this(ObjectFactory.Container.GetInstance<IHealthCheckManager>())
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchOperationService" /> class.
        /// </summary>
        /// <param name="healthCheckManager">The health check manager.</param>
        public HealthService(IHealthCheckManager healthCheckManager)
        {
            _healthCheckManager = healthCheckManager;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <returns>
        /// Return wcf service dependencies health information
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public HealthStatus GetStatus()
        {
            var healthStatus = new HealthStatus();
            try
            {
                healthStatus = _healthCheckManager.GetStatus();
            }
            catch (Exception ex)
            {
                Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
                healthStatus.Status = HealthCheckStatus.Dead;
            }
            return healthStatus;
        }

        #endregion

    }
}
